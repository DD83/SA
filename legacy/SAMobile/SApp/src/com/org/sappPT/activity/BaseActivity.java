package com.org.sappPT.activity;

import android.content.Intent;
import android.content.pm.ActivityInfo;
import android.content.pm.PackageManager;
import android.content.pm.PackageManager.NameNotFoundException;
import android.os.Bundle;
import android.os.Environment;
import androidx.core.app.NavUtils;
import android.util.Log;
import android.view.KeyEvent;

import com.actionbarsherlock.app.SherlockFragmentActivity;
import com.actionbarsherlock.view.Menu;
import com.actionbarsherlock.view.MenuItem;
import com.org.sappPT.R;
import com.org.sappPT.entities.Utente;
import com.org.sappPT.errors.SAException;
import com.org.sappPT.login.LoginManager;
import com.org.sappPT.system.MySecurityApp;
import com.org.sappPT.utils.NetworkManager;
import com.org.sappPT.utils.Serializer;

import org.joda.time.DateTime;
import org.joda.time.Days;

import java.io.File;
import java.util.Date;

public class BaseActivity extends SherlockFragmentActivity {

    @Override
    protected void onCreate(Bundle savedInstanceState) {
        super.onCreate(savedInstanceState);

        MySecurityApp appState = ((MySecurityApp) getApplicationContext());
        String auths = appState.getSecurityToken();
        if ((auths == null || auths.equals("") || (Days.daysBetween(new DateTime(appState.getDataSecurityToken()), new DateTime(new Date())).getDays() >= 1)) && NetworkManager.checkStatusNetwork(this)) {

            File homedir = new File(Environment.getExternalStorageDirectory().getPath() + "/sappandroidCLOPT/");
            File logged = new File(homedir, "user.data");
            if (logged.exists()) {
                Utente user = new Utente();
                user = (Utente) Serializer.DeserializeObject(logged.getPath());
                LoginManager lm = new LoginManager(this, user.userid, user.password, user.alfaNum);
                lm.Login(false);
            } else {
                Intent intent = new Intent(this, LoginActivity.class);
                startActivity(intent);
                finish();
            }
        }
        try {
            ActivityInfo ai;
            ai = getPackageManager().getActivityInfo(this.getComponentName(), PackageManager.GET_META_DATA);
            Bundle bundle = ai.metaData;
            if (bundle != null) {
                String value = (String) bundle.get("android.support.PARENT_ACTIVITY");
                if (value != null && !value.equalsIgnoreCase(""))
                    this.getSupportActionBar().setDisplayHomeAsUpEnabled(true);
            }
        } catch (NameNotFoundException e) {
            // TODO Auto-generated catch block
            e.printStackTrace();
        }
    }

    @Override
    public boolean onCreateOptionsMenu(Menu menu) {
        if (NetworkManager.checkStatusNetwork(this))
            menu.add("Network")
                    .setIcon(R.drawable.connessione_si)
                    .setShowAsAction(MenuItem.SHOW_AS_ACTION_IF_ROOM);
        else
            menu.add("Network").setIcon(R.drawable.connessione_no)
                    .setShowAsAction(MenuItem.SHOW_AS_ACTION_IF_ROOM);
        MySecurityApp appState = ((MySecurityApp) getApplicationContext());
        if (appState.getOperatore() != null)
            menu.add("Network").setTitle(appState.getOperatore().getDescrizione())
                    .setShowAsAction(MenuItem.SHOW_AS_ACTION_IF_ROOM);
        return true;
    }

    @Override
    public boolean onOptionsItemSelected(MenuItem item) {
        if (item.getItemId() == android.R.id.home) {
            NavUtils.navigateUpFromSameTask(this);
            return true;
        }
        return super.onOptionsItemSelected(item);
    }

    protected void mostraErrore(SAException ex) {
        ErroriDialog ed = new ErroriDialog(this, ex.getErrorDescription());
        ed.show();
    }

    protected void logErrore(SAException ex) {
        Log.e("Log Errori", ex.getErrorDescription());
    }

    @Override
    public boolean onKeyDown(int keyCode, KeyEvent event) {
        if (android.os.Build.VERSION.SDK_INT < android.os.Build.VERSION_CODES.ECLAIR
                && (keyCode == KeyEvent.KEYCODE_BACK || keyCode == KeyEvent.KEYCODE_HOME)
                && event.getRepeatCount() == 0) {
            // Take care of calling this method on earlier versions of
            // the platform where it doesn't exist.
            onBackPressed();
        }
        return super.onKeyDown(keyCode, event);
    }

    @Override
    public void onBackPressed() {
        // This will be called either automatically for you on 2.0
        // or later, or by the code above on earlier versions of the
        // platform.
        //  return;
    }
/*

    @Override
    public void onRequestPermissionsResult(int requestCode,String[] permissions, int[] grantResults) {
        switch (requestCode) {
            case 'READ_EXTERNAL_STORAGE': {
                // If request is cancelled, the result arrays are empty.
                if (grantResults.length > 0
                        && grantResults[0] == PackageManager.PERMISSION_GRANTED) {
                    // permission was granted, yay! Do the
                    // contacts-related task you need to do.
                } else {
                    // permission denied, boo! Disable the
                    // functionality that depends on this permission.
                }
                return;
            }

            // other 'case' lines to check for other
            // permissions this app might request.
        }
    }*/
}
