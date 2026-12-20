package com.org.sappPT.activity;

import java.util.ArrayList;
import java.util.List;

import android.app.Dialog;
import android.content.Context;
import android.util.Log;
import android.view.View;
import android.widget.ArrayAdapter;
import android.widget.Button;
import android.widget.EditText;
import android.widget.ListView;

import com.org.sappPT.R;
import com.org.sappPT.activity.OperatoreDialog.ButtonClickHandler;
import com.org.sappPT.activity.moduli.ModuloTrasparenzaActivity;
import com.org.sappPT.entities.anagrafica.Operatore;
import com.org.sappPT.eventlistner.OnCloseEventListner;
import com.org.sappPT.list.adapter.ErroreArrayAdapter;

public class ErroriDialog extends Dialog {
	
	Button btAClose;
	private OnCloseEventListner onCloseEventListner;
	

	public void setOnCloseEventListner(OnCloseEventListner onCloseEventListner) {
		this.onCloseEventListner = onCloseEventListner;
	}


	Context cont;
	Dialog dd;
	List<String> errori;
	ListView listView1;
	public void onPostCreated(){
		btAClose=(Button)findViewById(R.id.btAClose);
		btAClose.setOnClickListener(new ButtonClickHandler());
	}
	
	 public ErroriDialog(final Context context,List<String> errori)
	 	{
		 
	 	    super(context);
	 	   setContentView(R.layout.errori_dialog);
	 	   this.setTitle("Attenzione");
	 	   
	 	  dd=this;
	 	    this.errori=errori;
	 	 try {
	 		 listView1=(ListView)findViewById(R.id.listaErrori);
		 	   ErroreArrayAdapter adapter = new ErroreArrayAdapter(this.getContext(),
		 	            R.layout.list_errore_row, errori);
		 	 listView1.setAdapter(adapter);
		 	btAClose=(Button)findViewById(R.id.btAClose);
			btAClose.setOnClickListener(new ButtonClickHandler());
		} catch (Exception e) {
			Log.e("Errore in Errore",e.getMessage());
		}
	 	   
	 	 	   
	 	   
	 	}
	 
	 public ErroriDialog(final Context context,final String error)
	 	{
		  this(context,new ArrayList<String>() {{
			    add(error);
			}});
	 	   
	 	}
	
	
	 public ErroriDialog(final Context context)
 	{
 	    super(context);
 	  setContentView(R.layout.errori_dialog);
	  dd=this;
 	}
	 
	  
	  public class ButtonClickHandler implements View.OnClickListener 
	    {
	    	public void onClick( View view ){
	    		errori=new ArrayList<String>();
	    		dismiss();
	    		if(onCloseEventListner!=null) onCloseEventListner.onClose(dd);
	    		
	    	}
	    }
	
}
