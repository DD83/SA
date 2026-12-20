package com.org.sappPT.action;

import android.content.Context;
import android.os.StrictMode;
import android.util.Log;

import com.org.sappPT.entities.anagrafica.Notifica;
import com.org.sappPT.entities.moduli.ModuloSversamento;
import com.org.sappPT.entities.moduli.ModuloTrasparenza;
import com.org.sappPT.errors.ErrorCodes;
import com.org.sappPT.errors.ErrorSeverity;
import com.org.sappPT.errors.SAException;
import com.org.sappPT.serviceentities.request.NotificaAnnullaPresaInCaricoRequest;
import com.org.sappPT.serviceentities.request.NotificaGetAllRequest;
import com.org.sappPT.serviceentities.request.NotificaGetNumberRequest;
import com.org.sappPT.serviceentities.request.NotificaPresaInCaricoRequest;
import com.org.sappPT.serviceentities.response.NotificaAnnullaPresaInCaricoResponse;
import com.org.sappPT.serviceentities.response.NotificaGetAllResponse;
import com.org.sappPT.serviceentities.response.NotificaGetNumberResponse;
import com.org.sappPT.serviceentities.response.NotificaPresaInCaricoResponse;
import com.org.sappPT.serviceentities.response.NotificaPresaInCaricoSvResponse;
import com.org.sappPT.utils.StringheUtili;

import org.ksoap2.SoapEnvelope;
import org.ksoap2.serialization.Marshal;
import org.ksoap2.serialization.MarshalFloat;
import org.ksoap2.serialization.PropertyInfo;
import org.ksoap2.serialization.SoapObject;
import org.ksoap2.serialization.SoapSerializationEnvelope;
import org.ksoap2.transport.HttpTransportSE;

import java.net.SocketTimeoutException;
import java.util.List;

//import com.org.sappPT.serviceentities.request.UtenteLoginRequest;
//import com.org.sappPT.serviceentities.response.UtenteLoginResponse;

public class NotificheAction {
		private static  String SOAP_ACTION = "";
	    private static  String METHOD_NAME = "";
	    private static final String NAMESPACE =  "http://sapp.service.com";
	    private static final String URL = StringheUtili.WEBSERVICE+"ServiceNotifica.svc?wsdl";
	    private Context ctx;
	    
	public NotificheAction(Context ctx,String token){
		this.token=token;
		this.ctx=ctx;
	}
	private String token;
	
