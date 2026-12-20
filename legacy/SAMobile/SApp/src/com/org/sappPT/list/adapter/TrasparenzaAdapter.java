package com.org.sappPT.list.adapter;

import java.util.List;

import com.org.sappPT.R;
import com.org.sappPT.activity.moduli.ModuloTrasparenzaActivity;
import com.org.sappPT.entities.moduli.ModuloTrasparenza;
import com.org.sappPT.eventlistner.OnDeleteRowEventListner;
import com.org.sappPT.eventlistner.OnSelectedItemEventListner;

import android.content.Context;
import android.content.Intent;
import android.os.Bundle;
import android.view.LayoutInflater;
import android.view.View;
import android.view.ViewGroup;
import android.widget.AdapterView;
import android.widget.ArrayAdapter;
import android.widget.Button;
import android.widget.LinearLayout;
import android.widget.ListView;
import android.widget.TextView;
import android.widget.AdapterView.OnItemClickListener;

public class TrasparenzaAdapter extends ArrayAdapter<ModuloTrasparenza> implements View.OnClickListener {
    int resource;
    String response;
    Context context;
    TrasparenzaAdapter ada;

    //Initialize adapter
    public TrasparenzaAdapter(Context context, int resource, List<ModuloTrasparenza> items) {
        super(context, resource, items);
        this.resource = resource;
        ada = this;
    }


    private OnDeleteRowEventListner onDeleteRowEventListner;


    public void setOnDeleteRowEventListner(OnDeleteRowEventListner onDeleteRowEventListner) {
        this.onDeleteRowEventListner = onDeleteRowEventListner;
    }


    private OnSelectedItemEventListner onSelectedItemEventListner;


    public void setOnSelectedItemEventListner(OnSelectedItemEventListner onSelectedItemEventListner) {
        this.onSelectedItemEventListner = onSelectedItemEventListner;
    }

    @Override
    public View getView(int position, View convertView, ViewGroup parent) {
        LinearLayout alertView;
        //Get the current alert object
        ModuloTrasparenza al = getItem(position);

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
        TextView txtCodice = (TextView) alertView.findViewById(R.id.txtCodice);
        TextView txtIndirizzo = (TextView) alertView.findViewById(R.id.txtIndirizzo);
        txtCodice.setOnClickListener(this);
        txtIndirizzo.setOnClickListener(this);
        txtCodice.setTag(position);
        txtIndirizzo.setTag(position);
        //Assign the appropriate data from our alert object above
        txtCodice.setText(al.getProtocollo());
        String indirizzo = al.getIndirizzoIncidente() + ", " + al.getComuneIncidente() + " (" + al.getProvinciaIncidente() + ")";
        txtIndirizzo.setText(indirizzo);
        Button btn_del_ele = (Button) alertView.findViewById(R.id.btn_del_trasp);
        if (btn_del_ele != null) {
            btn_del_ele.setTag(position);

            btn_del_ele.setOnClickListener(
                    new Button.OnClickListener() {
                        @Override
                        public void onClick(View v) {

                            Integer index = (Integer) v.getTag();
                            if (onDeleteRowEventListner != null)
                                onDeleteRowEventListner.onDelete(ada, index.intValue());
                            remove(getItem(index.intValue()));


                        }
                    }
            );
        }

        return alertView;
    }


    public void onItemClick(AdapterView<?> arg0, View arg1, int position, long id) {


    }

    @Override
    public void onClick(View v) {
        Integer idIndex = (Integer) v.getTag();
        LinearLayout alertView = (LinearLayout) v.getParent();
        alertView.setBackgroundResource(R.color.sa_gray);
        if (onSelectedItemEventListner != null)
            onSelectedItemEventListner.onSelect(this, idIndex.intValue());

    }

}