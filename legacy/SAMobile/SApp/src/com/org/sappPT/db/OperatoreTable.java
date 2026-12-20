package com.org.sappPT.db;

public interface OperatoreTable extends BaseTable
{
	String TABLE_NAME = "operatori";
 
	String IDUTENTE = "idutente";
 
	String NOMEOPERATORE = "nomeoperatore";
	
	String TEXT="nomeoperatore";
 
	String[] COLUMNS = new String[]
	{ _ID, IDUTENTE, NOMEOPERATORE };
}