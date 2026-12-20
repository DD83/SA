package com.org.sappPT.serviceentities.request;

import com.org.sappPT.entities.AuthorizationToken;

import java.util.Hashtable;

import org.ksoap2.serialization.KvmSerializable;
import org.ksoap2.serialization.PropertyInfo;

public class NotificaPresaInCaricoRequest implements KvmSerializable{
public NotificaPresaInCaricoRequest(String token,Integer idnotifica,String identificativotablet){
		
		
		this.AuthorizationToken=new AuthorizationToken();
		this.AuthorizationToken.SecurityToken=token;
		this.IDNotifica=idnotifica;
		this.IdentificativoTablet=identificativotablet;
	}
	public NotificaPresaInCaricoRequest(){}
	
	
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
            return IDNotifica;
        case 2:
            return IdentificativoTablet;
        
        }
        
        return null;
    }

    public int getPropertyCount() {
        return 3;
    }

    public void getPropertyInfo(int index, Hashtable arg1, PropertyInfo info) {
        switch(index)
        {
        case 0:
          
            info.type = AuthorizationToken.getClass();
            info.name = "AuthorizationToken";
            break;
        case 1:
            
            info.type = PropertyInfo.INTEGER_CLASS;
            info.name = "IDNotifica";
            break;
        case 2:
            
            info.type = PropertyInfo.STRING_CLASS;
            info.name = "IdentificativoTablet";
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
        	IDNotifica = (Integer)value;
            break;
        case 2:
        	IdentificativoTablet = (String)value;
            break;
        default:
            break;
        }
    }


   public Integer IDNotifica;
    public Integer getIdNotifica() {
	return IDNotifica;
}
public void setIdNotifica(Integer idNotifica) {
	this.IDNotifica = idNotifica;
}
public String getIdentificativoTablet() {
	return IdentificativoTablet;
}
public void setIdentificativoTablet(String identificativoTablet) {
	this.IdentificativoTablet = identificativoTablet;
}
	public String IdentificativoTablet;
}
