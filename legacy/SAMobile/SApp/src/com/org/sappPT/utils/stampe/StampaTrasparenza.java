package com.org.sappPT.utils.stampe;

import java.text.SimpleDateFormat;

import harmony.java.awt.Color;

import android.content.Context;

import com.lowagie.text.DocumentException;
import com.lowagie.text.Element;
import com.lowagie.text.Rectangle;
import com.lowagie.text.pdf.PdfPCell;
import com.lowagie.text.pdf.PdfPTable;
import com.org.sappPT.entities.anagrafica.ElementoDanneggiato;
import com.org.sappPT.entities.anagrafica.Veicolo;
import com.org.sappPT.entities.anagrafica.VeicoloTrasparenza;
import com.org.sappPT.entities.moduli.ModuloTrasparenza;

public class StampaTrasparenza extends StampaBase {
 private ModuloTrasparenza modulo;
	public StampaTrasparenza(Context context,ModuloTrasparenza modulo) {
		super(context,modulo.getProtocollo(), "trasparenza", "Modulo Trasparenza");
		this.modulo=modulo;
	}

	@Override
	protected void bindStampa() throws DocumentException {
		 PdfPTable outertable = new PdfPTable(1);
         PdfPTable innertable = new PdfPTable(2);
         float[] inner = { 25,75};
         innertable.setWidths(inner);
     
         outertable.getDefaultCell().setBorder(0);
         
         innertable.addCell(createHeaderCell("- Organo Chiamante -",2));
         innertable.addCell(createCell("Tipo Chiamante",0,Element.ALIGN_MIDDLE,Element.ALIGN_RIGHT,0,15,false));
         innertable.addCell(createCell(modulo.getTipoChiamante(),0,Element.ALIGN_MIDDLE,Element.ALIGN_LEFT,15,0,true));
         innertable.addCell(createCell("del Comando/Sezione di",0,Element.ALIGN_MIDDLE,Element.ALIGN_RIGHT,0,15,false));
         innertable.addCell(createCell(modulo.getDenominazioneChiamante(),0,Element.ALIGN_MIDDLE,Element.ALIGN_LEFT,15,0,true));
         innertable.addCell(createCell("Via/Piazza",0,Element.ALIGN_MIDDLE,Element.ALIGN_RIGHT,0,15,false));
         innertable.addCell(createCell(modulo.getIndirizzoChiamante(),0,Element.ALIGN_MIDDLE,Element.ALIGN_LEFT,15,0,true));
         innertable.addCell(createCell("Corpo presente",0,Element.ALIGN_MIDDLE,Element.ALIGN_RIGHT,0,15,false));
         innertable.addCell(createCell(modulo.getCorpoInLoco(),0,Element.ALIGN_MIDDLE,Element.ALIGN_LEFT,15,0,true));
         PdfPCell cell = new PdfPCell (innertable);
         cell.setPaddingTop(50);
         cell.setBorder(0);
         cell.setPaddingLeft(0);
         cell.setPaddingRight(0);
         outertable.addCell(cell);                       
         outertable.setTotalWidth(document.getPageSize().getWidth() - document.leftMargin() - document.rightMargin());
         innertable = new PdfPTable(2);
         float[] inner2 = { 25,75};
         innertable.setWidths(inner2);
         innertable.addCell(createHeaderCell("- Dati Generali -",2));
         innertable.addCell(createCell("Data e ora dell'intervento",0,Element.ALIGN_MIDDLE,Element.ALIGN_RIGHT,0,15,false));
         SimpleDateFormat sdf =new SimpleDateFormat("dd/MM/yyyy HH:mm:ss");
         innertable.addCell(createCell(sdf.format(modulo.getDataIncidente()),0,Element.ALIGN_MIDDLE,Element.ALIGN_LEFT,15,0,true));
         innertable.addCell(createCell("Comune",0,Element.ALIGN_MIDDLE,Element.ALIGN_RIGHT,0,15,false));
         innertable.addCell(createCell(modulo.getComuneIncidente()+" ("+modulo.getProvinciaIncidente()+")",0,Element.ALIGN_MIDDLE,Element.ALIGN_LEFT,15,0,true));
         innertable.addCell(createCell("Via/Piazza",0,Element.ALIGN_MIDDLE,Element.ALIGN_RIGHT,0,15,false));
         innertable.addCell(createCell(modulo.getIndirizzoIncidente(),0,Element.ALIGN_MIDDLE,Element.ALIGN_LEFT,15,0,true));
         cell = new PdfPCell (innertable);
         cell.setPaddingTop(10);
         cell.setBorder(0);
         outertable.addCell(cell);
         
         innertable = new PdfPTable(7);
         float[] inner3 = { 25,5,10,30,5,20,5 };
         
         innertable.setWidths(inner3);
         
         innertable.addCell(createHeaderCell("- Informazione Aggiuntive -",7));
         innertable.addCell(createCell("Pertinenze danneggiate",0,Element.ALIGN_MIDDLE,Element.ALIGN_RIGHT,0,5,false));
         innertable.addCell(createCell(modulo.isPertinenzeDanneggiate()!=null && modulo.isPertinenzeDanneggiate()?"SI":"NO",0,Element.ALIGN_MIDDLE,Element.ALIGN_LEFT,5,0,true));
         innertable.addCell(createCell("",0,Element.ALIGN_MIDDLE,Element.ALIGN_LEFT,5,0,false));
         innertable.addCell(createCell("Pedoni coinvolti nell'incidente",0,Element.ALIGN_MIDDLE,Element.ALIGN_RIGHT,0,5,false));
         innertable.addCell(createCell(modulo.isPedoni()!=null && modulo.isPedoni()?"SI":"NO",0,Element.ALIGN_MIDDLE,Element.ALIGN_LEFT,5,0,true));
         innertable.addCell(createCell("Numero",0,Element.ALIGN_MIDDLE,Element.ALIGN_RIGHT,0,5,false));
         innertable.addCell(createCell(modulo.getNumeroPedoni()!=null?modulo.getNumeroPedoni().toString():"",0,Element.ALIGN_MIDDLE,Element.ALIGN_LEFT,5,0,true));
         innertable.addCell(createCell("Presenza testimoni",0,Element.ALIGN_MIDDLE,Element.ALIGN_RIGHT,0,5,false));
         innertable.addCell(createCell(modulo.isPresenzaTestimoni()!=null && modulo.isPresenzaTestimoni()?"SI":"NO",0,Element.ALIGN_MIDDLE,Element.ALIGN_LEFT,5,0,true));
         innertable.addCell(createCell("",0,Element.ALIGN_MIDDLE,Element.ALIGN_LEFT,5,0,false));
         innertable.addCell(createCell("Feriti nell'incidente",0,Element.ALIGN_MIDDLE,Element.ALIGN_RIGHT,0,5,false));
         innertable.addCell(createCell(modulo.isFeriti()!=null && modulo.isFeriti()?"SI":"NO",0,Element.ALIGN_MIDDLE,Element.ALIGN_LEFT,5,0,true));
         innertable.addCell(createCell("Numero",0,Element.ALIGN_MIDDLE,Element.ALIGN_RIGHT,0,5,false));
         innertable.addCell(createCell(modulo.getNumeroFeriti()!=null?modulo.getNumeroFeriti().toString():"",0,Element.ALIGN_MIDDLE,Element.ALIGN_LEFT,5,0,true));
         innertable.addCell(createCell("CAI",0,Element.ALIGN_MIDDLE,Element.ALIGN_RIGHT,0,5,false));
         innertable.addCell(createCell(modulo.isCAI()!=null && modulo.isCAI()?"SI":"NO",0,Element.ALIGN_MIDDLE,Element.ALIGN_LEFT,5,0,true));
         innertable.addCell(createCell("",0,Element.ALIGN_MIDDLE,Element.ALIGN_LEFT,5,0,false));
         innertable.addCell(createCell("Morti nell'incidente",0,Element.ALIGN_MIDDLE,Element.ALIGN_RIGHT,0,5,false));
         innertable.addCell(createCell(modulo.isMorti()!=null && modulo.isMorti()?"SI":"NO",0,Element.ALIGN_MIDDLE,Element.ALIGN_LEFT,5,0,true));
         innertable.addCell(createCell("Numero",0,Element.ALIGN_MIDDLE,Element.ALIGN_RIGHT,0,5,false));
         innertable.addCell(createCell(modulo.getNumeroMorti()!=null?modulo.getNumeroMorti().toString():"",0,Element.ALIGN_MIDDLE,Element.ALIGN_LEFT,5,0,true));
         innertable.addCell(createCell("Fondo stradale",0,Element.ALIGN_MIDDLE,Element.ALIGN_RIGHT,0,5,false));
         innertable.addCell(createCell(modulo.getFondoStradale(),2,Element.ALIGN_MIDDLE,Element.ALIGN_LEFT,5,0,true));
         innertable.addCell(createCell("Meteo",0,Element.ALIGN_MIDDLE,Element.ALIGN_RIGHT,0,5,false));
         innertable.addCell(createCell(modulo.getMeteo(),3,Element.ALIGN_MIDDLE,Element.ALIGN_LEFT,5,0,true));
         cell = new PdfPCell (innertable);
         cell.setPaddingTop(10);
         cell.setBorder(0);
         outertable.addCell(cell);
         innertable = new PdfPTable(1);
//         innertable.addCell(createHeaderCell("- Note -",7));
//         cell=createCell(modulo.getNote(),200,0,Element.ALIGN_TOP,Element.ALIGN_LEFT,5,0,true,null);
         innertable.addCell(cell);
       
         cell = new PdfPCell (innertable);
         cell.setPaddingTop(10);
         cell.setBorder(0);
         outertable.addCell(cell);
         document.add(outertable);
         document.newPage();
         outertable = new PdfPTable(1);
         innertable = new PdfPTable(9);
         float[] inner4 = { 13,5,13,5,13,5,13,5,28 };
         innertable.setWidths(inner4);
         innertable.addCell(createHeaderCell("- Veicoli Coinvolti -",9));
         
         if(modulo.getListaVeicoliTrasparenza()==null || modulo.getListaVeicoliTrasparenza().size()==0){
        	 
         }else{
        	 for(int i=0;i<modulo.getListaVeicoliTrasparenza().size();i++){
        		 VeicoloTrasparenza veicoloTra=modulo.getListaVeicoliTrasparenza().get(i);
        		 Veicolo veicolo=veicoloTra.getVeicolo();
		         innertable.addCell(createCell("Tipo Veicolo:",2,Element.ALIGN_MIDDLE,Element.ALIGN_LEFT,5,0,false));
		         innertable.addCell(createCell("Targa:",2,Element.ALIGN_MIDDLE,Element.ALIGN_LEFT,5,0,false));
		         innertable.addCell(createCell("Marca:",2,Element.ALIGN_MIDDLE,Element.ALIGN_LEFT,5,0,false));
		         innertable.addCell(createCell("Modello:",2,Element.ALIGN_MIDDLE,Element.ALIGN_LEFT,5,0,false));
		         innertable.addCell(createCell("Assicurazione:",0,Element.ALIGN_MIDDLE,Element.ALIGN_LEFT,5,0,false));
		         
		         innertable.addCell(createCell(veicolo.getTipoMezzo().getDescrizione(),2,Element.ALIGN_MIDDLE,Element.ALIGN_LEFT,5,0,true));
		         innertable.addCell(createCell(veicolo.getTarga(),2,Element.ALIGN_MIDDLE,Element.ALIGN_LEFT,5,0,true));
		         innertable.addCell(createCell(veicolo.getMarca(),2,Element.ALIGN_MIDDLE,Element.ALIGN_LEFT,5,0,true));
		         innertable.addCell(createCell(veicolo.getModello(),2,Element.ALIGN_MIDDLE,Element.ALIGN_LEFT,5,0,true));
		         innertable.addCell(createCell(veicolo.getAssicurazione(),2,Element.ALIGN_MIDDLE,Element.ALIGN_LEFT,5,0,true));
		         
		         
		         innertable.addCell(createCell("Rimozione carro attrezzi:",0,Element.ALIGN_MIDDLE,Element.ALIGN_RIGHT,0,0,false));
		         innertable.addCell(createCell(veicoloTra.isTrasportoCarroattrezzi()!=null && veicoloTra.isTrasportoCarroattrezzi()?"SI":"NO",0,Element.ALIGN_MIDDLE,Element.ALIGN_LEFT,5,0,true));
		         innertable.addCell(createCell("Veicolo in sosta:",0,Element.ALIGN_MIDDLE,Element.ALIGN_RIGHT,0,0,false));
		         innertable.addCell(createCell(veicolo.isVeicoloInSosta()!=null && veicolo.isVeicoloInSosta()?"SI":"NO",0,Element.ALIGN_MIDDLE,Element.ALIGN_LEFT,5,0,true));
		         innertable.addCell(createCell("Airbag esplosi:",0,Element.ALIGN_MIDDLE,Element.ALIGN_RIGHT,0,0,false));
		         innertable.addCell(createCell(veicoloTra.isAirBagEsplosi()!=null && veicoloTra.isAirBagEsplosi()?"SI":"NO",0,Element.ALIGN_MIDDLE,Element.ALIGN_LEFT,5,0,true));
		         innertable.addCell(createCell("Numero occupanti:",0,Element.ALIGN_MIDDLE,Element.ALIGN_RIGHT,0,0,false));
		         innertable.addCell(createCell(veicoloTra.getNumeroOccupanti()!=null?veicoloTra.getNumeroOccupanti().toString():"",0,Element.ALIGN_MIDDLE,Element.ALIGN_LEFT,5,0,true));
		         innertable.addCell(createCell("",0,Element.ALIGN_MIDDLE,Element.ALIGN_LEFT,0,0,false));
		         
		         if(veicoloTra.getListaElementiDanneggiati()!=null){
			         for(int j=0;j<veicoloTra.getListaElementiDanneggiati().size();j++){
			        	 ElementoDanneggiato ed=veicoloTra.getListaElementiDanneggiati().get(j);
			        	 innertable.addCell(createCell("Elemento danneggiato:",0,Element.ALIGN_MIDDLE,Element.ALIGN_RIGHT,0,0,false));
				         innertable.addCell(createCell(ed.getCodiceElemento(),0,Element.ALIGN_MIDDLE,Element.ALIGN_LEFT,5,0,true));
				         innertable.addCell(createCell("Grado danno:",0,Element.ALIGN_MIDDLE,Element.ALIGN_RIGHT,0,0,false));
				         innertable.addCell(createCell(ed.getGradoDanno(),2,Element.ALIGN_MIDDLE,Element.ALIGN_LEFT,5,0,true));
				         innertable.addCell(createCell("",4,Element.ALIGN_MIDDLE,Element.ALIGN_LEFT,0,0,false));
			         }
		         }
		         if(i!=modulo.getListaVeicoliTrasparenza().size()-1){
			         PdfPCell bordo= createCell("",9,Element.ALIGN_MIDDLE,Element.ALIGN_LEFT,20,20,false);
			         Rectangle border = new Rectangle(0f, 0f);
			         border.setBorderWidthBottom(1f);
			         border.setBorderColor(Color.BLACK);
			         bordo.cloneNonPositionParameters(border);
			         innertable.addCell(bordo);
		         }
        	 }
         }
         
         
         
         
         
         
         
         cell = new PdfPCell (innertable);
         cell.setPaddingTop(30);
         cell.setBorder(0);
         outertable.addCell(cell);
         document.add(outertable);
	}

}
