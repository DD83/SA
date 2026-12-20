namespace SA.Application.Common;

/// <summary>
/// Ora "locale" con cui il database salva le date. Il vecchio sistema sottraeva a mano
/// le ore di fuso (impostazione "Fuso"); qui si usa il fuso orario configurato.
/// </summary>
public interface IOrologio
{
    DateTime OraLocale();
}

public sealed class Orologio(TimeProvider time, TimeZoneInfo fuso) : IOrologio
{
    public DateTime OraLocale() => TimeZoneInfo.ConvertTime(time.GetUtcNow(), fuso).DateTime;
}
