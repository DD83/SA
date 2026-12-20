package com.org.sappPT.db;


public interface VeicoloTable extends BaseTable
{
	String TABLE_NAME = "veicoli";
 
	String MARCA = "marca";
	String TARGA="targa";
 
	String[] COLUMNS = new String[]
	{ _ID,  MARCA ,TARGA};
}