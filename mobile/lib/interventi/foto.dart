import 'dart:io';

import 'package:image_picker/image_picker.dart';
import 'package:path_provider/path_provider.dart';

/// Scatta una foto e restituisce il percorso del file salvato nella memoria dell'app (null se annullata).
typedef ScattaFoto = Future<String?> Function();

Future<String?> scattaFotoFotocamera() async {
  final foto = await ImagePicker().pickImage(source: ImageSource.camera, imageQuality: 80, maxWidth: 2560);
  if (foto == null) return null;
  // Copia la foto in una cartella dell'app, così resta disponibile finché non viene inviata.
  final dir = Directory('${(await getApplicationDocumentsDirectory()).path}/foto_da_inviare');
  await dir.create(recursive: true);
  final dest = '${dir.path}/${DateTime.now().millisecondsSinceEpoch}.jpg';
  await File(foto.path).copy(dest);
  return dest;
}
