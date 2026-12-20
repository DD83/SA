package com.org.sappPT.list.adapter;

import com.org.sappPT.R;
import com.org.sappPT.entities.anagrafica.BaseAnagrafica;
import com.org.sappPT.entities.anagrafica.ScaricoSegnaletica;
import com.org.sappPT.eventlistner.OnDeleteRowEventListner;
import com.org.sappPT.eventlistner.OnSelectedItemEventListner;

import android.content.Context;
import android.view.LayoutInflater;
import android.view.View;
import android.view.ViewGroup;
import android.widget.AdapterView;
import android.widget.ArrayAdapter;
import android.widget.LinearLayout;
import android.widget.Spinner;
import android.widget.TextView;

import java.util.ArrayList;
import java.util.List;

public class SegnaleticaAdapter extends ArrayAdapter implements View.OnClickListener {
    int resource;
    String response;
    Context context;
    SegnaleticaAdapter ada;
    Integer index;
    private LayoutInflater layoutInflater;
    List<? extends ScaricoSegnaletica> lista;
    Spinner dropdown;

    //Initialize adapter
    public SegnaleticaAdapter(Context context, int resource, List<? extends ScaricoSegnaletica> items) {
        super(context, resource, items == null ? new ArrayList<ScaricoSegnaletica>() : items);
        this.resource = resource;
        ada = this;
        this.context = context;
        lista = items == null ? new ArrayList<ScaricoSegnaletica>() : items;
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

        LinearLayout lyt;

        //Get the current alert object
        ScaricoSegnaletica segn = (ScaricoSegnaletica) getItem(position);

        if (convertView == null) {
            lyt = new LinearLayout(getContext());
            String inflater = Context.LAYOUT_INFLATER_SERVICE;
            layoutInflater = (LayoutInflater) getContext().getSystemService(inflater);
            layoutInflater.inflate(resource, lyt, true);
        } else {
            lyt = (LinearLayout) convertView;
        }

        final TextView tv_id = (TextView) lyt.findViewById(R.id.tv_idHiddenSegn);
        final TextView tv = (TextView) lyt.findViewById(R.id.tv_segnaletica);

        dropdown = (Spinner) lyt.findViewById(R.id.sp_segnaletica);
        String[] items = new String[]{"0", "1", "2", "3", "4", "5"};
        ArrayAdapter<String> adapter = new ArrayAdapter<String>(context, android.R.layout.simple_spinner_item, items);
        adapter.setDropDownViewResource(android.R.layout.simple_spinner_dropdown_item);
        dropdown.setAdapter(adapter);
        dropdown.setOnItemSelectedListener(new AdapterView.OnItemSelectedListener() {
            @Override
            public void onItemSelected(AdapterView<?> parent, View view, int position, long id) {
                for (int i = 0; i <= lista.size(); i++) {
                    //pippo da sistemare
                    if (i == Integer.parseInt(tv_id.getText().toString()))
                        lista.get(i-1).setNumero(position);
                }
            }
            @Override
            public void onNothingSelected(AdapterView<?> parent) {
                // TODO Auto-generated method stub
            }
        });

        tv.setText(segn.getDescrizione());
        tv_id.setText(segn.getIDSegnaletica().toString());
        dropdown.setSelection(Integer.parseInt(segn.getNumero().toString()));
        tv_id.setVisibility(View.GONE);

        return lyt;
    }

    public void onItemClick(AdapterView<?> arg0, View arg1, int position, long id) {
    }

    @Override
    public void onClick(View v) {
    }
}