package com.org.sappPT.fragment;

import android.app.Dialog;
import android.os.Bundle;
import android.util.Log;
import android.view.LayoutInflater;
import android.view.View;
import android.view.ViewGroup;
import android.view.WindowManager;
import android.widget.ArrayAdapter;
import android.widget.Button;
import android.widget.LinearLayout;
import android.widget.ListView;
import android.widget.TextView;

import com.org.sappPT.R;
import com.org.sappPT.activity.moduli.ModuloSversamentoActivity;
import com.org.sappPT.activity.moduli.VeicoloDinamicaSinistroDialog;
import com.org.sappPT.entities.anagrafica.Veicolo;
import com.org.sappPT.entities.moduli.ModuloBase;
import com.org.sappPT.entities.moduli.ModuloSversamento;
import com.org.sappPT.eventlistner.OnCloseEventListner;
import com.org.sappPT.eventlistner.OnSelectedItemEventListner;
import com.org.sappPT.list.adapter.VeicoliDinamicaSinistroArrayAdapter;

import java.util.List;

public class DinamicaSinistro extends BaseFragment {

    int index = -1;
    private ListView lv1;
    VeicoliDinamicaSinistroArrayAdapter ada1 = null;
    //private ModuloBase modulo;
    VeicoloDinamicaSinistroDialog dialog;
    Button but_DisegnoIncidente;

    @Override

    protected String getName() {
        return "DS";
    }

    @Override
    public void onCreate(Bundle savedInstanceState) {
        super.onCreate(savedInstanceState);
        Log.e("Test", "hello");
        if (!bm.hash.containsKey("DS"))
            bm.hash.put("DS", this);
    }

    @Override
    public void onActivityCreated(Bundle savedInstanceState) {
        super.onActivityCreated(savedInstanceState);
        ModuloSversamento mt = (ModuloSversamento) bm.getModulo();

        if (mt.getDom3()) {
            if (mt.getEsitoDom3()) {
                if (mt.getListaVeicoli().size() < 2) {
                    ((TextView) bm.findViewById(R.id.tv_insVeicoli)).setVisibility(View.VISIBLE);
                    BindLista(mt.getListaVeicoli());
                } else if (mt.getListaVeicoli().size() >= 3) {
                    ((LinearLayout) bm.findViewById(R.id.ll_treVeicoli)).setVisibility(View.VISIBLE);
                    //((Button) bm.findViewById(R.id.disegnoIncidente)).setVisibility(View.VISIBLE);
                    BindLista(mt.getListaVeicoli());
                } else {
                    ((LinearLayout) bm.findViewById(R.id.ll_treVeicoli)).setVisibility(View.VISIBLE);
                    BindLista(mt.getListaVeicoli());
                }
            } else {
                ((TextView) bm.findViewById(R.id.tv_insVeicoli)).setVisibility(View.VISIBLE);
                ((TextView) bm.findViewById(R.id.tv_insVeicoli)).setText("Sessione Terminata!");
            }
        } else if (mt.getDom2()) {
            if (mt.getEsitoDom2()) {
                ((TextView) bm.findViewById(R.id.tv_insVeicoli)).setVisibility(View.VISIBLE);
                ((TextView) bm.findViewById(R.id.tv_insVeicoli)).setText("Sessione Terminata!");
            } else {
                ((LinearLayout) bm.findViewById(R.id.ll_dom3)).setVisibility(View.VISIBLE);
            }
        } else if (mt.getDom1()) {
            if (mt.getEsitoDom2()) {
                ((LinearLayout) bm.findViewById(R.id.ll_dom2)).setVisibility(View.VISIBLE);
            } else {
                ((LinearLayout) bm.findViewById(R.id.ll_dom3)).setVisibility(View.VISIBLE);
            }
        } else {
            ((LinearLayout) bm.findViewById(R.id.ll_dom1)).setVisibility(View.VISIBLE);
        }

        Button bt_fd1 = ((Button) bm.findViewById(R.id.bt_Dom1));
        ((ModuloSversamentoActivity) bm).setHandlertoButtonD1(bt_fd1);
        Button bt_fd2 = ((Button) bm.findViewById(R.id.bt_Dom2));
        ((ModuloSversamentoActivity) bm).setHandlertoButtonD2(bt_fd2);
        Button bt_fd3 = ((Button) bm.findViewById(R.id.bt_Dom3));
        ((ModuloSversamentoActivity) bm).setHandlertoButtonD3(bt_fd3);

        //but_DisegnoIncidente = (Button) bm.findViewById(R.id.disegnoIncidente);
        //if (but_DisegnoIncidente != null)
        //    but_DisegnoIncidente.setOnClickListener(new View.OnClickListener() {
        //        public void onClick(View view) {
        //            ((ModuloSversamentoActivity) bm).openDialogDisegnoIncidente();
        //        }
        //    });
    }


