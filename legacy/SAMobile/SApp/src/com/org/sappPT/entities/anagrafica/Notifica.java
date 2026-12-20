package com.org.sappPT.entities.anagrafica;

import com.org.sappPT.entities.IBaseEntity;


import java.io.Serializable;
import java.text.ParseException;
import java.text.SimpleDateFormat;
import java.util.Date;

import org.ksoap2.serialization.SoapObject;

public class Notifica implements IBaseEntity,Serializable {
	private static final long serialVersionUID = 1000L;
	private Integer ID;
	 public Integer getID() {
		return ID;
	}
	public void setID(Integer iD) {
		ID = iD;
	}
	public Integer getIDOggetto() {
		return IDOggetto;
	}
	public void setIDOggetto(Integer iDOggetto) {
		IDOggetto = iDOggetto;
	}
	public String getTipoNotifica() {
		return TipoNotifica;
	}
	public void setTipoNotifica(String tipoNotifica) {
		TipoNotifica = tipoNotifica;
	}
	public String getProtocollo() {
		return Protocollo;
	}
	public void setProtocollo(String protocollo) {
		Protocollo = protocollo;
	}
	public Integer getIDUtenteNotifica() {
		return IDUtenteNotifica;
	}
	public void setIDUtenteNotifica(Integer iDUtenteNotifica) {
		IDUtenteNotifica = iDUtenteNotifica;
	}
	public String getSNDispositivo() {
		return SNDispositivo;
	}
	public void setSNDispositivo(String sNDispositivo) {
		SNDispositivo = sNDispositivo;
	}
	public Date getDataInvio() {
		return DataInvio;
	}
	public void setDataInvio(Date dataInvio) {
		DataInvio = dataInvio;
	}
	private Integer IDOggetto;
	private String Descrizione;
	private String TipoNotifica;
	private String Protocollo;
	private Integer IDUtenteNotifica;
	private String SNDispositivo;
	private Date DataInvio;
    public void fillObject(SoapObject soap)  {
    	if(soap.hasProperty("ID") && soap.getProperty("ID")!=null)
		this.ID=Integer.parseInt(soap.getProperty("ID").toString());
    	if(soap.hasProperty("IDOggetto") && soap.getProperty("IDOggetto")!=null)
    		this.IDOggetto=Integer.parseInt(soap.getProperty("IDOggetto").toString());
    	if(soap.hasProperty("IDUtenteNotifica") && soap.getProperty("IDUtenteNotifica")!=null)
    		this.IDUtenteNotifica=Integer.parseInt(soap.getProperty("IDUtenteNotifica").toString());
		if(soap.hasProperty("TipoNotifica") && soap.getProperty("TipoNotifica")!=null)
			this.TipoNotifica=soap.getProperty("TipoNotifica").toString();
		if(soap.hasProperty("Protocollo") && soap.getProperty("Protocollo")!=null)
		this.Protocollo=soap.getProperty("Protocollo").toString();
		if(soap.hasProperty("Descrizione") && soap.getProperty("Descrizione")!=null)
			this.setDescrizione(soap.getProperty("Descrizione").toString());
		
		if(soap.hasProperty("DataInvio") && soap.getProperty("DataInvio")!=null){
    	SimpleDateFormat sdf=new SimpleDateFormat("yyyy-MM-ddTHH:mm:ss.SSS");
			try {
				this.DataInvio=sdf.parse(soap.getProperty("DataInvio").toString());
			} catch (ParseException e) {
				// TODO Auto-generated catch block
				e.printStackTrace();
			}
    		
		}
	}
	public String getDescrizione() {
		return Descrizione;
	}
	public void setDescrizione(String descrizione) {
		Descrizione = descrizione;
	}
}
