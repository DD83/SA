package com.org.sappPT.list.adapter;

import android.app.AlertDialog;
import android.content.Context;
import android.content.DialogInterface;
import android.content.Intent;
import android.net.Uri;
import android.view.LayoutInflater;
import android.view.View;
import android.view.ViewGroup;
import android.widget.AdapterView;
import android.widget.ArrayAdapter;
import android.widget.Button;
import android.widget.LinearLayout;
import android.widget.TextView;

import com.org.sappPT.R;
import com.org.sappPT.entities.moduli.ModuloBase;
import com.org.sappPT.eventlistner.OnDeleteRowEventListner;
import com.org.sappPT.eventlistner.OnSelectedItemEventListner;
import com.org.sappPT.listener.GPSTracker;

import java.util.List;

public class ModuloAdapter extends ArrayAdapter implements View.OnClickListener {
    int resource;
    String response;
    Context context;
    ModuloAdapter ada;
    Integer index;

    //Initialize adapter
    public ModuloAdapter(Context context, int resource, List<? extends ModuloBase> items) {
        super(context, resource, items);
        this.resource = resource;
        ada = this;
        this.context = context;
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
        ModuloBase al = (ModuloBase) getItem(position);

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
        TextView txtTipo = (TextView) alertView.findViewById(R.id.txtTipo);
        TextView txtIndirizzo = (TextView) alertView.findViewById(R.id.txtIndirizzo);
        txtTipo.setText(al.getTipoModulo().substring(0, 1).toUpperCase() + al.getTipoModulo().substring(1).toLowerCase());
        txtCodice.setOnClickListener(this);
        txtIndirizzo.setOnClickListener(this);
        txtCodice.setTag(position);
        txtIndirizzo.setTag(position);
        //Assign the appropriate data from our alert object above
        txtCodice.setText(al.getProtocollo());
        String indirizzo = al.getIndirizzoIncidente() + ", " + al.getComuneIncidente() + " (" + al.getProvinciaIncidente() + ")";
        txtIndirizzo.setText(indirizzo);
        Button btn_del_ele = (Button) alertView.findViewById(R.id.btn_del_trasp);
        //Button btn_clona = (Button) alertView.findViewById(R.id.btn_clone);
        Button btn_vai = (Button) alertView.findViewById(R.id.btn_vai);


        if (btn_vai != null) {
            btn_vai.setTag(al.getLatitudine() + "," + al.getLongitudine());
            if (al.getLatitudine() == null || al.getLongitudine() == null)
                btn_vai.setVisibility(View.GONE);
            btn_vai.setOnClickListener(
                    new Button.OnClickListener() {
                        @Override
                        public void onClick(View v) {
                            if (v.getTag() != null) {
                                GPSTracker gps = new GPSTracker(context);
                                if (gps.canGetLocation()) {
                                    double latitude = gps.getLatitude();
                                    double longitude = gps.getLongitude();
                                    final Intent intent = new Intent(Intent.ACTION_VIEW, Uri.parse("http://maps.google.com/maps?" + "saddr=" + latitude + "," + longitude + "&daddr=" + v.getTag().toString()));
                                    intent.setClassName("com.google.android.apps.maps", "com.google.android.maps.MapsActivity");
                                    context.startActivity(intent);
                                }
                            }
                        }
                    });
        }

        if (btn_del_ele != null) {
            btn_del_ele.setTag(position);

            btn_del_ele.setOnClickListener(
                    new Button.OnClickListener() {
                        @Override
                        public void onClick(View v) {
                            index = (Integer) v.getTag();
                            AlertDialog.Builder alertDialogBuilder = new AlertDialog.Builder(
                                    context);
                            alertDialogBuilder.setTitle(R.string.Conferma);
                            alertDialogBuilder
                                    .setMessage(R.string.PresaInCaricoAnnulla)
                                    .setCancelable(false)
                                    .setPositiveButton(R.string.si, new DialogInterface.OnClickListener() {
                                        public void onClick(DialogInterface dialog, int id) {

                                            if (onDeleteRowEventListner != null)
                                                onDeleteRowEventListner.onDelete(ada, index.intValue());
                                            remove(getItem(index.intValue()));
                                        }
                                    })
                                    .setNegativeButton(R.string.no, new DialogInterface.OnClickListener() {
                                        public void onClick(DialogInterface dialog, int id) {

                                            dialog.cancel();
                                        }
                                    });

                            AlertDialog alertDialog = alertDialogBuilder.create();
                            alertDialog.show();
                        }
                    }
            );
        }

        //if (btn_clona != null) {
        //    btn_clona.setTag(position);
        //    if (al.getDataArrivo() == null) btn_clona.setVisibility(View.GONE);
        //    btn_clona.setOnClickListener(
        //            new Button.OnClickListener() {
        //                @Override
        //                public void onClick(View v) {
        //                    index = (Integer) v.getTag();
        //
        //                    ClonaModuloDialog cmd = new ClonaModuloDialog(context, (ModuloBase) getItem(index.intValue()));
        //                    cmd.show();
        //                }
        //            }
        //    );
        //}

        return alertView;
    }

    public void onItemClick(AdapterView<?> arg0, View arg1, int position, long id) {}

    @Override
    public void onClick(View v) {
        Integer idIndex = (Integer) v.getTag();
        LinearLayout alertView = (LinearLayout) v.getParent();
        alertView.setBackgroundResource(R.color.sa_gray);
        if (onSelectedItemEventListner != null)
            onSelectedItemEventListner.onSelect(this, idIndex.intValue());
    }
}