package com.org.sappPT.utils.stampe;

import harmony.java.awt.Color;

import java.io.BufferedReader;
import java.io.ByteArrayOutputStream;
import java.io.File;
import java.io.FileInputStream;
import java.io.FileNotFoundException;
import java.io.FileOutputStream;
import java.io.IOException;
import java.io.InputStream;
import java.io.InputStreamReader;
import java.io.Reader;
import java.text.SimpleDateFormat;
import java.util.Date;


import android.content.Context;
import android.os.Environment;

import com.lowagie.text.Document;
import com.lowagie.text.DocumentException;
import com.lowagie.text.Element;
import com.lowagie.text.ExceptionConverter;
import com.lowagie.text.Font;
import com.lowagie.text.FontFactory;
import com.lowagie.text.Image;
import com.lowagie.text.PageSize;
import com.lowagie.text.Paragraph;
import com.lowagie.text.Rectangle;
import com.lowagie.text.pdf.PdfPCell;
import com.lowagie.text.pdf.PdfPTable;
import com.lowagie.text.pdf.PdfPageEventHelper;
import com.lowagie.text.pdf.PdfWriter;
import com.org.sappPT.R;

public abstract class StampaBase extends PdfPageEventHelper  {
	String protocollo;
	String tipoModulo;
	String titolo;
	Context context;
	protected Document document;
	public StampaBase(Context context,String numeroProtocollo,String tipoModulo,String titolo){
		this.protocollo=numeroProtocollo;
		this.tipoModulo=tipoModulo;
		this.titolo=titolo;
		this.context=context;
	}
	
	public void stampaDocument(){
		document = new Document(PageSize.A4, 10, 10, 40, 40);
		 try {
			 File dir=new File(Environment.getExternalStorageDirectory().getPath()+ "/SAppModulistica/"+tipoModulo+"/"+protocollo+"/");
			 if(!dir.exists()) dir.mkdirs();
             // step 2:
             PdfWriter writer = PdfWriter.getInstance(document, new FileOutputStream(dir.getAbsolutePath()+"/StampaModulo.pdf"));
             writer.setPageEvent(this);
             document.open();
             bindStampa();
		 } catch (DocumentException de) {
             System.err.println(de.getMessage());
     } catch (IOException ioe) {
             System.err.println(ioe.getMessage());
     }

     document.close();
	}
	
	
	protected abstract void bindStampa() throws DocumentException;
	
	
	protected PdfPCell createCell(String txt,int colSpan,int vAlignment,int hAlignment,int ml,int mr,boolean valore){
         return createCell(txt,0,colSpan,vAlignment,hAlignment,ml,mr,valore,null);
     	
     }
     
	 protected PdfPCell createCell(String txt,int colSpan,int vAlignment,int hAlignment,int ml,int mr,boolean valore,Font f){
         return createCell(txt,0,colSpan,vAlignment,hAlignment,ml,mr,valore,f);
     }
     
     
     
