package com.org.sappPT.entities.anagrafica;

import java.io.Serializable;
import java.util.Hashtable;

import org.ksoap2.serialization.KvmSerializable;
import org.ksoap2.serialization.PropertyInfo;
import org.ksoap2.serialization.SoapObject;

import com.org.sappPT.entities.IBaseEntity;

public class TipoVeicolo  implements IBaseEntity,BaseAnagrafica,Serializable,KvmSerializable{
	private static final long serialVersionUID = 1000L;
	private Integer idTipoVeicolo;
	private Integer ID;
	private String Descrizione;
	private String Codice;
	
	public Integer getIdTipoVeicolo() {
		return idTipoVeicolo;
	}
	public void setIdTipoVeicolo(Integer idTipoVeicolo) {
		this.ID=idTipoVeicolo;
		this.idTipoVeicolo = idTipoVeicolo;
	}
	public String getDescrizione() {
		return Descrizione;
	}
	public void setDescrizione(String descrizione) {
		this.Descrizione = descrizione;
	}
	public String getCodice() {
		return Codice;
	}
	public void setCodice(String codice) {
		Codice = codice;
	}
	public void fillObject(SoapObject soap)  {
		if(soap.hasProperty("ID") && soap.getProperty("ID")!=null)
		this.idTipoVeicolo=Integer.parseInt(soap.getProperty("ID").toString());
		
		if(soap.hasProperty("IDTipoVeicolo") && soap.getProperty("IDTipoVeicolo")!=null)
			this.idTipoVeicolo=Integer.parseInt(soap.getProperty("IDTipoVeicolo").toString());
		
		if(soap.hasProperty("Codice") && soap.getProperty("Codice")!=null)
			this.setCodice(soap.getProperty("Codice").toString());	
		
		if(soap.hasProperty("Descrizione") && soap.getProperty("Descrizione")!=null)
			this.setDescrizione(soap.getProperty("Descrizione").toString());
	}
	@Override
	public Integer getId() {
		// TODO Auto-generated method stub
		return idTipoVeicolo;
	}
	public Object getProperty(int arg0) {
	    switch(arg0)
	    {
	    case 0:
	        return idTipoVeicolo;
	    case 1:
	        return Descrizione;
	    }
	    return null;
	}
	public int getPropertyCount() {
	    return 2;
	}
	public void getPropertyInfo(int index, Hashtable arg1, PropertyInfo info) {
	    switch(index)
	    {
		    case 0:
		    	info.type = PropertyInfo.INTEGER_CLASS;
		        info.name = "IDTipoVeicolo";
		        break;
		    case 1:
		    	info.type = PropertyInfo.STRING_CLASS;
		        info.name = "Descrizione";
		        break;        
		   default:break;
	    }
	}
	@Override
	public void setProperty(int arg0, Object arg1) {
		// TODO Auto-generated method stub	
	}
}