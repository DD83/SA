package com.org.sappPT.entities.moduli;

import java.text.ParseException;
import java.text.SimpleDateFormat;
import java.util.ArrayList;
import java.util.Date;
import java.util.Hashtable;
import java.util.List;
import java.util.Vector;

import org.ksoap2.serialization.PropertyInfo;
import org.ksoap2.serialization.SoapObject;

import android.util.Log;

import com.org.sappPT.entities.anagrafica.Modello;
import com.org.sappPT.entities.anagrafica.Veicolo;
import com.org.sappPT.entities.anagrafica.VeicoloTrasparenza;
import com.org.sappPT.fragment.VeicoliTrasparenzaFragment;
import com.org.sappPT.list.serializable.SerializableListVeicoli;


public class ModuloTrasparenza extends ModuloBase {
	private static final long serialVersionUID = 1000L;
	public ModuloTrasparenza(){
		this.ListaVeicoliTrasparenza=new ArrayList<VeicoloTrasparenza>();
	}

	public static final String tipoModulo = "trasparenza";
	
	@Override
	public String getTipoModulo() {
		return tipoModulo;
	}
	
	private Integer IDGravitaIncidente;
	private String GravitaIncidente;
	private Integer NumeroFeriti;
	private Integer NumeroTestimoni;
	private Integer NumeroPedoni;
	private Integer NumeroMorti;
	
	private Boolean PertinenzeDanneggiate;
	private Boolean PresenzaTestimoni;
	private Boolean PresenzaTestimoniVerificata;
	private Boolean PresenzaTestimoniRiferita;
	private Boolean Pedoni;
	private Boolean Feriti;
	private Boolean Morti;
	private Boolean CAI;
	
	private Boolean NoFotoCorpo;
	private Boolean NoFotoCittadino;
	
	
	
	public Boolean isNoFotoCorpo() {
		return NoFotoCorpo;
	}

	public void setNoFotoCorpo(Boolean noFotoCorpo) {
		NoFotoCorpo = noFotoCorpo;
	}

	public Boolean isNoFotoCittadino() {
		return NoFotoCittadino;
	}

	public void setNoFotoCittadino(Boolean noFotoCittadino) {
		NoFotoCittadino = noFotoCittadino;
	}

	

	public Integer getIDGravitaIncidente() {
		return IDGravitaIncidente;
	}

	public void setIDGravitaIncidente(Integer iDGravitaIncidente) {
		IDGravitaIncidente = iDGravitaIncidente;
	}

	public Boolean isCAI() {
		return CAI;
	}

	public void setCAI(Boolean cAI) {
		CAI = cAI;
	}

	public Boolean isFotoNonPreseCausaCorpo() {
		return FotoNonPreseCausaCorpo;
	}

	public void setFotoNonPreseCausaCorpo(Boolean fotoNonPreseCausaCorpo) {
		FotoNonPreseCausaCorpo = fotoNonPreseCausaCorpo;
	}

	public Boolean isFotoNonPreseCausaCivile() {
		return FotoNonPreseCausaCivile;
	}

	public void setFotoNonPreseCausaCivile(Boolean fotoNonPreseCausaCivile) {
		FotoNonPreseCausaCivile = fotoNonPreseCausaCivile;
	}

	private Boolean FotoNonPreseCausaCorpo;
	private Boolean FotoNonPreseCausaCivile;

	private List<VeicoloTrasparenza> ListaVeicoliTrasparenza;

	public List<VeicoloTrasparenza> getListaVeicoliTrasparenza() {
		return ListaVeicoliTrasparenza;
	}

	public void setListaVeicoliTrasparenza(
			List<VeicoloTrasparenza> listaVeicoliTrasparenza) {
		this.ListaVeicoliTrasparenza = listaVeicoliTrasparenza;
	}

	

	

	
	
	
	public String getGravitaIncidente() {
		return GravitaIncidente;
	}

	public void setGravitaIncidente(String gravitaIncidente) {
		this.GravitaIncidente = gravitaIncidente;
	}

	public Integer getNumeroFeriti() {
		return NumeroFeriti;
	}

	public void setNumeroFeriti(Integer numeroFeriti) {
		this.NumeroFeriti = numeroFeriti;
	}

	public Integer getNumeroTestimoni() {
		return NumeroTestimoni;
	}

	public void setNumeroTestimoni(Integer numeroTestimoni) {
		this.NumeroTestimoni = numeroTestimoni;
	}

	public Integer getNumeroPedoni() {
		return NumeroPedoni;
	}

	public void setNumeroPedoni(Integer numeroPedoni) {
		this.NumeroPedoni = numeroPedoni;
	}

	public Integer getNumeroMorti() {
		return NumeroMorti;
	}

	public void setNumeroMorti(Integer numeroMorti) {
		this.NumeroMorti = numeroMorti;
	}

