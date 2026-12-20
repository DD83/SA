package com.org.sappPT.webservice;

import java.io.BufferedOutputStream;
import java.io.BufferedReader;
import java.io.ByteArrayOutputStream;
import java.io.File;
import java.io.FileInputStream;
import java.io.FileNotFoundException;
import java.io.FileOutputStream;
import java.io.IOException;
import java.io.InputStreamReader;
import java.io.UnsupportedEncodingException;
import java.net.SocketTimeoutException;

import org.apache.http.HttpResponse;
import org.apache.http.client.ClientProtocolException;
import org.apache.http.client.HttpClient;
import org.apache.http.client.ResponseHandler;
import org.apache.http.client.methods.HttpPost;
import org.apache.http.entity.StringEntity;
import org.apache.http.entity.mime.HttpMultipartMode;
import org.apache.http.entity.mime.MultipartEntity;
import org.apache.http.entity.mime.content.ByteArrayBody;
import org.apache.http.entity.mime.content.FileBody;
import org.apache.http.entity.mime.content.StringBody;
import org.apache.http.impl.client.BasicResponseHandler;
import org.apache.http.impl.client.DefaultHttpClient;

import android.graphics.Bitmap;
import android.graphics.BitmapFactory;
import android.os.Environment;
import android.os.StrictMode;

import com.org.sappPT.utils.SALogger;
import com.org.sappPT.utils.StringheUtili;

public class RestClient {
	public final static String URL = StringheUtili.WEBSERVICE;
	
	public static String TrasparenzaUpdate(String json) throws Exception {
		SALogger.log("RestClient TrasparenzaUpdate", "Chiamata");
		StrictMode.ThreadPolicy policy = new
				StrictMode.ThreadPolicy.Builder()
				.permitAll().build();
				StrictMode.setThreadPolicy(policy);

		HttpClient httpclient = new DefaultHttpClient();
		httpclient.getParams().setBooleanParameter("http.protocol.expect-continue", false);
		HttpPost request = new HttpPost(URL + "ServiceTrasparenza.svc/TrasparenzaUpdate");
		request.addHeader("Content-Type", "application/json; charset=UTF-8");
		ResponseHandler<String> handler = new BasicResponseHandler();
		String result = null;
	
		try {
			StringEntity entity = new StringEntity(json, "UTF-8");
			entity.setContentType("application/json");
			request.setEntity(entity);
			SALogger.log("Trasparenza update URL ", URL);
			SALogger.log("Trasparenza update Entity ", request.toString());
			result = httpclient.execute(request, handler);
	
		}catch (SocketTimeoutException e) {
			SALogger.log("RestClient TrasparenzaUpdate SocketTimeoutException", e.getMessage());
			throw e;
		} catch (UnsupportedEncodingException e) {
			SALogger.log("RestClient TrasparenzaUpdate UnsupportedEncodingException", e.getMessage());
			throw e;
		} catch (ClientProtocolException e) {
			SALogger.log("RestClient TrasparenzaUpdate ClientProtocolException", e.getMessage());
			throw e;
		} catch (IOException e) {
			SALogger.log("RestClient TrasparenzaUpdate IOException", e.getMessage());
			throw e;
		}catch (Exception e) {
			SALogger.log("RestClient TrasparenzaUpdate Exception", e.getMessage());
			throw e;
		}finally{
			if(httpclient.getConnectionManager()!=null)
			httpclient.getConnectionManager().shutdown();
		}
	
		return result;
	}
	
	
	public static String SversamentoUpdate(String json) throws Exception {
		SALogger.log("RestClient SversamentoUpdate", "Chiamata");
		StrictMode.ThreadPolicy policy = new
				StrictMode.ThreadPolicy.Builder()
				.permitAll().build();
				StrictMode.setThreadPolicy(policy);

		HttpClient httpclient = new DefaultHttpClient();
		httpclient.getParams().setBooleanParameter("http.protocol.expect-continue", false);
		HttpPost request = new HttpPost(URL + "ServiceSversamento.svc/SversamentoUpdate");
		request.addHeader("Content-Type", "application/json; charset=UTF-8");
		ResponseHandler<String> handler = new BasicResponseHandler();
		String result = null;
	
		try {
			StringEntity entity = new StringEntity(json, "UTF-8");
			entity.setContentType("application/json");
			request.setEntity(entity);
			SALogger.log("Trasparenza update URL ", URL);
			SALogger.log("Trasparenza update Entity ", request.toString());
			result = httpclient.execute(request, handler);
	
		}catch (SocketTimeoutException e) {
			SALogger.log("RestClient TrasparenzaUpdate SocketTimeoutException", e.getMessage());
			throw e;
		} catch (UnsupportedEncodingException e) {
			SALogger.log("RestClient TrasparenzaUpdate UnsupportedEncodingException", e.getMessage());
			throw e;
		} catch (ClientProtocolException e) {
			SALogger.log("RestClient TrasparenzaUpdate ClientProtocolException", e.getMessage());
			throw e;
		} catch (IOException e) {
			SALogger.log("RestClient TrasparenzaUpdate IOException", e.getMessage());
			throw e;
		}catch (Exception e) {
			SALogger.log("RestClient TrasparenzaUpdate Exception", e.getMessage());
			throw e;
		}finally{
			if(httpclient.getConnectionManager()!=null)
			httpclient.getConnectionManager().shutdown();
		}
	
		return result;
	}
	
