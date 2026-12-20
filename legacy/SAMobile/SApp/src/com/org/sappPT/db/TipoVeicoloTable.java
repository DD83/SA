package com.org.sappPT.db;



public interface TipoVeicoloTable  extends BaseTable
{
	String TABLE_NAME = "tipiveicoli";
	 
	String CODICE = "codice";
				
	String TIPOVEICOLO = "tipoveicolo";
	
	String TEXT="tipoveicolo";
 
	String[] COLUMNS = new String[]
	{ _ID, CODICE, TIPOVEICOLO };
}