package com.org.sappPT.db;

public interface ModuloCAITable  extends BaseTable
{
	String TABLE_NAME = "moduloCAI";
	String P1 = "p1";	  //Data Incidente
	String P2 = "p2";	  //Luogo
	String P3 = "p3";	  //Feriti
	String P4_1 = "p4_1"; //Danni materiali - veicoli
	String P4_2 = "p4_2"; //Danni materiali - oggetti
	String A = "a";       
	String B = "b";       
	String P13 = "p13";   //Grofico Incidente
	
	String[] COLUMNS = new String[]
	{ _ID, P1, P2, P3, P4_1, P4_2, A, B, P13};
}