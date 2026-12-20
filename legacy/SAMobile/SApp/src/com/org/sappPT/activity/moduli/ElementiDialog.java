package com.org.sappPT.activity.moduli;

import com.org.sappPT.view.AutocarroMap;
import com.org.sappPT.view.AutomobileMap;
import com.org.sappPT.view.BiciclettaMap;
import com.org.sappPT.view.MotocicloMap;
import com.org.sappPT.view.ScooterMap;
import com.org.sappPT.view.TipoMezzoMap;
import android.app.Dialog;
import android.content.Context;

public class ElementiDialog extends Dialog {
	TipoMezzoMap plot=null;
	VeicoloDialog vd;
	 public ElementiDialog(final Context context,VeicoloDialog v,int tipoVeicolo)
	 	{
	 	    super(context);
	 	   vd=v;
	 	   switch(tipoVeicolo){
	 	   case 1:
	 	    	plot = new AutomobileMap(this.getContext(),this);
	 	    	this.setTitle("Mappa Autovettura");
	 	    	break;
	 	  case 2:
	 	    	plot = new AutocarroMap(this.getContext(),this);
	 	    	this.setTitle("Mappa Autocarro");
	 	    	break;
	 	 case 4:
	 	    	plot = new BiciclettaMap(this.getContext(),this);
	 	    	this.setTitle("Mappa Bicicletta");
	 	    	break;
	 	case 5:
 	    	plot = new MotocicloMap(this.getContext(),this);
 	    	this.setTitle("Mappa Motocicletta");
 	    	break;
	 	case 6:
 	    	plot = new ScooterMap(this.getContext(),this);
 	    	this.setTitle("Mappa Scooter");
 	    	break;
	 	   }
	 	   setContentView(plot);
	 	  
	 	}
	 public void getPunto(int index){
		 vd.addItemList(index);
		 this.dismiss();
	 }
}
