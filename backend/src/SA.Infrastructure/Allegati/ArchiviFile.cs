using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;
using Dapper;
using SA.Application.Allegati;
using SA.Infrastructure.Data;

namespace SA.Infrastructure.Allegati;

public sealed class AllegatiOptions
{
    public const string Section = "Allegati";

    /// <summary>"Azure" (default) oppure "Cartella" per lo sviluppo in locale.</summary>
    public string Archivio { get; set; } = "Azure";

    /// <summary>Cartella usata quando Archivio = "Cartella".</summary>
    public string Cartella { get; set; } = "storage";

    /// <summary>
    /// Connessione ad Azure Storage. Se vuota, si legge dal database come faceva il vecchio sistema
    /// (tabella varie.AppConfig_Keys, plugin "SaApplication"), così nessuna chiave va nella configurazione.
    /// </summary>
    public string? AzureConnectionString { get; set; }
    public string? AzureContainer { get; set; }
}

public sealed class ArchivioCartella(AllegatiOptions options) : IArchivioFile
{
    public async Task SalvaAsync(string nome, Stream contenuto, string contentType, CancellationToken ct)
    {
        Directory.CreateDirectory(options.Cartella);
        var path = Path.Combine(options.Cartella, Path.GetFileName(nome));
        await using var f = File.Create(path);
        await contenuto.CopyToAsync(f, ct);
    }
}

public sealed class ArchivioAzure(AllegatiOptions options, ISqlConnectionFactory connections) : IArchivioFile
{
    private BlobContainerClient? _container;
    private readonly SemaphoreSlim _lock = new(1, 1);

    public async Task SalvaAsync(string nome, Stream contenuto, string contentType, CancellationToken ct)
    {
        var container = await ContainerAsync(ct);
        await container.GetBlobClient(nome).UploadAsync(contenuto,
            new BlobUploadOptions { HttpHeaders = new BlobHttpHeaders { ContentType = contentType } }, ct);
    }

    private async Task<BlobContainerClient> ContainerAsync(CancellationToken ct)
    {
        if (_container is not null) return _container;
        await _lock.WaitAsync(ct);
        try
        {
            if (_container is not null) return _container;
            if (!string.IsNullOrEmpty(options.AzureConnectionString) && !string.IsNullOrEmpty(options.AzureContainer))
            {
                var client = new BlobContainerClient(options.AzureConnectionString, options.AzureContainer);
                await client.CreateIfNotExistsAsync(cancellationToken: ct);
                return _container = client;
            }

            await using var c = await connections.OpenAsync(ct);
            var cfg = (await c.QueryAsync<(string Descrizione, string Valore)>(new CommandDefinition(
                    "SELECT Descrizione, Valore FROM varie.AppConfig_Keys WHERE plugin = @plugin",
                    new { plugin = "SaApplication" }, cancellationToken: ct)))
                .ToDictionary(x => x.Descrizione, x => x.Valore, StringComparer.OrdinalIgnoreCase);

            if (!cfg.TryGetValue("AccountName", out var account) || !cfg.TryGetValue("AccountKey", out var key) ||
                !cfg.TryGetValue("Container", out var containerName))
                throw new InvalidOperationException("Configurazione Azure mancante in varie.AppConfig_Keys (plugin SaApplication).");

            var cs = $"DefaultEndpointsProtocol=https;AccountName={account};AccountKey={key};EndpointSuffix=core.windows.net";
            return _container = new BlobContainerClient(cs, containerName);
        }
        finally
        {
            _lock.Release();
        }
    }
}
