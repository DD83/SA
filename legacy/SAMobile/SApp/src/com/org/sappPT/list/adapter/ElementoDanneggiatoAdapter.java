package com.org.sappPT.list.adapter;

import java.util.ArrayList;
import java.util.List;

import android.app.AlertDialog;
import android.content.Context;
import android.content.DialogInterface;
import android.util.Log;
import android.view.LayoutInflater;
import android.view.View;
import android.view.ViewGroup;
import android.widget.ArrayAdapter;
import android.widget.Button;
import android.widget.EditText;
import android.widget.ImageButton;
import android.widget.LinearLayout;
import android.widget.RadioButton;
import android.widget.RadioGroup;
import android.widget.TextView;

import com.org.sappPT.R;
import com.org.sappPT.db.DatabaseHelper;
import com.org.sappPT.entities.anagrafica.ElementoDanneggiato;
import com.org.sappPT.entities.anagrafica.GradoDanno;
import com.org.sappPT.entities.anagrafica.Task;
import com.org.sappPT.eventlistner.OnCloseEventListner;
import com.org.sappPT.eventlistner.OnDeleteRowEventListner;

public class ElementoDanneggiatoAdapter extends ArrayAdapter<ElementoDanneggiato> {
    int resource;
    String response;
    Context context;
    Integer index = -1;
    Button btAClose;
    ElementoDanneggiatoAdapter ada = null;
    private OnDeleteRowEventListner onDeleteRowEventListner;


    public void setOnDeleteRowEventListner(OnDeleteRowEventListner onDeleteRowEventListner) {
        this.onDeleteRowEventListner = onDeleteRowEventListner;
    }

    //Initialize adapter
    List<ElementoDanneggiato> lista;

    public List<ElementoDanneggiato> getLista() {
        return lista;
    }

    public void setLista(List<ElementoDanneggiato> lista) {
        this.lista = lista;
    }

    List<GradoDanno> listaDanni;

    public ElementoDanneggiatoAdapter(Context context, int resource) {
        super(context, resource);
        this.resource = resource;
        this.context = context;
        lista = new ArrayList<ElementoDanneggiato>();
        getGravita(context);
        this.ada = this;
    }

    public ElementoDanneggiatoAdapter(Context context, int resource, List<ElementoDanneggiato> items) {
        super(context, resource, items);
        this.resource = resource;
        this.context = context;
        lista = items;
        getGravita(context);
        this.ada = this;
    }

    private void getGravita(Context context) {
        DatabaseHelper db = new DatabaseHelper(context);
        try {
            listaDanni = db.getAllGradiDanno();

        } catch (Exception e) {
            Log.e("Errore nel retrive delle gravita", e.getMessage());
        } finally {
            db.close();
        }
    }

    @Override
    public void add(ElementoDanneggiato object) {
        super.add(object);
        lista.add(object);
    }

    @Override
    public void remove(ElementoDanneggiato object) {
        super.remove(object);
        lista.remove(object);
    }

    @Override
    public View getView(int position, View convertView, ViewGroup parent) {
        LinearLayout alertView;
        //Get the current alert object
        ElementoDanneggiato al = getItem(position);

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
        EditText txtCodice = (EditText) alertView.findViewById(R.id.txt_codiceElementoDanneggiato);
        TextView idField = (TextView) alertView.findViewById(R.id.idField);
        Button btn_del_ele = (Button) alertView.findViewById(R.id.btn_del_ele);

        idField.setVisibility(View.GONE);
        idField.setText("" + position);
        RadioGroup rdGravita = (RadioGroup) alertView.findViewById(R.id.radioGravita);

        if (btn_del_ele != null) {
            btn_del_ele.setTag(position);

            btn_del_ele.setOnClickListener(
                    new Button.OnClickListener() {
                        @Override
                        public void onClick(View v) {
                            index = (Integer) v.getTag();
                            if (onDeleteRowEventListner != null)
                                onDeleteRowEventListner.onDelete(ada, index.intValue());

                        }
                    }
            );
        }

        if (rdGravita.getChildCount() == 0) {
            RadioButton rb = new RadioButton(context);
            rb.setButtonDrawable(R.drawable.radio_btn_selector);
            rb.setPadding(65, 0, 20, 0);
            rb.setTextSize(15);
            rb.setText("Nullo");
            rb.setId(105);
            rdGravita.addView(rb);
            for (int i = 0; i < listaDanni.size(); i++) {
                rb = new RadioButton(context);
                rb.setButtonDrawable(R.drawable.radio_btn_selector);
                rb.setPadding(65, 0, 20, 0);
                rb.setTextSize(15);
                rb.setText(listaDanni.get(i).getDescrizione());
                rb.setId(listaDanni.get(i).getIdGradoDanno());
                rdGravita.addView(rb);
            }
        }
        txtCodice.setText(al.getCodiceElemento());
        if (al.getIdGradoDanno() != null)
            rdGravita.check(al.getIdGradoDanno());
        else
            rdGravita.check(105);
        rdGravita.setOnCheckedChangeListener(new CheckedChangeHandler());
        txtCodice.setOnFocusChangeListener(new FocusChangeHandler());


        return alertView;
    }

    public class CheckedChangeHandler implements RadioGroup.OnCheckedChangeListener {
        @Override
        public void onCheckedChanged(RadioGroup arg0, int arg1) {
            TextView idField = (TextView) ((LinearLayout) arg0.getParent()).findViewById(R.id.idField);
            int position = Integer.parseInt(idField.getText().toString());
            if (arg0.getCheckedRadioButtonId() > -1 && arg0.getCheckedRadioButtonId() != 105) {
                lista.get(position).setIdGradoDanno(arg0.getCheckedRadioButtonId());
                RadioButton rb = (RadioButton) arg0.findViewById(arg0.getCheckedRadioButtonId());
                lista.get(position).setGradoDanno(rb.getText().toString());
            }
        }
    }

    public class FocusChangeHandler implements View.OnFocusChangeListener {

        @Override
        public void onFocusChange(View v, boolean hasFocus) {
            if (!hasFocus) {
                TextView idField = (TextView) ((LinearLayout) v.getParent()).findViewById(R.id.idField);
                int position = Integer.parseInt(idField.getText().toString());

                switch (v.getId()) {
                    case R.id.txt_codiceElementoDanneggiato:
                        EditText txtCodice = (EditText) v;
                        lista.get(position).setCodiceElemento(txtCodice.getText().toString());
                        break;
                    /* case R.id.radioGravita:
                         RadioGroup rgGravita = (RadioGroup)v;
						 lista.get(position).setGradoDanno(rgGravita.getCheckedRadioButtonId());
						 break;*/
                }


            }

        }
    }

}