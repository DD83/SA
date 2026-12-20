package com.org.sappPT.action;

import java.net.SocketTimeoutException;
import org.ksoap2.SoapEnvelope;
import org.ksoap2.serialization.PropertyInfo;
import org.ksoap2.serialization.SoapObject;
import org.ksoap2.serialization.SoapSerializationEnvelope;
import org.ksoap2.transport.HttpTransportSE;

import android.os.StrictMode;
import android.util.Log;
import com.org.sappPT.serviceentities.request.ServiceTrasparenzaTrasferimentoAllegatiRequest;
import com.org.sappPT.serviceentities.response.ServiceTrasferimentoAllegatiResponse;
import com.org.sappPT.utils.SALogger;
import com.org.sappPT.utils.StringheUtili;

public class TrasparenzaSfanculatoAction {

	 private static  String SOAP_ACTION = "";
	    private static  String METHOD_NAME = "";
	    private static final String NAMESPACE = "http://sapp.service.com";
	    private static final String URL = StringheUtili.WEBSERVICE+"ServiceAllegati.svc?wsdl";
	    
	public TrasparenzaSfanculatoAction(String token){
		this.token=token;
	}
	private String token;
	
	/*public String UpdateTrasparenza(ModuloTrasparenza moduloTrasparenza){

		 SOAP_ACTION = "http://sapp.service.com/IServiceTrasparenza/TrasparenzaUpdate";
		  METHOD_NAME = "TrasparenzaUpdate";
		  String result=null;
		 try {
			 StrictMode.setThreadPolicy(new StrictMode.ThreadPolicy.Builder()  
		        .detectDiskReads()  
		        .detectDiskWrites()  
		        .detectNetwork()   // or .detectAll() for all detectable problems  
		        .penaltyLog()  
		        .build());  
		StrictMode.setVmPolicy(new StrictMode.VmPolicy.Builder()  
		        .detectLeakedSqlLiteObjects()   
		        .detectLeakedClosableObjects()  
		        .penaltyLog()  
		        .penaltyDeath()  
		        .build()); 
	        	SoapObject request = new SoapObject(NAMESPACE, METHOD_NAME);
	        	ServiceTrasparenzaUpdateRequest ut =new ServiceTrasparenzaUpdateRequest(token,moduloTrasparenza);
	        	PropertyInfo pi = new PropertyInfo();
	        	pi.setName("_trasparenzaUpdateRequest");
	        	pi.setType(ut.getClass());
	        	pi.setValue(ut);
	        	request.addProperty(pi);
	        	SoapSerializationEnvelope envelope = new SoapSerializationEnvelope(SoapEnvelope.VER11);
	            envelope.implicitTypes = true;
	            envelope.setOutputSoapObject(request);
	            HttpTransportSE androidHttpTransport = new HttpTransportSE(URL);
	            androidHttpTransport.debug=true;
	            Marshal floatMarshal = new MarshalFloat();
	            floatMarshal.register(envelope);
	            androidHttpTransport.call(SOAP_ACTION, envelope);
	           String xml= androidHttpTransport.requestDump;
	           Log.i("Request Login", xml );
	           String xml2= androidHttpTransport.responseDump;
	           Log.i("Response Login", xml2 );
	           SoapObject response = (SoapObject)envelope.getResponse();
	           ServiceTrasparenzaUpdateResponse utr= new ServiceTrasparenzaUpdateResponse();
	           utr.fillObject(response);
	           if(!utr.IsSuccess){
	        	   if(utr.FormErrors.size()!=0)
	        	   result=utr.FormErrors.get(0).getErrorDescription();
	        	   else
	        		   result=utr.getError().getErrorDescription();
	           }
	           
	           
	        }
		 catch (SocketTimeoutException e) {
			 Log.e("Error Login", e.getLocalizedMessage() );
			 result= e.getLocalizedMessage();
			}
	        catch (Exception e) {
	        	 Log.e("Error Login", e.getLocalizedMessage() );
	        	 result= e.getLocalizedMessage();
	        }
		 return result;
		
	}*/

	public String TrasparenzaTrasferimentoAllegati(String protocollo,String nomefile,String fotobyte){

		 SOAP_ACTION = "http://sapp.service.com/IServiceAllegati/TrasparenzaTrasferimentoAllegati";
		  METHOD_NAME = "TrasparenzaTrasferimentoAllegati";
		  String result="";
		 try {
			 StrictMode.setThreadPolicy(new StrictMode.ThreadPolicy.Builder()  
		        .detectDiskReads()  
		        .detectDiskWrites()  
		        .detectNetwork()   // or .detectAll() for all detectable problems  
		        .penaltyLog()  
		        .build());  
		StrictMode.setVmPolicy(new StrictMode.VmPolicy.Builder()  
		        .detectLeakedSqlLiteObjects()   
		        .detectLeakedClosableObjects()  
		        .penaltyLog()  
		        .penaltyDeath()  
		        .build()); 
	        	SoapObject request = new SoapObject(NAMESPACE, METHOD_NAME);
	        	ServiceTrasparenzaTrasferimentoAllegatiRequest ut =new ServiceTrasparenzaTrasferimentoAllegatiRequest(token,protocollo,nomefile,fotobyte);
	        	PropertyInfo pi = new PropertyInfo();
	        	pi.setName("_trasparenzaTrasferimentoAllegatiRequest");
	        	pi.setType(ut.getClass());
	        	pi.setValue(ut);
	        	request.addProperty(pi);
	            SoapSerializationEnvelope envelope = new SoapSerializationEnvelope(SoapEnvelope.VER11);
	            envelope.implicitTypes = true;
	            envelope.setOutputSoapObject(request);
	            HttpTransportSE androidHttpTransport = new HttpTransportSE(URL);
	            androidHttpTransport.debug=true;
	            /*Marshal floatMarshal = new MarshalFloat();
	            floatMarshal.register(envelope);*/
	            androidHttpTransport.call(SOAP_ACTION, envelope);
	           String xml= androidHttpTransport.requestDump;
	           Log.i("Request Login", xml );
	           String xml2= androidHttpTransport.responseDump;
	           Log.i("Response Login", xml2 );
	           SoapObject response = (SoapObject)envelope.getResponse();
	           ServiceTrasferimentoAllegatiResponse utr= new ServiceTrasferimentoAllegatiResponse();
	           utr.fillObject(response);
	           if(!utr.IsSuccess){
	        	   if(utr.FormErrors.size()!=0)
	        		   result=utr.FormErrors.get(0).getErrorDescription();
	        	   else
	        		   result=utr.getError().getErrorDescription();
	           }
	           
	           
	        }
		 catch (SocketTimeoutException e) {
			 SALogger.log("TRASPARENZA ACTION", e.getMessage());
			 result=  e.getLocalizedMessage();
			}
	        catch (Exception e) {
	        	SALogger.log("TRASPARENZA ACTION", e.getMessage());
	        	 result=  e.getLocalizedMessage();
	        }
		 return result;
		
	}
	
}
