package com.org.sappPT;

import android.content.Context;
import android.content.Intent;
import android.provider.Settings.Secure;
import android.util.Log;

import com.google.android.gcm.GCMBaseIntentService;

import org.apache.http.HttpEntity;
import org.apache.http.client.HttpClient;
import org.apache.http.client.methods.HttpPost;
import org.apache.http.entity.StringEntity;
import org.apache.http.impl.client.DefaultHttpClient;
import org.apache.http.message.BasicHttpResponse;
import org.apache.http.protocol.HTTP;
import org.apache.http.util.EntityUtils;

import java.io.IOException;
    
/**
 * IntentService responsible for handling GCM messages.
 */
public class GCMIntentService extends GCMBaseIntentService {

    public GCMIntentService() {
        super("379463826557");
        Log.i("GCMIntentService","Creato");
    }

    /**
     * Issues a notification to inform the user that server has sent a message.
     */
    @SuppressWarnings("deprecation")
	private static void generateNotification(Context context, String message,String testo) {
		// long when = System.currentTimeMillis();
		//NotificationManager notificationManager = (NotificationManager) context
		//      .getSystemService(Context.NOTIFICATION_SERVICE);
		//Notification notification = new Notification(R.drawable.sa,
		//      message, when);
		//String title = message;
		//Intent notificationIntent = new Intent(context,
		//       NotificheActivity.class);
        // set intent so it does not start a new activity
		//notificationIntent.setFlags(Intent.FLAG_ACTIVITY_CLEAR_TOP
		//       | Intent.FLAG_ACTIVITY_SINGLE_TOP);
		//PendingIntent intent = PendingIntent.getActivity(context, 0,
		//        notificationIntent, 0);
		//notification.setLatestEventInfo(context, title, testo, intent);
		//notification.flags |= Notification.FLAG_AUTO_CANCEL;
		//notification.defaults |= Notification.DEFAULT_SOUND;
       	//notification.sound= Uri.parse("android.resource://com.myPackageName.org/" + R.raw.train_horn);
		//notificationManager.notify(0, notification);
    }

    @Override
    protected void onError(Context arg0, String arg1) {
    	Log.d("GCM", arg1);
    }

    @Override
    protected void onMessage(Context arg0, Intent arg1) {
    	
		HttpPost httppost = new HttpPost("http://coiftp.cloudapp.net:88/NotificationPusher/NotificationService");
        StringEntity se;

        Log.d("GCM", "RECIEVED A MESSAGE");
        // Get the data from intent and send to notificaion bar
        try {
        	/********ITA************/
    		/*SoapObject request = new SoapObject("http://services.notifications.org.com", "RegisterRecievedNotification");
    		request.addProperty("id", arg1.getStringExtra("idnotifica"));
    		SoapSerializationEnvelope envelope = new SoapSerializationEnvelope(
    		        SoapEnvelope.VER11);
    		envelope.dotNet = true;
    		envelope.setOutputSoapObject(request);
    		
            Marshal floatMarshal = new MarshalFloat();
            floatMarshal.register(envelope);
    		HttpTransportSE androidHttpTransport = new HttpTransportSE("http://2.228.12.74:8083/NotificationPusher/services/NotificationManager?wsdl");
			androidHttpTransport.call("http://services.notifications.org.com/RegisterRecievedNotification", envelope);
    			//Object result = envelope.getResponse();	*/
        	/********MULTI************/
    		String  SOAPRequestXML="<soapenv:Envelope xmlns:soapenv=\"http://schemas.xmlsoap.org/soap/envelope/\" xmlns:ser=\"http://services.notifications.org.com/\">" +
									"<soapenv:Header/>" +
									"<soapenv:Body>" +
									"<ser:RegisterRecievedNotification>" +
									"<id>" + arg1.getStringExtra("idnotifica") + "</id>" +
									"</ser:RegisterRecievedNotification>" +
									"</soapenv:Body>" +
									"</soapenv:Envelope>";
    		
    		System.out.println("request is "+ SOAPRequestXML+"!!!");
    		se = new StringEntity(SOAPRequestXML,HTTP.UTF_8);
    		
    		se.setContentType("text/xml");  
    		httppost.setHeader("Accept-Charset","utf-8");
    		httppost.setHeader("Accept","text/xml,application/text+xml,application/soap+xml");
    		httppost.setEntity(se);  

    		HttpClient httpclient = new DefaultHttpClient();
    		BasicHttpResponse httpResponse = 
    		(BasicHttpResponse) httpclient.execute(httppost);
    		HttpEntity resEntity = httpResponse.getEntity();
    		System.out.println(EntityUtils.toString(resEntity));
    		
//        	SoapObject request = new SoapObject("http://services.notifications.org.com", "RegisterRecievedNotification");
//    		request.addProperty("id", arg1.getStringExtra("idnotifica"));
//    		SoapSerializationEnvelope envelope = new SoapSerializationEnvelope(
//    		        SoapEnvelope.VER11);
//    		envelope.dotNet = true;
//    		envelope.setOutputSoapObject(request);
//    		
//            Marshal floatMarshal = new MarshalFloat();
//            floatMarshal.register(envelope);
//    		HttpTransportSE androidHttpTransport = new HttpTransportSE("http://coiftp.cloudapp.net:88/NotificationPusher/NotificationService?wsdl");
//    			androidHttpTransport.call("http://services.notifications.org.com/RegisterRecievedNotification", envelope);
    			//Object result = envelope.getResponse();
    		} catch (IOException e) {
    			// TODO Auto-generated catch block
    			e.printStackTrace();
//    		} catch (XmlPullParserException e) {
//    			// TODO Auto-generated catch block
//    			e.printStackTrace();
    		}
        generateNotification(arg0, arg1.getStringExtra("message"),arg1.getStringExtra("text"));
    }

