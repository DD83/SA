package com.org.sappPT.list.adapter;

import java.util.ArrayList;
import java.util.Collections;
import java.util.List;

import com.org.sappPT.R;
import com.org.sappPT.entities.anagrafica.VeicoloTrasparenza;
import com.org.sappPT.eventlistner.OnSelectedItemEventListner;


import android.content.Context;
import android.view.LayoutInflater;
import android.view.View;
import android.view.View.OnClickListener;
import android.view.View.OnLongClickListener;
import android.view.ViewGroup;
import android.widget.ArrayAdapter;

import android.widget.CheckBox;
import android.widget.CompoundButton;
import android.widget.CompoundButton.OnCheckedChangeListener;

import android.widget.LinearLayout;

import android.widget.TextView;

public class VeicoliArrayAdapter extends ArrayAdapter<VeicoloTrasparenza> implements OnClickListener {
    int resource;
    String response;
    Context context;
    Integer index = -1;
    List<VeicoloTrasparenza> lista;
    List<Integer> selected;
    //Initialize adapter
    private OnSelectedItemEventListner onSelectedItemEventListner;


    public void setOnSelectedItemEventListner(OnSelectedItemEventListner onSelectedItemEventListner) {
        this.onSelectedItemEventListner = onSelectedItemEventListner;
    }

    public VeicoliArrayAdapter(Context context, int resource) {
        super(context, resource);
        this.resource = resource;
        lista = new ArrayList<VeicoloTrasparenza>();
        selected = new ArrayList<Integer>();
    }

    public VeicoliArrayAdapter(Context context, int resource, List<VeicoloTrasparenza> items) {
        super(context, resource, items == null ? new ArrayList<VeicoloTrasparenza>() : items);
        this.resource = resource;
        lista = items == null ? new ArrayList<VeicoloTrasparenza>() : items;
        selected = new ArrayList<Integer>();
    }

    @Override
    public View getView(int position, View convertView, ViewGroup parent) {
        LinearLayout alertView;
        //Get the current alert object
        VeicoloTrasparenza al = getItem(position);

        //Inflate the view
        if (convertView == null) {
            alertView = new LinearLayout(getContext());
            String inflater = Context.LAYOUT_INFLATER_SERVICE;
            LayoutInflater vi;
            vi = (LayoutInflater) getContext().getSystemService(inflater);
            vi.inflate(resource, alertView, true);
        } else {
            alertView = (LinearLayout) convertView;
        }
        //Get the text boxes from the listitem.xml file
        TextView txtTarga = (TextView) alertView.findViewById(R.id.targa);
        TextView tipoVeicolo = (TextView) alertView.findViewById(R.id.tipoVeicolo);
        TextView assicurazione = (TextView) alertView.findViewById(R.id.assicurazione);
        TextView marca = (TextView) alertView.findViewById(R.id.marca);
        TextView modello = (TextView) alertView.findViewById(R.id.modello);
        TextView NumeroElementiDann = (TextView) alertView.findViewById(R.id.NumeroElementiDann);
        CheckBox chk_sel = (CheckBox) alertView.findViewById(R.id.chk_sel);
        chk_sel.setOnCheckedChangeListener(new OnCheckedChangeHandler());

        txtTarga.setOnClickListener(this);
        tipoVeicolo.setOnClickListener(this);
        assicurazione.setOnClickListener(this);
        marca.setOnClickListener(this);
        modello.setOnClickListener(this);
        NumeroElementiDann.setOnClickListener(this);

        txtTarga.setTag(position);
        tipoVeicolo.setTag(position);
        assicurazione.setTag(position);
        marca.setTag(position);
        modello.setTag(position);
        NumeroElementiDann.setTag(position);
        chk_sel.setTag(position);
        chk_sel.setChecked(false);

        if (al.getVeicolo() != null && al.getVeicolo().getTarga() != null)
            txtTarga.setText(al.getVeicolo().getTarga());
        else
            txtTarga.setText("--");
        if (al.getVeicolo() != null && al.getVeicolo().getTipoMezzo() != null
                && al.getVeicolo().getTipoMezzo().getId() != null)
            tipoVeicolo.setText(al.getVeicolo().getTipoMezzo().getDescrizione());
        else
            tipoVeicolo.setText("--");
        if (al.getVeicolo() != null && al.getVeicolo().getAssicurazione() != null
                && al.getVeicolo().getIDAssicurazione() != null)
            assicurazione.setText(al.getVeicolo().getAssicurazione());
        else
            assicurazione.setText("--");
        if (al.getVeicolo() != null && al.getVeicolo().getMarca() != null)
            marca.setText(al.getVeicolo().getMarca());
        else
            marca.setText("--");
        if (al.getVeicolo() != null && al.getVeicolo().getModello() != null)
            modello.setText(al.getVeicolo().getModello());
        else
            modello.setText("--");
        if (al.getListaElementiDanneggiati() != null)
            NumeroElementiDann.setText(al.getListaElementiDanneggiati().size() + "");
        else
            NumeroElementiDann.setText("0");
        return alertView;
    }

    @Override
    public void add(VeicoloTrasparenza object) {
        super.add(object);
        lista.add(object);
    }

    public class OnCheckedChangeHandler implements OnCheckedChangeListener {

        @Override
        public void onCheckedChanged(CompoundButton buttonView,
                                     boolean isChecked) {
            if (isChecked)
                selected.add((Integer) buttonView.getTag());
            else
                selected.remove((Integer) buttonView.getTag());
        }
    }

    public void removeSelected() {
        List<VeicoloTrasparenza> lista1 = new ArrayList<VeicoloTrasparenza>();
        lista1.addAll(lista);
        for (int i = 0; i < selected.size(); i++) {
            this.remove(lista1.get(selected.get(i)));
        }
        lista1 = null;
        try {
            notifyDataSetChanged();
        } catch (Exception e) {
        }
    }

    @Override
    public void onClick(View v) {
        if (v.getId() != R.id.btn_del_trasp) {
            Integer idIndex = (Integer) v.getTag();
            if (onSelectedItemEventListner != null)
                onSelectedItemEventListner.onSelect(this, idIndex.intValue());
        }
    }
}