package com.org.sappPT.entities.anagrafica;

import com.org.sappPT.entities.IBaseEntity;

import org.ksoap2.serialization.SoapObject;

import java.io.Serializable;

public class DSVeicoli implements IBaseEntity, BaseAnagrafica, Serializable {
    private static final long serialVersionUID = 1000L;
    private Integer IDDinamica;
    private String descrizione;
    private boolean IsCheck;

    @Override
    public Integer getId() {
        // TODO Auto-generated method stub
        return IDDinamica;
    }

    public void setIDDinamica(Integer idDinamica) {
        this.IDDinamica = idDinamica;
    }

    public String getDescrizione() {
        return descrizione;
    }

    public void setDescrizione(String descrizione) {
        this.descrizione = descrizione;
    }

    public boolean getIsCheck() {
        return IsCheck;
    }

    public void setIsCheck(boolean check) {
        this.IsCheck = check;
    }

    public void fillObject(SoapObject soap) {
        if (soap.hasProperty("ID") && soap.getProperty("ID") != null)
            this.IDDinamica = Integer.parseInt(soap.getProperty("ID").toString());

        if (soap.hasProperty("Descrizione") && soap.getProperty("Descrizione") != null)
            this.setDescrizione(soap.getProperty("Descrizione").toString());

        if (soap.hasProperty("Check") && soap.getProperty("Check") != null)
            this.setIsCheck(Boolean.valueOf(soap.getProperty("Check").toString()));
    }
}