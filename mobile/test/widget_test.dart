import 'dart:convert';

import 'package:flutter_test/flutter_test.dart';
import 'package:http/http.dart' as http;
import 'package:http/testing.dart';
import 'package:material_ui/material_ui.dart';
import 'package:sapp/auth/auth_api.dart';
import 'package:sapp/auth/auth_controller.dart';
import 'package:sapp/auth/session_store.dart';
import 'package:sapp/main.dart';

http.Client fakeApi() => MockClient((req) async {
      if (req.url.path != '/api/auth/login') return http.Response('', 404);
      final body = jsonDecode(req.body) as Map<String, dynamic>;
      if (body['userName'] == 'mario' && body['password'] == 'Segreta1!') {
        return http.Response(
          jsonEncode({
            'token': 'tok',
            'expiresAt': DateTime.now().add(const Duration(hours: 1)).toIso8601String(),
            'benvenuto': false,
            'user': {
              'userName': 'mario',
              'nome': 'Mario',
              'cognome': 'Rossi',
              'codRuolo': 'OPE',
              'ruolo': 'Operatore',
              'siglaCommittente': 'PT',
              'idUtenteCommittente': 11,
            },
          }),
          200,
        );
      }
      return http.Response('', 401);
    });

Future<AuthController> pumpApp(WidgetTester tester, {SessionStore? store}) async {
  final auth = AuthController(AuthApi(fakeApi(), 'http://test'), store ?? MemorySessionStore());
  await auth.restore();
  await tester.pumpWidget(SaApp(auth: auth));
  return auth;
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

  testWidgets('login corretto porta alla home e logout torna al login', (tester) async {
    final store = MemorySessionStore();
    await pumpApp(tester, store: store);
    await tester.enterText(find.byKey(const Key('userName')), ' mario ');
    await tester.enterText(find.byKey(const Key('password')), 'Segreta1!');
    await tester.tap(find.byKey(const Key('loginButton')));
    await tester.pumpAndSettle();
    expect(find.text('Ciao Mario Rossi'), findsOneWidget);
    expect((await store.read())?.token, 'tok');

    await tester.tap(find.byKey(const Key('logoutButton')));
    await tester.pumpAndSettle();
    expect(find.byKey(const Key('loginButton')), findsOneWidget);
    expect(await store.read(), isNull);
  });

  testWidgets('la sessione salvata viene ripresa all\'avvio', (tester) async {
    final store = MemorySessionStore();
    final first = AuthController(AuthApi(fakeApi(), 'http://test'), store);
    await first.login('mario', 'Segreta1!');
    await pumpApp(tester, store: store);
    await tester.pumpAndSettle();
    expect(find.text('Ciao Mario Rossi'), findsOneWidget);
  });
}
