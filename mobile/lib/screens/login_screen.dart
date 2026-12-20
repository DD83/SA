import 'package:material_ui/material_ui.dart';

import '../auth/auth_controller.dart';
import '../auth/models.dart';

class LoginScreen extends StatefulWidget {
  const LoginScreen({super.key, required this.auth});

  final AuthController auth;

  @override
  State<LoginScreen> createState() => _LoginScreenState();
}

class _LoginScreenState extends State<LoginScreen> {
  final _formKey = GlobalKey<FormState>();
  final _user = TextEditingController();
  final _password = TextEditingController();
  bool _loading = false;
  String? _error;

  @override
  void dispose() {
    _user.dispose();
    _password.dispose();
    super.dispose();
  }

  Future<void> _submit() async {
    if (_loading || !_formKey.currentState!.validate()) return;
    setState(() {
      _loading = true;
      _error = null;
    });
    try {
      await widget.auth.login(_user.text, _password.text);
    } on LoginException catch (e) {
      if (!mounted) return;
      setState(() {
        _loading = false;
        _error = switch (e.error) {
          LoginError.invalidCredentials => 'Nome utente o password non corretti.',
          LoginError.tooManyAttempts => 'Troppi tentativi. Riprova tra un minuto.',
          LoginError.unreachable => 'Servizio non raggiungibile. Controlla la connessione.',
        };
      });
    }
  }

  String? _required(String? v, String message) => (v == null || v.trim().isEmpty) ? message : null;

  @override
  Widget build(BuildContext context) {
    final theme = Theme.of(context);
    return Scaffold(
      body: SafeArea(
        child: Center(
          child: SingleChildScrollView(
            padding: const EdgeInsets.all(24),
            child: ConstrainedBox(
              constraints: const BoxConstraints(maxWidth: 400),
              child: Form(
                key: _formKey,
                child: AutofillGroup(
                  child: Column(
                    crossAxisAlignment: CrossAxisAlignment.stretch,
                    children: [
                      Text('SA', style: theme.textTheme.displaySmall?.copyWith(color: theme.colorScheme.primary)),
                      const SizedBox(height: 4),
                      Text('Accedi con le tue credenziali', style: theme.textTheme.bodyMedium),
                      const SizedBox(height: 32),
                      TextFormField(
                        key: const Key('userName'),
                        controller: _user,
                        decoration: const InputDecoration(labelText: 'Nome utente', border: OutlineInputBorder()),
                        autofillHints: const [AutofillHints.username],
                        textInputAction: TextInputAction.next,
                        validator: (v) => _required(v, 'Inserisci il nome utente.'),
                      ),
                      const SizedBox(height: 16),
                      TextFormField(
                        key: const Key('password'),
                        controller: _password,
                        obscureText: true,
                        decoration: const InputDecoration(labelText: 'Password', border: OutlineInputBorder()),
                        autofillHints: const [AutofillHints.password],
                        onFieldSubmitted: (_) => _submit(),
                        validator: (v) => (v == null || v.isEmpty) ? 'Inserisci la password.' : null,
                      ),
                      if (_error != null) ...[
                        const SizedBox(height: 16),
                        Text(_error!, key: const Key('loginError'), style: TextStyle(color: theme.colorScheme.error)),
                      ],
                      const SizedBox(height: 24),
                      FilledButton(
                        key: const Key('loginButton'),
                        onPressed: _loading ? null : _submit,
                        child: Padding(
                          padding: const EdgeInsets.symmetric(vertical: 12),
                          child: Text(_loading ? 'Accesso in corso…' : 'Accedi'),
                        ),
                      ),
                    ],
                  ),
                ),
              ),
            ),
          ),
        ),
      ),
    );
  }
}
