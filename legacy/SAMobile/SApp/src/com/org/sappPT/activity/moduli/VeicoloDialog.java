package com.org.sappPT.activity.moduli;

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
import android.widget.CompoundButton.OnCheckedChangeListener;
import android.widget.EditText;
import android.widget.ListView;
import android.widget.RadioButton;
import android.widget.RadioGroup;
import android.widget.TabHost;
import android.widget.TabHost.TabContentFactory;
import android.widget.TabHost.TabSpec;
import android.widget.TextView;

import com.org.sappPT.R;
import com.org.sappPT.activity.ErroriDialog;
import com.org.sappPT.db.DatabaseHelper;
import com.org.sappPT.entities.anagrafica.Assicurazione;
import com.org.sappPT.entities.anagrafica.BaseAnagrafica;
import com.org.sappPT.entities.anagrafica.ElementoDanneggiato;
import com.org.sappPT.entities.anagrafica.Modello;
import com.org.sappPT.entities.anagrafica.TipoVeicolo;
import com.org.sappPT.entities.anagrafica.Veicolo;
import com.org.sappPT.entities.anagrafica.VeicoloTrasparenza;
import com.org.sappPT.eventlistner.OnCloseEventListner;
import com.org.sappPT.eventlistner.OnDeleteRowEventListner;
import com.org.sappPT.list.adapter.ElementoDanneggiatoAdapter;
import com.org.sappPT.list.adapter.SimpleAutoCompleterAdapter;

import java.util.ArrayList;
import java.util.List;

public class VeicoloDialog extends Dialog {
    private VeicoloTrasparenza veicolo;
    private ListView lv1;
    ElementoDanneggiatoAdapter ada1 = null;
    Button bt;
    Button btAdd;
    Button btAdd2;
    protected TabHost mTabHost;
    List<Modello> listMod;
    List<TipoVeicolo> listTipo;
    AutoCompleteTextView spAss;
    EditText hd_idAss;
    //Spinner spModello;
    //AutoCompleteTextView spMarca;
    //EditText hd_idMarca;
    EditText txtMarca;
    EditText txtModello;
    RadioGroup radioTipo;
    CheckBox cb_VeicoloSosta_si;
    CheckBox cb_VeicoloSosta_no;
    CheckBox cb_carroAttrezzi_no;
    CheckBox cb_carroAttrezzi_si;
    EditText numeroOccupanti;
    CheckBox cb_V;
    CheckBox cb_R;
    CheckBox cb_AirbagEsplosi_si;
    CheckBox cb_AirbagEsplosi_no;
    CheckBox cb_ElemNonPre;
    EditText targa;
    VeicoloDialog d;
    int idTipoVeicolo;
    int idEle;

    private OnCloseEventListner onCloseEventListner;

    public void setOnCloseEventListner(OnCloseEventListner onCloseEventListner) {
        this.onCloseEventListner = onCloseEventListner;
    }

