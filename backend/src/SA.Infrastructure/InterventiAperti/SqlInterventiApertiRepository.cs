using Dapper;
using SA.Application.InterventiAperti;
using SA.Infrastructure.Data;

namespace SA.Infrastructure.InterventiAperti;

public sealed class SqlInterventiApertiRepository(ISqlConnectionFactory connections) : IInterventiApertiRepository
{
    public async Task<IReadOnlyList<InterventoAperto>> ApertiAsync(CancellationToken ct)
    {
        await using var conn = await connections.OpenAsync(ct);
        await using var multi = await conn.QueryMultipleAsync(new CommandDefinition(
            "dbo.pRicercaCOAperti", commandType: System.Data.CommandType.StoredProcedure, cancellationToken: ct));
        _ = await multi.ReadAsync(); // prima parte: trasparenze (nascoste anche nella vecchia pagina)
        var righe = await multi.ReadAsync();
        return righe.Select(r =>
        {
            var d = (IDictionary<string, object?>)r;
            static string? S(object? v) => v is null or DBNull ? null : v.ToString();
            static int I(object? v) => v is null or DBNull ? 0 : Convert.ToInt32(v);
            return new InterventoAperto
            {
                Id = I(d["ID"]),
                Numero = S(d["Numero"]),
                DataCreazione = d["DataCreazione"] as DateTime?,
                Gestore = S(d["Gestore"]),
                Comune = S(d["Comune"]),
                Circoscrizione = S(d["Circoscrizione"]),
                Stato = S(d["Stato"]),
                QtaVeicoli = I(d["QtaVeicoli"]),
                QtaFoto = I(d.TryGetValue("Qtà Foto", out var f) ? f : null),
                TipoIntervento = S(d.TryGetValue("Tipo Intervento", out var t) ? t : null),
            };
        }).ToList();
    }

    public async Task<IReadOnlyList<CloIntervento>> CloAsync(IReadOnlyCollection<int> idPratiche, CancellationToken ct)
    {
        await using var conn = await connections.OpenAsync(ct);
        // Stessa vista di pGetCLO_x_Pratica, ma una sola query per tutte le pratiche.
        var righe = await conn.QueryAsync<CloIntervento>(new CommandDefinition("""
            SELECT IDDatiDocPratica AS IdPratica, Nominativo, DataChiamata, DataArrivo
            FROM VistaFornitoriPratiche
            WHERE IDTipoFornitore = 1 AND IDDatiDocPratica IN @idPratiche
            """, new { idPratiche }, cancellationToken: ct));
        return righe.ToList();
    }
}
