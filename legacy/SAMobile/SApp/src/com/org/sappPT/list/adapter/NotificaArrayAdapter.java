package com.org.sappPT.list.adapter;


import java.util.List;

import com.org.sappPT.R;
import com.org.sappPT.list.item.NotificaItem;


import android.content.Context;
import android.view.LayoutInflater;
import android.view.View;
import android.view.ViewGroup;
import android.widget.ArrayAdapter;
import android.widget.Button;
import android.widget.LinearLayout;
import android.widget.TextView;

public class NotificaArrayAdapter  extends ArrayAdapter<NotificaItem> {
		 int resource;
		    String response;
		    Context context;
		    //Initialize adapter

		    public NotificaArrayAdapter(Context context,int resource){
		    	super(context,resource);
		    	 this.resource=resource;
		    }
		    public NotificaArrayAdapter(Context context, int resource, List<NotificaItem> items) {
		        super(context, resource, items);
		        this.resource=resource;
		 
		    }   
		  
		  
		    @Override
		    public View getView(int position, View convertView, ViewGroup parent)
		    {
		        LinearLayout alertView;
		        //Get the current alert object
		        NotificaItem al = getItem(position);
		 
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
		        //Get the text boxes from the listitem.xml file
		        TextView txtDescrizione =(TextView)alertView.findViewById(R.id.txtDescrizione);
		        TextView txtProtocollo =(TextView)alertView.findViewById(R.id.txtProtocollo);
		        TextView txtTipo =(TextView)alertView.findViewById(R.id.txtTipo);
		        txtTipo.setText(al.getTipo().substring(0,1).toUpperCase()+al.getTipo().substring(1).toLowerCase());
		        TextView idHidden =(TextView)alertView.findViewById(R.id.idHidden);
		        if(al.tipo.equalsIgnoreCase("trasparenza"))
		        	alertView.setBackgroundColor( alertView.getResources().getColor(R.color.sa_green_trsparenza_row));
		        else
		        	alertView.setBackgroundColor(alertView.getResources().getColor(R.color.sa_yellow_trsparenza_row));
		        //Assign the appropriate data from our alert object above
		        txtDescrizione.setText(al.getDescrizione());
		        txtProtocollo.setText(al.getProtocollo());
		        idHidden.setText(al.getId().toString());
		        idHidden.setVisibility(View.GONE);
		       /* Button bt=(Button)alertView.findViewById(R.id.button1);
		        bt.setOnClickListener(new OnClickListener() {
					
					@Override
					public void onClick(View arg0) {
						// TODO Auto-generated method stub
						
					}
				});*/
		        
		        return alertView;
		    }
		    
		  
		    
		    
	}


