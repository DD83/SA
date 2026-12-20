package com.org.sappPT.fragment;

import android.app.Dialog;
import android.os.Bundle;
import android.util.Log;
import android.view.LayoutInflater;
import android.view.View;
import android.view.View.OnClickListener;
import android.view.ViewGroup;
import android.view.WindowManager;
import android.widget.ArrayAdapter;
import android.widget.Button;
import android.widget.ListView;

import com.org.sappPT.R;
import com.org.sappPT.activity.moduli.VeicoloSversamentoDialog;
import com.org.sappPT.entities.anagrafica.Veicolo;
import com.org.sappPT.entities.moduli.ModuloBase;
import com.org.sappPT.entities.moduli.ModuloSversamento;
import com.org.sappPT.eventlistner.OnCloseEventListner;
import com.org.sappPT.eventlistner.OnSelectedItemEventListner;
import com.org.sappPT.list.adapter.VeicoliSversamentoArrayAdapter;

import java.util.ArrayList;
import java.util.List;

//import com.org.sappPT.entities.moduli.ModuloTrasparenza;

public class VeicoliSversamentoFragment extends BaseFragment {
    protected Button _button;
    VeicoloSversamentoDialog dialog;
    private ListView lv1;
    VeicoliSversamentoArrayAdapter ada1 = null;
    List<Veicolo> listVeicoli;
    int index = -1;

    @Override
    public void onActivityCreated(Bundle savedInstanceState) {
        super.onActivityCreated(savedInstanceState);
    }

    @Override
    public View onCreateView(LayoutInflater inflater, ViewGroup container, Bundle savedInstanceState) {
        View view = inflater.inflate(R.layout.veicoli_sversamento, container, false);
        _button = (Button) view.findViewById(R.id.buttonShowCustomDialog);
        _button.setOnClickListener(new ButtonClickHandler());
        Button _ImageButton = (Button) view.findViewById(R.id.btn_del_veicolo);
        _ImageButton.setOnClickListener(new OnClickListener() {
            @Override
            public void onClick(View v) {

                ada1.removeSelected();
            }
        });
        return view;
    }

    @Override
    public void onCreate(Bundle savedInstanceState) {
        super.onCreate(savedInstanceState);

        Log.e("Test", "hello");
        if (!bm.hash.containsKey("vei"))
            bm.hash.put("vei", this);
        //bind(bm.getModulo());

    }

    @Override
    public void onStart() {
        super.onStart();
        if (this.isPostBack) {
            BindLista();
        }
    }

    public void BindLista() {
        if (listVeicoli == null) listVeicoli = new ArrayList<Veicolo>();
        lv1 = ((ListView) bm.findViewById(R.id.listaVeicoli));
        ada1 = new VeicoliSversamentoArrayAdapter(this.getActivity(), R.layout.veicolo_sversamento_row, listVeicoli);
        lv1.setAdapter(ada1);
        ada1.setOnSelectedItemEventListner(new OnSelectedItemEventListner() {
            @Override
            public void onSelect(ArrayAdapter<?> adapter, int position) {
                lv1.setSelection(position);
                showDialog(lv1, listVeicoli.get(position));
                index = position;
            }
        });
    }

    public class ButtonClickHandler implements View.OnClickListener {
        public void onClick(View view) {
            showDialog(view, new Veicolo());
            index = -1;
        }
    }

    public void showDialog(View v, Veicolo veicolo) {
        dialog = new VeicoloSversamentoDialog(bm, veicolo);
        if (veicolo.getTarga() != null
                && !veicolo.getTarga().equalsIgnoreCase(""))
            dialog.setTitle("Veicolo targa " + veicolo.getTarga());
        else
            dialog.setTitle(R.string.NuovoVeicolo);

        dialog.setOnCloseEventListner(new OnCloseEventListner() {

            @Override
            public void onClose(Dialog d) {
                Veicolo ve = dialog.save();
                if (index == -1) {
                    listVeicoli.add(ve);
                } else {
                    listVeicoli.set(index, ve);
                }
                ada1.notifyDataSetChanged();
            }
        });

        WindowManager.LayoutParams lp = new WindowManager.LayoutParams();
        lp.copyFrom(dialog.getWindow().getAttributes());
        lp.width = WindowManager.LayoutParams.FILL_PARENT;
        lp.height = WindowManager.LayoutParams.FILL_PARENT;
        dialog.show();
        dialog.getWindow().setAttributes(lp);
    }

    @Override
    public void setEditable(boolean editable) {
        if (((Button) bm.findViewById(R.id.buttonShowCustomDialog)) != null)
            ((Button) bm.findViewById(R.id.buttonShowCustomDialog)).setEnabled(editable);
        if (((Button) bm.findViewById(R.id.btn_del_veicolo)) != null)
            ((Button) bm.findViewById(R.id.btn_del_veicolo)).setEnabled(editable);
    }

    @Override
    public void bind(ModuloBase mb) {
        ModuloSversamento mt = (ModuloSversamento) mb;
        listVeicoli = mt.getListaVeicoli();
        BindLista();
        super.bind(mb);
    }
}