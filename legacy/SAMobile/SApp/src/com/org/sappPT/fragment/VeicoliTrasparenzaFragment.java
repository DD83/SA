package com.org.sappPT.fragment;



import java.util.ArrayList;
import java.util.List;

import android.app.Dialog;
import android.os.Bundle;
import android.util.Log;
import android.view.LayoutInflater;
import android.view.View;
import android.view.WindowManager;
import android.view.View.OnClickListener;
import android.view.ViewGroup;
import android.widget.AdapterView;
import android.widget.AdapterView.OnItemClickListener;
import android.widget.ArrayAdapter;
import android.widget.Button;
import android.widget.ImageButton;
import android.widget.ListView;

import com.org.sappPT.R;
import com.org.sappPT.activity.moduli.VeicoloDialog;
import com.org.sappPT.entities.anagrafica.VeicoloTrasparenza;
import com.org.sappPT.entities.moduli.ModuloBase;
import com.org.sappPT.entities.moduli.ModuloTrasparenza;
import com.org.sappPT.eventlistner.OnCloseEventListner;
import com.org.sappPT.eventlistner.OnSelectedItemEventListner;
import com.org.sappPT.list.adapter.VeicoliArrayAdapter;

public class VeicoliTrasparenzaFragment extends BaseFragment  {
	protected Button _button;
	VeicoloDialog dialog ;
	private ListView lv1;
	VeicoliArrayAdapter ada1=null;
	List<VeicoloTrasparenza> listVeicoli;
	
	int index=-1;
	
	@Override
	protected String getName() {
	
		return "Veicoli";
	}
	
	@Override
	public void onCreate(Bundle savedInstanceState) {
		super.onCreate(savedInstanceState);
		
		Log.e("Test", "hello");
		if(!bm.hash.containsKey("vei"))
		bm.hash.put("vei", this);
		//bind(bm.getModulo());

	}
	
	@Override
	public void onStart() {
		super.onStart();
		if(this.isPostBack){
			BindLista();
		}
	}
	
	public void BindLista(){
		if(listVeicoli==null)listVeicoli=new ArrayList<VeicoloTrasparenza>();
		lv1=((ListView)bm.findViewById(R.id.listaVeicoli));
		ada1=new VeicoliArrayAdapter(this.getActivity(),R.layout.veicolo_row, listVeicoli);
		lv1.setAdapter(ada1);
		ada1.setOnSelectedItemEventListner(new OnSelectedItemEventListner()
		{
		    
			@Override
			public void onSelect(ArrayAdapter<?> adapter, int position) {
				lv1.setSelection(position);
				showDialog(lv1,listVeicoli.get(position));
		    	index=position;
				
			}
		});
	}
	
	@Override
	public void bind(ModuloBase mb) {
		
		ModuloTrasparenza mt=(ModuloTrasparenza)mb;
		listVeicoli=mt.getListaVeicoliTrasparenza();
		BindLista();
		super.bind(mb);
	}
	
	@Override
	public void onActivityCreated(Bundle savedInstanceState) {
		super.onActivityCreated(savedInstanceState);
	}
	@Override
	public View onCreateView(LayoutInflater inflater, ViewGroup container, Bundle savedInstanceState) {
		View view = inflater.inflate(R.layout.veicoli_trasparenza, container, false);
		_button=(Button)view.findViewById(R.id.buttonShowCustomDialog);
		 _button.setOnClickListener( new ButtonClickHandler() );
		 Button _ImageButton=(Button)view.findViewById(R.id.btn_del_veicolo);
		 _ImageButton.setOnClickListener(new OnClickListener() {
		        @Override
		            public void onClick(View v) {
			        	
		        	ada1.removeSelected();
		            }
		        });
		return view;
	}
	
	public class ButtonClickHandler implements View.OnClickListener 
    {
    	public void onClick( View view ){
    		showDialog(view,new VeicoloTrasparenza());
    		index=-1;
    	}
    }
	
	public void showDialog(View v,VeicoloTrasparenza veicolo) {
	    dialog = new VeicoloDialog(bm,veicolo);
	    if(veicolo.getVeicolo()!=null && veicolo.getVeicolo().getTarga()!=null
	    		&& ! veicolo.getVeicolo().getTarga().equalsIgnoreCase(""))
	    dialog.setTitle(getString(R.string.DialogVeicoloTarga) + veicolo.getVeicolo().getTarga());
	    else
	    	dialog.setTitle(getString(R.string.DialogVeicolo));
	    
	    dialog.setOnCloseEventListner(new OnCloseEventListner() {
			
			@Override
			public void onClose(Dialog d) {
				VeicoloTrasparenza ve=dialog.save();
	        	if(index==-1){
	        	listVeicoli.add(ve);
	        	}else{
	        		listVeicoli.set(index,ve);
	        	}
	        	ada1.notifyDataSetChanged();
			}
		});
	  /*  Button button = (Button) dialog.findViewById(R.id.btn_aggiungiVeicolo);
	    Button button2 = (Button) dialog.findViewById(R.id.btn_aggiungiVeicolo2);
        button.setOnClickListener(new OnClickListener() {
        @Override
            public void onClick(View v) {
	        	VeicoloTrasparenza ve=dialog.save();
	        	if(index==-1){
	        	listVeicoli.add(ve);
	        	}else{
	        		listVeicoli.set(index,ve);
	        	}
	        	ada1.notifyDataSetChanged();
            }
        }); 
        button2.setOnClickListener(new OnClickListener() {
            @Override
                public void onClick(View v) {
            	
    	        	VeicoloTrasparenza ve=dialog.save();
    	        	if(index==-1){
    	        	listVeicoli.add(ve);
    	        	}else{
    	        		listVeicoli.set(index,ve);
    	        	}
    	        	ada1.notifyDataSetChanged();
                }
            }); */
        WindowManager.LayoutParams lp = new WindowManager.LayoutParams();
	    lp.copyFrom(dialog.getWindow().getAttributes());
	    lp.width = WindowManager.LayoutParams.FILL_PARENT;
	    lp.height = WindowManager.LayoutParams.FILL_PARENT;
	    dialog.show();
	    dialog.getWindow().setAttributes(lp);
	}
	@Override
	public void setEditable(boolean editable) {
		if(((Button)bm.findViewById(R.id.buttonShowCustomDialog))!=null)
		((Button)bm.findViewById(R.id.buttonShowCustomDialog)).setEnabled(editable);
		if(((Button)bm.findViewById(R.id.btn_del_veicolo))!=null)
			((Button)bm.findViewById(R.id.btn_del_veicolo)).setEnabled(editable);
	}
	
	
	
	
	
}