    @Override
    protected void onRegistered(Context arg0, String arg1) {
    	
		HttpPost httppost = new HttpPost("http://coiftp.cloudapp.net:88/NotificationPusher/TabletService");          
        StringEntity se;
		Log.d("GCM", arg1);
		
		try {
		String android_id = Secure.getString(getBaseContext().getContentResolver(), Secure.ANDROID_ID);
		/********ITA************/
		/*SoapObject request = new SoapObject("http://services.notifications.org.com", "Register");
		request.addProperty("idtablet", android_id);
		request.addProperty("idgcm", arg1);
		SoapSerializationEnvelope envelope = new SoapSerializationEnvelope(
		        SoapEnvelope.VER11);
		envelope.dotNet = true;
		envelope.setOutputSoapObject(request);
		HttpTransportSE androidHttpTransport = new HttpTransportSE("http://2.228.12.74:8083/NotificationPusher/services/TabletRegistrator?wsdl");
			androidHttpTransport.call("http://services.notifications.org.com/Register", envelope);
			//Object result = envelope.getResponse();	*/
		/************MULTI************/
		String  SOAPRequestXML="<soapenv:Envelope xmlns:soapenv=\"http://schemas.xmlsoap.org/soap/envelope/\" xmlns:ser=\"http://services.notifications.org.com/\">"+
  				"<soapenv:Header/>"+
  					"<soapenv:Body>"+
  					"<ser:RegistraTablet>"+
  					"<serial>" + android_id + "</serial>"+
  					"<idgmc>" + arg1 + "</idgmc>"+
  					"</ser:RegistraTablet>"+
  					"</soapenv:Body>"+
  					"</soapenv:Envelope>";
		System.out.println("request is "+ SOAPRequestXML+"!!!");
		se = new StringEntity(SOAPRequestXML,HTTP.UTF_8);
		
		se.setContentType("text/xml");  
		httppost.setHeader("Accept-Charset","utf-8");
		httppost.setHeader("Accept","text/xml,application/text+xml,application/soap+xml");
		httppost.setEntity(se);  

		HttpClient httpclient = new DefaultHttpClient();
		BasicHttpResponse httpResponse = 
		(BasicHttpResponse) httpclient.execute(httppost);
		HttpEntity resEntity = httpResponse.getEntity();
		System.out.println(EntityUtils.toString(resEntity));
		
//		SoapObject request = new SoapObject("http://services.notifications.org.com", "RegistraTablet");
//		request.addProperty("serial", android_id);
//		request.addProperty("idgcm", arg1);
//		
//		SoapSerializationEnvelope envelope = new SoapSerializationEnvelope(SoapEnvelope.VER11);
//		envelope.dotNet = true;
//		envelope.setOutputSoapObject(request);
//		
//		HttpTransportSE androidHttpTransport = new HttpTransportSE("http://coiftp.cloudapp.net:88/NotificationPusher/TabletService?wsdl");
//			androidHttpTransport.call("http://services.notifications.org.com/RegistraTablet", envelope);
//			Object result = envelope.getResponse();	
		
		} catch (IOException e) {
			// TODO Auto-generated catch block
			e.printStackTrace();
		} 
    }

