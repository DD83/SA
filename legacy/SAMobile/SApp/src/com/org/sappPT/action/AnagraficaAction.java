package com.org.sappPT.action;

import android.content.Context;
import android.os.StrictMode;
import android.util.Log;
import android.view.Gravity;
import android.widget.Toast;

import com.org.sappPT.serviceentities.request.GetAllAnagraficaRequest;
import com.org.sappPT.serviceentities.response.GetAllAnagraficaResponse;
import com.org.sappPT.utils.SALogger;
import com.org.sappPT.utils.StringheUtili;

import org.ksoap2.SoapEnvelope;
import org.ksoap2.serialization.Marshal;
import org.ksoap2.serialization.MarshalFloat;
import org.ksoap2.serialization.PropertyInfo;
import org.ksoap2.serialization.SoapObject;
import org.ksoap2.serialization.SoapSerializationEnvelope;
import org.ksoap2.transport.HttpTransportSE;

import java.net.SocketTimeoutException;

//import java.util.Hashtable;
//import java.util.List;

public class AnagraficaAction {
    private static String SOAP_ACTION = "";
    private static String METHOD_NAME = "";
    private static final String NAMESPACE = "http://sapp.service.com";
    private static final String URL = StringheUtili.WEBSERVICE + "ServiceAnagrafica.svc?wsdl";
    private Context ctx;

    public AnagraficaAction(Context ctx, String token) {
        this.token = token;
        this.ctx = ctx;
    }

    private String token;

    public GetAllAnagraficaResponse GetAllAnagrafica() {
        SOAP_ACTION = "http://sapp.service.com/IServiceAnagrafica/GetAllAnagrafica";
        METHOD_NAME = "GetAllAnagrafica";
        GetAllAnagraficaResponse result = new GetAllAnagraficaResponse();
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
            GetAllAnagraficaRequest ut = new GetAllAnagraficaRequest(token);
            PropertyInfo pi = new PropertyInfo();
            pi.setName("getAllAnagraficaRequest");
            pi.setType(ut.getClass());
            pi.setValue(ut);
            request.addProperty(pi);
            SoapSerializationEnvelope envelope = new SoapSerializationEnvelope(SoapEnvelope.VER11);
            envelope.implicitTypes = true;
            envelope.setOutputSoapObject(request);
            HttpTransportSE androidHttpTransport = new HttpTransportSE(URL);
            androidHttpTransport.debug = true;
            Marshal floatMarshal = new MarshalFloat();
            floatMarshal.register(envelope);
            androidHttpTransport.call(SOAP_ACTION, envelope);
            String xml = androidHttpTransport.requestDump;
            Log.i("Request Login", xml);
            String xml2 = androidHttpTransport.responseDump;
            Log.i("Response Login", xml2);
            SoapObject response = (SoapObject) envelope.getResponse();
            GetAllAnagraficaResponse utr = new GetAllAnagraficaResponse();
            utr.fillObject(response);
            if (utr.IsSuccess) {
                result = utr;
            }
        } catch (SocketTimeoutException e) {
            SALogger.log("ANAGRAFICA ACTION", e.getMessage());
            Toast toast = Toast
                    .makeText(
                            ctx,
                            "Non è stata trovata nessuna connessione ad internet !!!",
                            Toast.LENGTH_LONG);
            toast.setGravity(Gravity.CENTER, 0, 0);
            toast.show();
        } catch (Exception e) {
            SALogger.log("ANAGRAFICA ACTION", e.getMessage());
        }
        return result;
    }
}