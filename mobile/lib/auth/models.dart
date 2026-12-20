class User {
  const User({
    required this.userName,
    required this.nome,
    required this.cognome,
    required this.codRuolo,
    required this.ruolo,
    required this.siglaCommittente,
    required this.idUtenteCommittente,
  });

  final String userName;
  final String nome;
  final String cognome;
  final String codRuolo;
  final String ruolo;
  final String siglaCommittente;
  final int idUtenteCommittente;

  factory User.fromJson(Map<String, dynamic> j) => User(
        userName: j['userName'] as String? ?? '',
        nome: j['nome'] as String? ?? '',
        cognome: j['cognome'] as String? ?? '',
        codRuolo: j['codRuolo'] as String? ?? '',
        ruolo: j['ruolo'] as String? ?? '',
        siglaCommittente: j['siglaCommittente'] as String? ?? '',
        idUtenteCommittente: (j['idUtenteCommittente'] as num?)?.toInt() ?? 0,
      );

  Map<String, dynamic> toJson() => {
        'userName': userName,
        'nome': nome,
        'cognome': cognome,
        'codRuolo': codRuolo,
        'ruolo': ruolo,
        'siglaCommittente': siglaCommittente,
        'idUtenteCommittente': idUtenteCommittente,
      };
}

class Session {
  const Session({required this.token, required this.expiresAt, required this.user});

  final String token;
  final DateTime expiresAt;
  final User user;

  bool get isExpired => !expiresAt.isAfter(DateTime.now());

  factory Session.fromJson(Map<String, dynamic> j) => Session(
        token: j['token'] as String,
        expiresAt: DateTime.parse(j['expiresAt'] as String),
        user: User.fromJson(j['user'] as Map<String, dynamic>),
      );

  Map<String, dynamic> toJson() =>
      {'token': token, 'expiresAt': expiresAt.toIso8601String(), 'user': user.toJson()};
}

enum LoginError { invalidCredentials, tooManyAttempts, unreachable }

class LoginException implements Exception {
  const LoginException(this.error);
  final LoginError error;
}
