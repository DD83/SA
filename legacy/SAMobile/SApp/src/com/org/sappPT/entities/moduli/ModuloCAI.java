package com.org.sappPT.entities.moduli;

//import java.util.Date;

import org.ksoap2.serialization.SoapObject;

public class ModuloCAI extends ModuloSversamento {
	private static final long serialVersionUID = 1L;
	
	private String p1;            //Data Incidente
	private String p2;			//Luogo
	private Boolean p3;			//Feriti
	private Boolean p4_1;       //Danni materiali - veicoli
	private Boolean p4_2;       //Danni materiali - oggetti
	private VeicoloCAI a;       
	private VeicoloCAI b;       
	private String p13;			//Grofico Incidente
      
    public String getP1() {
  		return p1;
  	}

  	public void setP1(String p1) {
  		this.p1 = p1;
  	}

  	public String getP2() {
  		return p2;
  	}

  	public void setP2(String p2) {
  		this.p2 = p2;
  	}

  	public Boolean getP3() {
  		return p3;
  	}

  	public void setP3(Boolean p3) {
  		this.p3 = p3;
  	}

  	public Boolean getP4_1() {
  		return p4_1;
  	}

  	public void setP4_1(Boolean p4_1) {
  		this.p4_1 = p4_1;
  	}

  	public Boolean getP4_2() {
  		return p4_2;
  	}

  	public void setP4_2(Boolean p4_2) {
  		this.p4_2 = p4_2;
  	}

  	public VeicoloCAI getA() {
  		return a;
  	}

  	public void setA(VeicoloCAI a) {
  		this.a = a;
  	}

  	public VeicoloCAI getB() {
  		return b;
  	}

  	public void setB(VeicoloCAI b) {
  		this.b = b;
  	}

  	public String getP13() {
  		return p13;
  	}

  	public void setP13(String p13) {
  		this.p13 = p13;
  	}

	@Override
	public void fillObject(SoapObject response) {
		super.fillObject(response);
	}
}