	public static String settaArrivo(String json,String service) throws Exception {
		StrictMode.ThreadPolicy policy = new
				StrictMode.ThreadPolicy.Builder()
				.permitAll().build();
				StrictMode.setThreadPolicy(policy);
		HttpClient httpclient = new DefaultHttpClient();
		httpclient.getParams().setBooleanParameter("http.protocol.expect-continue", false);
		HttpPost request = new HttpPost(URL + service+".svc/SettaArrivoSulPosto");
		request.addHeader("Content-Type", "application/json; charset=UTF-8");
		ResponseHandler<String> handler = new BasicResponseHandler();
		String result = null;
	
		try {
			StringEntity entity = new StringEntity(json, "UTF-8");
			entity.setContentType("application/json");
			request.setEntity(entity);
			result = httpclient.execute(request, handler);
	
		}catch (SocketTimeoutException e) {
			SALogger.log("RestClient TrasparenzaUpdate SocketTimeoutException", e.getMessage());
			throw e;
		} catch (UnsupportedEncodingException e) {
			SALogger.log("RestClient TrasparenzaUpdate UnsupportedEncodingException", e.getMessage());
			throw e;
		} catch (ClientProtocolException e) {
			SALogger.log("RestClient TrasparenzaUpdate ClientProtocolException", e.getMessage());
			throw e;
		} catch (IOException e) {
			SALogger.log("RestClient TrasparenzaUpdate IOException", e.getMessage());
			throw e;
		}catch (Exception e) {
			SALogger.log("RestClient TrasparenzaUpdate Exception", e.getMessage());
			throw e;
		}finally{
			if(httpclient.getConnectionManager()!=null)
			httpclient.getConnectionManager().shutdown();
		}
		return result;
	}
	
	public static String settaTermine(String json,String service) throws Exception {
		StrictMode.ThreadPolicy policy = new
				StrictMode.ThreadPolicy.Builder()
				.permitAll().build();
				StrictMode.setThreadPolicy(policy);
		HttpClient httpclient = new DefaultHttpClient();
		httpclient.getParams().setBooleanParameter("http.protocol.expect-continue", false);
		HttpPost request = new HttpPost(URL + service+".svc/SettaTermineChiamata");
		request.addHeader("Content-Type", "application/json; charset=UTF-8");
		ResponseHandler<String> handler = new BasicResponseHandler();
		String result = null;
	
		try {
			StringEntity entity = new StringEntity(json, "UTF-8");
			entity.setContentType("application/json");
			request.setEntity(entity);
			result = httpclient.execute(request, handler);
	
		}catch (SocketTimeoutException e) {
			SALogger.log("RestClient SettaTermineChiamata SocketTimeoutException", e.getMessage());
			throw e;
		} catch (UnsupportedEncodingException e) {
			SALogger.log("RestClient SettaTermineChiamata UnsupportedEncodingException", e.getMessage());
			throw e;
		} catch (ClientProtocolException e) {
			SALogger.log("RestClient SettaTermineChiamata ClientProtocolException", e.getMessage());
			throw e;
		} catch (IOException e) {
			SALogger.log("RestClient SettaTermineChiamata IOException", e.getMessage());
			throw e;
		}catch (Exception e) {
			SALogger.log("RestClient SettaTermineChiamata Exception", e.getMessage());
			throw e;
		}finally{
			if(httpclient.getConnectionManager()!=null)
			httpclient.getConnectionManager().shutdown();
		}
	
		return result;
	}
	
