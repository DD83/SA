package com.org.sappPT.serviceentities.response;

import java.util.ArrayList;
import java.util.Hashtable;
import com.org.sappPT.entities.AuthorizationToken;
import com.org.sappPT.entities.IBaseEntity;
import com.org.sappPT.errors.FormError;

import org.json.JSONObject;
import org.ksoap2.serialization.KvmSerializable;
import org.ksoap2.serialization.PropertyInfo;
import org.ksoap2.serialization.SoapObject;

public class NotificaGetNumberResponse extends ResponseBase   implements KvmSerializable,IBaseEntity {
	public NotificaGetNumberResponse(){}
	 
	private Integer NumeroNotifiche;
	public Integer getNumeroNotifiche() {
		return NumeroNotifiche;
	}

	public void setNumeroNotifiche(Integer numeroNotifiche) {
		NumeroNotifiche = numeroNotifiche;
	}

	public Object getProperty(int arg0) {
	       
	       switch(arg0)
	       {
	       
	       case 0:
	           return FormErrors;
	       case 1:
	           return IsSuccess;
	       case 2:
	           return IsError;
	      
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
	           info.type = new Object().getClass();
	           info.name = "UtenteLoginResult";
	           break;
	       case 1:
	    	   info.type = new ArrayList<FormError>().getClass();
	           info.name = "FormErrors";
	    	   break;
	       case 2:
	    	   info.type =  PropertyInfo.BOOLEAN_CLASS;
	           info.name = "IsSuccess";
	    	   break;
	       case 3:
	    	   info.type =  PropertyInfo.BOOLEAN_CLASS;
	           info.name = "IsError";
	    	   break;
	       
	       default:break;
	       }
	   }

	   public void setProperty(int index, Object value) {

	       switch(index)
	       {
	       
	       case 0:
	    	   FormErrors = (ArrayList<FormError>)value;
	    	   break;
	       case 1:
	    	   IsSuccess = (Boolean)value;
	    	   break;
	       case 2:
	    	   IsError = (Boolean)value;
	    	   break;  
	      
	       default:
	           break;
	       }
	   }

	   public void fillObject(SoapObject response){
			super.fillObject(response);
		   if(this.IsSuccess && response.hasProperty("NumeroNotifiche"))
			this.NumeroNotifiche=Integer.parseInt(response.getProperty("NumeroNotifiche").toString());
		   
	   	super.fillObject(response);
	   }
	   public void fillObjectfromJSON(JSONObject response){
		   	super.fillObjectfromJSON(response);
		   }
}

