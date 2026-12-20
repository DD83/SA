package com.org.sappPT.entities.anagrafica;

import com.org.sappPT.entities.IBaseEntity;

import org.ksoap2.serialization.SoapObject;

import java.io.Serializable;

public class Configurazione implements IBaseEntity, BaseAnagrafica, Serializable {
    private static final long serialVersionUID = 1000L;

    private Integer IDConfigurazione;
    private boolean stato;
    private String descrizione;

    public Integer getIDConfigurazione() {
        return IDConfigurazione;
    }

    public void setIDConfigurazione(Integer idConfigurazione) {
        this.IDConfigurazione = idConfigurazione;
    }

    public String getDescrizione() {
        return descrizione;
    }

    public void setDescrizione(String descrizione) {
        this.descrizione = descrizione;
    }

    public void setStato(boolean stato) {
        this.stato = stato;
    }

    public boolean getStato() {
        return stato;
    }

    public void fillObject(SoapObject soap) {
        if (soap.hasProperty("ID") && soap.getProperty("ID") != null)
            this.IDConfigurazione = Integer.parseInt(soap.getProperty("ID").toString());

        if (soap.hasProperty("Descrizione") && soap.getProperty("Descrizione") != null)
            this.setDescrizione(soap.getProperty("Descrizione").toString());
    }

    @Override
    public Integer getId() {
        // TODO Auto-generated method stub
        return IDConfigurazione;
    }

}
