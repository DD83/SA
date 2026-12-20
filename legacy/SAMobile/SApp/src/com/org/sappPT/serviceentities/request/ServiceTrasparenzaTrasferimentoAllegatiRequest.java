package com.org.sappPT.serviceentities.request;

import com.org.sappPT.entities.AuthorizationToken;
import com.org.sappPT.entities.moduli.ModuloTrasparenza;

import java.util.Hashtable;

import org.ksoap2.serialization.KvmSerializable;
import org.ksoap2.serialization.PropertyInfo;

public class ServiceTrasparenzaTrasferimentoAllegatiRequest implements KvmSerializable{
public ServiceTrasparenzaTrasferimentoAllegatiRequest(String token,String protocollo,String nomeFile,String fotoBase64){
		
		
		this.AuthorizationToken=new AuthorizationToken();
		this.AuthorizationToken.SecurityToken=token;
		this.Protocollo=protocollo;
		this.TipoModulo="trasparenza";
		this.NomeFile=nomeFile;
		this.FotoBase64=fotoBase64;
	}
	public ServiceTrasparenzaTrasferimentoAllegatiRequest(){}
	
	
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
        case 2:
            return NomeFile;
        case 3:
            return FotoBase64;
        case 4:
            return TipoModulo;
        
        }
        
        return null;
    }

    public int getPropertyCount() {
        return 5;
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
        case 2:
            
            info.type =PropertyInfo.VECTOR_CLASS;
            info.name = "NomeFile";
            break;
            
        	case 3:
            info.type =PropertyInfo.STRING_CLASS;
            info.name = "FotoBase64";
            break;
        	case 4:
                info.type =PropertyInfo.STRING_CLASS;
                info.name = "TipoModulo";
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
        case 2:
        	NomeFile = (String)value;
            break;
        case 3:
        	TipoModulo = (String)value;
            break;
      
        default:
            break;
        }
    }

private String NomeFile;
    
 private String FotoBase64;

  private String TipoModulo;
  
public String getTipoModulo() {
	return TipoModulo;
}
public void setTipoModulo(String tipoModulo) {
	TipoModulo = tipoModulo;
}
public String getFotoBase64() {
	return FotoBase64;
}
public void setFotoBase64(String fotoBase64) {
	FotoBase64 = fotoBase64;
}
public String getNomeFile() {
	return NomeFile;
}
public void setNomeFile(String nomeFile) {
	NomeFile = nomeFile;
}
private String Protocollo;


public String getProtocollo() {
	return Protocollo;
}
public void setProtocollo(String protocollo) {
	Protocollo = protocollo;
}
  

}
