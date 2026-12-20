package com.org.sappPT.activity.moduli;

import java.util.ArrayList;
import java.util.Collection;
import java.util.LinkedList;
import java.util.List;

import com.org.sappPT.R;
import com.org.sappPT.activity.ErroriDialog;
import com.org.sappPT.db.DatabaseHelper;
import com.org.sappPT.entities.anagrafica.Assicurazione;
import com.org.sappPT.entities.anagrafica.BaseAnagrafica;
import com.org.sappPT.entities.anagrafica.DSVeicoli;
import com.org.sappPT.entities.anagrafica.Dinamica;
import com.org.sappPT.entities.anagrafica.ElementoDanneggiato;
import com.org.sappPT.entities.anagrafica.Marca;
import com.org.sappPT.entities.anagrafica.Modello;
import com.org.sappPT.entities.anagrafica.Task;
import com.org.sappPT.entities.anagrafica.TipoVeicolo;
import com.org.sappPT.entities.anagrafica.Veicolo;
import com.org.sappPT.entities.anagrafica.VeicoloTrasparenza;
import com.org.sappPT.eventlistner.OnCloseEventListner;
import com.org.sappPT.list.adapter.SimpleAutoCompleterAdapter;
import com.org.sappPT.list.adapter.SimpleSpinnerAdapter;
import com.org.sappPT.list.serializable.SerializableListElementi;

import android.app.AlertDialog;
import android.app.Dialog;
import android.content.Context;
import android.content.DialogInterface;
import android.view.LayoutInflater;
import android.view.View;
import android.view.WindowManager;
import android.widget.AdapterView;
import android.widget.AdapterView.OnItemClickListener;
import android.widget.ArrayAdapter;
import android.widget.AutoCompleteTextView;
import android.widget.Button;
import android.widget.CheckBox;
import android.widget.CompoundButton;
import android.widget.EditText;
import android.widget.LinearLayout;
import android.widget.ListView;
import android.widget.RadioButton;
import android.widget.RadioGroup;
import android.widget.TabHost;
import android.widget.TextView;
import android.widget.AdapterView.OnItemSelectedListener;
import android.widget.CompoundButton.OnCheckedChangeListener;
import android.widget.TabHost.TabContentFactory;
import android.widget.TabHost.TabSpec;

public class VeicoloSversamentoDialog extends Dialog {
    private Veicolo veicolo;
    Button btAdd;
    protected TabHost mTabHost;
    List<Modello> listMod;
    List<TipoVeicolo> listTipo;
    List<Dinamica> lds;
    AutoCompleteTextView spAss;
    EditText hd_idAss;
    EditText txtMarca;
    EditText txtModello;
    RadioGroup radioTipo;
    CheckBox cb_VeicoloSosta_si;
    CheckBox cb_VeicoloSosta_no;
    CheckBox cb_forseCai_si;
    CheckBox cb_forseCai_no;
    EditText targa;
    VeicoloSversamentoDialog d;
    int idTipoVeicolo;
    int idEle;


    private OnCloseEventListner onCloseEventListner;

    public void setOnCloseEventListner(OnCloseEventListner onCloseEventListner) {
        this.onCloseEventListner = onCloseEventListner;
    }

