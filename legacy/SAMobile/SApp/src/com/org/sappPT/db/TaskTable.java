package com.org.sappPT.db;

public interface TaskTable extends BaseTable
{
	String TABLE_NAME = "tasks";
    String DESCRIZIONE = "descrizione";
	String IDTIPOTASK = "idtipotask";
	String DATAINSERIMENTO = "datainserimento";
	String DATAFINE = "datafine";
	String PROTOCOLLO = "protocollo";
	String ERRORE = "errore";
	String PAUSA = "pausa";
	String JSON = "json";
	
	String[] COLUMNS = new String[]
	{ _ID, IDTIPOTASK, DESCRIZIONE, DATAINSERIMENTO, DATAFINE, PROTOCOLLO, ERRORE, PAUSA, JSON};
}