import 'dart:io';

import 'package:flutter_test/flutter_test.dart';
import 'package:http/http.dart' as http;
import 'package:http/testing.dart';
import 'package:sapp/api/api_client.dart';
import 'package:sapp/interventi/archivio_locale.dart';
import 'package:sapp/interventi/interventi_api.dart';
import 'package:sapp/interventi/interventi_controller.dart';
import 'package:sapp/interventi/modelli.dart';

void main() {
  late Directory tmp;
  setUp(() => tmp = Directory.systemTemp.createTempSync('foto'));
  tearDown(() => tmp.deleteSync(recursive: true));

  test('foto senza rete resta in coda e viene inviata al nuovo tentativo', () async {
    var reteGiu = true;
    final ricevute = <String>[];
    final client = MockClient((req) async {
      if (reteGiu) throw const SocketException('offline');
      final body = String.fromCharCodes(req.bodyBytes);
      ricevute.add('${req.url.path} ${req.headers['content-type']!.split(';').first} '
          '${body.contains('name="protocollo"\r\n\r\nPT-1') ? 'PT-1' : '?'}');
      return http.Response('{"idRisorsa":1000}', 200);
    });
    final api = ApiClient(client, 'http://test', token: () => 'tok', onUnauthorized: () {});
    final foto = File('${tmp.path}/a.jpg')..writeAsBytesSync([1, 2, 3]);
    final archivio = ArchivioMemoria();
    final c = InterventiController(InterventiApi(api), archivio, () async => null, scattaFoto: () async => foto.path);
    final i = InterventoAttivo(
      notifica: const Notifica(idNotifica: 5, idOggetto: 900, tipoNotifica: 'sversamento', protocollo: 'PT-1'),
    );
    c.attivi = [i];

    final errore = await c.scattaEInvia(i);
    expect(errore, contains('Nessuna rete'));
    expect(i.fotoDaInviare, [foto.path]);
    expect((await archivio.interventi()).single.fotoDaInviare, hasLength(1));

    reteGiu = false;
    expect(await c.inviaFotoInSospeso(i), isNull);
    expect(i.fotoDaInviare, isEmpty);
    expect(i.fotoInviate, 1);
    expect(ricevute, ['/api/allegati/sversamento multipart/form-data PT-1']);
  });

  test('foto rifiutata dal server viene scartata con il messaggio', () async {
    final client = MockClient((_) async => http.Response('{"title":"Sono ammessi solo file JPG, PNG o PDF."}', 422));
    final api = ApiClient(client, 'http://test', token: () => 'tok', onUnauthorized: () {});
    final foto = File('${tmp.path}/b.jpg')..writeAsBytesSync([1]);
    final c = InterventiController(InterventiApi(api), ArchivioMemoria(), () async => null, scattaFoto: () async => foto.path);
    final i = InterventoAttivo(
      notifica: const Notifica(idNotifica: 5, idOggetto: 900, tipoNotifica: 'sversamento', protocollo: 'PT-1'),
    );
    c.attivi = [i];

    expect(await c.scattaEInvia(i), 'Sono ammessi solo file JPG, PNG o PDF.');
    expect(i.fotoDaInviare, isEmpty);
    expect(i.fotoInviate, 0);
  });
}
