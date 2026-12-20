package com.org.sappPT.list.adapter;

import java.util.ArrayList;
import java.util.Collection;
import java.util.List;


import com.org.sappPT.R;
import com.org.sappPT.entities.anagrafica.BaseAnagrafica;

import android.app.Activity;
import android.app.Dialog;
import android.content.Context;
import android.view.LayoutInflater;
import android.view.View;
import android.view.ViewGroup;
import android.widget.ArrayAdapter;
import android.widget.BaseAdapter;
import android.widget.Filter;
import android.widget.Filterable;
import android.widget.LinearLayout;
import android.widget.SpinnerAdapter;
import android.widget.TextView;



public class SimpleAutoCompleterAdapter extends ArrayAdapter {
    private final String MY_DEBUG_TAG = "SimpleAutoCompleterAdapter";
    private ArrayList<? extends BaseAnagrafica> items;
    private ArrayList<? extends BaseAnagrafica> itemsAll;
    private ArrayList<BaseAnagrafica> suggestions;
    private int viewResourceId;

    public SimpleAutoCompleterAdapter(Context context, int viewResourceId, ArrayList<? extends BaseAnagrafica> items) {
        super(context, viewResourceId, items);
        this.items = items;
        this.itemsAll = (ArrayList<? extends BaseAnagrafica>) items.clone();
        this.suggestions = new ArrayList<BaseAnagrafica>();
        this.viewResourceId = viewResourceId;
    }

    public View getView(int position, View convertView, ViewGroup parent) {
        View v = convertView;
        if (v == null) {
            LayoutInflater vi = (LayoutInflater) getContext().getSystemService(Context.LAYOUT_INFLATER_SERVICE);
            v = vi.inflate(viewResourceId, null);
        }
        
        BaseAnagrafica currentEntry = items.get(position);
        final TextView txtDesc = (TextView) v
				.findViewById(R.id.txtDesc);
	    		final TextView txtId = (TextView) v
	    				.findViewById(R.id.txtId);
				
		if(currentEntry.getDescrizione()!=null)
		txtDesc.setText(currentEntry.getDescrizione());
		if(currentEntry.getId()!=null)
		txtId.setText(currentEntry.getId().toString());
        return v;
    }

    @Override
    public Filter getFilter() {
        return nameFilter;
    }

    Filter nameFilter = new Filter() {
        public String convertResultToString(Object resultValue) {
            String str = ((BaseAnagrafica)(resultValue)).getDescrizione(); 
            return str;
        }
        @Override
        protected FilterResults performFiltering(CharSequence constraint) {
            if(constraint != null) {
                suggestions.clear();
                for (BaseAnagrafica customer : itemsAll) {
                    if(customer.getDescrizione().toLowerCase().startsWith(constraint.toString().toLowerCase())){
                        suggestions.add(customer);
                    }
                }
                FilterResults filterResults = new FilterResults();
                filterResults.values = suggestions;
                filterResults.count = suggestions.size();
                return filterResults;
            } else {
                return new FilterResults();
            }
        }
        @Override
        protected void publishResults(CharSequence constraint, FilterResults results) {
            ArrayList<BaseAnagrafica> filteredList = (ArrayList<BaseAnagrafica>) results.values;
            if(results != null && results.count > 0) {
                clear();
                for (BaseAnagrafica c : filteredList) {
                    add(c);
                }
                notifyDataSetChanged();
            }
        }
    };

}





