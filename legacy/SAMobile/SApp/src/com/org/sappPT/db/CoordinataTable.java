package com.org.sappPT.db;

import android.provider.BaseColumns;



public interface CoordinataTable extends BaseColumns{
	public String TABLE_NAME = "coordinate";
	 
	public String LATITUDINE = "latitudine";
	public String LONGITUDINE = "longitudine";
	public String SENDED = "sended";
	public String DATA="data";
 
 
	public String[] COLUMNS = new String[]
	{ _ID,  LATITUDINE,LONGITUDINE,DATA,SENDED };
}
