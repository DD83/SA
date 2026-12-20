package com.org.sappPT.activity.settings;

import android.os.Bundle;
import android.util.Log;
import android.widget.CheckBox;
import android.widget.CompoundButton;

import com.org.sappPT.R;
import com.org.sappPT.activity.BaseActivity;
import com.org.sappPT.db.DatabaseHelper;

public class DateTimePhotoActivity extends BaseActivity {
    @Override
    protected void onCreate(Bundle savedInstanceState) {
        super.onCreate(savedInstanceState);
        setContentView(R.layout.configurazione);

        boolean stato = getStato();

        if (stato)
            ((CheckBox) findViewById(R.id.cb_dataora)).setChecked(true);
        else
            ((CheckBox) findViewById(R.id.cb_dataora)).setChecked(false);

        ((CheckBox) findViewById(R.id.cb_dataora)).setOnCheckedChangeListener(new CompoundButton.OnCheckedChangeListener() {
            @Override
            public void onCheckedChanged(CompoundButton buttonView, boolean isChecked) {
                setStato(isChecked);
            }
        });
    }

    @Override
    protected void onStart() {
        super.onStart();
    }

    protected boolean getStato() {
        DatabaseHelper dbh = new DatabaseHelper(this);
        boolean stato =false;
        try {
            stato = dbh.getConfDataOraPhoto();

        } catch (Exception e) {
            Log.e("Errore stato", e.getMessage());
        } finally {
            dbh.close();
        }
        return stato;
    }

    protected void setStato(boolean stato) {
        DatabaseHelper dbh = new DatabaseHelper(this);

        try {
            dbh.setConfDataOraPhoto(stato);

        } catch (Exception e) {
            Log.e("Errore stato", e.getMessage());
        } finally {
            dbh.close();
        }
    }
}