    public void onPostCreated() {
        d = this;

        radioTipo = (RadioGroup) findViewById(R.id.radioTipo);
        spAss = (AutoCompleteTextView) this.findViewById(R.id.spAssicurazione);
        hd_idAss = (EditText) this.findViewById(R.id.hd_idAss);
        txtMarca = (EditText) this.findViewById(R.id.txtMarca);
        txtModello = (EditText) this.findViewById(R.id.txtModello);
        btAdd = (Button) findViewById(R.id.btn_aggiungiVeicolo);
        targa = (EditText) this.findViewById(R.id.targa);
        cb_VeicoloSosta_si = (CheckBox) this.findViewById(R.id.cb_VeicoloSosta_si);
        cb_VeicoloSosta_no = (CheckBox) this.findViewById(R.id.cb_VeicoloSosta_no);
        cb_forseCai_si = (CheckBox) this.findViewById(R.id.cb_forseCai_si);
        cb_forseCai_no = (CheckBox) this.findViewById(R.id.cb_forseCai_no);

        //**********Veicolo in sosta
        cb_VeicoloSosta_si.setOnCheckedChangeListener(new OnCheckedChangeListener() {
            @Override
            public void onCheckedChanged(CompoundButton buttonView, boolean isChecked) {
                if (isChecked)
                    cb_VeicoloSosta_no.setChecked(false);
            }
        });
        cb_VeicoloSosta_no.setOnCheckedChangeListener(new OnCheckedChangeListener() {
            @Override
            public void onCheckedChanged(CompoundButton buttonView, boolean isChecked) {
                if (isChecked)
                    cb_VeicoloSosta_si.setChecked(false);
            }
        });


        //**********Forse CAI
        cb_forseCai_si.setOnCheckedChangeListener(new OnCheckedChangeListener() {
            @Override
            public void onCheckedChanged(CompoundButton buttonView, boolean isChecked) {
                if (isChecked)
                    cb_forseCai_no.setChecked(false);
            }
        });
        cb_forseCai_no.setOnCheckedChangeListener(new OnCheckedChangeListener() {
            @Override
            public void onCheckedChanged(CompoundButton buttonView, boolean isChecked) {
                if (isChecked)
                    cb_forseCai_si.setChecked(false);
            }
        });
    }

    public VeicoloSversamentoDialog(final Context context, Veicolo veicolo) {
        super(context);
        this.veicolo = veicolo;
        createDialog();
    }

    public VeicoloSversamentoDialog(final Context context) {
        super(context);
        this.veicolo = new Veicolo();
        createDialog();
    }

    private void createDialog() {
        setTitle("Edit Veicolo");
        setContentView(R.layout.veicolo_sversamento_dialog);
        onPostCreated();

        DatabaseHelper dbh = new DatabaseHelper(this.getContext());
        List<Assicurazione> listAss = new ArrayList<Assicurazione>();
        listTipo = new ArrayList<TipoVeicolo>();
        try {
            listAss = dbh.getAllAssicurazioni();
            lds = dbh.getAllDimanica();
            listTipo = dbh.getAllTipiVeicoli();
        } catch (Exception e) {
        } finally {
            dbh.close();
        }

        if (radioTipo.getChildCount() == 0)
            for (int i = 0; i < listTipo.size(); i++) {
                RadioButton rb = new RadioButton(this.getContext());
                rb.setButtonDrawable(R.drawable.radio_btn_selector);
                rb.setPadding(65, 0, 20, 0);
                rb.setTextSize(15);
                rb.setText(listTipo.get(i).getDescrizione());
                rb.setId(listTipo.get(i).getIdTipoVeicolo());
                radioTipo.addView(rb);
            }

        SimpleAutoCompleterAdapter adapter1 = new SimpleAutoCompleterAdapter(this.getContext(), R.layout.spinner_row, new ArrayList<BaseAnagrafica>(listAss));
        spAss.setAdapter(adapter1);
        spAss.setOnItemClickListener(new OnItemClickListener() {
            @Override
            public void onItemClick(AdapterView<?> adapter, View view, int pos, long id) {
                BaseAnagrafica selected = (BaseAnagrafica) adapter.getItemAtPosition(pos);
                hd_idAss.setText(selected.getId().toString());
            }
        });

        btAdd.setOnClickListener(new ButtonClickHandler());
        bind();
    }

    public class ButtonClickHandler implements View.OnClickListener {
        public void onClick(View view) {
            switch (view.getId()) {
                case R.id.btn_aggiungiVeicolo:
                case R.id.btn_aggiungiVeicolo2:
                    if (onCloseEventListner != null) onCloseEventListner.onClose(d);
                    break;
            }
        }
    }