    public void onPostCreated() {
        d = this;
        lv1 = (ListView) this.findViewById(R.id.listaElementi);
        bt = (Button) findViewById(R.id.btn_aggiungiElementiDanneggiati);
        radioTipo = (RadioGroup) findViewById(R.id.radioTipo);
        spAss = (AutoCompleteTextView) this.findViewById(R.id.spAssicurazione);
        hd_idAss = (EditText) this.findViewById(R.id.hd_idAss);
        //spMarca=(AutoCompleteTextView) this.findViewById(R.id.spMarca);
        //hd_idMarca=(EditText)this.findViewById(R.id.hd_idMarca);
        //spModello=(Spinner) this.findViewById(R.id.spModello);
        txtMarca = (EditText) this.findViewById(R.id.txtMarca);
        txtModello = (EditText) this.findViewById(R.id.txtModello);
        btAdd = (Button) findViewById(R.id.btn_aggiungiVeicolo);
        btAdd2 = (Button) findViewById(R.id.btn_aggiungiVeicolo2);
        targa = (EditText) this.findViewById(R.id.targa);
        cb_AirbagEsplosi_si = (CheckBox) this.findViewById(R.id.cb_AirbagEsplosi_si);
        cb_AirbagEsplosi_no = (CheckBox) this.findViewById(R.id.cb_AirbagEsplosi_no);
        cb_ElemNonPre = (CheckBox) this.findViewById(R.id.cb_ElemNonPre);
        cb_R = (CheckBox) this.findViewById(R.id.cb_R);
        cb_V = (CheckBox) this.findViewById(R.id.cb_V);

        cb_carroAttrezzi_si = (CheckBox) this.findViewById(R.id.cb_carroAttrezzi_si);
        cb_carroAttrezzi_no = (CheckBox) this.findViewById(R.id.cb_carroAttrezzi_no);
        cb_VeicoloSosta_si = (CheckBox) this.findViewById(R.id.cb_VeicoloSosta_si);
        cb_VeicoloSosta_no = (CheckBox) this.findViewById(R.id.cb_VeicoloSosta_no);
        numeroOccupanti = (EditText) this.findViewById(R.id.numeroOccupanti);

        //**********Carro Attrezzi
        cb_carroAttrezzi_si.setOnCheckedChangeListener(new OnCheckedChangeListener() {
            @Override
            public void onCheckedChanged(CompoundButton buttonView, boolean isChecked) {
                if (isChecked)
                    cb_carroAttrezzi_no.setChecked(false);
            }
        });
        cb_carroAttrezzi_no.setOnCheckedChangeListener(new OnCheckedChangeListener() {
            @Override
            public void onCheckedChanged(CompoundButton buttonView, boolean isChecked) {
                if (isChecked)
                    cb_carroAttrezzi_si.setChecked(false);
            }
        });

        //**********AirBag
        cb_AirbagEsplosi_si.setOnCheckedChangeListener(new OnCheckedChangeListener() {
            @Override
            public void onCheckedChanged(CompoundButton buttonView, boolean isChecked) {
                if (isChecked)
                    cb_AirbagEsplosi_no.setChecked(false);
            }
        });
        cb_AirbagEsplosi_no.setOnCheckedChangeListener(new OnCheckedChangeListener() {
            @Override
            public void onCheckedChanged(CompoundButton buttonView, boolean isChecked) {
                if (isChecked)
                    cb_AirbagEsplosi_si.setChecked(false);
            }
        });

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

        //************Numero Occupanti
        cb_V.setOnCheckedChangeListener(new OnCheckedChangeListener() {
            @Override
            public void onCheckedChanged(CompoundButton buttonView, boolean isChecked) {
                if (isChecked)
                    cb_R.setChecked(false);
            }
        });
        cb_R.setOnCheckedChangeListener(new OnCheckedChangeListener() {
            @Override
            public void onCheckedChanged(CompoundButton buttonView, boolean isChecked) {
                if (isChecked)
                    cb_R.setChecked(false);
            }
        });
    }

    public VeicoloDialog(final Context context, VeicoloTrasparenza veicolo) {
        super(context);
        this.veicolo = veicolo;
        createDialog();
    }

    public VeicoloDialog(final Context context) {
        super(context);
        this.veicolo = new VeicoloTrasparenza();
        createDialog();
    }

