package com.org.sappPT.list.adapter;

import java.util.List;


import com.org.sappPT.R;
import com.org.sappPT.entities.anagrafica.BaseAnagrafica;

import android.content.Context;
import android.view.LayoutInflater;
import android.view.View;
import android.view.ViewGroup;
import android.widget.BaseAdapter;
import android.widget.SpinnerAdapter;
import android.widget.TextView;

public class SimpleSpinnerAdapter extends BaseAdapter implements SpinnerAdapter {

    private final Context context;
    List<? extends BaseAnagrafica> mItems;

    //Initialize adapter
    public SimpleSpinnerAdapter(List<? extends BaseAnagrafica> items, Context context) {
        super();
        this.context = context;
        this.mItems = items;

    }

    public int getCount() {
        return mItems.size();
    }

    public BaseAnagrafica getItem(int position) {
        return mItems.get(position);
    }

    public long getItemId(int position) {
        return mItems.get(position).getId();
    }

    public View getView(int position, View convertView, ViewGroup parent) {
        final LayoutInflater inflater = LayoutInflater.from(context);
        final View spinnerEntry = inflater.inflate(
                R.layout.spinner_row, null);
        final TextView txtDesc = (TextView) spinnerEntry
                .findViewById(R.id.txtDesc);
        final TextView txtId = (TextView) spinnerEntry
                .findViewById(R.id.txtId);

        final BaseAnagrafica currentEntry = mItems.get(position);
        if (currentEntry.getDescrizione() != null)
            txtDesc.setText(currentEntry.getDescrizione());
        if (currentEntry.getId() != null)
            txtId.setText(currentEntry.getId().toString());
        return spinnerEntry;
    }


}
