package com.org.sappPT.list.item;

import android.content.Intent;
import android.graphics.Bitmap;

public class TextIconItem {
	public TextIconItem(String label, Bitmap img,Intent activity){
		this.descrizione=label;
		this.icon=img;
		this.intent=activity;
	}
	public String descrizione;
	public String getDescrizione() {
		return descrizione;
	}
	public void setDescrizione(String descrizione) {
		this.descrizione = descrizione;
	}
	public Bitmap getIcon() {
		return icon;
	}
	public void setIcon(Bitmap icon) {
		this.icon = icon;
	}
	public Bitmap icon;
	
	public Intent intent;
	public Intent getIntent() {
		return intent;
	}
	public void setIntent(Intent intent) {
		this.intent = intent;
	}
}
