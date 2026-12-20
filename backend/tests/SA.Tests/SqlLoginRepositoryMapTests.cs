using SA.Infrastructure.Auth;

namespace SA.Tests;

public class SqlLoginRepositoryMapTests
{
    [Fact]
    public void Mappa_le_colonne_di_up_Login_gestendo_i_null()
    {
        var row = new Dictionary<string, object?>
        {
            ["IDUtente"] = 5, ["Nome"] = "Ana", ["Cognome"] = "Silva", ["IDRuolo"] = 3,
            ["Interno"] = DBNull.Value, ["IDCommittente"] = 9, ["IDUtenteCommittente"] = 42,
            ["Sigla"] = "PT", ["IDDominio"] = DBNull.Value, ["CodRuolo"] = "OPE",
            ["Ruolo"] = "Operatore", ["Benvenuto"] = true,
        };

        var u = SqlLoginRepository.Map(row, "ana");

        Assert.Equal(5, u.IdUtente);
        Assert.False(u.Interno);
        Assert.Null(u.IdDominio);
        Assert.Equal("PT", u.SiglaCommittente);
        Assert.True(u.Benvenuto);
    }

    [Fact]
    public void Nomi_colonna_non_sensibili_alle_maiuscole()
    {
        var row = new Dictionary<string, object?>
        {
            ["idutente"] = 1, ["idruolo"] = 1, ["idcommittente"] = 1, ["idutentecommittente"] = 1,
            ["iddominio"] = 4, ["interno"] = 1,
        };
        var u = SqlLoginRepository.Map(row, "x");
        Assert.Equal(4, u.IdDominio);
        Assert.True(u.Interno);
    }
}
