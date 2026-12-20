package com.org.sappPT.fragment;

import android.content.Intent;
import android.net.Uri;
import android.os.Bundle;
import android.view.LayoutInflater;
import android.view.View;
import android.view.View.OnClickListener;
import android.view.ViewGroup;
import android.widget.AdapterView;
import android.widget.AdapterView.OnItemSelectedListener;
import android.widget.Button;
import android.widget.CheckBox;
import android.widget.CompoundButton;
import android.widget.CompoundButton.OnCheckedChangeListener;
import android.widget.EditText;
import android.widget.LinearLayout;
import android.widget.RadioButton;
import android.widget.RadioGroup;
import android.widget.Spinner;

import com.org.sappPT.R;
import com.org.sappPT.activity.moduli.ModuloTrasparenzaActivity;
import com.org.sappPT.db.DatabaseHelper;
import com.org.sappPT.entities.anagrafica.BaseAnagrafica;
import com.org.sappPT.entities.anagrafica.Veicolo;
import com.org.sappPT.entities.moduli.ModuloBase;
import com.org.sappPT.entities.moduli.ModuloTrasparenza;
import com.org.sappPT.list.adapter.SimpleSpinnerAdapter;
import com.org.sappPT.listener.GPSTracker;
import com.org.sappPT.system.MySecurityApp;

import java.text.SimpleDateFormat;
import java.util.ArrayList;
import java.util.List;

public class InfoTrasparenzaFragment extends BaseFragment {

    List<Veicolo> listve = null;

    @Override
    protected String getName() {

        return "Info";
    }

    @Override
    public void onCreate(Bundle savedInstanceState) {
        super.onCreate(savedInstanceState);

        if (!bm.hash.containsKey("info"))
            bm.hash.put("info", this);
    }

