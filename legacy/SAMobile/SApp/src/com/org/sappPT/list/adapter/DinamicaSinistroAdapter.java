package com.org.sappPT.list.adapter;

import android.content.Context;
import android.view.LayoutInflater;
import android.view.View;
import android.view.View.OnClickListener;
import android.view.ViewGroup;
import android.widget.ArrayAdapter;
import android.widget.CheckBox;
import android.widget.CompoundButton;
import android.widget.CompoundButton.OnCheckedChangeListener;
import android.widget.LinearLayout;

import com.org.sappPT.R;
import com.org.sappPT.entities.anagrafica.DSVeicoli;
import com.org.sappPT.eventlistner.OnSelectedItemEventListner;

import java.util.ArrayList;
import java.util.List;

public class DinamicaSinistroAdapter extends ArrayAdapter implements OnClickListener {
    int resource;
    String response;
    Context context;
    Integer index = -1;
    List<DSVeicoli> lista;
    //List<Integer> selected;
    //Initialize adapter
    private OnSelectedItemEventListner onSelectedItemEventListner;

    public void setOnSelectedItemEventListner(OnSelectedItemEventListner onSelectedItemEventListner) {
        this.onSelectedItemEventListner = onSelectedItemEventListner;
    }

    public DinamicaSinistroAdapter(Context context, int resource) {
        super(context, resource);
        this.resource = resource;
        lista = new ArrayList<DSVeicoli>();
        //selected = new ArrayList<Integer>();
    }

    public DinamicaSinistroAdapter(Context context, int resource, List<DSVeicoli> items) {
        super(context, resource, items == null ? new ArrayList<DSVeicoli>() : items);
        this.resource = resource;
        lista = items == null ? new ArrayList<DSVeicoli>() : items;
        //selected = new ArrayList<Integer>();
    }

    @Override
    public View getView(int position, View convertView, ViewGroup parent) {
        LinearLayout alertView;
        //Get the current alert object
        DSVeicoli dinamica = (DSVeicoli) getItem(position);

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
        CheckBox chkDescrizione = (CheckBox) alertView.findViewById(R.id.chk_Descrizione);
        chkDescrizione.setText(dinamica.getDescrizione());
        chkDescrizione.setChecked(dinamica.getIsCheck());
        chkDescrizione.setOnCheckedChangeListener(new OnCheckedChangeHandler());
        chkDescrizione.setTag(position);

        //TextView idDS = (TextView) alertView.findViewById(R.id.idHiddenDS);
        //idDS.setText(dinamica.getId().toString());
        //idDS.setVisibility(View.GONE);
        //idDS.setOnClickListener(this);
        //idDS.setTag(position);

        return alertView;
    }

    public class OnCheckedChangeHandler implements OnCheckedChangeListener {

        @Override
        public void onCheckedChanged(CompoundButton buttonView, boolean isChecked) {

            for (int i = 0; i < lista.size(); i++) {
                if(lista.get(i).getDescrizione() == buttonView.getText())
                {
                    lista.get(i).setIsCheck(isChecked);
                }
            }
        }
    }

    //public void removeSelected() {
    //    List<DSVeicoli> lista1 = new ArrayList<DSVeicoli>();
    //    lista1.addAll(lista);
    //    for (int i = 0; i < selected.size(); i++) {
    //        this.remove(lista1.get(selected.get(i)));
    //    }
    //    lista1 = null;
    //    try {
    //        notifyDataSetChanged();
    //    } catch (Exception e) {
    //    }
    //}

    @Override
    public void onClick(View v) {
    }
}