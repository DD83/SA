class Notifica {
  const Notifica({
    required this.idNotifica,
    required this.idOggetto,
    required this.tipoNotifica,
    required this.protocollo,
    this.descrizione,
    this.dataInserimento,
  });

  final int idNotifica;
  final int idOggetto;
  final String tipoNotifica;
  final String protocollo;
  final String? descrizione;
  final DateTime? dataInserimento;

  factory Notifica.fromJson(Map<String, dynamic> j) => Notifica(
        idNotifica: (j['idNotifica'] as num).toInt(),
        idOggetto: (j['idOggetto'] as num?)?.toInt() ?? 0,
        tipoNotifica: j['tipoNotifica'] as String? ?? '',
        protocollo: j['protocollo'] as String? ?? '',
        descrizione: j['descrizione'] as String?,
        dataInserimento: j['dataInserimento'] == null ? null : DateTime.tryParse(j['dataInserimento'] as String),
      );

  Map<String, dynamic> toJson() => {
        'idNotifica': idNotifica,
        'idOggetto': idOggetto,
        'tipoNotifica': tipoNotifica,
        'protocollo': protocollo,
        'descrizione': descrizione,
        'dataInserimento': dataInserimento?.toIso8601String(),
      };
}

/// Intervento preso in carico da questo dispositivo, con le tappe già segnate.
class InterventoAttivo {
  InterventoAttivo({required this.notifica, this.arrivo, this.termine, List<String>? fotoDaInviare, this.fotoInviate = 0})
      : fotoDaInviare = fotoDaInviare ?? [];

  final Notifica notifica;
  DateTime? arrivo;
  DateTime? termine;

  /// Foto scattate ma non ancora arrivate al server (percorsi sul telefono).
  final List<String> fotoDaInviare;
  int fotoInviate;

  bool get concluso => termine != null && fotoDaInviare.isEmpty;

  factory InterventoAttivo.fromJson(Map<String, dynamic> j) => InterventoAttivo(
        notifica: Notifica.fromJson(j['notifica'] as Map<String, dynamic>),
        arrivo: j['arrivo'] == null ? null : DateTime.parse(j['arrivo'] as String),
        termine: j['termine'] == null ? null : DateTime.parse(j['termine'] as String),
        fotoDaInviare: (j['fotoDaInviare'] as List<dynamic>? ?? []).cast<String>(),
        fotoInviate: (j['fotoInviate'] as num?)?.toInt() ?? 0,
      );

  Map<String, dynamic> toJson() => {
        'notifica': notifica.toJson(),
        'arrivo': arrivo?.toIso8601String(),
        'termine': termine?.toIso8601String(),
        'fotoDaInviare': fotoDaInviare,
        'fotoInviate': fotoInviate,
      };
}

class Coordinate {
  const Coordinate(this.latitudine, this.longitudine);
  final double latitudine;
  final double longitudine;
}