	/*
	public static String settaSversamentoArrivo(String json) throws Exception {
		StrictMode.ThreadPolicy policy = new
				StrictMode.ThreadPolicy.Builder()
				.permitAll().build();
				StrictMode.setThreadPolicy(policy);
		HttpClient httpclient = new DefaultHttpClient();
		httpclient.getParams().setBooleanParameter("http.protocol.expect-continue", false);
		HttpPost request = new HttpPost(URL + "ServiceSversamento.svc/SettaArrivoSulPosto");
		request.addHeader("Content-Type", "application/json; charset=UTF-8");
		ResponseHandler<String> handler = new BasicResponseHandler();
		String result = null;
	
		try {
			StringEntity entity = new StringEntity(json, "UTF-8");
			entity.setContentType("application/json");
			request.setEntity(entity);
			result = httpclient.execute(request, handler);
	
		}catch (SocketTimeoutException e) {
			SALogger.log("RestClient TrasparenzaUpdate SocketTimeoutException", e.getMessage());
			throw e;
		} catch (UnsupportedEncodingException e) {
			SALogger.log("RestClient TrasparenzaUpdate UnsupportedEncodingException", e.getMessage());
			throw e;
		} catch (ClientProtocolException e) {
			SALogger.log("RestClient TrasparenzaUpdate ClientProtocolException", e.getMessage());
			throw e;
		} catch (IOException e) {
			SALogger.log("RestClient TrasparenzaUpdate IOException", e.getMessage());
			throw e;
		}catch (Exception e) {
			SALogger.log("RestClient TrasparenzaUpdate Exception", e.getMessage());
			throw e;
		}finally{
			if(httpclient.getConnectionManager()!=null)
			httpclient.getConnectionManager().shutdown();
		}
	
		return result;
	}
	
	*/
	
