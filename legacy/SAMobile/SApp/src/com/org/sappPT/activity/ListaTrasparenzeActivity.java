package com.org.sappPT.activity;




import java.io.File;
import java.util.ArrayList;
import java.util.List;

import com.org.sappPT.R;
import com.org.sappPT.activity.moduli.ModuloTrasparenzaActivity;
import com.org.sappPT.entities.anagrafica.ElementoDanneggiato;
import com.org.sappPT.entities.moduli.ModuloBase;
import com.org.sappPT.entities.moduli.ModuloSversamento;
import com.org.sappPT.entities.moduli.ModuloTrasparenza;
import com.org.sappPT.eventlistner.OnDeleteRowEventListner;
import com.org.sappPT.eventlistner.OnSelectedItemEventListner;
import com.org.sappPT.list.adapter.ModuloAdapter;
import com.org.sappPT.utils.SchedaStorer;
import com.org.sappPT.utils.Serializer;

import android.content.Context;
import android.content.Intent;
import android.os.Bundle;
import android.os.Environment;
import android.view.View;
import android.view.View.OnClickListener;
import android.widget.AdapterView;
import android.widget.ArrayAdapter;
import android.widget.Button;
import android.widget.ListView;
import android.widget.AdapterView.OnItemClickListener;

public class ListaTrasparenzeActivity extends BaseActivity  {
	private List<ModuloTrasparenza> moduli1;
	private List<ModuloTrasparenza> moduli2;
	private ListView lv1;
	private ListView lv2;
	Button bt;
	ModuloAdapter ada1=null;
	ModuloAdapter ada2=null;
	Context context;
	 @Override
	    protected void onCreate(Bundle savedInstanceState) {
		 super.onCreate(savedInstanceState);
	        setContentView(R.layout.lista_trasparenze);
	        searchLeaf(true);
	        this.context=this;
	        lv1 = (ListView) findViewById(R.id.lista1Trasparenza);
	        bt = (Button) findViewById(R.id.btn_new_modulo);
	       ada1=new ModuloAdapter(ListaTrasparenzeActivity.this,R.layout.listitem_trasparenza, moduli1);
	    	lv1.setAdapter(ada1);
	    	ada1.setOnSelectedItemEventListner(new OnSelectedItemEventListner()
			{
			    
				@Override
				public void onSelect(ArrayAdapter<?> adapter, int position) {
					 Intent i = new Intent(context,ModuloTrasparenzaActivity.class); 
					   Bundle bundle = new Bundle();
					   bundle.putString("protocollo",  moduli1.get(position).getProtocollo());
					   i.putExtras(bundle);
					   context.startActivity(i);
				}
			});
	    	ada1.setOnDeleteRowEventListner(new ElementoRemoveHandler());

	    	 lv2 = (ListView) findViewById(R.id.lista2Trasparenza);
		      
		       	ada2=new ModuloAdapter(ListaTrasparenzeActivity.this,R.layout.listitem_trasparenza,moduli2);
		    	lv2.setAdapter(ada2);
		    	ada2.setOnSelectedItemEventListner(new OnSelectedItemEventListner()
				{
				    
					@Override
					public void onSelect(ArrayAdapter<?> adapter, int position) {
						 Intent i = new Intent(context,ModuloTrasparenzaActivity.class); 
						   Bundle bundle = new Bundle();
						   bundle.putString("protocollo",  moduli2.get(position).getProtocollo());
						   i.putExtras(bundle);
						   context.startActivity(i);
					}
				});
		    	ada2.setOnDeleteRowEventListner(new ElementoRemoveHandler());

		    	bt.setOnClickListener(new OnClickListener() {
					
					@Override
					public void onClick(View v) {
						Intent i = new Intent(context,ModuloTrasparenzaActivity.class);
						context.startActivity(i);
						
					}
				});
	    }    

	
	
	 public void searchLeaf(boolean nuevo) {
		 moduli1=new ArrayList<ModuloTrasparenza>();
	    	moduli2=new ArrayList<ModuloTrasparenza>();
	    	List<ModuloBase> lista=Serializer.DeserializeAllObject("trasparenza", this);
	    	for(int i=0;i<lista.size();i++){
	    		ModuloTrasparenza modulo=(ModuloTrasparenza)lista.get(i);
	    		if(modulo!=null){
	    			if(!modulo.isInviato())
	    			if(modulo.getDataArrivo()==null)
	    			moduli1.add(modulo);
	    			else
	    				moduli2.add(modulo);
	    		}
	    		
	    	}
	    }
	 
	  
	 int idEle;
	 public class ElementoRemoveHandler implements OnDeleteRowEventListner 
	    {
	    	public void onDelete( ArrayAdapter <?> adapter,int position ){
	    		ModuloTrasparenza modulo=(ModuloTrasparenza)adapter.getItem(position);
	    		SchedaStorer ss=new SchedaStorer("trasparenza",modulo.getProtocollo(),context);
	    		ss.deleteAll();
	    		
	    	}
	    }
	 	    
	
}
