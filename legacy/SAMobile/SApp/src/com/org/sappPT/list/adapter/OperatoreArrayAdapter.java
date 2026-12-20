package com.org.sappPT.list.adapter;


import java.util.List;

import com.org.sappPT.R;
import com.org.sappPT.entities.anagrafica.Operatore;
import android.content.Context;
import android.view.LayoutInflater;
import android.view.View;
import android.view.ViewGroup;
import android.widget.ArrayAdapter;
import android.widget.LinearLayout;
import android.widget.TextView;

public class OperatoreArrayAdapter  extends ArrayAdapter<Operatore>  {
		 int resource;
		    String response;
		    Context context;
		    //Initialize adapter

		    public OperatoreArrayAdapter(Context context,int resource){
		    	super(context,resource);
		    	 this.resource=resource;
		    }
		    public OperatoreArrayAdapter(Context context, int resource, List<Operatore> items) {
		        super(context, resource, items);
		        this.resource=resource;
		 
		    }   
		  
		  
		    @Override
		    public View getView(int position, View convertView, ViewGroup parent)
		    {
		        LinearLayout alertView;
		        //Get the current alert object
		        Operatore al = getItem(position);
		 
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
		        TextView txtDescrizione =(TextView)alertView.findViewById(R.id.txtNomeOperatore);
		        TextView idHidden =(TextView)alertView.findViewById(R.id.hdIdOperatore);
		        txtDescrizione.setText(al.getDescrizione());
		        idHidden.setText(al.getId().toString());
		      
		        return alertView;
		    }
		    
		  
		    
		    
	}



