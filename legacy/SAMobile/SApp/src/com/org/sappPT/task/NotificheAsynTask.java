package com.org.sappPT.task;

import java.net.SocketTimeoutException;
import java.util.List;

import android.app.Activity;
import android.app.AlertDialog;
import android.app.ProgressDialog;
import android.content.Context;
import android.content.Intent;
import android.os.AsyncTask;
import android.os.Message;
import android.util.Log;
import android.view.View;
import android.widget.LinearLayout;
import android.widget.TextView;

import com.org.sappPT.R;
import com.org.sappPT.action.AnagraficaAction;
import com.org.sappPT.action.NotificheAction;
import com.org.sappPT.activity.NotificheActivity;
import com.org.sappPT.activity.moduli.ModuloTrasparenzaActivity;
import com.org.sappPT.activity.settings.AggiornamentoAnagraficaActivity;
import com.org.sappPT.db.DatabaseHelper;
import com.org.sappPT.entities.anagrafica.Notifica;
import com.org.sappPT.errors.ErrorCodes;
import com.org.sappPT.errors.ErrorSeverity;
import com.org.sappPT.errors.SAException;
import com.org.sappPT.list.item.NotificaItem;
import com.org.sappPT.serviceentities.response.GetAllAnagraficaResponse;
import com.org.sappPT.system.MySecurityApp;
import com.org.sappPT.utils.NetworkManager;
import com.org.sappPT.utils.SALogger;

public class NotificheAsynTask extends AsyncTask<String, Void, Boolean> {
    private ProgressDialog dialog;
    List<Message> titles;
    private Activity activity;
    private Context context;
    private LinearLayout layout;
    private static  int action;
    private static final int GETNUMBER=1001;
    private static final int GETNOTIFICHE=1002;
    private static final int ANNULLAPRENDINOTIFICAN=1003;
    String protocollo;
public NotificheAsynTask(Activity activity) {
    this.activity = activity;
    context = activity;
    action=NotificheAsynTask.ANNULLAPRENDINOTIFICAN;
    dialog = new ProgressDialog(this.context);
}

public NotificheAsynTask(Activity activity,String protocollo) {
    this.activity = activity;
    context = activity;
    action=NotificheAsynTask.GETNOTIFICHE;
    this.protocollo=protocollo;
    dialog = new ProgressDialog(this.context);
}

public NotificheAsynTask(Context context,LinearLayout view) {
	layout=view;
	this.context = context;
	action=NotificheAsynTask.GETNUMBER;
	
}

Integer number=null;
protected void onPreExecute() {
	if(action==GETNOTIFICHE || action==ANNULLAPRENDINOTIFICAN){
	    this.dialog.setMessage("Waiting......");
	    this.dialog.show();
	}
}

    @SuppressWarnings("deprecation")
	@Override
protected void onPostExecute(final Boolean success) {
    
    	if(action==GETNOTIFICHE || action==ANNULLAPRENDINOTIFICAN){
    		if (dialog.isShowing()) {
                dialog.dismiss();
            }
    	}
}

protected Boolean doInBackground(final String... args) {
    try{    
    	MySecurityApp appState = ((MySecurityApp)context.getApplicationContext());
		 NotificheAction actionNot= new NotificheAction(context.getApplicationContext(),appState.getSecurityToken());
		 if(action==GETNUMBER){
		      number= actionNot.NotificaGetNumber();
		      //numero notifica
		      TextView txtNum =(TextView)layout.findViewById(R.id.txtNum);	
		    	 if(number!=null && number>-1){
			    	   txtNum.setVisibility(View.VISIBLE);
			    	   txtNum.setText(number.toString());
		      	}
		 }else if(action==ANNULLAPRENDINOTIFICAN){
			 if(NetworkManager.checkStatusNetwork(context)){
					 actionNot.AnnullaPresaInCaricoNotifica(protocollo);
		        }
		 }
        return true;
      } catch (SocketTimeoutException e) {
 		SALogger.log("TextIconArrayAdapter", e.getMessage());
 		return false;
 	}
 	catch (SAException e) {
 		SALogger.log("TextIconArrayAdapter", e.getMessage());
 		return false;
 	}
 	catch (Exception e) {
 		//SALogger.log("TextIconArrayAdapter", e.getMessage());
 		return false;
 	}
   }
}