    @Override
    public void onStart() {
        DatabaseHelper dbh = new DatabaseHelper(bm);
        listve = new ArrayList<Veicolo>();
        try {
            listve = dbh.getAllVeicolo();
            Veicolo ve = new Veicolo();
            ve.setID(0);
            ve.setTarga("");
            ve.setMarca("");
            listve.add(0, ve);
        } catch (Exception e) {
        } finally {
            dbh.close();
        }
        super.onStart();
        Spinner spVeicolo = (Spinner) bm.findViewById(R.id.spVeicolo);
        SimpleSpinnerAdapter adapterM = new SimpleSpinnerAdapter(new ArrayList<BaseAnagrafica>(listve), bm);
        spVeicolo.setAdapter(adapterM);
        spVeicolo.setOnItemSelectedListener(new OnItemSelectedListener() {
            @Override
            public void onItemSelected(AdapterView<?> arg0, View arg1,
                                       int arg2, long arg3) {
                save(bm.getModulo());
            }

            @Override
            public void onNothingSelected(AdapterView<?> arg0) {
            }
        });

        ModuloTrasparenza mt = (ModuloTrasparenza) bm.getModulo();
        if (mt.getIDVeicoloFornitore() != null && mt.getIDVeicoloFornitore() != -1) {
            Integer pos = find(listve, mt.getIDVeicoloFornitore());
            if (pos != null && pos > -1)
                spVeicolo.setSelection(pos);

        }

        /*********Set Event On Check**********************/

        //*************Annulla
            /* ((CheckBox)bm.findViewById(R.id.cb_annullare)).setOnCheckedChangeListener(new OnCheckedChangeListener() {
				@Override
				public void onCheckedChanged(CompoundButton buttonView, boolean isChecked) {
					if(isChecked){
						
						AlertDialog.Builder alertDialogBuilder = new AlertDialog.Builder(bm);
							alertDialogBuilder.setTitle("Attenzione!");
							alertDialogBuilder
								.setMessage("Sicuro di voler annullare la pratica sul posto?\n E' necessaria almeno una foto e la pratica non potrà essere recuperata")
								.setCancelable(false)
								.setPositiveButton("Ok",new DialogInterface.OnClickListener() {
									public void onClick(DialogInterface dialog,int id) {
										
										dialog.cancel();
									}
								  });
								AlertDialog alertDialog = alertDialogBuilder.create();
								alertDialog.show();
					}
				}
			});*/
        /*********Set Event On Check**********************/

        //*************CAI
        ((CheckBox) bm.findViewById(R.id.cb_cai_no)).setOnCheckedChangeListener(new OnCheckedChangeListener() {
            @Override
            public void onCheckedChanged(CompoundButton buttonView, boolean isChecked) {
                if (isChecked)
                    ((CheckBox) bm.findViewById(R.id.cb_cai_si)).setChecked(false);
            }
        });

        ((CheckBox) bm.findViewById(R.id.cb_cai_si)).setOnCheckedChangeListener(new OnCheckedChangeListener() {
            @Override
            public void onCheckedChanged(CompoundButton buttonView, boolean isChecked) {
                if (isChecked)
                    ((CheckBox) bm.findViewById(R.id.cb_cai_no)).setChecked(false);

            }
        });

        //*********Morti
        ((CheckBox) bm.findViewById(R.id.cb_morti_si)).setOnCheckedChangeListener(new OnCheckedChangeListener() {
            @Override
            public void onCheckedChanged(CompoundButton buttonView, boolean isChecked) {
                if (isChecked) {
                    ((CheckBox) bm.findViewById(R.id.cb_morti_no)).setChecked(false);
                    ((EditText) bm.findViewById(R.id.numeroMorti)).setEnabled(true);
                }
            }
        });
        ((CheckBox) bm.findViewById(R.id.cb_morti_no)).setOnCheckedChangeListener(new OnCheckedChangeListener() {
            @Override
            public void onCheckedChanged(CompoundButton buttonView, boolean isChecked) {
                if (isChecked) {
                    ((CheckBox) bm.findViewById(R.id.cb_morti_si)).setChecked(false);
                    ((EditText) bm.findViewById(R.id.numeroMorti)).setText("0");
                    ((EditText) bm.findViewById(R.id.numeroMorti)).setEnabled(false);
                }
            }
        });

        //**********Feriti
        ((CheckBox) bm.findViewById(R.id.cb_feriti_si)).setOnCheckedChangeListener(new OnCheckedChangeListener() {
            @Override
            public void onCheckedChanged(CompoundButton buttonView, boolean isChecked) {
                if (isChecked) {
                    ((CheckBox) bm.findViewById(R.id.cb_feriti_no)).setChecked(false);
                    ((EditText) bm.findViewById(R.id.numeroFeriti)).setEnabled(true);
                }
            }
        });
        ((CheckBox) bm.findViewById(R.id.cb_feriti_no)).setOnCheckedChangeListener(new OnCheckedChangeListener() {
            @Override
            public void onCheckedChanged(CompoundButton buttonView, boolean isChecked) {
                if (isChecked) {
                    ((CheckBox) bm.findViewById(R.id.cb_feriti_si)).setChecked(false);
                    ((EditText) bm.findViewById(R.id.numeroFeriti)).setText("0");
                    ((EditText) bm.findViewById(R.id.numeroFeriti)).setEnabled(false);
                }
            }
        });

        //**********Pedoni
        ((CheckBox) bm.findViewById(R.id.cb_pedoni_si)).setOnCheckedChangeListener(new OnCheckedChangeListener() {
            @Override
            public void onCheckedChanged(CompoundButton buttonView, boolean isChecked) {
                if (isChecked) {
                    ((CheckBox) bm.findViewById(R.id.cb_pedoni_no)).setChecked(false);
                    ((EditText) bm.findViewById(R.id.numeroPedoni)).setEnabled(true);
                }
            }
        });
        ((CheckBox) bm.findViewById(R.id.cb_pedoni_no)).setOnCheckedChangeListener(new OnCheckedChangeListener() {
            @Override
            public void onCheckedChanged(CompoundButton buttonView, boolean isChecked) {
                if (isChecked) {
                    ((CheckBox) bm.findViewById(R.id.cb_pedoni_si)).setChecked(false);
                    ((EditText) bm.findViewById(R.id.numeroPedoni)).setText("0");
                    ((EditText) bm.findViewById(R.id.numeroPedoni)).setEnabled(false);
                }
            }
        });

        //**********Pertinenze
        ((CheckBox) bm.findViewById(R.id.cb_pert_dan_si)).setOnCheckedChangeListener(new OnCheckedChangeListener() {
            @Override
            public void onCheckedChanged(CompoundButton buttonView, boolean isChecked) {
                if (isChecked) {
                    ((CheckBox) bm.findViewById(R.id.cb_pert_dan_no)).setChecked(false);
                }
            }
        });
        ((CheckBox) bm.findViewById(R.id.cb_pert_dan_no)).setOnCheckedChangeListener(new OnCheckedChangeListener() {
            @Override
            public void onCheckedChanged(CompoundButton buttonView, boolean isChecked) {
                if (isChecked) {
                    ((CheckBox) bm.findViewById(R.id.cb_pert_dan_si)).setChecked(false);
                }
            }
        });

        //**********Testimoni
        ((CheckBox) bm.findViewById(R.id.cb_pre_tes_si)).setOnCheckedChangeListener(new OnCheckedChangeListener() {
            @Override
            public void onCheckedChanged(CompoundButton buttonView, boolean isChecked) {
                if (isChecked) {
                    ((CheckBox) bm.findViewById(R.id.cb_pre_tes_no)).setChecked(false);
                    ((EditText) bm.findViewById(R.id.numeroTestimoni)).setEnabled(true);
                    ((CheckBox) bm.findViewById(R.id.cb_V)).setEnabled(true);
                    ((CheckBox) bm.findViewById(R.id.cb_R)).setEnabled(true);
                }
            }
        });
        ((CheckBox) bm.findViewById(R.id.cb_pre_tes_no)).setOnCheckedChangeListener(new OnCheckedChangeListener() {
            @Override
            public void onCheckedChanged(CompoundButton buttonView, boolean isChecked) {
                if (isChecked) {
                    ((CheckBox) bm.findViewById(R.id.cb_pre_tes_si)).setChecked(false);
                    ((EditText) bm.findViewById(R.id.numeroTestimoni)).setText("0");
                    ((EditText) bm.findViewById(R.id.numeroTestimoni)).setEnabled(false);
                    ((CheckBox) bm.findViewById(R.id.cb_V)).setEnabled(false);
                    ((CheckBox) bm.findViewById(R.id.cb_R)).setEnabled(false);
                }
            }
        });

        ((CheckBox) bm.findViewById(R.id.cb_R)).setOnCheckedChangeListener(new OnCheckedChangeListener() {
            @Override
            public void onCheckedChanged(CompoundButton buttonView, boolean isChecked) {
                if (isChecked)
                    ((CheckBox) bm.findViewById(R.id.cb_V)).setChecked(false);
            }
        });

        ((CheckBox) bm.findViewById(R.id.cb_V)).setOnCheckedChangeListener(new OnCheckedChangeListener() {
            @Override
            public void onCheckedChanged(CompoundButton buttonView, boolean isChecked) {
                if (isChecked)
                    ((CheckBox) bm.findViewById(R.id.cb_R)).setChecked(false);

            }
        });
        /********************THE END*********************/
    }

