import 'package:http/http.dart' as http;
import 'package:material_ui/material_ui.dart';

import 'api/api_client.dart';
import 'auth/auth_api.dart';
import 'auth/auth_controller.dart';
import 'auth/session_store.dart';
import 'config.dart';
import 'interventi/archivio_locale.dart';
import 'interventi/interventi_api.dart';
import 'interventi/interventi_controller.dart';
import 'interventi/posizione.dart';
import 'screens/home_screen.dart';
import 'screens/login_screen.dart';

void main() {
  WidgetsFlutterBinding.ensureInitialized();
  final client = http.Client();
  final baseUrl = apiBaseUrl();
  final auth = AuthController(AuthApi(client, baseUrl), SecureSessionStore())..restore();
  final api = ApiClient(client, baseUrl, token: () => auth.session?.token, onUnauthorized: auth.logout);
  runApp(SaApp(
    auth: auth,
    creaInterventi: () => InterventiController(InterventiApi(api), ArchivioPreferenze(), leggiPosizioneGps),
  ));
}

class SaApp extends StatelessWidget {
  const SaApp({super.key, required this.auth, required this.creaInterventi});

  final AuthController auth;
  final InterventiController Function() creaInterventi;

  @override
  Widget build(BuildContext context) {
    return MaterialApp(
      title: 'SA',
      debugShowCheckedModeBanner: false,
      theme: ThemeData(colorScheme: ColorScheme.fromSeed(seedColor: const Color(0xFF12355B))),
      home: ListenableBuilder(
        listenable: auth,
        builder: (context, _) {
          if (!auth.isReady) {
            return const Scaffold(body: Center(child: CircularProgressIndicator()));
          }
          return auth.isAuthenticated
              ? HomeScreen(auth: auth, creaInterventi: creaInterventi)
              : LoginScreen(auth: auth);
        },
      ),
    );
  }
}
