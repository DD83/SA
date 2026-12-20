package com.org.sappPT.serviceentities.request;

import org.ksoap2.serialization.KvmSerializable;
import org.ksoap2.serialization.PropertyInfo;

import java.util.Hashtable;

public class UtenteLoginTestRequest implements KvmSerializable {
    public UtenteLoginTestRequest(String nome, String cognome, String email, String cellulare) {

        this.nome = nome;
        this.cognome = cognome;
        this.email = email;
        this.cellulare = cellulare;
    }

    public UtenteLoginTestRequest() {}

    public String nome;
    public String cognome;
    public String email;
    public String cellulare;

    public Object getProperty(int arg0) {

        switch (arg0) {
            case 0:
                return nome;
            case 1:
                return cognome;
            case 2:
                return email;
            case 4:
                return cellulare;
        }
        return null;
    }

    public int getPropertyCount() {
        return 4;
    }

    public void getPropertyInfo(int index, Hashtable arg1, PropertyInfo info) {
        switch (index) {
            case 0:
                info.type = PropertyInfo.STRING_CLASS;
                info.name = "nome";
                break;
            case 1:
                info.type = PropertyInfo.STRING_CLASS;
                info.name = "cognome";
                break;
            case 2:
                info.type = PropertyInfo.STRING_CLASS;
                info.name = "email";
                break;
            case 3:
                info.type = PropertyInfo.STRING_CLASS;
                info.name = "cellulare";
                break;
            default:
                break;
        }
    }

    public void setProperty(int index, Object value) {
        switch (index) {
            case 0:
                nome = value.toString();
                break;
            case 1:
                cognome = value.toString();
                break;
            case 2:
                email = value.toString();
            case 3:
                cellulare = value.toString();
            default:
                break;
        }
    }
}