     protected PdfPCell createCell(String txt,int height,int colSpan,int vAlignment,int hAlignment,int ml,int mr,boolean valore,Font f){
     	
     	Font font =f!=null?f:FontFactory.getFont(FontFactory.HELVETICA, valore?8:7, valore?Font.ITALIC:Font.BOLD, Color.BLACK);
     	Paragraph p=new Paragraph(txt,font);
     	PdfPCell cell = null;
     	if(valore){
     		PdfPTable t=new PdfPTable(1);
     		PdfPCell cell1= new PdfPCell(p);
     		cell1.setPaddingTop(3);
     		cell1.setVerticalAlignment(vAlignment);
             cell1.setPaddingBottom(3);
             if(height>0)
             cell1.setFixedHeight(height);
     		t.addCell(cell1);
     		cell = new PdfPCell (t);
     	}else
     		cell = new PdfPCell (p);
     	if(colSpan>0) cell.setColspan(colSpan);
     	cell.setPaddingTop(5);
         cell.setPaddingBottom(5);
         if(height>0)
             cell.setFixedHeight(height);
         if(ml>0) cell.setPaddingLeft(ml);
         if(mr>0) cell.setPaddingRight(mr);
         cell.setVerticalAlignment(vAlignment);
         cell.setHorizontalAlignment(hAlignment);
         cell.setBorder(0);
         return cell;
     	
     }
	
	
     protected  PdfPCell createHeaderCell(String txt,int colSpan){
     	Font font = FontFactory.getFont(FontFactory.HELVETICA, 14, Font.BOLD, Color.BLACK);
         Paragraph p=new Paragraph(txt,font);
     	PdfPCell cell = new PdfPCell (p);
     	cell.setColspan(colSpan);
     	cell.setPaddingLeft(20);
     	Color c=new Color(243,243,243);
     	cell.setBackgroundColor(c);
     	cell.setPaddingTop(10);
         cell.setPaddingBottom(10);
         cell.setVerticalAlignment(Element.ALIGN_MIDDLE);
         c=new Color(117,117,117);
     	cell.setBorderColor(c);
         return cell;
     	
     }
     
	
	
	
	 @Override
     public void onEndPage(PdfWriter writer, Document document) {
		 try {
             Rectangle page = document.getPageSize();
             PdfPTable head = new PdfPTable(3);
             head.getDefaultCell().setHorizontalAlignment(Element.ALIGN_CENTER);
             head.getDefaultCell().setVerticalAlignment(Element.ALIGN_MIDDLE);
             head.getDefaultCell().setBorder(0);
             float[] outer = { 15, 70,15 };
             head.setWidths(outer);
             try{
	             InputStream ins = context.getResources().openRawResource(R.raw.logo150);
	             ByteArrayOutputStream outputStream=new ByteArrayOutputStream();
	             int size = 0;
	             byte[] buffer = new byte[1024];
	             while((size=ins.read(buffer,0,1024))>=0){
	               outputStream.write(buffer,0,size);
	             }
	             ins.close();
	             buffer=outputStream.toByteArray();
	             outputStream.close();
	             Image jpg = Image.getInstance(buffer);
	             head.addCell(jpg);
             }catch (Exception e) {
			}
             Font font = FontFactory.getFont(FontFactory.HELVETICA, 24, Font.BOLD, Color.BLACK);
             Paragraph p = new Paragraph(this.titolo, font);
             p.setAlignment(Element.ALIGN_CENTER);
             head.addCell(p);
             font = FontFactory.getFont(FontFactory.HELVETICA, 14, Font.ITALIC, Color.BLACK);
             p = new Paragraph("Protocollo N° "+this.protocollo, font);
             head.addCell(p);
             head.setTotalWidth(page.getWidth() - document.leftMargin() - document.rightMargin());
             head.writeSelectedRows(0, -1, document.leftMargin(), page.getHeight() - document.topMargin()
                             + head.getTotalHeight(), writer.getDirectContent());
             
            font = FontFactory.getFont(FontFactory.HELVETICA, 8, Font.ITALIC, Color.BLACK);
           
             PdfPTable foot = new PdfPTable(1);
             SimpleDateFormat sdf=new SimpleDateFormat("dd/MM/yyyy HH:mm:ss");
             p = new Paragraph("Stampato il "+sdf.format(new Date()), font);
             foot.addCell(p);
           
             foot.setTotalWidth(page.getWidth() - document.leftMargin() - document.rightMargin());
             foot.writeSelectedRows(0, -1, document.leftMargin(), document.bottomMargin(), writer.getDirectContent());
     } catch (Exception e) {
             throw new ExceptionConverter(e);
     }
     super.onEndPage(writer, document);
     }
	
	 
	 public byte[] getFoto(String name){
 		File dir=new File("D:\\");
 		File fl=new File(dir,name);
 		byte fileContent[]=null;
 		FileInputStream fin=null;
 		try {
 			fin = new FileInputStream(fl);
 			fileContent = new byte[(int)fl.length()];
 			fin.read(fileContent);
 		} catch (FileNotFoundException e) {
 			e.printStackTrace();
 		}
 		catch (IOException e) {
 			// TODO Auto-generated catch block
 			e.printStackTrace();
 		}finally{
 			if(fin!=null)try{fin.close();} catch (IOException e) {
 				System.out.println("Errore nella chiusura del fileinput " + e.getMessage());
 			}
 		}
 		return fileContent;
 	}
}
