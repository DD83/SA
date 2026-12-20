package com.org.sappPT.activity;

import android.app.Activity;
import android.app.ActivityManager;
import android.app.ActivityManager.RunningServiceInfo;
import android.content.Context;
import android.content.Intent;
import android.os.Bundle;
import android.os.Environment;
import android.util.Log;

import com.google.android.gcm.GCMRegistrar;
import com.org.sappPT.activity.settings.AggiornamentoAnagraficaActivity;
import com.org.sappPT.db.DatabaseHelper;
import com.org.sappPT.entities.Utente;
import com.org.sappPT.entities.anagrafica.TipoVeicolo;
import com.org.sappPT.login.LoginManager;
import com.org.sappPT.login.OnLoginEventListner;
import com.org.sappPT.services.LocationService;
import com.org.sappPT.system.MySecurityApp;
import com.org.sappPT.utils.NetworkManager;
import com.org.sappPT.utils.Serializer;

import java.io.File;
import java.util.List;

public class LoadActivity extends Activity {
    boolean dbvuoto = false;
    MySecurityApp appState = null;

    @Override
    protected void onCreate(Bundle savedInstanceState) {
        super.onCreate(savedInstanceState);
        if (!this.isServiceRunning("com.org.sappPT.services.LocationService")) {
            Intent myIntent = new Intent(LoadActivity.this, LocationService.class);
            startService(myIntent);
        }

        Intent intent = null;
        File homedir = new File(Environment.getExternalStorageDirectory().getPath() + "/sappandroidCLOPT/");
        if (!homedir.exists()) homedir.mkdirs();
        File logged = new File(homedir, "user.data");

        if (logged.exists()) {

            if (NetworkManager.checkStatusNetwork(this)) {
                DatabaseHelper dbh = new DatabaseHelper(this);
                try {
                    List<TipoVeicolo> lista = dbh.getAllTipiVeicoli();
                    dbvuoto = lista == null || lista.size() == 0 ? true : false;
                } catch (Exception e) {
                } finally {
                    dbh.close();
                }
                appState = ((MySecurityApp) this.getApplicationContext());

                Utente user = new Utente();
                user = (Utente) Serializer.DeserializeObject(logged.getPath());
                LoginManager lm = new LoginManager(this, user.userid, user.password, user.alfaNum);
                lm.setOnLoginEventListner(new OnLoginEventListner() {

                    @Override
                    public void onLogon(Context context, String result) {
                        Intent intent = new Intent(context, (appState.isAppIsUpgrade() || dbvuoto) ? AggiornamentoAnagraficaActivity.class : MenuActivity.class);
                        startActivity(intent);
                        finish();

                    }
                });
                lm.Login(true);

            } else {
                intent = new Intent(this, MenuActivity.class);
                startActivity(intent);
                finish();
            }

        } else {
            intent = new Intent(this, LoginActivity.class);
            startActivity(intent);
            finish();
        }

        GCMRegistrar.checkDevice(this);
        GCMRegistrar.checkManifest(this);
        String regId = GCMRegistrar.getRegistrationId(this);
        if (regId.equals("")) {
            GCMRegistrar.register(this, "379463826557");
            regId = GCMRegistrar.getRegistrationId(this);
        } else {
            Log.v("LoadActivity", "Already registered");
        }
    }

    @Override
    protected void onStart() {
        super.onStart();
    }

    protected boolean isServiceRunning(String serviceName) {

        ActivityManager activityManager = (ActivityManager) getSystemService(ACTIVITY_SERVICE);
        for (RunningServiceInfo runningServiceInfo : activityManager.getRunningServices(Integer.MAX_VALUE)) {
            if (serviceName.equals(runningServiceInfo.service.getClassName())) {
                return true;
            }
        }
        return false;
    }
}