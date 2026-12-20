import 'dart:async';
import 'dart:convert';

import 'package:http/http.dart' as http;

import 'models.dart';

/// Chiamate di autenticazione verso la nuova API (/api/auth/...).
class AuthApi {
  AuthApi(this._client, this._baseUrl);

  final http.Client _client;
  final String _baseUrl;

  Future<Session> login(String userName, String password, {int? idUtenteCommittente}) async {
    final http.Response res;
    try {
      res = await _client
          .post(
            Uri.parse('$_baseUrl/api/auth/login'),
            headers: {'Content-Type': 'application/json'},
            body: jsonEncode({
              'userName': userName,
              'password': password,
              'idUtenteCommittente': idUtenteCommittente,
            }),
          )
          .timeout(const Duration(seconds: 20));
    } on Exception {
      throw const LoginException(LoginError.unreachable);
    }

    switch (res.statusCode) {
      case 200:
        return Session.fromJson(jsonDecode(res.body) as Map<String, dynamic>);
      case 401:
        throw const LoginException(LoginError.invalidCredentials);
      case 429:
        throw const LoginException(LoginError.tooManyAttempts);
      default:
        throw const LoginException(LoginError.unreachable);
    }
  }
}
