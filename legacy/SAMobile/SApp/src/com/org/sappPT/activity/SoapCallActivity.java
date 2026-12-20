package com.org.sappPT.activity;

import android.app.Activity;
import android.app.Dialog;
import android.content.Intent;
import android.os.Bundle;
import android.os.Environment;
import android.util.Log;

import com.org.sappPT.entities.AuthorizationToken;
import com.org.sappPT.entities.Utente;
import com.org.sappPT.errors.ErrorCodes;
import com.org.sappPT.errors.ErrorSeverity;
import com.org.sappPT.errors.SAException;
import com.org.sappPT.eventlistner.OnCloseEventListner;
import com.org.sappPT.login.LogOn;
import com.org.sappPT.system.MySecurityApp;
import com.org.sappPT.utils.Serializer;

import java.net.SocketTimeoutException;

public class SoapCallActivity extends Activity {

    //TextView tv_user;
    //TextView tv_pswd;

    @Override
    public void onCreate(Bundle savedInstanceState) {
        super.onCreate(savedInstanceState);
        try {
            Intent intent = getIntent();
            Bundle b = getIntent().getExtras();
            LogOn logon = new LogOn(this.getApplicationContext(), b.getString("user"), b.getString("pswd"), b.getString("alfaNum"));
            AuthorizationToken auth = logon.Loggati();
            if (auth != null && !auth.equals("")) {
                Utente user = new Utente();
                user.userid = b.getString("user");
                user.password = b.getString("pswd");
                user.alfaNum = b.getString("alfaNum");
                Serializer.SerializeObject(user, Environment.getExternalStorageDirectory().getPath() + "/sappandroidCLOPT/user.data");
                intent = new Intent(this, MenuActivity.class);
                MySecurityApp appState = ((MySecurityApp) getApplicationContext());
                appState.setSecurityToken(auth.getSecurityToken());
                appState.setIdUtente(auth.getIDUtente());
                appState.setOperatoreMilano(auth.getOperatoreMilano());
                startActivity(intent);
                finish();
            }
        } catch (SocketTimeoutException e) {
            SAException sae = new SAException(ErrorCodes.TIME_OUT_ERROR, "Collegamento ad internet non presente!", ErrorSeverity.WARNING);
            this.mostraErrore(sae);
        } catch (SAException e) {
            if (e.getSeverity() == ErrorSeverity.WARNING || e.getSeverity() == ErrorSeverity.FORM_ERROR)
                this.mostraErrore(e);
            else
                this.logErrore(e);
        } catch (Exception e) {
            SAException sae = new SAException(ErrorCodes.TIME_OUT_ERROR, e.getMessage(), ErrorSeverity.HIGH);
            this.logErrore(sae);
        }
    }

    protected void mostraErrore(SAException ex) {
        ErroriDialog ed = new ErroriDialog(this, ex.getErrorDescription());
        ed.setOnCloseEventListner(new OnCloseEventListner() {


            @Override
            public void onClose(Dialog d) {
                Intent intent = new Intent(d.getContext(), LoginActivity.class);
                startActivity(intent);
                finish();
            }
        });
        ed.show();
    }

    protected void logErrore(SAException ex) {
        Log.e("Log Errori", ex.getErrorDescription());

    }
}