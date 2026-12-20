package com.org.sappPT.entities.anagrafica;

import java.io.Serializable;
import java.util.Hashtable;

import org.ksoap2.serialization.KvmSerializable;
import org.ksoap2.serialization.PropertyInfo;
import org.ksoap2.serialization.SoapObject;

import com.org.sappPT.entities.IBaseEntity;
import com.org.sappPT.list.serializable.SerializableListElementi;

public class ElementoDanneggiato implements IBaseEntity,Serializable,KvmSerializable{
	private static final long serialVersionUID = 1000L;
	private String CodiceElemento;
	public String getCodiceElemento() {
		return CodiceElemento;
	}
	public void setCodiceElemento(String codiceElemento) {
		this.CodiceElemento = codiceElemento;
	}
	public String getGradoDanno() {
		return GradoDanno;
	}
	public void setGradoDanno(String gradoDanno) {
		this.GradoDanno = gradoDanno;
	}
	private String GradoDanno;
	@Override
	public void fillObject(SoapObject soap) {
		// TODO Auto-generated method stub
		
	}
	
	
	private Integer IDGradoDanno;
	
	


public Integer getIdGradoDanno() {
		return IDGradoDanno;
	}
	public void setIdGradoDanno(Integer idGradoDanno) {
		this.IDGradoDanno = idGradoDanno;
	}
public Object getProperty(int arg0) {
    switch(arg0)
    {
    case 0:
        return CodiceElemento;
    case 1:
        return GradoDanno;
    case 2:
        return IDGradoDanno;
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
    	info.type =PropertyInfo.STRING_CLASS;
        info.name = "CodiceElemento";
        break;
    case 1:
    	info.type = PropertyInfo.INTEGER_CLASS;
        info.name = "GradoDanno";
        break;
    case 2:
    	info.type =PropertyInfo.INTEGER_CLASS;
        info.name = "IDGradoDanno";
        break;
   default:break;
    }
}
@Override
public void setProperty(int arg0, Object arg1) {
	// TODO Auto-generated method stub
	
}


}