    private void createDialog() {
        setTitle("Edit Veicolo");
        setContentView(R.layout.veicolo_dialog);
        onPostCreated();
        mTabHost = (TabHost) this.findViewById(android.R.id.tabhost);
        mTabHost.setup();
        mTabHost.getTabWidget().setDividerDrawable(R.drawable.split_web);
        // create tab 1
        TabHost.TabSpec tab1 = setupTab(new TextView(this.getContext()), "Info Veicolo");
        tab1.setContent(R.id.LinearLayout1);
        mTabHost.addTab(tab1);

        // create tab 2
        TabHost.TabSpec tab2 = setupTab(new TextView(this.getContext()), "Elementi Danneggiati");
        tab2.setContent(R.id.LinearLayout2);
        mTabHost.addTab(tab2);
        LayoutInflater inflator = getLayoutInflater();
        View emptyView = inflator.inflate(R.layout.empty_list_item, null);
        ada1 = new ElementoDanneggiatoAdapter(this.getContext(), R.layout.elemento_danneggiato_row, this.veicolo.getListaElementiDanneggiati());
        lv1.setAdapter(ada1);
        lv1.setEmptyView(emptyView);
        ada1.setOnDeleteRowEventListner(new ElementoRemoveHandler());
        bt.setOnClickListener(new ButtonClickHandler());

        DatabaseHelper dbh = new DatabaseHelper(this.getContext());
        List<Assicurazione> listAss = new ArrayList<Assicurazione>();
        // List<Marca> listMarc=new ArrayList<Marca>();
        listTipo = new ArrayList<TipoVeicolo>();
        try {
            listAss = dbh.getAllAssicurazioni();
            //	 listMarc=dbh.getAllMarche();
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
    /* SimpleAutoCompleterAdapter adapter2 = new SimpleAutoCompleterAdapter(this.getContext(),R.layout.spinner_row,new ArrayList<BaseAnagrafica>(listMarc));
           spMarca.setAdapter(adapter2);
	       spMarca.setOnItemClickListener(new OnItemClickListener() {
	        	@Override
	        	public void onItemClick(AdapterView<?> adapter, View view, int pos,long id) {
	        		BaseAnagrafica selected = (BaseAnagrafica)adapter.getItemAtPosition(pos);
	        		hd_idMarca.setText(selected.getId().toString());
	        		DatabaseHelper dbh=new DatabaseHelper(view.getContext());
	        		 try {
		    	        	listMod=dbh.getAllModelli(selected.getId());
		    			} catch (Exception e) {
		    			}finally{dbh.close();}
		    	    	 SimpleSpinnerAdapter adapterM = new SimpleSpinnerAdapter(new ArrayList<BaseAnagrafica>(listMod),VeicoloDialog.this);
		    	    	 spModello.setAdapter(adapterM);
	        	}
			});*/

        btAdd.setOnClickListener(new ButtonClickHandler());
        btAdd2.setOnClickListener(new ButtonClickHandler());
        bind();
    }

    private TabSpec setupTab(final View view, final String tag) {
        View tabview = createTabView(mTabHost.getContext(), tag);
        TabSpec setContent = mTabHost.newTabSpec(tag).setIndicator(tabview).setContent(new TabContentFactory() {
            public View createTabContent(String tag) {
                return view;
            }
        });
        return setContent;
    }

    private static View createTabView(final Context context, final String text) {
        View view = LayoutInflater.from(context).inflate(R.layout.tabs_bg, null);
        TextView tv = (TextView) view.findViewById(R.id.tabsText);
        tv.setText(text);
        return view;
    }

    public class ElementoRemoveHandler implements OnDeleteRowEventListner {
        public void onDelete(ArrayAdapter<?> adapter, int position) {
            idEle = position;
            removeItemList(idEle);
            /* AlertDialog.Builder alertDialogBuilder = new AlertDialog.Builder(d.getContext());
 				alertDialogBuilder.setTitle("Conferma");
 				alertDialogBuilder
 					.setMessage("Sicuro di voler cancellare questo invio?")
 					.setCancelable(false)
 					.setPositiveButton("Ok",new DialogInterface.OnClickListener() {
 						public void onClick(DialogInterface dialog,int id) {
 							 List<ElementoDanneggiato> eles=veicolo.getListaElementiDanneggiati();
 							 eles.remove(idEle);
 							 veicolo.setListaElementiDanneggiati(eles);
 						     ada1.notifyDataSetChanged(); 							
 						}
 					  })
 					.setNegativeButton("No",new DialogInterface.OnClickListener() {
 						public void onClick(DialogInterface dialog,int id) {
 							// if this button is clicked, just close
 							// the dialog box and do nothing
 							dialog.cancel();
 						}
 					});
 	 
 					// create alert dialog
 					AlertDialog alertDialog = alertDialogBuilder.create();
 	 
 					// show it
 					alertDialog.show();*/
        }
    }

    public class ButtonClickHandler implements View.OnClickListener {
        public void onClick(View view) {
            switch (view.getId()) {

                case R.id.btn_aggiungiElementiDanneggiati:
                    //addItemList();
                    if (radioTipo.getCheckedRadioButtonId() > -1) {
                        ElementiDialog ed = new ElementiDialog(view.getContext(), d, radioTipo.getCheckedRadioButtonId());
                        WindowManager.LayoutParams lp = new WindowManager.LayoutParams();
                        lp.copyFrom(ed.getWindow().getAttributes());
                        lp.width = WindowManager.LayoutParams.FILL_PARENT;
                        lp.height = WindowManager.LayoutParams.FILL_PARENT;
                        ed.show();
                        ed.getWindow().setAttributes(lp);
                    } else {
                        ErroriDialog ed = new ErroriDialog(view.getContext(), "Selezionare il tipo veicolo!");
                        ed.show();
                    }
                    break;
                case R.id.btn_aggiungiVeicolo:
                case R.id.btn_aggiungiVeicolo2:
                    if ((!cb_ElemNonPre.isChecked()) && (veicolo.getListaElementiDanneggiati() == null || veicolo.getListaElementiDanneggiati().size() == 0)) {
                        AlertDialog.Builder alertDialogBuilder = new AlertDialog.Builder(
                                d.getContext());
                        alertDialogBuilder.setTitle("Conferma");
                        alertDialogBuilder
                                .setMessage("Attenzione non sono stati registrati elementi danneggiati per questo veicolo, volete comunque continuare?")
                                .setCancelable(false)
                                .setPositiveButton("Ok", new DialogInterface.OnClickListener() {
                                    public void onClick(DialogInterface dialog, int id) {

                                        if (onCloseEventListner != null)
                                            onCloseEventListner.onClose(d);
                                    }
                                })
                                .setNegativeButton("No", new DialogInterface.OnClickListener() {
                                    public void onClick(DialogInterface dialog, int id) {

                                        dialog.cancel();
                                    }
                                });
                        AlertDialog alertDialog = alertDialogBuilder.create();
                        alertDialog.show();
                    } else if (onCloseEventListner != null) onCloseEventListner.onClose(d);
                    break;
            }
        }
    }

    public void bind() {
        if (veicolo.getVeicolo() == null)
            veicolo.setVeicolo(new Veicolo());
        Veicolo ve = veicolo.getVeicolo();
        targa.setText(ve.getTarga() != null ? ve.getTarga() : "");
        numeroOccupanti.setText(veicolo.getNumeroOccupanti() != null ? veicolo.getNumeroOccupanti().toString() : "");
        if (ve.getAssicurazione() != null && ve.getIDAssicurazione() != null) {
            spAss.setText(ve.getAssicurazione());
            hd_idAss.setText(ve.getIDAssicurazione().toString());
        }
        if (ve.getMarca() != null)
            txtMarca.setText(ve.getMarca());
        if (ve.getModello() != null)
            txtModello.setText(ve.getModello());
		
		/*if(ve.getMarca()!=null && ve.getMarca().getId()!=null){
			spMarca.setText(ve.getMarca().getDescrizione());
			hd_idMarca.setText(ve.getMarca().getId().toString());
			 DatabaseHelper dbh=new DatabaseHelper(this.getContext());
	         listMod=new ArrayList<Modello>();
	         try {
	        	listMod=dbh.getAllModelli(ve.getMarca().getId());
			} catch (Exception e) {
			}finally{dbh.close();}
	    	 SimpleSpinnerAdapter adapterM = new SimpleSpinnerAdapter(new ArrayList<BaseAnagrafica>(listMod),VeicoloDialog.this);
	    	 spModello.setAdapter(adapterM);
		}*/

		/*if(ve.getModello()!=null && ve.getModello().getId()!=null)
			spModello.setSelection(find(listMod,ve.getModello()));*/

        if (veicolo.getVeicolo() != null && veicolo.getVeicolo().getTipoMezzo() != null && veicolo.getVeicolo().getTipoMezzo().getId() != null)
            radioTipo.check(veicolo.getVeicolo().getTipoMezzo().getId());
        if (veicolo.isAirBagEsplosi() != null && veicolo.isAirBagEsplosi())
            cb_AirbagEsplosi_si.setChecked(true);
        else if (veicolo.isAirBagEsplosi() != null)
            cb_AirbagEsplosi_no.setChecked(true);

        if (veicolo.getElementiDanneggiatiNonPresenti() != null)
            cb_ElemNonPre.setChecked(veicolo.getElementiDanneggiatiNonPresenti());

        cb_R.setChecked(veicolo.isNumeroOccupantiRiferito());
        cb_V.setChecked(veicolo.isNumeroOccupantiVerificato());

        if (veicolo.isTrasportoCarroattrezzi() != null && veicolo.isTrasportoCarroattrezzi())
            cb_carroAttrezzi_si.setChecked(true);
        else if (veicolo.isTrasportoCarroattrezzi() != null)
            cb_carroAttrezzi_no.setChecked(true);

        if (veicolo.getVeicolo() != null && veicolo.getVeicolo().isVeicoloInSosta() != null && veicolo.getVeicolo().isVeicoloInSosta())
            cb_VeicoloSosta_si.setChecked(true);
        else if (veicolo.getVeicolo() != null && veicolo.getVeicolo().isVeicoloInSosta() != null)
            cb_VeicoloSosta_no.setChecked(true);
    }

    public VeicoloTrasparenza save() {
        if (veicolo.getVeicolo() == null)
            veicolo.setVeicolo(new Veicolo());
        Veicolo ve = veicolo.getVeicolo();
        ve.setTarga(targa.getText().toString());
        if (spAss.getText().toString() != null && !("").equalsIgnoreCase(spAss.getText().toString())
                && hd_idAss.getText().toString() != null && !("").equalsIgnoreCase(hd_idAss.getText().toString())) {
            ve.setAssicurazione(spAss.getText().toString());
            ve.setIDAssicurazione(Integer.parseInt(hd_idAss.getText().toString()));
        }
        ve.setMarca(txtMarca.getText().toString());
        ve.setModello(txtModello.getText().toString());
        veicolo.setElementiDanneggiatiNonPresenti(cb_ElemNonPre.isChecked());
		/*if(spMarca.getText().toString()!=null && !("").equalsIgnoreCase(spMarca.getText().toString())
				&& hd_idMarca.getText().toString()!=null && !("").equalsIgnoreCase(hd_idMarca.getText().toString())	){
			 Marca marca=new Marca();
			 marca.setDescrizione(spMarca.getText().toString());
			 marca.setIdMarca(Integer.parseInt(hd_idMarca.getText().toString()));
			ve.setMarca(marca);
			}
		
		if(spModello.getChildCount()!=0)
		ve.setModello(listMod.get(spModello.getSelectedItemPosition()));*/
        if (radioTipo.getCheckedRadioButtonId() != -1) {
            TipoVeicolo tv = new TipoVeicolo();
            tv.setIdTipoVeicolo(radioTipo.getCheckedRadioButtonId());
            RadioButton rd = (RadioButton) radioTipo.findViewById(radioTipo.getCheckedRadioButtonId());
            tv.setDescrizione(rd.getText().toString());
            if (veicolo.getVeicolo() == null) veicolo.setVeicolo(new Veicolo());
            veicolo.getVeicolo().setTipoMezzo(tv);
        }
        if (cb_AirbagEsplosi_si.isChecked())
            veicolo.setAirBagEsplosi(true);
        else if (cb_AirbagEsplosi_no.isChecked())
            veicolo.setAirBagEsplosi(false);

        veicolo.setNumeroOccupantiRiferito(cb_R.isChecked());
        veicolo.setNumeroOccupantiVerificato(cb_V.isChecked());
        if (cb_carroAttrezzi_si.isChecked())
            veicolo.setTrasportoCarroattrezzi(true);
        else if (cb_carroAttrezzi_no.isChecked())
            veicolo.setTrasportoCarroattrezzi(false);
        if (cb_VeicoloSosta_si.isChecked()) {
            if (veicolo.getVeicolo() == null) veicolo.setVeicolo(new Veicolo());
            veicolo.getVeicolo().setVeicoloInSosta(true);
        } else if (cb_VeicoloSosta_no.isChecked()) {
            if (veicolo.getVeicolo() == null) veicolo.setVeicolo(new Veicolo());
            veicolo.getVeicolo().setVeicoloInSosta(false);
        }
        veicolo.setNumeroOccupanti(numeroOccupanti.getText() != null
                && !("").equalsIgnoreCase(numeroOccupanti.getText().toString())
                ? Integer.parseInt(numeroOccupanti.getText().toString()) : null);

        veicolo.setVeicolo(ve);
        this.dismiss();
        return veicolo;
    }

    public void addItemList(int index) {

        List<ElementoDanneggiato> eles = veicolo.getListaElementiDanneggiati();
        ElementoDanneggiato ele = new ElementoDanneggiato();
        ele.setCodiceElemento(index + "");
        eles.add(ele);
        veicolo.setListaElementiDanneggiati(eles);
        ada1.notifyDataSetChanged();
    }

    public void removeItemList(int index) {
        List<ElementoDanneggiato> eles = veicolo.getListaElementiDanneggiati();
        eles.remove(index);
        veicolo.setListaElementiDanneggiati(eles);
        try {
            ada1.notifyDataSetChanged();
        } catch (Exception e) {
        }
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