    @Override
    public ModuloBase save(ModuloBase mb) {
        ModuloTrasparenza modulo = (ModuloTrasparenza) mb;
        try {
            if (((EditText) bm.findViewById(R.id.dateDisplay)).getText().toString() != null
                    && !((EditText) bm.findViewById(R.id.dateDisplay)).getText().toString().equalsIgnoreCase("")) {
                SimpleDateFormat sdf = new SimpleDateFormat("dd/MM/yyyy HH:mm");
                String data = ((EditText) bm.findViewById(R.id.dateDisplay)).getText().toString();
                if (((EditText) bm.findViewById(R.id.orarioDisplay)).getText().toString() != null
                        && !((EditText) bm.findViewById(R.id.orarioDisplay)).getText().toString().equalsIgnoreCase(""))
                    data += " " + ((EditText) bm.findViewById(R.id.orarioDisplay)).getText().toString();
                else data += " 00:00";
                modulo.setDataIncidente(sdf.parse(data));

            }

            if (modulo.isNuovo()) {
                modulo.setProtocollo(((EditText) bm.findViewById(R.id.txt_Protocollo)).getText().toString());
            }
            //modulo.setAnnullare(((CheckBox)bm.findViewById(R.id.cb_annullare)).isChecked());
            modulo.setIndirizzoIncidente(((EditText) bm.findViewById(R.id.txt_tipoDenominazioneIncidente)).getText().toString());
            modulo.setComuneIncidente(((EditText) bm.findViewById(R.id.txt_comuneIncidente)).getText().toString());
            modulo.setProvinciaIncidente(((EditText) bm.findViewById(R.id.txt_provinciaIncidente)).getText().toString());
            RadioButton radio = (RadioButton) bm.findViewById(R.id.radioMeteo).findViewById(((RadioGroup) bm.findViewById(R.id.radioMeteo)).getCheckedRadioButtonId());
            if (radio != null) {
                modulo.setIDMeteo(radio.getId() - 20);
                modulo.setMeteo(radio.getText().toString());
            }
            radio = (RadioButton) bm.findViewById(R.id.radioFondo).findViewById(((RadioGroup) bm.findViewById(R.id.radioFondo)).getCheckedRadioButtonId());
            if (radio != null) {
                modulo.setIDFondoStradale(radio.getId() - 30);
                modulo.setFondoStradale(radio.getText().toString());
            }
            if (((CheckBox) bm.findViewById(R.id.cb_pert_dan_si)).isChecked())
                modulo.setPertinenzeDanneggiate(true);
            else if (((CheckBox) bm.findViewById(R.id.cb_pert_dan_no)).isChecked())
                modulo.setPertinenzeDanneggiate(false);

            if (((CheckBox) bm.findViewById(R.id.cb_pre_tes_si)).isChecked())
                modulo.setPresenzaTestimoni(true);
            else if (((CheckBox) bm.findViewById(R.id.cb_pre_tes_no)).isChecked())
                modulo.setPresenzaTestimoni(false);

            modulo.setPresenzaTestimoniVerificata(((CheckBox) bm.findViewById(R.id.cb_V)).isChecked());
            modulo.setPresenzaTestimoniRiferita(((CheckBox) bm.findViewById(R.id.cb_R)).isChecked());
            if (((EditText) bm.findViewById(R.id.numeroTestimoni)).getText().toString() != null
                    && !((EditText) bm.findViewById(R.id.numeroTestimoni)).getText().toString().equalsIgnoreCase(""))
                modulo.setNumeroTestimoni(Integer.parseInt(((EditText) bm.findViewById(R.id.numeroTestimoni)).getText().toString()));

            if (((CheckBox) bm.findViewById(R.id.cb_pedoni_si)).isChecked())
                modulo.setPedoni(true);
            else if (((CheckBox) bm.findViewById(R.id.cb_pedoni_no)).isChecked())
                modulo.setPedoni(false);

            if (((EditText) bm.findViewById(R.id.numeroPedoni)).getText().toString() != null
                    && !((EditText) bm.findViewById(R.id.numeroPedoni)).getText().toString().equalsIgnoreCase(""))
                modulo.setNumeroPedoni(Integer.parseInt(((EditText) bm.findViewById(R.id.numeroPedoni)).getText().toString()));

            if (((CheckBox) bm.findViewById(R.id.cb_feriti_si)).isChecked())
                modulo.setFeriti(true);
            else if (((CheckBox) bm.findViewById(R.id.cb_feriti_no)).isChecked())
                modulo.setFeriti(false);

            if (((EditText) bm.findViewById(R.id.numeroFeriti)).getText().toString() != null
                    && !((EditText) bm.findViewById(R.id.numeroFeriti)).getText().toString().equalsIgnoreCase(""))
                modulo.setNumeroFeriti(Integer.parseInt(((EditText) bm.findViewById(R.id.numeroFeriti)).getText().toString()));
            if (((CheckBox) bm.findViewById(R.id.cb_morti_si)).isChecked())
                modulo.setMorti(true);
            else if (((CheckBox) bm.findViewById(R.id.cb_morti_no)).isChecked())
                modulo.setMorti(false);

            if (((EditText) bm.findViewById(R.id.numeroMorti)).getText().toString() != null
                    && !((EditText) bm.findViewById(R.id.numeroMorti)).getText().toString().equalsIgnoreCase(""))
                modulo.setNumeroMorti(Integer.parseInt(((EditText) bm.findViewById(R.id.numeroMorti)).getText().toString()));

            if (((CheckBox) bm.findViewById(R.id.cb_cai_si)).isChecked())
                modulo.setCAI(true);
            else if (((CheckBox) bm.findViewById(R.id.cb_cai_no)).isChecked())
                modulo.setCAI(false);

            modulo.setIDGravitaIncidente(((RadioGroup) bm.findViewById(R.id.radioGraInc)).getCheckedRadioButtonId() - 40);
            modulo.setNote(((EditText) bm.findViewById(R.id.note)).getText().toString());
            modulo.setCompilatoreModulo(((EditText) bm.findViewById(R.id.txtOperatore)).getText().toString());
            modulo.setNoFotoCorpo(((CheckBox) bm.findViewById(R.id.cb_fotoNoCorpo)).isChecked());
            modulo.setNoFotoCittadino(((CheckBox) bm.findViewById(R.id.cb_fotoNoCittadino)).isChecked());
            modulo.setCorpoInLoco(((EditText) bm.findViewById(R.id.lb_pattuglia)).getText().toString());

            Spinner spVeicolo = (Spinner) bm.findViewById(R.id.spVeicolo);
            if (listve.get(spVeicolo.getSelectedItemPosition()).getId() > 0)
                modulo.setIDVeicoloFornitore(listve.get(spVeicolo.getSelectedItemPosition()).getId());
            else
                modulo.setIDVeicoloFornitore(null);

        } catch (Exception ex) {

        }
        return super.save(mb);
    }
    Double latitude, latitude2, longitude, longitude2;

