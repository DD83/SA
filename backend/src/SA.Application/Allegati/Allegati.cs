using SA.Application.Common;
using SA.Application.Interventi;

namespace SA.Application.Allegati;

/// <summary>Dove finiscono i file (Azure Blob in produzione, una cartella in sviluppo).</summary>
public interface IArchivioFile
{
    Task SalvaAsync(string nome, Stream contenuto, string contentType, CancellationToken ct);
}

public interface IAllegatiRepository
{
    /// <summary>
    /// Registra l'allegato come nel vecchio sistema (CollegamentiDocumenti + varie.InsertRisorseImmagini),
    /// poi chiama <paramref name="salvaFile"/> con l'ID della risorsa, che è anche il nome del file su Azure.
    /// Se il salvataggio del file fallisce, nulla viene scritto nel database.
    /// </summary>
    Task<int> AggiungiAsync(int idDocumento, string chiave, string nomeFile, int idUtente, DateTime ora,
        Func<int, Task> salvaFile, CancellationToken ct);
}

public sealed record NuovoAllegato(string? Protocollo, string? NomeFile, string? ContentType, long Dimensione, Stream Contenuto);

public sealed class AllegatiService(IInterventiRepository interventi, IAllegatiRepository allegati, IArchivioFile archivio, IOrologio orologio)
{
    public const long DimensioneMassima = 20 * 1024 * 1024;
    public const string ChiaveSversamento = "Allegati Sversamento";

    private static readonly Dictionary<string, string> TipiAmmessi = new(StringComparer.OrdinalIgnoreCase)
    {
        [".jpg"] = "image/jpeg",
        [".jpeg"] = "image/jpeg",
        [".png"] = "image/png",
        [".pdf"] = "application/pdf",
    };

    public async Task<(Esito Esito, int? IdRisorsa)> AggiungiASversamentoAsync(NuovoAllegato file, int idUtente, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(file.Protocollo))
            return (Esito.NonValido("Protocollo mancante."), null);
        if (file.Dimensione <= 0)
            return (Esito.NonValido("Il file è vuoto."), null);
        if (file.Dimensione > DimensioneMassima)
            return (Esito.NonValido("Il file supera i 20 MB."), null);

        // Solo il nome, anche se il client manda un percorso Windows o Unix.
        var nome = (file.NomeFile ?? "").Split('/', '\\').Last().Trim();
        if (nome.Length is 0 or > 200 || !TipiAmmessi.TryGetValue(Path.GetExtension(nome), out var contentType))
            return (Esito.NonValido("Sono ammessi solo file JPG, PNG o PDF."), null);

        var ora = orologio.OraLocale();
        var intervento = await interventi.InterventoCloAsync(file.Protocollo.Trim(), idUtente, ct);
        if (intervento is null)
            return (Esito.NonTrovato("Pratica non trovata."), null);
        if (intervento.DataDocumento is { } data && (ora - data).TotalDays > InterventiService.GiorniModificabile)
            return (Esito.NonAutorizzato($"La pratica ha più di {InterventiService.GiorniModificabile} giorni e non è più modificabile."), null);
        if (intervento.IdIntervento is null)
            return (Esito.NonAutorizzato("Questo intervento non è assegnato al tuo CLO."), null);

        var id = await allegati.AggiungiAsync(intervento.IdPratica, ChiaveSversamento, nome, idUtente, ora,
            idRisorsa => archivio.SalvaAsync(idRisorsa.ToString(System.Globalization.CultureInfo.InvariantCulture), file.Contenuto, contentType, ct),
            ct);
        return (Esito.Successo, id);
    }
}
