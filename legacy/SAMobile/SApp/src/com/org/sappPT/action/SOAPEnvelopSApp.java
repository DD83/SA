package com.org.sappPT.action;

import java.io.IOException;
import java.util.ArrayList;

import org.ksoap2.serialization.KvmSerializable;
import org.ksoap2.serialization.PropertyInfo;
import org.ksoap2.serialization.SoapObject;
import org.ksoap2.serialization.SoapSerializationEnvelope;
import org.xmlpull.v1.XmlSerializer;

public class SOAPEnvelopSApp extends SoapSerializationEnvelope {

	public SOAPEnvelopSApp(int version) {
		super(version);
	}
@Override
	public void writeObjectBody(XmlSerializer writer, KvmSerializable obj) throws IOException
	{
	    // Added this code for parsing attributes of KvmSerializable objects

	    int cnt = obj.getPropertyCount();
	    PropertyInfo info = new PropertyInfo();
	    for (int i = 0; i < cnt; i++)
	    {
	        Object prop = obj.getProperty(i);
	        if(!(prop instanceof SoapObject)) {
	            // prop is a PropertyInfo
	            obj.getPropertyInfo(i, properties, info);

	            // Added this code to parse ArrayList objects in requests
	            if(prop instanceof ArrayList<?>){
	                ArrayList<?> values = (ArrayList<?>)prop;
	                writer.startTag(info.type.toString(), info.name);
	                for(Object o : values){
	                	writer.startTag(info.namespace, o.getClass().getSimpleName());
	                    writeProperty(writer, o, info);
	                    writer.endTag(info.namespace,o.getClass().getSimpleName());
	                }
	                writer.endTag(info.type.toString(), info.name);
	            }else if ((info.flags & PropertyInfo.TRANSIENT) == 0)
	            {
	                writer.startTag(info.namespace, info.name);
	                writeProperty(writer, obj.getProperty(i), info);
	                writer.endTag(info.namespace, info.name);
	            }
	        } else {
	            // prop is a SoapObject
	            SoapObject nestedSoap = (SoapObject)prop;
	            writer.startTag(nestedSoap.getNamespace(), nestedSoap.getName());
	            writeObjectBody(writer, nestedSoap);
	            writer.endTag(nestedSoap.getNamespace(), nestedSoap.getName());
	        }
	    }
	}
}
