package com.org.sappPT.serviceentities.request;

import com.org.sappPT.entities.AuthorizationToken;
import com.org.sappPT.entities.moduli.ModuloTrasparenza;

import java.util.Hashtable;

import org.ksoap2.serialization.KvmSerializable;
import org.ksoap2.serialization.PropertyInfo;

public class ServiceTrasparenzaUpdateRequest implements KvmSerializable{

	public ServiceTrasparenzaUpdateRequest(String token,ModuloTrasparenza moduloTrasparenza){
		this.AuthorizationToken=new AuthorizationToken();
		this.AuthorizationToken.SecurityToken=token;
		this.ModuloTrasparenza=moduloTrasparenza;
	}
	public ServiceTrasparenzaUpdateRequest(){}
	
	public ModuloTrasparenza getModuloTrasparenza() {
		return ModuloTrasparenza;
	}
	public void setModuloTrasparenza(ModuloTrasparenza moduloTrasparenza) {
		ModuloTrasparenza = moduloTrasparenza;
	}
	public AuthorizationToken getAuthorizationToken() {
		return AuthorizationToken;
	}
	public void setAuthorizationToken(AuthorizationToken authorizationToken) {
		AuthorizationToken = authorizationToken;
	}
	public AuthorizationToken AuthorizationToken;
		
	public Object getProperty(int arg0) {
        
        switch(arg0)
        {
        case 0:
            return AuthorizationToken;
        case 1:
            return ModuloTrasparenza;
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
            info.type = AuthorizationToken.getClass();
            info.name = "AuthorizationToken";
            break;
        case 1:
            info.type = ModuloTrasparenza.getClass();
            info.name = "ModuloTrasparenza";
            break;
        default:break;
        }
    }

    public void setProperty(int index, Object value) {
        switch(index)
        {
        case 0:
        	AuthorizationToken = (AuthorizationToken)value;
            break;
        case 1:
        	ModuloTrasparenza = (ModuloTrasparenza)value;
            break;
      
        default:
            break;
        }
    }
   public ModuloTrasparenza ModuloTrasparenza;
}
