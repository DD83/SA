package com.org.sappPT.list.item;

import android.content.Intent;

public class NotificaItem {
    public NotificaItem(String protocollo, String descrizione, String tipo, Integer id, Intent activity) {
        this.descrizione = descrizione;
        this.protocollo = protocollo;
        this.intent = activity;
        this.tipo = tipo;
        this.id = id;
    }

    public String descrizione;

    public String getDescrizione() {
        return descrizione;
    }

    public void setDescrizione(String descrizione) {
        this.descrizione = descrizione;
    }

    public String getProtocollo() {
        return protocollo;
    }

    public void setProtocollo(String protocollo) {
        this.protocollo = protocollo;
    }

    public String protocollo;

    public Intent intent;

    public Intent getIntent() {
        return intent;
    }

    public void setIntent(Intent intent) {
        this.intent = intent;
    }

    public String tipo;

    public String getTipo() {
        return tipo;
    }

    public void setTipo(String tipo) {
        this.tipo = tipo;
    }

    public Integer getId() {
        return id;
    }

    public void setId(Integer id) {
        this.id = id;
    }

    public Integer id;
}
