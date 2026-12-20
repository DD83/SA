package com.org.sappPT.db;


public interface AssicurazioneTable  extends BaseTable
{
	String TABLE_NAME = "assicurazioni";
 
	String ASSICURAZIONE = "assicurazione";
	String TEXT="assicurazione";
 
 
	String[] COLUMNS = new String[]
	{ _ID,  ASSICURAZIONE };
}