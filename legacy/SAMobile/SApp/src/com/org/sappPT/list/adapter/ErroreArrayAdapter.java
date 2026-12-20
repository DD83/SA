package com.org.sappPT.list.adapter;


import java.util.List;


import com.org.sappPT.R;
import com.org.sappPT.list.item.TextIconItem;




import android.content.Context;
import android.view.LayoutInflater;
import android.view.View;
import android.view.ViewGroup;
import android.widget.ArrayAdapter;
import android.widget.ImageView;
import android.widget.LinearLayout;
import android.widget.TextView;

public class ErroreArrayAdapter  extends ArrayAdapter<String> {
		 int resource;
		    String response;
		    Context context;
		    //Initialize adapter
		    public ErroreArrayAdapter(Context context, int resource, List<String> items) {
		        super(context, resource, items);
		        this.resource=resource;
		 
		    }   
		  
		  
		    @Override
		    public View getView(int position, View convertView, ViewGroup parent)
		    {
		        LinearLayout alertView;
		        //Get the current alert object
		        String al = getItem(position);
		 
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
		 
		        TextView txtDescrizione =(TextView)alertView.findViewById(R.id.txtDescErrore);
		 
		        txtDescrizione.setText(al);
		        
		 
		        return alertView;
		    }
		    
		  
		    
		    
	}


