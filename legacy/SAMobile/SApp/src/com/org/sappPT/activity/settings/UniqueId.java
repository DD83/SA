package com.org.sappPT.activity.settings;

import com.org.sappPT.R;
import com.org.sappPT.activity.BaseActivity;
import com.org.sappPT.system.MySecurityApp;

import android.provider.Settings.Secure;
import android.os.Bundle;
import android.widget.TextView;

public class UniqueId extends BaseActivity {
    @Override
    protected void onCreate(Bundle savedInstanceState) {
        super.onCreate(savedInstanceState);
        setContentView(R.layout.unique_id);
        String android_id = Secure.getString(getBaseContext().getContentResolver(), Secure.ANDROID_ID);
        TextView txtId;
        MySecurityApp appState = ((MySecurityApp) getApplicationContext());
        txtId = (TextView) findViewById(R.id.txtId);
        // if(appState.getOperatore()==null)
        txtId.setText(android_id);
    }
}