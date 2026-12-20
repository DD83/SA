package com.org.sappPT.task;

import android.app.Activity;
import android.app.AlertDialog;
import android.app.ProgressDialog;
import android.content.Context;
import android.os.AsyncTask;
import android.os.Message;
import android.util.Log;

import com.org.sappPT.action.AnagraficaAction;
import com.org.sappPT.activity.settings.AggiornamentoAnagraficaActivity;
import com.org.sappPT.db.DatabaseHelper;
import com.org.sappPT.serviceentities.response.GetAllAnagraficaResponse;
import com.org.sappPT.system.MySecurityApp;

import java.util.List;

public class AggiornaAnagraficaTask extends AsyncTask<String, Void, Boolean> {
    private ProgressDialog dialog;
    List<Message> titles;
    private Activity activity;
    private Context context;
    protected AlertDialog alertDialog;
    //private List<Message> messages;

    public AggiornaAnagraficaTask(Activity activity) {
        this.activity = activity;
        context = activity;
        dialog = new ProgressDialog(context);
    }

    protected void onPreExecute() {
        this.dialog.setMessage("Progress start");
        this.dialog.show();
    }

    @Override
    protected void onPostExecute(final Boolean success) {
        if (dialog.isShowing()) {
            dialog.dismiss();
        }
    /*	 AlertDialog.Builder alertDialogBuilder = new AlertDialog.Builder(context);
                alertDialogBuilder.setTitle("Alert");
				alertDialogBuilder
					.setCancelable(false);
				
    	if (success) 
    		alertDialogBuilder.setMessage("Anagrafiche aggiornate........");
    	else
    		alertDialogBuilder.setMessage("Anagrafiche non aggiornate a causa di un errore........");
    	alertDialog = alertDialogBuilder.create();
    	 alertDialog.setButton("OK", new DialogInterface.OnClickListener() {
    	      public void onClick(DialogInterface dialog, int which) {
    	    	((AggiornamentoAnagraficaActivity)activity).AggiornaNumeri();
    	    	  alertDialog.dismiss();
    	 
    	    } });
    	alertDialog.show();*/
        if (activity instanceof AggiornamentoAnagraficaActivity)
            ((AggiornamentoAnagraficaActivity) activity).AggiornaNumeri();
    }

    protected Boolean doInBackground(final String... args) {
        try {
            DatabaseHelper dbh;
            dbh = new DatabaseHelper(context);
            try {
                dbh.deleteAllAnagrafica();
                MySecurityApp appState = ((MySecurityApp) context.getApplicationContext());
                AnagraficaAction action = new AnagraficaAction(context, appState.getSecurityToken());
                GetAllAnagraficaResponse resp = action.GetAllAnagrafica();
                dbh.addListaAssicurazioni(resp.ListaAssicurazioni);
                dbh.addListaMarche(resp.ListaMarche);
                dbh.addListaModelli(resp.ListaModelli);
                dbh.addListaTipiVeicoli(resp.ListaTipiVeicoli);
                dbh.addListaGradiDanno(resp.ListaGradiDanno);
                dbh.addListaSegnaletica(resp.ListaSegnaletica);
                dbh.addListaDinamica(resp.ListaDinamica);
                dbh.addListaVeicoli(resp.ListaVeicoli);
            } catch (Exception ex) {
                Log.i("Errore nell'aggiornamento anagrafica", ex.getMessage());
            } finally {
                dbh.close();
            }
            return true;
        } catch (Exception e) {
            Log.e("tag", "error", e);
            return false;
        }
    }
}