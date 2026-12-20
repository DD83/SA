package com.org.sappPT.activity.moduli;
import java.io.File;

import com.org.sappPT.R;
import com.org.sappPT.activity.ErroriDialog;
import com.org.sappPT.entities.moduli.ModuloBase;
import com.org.sappPT.entities.moduli.ModuloSversamento;
import com.org.sappPT.eventlistner.OnCloseEventListner;
import com.org.sappPT.utils.FotoFileFilter;
import com.org.sappPT.utils.SAFile;
import com.org.sappPT.utils.SALogger;
import com.org.sappPT.utils.SchedaStorer;

import android.app.Dialog;
import android.content.Context;
import android.os.Environment;
import android.view.View;
import android.widget.Button;
import android.widget.EditText;
import android.widget.RadioButton;
import android.widget.RadioGroup;
public class ClonaModuloDialog extends Dialog {
	
	Button bt;
	EditText txt_Protocollo;
	RadioGroup radioTipo ;
	ModuloBase modulo;
private OnCloseEventListner onCloseEventListner;
	

	public void setOnCloseEventListner(OnCloseEventListner onCloseEventListner) {
		this.onCloseEventListner = onCloseEventListner;
	}
	
	
	public void onPostCreated(){
		
	 
	 bt=(Button)findViewById(R.id.bt_clona);
	 radioTipo =(RadioGroup)findViewById(R.id.rg_tipoModulo);
	 txt_Protocollo=(EditText)this.findViewById(R.id.txt_Protocollo);
    if(modulo instanceof ModuloSversamento){
    		radioTipo.check(R.id.rd_Trasparenza);
    		//radioTipo.findViewById(R.id.rd_Sversamento).setVisibility(View.GONE);
    	}
    else{
    		radioTipo.check(R.id.rd_Sversamento);
    		//radioTipo.findViewById(R.id.rd_Trasparenza).setVisibility(View.GONE);
    	}
  
	}
	
	public ClonaModuloDialog(final Context context,ModuloBase modulo){
		super(context);
		this.modulo=modulo;
		createDialog();
	}
	
	 
	 private void createDialog(){
		 setTitle("Edit Veicolo");
	 	    setContentView(R.layout.dialog_clone);
	 	   onPostCreated();	      
	       bt.setOnClickListener(new ButtonClickHandler());
	  
	 }
	 
	 
	 
		
		public class ButtonClickHandler implements View.OnClickListener 
	    {
	    	public void onClick( View view ){
	    		switch(view.getId()){
	    		case R.id.bt_clona:
	    			if(radioTipo.getCheckedRadioButtonId()>-1){
	    				RadioButton rd=(RadioButton) radioTipo.findViewById(radioTipo.getCheckedRadioButtonId());
	    				try {
							ModuloBase moduloClone=modulo.createModuleFromModule(rd.getTag().toString());
							moduloClone.setProtocollo(txt_Protocollo.getText().toString());
							SchedaStorer sd =new SchedaStorer(moduloClone.getTipoModulo(),moduloClone.getProtocollo(),ClonaModuloDialog.this.getContext());
							sd.salva(moduloClone);
							File dir=new File(Environment.getExternalStorageDirectory().getPath()+ "/sappandroidCLOPT/"+moduloClone.getTipoModulo()+"/"+moduloClone.getProtocollo()+"/");
							File dirDa=new File(Environment.getExternalStorageDirectory().getPath()+ "/sappandroidCLOPT/"+modulo.getTipoModulo()+"/"+modulo.getProtocollo()+"/");
							if(!dir.exists()) dir.mkdirs();
							File fls[]=dirDa.listFiles(new FotoFileFilter());
							for(int i=0;i<fls.length;i++){
								File flA=new File(dir,"foto_"+i+".png");
							 	try{
							 		SAFile.copyfile(fls[i], flA);
							 	}catch (Exception e) {
									SALogger.log("Copia foto temp error", e.getMessage());
								}
							}
							
						} catch (ClassNotFoundException e) {
							SALogger.log("Errore nel clona modulo "+modulo.getTipoModulo()+" "+modulo.getProtocollo(), e.getMessage());
						} catch (InstantiationException e) {
							SALogger.log("Errore nel clona modulo "+modulo.getTipoModulo()+" "+modulo.getProtocollo(), e.getMessage());
						} catch (IllegalAccessException e) {
							SALogger.log("Errore nel clona modulo "+modulo.getTipoModulo()+" "+modulo.getProtocollo(), e.getMessage());
						}
	    				
	    				if(onCloseEventListner!=null) onCloseEventListner.onClose(ClonaModuloDialog.this);
	    				ClonaModuloDialog.this.dismiss();
	    		    }else{
	    		    	ErroriDialog ed=new ErroriDialog(view.getContext(),"Selezionare il tipo modulo!");
	    		    	ed.show();
	    		    }
	    			
	    			break;
	    		
	    		}
	    	}
	    }
		
		
}
