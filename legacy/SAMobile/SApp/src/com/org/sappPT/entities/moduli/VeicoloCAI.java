package com.org.sappPT.entities.moduli;

import java.util.List;

import org.ksoap2.serialization.SoapObject;

public class VeicoloCAI extends ModuloSversamento {

	 private static final long serialVersionUID = 1L;
	 
	 private String p5;             //Contraente/Assicurato - Testimoni
     private String p6_1;           //Contraente/Assicurato - Cognome
     private String p6_2;           //Contraente/Assicurato - Nome
     private String p6_3;           //Contraente/Assicurato - CodiceFiscale/Piva
     private String p6_4;           //Contraente/Assicurato - Indirizzo
     private String p6_5;           //Contraente/Assicurato - CAP
     private String p6_6;           //Contraente/Assicurato - Stato
     private String p6_7;           //Contraente/Assicurato - N.Tel/Email
     private String p7_1;           //Veicolo - A motore - Marca Tipo
     private String p7_2;           //Veicolo - A motore - Targa/Telaio
     private String p7_3;           //Veicolo - A motore - Stato immatricolazione
     private String p7_4;           //Veicolo - Rimorchio - Targa/Telaio
     private String p7_5;           //Veicolo - Rimorchio - Stato immatricolazione
     private String p8_1;           //Assicurazione - Denominazione
     private String p8_2;           //Assicurazione - N. Polizza
     private String p8_3;           //Assicurazione - N. carta verde
     private String p8_4_1;         //Assicurazione - Certificato valido dal
     private String p8_4_2;         //Assicurazione - Certificato valido al
     private String p8_5;           //Assicurazione - Agenzia 
     private String p8_6;           //Assicurazione - Agenzia Denominazione
     private String p8_7;           //Assicurazione - Agenzia indirizzo
     private String p8_8;           //Assicurazione - Agenzia stato
     private String p8_9;           //Assicurazione - Tel/Email
     private Boolean p8_10;         //Assicurazione - Copertura danni materiali al proprio veicolo
     private String p9_1;           //Conducente - Cognome
     private String p9_2;           //Conducente - Nome
     private String p9_3;           //Conducente - Data nascita
     private String p9_4;           //Conducente - Codice Fiscale
     private String p9_5;           //Conducente - Indirizzo
     private String p9_6;           //Conducente - Stato
     private String p9_7;           //Conducente - Tel/Email
     private String p9_8;           //Conducente - Patente N
     //private String p9_9;           //Scordato!!!!
     private String p9_10;          //Conducente - Categoria patente
     private String p9_11;          //Conducente - Validità patente
     private String p10;            //Punto d'urto (base 64)
     private String p11;            //Danni visibili
     private List<Integer> p12;     //Circostanze dell'incidente Array 
     private String p14;            //osservazioni
     private String p15;            //Firma (base 64)
	
	public String getP5() {
		return p5;
	}

	public void setP5(String p5) {
		this.p5 = p5;
	}

	public String getP6_1() {
		return p6_1;
	}

	public void setP6_1(String p6_1) {
		this.p6_1 = p6_1;
	}

	public String getP6_2() {
		return p6_2;
	}

	public void setP6_2(String p6_2) {
		this.p6_2 = p6_2;
	}

	public String getP6_3() {
		return p6_3;
	}

	public void setP6_3(String p6_3) {
		this.p6_3 = p6_3;
	}

	public String getP6_4() {
		return p6_4;
	}

	public void setP6_4(String p6_4) {
		this.p6_4 = p6_4;
	}

	public String getP6_5() {
		return p6_5;
	}

	public void setP6_5(String p6_5) {
		this.p6_5 = p6_5;
	}

	public String getP6_6() {
		return p6_6;
	}

	public void setP6_6(String p6_6) {
		this.p6_6 = p6_6;
	}

	public String getP6_7() {
		return p6_7;
	}

	public void setP6_7(String p6_7) {
		this.p6_7 = p6_7;
	}

	public String getP7_1() {
		return p7_1;
	}

	public void setP7_1(String p7_1) {
		this.p7_1 = p7_1;
	}

	public String getP7_2() {
		return p7_2;
	}

	public void setP7_2(String p7_2) {
		this.p7_2 = p7_2;
	}

	public String getP7_3() {
		return p7_3;
	}

	public void setP7_3(String p7_3) {
		this.p7_3 = p7_3;
	}

	public String getP7_4() {
		return p7_4;
	}