	public List<Notifica> GetAllNotifiche() throws Exception{
		SOAP_ACTION = "http://sapp.service.com/IServiceNotifica/NotificaGetAll";
	    METHOD_NAME = "NotificaGetAll";
		List<Notifica> auth=null;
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
	        NotificaGetAllRequest ut =new NotificaGetAllRequest(token);
	        	PropertyInfo pi = new PropertyInfo();
	        	pi.setName("notificaGetAllRequest");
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
	           //String xml= androidHttpTransport.requestDump;
	           //Log.i("Request Login", xml );
	           //String xml2= androidHttpTransport.responseDump;
	           //Log.i("Response Login", xml2 );
	           SoapObject response = (SoapObject)envelope.getResponse();
	           NotificaGetAllResponse utr= new NotificaGetAllResponse();
	           utr.fillObject(response);
	           if(utr.IsSuccess)
	           auth=utr.ListaNotifica;
	           else{
	        	   if (utr.FormErrors!=null && utr.FormErrors.size()>0)
	        		   throw new SAException(ErrorCodes.FORM_ERROR, utr.FormErrors.get(0).getErrorDescription(),ErrorSeverity.FORM_ERROR);
	        	   else
	        		   throw new SAException(ErrorCodes.WEBSERVICE_ERROR, utr.getError().ErrorDescription,ErrorSeverity.HIGH);
	           }
	           
	        }
		 catch (SocketTimeoutException e) {
				throw e;
			}
	        catch (Exception e) {
	        	 throw e;
	        }
		 return auth;
	}

	
	public ModuloTrasparenza PresaInCaricoNotifica(Integer idNotifica,String idTablet) throws Exception{
		SOAP_ACTION = "http://sapp.service.com/IServiceNotifica/NotificaPresaInCarico";
	    METHOD_NAME = "NotificaPresaInCarico";
		ModuloTrasparenza modulo=null;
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
	        	NotificaPresaInCaricoRequest ut =new NotificaPresaInCaricoRequest(token,idNotifica,idTablet);
	        	PropertyInfo pi = new PropertyInfo();
	        	pi.setName("notificaPresaInCaricoRequest");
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
	           //String xml= androidHttpTransport.requestDump;
	           //Log.i("Request Login", xml );
	           //String xml2= androidHttpTransport.responseDump;
	           //Log.i("Response Login", xml2 );
	           SoapObject response = (SoapObject)envelope.getResponse();
	           NotificaPresaInCaricoResponse utr= new NotificaPresaInCaricoResponse();
	           utr.fillObject(response);
	           if(utr.IsSuccess)
	        	   modulo=utr.modulo;
	           else{
	        	   if (utr.FormErrors!=null && utr.FormErrors.size()>0)
	        		   throw new SAException(ErrorCodes.FORM_ERROR, utr.FormErrors.get(0).getErrorDescription(),ErrorSeverity.FORM_ERROR);
	        	   else
	        		   throw new SAException(ErrorCodes.WEBSERVICE_ERROR, utr.getError().ErrorDescription,ErrorSeverity.HIGH);
	           }
	           
	        }
		 catch (SocketTimeoutException e) {
				throw e;
			}
	        catch (Exception e) {
	        	 throw e;
	        }
		 return modulo;
	}

	public ModuloSversamento PresaInCaricoNotificaSv(Integer idNotifica,String idTablet) throws Exception{
		SOAP_ACTION = "http://sapp.service.com/IServiceNotifica/NotificaPresaInCaricoSv";
	    METHOD_NAME = "NotificaPresaInCaricoSv";
	    ModuloSversamento modulo=null;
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
	        	NotificaPresaInCaricoRequest ut =new NotificaPresaInCaricoRequest(token,idNotifica,idTablet);
	        	PropertyInfo pi = new PropertyInfo();
	        	pi.setName("notificaPresaInCaricoRequest");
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
	           //String xml= androidHttpTransport.requestDump;
	           //Log.i("Request Login", xml );
	           //String xml2= androidHttpTransport.responseDump;
	           //Log.i("Response Login", xml2 );
	           SoapObject response = (SoapObject)envelope.getResponse();
	           NotificaPresaInCaricoSvResponse utr= new NotificaPresaInCaricoSvResponse();
	           utr.fillObject(response);
	           if(utr.IsSuccess)
	        	   modulo=utr.modulo;
	           else{
	        	   if (utr.FormErrors!=null && utr.FormErrors.size()>0)
	        		   throw new SAException(ErrorCodes.FORM_ERROR, utr.FormErrors.get(0).getErrorDescription(),ErrorSeverity.FORM_ERROR);
	        	   else
	        		   throw new SAException(ErrorCodes.WEBSERVICE_ERROR, utr.getError().ErrorDescription,ErrorSeverity.HIGH);
	           }
	        }
		 catch (SocketTimeoutException e) {
				throw e;
			}
	        catch (Exception e) {
	        	 throw e;
	        }
		 return modulo;
	}

	public String AnnullaPresaInCaricoNotifica(String protocollo) throws Exception{
		SOAP_ACTION = "http://sapp.service.com/IServiceNotifica/NotificaAnnullaPresaInCarico";
	    METHOD_NAME = "NotificaAnnullaPresaInCarico";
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
	        	NotificaAnnullaPresaInCaricoRequest ut =new NotificaAnnullaPresaInCaricoRequest(token,protocollo);
	        	PropertyInfo pi = new PropertyInfo();
	        	pi.setName("notificaAnnullaPresaInCaricoRequest");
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
	           //String xml= androidHttpTransport.requestDump;
	           //Log.i("Request Login", xml );
	           //String xml2= androidHttpTransport.responseDump;
	           //Log.i("Response Login", xml2 );
	           SoapObject response = (SoapObject)envelope.getResponse();
	           NotificaAnnullaPresaInCaricoResponse utr= new NotificaAnnullaPresaInCaricoResponse();
	           utr.fillObject(response);
	           if(utr.IsSuccess)
	        	   result="";
	           else{
	        	   if (utr.FormErrors!=null && utr.FormErrors.size()>0)
	        		   throw new SAException(ErrorCodes.FORM_ERROR, utr.FormErrors.get(0).getErrorDescription(),ErrorSeverity.FORM_ERROR);
	        	   else
	        		   throw new SAException(ErrorCodes.WEBSERVICE_ERROR, utr.getError().ErrorDescription,ErrorSeverity.HIGH);
	           }
	           
	        }
		 catch (SocketTimeoutException e) {
				throw e;
			}
	        catch (Exception e) {
	        	 throw e;
	        }
		 return result;
		
	}

	public Integer NotificaGetNumber() throws Exception{
		SOAP_ACTION = "http://sapp.service.com/IServiceNotifica/NotificaGetNumber";
	    METHOD_NAME = "NotificaGetNumber";
		Integer number;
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
	        	NotificaGetNumberRequest ut =new NotificaGetNumberRequest(token);
	        	PropertyInfo pi = new PropertyInfo();
	        	pi.setName("notificaGetNumberRequest");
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
	           NotificaGetNumberResponse utr= new NotificaGetNumberResponse();
	           utr.fillObject(response);
	           if(utr.IsSuccess)
	        	   number=utr.getNumeroNotifiche();
	           else{
	        	   if (utr.FormErrors!=null && utr.FormErrors.size()>0)
	        		   throw new SAException(ErrorCodes.FORM_ERROR, utr.FormErrors.get(0).getErrorDescription(),ErrorSeverity.FORM_ERROR);
	        	   else
	        		   throw new SAException(ErrorCodes.WEBSERVICE_ERROR, utr.getError().ErrorDescription,ErrorSeverity.HIGH);
	           }
	           
	        }
		 catch (SocketTimeoutException e) {
				throw e;
			}
	        catch (Exception e) {
	        	 throw e;
	        }
		 return number;
	}
}