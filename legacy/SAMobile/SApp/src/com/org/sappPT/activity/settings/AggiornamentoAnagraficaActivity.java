package com.org.sappPT.activity.settings;

import android.app.AlertDialog;
import android.os.Bundle;
import android.view.View;
import android.widget.TextView;

import com.org.sappPT.R;
import com.org.sappPT.activity.BaseActivity;
import com.org.sappPT.db.DatabaseHelper;
import com.org.sappPT.entities.anagrafica.Assicurazione;
import com.org.sappPT.entities.anagrafica.Dinamica;
import com.org.sappPT.entities.anagrafica.GradoDanno;
import com.org.sappPT.entities.anagrafica.Marca;
import com.org.sappPT.entities.anagrafica.Modello;
import com.org.sappPT.entities.anagrafica.Segnaletica;
import com.org.sappPT.entities.anagrafica.TipoVeicolo;
import com.org.sappPT.task.AggiornaAnagraficaTask;
import com.org.sappPT.utils.NetworkManager;

import java.util.List;

public class AggiornamentoAnagraficaActivity extends BaseActivity {
    //private  ProgressDialog pd;
    public DatabaseHelper dbh;

    @Override
    protected void onCreate(Bundle savedInstanceState) {
        super.onCreate(savedInstanceState);
        setContentView(R.layout.aggiornamento_anagrafica);
           /* DatabaseHelper dbh = new DatabaseHelper(this);
            TextView txtId;
	        List<Assicurazione> lista=dbh.getAllAssicurazioni();
	        txtId=(TextView)findViewById( R.id.textView1);
	        txtId.setText("Assicurazioni importate n°: "+lista.size());
	        
	        List<Marca> listb=dbh.getAllMarche();
	        txtId=(TextView)findViewById( R.id.textView2);
	        txtId.setText("Marche importate n°: "+listb.size());
	        
	        List<Modello> listc=dbh.getAllModelli(null);
	        txtId=(TextView)findViewById( R.id.textView3);
	        txtId.setText("Modelli importati n°: "+listc.size());
	        
	        List<TipoVeicolo> listd=dbh.getAllTipiVeicoli();
	        txtId=(TextView)findViewById( R.id.textView4);
	        txtId.setText("Modelli importati n°: "+listd.size());
	        
	        List<GradoDanno> liste=dbh.getAllGradiDanno();
	        txtId=(TextView)findViewById( R.id.textView5);
	        txtId.setText("Modelli importati n°: "+liste.size());
			dbh.close();*/

    }

    @Override
    protected void onStart() {
        super.onStart();
        AggiornaAnagrafica((TextView) findViewById(R.id.textView1));
    }

    public void AggiornaAnagrafica(View v) {
        if (NetworkManager.checkStatusNetwork(this)) {
            AggiornaAnagraficaTask aat = new AggiornaAnagraficaTask(this);
            aat.execute();
				/* pd = ProgressDialog.show(AggiornamentoAnagraficaActivity.this, "", "Loading...");
		
				 new Thread() {
		
				 public void run() {
		
				 try{
		
					 dbh = new DatabaseHelper(AggiornamentoAnagraficaActivity.this);
					 try{
					
						 dbh.deleteAllAnagrafica();
						 MySecurityApp appState = ((MySecurityApp)getApplicationContext());
					     AnagraficaAction action= new AnagraficaAction(AggiornamentoAnagraficaActivity.this,appState.getSecurityToken());
					     GetAllAnagraficaResponse resp= action.GetAllAnagrafica();
						 dbh.addListaAssicurazioni(resp.ListaAssicurazioni);
						 dbh.addListaMarche(resp.ListaMarche);
						 dbh.addListaModelli(resp.ListaModelli);
						 dbh.addListaTipiVeicoli(resp.ListaTipiVeicoli);
						 dbh.addListaGradiDanno(resp.ListaGradiDanno);
						 AlertDialog alertDialog = new AlertDialog.Builder(AggiornamentoAnagraficaActivity.this).create();
						 alertDialog.setMessage("Anagrafiche aggiornate........");
						 alertDialog.setTitle("Alert!");
						 alertDialog.show();
					 }catch(Exception e){
						 Log.i("Errore nell'aggiornamento anagrafica",e.getMessage());
					 }finally{
					 dbh.close();}
		
				 } catch (Exception e) {
		
				 Log.e("tag", e.getMessage());
		
				 }
		
				 // dismiss the progress dialog
		
				 pd.dismiss();
		
				 }
		
				 }.start();*/
        } else {
            AlertDialog.Builder alertDialogBuilder = new AlertDialog.Builder(
                    this);
            alertDialogBuilder.setTitle("Alert");
            alertDialogBuilder
                    .setMessage(getString(R.string.ImpossibileConnettersi))
                    .setCancelable(false);
            AlertDialog alertDialog = alertDialogBuilder.create();
            alertDialog.show();
        }
    }

