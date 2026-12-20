package com.org.sappPT.activity;

import android.app.AlertDialog;
import android.content.DialogInterface;
import android.os.Bundle;
import android.view.View;
import android.widget.AdapterView;
import android.widget.AdapterView.OnItemClickListener;
import android.widget.Button;
import android.widget.ListView;

import com.org.sappPT.R;
import com.org.sappPT.db.DatabaseHelper;
import com.org.sappPT.entities.anagrafica.Operatore;
import com.org.sappPT.list.adapter.OperatoreArrayAdapter;
import com.org.sappPT.system.MySecurityApp;

import java.util.ArrayList;
import java.util.List;

public class OperatoriSfanculataActivity  extends BaseActivity implements OnItemClickListener  {
	private Integer idAlert; 
	private ListView lv1;
	private Button bt;
	OperatoreArrayAdapter ada1=null;
	List<Operatore> operatori;
	
	@Override
    protected void onCreate(Bundle savedInstanceState) {
	 super.onCreate(savedInstanceState);
        setContentView(R.layout.lista_operatori);
        lv1 = (ListView) findViewById(R.id.listaOperatori);
        bt = (Button) findViewById(R.id.btAddOperatore);
       ada1=new OperatoreArrayAdapter(OperatoriSfanculataActivity.this,R.layout.list_operatore_row, getListaOperatori());
    	lv1.setAdapter(ada1);
    	lv1.setSelector( R.drawable.listselector);
    	lv1.setOnItemClickListener(this);
    	
    	
    }    
	
	public void addNuovo(View view) {
		OperatoreDialog opd=new OperatoreDialog(this);
		opd.getWindow().setLayout(600, 400);
		opd.show();
		
	}
	   
	 protected List<Operatore> getListaOperatori() {
	       
		 List<Operatore> samples = new ArrayList<Operatore>();
	        DatabaseHelper db=new DatabaseHelper(this);
	        try {
	        	MySecurityApp appState = ((MySecurityApp)getApplicationContext());
				samples=db.getAllOperatori(appState.getIdUtente());
				operatori=samples;
			} catch (Exception e) {
			}finally{db.close();}
		        
		        
	        return samples;
	    }
	 
	 
	 public void salvaOperatore(Operatore op){
		 DatabaseHelper db=new DatabaseHelper(this);
	        try {
	        	MySecurityApp appState = ((MySecurityApp)getApplicationContext());
	        	op.setIdUtente(appState.getIdUtente());
	        	op=db.addOperatore(op);
				ada1.add(op);
			} catch (Exception e) {
			}finally{db.close();}
		}
	 
	 public void onItemClick(AdapterView<?> arg0, View arg1, int position, long id) { 
		 idAlert=position;
		 AlertDialog.Builder alertDialogBuilder = new AlertDialog.Builder(
					this);
				alertDialogBuilder.setTitle(R.string.Conferma);
				alertDialogBuilder
					.setMessage("Sicuro di voler modificare l'operatore?")
					.setCancelable(false)
					.setPositiveButton("Ok",new DialogInterface.OnClickListener() {
						public void onClick(DialogInterface dialog,int id) {
							// if this button is clicked, close
							// current activity
							Operatore operatore=new Operatore();
							MySecurityApp appState = ((MySecurityApp)getApplicationContext());
						appState.setOperatore(operatori.get(idAlert));
						lv1.setSelection(idAlert);
						
						
						}
					  })
					.setNegativeButton("No",new DialogInterface.OnClickListener() {
						public void onClick(DialogInterface dialog,int id) {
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
	 
	
	 
	 
	 
	