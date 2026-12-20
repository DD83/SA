import 'package:geolocator/geolocator.dart';

import 'modelli.dart';

/// Legge la posizione GPS. Restituisce null se il GPS è spento o il permesso è negato:
/// la tappa viene registrata comunque, senza coordinate.
typedef LeggiPosizione = Future<Coordinate?> Function();

Future<Coordinate?> leggiPosizioneGps() async {
  try {
    if (!await Geolocator.isLocationServiceEnabled()) return null;
    var perm = await Geolocator.checkPermission();
    if (perm == LocationPermission.denied) perm = await Geolocator.requestPermission();
    if (perm == LocationPermission.denied || perm == LocationPermission.deniedForever) return null;
    final p = await Geolocator.getCurrentPosition(
      locationSettings: const LocationSettings(accuracy: LocationAccuracy.high, timeLimit: Duration(seconds: 20)),
    );
    return Coordinate(p.latitude, p.longitude);
  } catch (_) {
    return null;
  }
}
