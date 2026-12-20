package com.org.sappPT.serviceentities.response;

import com.org.sappPT.entities.AuthorizationToken;
import com.org.sappPT.entities.IBaseEntity;
import com.org.sappPT.errors.FormError;

import org.ksoap2.serialization.KvmSerializable;
import org.ksoap2.serialization.PropertyInfo;
import org.ksoap2.serialization.SoapObject;

import java.util.ArrayList;
import java.util.Hashtable;

public class UtenteLoginResponse extends ResponseBase implements KvmSerializable, IBaseEntity {


    public UtenteLoginResponse() {
        this.AuthorizationToken = new AuthorizationToken();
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
            case 2:
                return FormErrors;
            case 3:
                return IsSuccess;
            case 4:
                return IsError;
        }
        return null;
    }

    public int getPropertyCount() {
        return 5;
    }

    public void getPropertyInfo(int index, Hashtable arg1, PropertyInfo info) {
        switch (index) {

            case 0:
                info.type = new AuthorizationToken().getClass();
                info.name = "AuthorizationToken";
                break;
            case 1:
                info.type = new Object().getClass();
                info.name = "UtenteLoginResult";
                break;
            case 2:
                info.type = new ArrayList<FormError>().getClass();
                info.name = "FormErrors";
                break;
            case 3:
                info.type = PropertyInfo.BOOLEAN_CLASS;
                info.name = "IsSuccess";
                break;
            case 4:
                info.type = PropertyInfo.BOOLEAN_CLASS;
                info.name = "IsError";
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
            case 2:
                FormErrors = (ArrayList<FormError>) value;
                break;
            case 3:
                IsSuccess = (Boolean) value;
                break;
            case 4:
                IsError = (Boolean) value;
                break;
            default:
                break;
        }
    }

    public void fillObject(SoapObject response) {
        super.fillObject(response);
        if (this.IsSuccess) {
            SoapObject auth = (SoapObject) response.getProperty("AuthorizationToken");
            this.AuthorizationToken.fillObject(auth);
        }
    }
}