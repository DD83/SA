package com.org.sappPT.db;


public interface ConfigurazioneTable extends BaseTable
{
	String TABLE_NAME = "configurazioni";
 
	String CONFIGURAZIONE = "configurazione";
	//String TEXT="configurazione";
	String STATO = "stato";
 
	String[] COLUMNS = new String[]
	{ _ID,  CONFIGURAZIONE, STATO };
}