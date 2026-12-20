import 'dart:convert';
import 'dart:math';

import 'package:shared_preferences/shared_preferences.dart';

import 'modelli.dart';

/// Dati che restano sul telefono: identificativo del dispositivo e interventi presi in carico.
abstract class ArchivioLocale {
  Future<String> idDispositivo();
  Future<List<InterventoAttivo>> interventi();
  Future<void> salvaInterventi(List<InterventoAttivo> lista);
}

class ArchivioPreferenze implements ArchivioLocale {
  static const _kDispositivo = 'sa.idDispositivo';
  static const _kInterventi = 'sa.interventi';

  @override
  Future<String> idDispositivo() async {
    final p = await SharedPreferences.getInstance();
    var id = p.getString(_kDispositivo);
    if (id == null) {
      final r = Random.secure();
      id = 'SAPP-${List.generate(12, (_) => r.nextInt(16).toRadixString(16)).join().toUpperCase()}';
      await p.setString(_kDispositivo, id);
    }
    return id;
  }

  @override
  Future<List<InterventoAttivo>> interventi() async {
    final raw = (await SharedPreferences.getInstance()).getString(_kInterventi);
    if (raw == null) return [];
    try {
      return (jsonDecode(raw) as List<dynamic>)
          .map((e) => InterventoAttivo.fromJson(e as Map<String, dynamic>))
          .toList();
    } catch (_) {
      return [];
    }
  }

  @override
  Future<void> salvaInterventi(List<InterventoAttivo> lista) async =>
      (await SharedPreferences.getInstance()).setString(_kInterventi, jsonEncode(lista.map((e) => e.toJson()).toList()));
}

class ArchivioMemoria implements ArchivioLocale {
  List<InterventoAttivo> _lista = [];

  @override
  Future<String> idDispositivo() async => 'TEST-DEVICE';

  @override
  Future<List<InterventoAttivo>> interventi() async => List.of(_lista);

  @override
  Future<void> salvaInterventi(List<InterventoAttivo> lista) async => _lista = List.of(lista);
}
