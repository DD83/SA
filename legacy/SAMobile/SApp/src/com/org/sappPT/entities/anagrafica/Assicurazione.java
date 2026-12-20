package com.org.sappPT.entities.anagrafica;

import java.io.Serializable;

import org.ksoap2.serialization.SoapObject;

import com.org.sappPT.entities.IBaseEntity;

public class Assicurazione implements IBaseEntity, BaseAnagrafica, Serializable {
    private static final long serialVersionUID = 1000L;
    private Integer IDAssicurazione;

    public Integer getIdAssicurazione() {
        return IDAssicurazione;
    }

    public void setIdAssicurazione(Integer idAssicurazione) {
        this.IDAssicurazione = idAssicurazione;
    }

    public String getDescrizione() {
        return Descrizione;
    }

    public void setDescrizione(String descrizione) {
        this.Descrizione = descrizione;
    }

    private String Descrizione;

    public Assicurazione(int IDAssicurazione, String Descrizione) {
        this.IDAssicurazione = IDAssicurazione;
        this.Descrizione = Descrizione;
    }

    public Assicurazione(String Descrizione) {
        this.Descrizione = Descrizione;
    }

    public Assicurazione() {
    }

    public void fillObject(SoapObject soap) {
        if (soap.hasProperty("IDAssicurazione") && soap.getProperty("IDAssicurazione") != null)
            this.IDAssicurazione = Integer.parseInt(soap.getProperty("IDAssicurazione").toString());
        if (soap.hasProperty("Descrizione") && soap.getProperty("Descrizione") != null)
            this.setDescrizione(soap.getProperty("Descrizione").toString());
    }

    @Override
    public Integer getId() {
        return this.IDAssicurazione;
    }

}