	public void setP7_4(String p7_4) {
		this.p7_4 = p7_4;
	}

	public String getP7_5() {
		return p7_5;
	}

	public void setP7_5(String p7_5) {
		this.p7_5 = p7_5;
	}

	public String getP8_1() {
		return p8_1;
	}

	public void setP8_1(String p8_1) {
		this.p8_1 = p8_1;
	}

	public String getP8_2() {
		return p8_2;
	}

	public void setP8_2(String p8_2) {
		this.p8_2 = p8_2;
	}

	public String getP8_3() {
		return p8_3;
	}

	public void setP8_3(String p8_3) {
		this.p8_3 = p8_3;
	}

	public String getP8_4_1() {
		return p8_4_1;
	}

	public void setP8_4_1(String p8_4_1) {
		this.p8_4_1 = p8_4_1;
	}

	public String getP8_4_2() {
		return p8_4_2;
	}

	public void setP8_4_2(String p8_4_2) {
		this.p8_4_2 = p8_4_2;
	}

	public String getP8_5() {
		return p8_5;
	}

	public void setP8_5(String p8_5) {
		this.p8_5 = p8_5;
	}

	public String getP8_6() {
		return p8_6;
	}

	public void setP8_6(String p8_6) {
		this.p8_6 = p8_6;
	}

	public String getP8_7() {
		return p8_7;
	}

	public void setP8_7(String p8_7) {
		this.p8_7 = p8_7;
	}

	public String getP8_8() {
		return p8_8;
	}

	public void setP8_8(String p8_8) {
		this.p8_8 = p8_8;
	}

	public String getP8_9() {
		return p8_9;
	}

	public void setP8_9(String p8_9) {
		this.p8_9 = p8_9;
	}

	public Boolean getP8_10() {
		return p8_10;
	}

	public void setP8_10(Boolean p8_10) {
		this.p8_10 = p8_10;
	}

	public String getP9_1() {
		return p9_1;
	}

	public void setP9_1(String p9_1) {
		this.p9_1 = p9_1;
	}

	public String getP9_2() {
		return p9_2;
	}

	public void setP9_2(String p9_2) {
		this.p9_2 = p9_2;
	}

	public String getP9_3() {
		return p9_3;
	}

	public void setP9_3(String p9_3) {
		this.p9_3 = p9_3;
	}

	public String getP9_4() {
		return p9_4;
	}

	public void setP9_4(String p9_4) {
		this.p9_4 = p9_4;
	}

	public String getP9_5() {
		return p9_5;
	}

	public void setP9_5(String p9_5) {
		this.p9_5 = p9_5;
	}

	public String getP9_6() {
		return p9_6;
	}

	public void setP9_6(String p9_6) {
		this.p9_6 = p9_6;
	}

	public String getP9_7() {
		return p9_7;
	}

	public void setP9_7(String p9_7) {
		this.p9_7 = p9_7;
	}

	public String getP9_8() {
		return p9_8;
	}

	public void setP9_8(String p9_8) {
		this.p9_8 = p9_8;
	}

//	public String getP9_9() {
//		return p9_9;
//	}
//
//	public void setP9_9(String p9_9) {
//		this.p9_9 = p9_9;
//	}

	public String getP9_10() {
		return p9_10;
	}

	public void setP9_10(String p9_10) {
		this.p9_10 = p9_10;
	}

	public String getP9_11() {
		return p9_11;
	}

	public void setP9_11(String p9_11) {
		this.p9_11 = p9_11;
	}

	public String getP10() {
		return p10;
	}

	public void setP10(String p10) {
		this.p10 = p10;
	}

	public String getP11() {
		return p11;
	}

	public void setP11(String p11) {
		this.p11 = p11;
	}

	public List<Integer> getP12() {
		return p12;
	}

	public void setP12(List<Integer> p12) {
		this.p12 = p12;
	}

	public String getP14() {
		return p14;
	}

	public void setP14(String p14) {
		this.p14 = p14;
	}

	public String getP15() {
		return p15;
	}

	public void setP15(String p15) {
		this.p15 = p15;
	}
	
	@Override
	public void fillObject(SoapObject response) {
		super.fillObject(response);
	}
	
	@Override
	public ModuloBase createModuleFromModule(String className)
			throws ClassNotFoundException, InstantiationException,
			IllegalAccessException {
			ModuloBase modulo=null;
			modulo= (ModuloBase)super.createModuleFromModule(className);
			if(modulo instanceof VeicoloCAI){
				
			}	
		return modulo;
	}
}