package com.org.sappPT.errors;

import org.json.JSONException;
import org.json.JSONObject;
import org.ksoap2.serialization.SoapObject;

import android.util.Log;

import com.org.sappPT.entities.IBaseEntity;

public class FormError implements IBaseEntity {
	
	public FormError(){}
     public  FormError(String _Description){
         this.ErrorCode = ErrorCodes.REQUIRED_FIELD;
         this.ErrorDescription = _Description;
     }
     public FormError(Integer _Code, String _Description, Integer _Severity){
         this.ErrorCode = _Code;
        		 this.ErrorDescription = _Description;
        				 this.Severity = _Severity;
     }
     
     
     public Integer getErrorCode() {
		return ErrorCode;
	}
	public void setErrorCode(Integer errorCode) {
		ErrorCode = errorCode;
	}
	public Integer getSeverity() {
		return Severity;
	}
	public void setSeverity(Integer severity) {
		Severity = severity;
	}
	public String getErrorDescription() {
		return ErrorDescription;
	}
	public void setErrorDescription(String errorDescription) {
		ErrorDescription = errorDescription;
	}

	public Integer ErrorCode;

    
     public Integer Severity;

    
     public String ErrorDescription;
     
	
	
	
	  public void fillObject(SoapObject response){
	    	this.ErrorCode=Integer.parseInt(response.getProperty("ErrorCode").toString());
	    	this.Severity=Integer.parseInt(response.getProperty("Severity").toString());
	    	this.ErrorDescription=response.getProperty("ErrorDescription").toString();
	    }
	  public void fillObjectfromJSON(JSONObject response){
		  
		  try {
			  if(response.has("ErrorCode"))
				  this.ErrorCode=response.getInt("ErrorCode");
			  if(response.has("Severity"))
				  this.Severity=response.getInt("Severity");
			  if(response.has("ErrorDescription"))
				  this.ErrorDescription=response.getString("ErrorDescription");
		} catch (JSONException e) {
			Log.e("Errore nel parsing di FormError",e.getMessage());
		}
	    	
	  }

}
