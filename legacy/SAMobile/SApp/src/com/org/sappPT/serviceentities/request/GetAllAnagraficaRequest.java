package com.org.sappPT.serviceentities.request;

import java.util.Hashtable;

import org.ksoap2.serialization.KvmSerializable;
import org.ksoap2.serialization.PropertyInfo;

import com.org.sappPT.entities.AuthorizationToken;

public class GetAllAnagraficaRequest implements KvmSerializable {
    public GetAllAnagraficaRequest(String token) {
        this.AuthorizationToken = new AuthorizationToken();
        this.AuthorizationToken.SecurityToken = token;
    }

    public GetAllAnagraficaRequest() {
    }

    public AuthorizationToken getAuthorizationToken() {
        return AuthorizationToken;
    }

    public void setAuthorizationToken(AuthorizationToken authorizationToken) {
        AuthorizationToken = authorizationToken;
    }

    public AuthorizationToken AuthorizationToken;


    public Object getProperty(int arg0) {

        switch (arg0) {
            case 0:
                return AuthorizationToken;
        }
        return null;
    }

    public int getPropertyCount() {
        return 1;
    }

    public void getPropertyInfo(int index, Hashtable arg1, PropertyInfo info) {
        switch (index) {
            case 0:

                info.type = AuthorizationToken.getClass();
                info.name = "AuthorizationToken";
                break;
            default:
                break;
        }
    }

    public void setProperty(int index, Object value) {
        switch (index) {
            case 0:
                AuthorizationToken = (AuthorizationToken) value;
                break;
            default:
                break;
        }
    }
}