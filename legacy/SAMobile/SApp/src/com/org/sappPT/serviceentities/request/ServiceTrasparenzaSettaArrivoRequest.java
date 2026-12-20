package com.org.sappPT.serviceentities.request;

import com.org.sappPT.entities.AuthorizationToken;

import java.util.Date;
import java.util.Hashtable;

import org.ksoap2.serialization.KvmSerializable;
import org.ksoap2.serialization.PropertyInfo;

public class ServiceTrasparenzaSettaArrivoRequest implements KvmSerializable{
public ServiceTrasparenzaSettaArrivoRequest(String token){
		
		
		this.AuthorizationToken=new AuthorizationToken();
		this.AuthorizationToken.SecurityToken=token;
	}
	public ServiceTrasparenzaSettaArrivoRequest(){}
	
	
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
            return IDTrasparenza;
        
        case 2:
            return Protocollo;
        
        case 3:
            return DataArrivo;
        
        case 4:
            return Longitudine;
        
        case 5:
            return Latitudine;
        
        
        }
        
        return null;
    }

    public int getPropertyCount() {
        return 6;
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
              info.name = "IDTrasparenza";
            
            break;
        case 2:
            
            info.type = PropertyInfo.STRING_CLASS;
            info.name = "Protocollo";
            
            break;
        case 3:
            
            info.type = Date.class;
            info.name = "DataArrivo";
            
            break;
        case 4:
            
        	 info.type = Double.class;
            info.name = "Longitudine";
            break;
            
        case 5:
        	info.type = Double.class;
            info.name = "Latitudine";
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
        	IDTrasparenza = (Integer)value;
            break;
        case 2:
        	Protocollo = (String)value;
            break;
        case 3:
        	DataArrivo = (Date)value;
            break;
        case 4:
        	Longitudine = (Double)value;
            break;
        case 5:
        	Latitudine = (Double)value;
            break;
        default:
        	
            break;
        }
    }


    
    public Integer getIDTrasparenza() {
		return IDTrasparenza;
	}
	public void setIDTrasparenza(Integer iDTrasparenza) {
		IDTrasparenza = iDTrasparenza;
	}
	public String getProtocollo() {
		return Protocollo;
	}
	public void setProtocollo(String protocollo) {
		Protocollo = protocollo;
	}
	public Date getDataArrivo() {
		return DataArrivo;
	}
	public void setDataArrivo(Date dataArrivo) {
		DataArrivo = dataArrivo;
	}
	public Double getLongitudine() {
		return Longitudine;
	}
	public void setLongitudine(Double longitudine) {
		Longitudine = longitudine;
	}
	public Double getLatitudine() {
		return Latitudine;
	}
	public void setLatitudine(Double latitudine) {
		Latitudine = latitudine;
	}
	private Integer IDTrasparenza;
    private String Protocollo;
    private Date  DataArrivo;
    private Double Longitudine;
    private Double Latitudine;
    
    
}