    public void AggiornaNumeri() {
        DatabaseHelper dbh = new DatabaseHelper(this);
        try {
            TextView txtId;
            List<Assicurazione> lista = dbh.getAllAssicurazioni();
            txtId = (TextView) findViewById(R.id.textView1);
            txtId.setText(getString(R.string.assicurazione) + lista.size());

            List<Marca> listb = dbh.getAllMarche();
            txtId = (TextView) findViewById(R.id.textView2);
            txtId.setText(getString(R.string.MarcheImportate) + listb.size());

            List<Modello> listc = dbh.getAllModelli(null);
            txtId = (TextView) findViewById(R.id.textView3);
            txtId.setText(getString(R.string.ModelliImportati) + listc.size());

            List<TipoVeicolo> listd = dbh.getAllTipiVeicoli();
            txtId = (TextView) findViewById(R.id.textView4);
            txtId.setText(getString(R.string.TipiVeicoliImportati) + listd.size());

            List<GradoDanno> liste = dbh.getAllGradiDanno();
            txtId = (TextView) findViewById(R.id.textView5);
            txtId.setText(getString(R.string.GradiDannoImportati) + liste.size());

            List<Segnaletica> listes = dbh.getAllSegnaletica();
            txtId = (TextView) findViewById(R.id.textView6);
            txtId.setText(getString(R.string.SeganelticaImportati) + listes.size());

            List<Dinamica> listed = dbh.getAllDimanica();
            txtId = (TextView) findViewById(R.id.textView7);
            txtId.setText(getString(R.string.DinamicaImportati) + listed.size());

        } catch (Exception e) {
            // TODO: handle exception
        } finally {
            dbh.close();
        }
    }

    public void DeleteAnagrafica(View v) {
        DatabaseHelper dbh = new DatabaseHelper(this);
        dbh.deleteAllAnagrafica();
        TextView txtId;
        List<Assicurazione> lista = dbh.getAllAssicurazioni();
        txtId = (TextView) findViewById(R.id.textView1);
        txtId.setText(getString(R.string.AssicurazioniImportate) + lista.size());
        List<Marca> listb = dbh.getAllMarche();
        txtId = (TextView) findViewById(R.id.textView2);
        txtId.setText(getString(R.string.MarcheImportate) + listb.size());
        List<Modello> listc = dbh.getAllModelli(null);
        txtId = (TextView) findViewById(R.id.textView3);
        txtId.setText(getString(R.string.ModelliImportati) + listc.size());
        List<TipoVeicolo> listd = dbh.getAllTipiVeicoli();
        txtId = (TextView) findViewById(R.id.textView4);
        txtId.setText(getString(R.string.ModelliImportati) + listd.size());
        List<GradoDanno> liste = dbh.getAllGradiDanno();
        txtId = (TextView) findViewById(R.id.textView5);
        txtId.setText(getString(R.string.ModelliImportati) + liste.size());
        List<Segnaletica> listes = dbh.getAllSegnaletica();
        txtId = (TextView) findViewById(R.id.textView6);
        txtId.setText(getString(R.string.ModelliImportati) + listes.size());
        dbh.close();
    }
}