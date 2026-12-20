import 'package:flutter/foundation.dart';

import 'auth_api.dart';
import 'models.dart';
import 'session_store.dart';

class AuthController extends ChangeNotifier {
  AuthController(this._api, this._store);

  final AuthApi _api;
  final SessionStore _store;

  Session? _session;
  bool _ready = false;

  Session? get session => _session;
  bool get isReady => _ready;
  bool get isAuthenticated => _session != null && !_session!.isExpired;

  /// Recupera la sessione salvata all'avvio dell'app.
  Future<void> restore() async {
    final saved = await _store.read();
    _session = (saved != null && !saved.isExpired) ? saved : null;
    if (saved != null && _session == null) await _store.clear();
    _ready = true;
    notifyListeners();
  }

  /// Lancia [LoginException] se il login non riesce.
  Future<void> login(String userName, String password) async {
    final session = await _api.login(
      userName.trim(),
      password,
      // Come il vecchio sistema: ricorda l'ultimo committente usato.
      idUtenteCommittente: _session?.user.idUtenteCommittente,
    );
    await _store.write(session);
    _session = session;
    notifyListeners();
  }

  Future<void> logout() async {
    await _store.clear();
    _session = null;
    notifyListeners();
  }
}