    public void bind() {

        targa.setText(veicolo.getTarga() != null ? veicolo.getTarga() : "");

        if (veicolo.getAssicurazione() != null && veicolo.getIDAssicurazione() != null) {
            spAss.setText(veicolo.getAssicurazione());
            hd_idAss.setText(veicolo.getIDAssicurazione().toString());
        }
        if (veicolo.getMarca() != null)
            txtMarca.setText(veicolo.getMarca());
        if (veicolo.getModello() != null)
            txtModello.setText(veicolo.getModello());

        if (veicolo.getTipoMezzo() != null && veicolo.getTipoMezzo().getId() != null)
            radioTipo.check(veicolo.getTipoMezzo().getId());

        if (veicolo.isVeicoloInSosta() != null && veicolo.isVeicoloInSosta())
            cb_VeicoloSosta_si.setChecked(true);
        else if (veicolo.isVeicoloInSosta() != null)
            cb_VeicoloSosta_no.setChecked(true);

        if (veicolo.getForseCAI() != null && veicolo.getForseCAI())
            cb_forseCai_si.setChecked(true);
        else if (veicolo.getForseCAI() != null)
            cb_forseCai_no.setChecked(true);
    }

    public Veicolo save() {
        DatabaseHelper dbh = new DatabaseHelper(this.getContext());
        veicolo.setTarga(targa.getText().toString());
        if (spAss.getText().toString() != null && !("").equalsIgnoreCase(spAss.getText().toString())
                && hd_idAss.getText().toString() != null && !("").equalsIgnoreCase(hd_idAss.getText().toString())) {
            veicolo.setAssicurazione(spAss.getText().toString());
            veicolo.setIDAssicurazione(Integer.parseInt(hd_idAss.getText().toString()));
        }

        veicolo.setMarca(txtMarca.getText().toString());
        veicolo.setModello(txtModello.getText().toString());

        if (veicolo.getDsVeicoliList().size() == 0) {
            List<DSVeicoli> ldsv = new LinkedList<DSVeicoli>();

            for (int i = 0; i < lds.size(); i++) {
                DSVeicoli asd = new DSVeicoli();
                asd.setIDDinamica(lds.get(i).getIDDinamica());
                asd.setDescrizione(lds.get(i).getDescrizione());
                asd.setIsCheck(false);
                ldsv.add(asd);
            }
            veicolo.setDsVeicoliList(ldsv);
        }

        if (radioTipo.getCheckedRadioButtonId() != -1) {
            TipoVeicolo tv = new TipoVeicolo();
            tv.setIdTipoVeicolo(radioTipo.getCheckedRadioButtonId());
            RadioButton rd = (RadioButton) radioTipo.findViewById(radioTipo.getCheckedRadioButtonId());
            tv.setDescrizione(rd.getText().toString());
            try {
                tv.setCodice(dbh.getCodiceByTipiVeicoliID(radioTipo.getCheckedRadioButtonId()));
            } catch (Exception e) {
            } finally {
                dbh.close();
            }

            veicolo.setTipoMezzo(tv);
        }

        if (cb_VeicoloSosta_si.isChecked())
            veicolo.setVeicoloInSosta(true);
        else if (cb_VeicoloSosta_no.isChecked())
            veicolo.setVeicoloInSosta(false);

        if (cb_forseCai_si.isChecked())
            veicolo.setForseCAI(true);
        else if (cb_forseCai_no.isChecked())
            veicolo.setForseCAI(false);

        this.dismiss();
        return veicolo;
    }

    public static int find(List<? extends BaseAnagrafica> coll, BaseAnagrafica chk) {
        int i = 0;
        for (; i < coll.size(); i++) {
            BaseAnagrafica obj = coll.get(i);
            if (obj.getId() != null && chk != null && obj.getId().equals(chk.getId()))
                break;
        }
        return i;
    }
}