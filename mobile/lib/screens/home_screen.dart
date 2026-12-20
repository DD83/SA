import 'package:material_ui/material_ui.dart';

import '../auth/auth_controller.dart';
import '../interventi/interventi_controller.dart';
import '../interventi/modelli.dart';

class HomeScreen extends StatefulWidget {
  const HomeScreen({super.key, required this.auth, required this.creaInterventi});

  final AuthController auth;
  final InterventiController Function() creaInterventi;

  @override
  State<HomeScreen> createState() => _HomeScreenState();
}

class _HomeScreenState extends State<HomeScreen> {
  late final InterventiController _c = widget.creaInterventi()..avvia();

  @override
  void dispose() {
    _c.dispose();
    super.dispose();
  }

  Future<void> _azione(Future<String?> Function() f, String ok) async {
    final errore = await f();
    if (!mounted) return;
    ScaffoldMessenger.of(context)
      ..hideCurrentSnackBar()
      ..showSnackBar(SnackBar(content: Text(errore ?? ok)));
  }

  Future<void> _confermaPresa(Notifica n) async {
    final si = await showDialog<bool>(
      context: context,
      builder: (ctx) => AlertDialog(
        title: Text('Intervento ${n.protocollo}'),
        content: Text(n.descrizione ?? ''),
        actions: [
          TextButton(onPressed: () => Navigator.pop(ctx, false), child: const Text('Annulla')),
          FilledButton(onPressed: () => Navigator.pop(ctx, true), child: const Text('Prendi in carico')),
        ],
      ),
    );
    if (si == true) await _azione(() => _c.prendiInCarico(n), 'Intervento preso in carico.');
  }

  @override
  Widget build(BuildContext context) {
    final user = widget.auth.session!.user;
    return Scaffold(
      appBar: AppBar(
        title: Text('${user.nome} ${user.cognome}'),
        actions: [
          IconButton(
            key: const Key('logoutButton'),
            tooltip: 'Esci',
            icon: const Icon(Icons.logout),
            onPressed: widget.auth.logout,
          ),
        ],
      ),
      body: ListenableBuilder(
        listenable: _c,
        builder: (context, _) => RefreshIndicator(
          onRefresh: _c.aggiorna,
          child: ListView(
            padding: const EdgeInsets.all(12),
            children: [
              if (_c.errore != null)
                Card(
                  color: Theme.of(context).colorScheme.errorContainer,
                  child: ListTile(leading: const Icon(Icons.wifi_off), title: Text(_c.errore!)),
                ),
              _Titolo('Nuovi interventi', _c.nuove.length),
              if (_c.nuove.isEmpty)
                Padding(
                  padding: const EdgeInsets.all(16),
                  child: Text(_c.caricamento ? 'Caricamento…' : 'Nessun nuovo intervento.'),
                ),
              for (final n in _c.nuove)
                Card(
                  key: Key('nuova-${n.idNotifica}'),
                  child: ListTile(
                    leading: const Icon(Icons.notification_important),
                    title: Text('Protocollo ${n.protocollo}'),
                    subtitle: Text(n.descrizione ?? ''),
                    trailing: const Icon(Icons.chevron_right),
                    onTap: () => _confermaPresa(n),
                  ),
                ),
              const SizedBox(height: 16),
              _Titolo('In corso', _c.attivi.length),
              for (final i in _c.attivi) _CardIntervento(intervento: i, stato: this),
              if (_c.attivi.any((i) => i.concluso))
                TextButton.icon(
                  onPressed: _c.archiviaConclusi,
                  icon: const Icon(Icons.archive_outlined),
                  label: const Text('Togli gli interventi conclusi'),
                ),
            ],
          ),
        ),
      ),
    );
  }
}

class _Titolo extends StatelessWidget {
  const _Titolo(this.testo, this.numero);
  final String testo;
  final int numero;

  @override
  Widget build(BuildContext context) => Padding(
        padding: const EdgeInsets.fromLTRB(4, 8, 4, 8),
        child: Text('$testo ($numero)', style: Theme.of(context).textTheme.titleMedium),
      );
}

class _CardIntervento extends StatelessWidget {
  const _CardIntervento({required this.intervento, required this.stato});
  final InterventoAttivo intervento;
  final _HomeScreenState stato;

  String _ora(DateTime d) => '${d.hour.toString().padLeft(2, '0')}:${d.minute.toString().padLeft(2, '0')}';

  @override
  Widget build(BuildContext context) {
    final i = intervento;
    final c = stato._c;
    return Card(
      key: Key('attivo-${i.notifica.idNotifica}'),
      child: Padding(
        padding: const EdgeInsets.all(12),
        child: Column(
          crossAxisAlignment: CrossAxisAlignment.start,
          children: [
            Row(
              children: [
                Expanded(
                  child: Text('Protocollo ${i.notifica.protocollo}', style: Theme.of(context).textTheme.titleSmall),
                ),
                if (!i.concluso && i.arrivo == null)
                  PopupMenuButton<String>(
                    onSelected: (_) => stato._azione(() => c.rilascia(i), 'Intervento rilasciato.'),
                    itemBuilder: (_) => const [PopupMenuItem(value: 'rilascia', child: Text('Rilascia intervento'))],
                  ),
              ],
            ),
            if (i.notifica.descrizione != null) Text(i.notifica.descrizione!),
            const SizedBox(height: 8),
            Text(
              [
                if (i.arrivo != null) 'Arrivo ${_ora(i.arrivo!)}',
                if (i.termine != null) 'Fine lavori ${_ora(i.termine!)}',
              ].join(' · '),
            ),
            Row(
              children: [
                OutlinedButton.icon(
                  key: Key('foto-${i.notifica.idNotifica}'),
                  onPressed: () => stato._azione(() => c.scattaEInvia(i), 'Foto inviata.'),
                  icon: const Icon(Icons.photo_camera),
                  label: const Text('Foto'),
                ),
                const SizedBox(width: 12),
                Expanded(
                  child: Text(
                    'Inviate: ${i.fotoInviate}${i.fotoDaInviare.isEmpty ? '' : ' · da inviare: ${i.fotoDaInviare.length}'}',
                  ),
                ),
                if (i.fotoDaInviare.isNotEmpty)
                  TextButton(
                    key: Key('riprova-${i.notifica.idNotifica}'),
                    onPressed: () => stato._azione(() => c.inviaFotoInSospeso(i), 'Foto inviate.'),
                    child: const Text('Riprova'),
                  ),
              ],
            ),
            const SizedBox(height: 8),
            if (i.arrivo == null)
              FilledButton.icon(
                key: Key('arrivo-${i.notifica.idNotifica}'),
                onPressed: () => stato._azione(() => c.segnaArrivo(i), 'Arrivo registrato.'),
                icon: const Icon(Icons.place),
                label: const Text('Sono arrivato sul posto'),
              )
            else if (i.termine == null)
              FilledButton.icon(
                key: Key('termine-${i.notifica.idNotifica}'),
                onPressed: () => stato._azione(() => c.segnaTermine(i), 'Fine lavori registrata.'),
                icon: const Icon(Icons.check_circle),
                label: const Text('Fine lavori'),
              )
            else
              const Row(children: [Icon(Icons.check, color: Colors.green), SizedBox(width: 8), Text('Lavori terminati')]),
          ],
        ),
      ),
    );
  }
}
