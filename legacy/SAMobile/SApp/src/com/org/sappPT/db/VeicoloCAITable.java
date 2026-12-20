package com.org.sappPT.db;

public interface VeicoloCAITable  extends BaseTable
{
	String TABLE_NAME = "VeicoloCAI";
	String P5 = "p5";                //Contraente/Assicurato - Testimoni
	String P6_1 = "p6_1";            //Contraente/Assicurato - Cognome
    String P6_2 = "p6_2";            //Contraente/Assicurato - Nome
    String P6_3 = "p6_3";            //Contraente/Assicurato - CodiceFiscale/Piva
    String P6_4 = "p6_4";            //Contraente/Assicurato - Indirizzo
    String P6_5 = "p6_5";            //Contraente/Assicurato - CAP
    String P6_6 = "p6_6";            //Contraente/Assicurato - Stato
    String P6_7 = "p6_7";            //Contraente/Assicurato - N.Tel/Email
    String P7_1 = "p7_1";            //Veicolo - A motore - Marca Tipo
    String P7_2 = "p7_2";            //Veicolo - A motore - Targa/Telaio
    String P7_3 = "p7_3";            //Veicolo - A motore - Stato immatricolazione
    String P7_4 = "p7_4";            //Veicolo - Rimorchio - Targa/Telaio
    String P7_5 = "p7_5";            //Veicolo - Rimorchio - Stato immatricolazione
    String P8_1 = "p8_1";            //Assicurazione - Denominazione
    String P8_2 = "p8_2";            //Assicurazione - N. Polizza
    String P8_3 = "p8_3";            //Assicurazione - N. carta verde
    String P8_4_1 = "p8_4_1";        //Assicurazione - Certificato valido dal
    String P8_4_2 = "p8_4_2";        //Assicurazione - Certificato valido al
    String P8_5 = "p8_5";            //Assicurazione - Agenzia 
    String P8_6 = "p8_6";            //Assicurazione - Agenzia Denominazione
    String P8_7 = "p8_7";            //Assicurazione - Agenzia indirizzo
    String P8_8 = "p8_8";            //Assicurazione - Agenzia stato
    String P8_9 = "p8_9";            //Assicurazione - Tel/Email
    String P8_10 = "p8_10";          //Assicurazione - Copertura danni materiali al proprio veicolo
    String P9_1 = "p9_1";            //Conducente - Cognome
    String P9_2 = "p9_2";            //Conducente - Nome
    String P9_3 = "p9_3";            //Conducente - Data nascita
    String P9_4 = "p9_4";            //Conducente - Codice Fiscale
    String P9_5 = "p9_5";            //Conducente - Indirizzo
    String P9_6 = "p9_6";            //Conducente - Stato
    String P9_7 = "p9_7";            //Conducente - Tel/Email
    String P9_8 = "p9_8";            //Conducente - Patente N
    //String P9_9 = "p9_9";            //Scordato!!!!
    String P9_10 = "p9_10";          //Conducente - Categoria patente
    String P9_11 = "p9_11";          //Conducente - Validità patente
    String P10 = "p10";              //Punto d'urto (base 64)
    String P11 = "p11";              //Danni visibili
    String P12 = "p12";         	 //Circostanze dell'incidente Array 
    String P14 = "p14";              //osservazioni
    String P15 = "p15";              //Firma (base 64)
	
	String[] COLUMNS = new String[]
	{ _ID, P5,P6_1,P6_2 ,P6_3 ,P6_4,P6_5,P6_6,P6_7,P7_1,P7_2,P7_3,P7_4,P7_5,P8_1,P8_2,P8_3,P8_4_1,P8_4_2,P8_5,P8_6,P8_7,P8_8 ,P8_9,P8_10,P9_1,P9_2,P9_3,P9_4,P9_5,P9_6,P9_7,P9_8,P9_10,P9_11,P10,P11,P12,P14,P15};
}