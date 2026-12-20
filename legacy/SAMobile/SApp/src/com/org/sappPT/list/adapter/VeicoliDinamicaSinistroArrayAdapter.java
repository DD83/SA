package com.org.sappPT.list.adapter;

import android.content.Context;
import android.view.LayoutInflater;
import android.view.View;
import android.view.View.OnClickListener;
import android.view.ViewGroup;
import android.widget.ArrayAdapter;
import android.widget.CompoundButton;
import android.widget.CompoundButton.OnCheckedChangeListener;
import android.widget.LinearLayout;
import android.widget.TextView;

import com.org.sappPT.R;
import com.org.sappPT.entities.anagrafica.Veicolo;
import com.org.sappPT.eventlistner.OnDeleteRowEventListner;
import com.org.sappPT.eventlistner.OnSelectedItemEventListner;

import java.util.ArrayList;
import java.util.List;

public class VeicoliDinamicaSinistroArrayAdapter extends ArrayAdapter<Veicolo> implements OnClickListener {
    int resource;
    String response;
    Context context;
    Integer index = -1;
    List<Veicolo> lista;
    List<Integer> selected;
    //Initialize adapter
    private OnSelectedItemEventListner onSelectedItemEventListner;

    private OnDeleteRowEventListner onDeleteRowEventListner;

    public void setOnDeleteRowEventListner(OnDeleteRowEventListner onDeleteRowEventListner) {
        this.onDeleteRowEventListner = onDeleteRowEventListner;
    }

    public void setOnSelectedItemEventListner(OnSelectedItemEventListner onSelectedItemEventListner) {
        this.onSelectedItemEventListner = onSelectedItemEventListner;
    }

    public VeicoliDinamicaSinistroArrayAdapter(Context context, int resource) {
        super(context, resource);
        this.resource = resource;
        lista = new ArrayList<Veicolo>();
        selected = new ArrayList<Integer>();
    }

    public VeicoliDinamicaSinistroArrayAdapter(Context context, int resource, List<Veicolo> items) {
        super(context, resource, items == null ? new ArrayList<Veicolo>() : items);
        this.resource = resource;
        lista = items == null ? new ArrayList<Veicolo>() : items;
        selected = new ArrayList<Integer>();
    }

    @Override
    public View getView(int position, View convertView, ViewGroup parent) {
        LinearLayout alertView;
        //Get the current alert object
        Veicolo al = getItem(position);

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
        TextView marca = (TextView) alertView.findViewById(R.id.marca);
        TextView modello = (TextView) alertView.findViewById(R.id.modello);

        txtTarga.setOnClickListener(this);
        marca.setOnClickListener(this);
        modello.setOnClickListener(this);

        txtTarga.setTag(position);
        marca.setTag(position);
        modello.setTag(position);

        if (al.getTarga() != null)
            txtTarga.setText(al.getTarga());
        else
            txtTarga.setText("--");

        if (al.getMarca() != null)
            marca.setText(al.getMarca());
        else
            marca.setText("--");
        if (al.getModello() != null)
            modello.setText(al.getModello());
        else
            modello.setText("--");

        return alertView;
    }

    @Override
    public void add(Veicolo object) {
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
        List<Veicolo> lista1 = new ArrayList<Veicolo>();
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