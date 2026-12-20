import 'package:material_ui/material_ui.dart';

import '../auth/auth_controller.dart';

class HomeScreen extends StatelessWidget {
  const HomeScreen({super.key, required this.auth});

  final AuthController auth;

  @override
  Widget build(BuildContext context) {
    final user = auth.session!.user;
    return Scaffold(
      appBar: AppBar(
        title: const Text('SA'),
        actions: [
          IconButton(
            key: const Key('logoutButton'),
            tooltip: 'Esci',
            icon: const Icon(Icons.logout),
            onPressed: auth.logout,
          ),
        ],
      ),
      body: Padding(
        padding: const EdgeInsets.all(24),
        child: Column(
          crossAxisAlignment: CrossAxisAlignment.start,
          children: [
            Text('Ciao ${user.nome} ${user.cognome}', style: Theme.of(context).textTheme.headlineSmall),
            const SizedBox(height: 8),
            Text('${user.ruolo} · ${user.siglaCommittente}'),
            const SizedBox(height: 24),
            const Text('Qui arriveranno interventi, sversamenti e moduli CAI.'),
          ],
        ),
      ),
    );
  }
}
