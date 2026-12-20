package com.org.sappPT.entities.anagrafica;

public class Operatore implements BaseAnagrafica {
private Integer idOperatore;
private String nomeOperatore;
private Integer idUtente;
	@Override
	public Integer getId() {
		return idOperatore;
	}

	@Override
	public String getDescrizione() {
		return nomeOperatore;
	}

	public Integer getIdOperatore() {
		return idOperatore;
	}

	public void setIdOperatore(Integer idOperatore) {
		this.idOperatore = idOperatore;
	}

	public String getNomeOperatore() {
		return nomeOperatore;
	}

	public void setNomeOperatore(String nomeOperatore) {
		this.nomeOperatore = nomeOperatore;
	}

	public Integer getIdUtente() {
		return idUtente;
	}

	public void setIdUtente(Integer idUtente) {
		this.idUtente = idUtente;
	}

}
