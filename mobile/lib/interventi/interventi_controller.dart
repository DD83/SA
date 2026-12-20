import 'dart:async';

import 'package:flutter/foundation.dart';

import '../api/api_client.dart';
import 'archivio_locale.dart';
import 'interventi_api.dart';
import 'modelli.dart';
import 'foto.dart';
import 'posizione.dart';

/// Stato della schermata interventi: nuove notifiche dal server e interventi presi in carico.
class InterventiController extends ChangeNotifier {
  InterventiController(this._api, this._archivio, this._posizione, {ScattaFoto? scattaFoto, DateTime Function()? adesso})
      : _scattaFoto = scattaFoto ?? scattaFotoFotocamera,
        _adesso = adesso ?? DateTime.now;

  final InterventiApi _api;
  final ArchivioLocale _archivio;
  final LeggiPosizione _posizione;
  final ScattaFoto _scattaFoto;
  final DateTime Function() _adesso;

  List<Notifica> nuove = [];
  List<InterventoAttivo> attivi = [];
  bool caricamento = false;
  String? errore;
  Timer? _timer;

  /// Carica i dati e controlla nuove notifiche ogni [intervallo] (le notifiche push del vecchio sistema non funzionano più).
  Future<void> avvia({Duration intervallo = const Duration(minutes: 1)}) async {
    attivi = await _archivio.interventi();
    await aggiorna();
    _timer?.cancel();
    _timer = Timer.periodic(intervallo, (_) => aggiorna());
  }

  Future<void> aggiorna() async {
    caricamento = true;
    notifyListeners();
    try {
      nuove = await _api.notifiche();
      errore = null;
    } on ApiException catch (e) {
      errore = e.message;
    } finally {
      caricamento = false;
      notifyListeners();
    }
  }

  Future<String?> prendiInCarico(Notifica n) => _esegui(() async {
        await _api.prendiInCarico(n.idNotifica, await _archivio.idDispositivo());
        nuove.removeWhere((x) => x.idNotifica == n.idNotifica);
        attivi.insert(0, InterventoAttivo(notifica: n));
        await _archivio.salvaInterventi(attivi);
      });

  Future<String?> rilascia(InterventoAttivo i) => _esegui(() async {
        await _api.annullaPresaInCarico(i.notifica.idNotifica);
        attivi.remove(i);
        await _archivio.salvaInterventi(attivi);
        await aggiorna();
      });

  Future<String?> segnaArrivo(InterventoAttivo i) => _esegui(() async {
        final ora = _adesso();
        await _api.arrivo(i.notifica.protocollo, ora, await _posizione());
        i.arrivo = ora;
        await _archivio.salvaInterventi(attivi);
      });

  Future<String?> segnaTermine(InterventoAttivo i) => _esegui(() async {
        final ora = _adesso();
        await _api.termineLavori(i.notifica.protocollo, ora, await _posizione());
        i.termine = ora;
        await _archivio.salvaInterventi(attivi);
      });

  /// Scatta una foto e la invia. Senza rete la foto resta in coda e si può reinviare dopo.
  Future<String?> scattaEInvia(InterventoAttivo i) async {
    final percorso = await _scattaFoto();
    if (percorso == null) return 'Nessuna foto scattata.';
    i.fotoDaInviare.add(percorso);
    await _archivio.salvaInterventi(attivi);
    return inviaFotoInSospeso(i);
  }

  Future<String?> inviaFotoInSospeso(InterventoAttivo i) async {
    String? errore;
    for (final percorso in List.of(i.fotoDaInviare)) {
      try {
        await _api.caricaFoto(i.notifica.protocollo, percorso);
        i.fotoDaInviare.remove(percorso);
        i.fotoInviate++;
      } on ApiException catch (e) {
        if (e.isRete) {
          errore = 'Nessuna rete: ${i.fotoDaInviare.length} foto restano da inviare.';
          break;
        }
        // Errore definitivo (es. file non valido): la foto viene scartata.
        i.fotoDaInviare.remove(percorso);
        errore = e.message;
      }
    }
    await _archivio.salvaInterventi(attivi);
    notifyListeners();
    return errore;
  }

  /// Toglie dalla lista gli interventi conclusi.
  Future<void> archiviaConclusi() async {
    attivi.removeWhere((i) => i.concluso);
    await _archivio.salvaInterventi(attivi);
    notifyListeners();
  }

  /// Restituisce il messaggio d'errore, o null se tutto è andato bene.
  Future<String?> _esegui(Future<void> Function() azione) async {
    try {
      await azione();
      return null;
    } on ApiException catch (e) {
      return e.message;
    } finally {
      notifyListeners();
    }
  }

  @override
  void dispose() {
    _timer?.cancel();
    super.dispose();
  }
}
