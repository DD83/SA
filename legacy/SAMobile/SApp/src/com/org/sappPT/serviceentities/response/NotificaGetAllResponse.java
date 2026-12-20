package com.org.sappPT.serviceentities.response;

import com.org.sappPT.entities.IBaseEntity;
import com.org.sappPT.entities.anagrafica.Notifica;

import org.ksoap2.serialization.KvmSerializable;
import org.ksoap2.serialization.PropertyInfo;
import org.ksoap2.serialization.SoapObject;

import java.util.ArrayList;
import java.util.Hashtable;
import java.util.List;
import java.util.Vector;

public class NotificaGetAllResponse extends ResponseBase   implements KvmSerializable,IBaseEntity {
public NotificaGetAllResponse(){this.ListaNotifica=new ArrayList<Notifica>();}
	
public List<Notifica> ListaNotifica;
	
public List<Notifica> getListaNotifica() {
		return ListaNotifica;
	}

	public void setListaNotifica(List<Notifica> nodi) {
		ListaNotifica = nodi;
	}	

public Object getProperty(int arg0) {
      switch(arg0)
      {
      case 0:
          return ListaNotifica;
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
          info.type = new ArrayList<Notifica>().getClass();
          info.name = "ListaNotifica";
          break;
      
      default:break;
      }
  }

  public void setProperty(int index, Object value) {

      switch(index)
      {
      case 0:
    	  ListaNotifica = (ArrayList<Notifica>)value;
          break;
      default:
          break;
      }
  }

  public void fillObject(SoapObject response){
  	super.fillObject(response);
  	Notifica notifica;
  	if(this.IsSuccess && response.hasProperty("ListaNotifica")){
  		
    		Vector nds=(Vector)response.getProperty("ListaNotifica");
		    	for(int i= 0; i< nds.size(); i++){
		    		notifica=new Notifica();
		    		notifica.fillObject((SoapObject)nds.get(i));
		    		this.ListaNotifica.add(notifica);	
    	}
  	}
  }
}