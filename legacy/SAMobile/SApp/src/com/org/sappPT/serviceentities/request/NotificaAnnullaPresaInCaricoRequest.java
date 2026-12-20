package com.org.sappPT.serviceentities.request;

import com.org.sappPT.entities.AuthorizationToken;

import java.util.Hashtable;

import org.ksoap2.serialization.KvmSerializable;
import org.ksoap2.serialization.PropertyInfo;

public class NotificaAnnullaPresaInCaricoRequest implements KvmSerializable{
public NotificaAnnullaPresaInCaricoRequest(String token,String protocollo){
		
		
		this.AuthorizationToken=new AuthorizationToken();
		this.AuthorizationToken.SecurityToken=token;
		this.Protocollo=protocollo;
		
	}
	public NotificaAnnullaPresaInCaricoRequest(){}
	
	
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
            return Protocollo;
       
        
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
            
            info.type = PropertyInfo.STRING_CLASS;
            info.name = "Protocollo";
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
        	Protocollo = (String)value;
            break;
      
        default:
            break;
        }
    }


   public String getProtocollo() {
		return Protocollo;
	}
	public void setProtocollo(String protocollo) {
		this.Protocollo = protocollo;
	}
private String Protocollo;
}
