package com.org.sappPT.db;

import android.provider.BaseColumns;

public interface ModelloTable extends BaseTable
{
	String TABLE_NAME = "modelli";
 
	String IDMARCA = "idmarca";
 
	String MODELLO = "modello";
	String TEXT="modello";
 
	String[] COLUMNS = new String[]
	{ _ID, IDMARCA, MODELLO };
}