    @Override
    protected void onUnregistered(Context arg0, String arg1) {

		HttpPost httppost = new HttpPost("http://coiftp.cloudapp.net:88/NotificationPusher/TabletService");          
        StringEntity se;
    	Log.d("GCM", arg1);
    	
    	try {
    		String android_id = Secure.getString(getBaseContext().getContentResolver(),Secure.ANDROID_ID);
    		/********ITA************/
    		/*SoapObject request = new SoapObject("http://services.notifications.org.com", "UnRegister");
    		request.addProperty("idtablet", android_id);
    		SoapSerializationEnvelope envelope = new SoapSerializationEnvelope(
    		        SoapEnvelope.VER11);
    		envelope.dotNet = true;
    		envelope.setOutputSoapObject(request);
    		HttpTransportSE androidHttpTransport = new HttpTransportSE("http://2.228.12.74:8083/NotificationPusher/services/TabletRegistrator?wsdl");
    			androidHttpTransport.call("http://services.notifications.org.com/UnRegister", envelope);
    			//Object result = envelope.getResponse();	*/
    		/************MULTI************/
    		String  SOAPRequestXML="<soapenv:Envelope xmlns:soapenv=\"http://schemas.xmlsoap.org/soap/envelope/\" xmlns:ser=\"http://services.notifications.org.com/\">"+
									"<soapenv:Header/>"+
									"<soapenv:Body>"+
									"<ser:Unregister>"+
									"<serial>" + android_id + "</serial>"+
									"</ser:Unregister>"+
									"</soapenv:Body>"+
									"</soapenv:Envelope>";
    		
    		System.out.println("request is "+ SOAPRequestXML+"!!!");
    		se = new StringEntity(SOAPRequestXML,HTTP.UTF_8);
    		
    		se.setContentType("text/xml");  
    		httppost.setHeader("Accept-Charset","utf-8");
    		httppost.setHeader("Accept","text/xml,application/text+xml,application/soap+xml");
    		httppost.setEntity(se);  

    		HttpClient httpclient = new DefaultHttpClient();
    		BasicHttpResponse httpResponse = 
    		(BasicHttpResponse) httpclient.execute(httppost);
    		HttpEntity resEntity = httpResponse.getEntity();
    		System.out.println(EntityUtils.toString(resEntity));
    		
//    		SoapObject request = new SoapObject("http://services.notifications.org.com", "Unregister");
//    		request.addProperty("serial", android_id);
//    		SoapSerializationEnvelope envelope = new SoapSerializationEnvelope(
//    		        SoapEnvelope.VER11);
//    		envelope.dotNet = true;
//    		envelope.setOutputSoapObject(request);
//    		HttpTransportSE androidHttpTransport = new HttpTransportSE("http://coiftp.cloudapp.net:88/NotificationPusher/TabletService?wsdl");
//    			androidHttpTransport.call("http://services.notifications.org.com/Unregister", envelope);
    			//Object result = envelope.getResponse();
    		} catch (IOException e) {
    			// TODO Auto-generated catch block
    			e.printStackTrace();
//    		} catch (XmlPullParserException e) {
//    			// TODO Auto-generated catch block
//    			e.printStackTrace();
    		}
    }
}