	public Boolean isPertinenzeDanneggiate() {
		return PertinenzeDanneggiate;
	}

	public void setPertinenzeDanneggiate(Boolean pertinenzeDanneggiate) {
		this.PertinenzeDanneggiate = pertinenzeDanneggiate;
	}

	public Boolean isPresenzaTestimoni() {
		return PresenzaTestimoni;
	}

	public void setPresenzaTestimoni(Boolean presenzaTestimoni) {
		this.PresenzaTestimoni = presenzaTestimoni;
	}

	public Boolean isPresenzaTestimoniVerificata() {
		return PresenzaTestimoniVerificata;
	}

	public void setPresenzaTestimoniVerificata(Boolean presenzaTestimoniVerificata) {
		this.PresenzaTestimoniVerificata = presenzaTestimoniVerificata;
	}

	public Boolean isPresenzaTestimoniRiferita() {
		return PresenzaTestimoniRiferita;
	}

	public void setPresenzaTestimoniRiferita(Boolean presenzaTestimoniRiferita) {
		this.PresenzaTestimoniRiferita = presenzaTestimoniRiferita;
	}

	public Boolean isPedoni() {
		return Pedoni;
	}

	public void setPedoni(Boolean pedoni) {
		this.Pedoni = pedoni;
	}

	public Boolean isFeriti() {
		return Feriti;
	}

	public void setFeriti(Boolean feriti) {
		this.Feriti = feriti;
	}

	public Boolean isMorti() {
		return Morti;
	}

	public void setMorti(Boolean morti) {
		this.Morti = morti;
	}

	
	
	@Override
	public void fillObject(SoapObject response) {
		super.fillObject(response);
	
		
		if(response.hasProperty("GravitaIncidente"))
	    	this.GravitaIncidente=response.getProperty("GravitaIncidente").toString();
		
		if(response.hasProperty("IDGravitaIncidente"))
	    	this.IDGravitaIncidente=Integer.parseInt(response.getProperty("IDGravitaIncidente").toString());

		
		
		
		if(response.hasProperty("ListaVeicoliTrasparenza")){
       		
     		Vector nds=(Vector)response.getProperty("ListaVeicoliTrasparenza");
 		    	for(int i= 0; i< nds.size(); i++){
 		    		VeicoloTrasparenza obj=new VeicoloTrasparenza();
		    		obj.fillObject((SoapObject)nds.get(i));
 		    		this.getListaVeicoliTrasparenza().add(obj);	
 		    	}
       	}
	    
	}
	
	
	
	
	@Override
	public ModuloBase createModuleFromModule(String className)
			throws ClassNotFoundException, InstantiationException,
			IllegalAccessException {
			ModuloBase modulo=null;
			modulo= (ModuloBase)super.createModuleFromModule(className);
			if(modulo instanceof ModuloTrasparenza){
				((ModuloTrasparenza) modulo).setGravitaIncidente(this.getGravitaIncidente());
				((ModuloTrasparenza) modulo).setIDGravitaIncidente(this.getIDGravitaIncidente());
				((ModuloTrasparenza) modulo).setPertinenzeDanneggiate(this.isPertinenzeDanneggiate());
				((ModuloTrasparenza) modulo).setPresenzaTestimoni(this.isPresenzaTestimoni());
				((ModuloTrasparenza) modulo).setNumeroTestimoni(this.getNumeroTestimoni());
				((ModuloTrasparenza) modulo).setPedoni(this.isPedoni());
				((ModuloTrasparenza) modulo).setNumeroPedoni(this.getNumeroPedoni());
				((ModuloTrasparenza) modulo).setFeriti(this.isFeriti());
				((ModuloTrasparenza) modulo).setNumeroFeriti(this.getNumeroFeriti());
				((ModuloTrasparenza) modulo).setMorti(this.isMorti());
				((ModuloTrasparenza) modulo).setNumeroMorti(this.getNumeroMorti());
				((ModuloTrasparenza) modulo).setCAI(this.isCAI());
				
				
			}
				
		
				List<VeicoloTrasparenza> lista=this.getListaVeicoliTrasparenza();
				if(modulo instanceof ModuloSversamento)
				 ((ModuloSversamento) modulo).setListaVeicoli(new ArrayList<Veicolo>());
				else
				 ((ModuloTrasparenza) modulo).setListaVeicoliTrasparenza(new ArrayList<VeicoloTrasparenza>());
				for(int i=0; i<lista.size();i++){
					if(modulo instanceof ModuloSversamento)
						((ModuloSversamento) modulo).getListaVeicoli().add(lista.get(i).getVeicolo().clona());
					else{
						VeicoloTrasparenza vt=lista.get(i).clona();
						 ((ModuloTrasparenza) modulo).getListaVeicoliTrasparenza().add(vt);
					}
				}
			
		
		return modulo;
	}
	
	
	
	
	/*
		public List<Bitmap> photos;
		public List<byte[]> foto;*/
}