package com.org.sappPT.entities.anagrafica;

import java.io.Serializable;
import java.util.Date;

import com.org.sappPT.errors.SAPError;

@SuppressWarnings("serial")
public class Task implements Serializable{
	
	public static final int COSTANTE=100;
	public static final int INSERTTRASPARENZA=COSTANTE+1;
	public static final int UPDATETRASPARENZA=COSTANTE+2;
	public static final int DELETETRASPARENZA=COSTANTE+3;
	public static final int INVIOFOTOTRASPARENZA=COSTANTE+4;
	public static final int INVIOARRIVOTRASPARENZA=COSTANTE+5;
	public static final int INSERTSVERSAMENTO=COSTANTE+6;
	public static final int UPDATESVERSAMENTO=COSTANTE+7;
	public static final int DELETESVERSAMENTO=COSTANTE+8;
	public static final int INVIOFOTOSVERSAMENTO=COSTANTE+9;
	public static final int INVIOARRIVOSVERSAMENTO=COSTANTE+10;
	public static final int INVIOTERMINESVERSAMENTO=COSTANTE+11;
	public static final int GETCAI=COSTANTE+12;
	
	private String Errore;
	private String JSON;
	private SAPError.TipiErrori CodeError;
	public SAPError.TipiErrori getCodeError() {
		return CodeError;
	}

	public void setCodeError(SAPError.TipiErrori codeError) {
		CodeError = codeError;
	}

	public String getJSON() {
		return JSON;
	}

	public void setJSON(String jSON) {
		JSON = jSON;
	}

	public String getErrore() {
		return Errore;
	}

	public void setErrore(String errore) {
		Errore = errore;
	}

	public Integer idTask;
	public Integer getIdTask() {
		return idTask;
	}

	public void setIdTask(Integer idTask) {
		this.idTask = idTask;
	}

	public Integer getIdTipoTask() {
		return idTipoTask;
	}

	public void setIdTipoTask(Integer idTipoTask) {
		this.idTipoTask = idTipoTask;
	}

	public String getDescrizione() {
		return descrizione;
	}

	public void setDescrizione(String descrizione) {
		this.descrizione = descrizione;
	}

	public Date getDataInserimento() {
		return dataInserimento;
	}

	public void setDataInserimento(Date dataInserimento) {
		this.dataInserimento = dataInserimento;
	}

	public Date getDataFine() {
		return dataFine;
	}

	public void setDataFine(Date dataFine) {
		this.dataFine = dataFine;
	}

	public String getProtocollo() {
		return protocollo;
	}

	public void setProtocollo(String protocollo) {
		this.protocollo = protocollo;
	}

	public Integer idTipoTask;
	public String descrizione;
	public Date dataInserimento;
	public Date dataFine;
	public String protocollo;
	
	private Integer pausa;
	
	public Integer getPausa() {
		return pausa;
	}

	public void setPausa(Integer pausa) {
		this.pausa = pausa;
	}

	public Task(Integer IDTipoTask,String Descrizione, Date DataInserimento, Date DataFine,String Protocollo){
		this.descrizione=Descrizione;
		this.dataInserimento=DataInserimento;
		this.dataFine=DataFine;
		this.protocollo=Protocollo;
		this.idTipoTask=IDTipoTask;
	}
	public Task(Integer IDTask,Integer IDTipoTask,String Descrizione, Date DataInserimento, Date DataFine,String Protocollo){
		this.descrizione=Descrizione;
		this.dataInserimento=DataInserimento;
		this.dataFine=DataFine;
		this.protocollo=Protocollo;
		this.idTask=IDTask;
		this.idTipoTask=IDTipoTask;
	}
	public Task(){}
}
