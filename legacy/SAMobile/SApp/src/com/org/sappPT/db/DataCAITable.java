package com.org.sappPT.db;

public interface DataCAITable  extends BaseTable
{
	String TABLE_NAME = "dataCAI";

	String U = "u";          //Codice utente
	//private photo As List(Of FotoCAI)
	String CTL = "ctl";        //hash sicurezza
	//private p As PosizioneCAI
	String CID = "cid";
	
	String[] COLUMNS = new String[]
	{ _ID, U, CTL, CID};
}