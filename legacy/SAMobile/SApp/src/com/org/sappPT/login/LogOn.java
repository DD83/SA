package com.org.sappPT.login;

import android.content.Context;
import android.os.StrictMode;
import android.util.Log;

import com.org.sappPT.entities.AuthorizationToken;
import com.org.sappPT.errors.ErrorCodes;
import com.org.sappPT.errors.ErrorSeverity;
import com.org.sappPT.errors.SAException;
import com.org.sappPT.serviceentities.request.UtenteLoginRequest;
import com.org.sappPT.serviceentities.response.UtenteLoginResponse;
import com.org.sappPT.utils.StringheUtili;

import org.ksoap2.SoapEnvelope;
import org.ksoap2.serialization.Marshal;
import org.ksoap2.serialization.MarshalFloat;
import org.ksoap2.serialization.PropertyInfo;
import org.ksoap2.serialization.SoapObject;
import org.ksoap2.serialization.SoapSerializationEnvelope;
import org.ksoap2.transport.HttpTransportSE;

import java.net.SocketTimeoutException;

public class LogOn {

    private static final String SOAP_ACTION = "http://sapp.service.com/IServiceUtente/UtenteLogin";
    private static final String METHOD_NAME = "UtenteLogin";
    private static final String NAMESPACE = "http://sapp.service.com";
    private static final String URL = StringheUtili.WEBSERVICE + "ServiceUtente.svc?wsdl";
    private Context ctx;

    public LogOn(Context ctx, String user, String pswd, String alfaNum) {
        this.user = user;
        this.password = pswd;
        this.alfanumericoPenna = alfaNum;
        this.ctx = ctx;
    }

    private String user;
    private String password;
    private String alfanumericoPenna;

    public AuthorizationToken Loggati() throws Exception {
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
            UtenteLoginRequest ut = new UtenteLoginRequest(user, password, alfanumericoPenna);
            PropertyInfo pi = new PropertyInfo();
            pi.setName("_utenteLoginRequest");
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
            UtenteLoginResponse utr = new UtenteLoginResponse();
            utr.fillObject(response);
            if (utr.IsSuccess)
                auth = utr.AuthorizationToken;
            else {
                if (utr.FormErrors != null && utr.FormErrors.size() > 0)
                    throw new SAException(ErrorCodes.FORM_ERROR, utr.FormErrors.get(0).getErrorDescription(), ErrorSeverity.FORM_ERROR);
                else
                    throw new SAException(ErrorCodes.WEBSERVICE_ERROR, utr.getError().ErrorDescription, ErrorSeverity.HIGH);
            }
        } catch (SocketTimeoutException e) {
            throw e;
        } catch (Exception e) {
            throw e;
        }
        return auth;
    }
}