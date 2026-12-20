package com.org.sappPT.entities.anagrafica;

import com.org.sappPT.entities.IBaseEntity;

import org.ksoap2.serialization.SoapObject;

import java.io.Serializable;

public class ScaricoSegnaletica implements IBaseEntity, BaseAnagrafica, Serializable {
    private static final long serialVersionUID = 1000L;

    private Integer IDSegnaletica;
    private String descrizione;
    private Integer Numero;

    public Integer getNumero() {
        return Numero;
    }

    public void setNumero(Integer numero) {
        this.Numero = numero;
    }

    public Integer getIDSegnaletica() {
        return IDSegnaletica;
    }

    public void setIDSegnaletica(Integer idSegnaletica) {
        this.IDSegnaletica = idSegnaletica;
    }

    public String getDescrizione() {
        return descrizione;
    }

    public void setDescrizione(String descrizione) {
        this.descrizione = descrizione;
    }

    public void fillObject(SoapObject soap) {
        if (soap.hasProperty("ID") && soap.getProperty("ID") != null)
            this.IDSegnaletica = Integer.parseInt(soap.getProperty("ID").toString());

        if (soap.hasProperty("Descrizione") && soap.getProperty("Descrizione") != null)
            this.setDescrizione(soap.getProperty("Descrizione").toString());

        if (soap.hasProperty("Numero") && soap.getProperty("Numero") != null)
            this.setNumero(Integer.parseInt(soap.getProperty("Numero").toString()));
    }

    @Override
    public Integer getId() {
        // TODO Auto-generated method stub
        return IDSegnaletica;
    }
}