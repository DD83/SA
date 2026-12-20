import 'package:http/http.dart' as http;
import 'package:material_ui/material_ui.dart';

import 'auth/auth_api.dart';
import 'auth/auth_controller.dart';
import 'auth/session_store.dart';
import 'config.dart';
import 'screens/home_screen.dart';
import 'screens/login_screen.dart';

void main() {
  WidgetsFlutterBinding.ensureInitialized();
  final auth = AuthController(AuthApi(http.Client(), apiBaseUrl()), SecureSessionStore())..restore();
  runApp(SaApp(auth: auth));
}

class SaApp extends StatelessWidget {
  const SaApp({super.key, required this.auth});

  final AuthController auth;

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
          return auth.isAuthenticated ? HomeScreen(auth: auth) : LoginScreen(auth: auth);
        },
      ),
    );
  }
}