	/*
	public static String TrasparenzaTrasferimentoAllegati(String json) throws Exception  {
		StrictMode.ThreadPolicy policy = new
				StrictMode.ThreadPolicy.Builder()
				.permitAll().build();
				StrictMode.setThreadPolicy(policy);
		HttpClient httpclient = new DefaultHttpClient();
		httpclient.getParams().setBooleanParameter("http.protocol.expect-continue", false);
		HttpPost request = new HttpPost(URL + "ServiceTrasparenza.svc/TrasparenzaTrasferimentoAllegati");
		request.addHeader("Content-Type", "application/json; charset=UTF-8");
		ResponseHandler<String> handler = new BasicResponseHandler();
		String result = null;
		try {
			StringEntity entity = new StringEntity(json, "UTF-8");
			 byte[] theByteArray = json.getBytes();
			 int j=theByteArray.length;
			entity.setContentType("application/json");
			request.setEntity(entity);
			result = httpclient.execute(request, handler);
		}catch (SocketTimeoutException e){
		SALogger.log("RestClient TrasparenzaUpdate SocketTimeoutException", e.getMessage());
		throw e;
	} catch (UnsupportedEncodingException e) {
		SALogger.log("RestClient TrasparenzaUpdate UnsupportedEncodingException", e.getMessage());
		throw e;
	} catch (ClientProtocolException e) {
		SALogger.log("RestClient TrasparenzaUpdate ClientProtocolException", e.getMessage());
		throw e;
	} catch (IOException e) {
		SALogger.log("RestClient TrasparenzaUpdate IOException", e.getMessage());
		throw e;
	}catch (Exception e) {
		SALogger.log("RestClient TrasparenzaUpdate Exception", e.getMessage());
		throw e;
		}finally{
		httpclient.getConnectionManager().shutdown();}
	
		return result;
	}
*/
	public static String TrasferimentoAllegati(String securityToken,String protocollo,String nome,String filePath,String tipoModulo) throws Exception{
		StrictMode.ThreadPolicy policy = new
				StrictMode.ThreadPolicy.Builder()
				.permitAll().build();
				StrictMode.setThreadPolicy(policy);
		String serviceAddress=StringheUtili.WEBSERVICE+"ServiceMIMEAllegati.svc";
		 StringBuilder s = new StringBuilder();
			try {
			
	     HttpClient httpClient = new DefaultHttpClient();
	     HttpPost postRequest = new HttpPost(serviceAddress + "/TrasferimentoAllegati");

	     MultipartEntity reqEntity = new MultipartEntity(HttpMultipartMode.BROWSER_COMPATIBLE);
	     reqEntity.addPart("securitytoken", new StringBody("sec_"+securityToken+"_sec"));
	     reqEntity.addPart("protocollo", new StringBody("prot_"+protocollo+"_prot"));
	     reqEntity.addPart("tipo", new StringBody("tmod_"+tipoModulo+"_tmod"));
	     reqEntity.addPart("file", new FileBody(new File(filePath),"image/jpg"));
	     //ByteArrayBody bab = new ByteArrayBody(compressJpegFile(filePath), "16687_forest.jpg");
	    // reqEntity.addPart("file", bab);
	     postRequest.setEntity(reqEntity);
	     HttpResponse response = httpClient.execute(postRequest);
	     BufferedReader reader = new BufferedReader(new InputStreamReader(response.getEntity().getContent(), "UTF-8"));
	     String sResponse;

	     while ((sResponse = reader.readLine()) != null) {
	         s = s.append(sResponse);
	     }
			}catch (SocketTimeoutException e){
				SALogger.log("RestClient TrasparenzaUpdate SocketTimeoutException", e.getMessage());
				throw e;
			} catch (UnsupportedEncodingException e) {
				SALogger.log("RestClient TrasparenzaUpdate UnsupportedEncodingException", e.getMessage());
				throw e;
			} catch (ClientProtocolException e) {
				SALogger.log("RestClient TrasparenzaUpdate ClientProtocolException", e.getMessage());
				throw e;
			} catch (IOException e) {
				SALogger.log("RestClient TrasparenzaUpdate IOException", e.getMessage());
				throw e;
			}catch (Exception e) {
				SALogger.log("RestClient TrasparenzaUpdate Exception", e.getMessage());
				throw e;
				}
			
			return s.toString();
		}
	
	public static byte[] getFoto(String name){
		
		File fl=new File(name);
		byte fileContent[]=null;
		FileInputStream fin=null;
		try {
			fin = new FileInputStream(fl);
			fileContent = new byte[(int)fl.length()];
			fin.read(fileContent);
		} catch (FileNotFoundException e) {
			e.printStackTrace();
		}
		catch (IOException e) {
			// TODO Auto-generated catch block
			e.printStackTrace();
		}finally{
			if(fin!=null)try{fin.close();} catch (IOException e) {
				 System.out.println(e.getMessage());
			}
		}
		return fileContent;
	}
	
	public static byte[] compressJpegFile(String file) {
	    byte[] fileContent=null;
	    File dir=new File(Environment.getExternalStorageDirectory().getPath()+ "/sappandroidCLOPT/");
	    BitmapFactory.Options imageOpts = new BitmapFactory.Options ();
	    Bitmap thumb = Bitmap.createScaledBitmap (BitmapFactory.decodeFile(file), 800, 560, false);
	    ByteArrayOutputStream stream = new ByteArrayOutputStream();
	    thumb.compress(Bitmap.CompressFormat.JPEG, 100, stream);
	    fileContent = stream.toByteArray();
		BufferedOutputStream bos=null;
		try {
			File flfoto=new File(dir,"foto_temp.jpg");
			bos = new BufferedOutputStream(new FileOutputStream(flfoto));
			bos.write(fileContent);
			bos.flush();
			bos.close();
		} catch (FileNotFoundException e1) {
			e1.printStackTrace();
		}
		 catch (IOException e) {
			e.printStackTrace();
		}finally{
			try {
					if(bos!=null)
						bos.close();
				} catch (IOException e) {
					e.printStackTrace();
				}
		}
		return fileContent;
	}	
}