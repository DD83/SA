package com.org.sappPT.activity.moduli;

import android.app.Dialog;
import android.content.Context;
import android.view.View;
import android.widget.Button;
import android.widget.ListView;

import com.org.sappPT.R;
import com.org.sappPT.entities.anagrafica.Veicolo;
import com.org.sappPT.eventlistner.OnCloseEventListner;
import com.org.sappPT.list.adapter.DinamicaSinistroAdapter;

public class VeicoloDinamicaSinistroDialog extends Dialog {

    private Veicolo veicolo;
    VeicoloDinamicaSinistroDialog d;

    Button btAddDS;
    private ListView lv1;

    private OnCloseEventListner onCloseEventListner;

    public void setOnCloseEventListner(OnCloseEventListner onCloseEventListner) {
        this.onCloseEventListner = onCloseEventListner;
    }

    public void onPostCreated() {
        d = this;
        btAddDS = (Button) findViewById(R.id.btn_salvaDinamica);
        lv1 = ((ListView) findViewById(R.id.listaDinamica));
    }

    public VeicoloDinamicaSinistroDialog(final Context context, Veicolo veicolo) {
        super(context);
        this.veicolo = veicolo;
        createDialog();
    }

    public VeicoloDinamicaSinistroDialog(final Context context) {
        super(context);
        this.veicolo = new Veicolo();
        createDialog();
    }

    private void createDialog() {
        setTitle("Edit Veicolo");
        setContentView(R.layout.veicolo_dinamica_sinistro_dialog);
        onPostCreated();

        try {
            DinamicaSinistroAdapter adapter1 = new DinamicaSinistroAdapter(this.getContext(), R.layout.dinamica_sinistro_row, veicolo.getDsVeicoliList());
            lv1.setAdapter(adapter1);
        } catch (Exception e) {
            e.printStackTrace();
        } finally {
        }


        btAddDS.setOnClickListener(new ButtonClickHandler());
        bind();
    }

    public class ButtonClickHandler implements View.OnClickListener {
        public void onClick(View view) {
            switch (view.getId()) {
                case R.id.btn_salvaDinamica:
                    save();
                    if (onCloseEventListner != null) onCloseEventListner.onClose(d);
                    break;
            }
        }
    }

    public void bind() {
    }

    public Veicolo save() {
        this.dismiss();
        return veicolo;
    }
}