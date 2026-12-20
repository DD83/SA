export interface User {
  userName: string;
  nome: string;
  cognome: string;
  idRuolo: number;
  codRuolo: string;
  ruolo: string;
  idCommittente: number;
  siglaCommittente: string;
  idUtenteCommittente: number;
  interno: boolean;
  idDominio: number | null;
}

export interface LoginResponse {
  token: string;
  expiresAt: string;
  benvenuto: boolean;
  user: User;
}

export interface Session {
  token: string;
  expiresAt: string;
  user: User;
}
