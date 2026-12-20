import '../api/api_client.dart';
import 'modelli.dart';

class InterventiApi {
  InterventiApi(this._api);
  final ApiClient _api;

  Future<List<Notifica>> notifiche() async {
    final list = await _api.get('/api/interventi/notifiche') as List<dynamic>;
    return list.map((e) => Notifica.fromJson(e as Map<String, dynamic>)).toList();
  }

  Future<void> prendiInCarico(int idNotifica, String dispositivo) =>
      _api.post('/api/interventi/notifiche/$idNotifica/presa-in-carico', {'dispositivo': dispositivo});

  Future<void> annullaPresaInCarico(int idNotifica) =>
      _api.delete('/api/interventi/notifiche/$idNotifica/presa-in-carico');

  Future<void> arrivo(String protocollo, DateTime quando, Coordinate? pos) =>
      _api.post('/api/interventi/arrivo', _tappa(protocollo, quando, pos));

  Future<void> termineLavori(String protocollo, DateTime quando, Coordinate? pos) =>
      _api.post('/api/interventi/termine-lavori', _tappa(protocollo, quando, pos));

  Future<void> caricaFoto(String protocollo, String percorso) =>
      _api.postFile('/api/allegati/sversamento', {'protocollo': protocollo}, percorso);

  static Map<String, dynamic> _tappa(String protocollo, DateTime quando, Coordinate? pos) => {
        'protocollo': protocollo,
        // Ora locale del dispositivo, senza fuso: come la salvava la vecchia app.
        'quando': _locale(quando),
        'latitudine': pos?.latitudine,
        'longitudine': pos?.longitudine,
      };

  static String _locale(DateTime d) {
    String two(int n) => n.toString().padLeft(2, '0');
    return '${d.year}-${two(d.month)}-${two(d.day)}T${two(d.hour)}:${two(d.minute)}:${two(d.second)}';
  }
}
