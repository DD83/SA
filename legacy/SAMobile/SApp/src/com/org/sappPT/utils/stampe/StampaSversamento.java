package com.org.sappPT.utils.stampe;

import android.content.Context;

import com.lowagie.text.DocumentException;
import com.lowagie.text.Element;
import com.lowagie.text.Font;
import com.lowagie.text.FontFactory;
import com.lowagie.text.Rectangle;
import com.lowagie.text.pdf.PdfPCell;
import com.lowagie.text.pdf.PdfPTable;
import com.org.sappPT.entities.anagrafica.Rifiuto;
import com.org.sappPT.entities.anagrafica.Veicolo;
import com.org.sappPT.entities.moduli.ModuloSversamento;

import java.text.SimpleDateFormat;
import java.util.List;

import harmony.java.awt.Color;

public class StampaSversamento extends StampaBase {
 private ModuloSversamento modulo;
	public StampaSversamento(Context context,ModuloSversamento modulo) {
		super(context,modulo.getProtocollo(), "sversamento", "Modulo Sversamento");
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
         innertable = new PdfPTable(4);
         float[] inner2 = { 25,25,25,25};
         innertable.setWidths(inner2);
         innertable.addCell(createHeaderCell("- Dati Generali -",4));
         innertable.addCell(createCell("Data e ora dell'intervento",0,Element.ALIGN_MIDDLE,Element.ALIGN_RIGHT,0,15,false));
         SimpleDateFormat sdf =new SimpleDateFormat("dd/MM/yyyy HH:mm:ss");
         innertable.addCell(createCell(sdf.format(modulo.getDataIncidente()),3,Element.ALIGN_MIDDLE,Element.ALIGN_LEFT,15,0,true));
         
         innertable.addCell(createCell("Comune",0,Element.ALIGN_MIDDLE,Element.ALIGN_RIGHT,0,15,false));
         innertable.addCell(createCell(modulo.getComuneIncidente()+" ("+modulo.getProvinciaIncidente()+")",3,Element.ALIGN_MIDDLE,Element.ALIGN_LEFT,15,0,true));
         
         innertable.addCell(createCell("Via/Piazza",0,Element.ALIGN_MIDDLE,Element.ALIGN_RIGHT,0,15,false));
         innertable.addCell(createCell(modulo.getIndirizzoIncidente(),3,Element.ALIGN_MIDDLE,Element.ALIGN_LEFT,15,0,true));
         
         innertable.addCell(createCell("Fondo stradale",0,Element.ALIGN_MIDDLE,Element.ALIGN_RIGHT,0,5,false));
         innertable.addCell(createCell(modulo.getFondoStradale(),0,Element.ALIGN_MIDDLE,Element.ALIGN_LEFT,5,0,true));
         innertable.addCell(createCell("Meteo",0,Element.ALIGN_MIDDLE,Element.ALIGN_RIGHT,0,5,false));
         innertable.addCell(createCell(modulo.getMeteo(),0,Element.ALIGN_MIDDLE,Element.ALIGN_LEFT,5,0,true));
         
         innertable.addCell(createCell("Presenza di feriti/morti:",0,Element.ALIGN_MIDDLE,Element.ALIGN_RIGHT,0,5,false));
         innertable.addCell(createCell(modulo.getCasualitaIncidente(),3,Element.ALIGN_MIDDLE,Element.ALIGN_LEFT,5,0,true));
         
         innertable.addCell(cell);
         
         cell = new PdfPCell (innertable);
         cell.setPaddingTop(10);
         cell.setBorder(0);
         outertable.addCell(cell);
         
         innertable = new PdfPTable(6);
         float[] inner3 = { 10,10,30,10,10,30 };
         
         innertable.setWidths(inner3);
         Font f=FontFactory.getFont(FontFactory.HELVETICA, 6, Font.ITALIC, Color.BLACK);
         innertable.addCell(createHeaderCell("- Rifiuti Pericolosi -",3));
         innertable.addCell(createHeaderCell("- Rifiuti Non Pericolosi -",3));
         innertable.addCell(createCell("15.02.02*",0,Element.ALIGN_MIDDLE,Element.ALIGN_RIGHT,0,5,false));
         innertable.addCell(createCell(Float.toString(find(modulo.getRifiutiPericolosi(),2)).replace(".", ","),0,Element.ALIGN_MIDDLE,Element.ALIGN_LEFT,5,0,true));
         innertable.addCell(createCell("assorbenti, materiali filtranti (inclusi filtri dell'olio non specificati altrimenti, stracci e indumenti protettivi, contaminati da sostanze pericolose)",0,Element.ALIGN_MIDDLE,Element.ALIGN_LEFT,5,0,false,f));
         innertable.addCell(createCell("15.02.03",0,Element.ALIGN_MIDDLE,Element.ALIGN_RIGHT,0,5,false));
         innertable.addCell(createCell(Float.toString(find(modulo.getRifiutiNonPericolosi(),1)).replace(".", ","),0,Element.ALIGN_MIDDLE,Element.ALIGN_LEFT,5,0,true));
         innertable.addCell(createCell("assorbenti, materiali filtranti, stracci e indumenti protettivi, diversi da quelli di cui alla voce 15.02.02",0,Element.ALIGN_MIDDLE,Element.ALIGN_LEFT,5,0,false,f));
         innertable.addCell(createCell("16.03.03*",0,Element.ALIGN_MIDDLE,Element.ALIGN_RIGHT,0,5,false));
         innertable.addCell(createCell(Float.toString(find(modulo.getRifiutiPericolosi(),4)).replace(".", ","),0,Element.ALIGN_MIDDLE,Element.ALIGN_LEFT,5,0,true));
         innertable.addCell(createCell("rifiuti inorganici, contenenti sostanze pericolose",0,Element.ALIGN_MIDDLE,Element.ALIGN_LEFT,5,0,false,f));
         innertable.addCell(createCell("16.03.04",0,Element.ALIGN_MIDDLE,Element.ALIGN_RIGHT,0,5,false));
         innertable.addCell(createCell(Float.toString(find(modulo.getRifiutiNonPericolosi(),3)).replace(".", ","),0,Element.ALIGN_MIDDLE,Element.ALIGN_LEFT,5,0,true));
         innertable.addCell(createCell("rifiuti inorganici, diversi da quelli di cui alla voce 16.03.03",0,Element.ALIGN_MIDDLE,Element.ALIGN_LEFT,5,0,false,f));
         innertable.addCell(createCell("16.10.01*",0,Element.ALIGN_MIDDLE,Element.ALIGN_RIGHT,0,5,false));
         innertable.addCell(createCell(Float.toString(find(modulo.getRifiutiPericolosi(),6)).replace(".", ","),0,Element.ALIGN_MIDDLE,Element.ALIGN_LEFT,5,0,true));
         innertable.addCell(createCell("soluzioni acquose di scarto, contenenti sostanze pericolose",0,Element.ALIGN_MIDDLE,Element.ALIGN_LEFT,5,0,false,f));
         innertable.addCell(createCell("16.10.02",0,Element.ALIGN_MIDDLE,Element.ALIGN_RIGHT,0,5,false));
         innertable.addCell(createCell(Float.toString(find(modulo.getRifiutiNonPericolosi(),5)).replace(".", ","),0,Element.ALIGN_MIDDLE,Element.ALIGN_LEFT,5,0,true));
         innertable.addCell(createCell("soluzioni acquose di scarto diverse da quelli di cui alla voce 16.10.01",0,Element.ALIGN_MIDDLE,Element.ALIGN_LEFT,5,0,false,f));
         cell = new PdfPCell (innertable);
         cell.setPaddingTop(10);
         cell.setBorder(0);
         outertable.addCell(cell);
         
         innertable = new PdfPTable(4);
         float[] inner4 = { 30,20,30,20};
         innertable.setWidths(inner4);
         innertable.addCell(createHeaderCell("- Sversamento Liquidi -",4));
         innertable.addCell(createCell("Chiazza in Mq",0,Element.ALIGN_MIDDLE,Element.ALIGN_RIGHT,0,15,false));
         innertable.addCell(createCell(modulo.getChiazza()!=null?modulo.getChiazza().toString().replace(".", ","):"0,0",0,Element.ALIGN_MIDDLE,Element.ALIGN_LEFT,15,0,true));
        // innertable.addCell(createCell("",0,Element.ALIGN_MIDDLE,Element.ALIGN_RIGHT,0,15,false));
         innertable.addCell(createCell("Striscia in Ml",0,Element.ALIGN_MIDDLE,Element.ALIGN_RIGHT,0,15,false));
         innertable.addCell(createCell(modulo.getStriscia()!=null?modulo.getStriscia().toString().replace(".", ","):"0,0",0,Element.ALIGN_MIDDLE,Element.ALIGN_LEFT,15,0,true));
         //innertable.addCell(createCell("",0,Element.ALIGN_MIDDLE,Element.ALIGN_RIGHT,0,15,false));
         innertable.addCell(createCell("Dispersione detriti solidi in Mq",0,Element.ALIGN_MIDDLE,Element.ALIGN_RIGHT,0,15,false));
         innertable.addCell(createCell(modulo.getDetriti()!=null?modulo.getDetriti().toString().replace(".", ","):"0,0",0,Element.ALIGN_MIDDLE,Element.ALIGN_LEFT,15,0,true));
         //innertable.addCell(createCell("",0,Element.ALIGN_MIDDLE,Element.ALIGN_RIGHT,0,15,false));
         innertable.addCell(createCell("Liquidi (diluiti) usati in Lt",0,Element.ALIGN_MIDDLE,Element.ALIGN_RIGHT,0,15,false));
         innertable.addCell(createCell(modulo.getLiquidiUsati()!=null?modulo.getLiquidiUsati().toString().replace(".", ","):"0,0",0,Element.ALIGN_MIDDLE,Element.ALIGN_LEFT,15,0,true));
         //innertable.addCell(createCell("",0,Element.ALIGN_MIDDLE,Element.ALIGN_RIGHT,0,15,false));
         cell = new PdfPCell (innertable);
         cell.setPaddingTop(10);
         cell.setBorder(0);
         outertable.addCell(cell);
         
//         innertable = new PdfPTable(1);
//         innertable.addCell(createHeaderCell("- Note -",1));
//         cell=createCell(modulo.getNote(),100,0,Element.ALIGN_TOP,Element.ALIGN_LEFT,5,0,true,null);
//         innertable.addCell(cell);
       
         cell = new PdfPCell (innertable);
         cell.setPaddingTop(10);
         cell.setBorder(0);
         outertable.addCell(cell);
         document.add(outertable);
         document.newPage();
         outertable = new PdfPTable(1);
         innertable = new PdfPTable(6);
         float[] inner5 = { 13,5,18,18,18,28 };
         innertable.setWidths(inner5);
         innertable.addCell(createHeaderCell("- Veicoli Coinvolti -",6));
         
         if(modulo.getListaVeicoli()==null || modulo.getListaVeicoli().size()==0){
        	 
         }else{
        	 for(int i=0;i<modulo.getListaVeicoli().size();i++){
        		 Veicolo veicolo=modulo.getListaVeicoli().get(i);
		         innertable.addCell(createCell("Tipo Veicolo:",2,Element.ALIGN_MIDDLE,Element.ALIGN_LEFT,5,0,false));
		         innertable.addCell(createCell("Targa:",0,Element.ALIGN_MIDDLE,Element.ALIGN_LEFT,5,0,false));
		         innertable.addCell(createCell("Marca:",0,Element.ALIGN_MIDDLE,Element.ALIGN_LEFT,5,0,false));
		         innertable.addCell(createCell("Modello:",0,Element.ALIGN_MIDDLE,Element.ALIGN_LEFT,5,0,false));
		         innertable.addCell(createCell("Assicurazione:",0,Element.ALIGN_MIDDLE,Element.ALIGN_LEFT,5,0,false));
		         
		         innertable.addCell(createCell(veicolo.getTipoMezzo().getDescrizione(),2,Element.ALIGN_MIDDLE,Element.ALIGN_LEFT,5,0,true));
		         innertable.addCell(createCell(veicolo.getTarga(),0,Element.ALIGN_MIDDLE,Element.ALIGN_LEFT,5,0,true));
		         innertable.addCell(createCell(veicolo.getMarca(),0,Element.ALIGN_MIDDLE,Element.ALIGN_LEFT,5,0,true));
		         innertable.addCell(createCell(veicolo.getModello(),0,Element.ALIGN_MIDDLE,Element.ALIGN_LEFT,5,0,true));
		         innertable.addCell(createCell(veicolo.getAssicurazione(),0,Element.ALIGN_MIDDLE,Element.ALIGN_LEFT,5,0,true));
		         
		         
		          innertable.addCell(createCell("Veicolo in sosta:",0,Element.ALIGN_MIDDLE,Element.ALIGN_RIGHT,0,5,false));
		         innertable.addCell(createCell(veicolo.isVeicoloInSosta()!=null && veicolo.isVeicoloInSosta()?"SI":"NO",0,Element.ALIGN_MIDDLE,Element.ALIGN_LEFT,5,0,true));
		         innertable.addCell(createCell("",4,Element.ALIGN_MIDDLE,Element.ALIGN_LEFT,0,0,false));
		         
		        
		         if(i!=modulo.getListaVeicoli().size()-1){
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

	
	private float find(List<Rifiuto> coll, Integer id) {
		   float result=0.0f;
		    for (int i=0;i<coll.size();i++) {
		    	Rifiuto obj=coll.get(i);
		         if (obj.getId() !=null && id!=null && obj.getId().equals(id)){
		        	 result=obj.getQuantita();
		        	 break;
		         }
		            
		    }
		    return result;
		}
	
}
