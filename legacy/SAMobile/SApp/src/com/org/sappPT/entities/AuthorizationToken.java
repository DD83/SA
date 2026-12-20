package com.org.sappPT.entities;

import org.ksoap2.serialization.KvmSerializable;
import org.ksoap2.serialization.PropertyInfo;
import org.ksoap2.serialization.SoapObject;

import java.util.Hashtable;

public class AuthorizationToken implements IBaseEntity, KvmSerializable {
    public String SecurityToken;

    public String getSecurityToken() {
        return SecurityToken;
    }

    public void setSecurityToken(String securityToken) {
        SecurityToken = securityToken;
    }

    public Integer IDUtente;

    public Integer getIDUtente() {
        return IDUtente;
    }

    public void setIDUtente(Integer iDUtente) {
        IDUtente = iDUtente;
    }

    public Boolean OperatoreMilano;

    public Boolean getOperatoreMilano() {
        return OperatoreMilano;
    }

    public void setOperatoreMilano(Boolean om) {
        OperatoreMilano = om;
    }

    public void fillObject(SoapObject response) {

        this.SecurityToken = response.getProperty("SecurityToken").toString();
        this.IDUtente = Integer.parseInt(response.getProperty("IDUtente").toString());
        this.OperatoreMilano = Boolean.parseBoolean(response.getProperty("OperatoreMilano").toString());
    }

    public Object getProperty(int arg0) {

        switch (arg0) {
            case 0:
                return IDUtente;
            case 1:
                return SecurityToken;
            case 2:
                return OperatoreMilano;
        }
        return null;
    }

    public int getPropertyCount() {
        return 3;
    }

    public void getPropertyInfo(int index, Hashtable arg1, PropertyInfo info) {
        switch (index) {
            case 0:
                info.type = PropertyInfo.INTEGER_CLASS;
                info.name = "IDUtente";
                break;
            case 1:
                info.type = PropertyInfo.STRING_CLASS;
                info.name = "SecurityToken";
                break;
            case 2:
                info.type = PropertyInfo.BOOLEAN_CLASS;
                info.name = "OperatoreMilano";
                break;

            default:
                break;
        }
    }

    public void setProperty(int index, Object value) {
        switch (index) {
            case 0:
                IDUtente = Integer.parseInt(value.toString());
                break;
            case 1:
                SecurityToken = value.toString();
                break;
            case 2:
                OperatoreMilano = Boolean.parseBoolean(value.toString());
                break;
            default:
                break;
        }
    }
}