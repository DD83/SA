package com.org.sappPT.login;

import android.content.Context;
import android.os.StrictMode;
import androidx.annotation.NonNull;
import android.util.Log;

import com.google.gson.Gson;
import com.google.gson.GsonBuilder;
import com.google.gson.JsonArray;
import com.org.sappPT.entities.AuthorizationToken;

import org.apache.http.client.HttpClient;
import org.apache.http.client.ResponseHandler;
import org.apache.http.client.methods.HttpPost;
import org.apache.http.entity.StringEntity;
import org.apache.http.impl.client.BasicResponseHandler;
import org.apache.http.impl.client.DefaultHttpClient;
import org.apache.http.params.HttpConnectionParams;
import org.json.JSONObject;
import org.ksoap2.SoapEnvelope;
import org.ksoap2.serialization.PropertyInfo;
import org.ksoap2.serialization.SoapObject;
import org.ksoap2.serialization.SoapSerializationEnvelope;
import org.ksoap2.transport.HttpTransportSE;

import java.net.SocketTimeoutException;
import java.util.ArrayList;

public class LogInTest {

    private static final String SOAP_ACTION = "http://tempuri.org/PushFotoIspezioneVeicolo";
    private static final String METHOD_NAME = "PushFotoIspezioneVeicolo";
    private static final String NAMESPACE = "http://tempuri.org/";
    //private static final String URL = "http://app.sicurezzaeambientespa.com/servizi/ServiziSaBox.asmx?wsdl";// Prod Soap
    //private static final String URL = "http://10.0.5.98/saweb/servizi/ServiziSaBox.asmx?wsdl";//Macchina Alessio Soap
    //private static final String URL = "http://10.0.5.109/saweb/servizi/ServiziSaBox.asmx?wsdl";//Macchina Dido Soap

    //private static final String URL = "http://app.sicurezzaeambientespa.com/servizi/ServiziSaBox.asmx/GetVeicoli";// Prod json
    //private static final String URL = "http://10.0.5.98/saweb/servizi/ServiziSaBox.asmx/GetVeicoli";//Macchina Alessio json
    private static final String URL = "http://10.0.5.109/saweb/servizi/ServiziSaBox.asmx/PushFotoIspezioneVeicolo";//Macchina Dido json

    private Context ctx;

    public LogInTest(String nome, String cognome, String email, String cellulare) {
        this.nome = "LucaDD";
        this.cognome = "Prova non chiamare!!!";
        this.email = "luca.didonato@gmail.com";
        this.cellulare = "3282766003";
    }

    private String nome;
    private String cognome;
    private String email;
    private String cellulare;

    private ArrayList <FotoIspezioneVeicolo> list = new ArrayList<FotoIspezioneVeicolo>();

    public boolean Loggati() throws Exception {
        AuthorizationToken auth = null;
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

            //PropertyInfo pi = new PropertyInfo();
            //pi.setName("Nome");
            //pi.setType(String.class);
            //pi.setValue(nome.toString());
            //request.addProperty(pi);

            //PropertyInfo pi1 = new PropertyInfo();
            //pi1.setName("Cognome");
            //pi1.setType(String.class);
            //pi1.setValue(cognome.toString());
            //request.addProperty(pi1);

            PropertyInfo pi2 = new PropertyInfo();
            pi2.setName("Email");
            pi2.setType(String.class);
            pi2.setValue(email.toString());
            request.addProperty(pi2);

            //PropertyInfo pi3 = new PropertyInfo();
            //pi3.setName("Cellulare");
            //pi3.setType(String.class);
            //pi3.setValue(cellulare.toString());
            //request.addProperty(pi3);

            SoapSerializationEnvelope envelope = new SoapSerializationEnvelope(SoapEnvelope.VER11);
            envelope.dotNet = true;
            envelope.implicitTypes = true;
            envelope.setOutputSoapObject(request);

            HttpTransportSE androidHttpTransport = new HttpTransportSE(URL);
            androidHttpTransport.debug = true;
            androidHttpTransport.call(SOAP_ACTION, envelope);

        } catch (SocketTimeoutException e) {
            throw e;
        } catch (Exception e) {
            throw e;
        }
        return true;
    }

    public boolean LoggatiJson() throws Exception {

        DefaultHttpClient client = new DefaultHttpClient();
        HttpConnectionParams.setConnectionTimeout(client.getParams(), 10000); //Timeout Limit
        String result = null;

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

            long dataL = 11111;

            PosizioneIspezioneVeicolo p1= new PosizioneIspezioneVeicolo();
            p1.Latitudine = 123214342;
            p1.Longitudine= 1111;

            FotoIspezioneVeicolo foto = new FotoIspezioneVeicolo();
            foto.Nome = "pippo.jpg";
            foto.Data = dataL;
            foto.Payload = "redhjkbvscidsbjk";
            foto.Posizione = p1;
            list.add(foto);

            PosizioneIspezioneVeicolo p2= new PosizioneIspezioneVeicolo();
            p2.Latitudine = 123214342;
            p2.Longitudine= 222222;

            FotoIspezioneVeicolo foto1 = new FotoIspezioneVeicolo();
            foto1.Nome = "pippo1.jpg";
            foto1.Data = dataL;
            foto1.Payload = "redhjkbvscidsbjksss";
            foto1.Posizione = p2;
            list.add(foto1);

            HttpClient httpclient = new DefaultHttpClient();
            HttpPost request = new HttpPost(URL);
            request.addHeader("Content-Type", "application/json; charset=UTF-8");
            ResponseHandler<String> handler = new BasicResponseHandler();
            Gson gson = new GsonBuilder().create();
            JsonArray myCustomArray = gson.toJsonTree(list).getAsJsonArray();

            JSONObject data = new JSONObject();
            data.put("IdIspezioneveicolo", "1063");
           // data.put("risorse", "[{\"FotoIspezioneVeicolo\": {\"Payload\": \"prova\",\"Data\": 1457446601537,\"Posizione\": {\"Latitudine\": 0,\"Longitudine\": 0},\"Nome\": \"20160308_151638.jpg\"}},{\"FotoIspezioneVeicolo\": {\"Payload\": \"prova\",\"Data\": 1457446609567,\"Posizione\": {\"Latitudine\": 0,\"Longitudine\": 0},\"Nome\": \"20160308_151646.jpg\"}}]");
            data.put("risorse", myCustomArray);
            //data.put("Email", email);
            StringEntity entity = new StringEntity(data.toString(), "UTF-8");
            entity.setContentType("application/json");
            request.setEntity(entity);
            result = httpclient.execute(request, handler);

            JSONObject data1 = new JSONObject();
        } catch (Exception e) {
            e.printStackTrace();
            //createDialog("Error", "Cannot Estabilish Connection");
            Log.v("TAG", " Cannot Estabilish Connection");
        }

        return true;
    }
    class FotoIspezioneVeicolo
    {
        private String Nome;//Nome file foto
        private PosizioneIspezioneVeicolo Posizione;
        private long Data; //Data in formato unix
        private String Payload; //base64 JPG
    }
    class PosizioneIspezioneVeicolo
    {
        private int Latitudine;
        private int Longitudine;
    }
}