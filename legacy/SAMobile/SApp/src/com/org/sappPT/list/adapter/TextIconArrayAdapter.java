package com.org.sappPT.list.adapter;


import java.net.SocketTimeoutException;
import java.util.List;


import com.org.sappPT.R;
import com.org.sappPT.action.NotificheAction;
import com.org.sappPT.activity.moduli.ModuloTrasparenzaActivity;
import com.org.sappPT.entities.anagrafica.Notifica;
import com.org.sappPT.errors.ErrorCodes;
import com.org.sappPT.errors.ErrorSeverity;
import com.org.sappPT.errors.SAException;
import com.org.sappPT.list.item.NotificaItem;
import com.org.sappPT.list.item.TextIconItem;
import com.org.sappPT.system.MySecurityApp;
import com.org.sappPT.task.NotificheAsynTask;
import com.org.sappPT.utils.SALogger;




import android.content.Context;
import android.content.Intent;
import android.view.LayoutInflater;
import android.view.View;
import android.view.ViewGroup;
import android.widget.ArrayAdapter;
import android.widget.ImageView;
import android.widget.LinearLayout;
import android.widget.TextView;

public class TextIconArrayAdapter  extends ArrayAdapter<TextIconItem> {
		 int resource;
		    String response;
		    Context context;
		    //Initialize adapter
		    public TextIconArrayAdapter(Context context, int resource, List<TextIconItem> items) {
		        super(context, resource, items);
		        this.resource=resource;
		        this.context=context;
		 
		    }   
		  
		  
		    @Override
		    public View getView(int position, View convertView, ViewGroup parent)
		    {
		        LinearLayout alertView;
		        //Get the current alert object
		        TextIconItem al = getItem(position);
		 
		        //Inflate the view
		        if(convertView==null)
		        {
		            alertView = new LinearLayout(getContext());
		            String inflater = Context.LAYOUT_INFLATER_SERVICE;
		            LayoutInflater vi;
		            vi = (LayoutInflater)getContext().getSystemService(inflater);
		            vi.inflate(resource, alertView, true);
		        }
		        else
		        {
		            alertView = (LinearLayout) convertView;
		        }
		        TextView txtDescrizione =(TextView)alertView.findViewById(R.id.txtDescrizione);
		        ImageView imgIcon =(ImageView)alertView.findViewById(R.id.icon);
		        TextView txtNum =(TextView)alertView.findViewById(R.id.txtNum);
		        txtDescrizione.setText(al.getDescrizione());
		        imgIcon.setImageBitmap(al.getIcon());
		        if(txtDescrizione.getText().toString().contains(getContext().getString(R.string.menu_notifiche))){
		      // try{
		        	/*MySecurityApp appState = ((MySecurityApp)context.getApplicationContext());
			        NotificheAction action= new NotificheAction(context.getApplicationContext(),appState.getSecurityToken());
			       Integer number= action.NotificaGetNumber();
			       if(number!=null && number>-1){
			    	   txtNum.setVisibility(View.VISIBLE);
			    	   txtNum.setText(number.toString());
			    	   
		        	}*/
		    	   
		    	   NotificheAsynTask nt=new NotificheAsynTask(context,alertView);
		    	   nt.execute();
        	/*} catch (SocketTimeoutException e) {
        		SALogger.log("TextIconArrayAdapter", e.getMessage());
        	}
        	catch (SAException e) {
        		SALogger.log("TextIconArrayAdapter", e.getMessage());
        	}
        	catch (Exception e) {
        		SALogger.log("TextIconArrayAdapter", e.getMessage());
        	}*/
		        	
		        	
		        	
		        }
		 
		        return alertView;
		    }
		    
		  
		    
		    
	}


