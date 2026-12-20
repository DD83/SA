package com.org.sappPT.list.serializable;


import java.util.ArrayList;
import java.util.Hashtable;

import org.ksoap2.serialization.KvmSerializable;
import org.ksoap2.serialization.PropertyInfo;

import com.org.sappPT.entities.anagrafica.ElementoDanneggiato;

@SuppressWarnings("serial")
public class SerializableListElementi extends ArrayList<ElementoDanneggiato> implements KvmSerializable {

	//final private static long serialVersionUID = 1166006770093411055L;
	final public static String MAPPING_NAME = "ArrayOfElementoDanneggiato";

	@Override
	public Object getProperty(int arg0) {
	return this.get(arg0); 
	} 

	@Override
	public int getPropertyCount() { 
	return this.size(); 
	} 
	
	@Override
	public void setProperty(int arg0, Object arg1) { 
	this.add((ElementoDanneggiato)arg1); 
	}

	@Override
	public void getPropertyInfo(int arg0, @SuppressWarnings("rawtypes") Hashtable arg1, PropertyInfo arg2) {
		arg2.type = ElementoDanneggiato.class; 
		arg2.name = "ElementoDanneggiato"; 
		
	} 
}
