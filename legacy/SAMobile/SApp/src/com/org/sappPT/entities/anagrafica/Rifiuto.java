package com.org.sappPT.entities.anagrafica;

import java.io.Serializable;

import org.ksoap2.serialization.SoapObject;

import com.org.sappPT.entities.IBaseEntity;

public class Rifiuto implements Serializable,IBaseEntity,BaseAnagrafica{
	private static final long serialVersionUID = 1000L;
	private int IDRifiuto;
	private String DescrizioneRifiuto;
	private Float Quantita;
	
	public Float getQuantita() {
		return Quantita;
	}

	public void setQuantita(Float quantita) {
		Quantita = quantita;
	}

	public int getIDRifiuto() {
		return IDRifiuto;
	}

	public void setIDRifiuto(int iDRifiuto) {
		IDRifiuto = iDRifiuto;
	}

	public String getDescrizioneRifiuto() {
		return DescrizioneRifiuto;
	}

	public void setDescrizioneRifiuto(String descrizioneRifiuto) {
		DescrizioneRifiuto = descrizioneRifiuto;
	}

	@Override
	public Integer getId() {
		
		return IDRifiuto;
	}

	@Override
	public String getDescrizione() {
		return DescrizioneRifiuto;
	}

	@Override
	public void fillObject(SoapObject soap) {
		// TODO Auto-generated method stub
		
	}
	

}
