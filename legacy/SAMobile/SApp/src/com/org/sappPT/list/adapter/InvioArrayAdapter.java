package com.org.sappPT.list.adapter;

import android.content.Context;
import android.view.LayoutInflater;
import android.view.View;
import android.view.ViewGroup;
import android.widget.ArrayAdapter;
import android.widget.ImageView;
import android.widget.LinearLayout;
import android.widget.TextView;

import com.org.sappPT.R;
import com.org.sappPT.entities.anagrafica.Task;

import java.text.SimpleDateFormat;
import java.util.List;

public class InvioArrayAdapter extends ArrayAdapter<Task> {
    int resource;
    String response;
    Context context;
    //Initialize adapter

    public InvioArrayAdapter(Context context, int resource) {
        super(context, resource);
        this.resource = resource;
    }

    public InvioArrayAdapter(Context context, int resource, List<Task> items) {
        super(context, resource, items);
        this.resource = resource;
    }

    @Override
    public View getView(int position, View convertView, ViewGroup parent) {
        LinearLayout alertView;
        //Get the current alert object
        Task al = getItem(position);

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
        TextView txtDescrizione = (TextView) alertView.findViewById(R.id.txtDescrizione);
        TextView txtProtocollo = (TextView) alertView.findViewById(R.id.txtProtocollo);
        TextView txtTipoInvio = (TextView) alertView.findViewById(R.id.txtTipoInvio);
        TextView txtDataInserimento = (TextView) alertView.findViewById(R.id.txtDataInserimento);
        TextView txtErrore = (TextView) alertView.findViewById(R.id.txtErrore);
        ImageView img = (ImageView) alertView.findViewById(R.id.imgStatus);

        txtDescrizione.setText(al.getDescrizione());
        txtProtocollo.setText(al.getProtocollo());
        if (al.getErrore() != null && !al.getErrore().equals(""))
            txtErrore.setText(al.getErrore());
        switch (al.getIdTipoTask()) {
            //case Task.DELETETRASPARENZA:
            //  txtTipoInvio.setText(R.string.DELETETRASPARENZA);
            //    break;
            case Task.INSERTTRASPARENZA:
                txtTipoInvio.setText(R.string.INSERTTRASPARENZA);
                break;
            case Task.INVIOFOTOTRASPARENZA:
                txtTipoInvio.setText(R.string.INVIOFOTOTRASPARENZA);
                break;
            case Task.UPDATETRASPARENZA:
                txtTipoInvio.setText(R.string.UPDATETRASPARENZA);
                break;
            case Task.UPDATESVERSAMENTO:
                txtTipoInvio.setText(R.string.UPDATESVERSAMENTO);
                break;
            case Task.INVIOFOTOSVERSAMENTO:
                txtTipoInvio.setText(R.string.INVIOFOTOSVERSAMENTO);
                break;
            case Task.INVIOARRIVOTRASPARENZA:
                txtTipoInvio.setText(R.string.INVIOARRIVOTRASPARENZA);
                break;
            case Task.INVIOARRIVOSVERSAMENTO:
                txtTipoInvio.setText(R.string.INVIOARRIVOSVERSAMENTO);
                break;
            case Task.INVIOTERMINESVERSAMENTO:
                txtTipoInvio.setText(R.string.INVIOTERMINESVERSAMENTO);
                break;
        }
        SimpleDateFormat sdf = new SimpleDateFormat("dd/MM/yyyy HH:mm");
        txtDataInserimento.setText(sdf.format(al.getDataInserimento()));
        if (al.getDataFine() != null) {
            img.setImageResource(R.drawable.invio);
            txtErrore.setText("   ");
        } else {
            if (al.getErrore() != null && !al.getErrore().equals(""))
                img.setImageResource(R.drawable.no_invio);
            else {
                img.setImageResource(R.drawable.sending);
                txtErrore.setText("   ");
            }
        }
        return alertView;
    }
}