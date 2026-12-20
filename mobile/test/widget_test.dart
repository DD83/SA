import 'dart:convert';

import 'package:flutter_test/flutter_test.dart';
import 'package:http/http.dart' as http;
import 'package:http/testing.dart';
import 'package:material_ui/material_ui.dart';
import 'package:sapp/api/api_client.dart';
import 'package:sapp/auth/auth_api.dart';
import 'package:sapp/auth/auth_controller.dart';
import 'package:sapp/auth/session_store.dart';
import 'package:sapp/interventi/archivio_locale.dart';
import 'package:sapp/interventi/interventi_api.dart';
import 'package:sapp/interventi/interventi_controller.dart';
import 'package:sapp/interventi/modelli.dart';
import 'package:sapp/main.dart';

/// Finto server: login, notifiche e tappe dell'intervento.
class FakeServer {
  final chiamate = <String>[];
  bool presa = false;

  late final http.Client client = MockClient((req) async {
    chiamate.add('${req.method} ${req.url.path}${req.body.isEmpty ? '' : ' ${req.body}'}');
    final auth = req.headers['Authorization'];
    switch (req.url.path) {
      case '/api/auth/login':
        final body = jsonDecode(req.body) as Map<String, dynamic>;
        if (body['userName'] == 'mario' && body['password'] == 'Segreta1!') {
          return http.Response(
            jsonEncode({
              'token': 'tok',
              'expiresAt': DateTime.now().add(const Duration(hours: 1)).toIso8601String(),
              'benvenuto': false,
              'user': {'userName': 'mario', 'nome': 'Mario', 'cognome': 'Rossi', 'idUtenteCommittente': 11},
            }),
            200,
          );
        }
        return http.Response('', 401);
      case '/api/interventi/notifiche':
        if (auth != 'Bearer tok') return http.Response('', 401);
        return http.Response(
          jsonEncode(presa
              ? []
              : [
                  {'idNotifica': 5, 'idOggetto': 900, 'tipoNotifica': 'sversamento', 'protocollo': 'PT-1', 'descrizione': 'Lisboa A1'},
                ]),
          200,
        );
      case '/api/interventi/notifiche/5/presa-in-carico':
        presa = true;
        return http.Response('', 204);
      case '/api/interventi/arrivo':
        return http.Response('', 204);
      case '/api/interventi/termine-lavori':
        return http.Response(jsonEncode({'title': 'La pratica ha più di 30 giorni e non è più modificabile.'}), 403);
    }
    return http.Response('', 404);
  });
}

Future<(AuthController, FakeServer)> pumpApp(WidgetTester tester, {SessionStore? store}) async {
  final server = FakeServer();
  final auth = AuthController(AuthApi(server.client, 'http://test'), store ?? MemorySessionStore());
  final api = ApiClient(server.client, 'http://test', token: () => auth.session?.token, onUnauthorized: auth.logout);
  await auth.restore();
  await tester.pumpWidget(SaApp(
    auth: auth,
    creaInterventi: () => InterventiController(
      InterventiApi(api),
      ArchivioMemoria(),
      () async => const Coordinate(38.72, -9.14),
      adesso: () => DateTime(2026, 12, 20, 9, 30),
    ),
  ));
  return (auth, server);
}

Future<void> login(WidgetTester tester) async {
  await tester.enterText(find.byKey(const Key('userName')), ' mario ');
  await tester.enterText(find.byKey(const Key('password')), 'Segreta1!');
  await tester.tap(find.byKey(const Key('loginButton')));
  await tester.pumpAndSettle();
}

void main() {
  testWidgets('campi vuoti mostrano gli errori di validazione', (tester) async {
    await pumpApp(tester);
    await tester.tap(find.byKey(const Key('loginButton')));
    await tester.pump();
    expect(find.text('Inserisci il nome utente.'), findsOneWidget);
    expect(find.text('Inserisci la password.'), findsOneWidget);
  });

  testWidgets('password errata mostra il messaggio', (tester) async {
    await pumpApp(tester);
    await tester.enterText(find.byKey(const Key('userName')), 'mario');
    await tester.enterText(find.byKey(const Key('password')), 'sbagliata');
    await tester.tap(find.byKey(const Key('loginButton')));
    await tester.pumpAndSettle();
    expect(find.text('Nome utente o password non corretti.'), findsOneWidget);
  });

  testWidgets('login corretto mostra gli interventi e logout torna al login', (tester) async {
    final store = MemorySessionStore();
    await pumpApp(tester, store: store);
    await login(tester);
    expect(find.text('Mario Rossi'), findsOneWidget);
    expect(find.text('Protocollo PT-1'), findsOneWidget);
    expect((await store.read())?.token, 'tok');

    await tester.tap(find.byKey(const Key('logoutButton')));
    await tester.pumpAndSettle();
    expect(find.byKey(const Key('loginButton')), findsOneWidget);
    expect(await store.read(), isNull);
  });

  testWidgets('la sessione salvata viene ripresa all\'avvio', (tester) async {
    final store = MemorySessionStore();
    await AuthController(AuthApi(FakeServer().client, 'http://test'), store).login('mario', 'Segreta1!');
    await pumpApp(tester, store: store);
    await tester.pumpAndSettle();
    expect(find.text('Mario Rossi'), findsOneWidget);
  });

  testWidgets('presa in carico, arrivo con GPS ed errore del server sulla fine lavori', (tester) async {
    final (_, server) = await pumpApp(tester);
    await login(tester);

    await tester.tap(find.byKey(const Key('nuova-5')));
    await tester.pumpAndSettle();
    await tester.tap(find.text('Prendi in carico'));
    await tester.pumpAndSettle();
    expect(server.chiamate, contains('POST /api/interventi/notifiche/5/presa-in-carico {"dispositivo":"TEST-DEVICE"}'));
    expect(find.byKey(const Key('nuova-5')), findsNothing);
    expect(find.byKey(const Key('attivo-5')), findsOneWidget);

    await tester.tap(find.byKey(const Key('arrivo-5')));
    await tester.pumpAndSettle();
    expect(
      server.chiamate,
      contains('POST /api/interventi/arrivo {"protocollo":"PT-1","quando":"2026-12-20T09:30:00","latitudine":38.72,"longitudine":-9.14}'),
    );
    expect(find.text('Arrivo 09:30'), findsOneWidget);

    await tester.tap(find.byKey(const Key('termine-5')));
    await tester.pumpAndSettle();
    expect(find.text('La pratica ha più di 30 giorni e non è più modificabile.'), findsOneWidget);
    expect(find.byKey(const Key('termine-5')), findsOneWidget);
  });
}