    public class ButtonClickHandler implements View.OnClickListener {
        public void onClick(View view) {
            ModuloSversamento sv = (ModuloSversamento) bm.getModulo();
        }
    }

    @Override
    public void bind(ModuloBase mb) {
        ModuloSversamento mt = (ModuloSversamento) mb;
        BindLista(mt.getListaVeicoli());

        if (mt.getDom3()) {
            if (mt.getEsitoDom3()) {
                if (mt.getListaVeicoli().size() < 2) {
                    ((TextView) bm.findViewById(R.id.tv_insVeicoli)).setVisibility(View.VISIBLE);
                } else if (mt.getListaVeicoli().size() >= 3) {
                    ((LinearLayout) bm.findViewById(R.id.ll_treVeicoli)).setVisibility(View.VISIBLE);
                    //((Button) bm.findViewById(R.id.disegnoIncidente)).setVisibility(View.VISIBLE);
                } else {
                    ((LinearLayout) bm.findViewById(R.id.ll_treVeicoli)).setVisibility(View.VISIBLE);
                }
            } else {
                ((TextView) bm.findViewById(R.id.tv_insVeicoli)).setVisibility(View.VISIBLE);
                ((TextView) bm.findViewById(R.id.tv_insVeicoli)).setText("Sessione Terminata!");
            }
        } else if (mt.getDom2()) {
            if (mt.getEsitoDom2()) {
                ((TextView) bm.findViewById(R.id.tv_insVeicoli)).setVisibility(View.VISIBLE);
                ((TextView) bm.findViewById(R.id.tv_insVeicoli)).setText("Sessione Terminata!");
            } else {
                ((LinearLayout) bm.findViewById(R.id.ll_dom3)).setVisibility(View.VISIBLE);
            }
        } else if (mt.getDom1()) {
            if (mt.getEsitoDom2()) {
                ((LinearLayout) bm.findViewById(R.id.ll_dom2)).setVisibility(View.VISIBLE);
            } else {
                ((LinearLayout) bm.findViewById(R.id.ll_dom3)).setVisibility(View.VISIBLE);
            }
        } else {
            ((LinearLayout) bm.findViewById(R.id.ll_dom1)).setVisibility(View.VISIBLE);
        }
        super.bind(mb);
    }

    @Override
    public View onCreateView(LayoutInflater inflater, ViewGroup container, Bundle savedInstanceState) {
        View view = inflater.inflate(R.layout.info_ds, container, false);
        return view;
    }

    @Override
    public void onDestroyView() {
        Log.i("MakeMachine", "Mi sto distrugendo");
        super.onDestroyView();
    }

    @Override
    public ModuloBase save(ModuloBase mb) {
        return super.save(mb);
    }

    @Override
    public void setEditable(boolean editable) {
    }

    public void BindLista(final List<Veicolo> listVeicoli) {
        lv1 = ((ListView) bm.findViewById(R.id.listaVeicoliDS));
        ada1 = new VeicoliDinamicaSinistroArrayAdapter(this.getActivity(), R.layout.veicolo_dinamica_sinistro_row, listVeicoli);
        lv1.setAdapter(ada1);

        ada1.setOnSelectedItemEventListner(new OnSelectedItemEventListner() {
            @Override
            public void onSelect(ArrayAdapter<?> adapter, int position) {
                lv1.setSelection(position);
                showDialog(lv1, listVeicoli.get(position), listVeicoli);
                index = position;
            }
        });
    }

    public void showDialog(View v, Veicolo veicolo, final List<Veicolo> listVeicoli) {
        dialog = new VeicoloDinamicaSinistroDialog(bm, veicolo);
        if (veicolo.getTarga() != null
                && !veicolo.getTarga().equalsIgnoreCase(""))
            dialog.setTitle("Veicolo targa " + veicolo.getTarga());
        else
            dialog.setTitle("Dinamica Sinistro");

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
}