    @Override
    public void bind(ModuloBase mb) {

        ModuloTrasparenza mt = (ModuloTrasparenza) mb;
        if (mb.isNuovo()) {
            LinearLayout ll = (LinearLayout) bm.findViewById(R.id.ll_protocollo);
            ll.setVisibility(View.VISIBLE);
            ((EditText) bm.findViewById(R.id.txt_Protocollo)).setText(mt.getProtocollo() == null ? "" : mt.getProtocollo());
        }

        Button bt = ((Button) bm.findViewById(R.id.bt_vaia));
        if (mt.getLatitudine() != null && mt.getLongitudine() != null) {
            ((EditText) bm.findViewById(R.id.txt_Coordinate)).setText(mt.getLatitudine() + "," + mt.getLongitudine());
            GPSTracker gps = new GPSTracker(bm);

            // check if GPS enabled
            if (gps.canGetLocation()) {
                latitude = gps.getLatitude();
                longitude = gps.getLongitude();

                latitude2 = mt.getLatitudine();
                longitude2 = mt.getLongitudine();
                bt.setOnClickListener(new OnClickListener() {

                    @Override
                    public void onClick(View v) {
                        final Intent intent = new Intent(Intent.ACTION_VIEW, Uri.parse("http://maps.google.com/maps?" + "saddr=" + latitude + "," + longitude + "&daddr=" + latitude2 + "," + longitude2));
                        intent.setClassName("com.google.android.apps.maps", "com.google.android.maps.MapsActivity");
                        startActivity(intent);

                    }
                });
            }
        }
        //((CheckBox)bm.findViewById(R.id.cb_annullare)).setChecked(mt.getAnnullare()==null?false:mt.getAnnullare());
        ((EditText) bm.findViewById(R.id.lb_tipoDenominazioneChiamante)).setText(mt.getDenominazioneChiamante());
        ((EditText) bm.findViewById(R.id.lb_indirizzoChiamante)).setText(mt.getIndirizzoChiamante());
        ((EditText) bm.findViewById(R.id.lb_tipoChiamante)).setText(mt.getTipoChiamante());

        ((EditText) bm.findViewById(R.id.lb_pattuglia)).setText(mt.getCorpoInLoco());
        if (mt.getDataIncidente() != null) {
            SimpleDateFormat sdf = new SimpleDateFormat("dd/MM/yyyy");
            ((EditText) bm.findViewById(R.id.dateDisplay)).setText(sdf.format(mt.getDataIncidente()));
            sdf = new SimpleDateFormat("HH:mm");
            ((EditText) bm.findViewById(R.id.orarioDisplay)).setText(sdf.format(mt.getDataIncidente()));
        }

        ((EditText) bm.findViewById(R.id.txt_tipoDenominazioneIncidente)).setText(mt.getIndirizzoIncidente());
        ((EditText) bm.findViewById(R.id.txt_comuneIncidente)).setText(mt.getComuneIncidente());
        ((EditText) bm.findViewById(R.id.txt_provinciaIncidente)).setText(mt.getProvinciaIncidente());
        if (mt.getIDMeteo() != null)
            ((RadioGroup) bm.findViewById(R.id.radioMeteo)).check((mt.getIDMeteo()) + 20);
        if (mt.getIDFondoStradale() != null)
            ((RadioGroup) bm.findViewById(R.id.radioFondo)).check((mt.getIDFondoStradale()) + 30);
        if (mt.isPertinenzeDanneggiate() != null && mt.isPertinenzeDanneggiate())
            ((CheckBox) bm.findViewById(R.id.cb_pert_dan_si)).setChecked(true);
        else if (mt.isPertinenzeDanneggiate() != null)
            ((CheckBox) bm.findViewById(R.id.cb_pert_dan_no)).setChecked(true);

        if (mt.isPresenzaTestimoni() != null && mt.isPresenzaTestimoni()) {
            ((CheckBox) bm.findViewById(R.id.cb_pre_tes_si)).setChecked(true);
            ((EditText) bm.findViewById(R.id.numeroTestimoni)).setEnabled(true);
        } else if (mt.isPresenzaTestimoni() != null)
            ((CheckBox) bm.findViewById(R.id.cb_pre_tes_no)).setChecked(true);

        if (mt.isPresenzaTestimoniVerificata() != null)
            ((CheckBox) bm.findViewById(R.id.cb_V)).setChecked(mt.isPresenzaTestimoniVerificata());
        if (mt.isPresenzaTestimoniRiferita() != null)
            ((CheckBox) bm.findViewById(R.id.cb_R)).setChecked(mt.isPresenzaTestimoniRiferita());
        if (mt.getNumeroTestimoni() != null)
            ((EditText) bm.findViewById(R.id.numeroTestimoni)).setText(mt.getNumeroTestimoni().toString());

        if (mt.isPedoni() != null && mt.isPedoni()) {
            ((CheckBox) bm.findViewById(R.id.cb_pedoni_si)).setChecked(true);
            ((EditText) bm.findViewById(R.id.numeroPedoni)).setEnabled(true);
        } else if (mt.isPedoni() != null)
            ((CheckBox) bm.findViewById(R.id.cb_pedoni_no)).setChecked(true);
        if (mt.getNumeroPedoni() != null)
            ((EditText) bm.findViewById(R.id.numeroPedoni)).setText(mt.getNumeroPedoni().toString());

        if (mt.isFeriti() != null && mt.isFeriti()) {
            ((CheckBox) bm.findViewById(R.id.cb_feriti_si)).setChecked(true);
            ((EditText) bm.findViewById(R.id.numeroFeriti)).setEnabled(true);
        } else if (mt.isFeriti() != null)
            ((CheckBox) bm.findViewById(R.id.cb_feriti_no)).setChecked(true);

        if (mt.getNumeroFeriti() != null)
            ((EditText) bm.findViewById(R.id.numeroFeriti)).setText(mt.getNumeroFeriti().toString());

        if (mt.isMorti() != null && mt.isMorti()) {
            ((CheckBox) bm.findViewById(R.id.cb_morti_si)).setChecked(true);
            ((EditText) bm.findViewById(R.id.numeroMorti)).setEnabled(true);
        } else if (mt.isMorti() != null)
            ((CheckBox) bm.findViewById(R.id.cb_morti_no)).setChecked(true);
        if (mt.getNumeroMorti() != null)
            ((EditText) bm.findViewById(R.id.numeroMorti)).setText(mt.getNumeroMorti().toString());
        if (mt.isCAI() != null && mt.isCAI())
            ((CheckBox) bm.findViewById(R.id.cb_cai_si)).setChecked(true);
        else if (mt.isCAI() != null)
            ((CheckBox) bm.findViewById(R.id.cb_cai_no)).setChecked(true);
        if (mt.getIDGravitaIncidente() != null)
            ((RadioGroup) bm.findViewById(R.id.radioGraInc)).check((mt.getIDGravitaIncidente()) + 40);
        ((EditText) bm.findViewById(R.id.note)).setText(mt.getNote());
        MySecurityApp appState = ((MySecurityApp) bm.getApplicationContext());
        //((EditText)bm.findViewById(R.id.txtOperatore)).setText((appState.getOperatore()!=null?appState.getOperatore().getDescrizione():mt.getCompilatoreModulo()));
        ((EditText) bm.findViewById(R.id.txtOperatore)).setText(mt.getCompilatoreModulo());
        if (mt.isNoFotoCorpo() != null)
            ((CheckBox) bm.findViewById(R.id.cb_fotoNoCorpo)).setChecked(mt.isNoFotoCorpo());
        if (mt.isNoFotoCittadino() != null)
            ((CheckBox) bm.findViewById(R.id.cb_fotoNoCittadino)).setChecked(mt.isNoFotoCittadino());
        super.bind(mb);
    }

