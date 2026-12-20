package com.org.sappPT.entities.anagrafica;

import java.io.Serializable;

import org.ksoap2.serialization.SoapObject;

import com.org.sappPT.entities.IBaseEntity;

public class Marca  implements IBaseEntity,BaseAnagrafica,Serializable {
	private static final long serialVersionUID = 1000L;
	private Integer IDMarca;
	public Integer getIdMarca() {
		return IDMarca;
	}
	public void setIdMarca(Integer idMarca) {
		this.IDMarca = idMarca;
	}
	public String getDescrizione() {
		return Descrizione;
	}
	public void setDescrizione(String descrizione) {
		this.Descrizione = descrizione;
	}
	private String Descrizione;
	public Marca(int idMarca,String descrizione){
		this.Descrizione=descrizione;
		this.IDMarca=idMarca;
	}
	public Marca(String descrizione){
		this.Descrizione=descrizione;
	}
	public Marca(){
	}
	
	public void fillObject(SoapObject soap)  {
    	if(soap.hasProperty("IDMarca") && soap.getProperty("IDMarca")!=null)
		this.IDMarca=Integer.parseInt(soap.getProperty("IDMarca").toString());
		if(soap.hasProperty("Descrizione") && soap.getProperty("Descrizione")!=null)
			this.setDescrizione(soap.getProperty("Descrizione").toString());
	}
	@Override
	public Integer getId() {
		return IDMarca;
	}
}
