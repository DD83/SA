package com.org.sappPT.db;


public interface ModuloBLOBTable  extends BaseTable
{
	String TABLE_NAME = "moduloblob";
 
	String MODULO = "modulo";
	String PROTOCOLLO = "protocollo";
	String TIPOMODULO = "tipomodulo";
	String STATOINVIO = "statoinvio";
	String[] COLUMNS = new String[]
	{ _ID, TIPOMODULO, PROTOCOLLO, MODULO};
}