package com.org.sappPT.serviceentities.request;

import com.org.sappPT.entities.AuthorizationToken;
import com.org.sappPT.entities.moduli.ModuloSversamento;

import java.util.Hashtable;

import org.ksoap2.serialization.KvmSerializable;
import org.ksoap2.serialization.PropertyInfo;

public class ServiceSversamentoUpdateRequest implements KvmSerializable{
public ServiceSversamentoUpdateRequest(String token,ModuloSversamento Pratica){

		this.AuthorizationToken=new AuthorizationToken();
		this.AuthorizationToken.SecurityToken=token;
		this.Pratica=Pratica;
	}
	public ServiceSversamentoUpdateRequest(){}

	public ModuloSversamento getPratica() {
		return Pratica;
	}
	public void setPratica(ModuloSversamento moduloTrasparenza) {
		Pratica = moduloTrasparenza;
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
            return Pratica;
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
            
            info.type = Pratica.getClass();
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
        	Pratica = (ModuloSversamento)value;
            break;
      
        default:
            break;
        }
    }
   public ModuloSversamento Pratica;
}