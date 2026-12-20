package com.org.sappPT.entities.anagrafica;

import java.io.Serializable;

import org.ksoap2.serialization.SoapObject;

import com.org.sappPT.entities.IBaseEntity;

public class Modello  implements IBaseEntity,BaseAnagrafica,Serializable{
	private static final long serialVersionUID = 1000L;
	private Integer IDModello;
	public Integer getIdModello() {
		return IDModello;
	}
	public void setIdModello(Integer idModello) {
		this.IDModello = idModello;
	}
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
	private Integer IDMarca;
	private String Descrizione;
	public Modello(int IDModello,int IDMarca,String Descrizione){
		this.IDModello=IDModello;
		this.IDMarca=IDMarca;
		this.Descrizione=Descrizione;
	}
	public Modello(int IDModello,String Descrizione){
		this.IDModello=IDModello;
		this.Descrizione=Descrizione;
	}
	public Modello(){
		
	}
	
	public void fillObject(SoapObject soap)  {
    	if(soap.hasProperty("IDModello") && soap.getProperty("IDModello")!=null)
		this.IDModello=Integer.parseInt(soap.getProperty("IDModello").toString());
    	if(soap.hasProperty("IDMarca") && soap.getProperty("IDMarca")!=null)
    		this.IDMarca=Integer.parseInt(soap.getProperty("IDMarca").toString());
		if(soap.hasProperty("Descrizione") && soap.getProperty("Descrizione")!=null)
			this.setDescrizione(soap.getProperty("Descrizione").toString());
	}
	@Override
	public Integer getId() {
		// TODO Auto-generated method stub
		return IDModello;
	}
}