    @Override
    public void onActivityCreated(Bundle savedInstanceState) {
        super.onActivityCreated(savedInstanceState);
        //if(!isPostBack){
        RadioGroup radio = (RadioGroup) bm.findViewById(R.id.radioMeteo);
        String[] arr = {"Sole", "Nebbia", "Grandine", "Pioggia", "Neve"};
        if (radio.getChildCount() == 0)
            for (int i = 0; i < 5; i++) {
                RadioButton rb = new RadioButton(bm);
                rb.setButtonDrawable(R.drawable.radio_btn_selector);
                rb.setPadding(65, 0, 20, 0);
                rb.setTextSize(20);
                rb.setText(arr[i]);
                rb.setId(i + 1 + 20);
                radio.addView(rb);
            }
        arr = null;
        radio = (RadioGroup) bm.findViewById(R.id.radioFondo);
        String[] arr1 = {"Asciutto", "Bagnato", "Ghiacciato", "Innevato"};
        if (radio.getChildCount() == 0)
            for (int i = 0; i < 4; i++) {
                RadioButton rb = new RadioButton(bm);
                rb.setButtonDrawable(R.drawable.radio_btn_selector);
                rb.setPadding(65, 0, 20, 0);
                rb.setTextSize(20);
                rb.setText(arr1[i]);
                rb.setId(i + 1 + 30);
                radio.addView(rb);
            }
        arr1 = null;
        radio = (RadioGroup) bm.findViewById(R.id.radioGraInc);
        String[] arr2 = {"Lieve", "Medio", "Grave"};
        if (radio.getChildCount() == 0)
            for (int i = 0; i < 3; i++) {
                RadioButton rb = new RadioButton(bm);
                rb.setButtonDrawable(R.drawable.radio_btn_selector);
                rb.setPadding(65, 0, 20, 0);
                rb.setTextSize(20);
                rb.setText(arr2[i]);
                rb.setId(i + 1 + 40);
                radio.addView(rb);
            }
        //bind(bm.getModulo());
        //}

        if (bm.edit) {
            if (((Button) bm.findViewById(R.id.bt_arrivoSulPosto)) != null)
                ((Button) bm.findViewById(R.id.bt_arrivoSulPosto)).setVisibility(View.GONE);
        } else {
            Button bt = ((Button) bm.findViewById(R.id.bt_arrivoSulPosto));
            ((ModuloTrasparenzaActivity) bm).setHandlertoButton(bt);
        }
    }

