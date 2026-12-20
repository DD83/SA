package com.org.sappPT.activity;

import android.app.ActivityManager;
import android.app.ActivityManager.RunningServiceInfo;
import android.app.AlertDialog;
import android.content.Context;
import android.content.DialogInterface;
import android.content.Intent;
import android.os.Bundle;
import android.util.Log;
import android.view.View;
import android.widget.AdapterView;
import android.widget.AdapterView.OnItemClickListener;
import android.widget.Button;
import android.widget.ListView;
import android.widget.TextView;

import com.org.sappPT.R;
import com.org.sappPT.db.DatabaseHelper;
import com.org.sappPT.entities.anagrafica.Task;
import com.org.sappPT.list.adapter.InvioArrayAdapter;
import com.org.sappPT.services.TaskService;

import java.util.ArrayList;
import java.util.List;

public class StatoInviiActivity extends BaseActivity implements OnItemClickListener {
    private ListView lv1;
    InvioArrayAdapter ada1 = null;
    int idInvio = -1;
    Context context = null;

    @Override
    protected void onCreate(Bundle savedInstanceState) {
        super.onCreate(savedInstanceState);
        context = this;
        setContentView(R.layout.lista_invii);
        lv1 = (ListView) findViewById(R.id.listaInvii);

        ada1 = new InvioArrayAdapter(StatoInviiActivity.this, R.layout.list_invio_row, getListaInvii());
        lv1.setAdapter(ada1);
        lv1.setOnItemClickListener(this);
        Button b = (Button) findViewById(R.id.bt_service);
        TextView t = (TextView) findViewById(R.id.txtStatoInvii);

        boolean aperto = this.isServiceRunning("com.org.sappPT.services.TaskService");
        if (!aperto) {
            b.setVisibility(View.VISIBLE);
            t.setText("Attenzione riattivare gli invii!!");
            b.setText(R.string.Attiva_Gli_Invii);
        }
        else {
            //b.setText(R.string.Ferma_Gli_Invii);
            t.setText("Gli invii sono attivi!!");
            b.setVisibility(View.INVISIBLE);
        }
    }

    protected List<Task> getListaInvii() {
        DatabaseHelper dbh = new DatabaseHelper(this);
        List<Task> samples = new ArrayList<Task>();
        try {
            samples = dbh.getAllTask();

        } catch (Exception e) {
            Log.e("Errore nel retrive degli invii", e.getMessage());
        } finally {
            dbh.close();
        }
        return samples;
    }

    public void onClick(View v) {
        Button b = (Button) v;
        TextView t = (TextView) findViewById(R.id.txtStatoInvii);
        boolean aperto = this.isServiceRunning("com.org.sappPT.services.TaskService");

        if (b.getText().toString().equalsIgnoreCase(getString(R.string.Ferma_Gli_Invii)))
        {
            if (aperto)
            {
                b.setVisibility(View.VISIBLE);
                t.setText("Attenzione riattivare gli invii!!");
                b.setText(R.string.Attiva_Gli_Invii);
                Intent myIntent = new Intent(this, TaskService.class);
                stopService(myIntent);
            }
        }
        else
        {
            if (!aperto)
            {
                t.setText("Gli invii sono attivi!!");
                b.setVisibility(View.INVISIBLE);
                //b.setText(R.string.Ferma_Gli_Invii);
                Intent myIntent = new Intent(this, TaskService.class);
                startService(myIntent);
            }
        }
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

    public void onItemClick(AdapterView<?> arg0, View arg1, int position, long id) {
        idInvio = position;
        AlertDialog.Builder alertDialogBuilder = new AlertDialog.Builder(this);
        alertDialogBuilder.setTitle(R.string.Conferma);
        alertDialogBuilder
                .setMessage(R.string.CancellaInvio)
                .setCancelable(false)
                .setPositiveButton(R.string.si, new DialogInterface.OnClickListener() {
                    public void onClick(DialogInterface dialog, int id) {
                        Task tsk = ada1.getItem(idInvio);
                        DatabaseHelper db = new DatabaseHelper(context);
                        try {
                            db.deleteTask(tsk);
                            ada1.remove(ada1.getItem(idInvio));
                        } catch (Exception e) {

                        } finally {
                            db.close();
                            db = null;
                        }
                        tsk = null;
                    }
                })
                .setNegativeButton(R.string.no, new DialogInterface.OnClickListener() {
                    public void onClick(DialogInterface dialog, int id) {
                        // if this button is clicked, just close
                        // the dialog box and do nothing
                        dialog.cancel();
                    }
                });

        // create alert dialog
        AlertDialog alertDialog = alertDialogBuilder.create();

        // show it
        alertDialog.show();
    }
}