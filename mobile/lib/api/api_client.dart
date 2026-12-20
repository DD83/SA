import 'dart:async';
import 'dart:convert';

import 'package:http/http.dart' as http;

/// Errore restituito dall'API, con il messaggio da mostrare all'operatore.
class ApiException implements Exception {
  const ApiException(this.statusCode, this.message);
  final int statusCode;
  final String message;

  bool get isUnauthorized => statusCode == 401;

  @override
  String toString() => message;
}

/// Client HTTP verso la nuova API: aggiunge il token e traduce gli errori.
class ApiClient {
  ApiClient(this._client, this._baseUrl, {required this.token, required this.onUnauthorized});

  final http.Client _client;
  final String _baseUrl;
  final String? Function() token;
  final void Function() onUnauthorized;

  Future<dynamic> get(String path) => _send('GET', path);
  Future<dynamic> post(String path, [Object? body]) => _send('POST', path, body);
  Future<dynamic> delete(String path) => _send('DELETE', path);

  Future<dynamic> _send(String method, String path, [Object? body]) async {
    final req = http.Request(method, Uri.parse('$_baseUrl$path'));
    final t = token();
    if (t != null) req.headers['Authorization'] = 'Bearer $t';
    if (body != null) {
      req.headers['Content-Type'] = 'application/json';
      req.body = jsonEncode(body);
    }

    final http.Response res;
    try {
      res = await http.Response.fromStream(await _client.send(req).timeout(const Duration(seconds: 30)));
    } on Exception {
      throw const ApiException(0, 'Servizio non raggiungibile. Controlla la connessione.');
    }

    if (res.statusCode == 401) {
      onUnauthorized();
      throw const ApiException(401, 'Sessione scaduta. Accedi di nuovo.');
    }
    if (res.statusCode >= 400) {
      throw ApiException(res.statusCode, _messaggio(res));
    }
    return res.body.isEmpty ? null : jsonDecode(res.body);
  }

  static String _messaggio(http.Response res) {
    try {
      final j = jsonDecode(res.body);
      if (j is Map && j['title'] is String) return j['title'] as String;
    } catch (_) {}
    return 'Errore del servizio (${res.statusCode}).';
  }
}
