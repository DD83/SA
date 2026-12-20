using System.Text.Json;
using SA.Application.Anagrafiche;
using SA.Application.Common;
using SA.Application.Funzioni;

namespace SA.Tests;

[Collection("FunzioniFake")]
public class AnagraficheServiceTests
{
    private sealed class Orologio : IOrologio { public DateTime OraLocale() => new(2026, 12, 20, 22, 0, 0); }

    private sealed class FakeRepo : IAnagraficheRepository
    {
        public ValoriDb? Salvati;
        public int? IdAggiornato;
        public HashSet<int> Marche = [5];

        public Task<PaginaElenco> CercaAsync(DefinizioneAnagrafica def, string? testo, int pagina, int dimensione, CancellationToken ct) =>
            Task.FromResult(new PaginaElenco([], 0, pagina, dimensione));
        public Task<IReadOnlyDictionary<string, object?>?> LeggiAsync(DefinizioneAnagrafica def, int id, CancellationToken ct) =>
            Task.FromResult<IReadOnlyDictionary<string, object?>?>(id == 1 ? new Dictionary<string, object?> { ["id"] = 1 } : null);
        public Task<IReadOnlyList<Opzione>> OpzioniAsync(DefinizioneAnagrafica def, CancellationToken ct) =>
            Task.FromResult<IReadOnlyList<Opzione>>([new(5, "Fiat")]);
        public Task<bool> EsisteAsync(DefinizioneAnagrafica def, int id, CancellationToken ct) => Task.FromResult(Marche.Contains(id));
        public Task<int> InserisciAsync(DefinizioneAnagrafica def, ValoriDb valori, int idUtente, DateTime ora, CancellationToken ct)
        { Salvati = valori; return Task.FromResult(99); }
        public Task<bool> AggiornaAsync(DefinizioneAnagrafica def, int id, ValoriDb valori, int idUtente, DateTime ora, CancellationToken ct)
        { Salvati = valori; IdAggiornato = id; return Task.FromResult(id == 1); }
    }

    private static FunzioneUtente F(int id, int? padre, string cod, bool vis = true, bool ins = false, bool mod = false) =>
        new() { Id = id, IdPadre = padre, Codice = cod, Nome = cod, Visualizza = vis, Inserisci = ins, Modifica = mod, Visibile = true };

    private static (AnagraficheService, FakeRepo) Crea(params FunzioneUtente[] funzioni)
    {
        FakeFunzioniRepository.Funzioni = [.. funzioni];
        var repo = new FakeRepo();
        return (new AnagraficheService(repo, new FunzioniService(new FakeFunzioniRepository()), new Orologio()), repo);
    }

    private static Dictionary<string, JsonElement> Json(string json) =>
        JsonSerializer.Deserialize<Dictionary<string, JsonElement>>(json)!;

    [Fact]
    public async Task Elenco_solo_delle_anagrafiche_con_visualizza()
    {
        var (s, _) = Crea(F(1, null, "TipRifiuti"), F(2, null, "MarcheVe", vis: false), F(3, 1, "ModRif", mod: true));
        var lista = await s.DisponibiliAsync(7, 1);
        var tr = Assert.Single(lista);
        Assert.Equal("tipi-rifiuto", tr.Codice);
        Assert.Equal(new PermessiAnagrafica(true, false, true), tr.Permessi); // Modifica presa dalla funzione figlia
    }

    [Fact]
    public async Task Senza_permesso_403_e_codice_sconosciuto_404()
    {
        var (s, _) = Crea(F(1, null, "MarcheVe"));
        Assert.Equal(TipoErrore.NonAutorizzato, (await s.CercaAsync("tipi-rifiuto", null, 1, 50, 7, 1)).Errore);
        Assert.Equal(TipoErrore.NonTrovato, (await s.CercaAsync("non-esiste", null, 1, 50, 7, 1)).Errore);
        Assert.True((await s.CercaAsync("marche-veicoli", null, 1, 50, 7, 1)).Ok);
    }

    [Fact]
    public async Task Inserimento_e_modifica_richiedono_i_permessi_giusti()
    {
        var (s, repo) = Crea(F(1, null, "TipRifiuti", mod: true));
        var json = Json("""{"codice":" 15 01 ","descrizione":"Imballaggi","pericoloso":true,"ordine":"3"}""");

        Assert.Equal(TipoErrore.NonAutorizzato, (await s.SalvaAsync("tipi-rifiuto", null, json, 7, 1)).Errore);

        var ok = await s.SalvaAsync("tipi-rifiuto", 1, json, 7, 1);
        Assert.True(ok.Ok);
        Assert.Equal("15 01", repo.Salvati!.Colonne["CodiceRifiuto"]);
        Assert.Equal(true, repo.Salvati.Colonne["Pericoloso"]);
        Assert.Equal(3, repo.Salvati.Colonne["Ordine"]);
        Assert.Equal(false, repo.Salvati.Colonne["VisibileDaCLO"]);
        Assert.Equal(TipoErrore.NonTrovato, (await s.SalvaAsync("tipi-rifiuto", 2, json, 7, 1)).Errore);
    }

    [Fact]
    public async Task Validazione_obbligatori_tipi_e_riferimenti()
    {
        var (s, repo) = Crea(F(1, null, "ModelliVe", ins: true));

        var r = await s.SalvaAsync("modelli-veicoli", null, Json("""{"marca":8,"modello":""}"""), 7, 1);
        Assert.Equal(TipoErrore.NonValido, r.Errore);
        Assert.Contains("marca: elemento inesistente", r.Messaggio);
        Assert.Contains("modello: obbligatorio", r.Messaggio);

        Assert.Equal(TipoErrore.NonValido, (await s.SalvaAsync("modelli-veicoli", null, Json("""{"marca":"abc","modello":"Panda"}"""), 7, 1)).Errore);

        var ok = await s.SalvaAsync("modelli-veicoli", null, Json("""{"marca":5,"modello":"Panda"}"""), 7, 1);
        Assert.Equal(99, ok.Valore);
        Assert.Equal(5, repo.Salvati!.Colonne["IDMarcaVeicolo"]);
    }

    [Fact]
    public async Task Opzioni_permesse_a_chi_usa_l_anagrafica_come_riferimento()
    {
        var (s, _) = Crea(F(1, null, "ModelliVe"));
        Assert.True((await s.OpzioniAsync("marche-veicoli", 7, 1)).Ok);
        Assert.Equal(TipoErrore.NonAutorizzato, (await s.OpzioniAsync("tipi-rifiuto", 7, 1)).Errore);
    }

    [Fact]
    public void Il_menu_porta_le_anagrafiche_alla_nuova_pagina()
    {
        Assert.Equal("/anagrafiche/tipi-rifiuto", FunzioniService.Percorso(F(1, null, "TipRifiuti") with { LinkUrl = "Ricerche/ListeDinamiche.aspx" }));
        Assert.Null(FunzioniService.Percorso(F(1, null, "Altro") with { LinkUrl = "Ricerche/ListeDinamiche.aspx" }));
    }
}
