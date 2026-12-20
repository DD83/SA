package com.org.sappPT.serviceentities.response;



import java.util.Hashtable;

import org.ksoap2.serialization.KvmSerializable;
import org.ksoap2.serialization.PropertyInfo;
import org.ksoap2.serialization.SoapObject;

import com.org.sappPT.entities.IBaseEntity;
import com.org.sappPT.entities.moduli.ModuloTrasparenza;


public class NotificaPresaInCaricoResponse extends ResponseBase   implements KvmSerializable,IBaseEntity {
public NotificaPresaInCaricoResponse(){this.modulo=new ModuloTrasparenza();}
	
	public ModuloTrasparenza modulo;
	

	

public ModuloTrasparenza getTrasparenza() {
		return modulo;
	}

	public void setTrasparenza(ModuloTrasparenza trasparenza) {
		this.modulo = trasparenza;
	}

public Object getProperty(int arg0) {
      
      switch(arg0)
      {
      case 0:
          return modulo;
     
      }
      
      return null;
  }

  public int getPropertyCount() {
      return 1;
  }

  public void getPropertyInfo(int index, Hashtable arg1, PropertyInfo info) {
      switch(index)
      {
      case 0:
          info.type = new ModuloTrasparenza().getClass();
          info.name = "modulo";
          break;
      
      default:break;
      }
  }

  public void setProperty(int index, Object value) {

      switch(index)
      {
      case 0:
    	  modulo = (ModuloTrasparenza)value;
          break;
      default:
          break;
      }
  }

  public void fillObject(SoapObject response){
  	super.fillObject(response);
  	if(this.IsSuccess && response.hasProperty("Modulo")){
  		this.modulo=new ModuloTrasparenza();
  		this.modulo.fillObject((SoapObject)response.getProperty("Modulo"));
    	}
  	}
  }
