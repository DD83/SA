package com.org.sappPT.entities.anagrafica;

import java.io.Serializable;

import org.ksoap2.serialization.SoapObject;

import com.org.sappPT.entities.IBaseEntity;

public class GradoDanno  implements IBaseEntity,BaseAnagrafica,Serializable{
	private static final long serialVersionUID = 1000L;
	private Integer idGradoDanno;
	public Integer getIdGradoDanno() {
		return idGradoDanno;
	}
	public void setIdGradoDanno(Integer idGradoDanno) {
		this.idGradoDanno = idGradoDanno;
	}
	public String getDescrizione() {
		return descrizione;
	}
	public void setDescrizione(String descrizione) {
		this.descrizione = descrizione;
	}
	private String descrizione;
	
	public void fillObject(SoapObject soap)  {
    	if(soap.hasProperty("ID") && soap.getProperty("ID")!=null)
		this.idGradoDanno=Integer.parseInt(soap.getProperty("ID").toString());
    	
		if(soap.hasProperty("DescrizioneGradoDanno") && soap.getProperty("DescrizioneGradoDanno")!=null)
			this.setDescrizione(soap.getProperty("DescrizioneGradoDanno").toString());
	}
	@Override
	public Integer getId() {
		// TODO Auto-generated method stub
		return idGradoDanno;
	}

}
