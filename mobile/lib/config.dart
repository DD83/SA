import 'dart:io' show Platform;

/// Indirizzo dell'API. Si imposta all'avvio con:
///   flutter run --dart-define=API_URL=https://api.esempio.it
/// Senza valore usa l'API locale (l'emulatore Android vede il Mac come 10.0.2.2).
String apiBaseUrl() {
  const fromEnv = String.fromEnvironment('API_URL');
  if (fromEnv.isNotEmpty) return fromEnv;
  return Platform.isAndroid ? 'http://10.0.2.2:5080' : 'http://localhost:5080';
}
