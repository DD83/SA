package com.org.sappPT.activity;

import java.util.ArrayList;
import java.util.List;

import com.org.sappPT.R;
import com.org.sappPT.activity.moduli.ModuloSversamentoActivity;
import com.org.sappPT.entities.moduli.ModuloBase;
import com.org.sappPT.entities.moduli.ModuloSversamento;
import com.org.sappPT.eventlistner.OnDeleteRowEventListner;
import com.org.sappPT.eventlistner.OnSelectedItemEventListner;
import com.org.sappPT.list.adapter.ModuloAdapter;
import com.org.sappPT.utils.SchedaStorer;
import com.org.sappPT.utils.Serializer;

import android.content.Context;
import android.content.Intent;
import android.os.Bundle;
import android.view.View;
import android.view.View.OnClickListener;
import android.widget.ArrayAdapter;
import android.widget.ImageButton;
import android.widget.ListView;

public class ListaSversamentoActivity extends BaseActivity {
    private List<ModuloSversamento> moduli1;
    private List<ModuloSversamento> moduli2;
    private ListView lv1;
    private ListView lv2;
    ImageButton bt;
    ModuloAdapter ada1 = null;
    ModuloAdapter ada2 = null;
    Context context;

    @Override
    protected void onCreate(Bundle savedInstanceState) {
        super.onCreate(savedInstanceState);
        setContentView(R.layout.lista_sversamento);
        searchLeaf(true);
        this.context = this;
        lv1 = (ListView) findViewById(R.id.lista1Sversamento);
        bt = (ImageButton) findViewById(R.id.btn_new_modulo);
        ada1 = new ModuloAdapter(ListaSversamentoActivity.this, R.layout.listitem_trasparenza, moduli1);
        lv1.setAdapter(ada1);
        ada1.setOnSelectedItemEventListner(new OnSelectedItemEventListner() {

            @Override
            public void onSelect(ArrayAdapter<?> adapter, int position) {
                Intent i = new Intent(context, ModuloSversamentoActivity.class);
                Bundle bundle = new Bundle();
                bundle.putString("protocollo", moduli1.get(position).getProtocollo());
                i.putExtras(bundle);
                context.startActivity(i);
            }
        });
        ada1.setOnDeleteRowEventListner(new ElementoRemoveHandler());

        lv2 = (ListView) findViewById(R.id.lista2Sversamento);

        ada2 = new ModuloAdapter(ListaSversamentoActivity.this, R.layout.listitem_trasparenza, moduli2);
        lv2.setAdapter(ada2);
        ada2.setOnSelectedItemEventListner(new OnSelectedItemEventListner() {

            @Override
            public void onSelect(ArrayAdapter<?> adapter, int position) {
                Intent i = new Intent(context, ModuloSversamentoActivity.class);
                Bundle bundle = new Bundle();
                bundle.putString("protocollo", moduli2.get(position).getProtocollo());
                i.putExtras(bundle);
                context.startActivity(i);
            }
        });
        ada2.setOnDeleteRowEventListner(new ElementoRemoveHandler());

        bt.setOnClickListener(new OnClickListener() {

            @Override
            public void onClick(View v) {
                Intent i = new Intent(context, ModuloSversamentoActivity.class);
                context.startActivity(i);

            }
        });
    }

    public void searchLeaf(boolean nuevo) {
        moduli1 = new ArrayList<ModuloSversamento>();
        moduli2 = new ArrayList<ModuloSversamento>();
        List<ModuloBase> lista = Serializer.DeserializeAllObject("sversamento", this);
        for (int i = 0; i < lista.size(); i++) {
            ModuloSversamento modulo = (ModuloSversamento) lista.get(i);
            if (modulo != null) {
                if (!modulo.isInviato())
                    if (modulo.getDataArrivo() == null)
                        moduli1.add(modulo);
                    else
                        moduli2.add(modulo);
            }
        }
    }

    int idEle;

    public class ElementoRemoveHandler implements OnDeleteRowEventListner {
        public void onDelete(ArrayAdapter<?> adapter, int position) {
            ModuloSversamento modulo = (ModuloSversamento) adapter.getItem(position);
            SchedaStorer ss = new SchedaStorer("sversamento", modulo.getProtocollo(), context);
            ss.deleteAll();

        }
    }
}