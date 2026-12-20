package com.org.sappPT.entities.moduli;

import org.ksoap2.serialization.SoapObject;

public class DataCAI extends ModuloSversamento {
	private static final long serialVersionUID = 1L;

	private String u;          //Codice utente
	//private photo As List(Of FotoCAI)
	private String ctl;        //hash sicurezza
	//private p As PosizioneCAI
	private ModuloCAI cid;
	
	public String getU() {
		return u;
	}

	public void setU(String u) {
		this.u = u;
	}

	public String getCtl() {
		return ctl;
	}

	public void setCtl(String ctl) {
		this.ctl = ctl;
	}

	public ModuloCAI getCid() {
		return cid;
	}

	public void setCid(ModuloCAI cid) {
		this.cid = cid;
	}
	
	@Override
	public void fillObject(SoapObject response) {
		super.fillObject(response);
	}
}