    @Override
    public View onCreateView(LayoutInflater inflater, ViewGroup container,
                             Bundle savedInstanceState) {
        View view = inflater.inflate(R.layout.info_trasparenza, container, false);
        return view;
    }

    @Override
    public void setEditable(boolean editable) {
        ((Button) bm.findViewById(R.id.bt_arrivoSulPosto)).setVisibility(editable ? View.GONE : View.VISIBLE);
        //( (Button)bm.findViewById(R.id.cb_annullare)).setVisibility(!editable?View.GONE:View.VISIBLE);
        ((Button) bm.findViewById(R.id.bt_dateDisplay)).setEnabled(editable);
        ((Button) bm.findViewById(R.id.bt_orarioDisplay)).setEnabled(editable);
        ((EditText) bm.findViewById(R.id.txt_tipoDenominazioneIncidente)).setEnabled(editable);
        ((EditText) bm.findViewById(R.id.txt_comuneIncidente)).setEnabled(editable);
        ((EditText) bm.findViewById(R.id.txt_provinciaIncidente)).setEnabled(editable);
        if (bm.getModulo().isNuovo() && editable) {
            ((Button) bm.findViewById(R.id.bt_dateDisplay)).setEnabled(editable);
            ((Button) bm.findViewById(R.id.bt_orarioDisplay)).setEnabled(editable);
            ((Button) bm.findViewById(R.id.bt_dateDisplay)).setVisibility(View.VISIBLE);
            ((Button) bm.findViewById(R.id.bt_orarioDisplay)).setVisibility(View.VISIBLE);
        }

        RadioGroup rdg = ((RadioGroup) bm.findViewById(R.id.radioMeteo));
        for (int i = 0; i < rdg.getChildCount(); i++) {
            RadioButton rb = (RadioButton) rdg.getChildAt(i);
            rb.setEnabled(editable);
        }

        rdg = ((RadioGroup) bm.findViewById(R.id.radioFondo));
        for (int i = 0; i < rdg.getChildCount(); i++) {
            RadioButton rb = (RadioButton) rdg.getChildAt(i);
            rb.setEnabled(editable);
        }
        ((CheckBox) bm.findViewById(R.id.cb_pert_dan_si)).setEnabled(editable);
        ((CheckBox) bm.findViewById(R.id.cb_pert_dan_no)).setEnabled(editable);
        ((CheckBox) bm.findViewById(R.id.cb_pre_tes_si)).setEnabled(editable);
        ((CheckBox) bm.findViewById(R.id.cb_pre_tes_no)).setEnabled(editable);
        ((CheckBox) bm.findViewById(R.id.cb_V)).setEnabled(editable);
        ((CheckBox) bm.findViewById(R.id.cb_R)).setEnabled(editable);
        //((EditText)bm.findViewById(R.id.numeroTestimoni)).setEnabled(editable);
        ((CheckBox) bm.findViewById(R.id.cb_pedoni_si)).setEnabled(editable);
        ((CheckBox) bm.findViewById(R.id.cb_pedoni_no)).setEnabled(editable);
        //((EditText)bm.findViewById(R.id.numeroPedoni)).setEnabled(editable);
        ((CheckBox) bm.findViewById(R.id.cb_feriti_si)).setEnabled(editable);
        ((CheckBox) bm.findViewById(R.id.cb_feriti_no)).setEnabled(editable);
        //((EditText)bm.findViewById(R.id.numeroFeriti)).setEnabled(editable);
        ((CheckBox) bm.findViewById(R.id.cb_morti_si)).setEnabled(editable);
        ((CheckBox) bm.findViewById(R.id.cb_morti_no)).setEnabled(editable);
        //((EditText)bm.findViewById(R.id.numeroMorti)).setEnabled(editable);
        ((CheckBox) bm.findViewById(R.id.cb_cai_si)).setEnabled(editable);
        ((CheckBox) bm.findViewById(R.id.cb_cai_no)).setEnabled(editable);

        rdg = ((RadioGroup) bm.findViewById(R.id.radioGraInc));
        for (int i = 0; i < rdg.getChildCount(); i++) {
            RadioButton rb = (RadioButton) rdg.getChildAt(i);
            rb.setEnabled(editable);
        }

        ((EditText) bm.findViewById(R.id.note)).setEnabled(editable);
    }

    public static int find(List<? extends BaseAnagrafica> coll, Integer id) {
        int i = 0;
        for (; i < coll.size(); i++) {
            BaseAnagrafica obj = coll.get(i);
            if (obj.getId() != null && id != null && obj.getId().equals(id))
                break;
        }
        return i;
    }
	
	/*final Intent intent = new Intent(Intent.ACTION_VIEW,Uri.parse("http://maps.google.com/maps?" + "saddr="+ latitude + "," + longitude + "&daddr=" + latitude + "," + longitude));
    intent.setClassName("com.google.android.apps.maps","com.google.android.maps.MapsActivity");
                        startActivity(intent);*/
}