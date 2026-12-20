package com.org.sappPT.fragment;

import android.content.Context;
import android.content.Intent;
import android.net.Uri;
import android.os.Bundle;
import android.view.LayoutInflater;
import android.view.View;
import android.view.View.OnClickListener;
import android.view.ViewGroup;
import android.widget.AdapterView;
import android.widget.AdapterView.OnItemSelectedListener;
import android.widget.ArrayAdapter;
import android.widget.Button;
import android.widget.CheckBox;
import android.widget.CompoundButton;
import android.widget.CompoundButton.OnCheckedChangeListener;
import android.widget.EditText;
import android.widget.LinearLayout;
import android.widget.ListView;
import android.widget.RadioButton;
import android.widget.RadioGroup;
import android.widget.Spinner;
import android.widget.TextView;

import com.org.sappPT.R;
import com.org.sappPT.activity.moduli.ModuloSversamentoActivity;
import com.org.sappPT.db.DatabaseHelper;
import com.org.sappPT.entities.anagrafica.BaseAnagrafica;
import com.org.sappPT.entities.anagrafica.Rifiuto;
import com.org.sappPT.entities.anagrafica.ScaricoSegnaletica;
import com.org.sappPT.entities.anagrafica.Segnaletica;
import com.org.sappPT.entities.anagrafica.Veicolo;
import com.org.sappPT.entities.moduli.ModuloBase;
import com.org.sappPT.entities.moduli.ModuloSversamento;
import com.org.sappPT.eventlistner.OnSelectedItemEventListner;
import com.org.sappPT.list.adapter.SegnaleticaAdapter;
import com.org.sappPT.list.adapter.SimpleSpinnerAdapter;
import com.org.sappPT.listener.GPSTracker;
import com.org.sappPT.system.MySecurityApp;

import java.lang.reflect.Field;
import java.text.SimpleDateFormat;
import java.util.ArrayList;
import java.util.LinkedList;
import java.util.List;

public class InfoSversamentoFragment extends BaseFragment {
    List<Veicolo> listve = null;
    private List<Segnaletica> listSegnaletica = null;
    SegnaleticaAdapter adapter = null;
    private ListView lv;
    Context context;

    Double latitude, latitude2, longitude, longitude2;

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
    public View onCreateView(LayoutInflater inflater, ViewGroup container,
                             Bundle savedInstanceState) {
        View view = inflater.inflate(R.layout.info_sversamento, container, false);
        return view;
    }

    @Override
    public void bind(ModuloBase mb) {

        ModuloSversamento mt = (ModuloSversamento) mb;
        MySecurityApp appState = ((MySecurityApp) bm.getApplicationContext());
        //appState.setOperatoreMilano(true);

        if (mb.isNuovo()) {
            LinearLayout ll = (LinearLayout) bm.findViewById(R.id.ll_protocollo);
            ll.setVisibility(View.VISIBLE);
            ((EditText) bm.findViewById(R.id.txt_Protocollo)).setText(mt.getProtocollo() == null ? "" : mt.getProtocollo());
        }

        if (appState.isOperatoreMilano()) {

            ((LinearLayout) bm.findViewById(R.id.ll_segnaletica)).setVisibility(View.VISIBLE);

            if (mt.getFasePratica()) {
                LinearLayout ll_pratica = (LinearLayout) bm.findViewById(R.id.ll_pratica);
                ll_pratica.setVisibility(View.VISIBLE);

            } else if (mt.getFase4autCert()) {
                if (mt.getPraticaAnnulataCLO()) {
                    ((TextView) bm.findViewById(R.id.tv_praticaAnnullata)).setVisibility(View.VISIBLE);
                } else {
                    LinearLayout ll_fase3Milano = (LinearLayout) bm.findViewById(R.id.ll_faseAutoCert);
                    ll_fase3Milano.setVisibility(View.VISIBLE);
                }
            } else if (mt.getFase3Milano()) {
                if (mt.getPraticaAnnulataCLO()) {
                    ((TextView) bm.findViewById(R.id.tv_praticaAnnullata)).setVisibility(View.VISIBLE);
                } else {
                    LinearLayout ll_fase3Milano = (LinearLayout) bm.findViewById(R.id.ll_fase3Milano);
                    ll_fase3Milano.setVisibility(View.VISIBLE);
                }
            } else if (mt.getFase2()) {
                if (mt.getPraticaAnnulataCLO()) {
                    ((TextView) bm.findViewById(R.id.tv_praticaAnnullata)).setVisibility(View.VISIBLE);
                } else {
                    LinearLayout ll_fase2 = (LinearLayout) bm.findViewById(R.id.ll_fase2);
                    ll_fase2.setVisibility(View.VISIBLE);
                }
            } else if (mt.getFase1()) {
                if (appState.isOperatoreMilano()) {
                    LinearLayout ll_fase1 = (LinearLayout) bm.findViewById(R.id.ll_fase1);
                    ll_fase1.setVisibility(View.VISIBLE);
                } else {
                    LinearLayout ll_fase2 = (LinearLayout) bm.findViewById(R.id.ll_fase2);
                    ll_fase2.setVisibility(View.VISIBLE);
                }
            }
        } else {
            LinearLayout ll_pratica = (LinearLayout) bm.findViewById(R.id.ll_pratica);
            ll_pratica.setVisibility(View.VISIBLE);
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

        ((EditText) bm.findViewById(R.id.et_NomeCognome)).setText(mt.getAuto_NomeCognomeOper());
        ((EditText) bm.findViewById(R.id.et_luogoNascita)).setText(mt.getAuto_LuogoNascitaOper());

        if (mt.getAuto_DataNascitaOper() != null) {
            SimpleDateFormat sdf = new SimpleDateFormat("dd/MM/yyyy");
            ((EditText) bm.findViewById(R.id.dateDisplayNascita)).setText(sdf.format(mt.getAuto_DataNascitaOper()));
        }

        ((EditText) bm.findViewById(R.id.et_NomeCognomeConducente)).setText(mt.getAuto_NomeCognomeCond());
        ((EditText) bm.findViewById(R.id.et_Targa)).setText(mt.getAuto_TargaCond());
        ((EditText) bm.findViewById(R.id.et_LuogoIncidente)).setText(mt.getAuto_LuogoIncCond());
        ((EditText) bm.findViewById(R.id.et_ViaIncidente)).setText(mt.getAuto_ViaIncCond());
        if (mt.getAuto_DataIncCond() != null) {
            SimpleDateFormat sdf = new SimpleDateFormat("dd/MM/yyyy");
            ((EditText) bm.findViewById(R.id.dateDisplayIncidente)).setText(sdf.format(mt.getAuto_DataIncCond()));
        }

        //((CheckBox)bm.findViewById(R.id.cb_annullare)).setChecked(mt.getAnnullare()==null?false:mt.getAnnullare());
        ((EditText) bm.findViewById(R.id.lb_tipoDenominazioneChiamante)).setText(mt.getDenominazioneChiamante());
        ((EditText) bm.findViewById(R.id.lb_indirizzoChiamante)).setText(mt.getIndirizzoChiamante());
        ((EditText) bm.findViewById(R.id.lb_tipoChiamante)).setText(mt.getTipoChiamante());

        ((EditText) bm.findViewById(R.id.lb_pattuglia)).setText(mt.getCorpoInLoco());
        ((EditText) bm.findViewById(R.id.txt_comuneCorpoInLoco)).setText(mt.getComuneCorpoInLoco());
        ((EditText) bm.findViewById(R.id.txt_comuneCorpoVerbale)).setText(mt.getComuneCorpoVerbaleIntegrale());
        ((EditText) bm.findViewById(R.id.txt_corpoVerbale)).setText(mt.getCorpoVerbaleIntegrale());

        if (mt.getVeicoliIgnoti() != null)
            ((CheckBox) bm.findViewById(R.id.cb_veicoliIgnoti)).setChecked(mt.getVeicoliIgnoti());

        if (mt.getCorpoInLocoNonPresente() != null) {
            ((CheckBox) bm.findViewById(R.id.cb_CorpoInLocoNonPresente)).setChecked(mt.getCorpoInLocoNonPresente());
            ((EditText) bm.findViewById(R.id.lb_pattuglia)).setEnabled(!mt.getCorpoInLocoNonPresente());
            ((EditText) bm.findViewById(R.id.txt_comuneCorpoInLoco)).setEnabled(!mt.getCorpoInLocoNonPresente());
        }

        if (mt.getCorpoVerbaleIntegraleNonPresente() != null) {
            ((CheckBox) bm.findViewById(R.id.cb_CorpoVerbNonPresente)).setChecked(mt.getCorpoVerbaleIntegraleNonPresente());
            ((EditText) bm.findViewById(R.id.txt_comuneCorpoVerbale)).setEnabled(!mt.getCorpoInLocoNonPresente());
            ((EditText) bm.findViewById(R.id.txt_corpoVerbale)).setEnabled(!mt.getCorpoInLocoNonPresente());
        }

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

        if (mt.getIDCasualitaIncidente() != null)
            ((RadioGroup) bm.findViewById(R.id.radioFeriti)).check((mt.getIDCasualitaIncidente()) + 40);

        if (mt.getIDIncidenteGravita() != null)
            ((RadioGroup) bm.findViewById(R.id.radioIncGra)).check((mt.getIDIncidenteGravita()) + 60);

        ((EditText) bm.findViewById(R.id.note)).setText(mt.getNote());
        ((EditText) bm.findViewById(R.id.et_nomeScaricoSegn)).setText(mt.getNomeScarSegn());
        ((EditText) bm.findViewById(R.id.et_cognomeScaricoSegn)).setText(mt.getCognomeScarSegn());

        ((EditText) bm.findViewById(R.id.txtOperatore)).setText(mt.getCompilatoreModulo());
        if (mt.getVeicoliNonPresenti() != null)
            ((CheckBox) bm.findViewById(R.id.cb_veicoliNonPresenti)).setChecked(mt.getVeicoliNonPresenti());
        if (mt.getFotoNonPermesse() != null)
            ((CheckBox) bm.findViewById(R.id.cb_fotoNonPermesse)).setChecked(mt.getFotoNonPermesse());

        if (mt.getInfrastruttureDanneggiate() != null)
            ((CheckBox) bm.findViewById(R.id.cb_InfrastruttureDanneggiate)).setChecked(mt.getInfrastruttureDanneggiate());

        if (mt.getChiazza() != null)
            ((EditText) bm.findViewById(R.id.txt_liquidi_ChMq)).setText(mt.getChiazza().toString().replace(".", ","));

        if (mt.getStriscia() != null)
            ((EditText) bm.findViewById(R.id.txt_striscia_Ml)).setText(mt.getStriscia().toString().replace(".", ","));

        if (mt.getDetriti() != null)
            ((EditText) bm.findViewById(R.id.txt_Detriti_Mq)).setText(mt.getDetriti().toString().replace(".", ","));

        if (mt.getLiquidiUsati() != null)
            ((EditText) bm.findViewById(R.id.txt_Liquidi_lt)).setText(mt.getLiquidiUsati().toString().replace(".", ","));

        adapter.setOnSelectedItemEventListner(new OnSelectedItemEventListner() {
            @Override
            public void onSelect(ArrayAdapter<?> adapter, int position) {
                Intent i = new Intent(context, ModuloSversamentoActivity.class);
                Bundle bundle = new Bundle();
                //bundle.putString("protocollo", listScaricoSegnaletica.get(position).getDescrizione());
                i.putExtras(bundle);
                context.startActivity(i);
            }
        });

        List<Rifiuto> listaRif = new ArrayList<Rifiuto>();
        if (mt.getRifiutiPericolosi() != null && mt.getRifiutiPericolosi().size() > 0)
            listaRif.addAll(mt.getRifiutiPericolosi());
        if (mt.getRifiutiNonPericolosi() != null && mt.getRifiutiNonPericolosi().size() > 0)
            listaRif.addAll(mt.getRifiutiNonPericolosi());

        for (int i = 0; i < listaRif.size(); i++) {
            try {
                if (listaRif.get(i).getIDRifiuto() > -1
                        && listaRif.get(i).getQuantita() != null && listaRif.get(i).getQuantita() > 0) {
                    Field idEdit = R.id.class.getDeclaredField("txt_rifiuto_per_" + listaRif.get(i).getIDRifiuto());
                    int id = idEdit.getInt(null);
                    EditText editField = (EditText) bm.findViewById(id);
                    if (listaRif.get(i).getQuantita() != null) {
                        editField.setText(listaRif.get(i).getQuantita().toString().replace(".", ","));
                        editField.setEnabled(true);
                        idEdit = R.id.class.getDeclaredField("cb_rifiuto_p_" + listaRif.get(i).getIDRifiuto());
                        id = idEdit.getInt(null);
                        CheckBox chk = (CheckBox) bm.findViewById(id);
                        chk.setChecked(true);
                    }
                }
            } catch (NoSuchFieldException e) {
                e.printStackTrace();
            } catch (IllegalArgumentException e) {
                e.printStackTrace();
            } catch (IllegalAccessException e) {
                e.printStackTrace();
            }
        }

        if (mt.getScaricoSegnaleticaList().size() == 0 || mt.getScaricoSegnaleticaList() == null) {
            DatabaseHelper dbh = new DatabaseHelper(bm);
            listSegnaletica = new ArrayList<Segnaletica>();
            try {
                listSegnaletica = dbh.getAllSegnaletica();
            } catch (Exception e) {
            } finally {
                dbh.close();
            }

            List<ScaricoSegnaletica> ldsv = new LinkedList<ScaricoSegnaletica>();

            for (int i = 0; i < listSegnaletica.size(); i++) {
                ScaricoSegnaletica sca_segn = new ScaricoSegnaletica();
                sca_segn.setDescrizione(listSegnaletica.get(i).getDescrizione());
                sca_segn.setIDSegnaletica(listSegnaletica.get(i).getIDSegnaletica());
                sca_segn.setNumero(0);
                ldsv.add(sca_segn);
            }
            mt.setScaricoSegnaleticaList(ldsv);
        }

        lv = (ListView) bm.findViewById(R.id.lv_segnaletica);
        adapter = new SegnaleticaAdapter(this.getActivity(), R.layout.row_lv_segnaletica, mt.getScaricoSegnaleticaList());
        lv.setAdapter(adapter);

        super.bind(mb);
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

        ModuloSversamento mt = (ModuloSversamento) bm.getModulo();
        if (mt.getIDVeicoloFornitore() != null && mt.getIDVeicoloFornitore() != -1) {
            Integer pos = find(listve, mt.getIDVeicoloFornitore());
            if (pos != null && pos > -1)
                spVeicolo.setSelection(pos);
        }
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

        CheckBox chkCorpo = (CheckBox) bm.findViewById(R.id.cb_CorpoInLocoNonPresente);
        chkCorpo.setOnCheckedChangeListener(new OnCheckedChangeListener() {
            @Override
            public void onCheckedChanged(CompoundButton buttonView, boolean isChecked) {
                EditText editFieldCO = (EditText) bm.findViewById(R.id.lb_pattuglia);
                EditText editFieldCP = (EditText) bm.findViewById(R.id.txt_comuneCorpoInLoco);
                if (isChecked) {
                    editFieldCO.setText("");
                    editFieldCP.setText("");
                }
                editFieldCO.setEnabled(!isChecked);
                editFieldCP.setEnabled(!isChecked);
            }
        });

        chkCorpo = (CheckBox) bm.findViewById(R.id.cb_CorpoVerbNonPresente);
        chkCorpo.setOnCheckedChangeListener(new OnCheckedChangeListener() {
            @Override
            public void onCheckedChanged(CompoundButton buttonView, boolean isChecked) {
                EditText editFieldCO = (EditText) bm.findViewById(R.id.txt_comuneCorpoVerbale);
                EditText editFieldCP = (EditText) bm.findViewById(R.id.txt_corpoVerbale);
                if (isChecked) {
                    editFieldCO.setText("");
                    editFieldCP.setText("");
                }
                editFieldCO.setEnabled(!isChecked);
                editFieldCP.setEnabled(!isChecked);
            }
        });

        //*************VeicoliNonPresenti
        //*************CAI
        ((CheckBox) bm.findViewById(R.id.cb_veicoliNonPresenti)).setOnCheckedChangeListener(new OnCheckedChangeListener() {
            @Override
            public void onCheckedChanged(CompoundButton buttonView, boolean isChecked) {
                if (isChecked)
                    ((CheckBox) bm.findViewById(R.id.cb_veicoliIgnoti)).setChecked(false);
            }
        });

        ((CheckBox) bm.findViewById(R.id.cb_veicoliIgnoti)).setOnCheckedChangeListener(new OnCheckedChangeListener() {
            @Override
            public void onCheckedChanged(CompoundButton buttonView, boolean isChecked) {
                if (isChecked)
                    ((CheckBox) bm.findViewById(R.id.cb_veicoliNonPresenti)).setChecked(false);

            }
        });
        for (int i = 1; i <= 6; i++) {
            Field idEdit;
            try {
                idEdit = R.id.class.getDeclaredField("cb_rifiuto_p_" + i);
                int id = idEdit.getInt(null);
                CheckBox chk = (CheckBox) bm.findViewById(id);
                chk.setOnCheckedChangeListener(new OnCheckedChangeListener() {
                    @Override
                    public void onCheckedChanged(CompoundButton buttonView, boolean isChecked) {
                        try {
                            Field idEdit = R.id.class.getDeclaredField("txt_rifiuto_per_" + buttonView.getTag().toString());
                            int id = idEdit.getInt(null);
                            EditText editField = (EditText) bm.findViewById(id);
                            if (isChecked)
                                editField.setEnabled(true);
                            else {
                                editField.setEnabled(false);
                                editField.setText("0");
                            }
                        } catch (NoSuchFieldException e) {
                            e.printStackTrace();
                        } catch (IllegalArgumentException e) {
                            e.printStackTrace();
                        } catch (IllegalAccessException e) {
                            e.printStackTrace();
                        }
                    }
                });

            } catch (NoSuchFieldException e) {
                e.printStackTrace();
            } catch (IllegalArgumentException e) {
                e.printStackTrace();
            } catch (IllegalAccessException e) {
                e.printStackTrace();
            }
        }
    }

    @Override
    public void onActivityCreated(Bundle savedInstanceState) {
        super.onActivityCreated(savedInstanceState);
        //if(!isPostBack){

        MySecurityApp appState = ((MySecurityApp) bm.getApplicationContext());

        RadioGroup radio = (RadioGroup) bm.findViewById(R.id.radioMeteo);
        String[] arr = {getString(R.string.Sole), getString(R.string.meteo_nebbia), getString(R.string.meteo_grandine), getString(R.string.meteo_pioggia), getString(R.string.meteo_neve)};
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
        String[] arr1 = {getString(R.string.fondo_asciutto), getString(R.string.fondo_bagnato), getString(R.string.fondo_ghiacciato), getString(R.string.fondo_innevato)};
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

        radio = (RadioGroup) bm.findViewById(R.id.radioFeriti);
        String[] arr2 = {getString(R.string.NessunFerito), getString(R.string.Morti), getString(R.string.Feriti)};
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
        arr2 = null;

        radio = (RadioGroup) bm.findViewById(R.id.radioIncGra);
        String[] arr3 = {getString(R.string.si), getString(R.string.no), getString(R.string.NonLoSo)};
        if (radio.getChildCount() == 0)
            for (int i = 0; i < 3; i++) {
                RadioButton rb = new RadioButton(bm);
                rb.setButtonDrawable(R.drawable.radio_btn_selector);
                rb.setPadding(65, 0, 20, 0);
                rb.setTextSize(20);
                rb.setText(arr3[i]);
                rb.setId(i + 1 + 60);
                radio.addView(rb);
            }
        //}

        ModuloBase mb = bm.getModulo();
        ModuloSversamento mt = (ModuloSversamento) mb;

        if (mb.isNuovo()) {
            LinearLayout ll = (LinearLayout) bm.findViewById(R.id.ll_protocollo);
            ll.setVisibility(View.VISIBLE);
            ((EditText) bm.findViewById(R.id.txt_Protocollo)).setText(mt.getProtocollo() == null ? "" : mt.getProtocollo());
        }

        if (appState.isOperatoreMilano()) {
            ((LinearLayout) bm.findViewById(R.id.ll_segnaletica)).setVisibility(View.VISIBLE);

            if (mt.getFasePratica()) {
                LinearLayout ll_pratica = (LinearLayout) bm.findViewById(R.id.ll_pratica);
                ll_pratica.setVisibility(View.VISIBLE);
            } else if (mt.getFase4autCert()) {
                if (mt.getPraticaAnnulataCLO()) {
                    ((TextView) bm.findViewById(R.id.tv_praticaAnnullata)).setVisibility(View.VISIBLE);
                } else {
                    LinearLayout ll_fase3Milano = (LinearLayout) bm.findViewById(R.id.ll_faseAutoCert);
                    ll_fase3Milano.setVisibility(View.VISIBLE);
                }
            } else if (mt.getFase3Milano()) {
                if (mt.getPraticaAnnulataCLO()) {
                    ((TextView) bm.findViewById(R.id.tv_praticaAnnullata)).setVisibility(View.VISIBLE);
                } else {
                    LinearLayout ll_fase3Milano = (LinearLayout) bm.findViewById(R.id.ll_fase3Milano);
                    ll_fase3Milano.setVisibility(View.VISIBLE);
                }
            } else if (mt.getFase2()) {
                if (mt.getPraticaAnnulataCLO()) {
                    ((TextView) bm.findViewById(R.id.tv_praticaAnnullata)).setVisibility(View.VISIBLE);
                } else {
                    LinearLayout ll_fase2 = (LinearLayout) bm.findViewById(R.id.ll_fase2);
                    ll_fase2.setVisibility(View.VISIBLE);
                }
            } else if (mt.getFase1()) {

                if (appState.isOperatoreMilano()) {
                    LinearLayout ll_fase1 = (LinearLayout) bm.findViewById(R.id.ll_fase1);
                    ll_fase1.setVisibility(View.VISIBLE);
                    ;
                } else {
                    LinearLayout ll_fase2 = (LinearLayout) bm.findViewById(R.id.ll_fase2);
                    ll_fase2.setVisibility(View.VISIBLE);
                }
            }
        }
        else
        {
            LinearLayout ll_pratica = (LinearLayout) bm.findViewById(R.id.ll_pratica);
            ll_pratica.setVisibility(View.VISIBLE);
        }

        if (bm.edit) {
            if (((Button) bm.findViewById(R.id.bt_arrivoSulPosto)) != null)
                ((Button) bm.findViewById(R.id.bt_arrivoSulPosto)).setVisibility(View.GONE);

        } else {
            Button bt = ((Button) bm.findViewById(R.id.bt_arrivoSulPosto));
            ((ModuloSversamentoActivity) bm).setHandlertoButton(bt);
        }

        Button bt_fs1 = ((Button) bm.findViewById(R.id.bt_Fase1));
        ((ModuloSversamentoActivity) bm).setHandlertoButtonF1(bt_fs1);
        Button bt_fs2 = ((Button) bm.findViewById(R.id.bt_Fase2));
        ((ModuloSversamentoActivity) bm).setHandlertoButtonF2(bt_fs2);
        Button bt_fs3 = ((Button) bm.findViewById(R.id.bt_Fase3Milano));
        ((ModuloSversamentoActivity) bm).setHandlertoButtonF3(bt_fs3);
        Button bt_fsAutCert = ((Button) bm.findViewById(R.id.bt_FaseAutoCert));
        ((ModuloSversamentoActivity) bm).setHandlertoButtonFAutoCert(bt_fsAutCert);

        if (mt.getScaricoSegnaleticaList().size() == 0 || mt.getScaricoSegnaleticaList() == null) {
            DatabaseHelper dbh = new DatabaseHelper(bm);
            listSegnaletica = new ArrayList<Segnaletica>();
            try {
                listSegnaletica = dbh.getAllSegnaletica();
            } catch (Exception e) {
            } finally {
                dbh.close();
            }

            List<ScaricoSegnaletica> ldsv = new LinkedList<ScaricoSegnaletica>();

            for (int i = 0; i < listSegnaletica.size(); i++) {
                ScaricoSegnaletica sca_segn = new ScaricoSegnaletica();
                sca_segn.setDescrizione(listSegnaletica.get(i).getDescrizione());
                sca_segn.setIDSegnaletica(listSegnaletica.get(i).getIDSegnaletica());
                sca_segn.setNumero(0);
                ldsv.add(sca_segn);
            }
            mt.setScaricoSegnaleticaList(ldsv);
        }

        lv = (ListView) bm.findViewById(R.id.lv_segnaletica);
        adapter = new SegnaleticaAdapter(this.getActivity(), R.layout.row_lv_segnaletica, mt.getScaricoSegnaleticaList());
        lv.setAdapter(adapter);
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
        RadioGroup rdg = ((RadioGroup) bm.findViewById(R.id.radioMeteo));
        if (bm.getModulo().isNuovo() && editable) {
            ((Button) bm.findViewById(R.id.bt_dateDisplay)).setEnabled(editable);
            ((Button) bm.findViewById(R.id.bt_orarioDisplay)).setEnabled(editable);
            ((Button) bm.findViewById(R.id.bt_dateDisplay)).setVisibility(View.VISIBLE);
            ((Button) bm.findViewById(R.id.bt_orarioDisplay)).setVisibility(View.VISIBLE);
        }

        for (int i = 0; i < rdg.getChildCount(); i++) {
            RadioButton rb = (RadioButton) rdg.getChildAt(i);
            rb.setEnabled(editable);
        }

        rdg = ((RadioGroup) bm.findViewById(R.id.radioFondo));
        for (int i = 0; i < rdg.getChildCount(); i++) {
            RadioButton rb = (RadioButton) rdg.getChildAt(i);
            rb.setEnabled(editable);
        }

        rdg = ((RadioGroup) bm.findViewById(R.id.radioFeriti));
        for (int i = 0; i < rdg.getChildCount(); i++) {
            RadioButton rb = (RadioButton) rdg.getChildAt(i);
            rb.setEnabled(editable);
        }

        CheckBox chkn = ((CheckBox) bm.findViewById(R.id.cb_CorpoInLocoNonPresente));
        chkn.setEnabled(editable);
        ((EditText) bm.findViewById(R.id.lb_pattuglia)).setEnabled(editable & (!chkn.isChecked()));
        ((EditText) bm.findViewById(R.id.txt_comuneCorpoInLoco)).setEnabled(editable & (!chkn.isChecked()));
        chkn = ((CheckBox) bm.findViewById(R.id.cb_CorpoVerbNonPresente));
        chkn.setEnabled(editable);
        ((EditText) bm.findViewById(R.id.txt_comuneCorpoVerbale)).setEnabled(editable & (!chkn.isChecked()));
        ((EditText) bm.findViewById(R.id.txt_corpoVerbale)).setEnabled(editable & (!chkn.isChecked()));

        chkn = ((CheckBox) bm.findViewById(R.id.cb_veicoliIgnoti));
        chkn.setEnabled(editable);

        for (int i = 1; i <= 6; i++) {
            Field idEdit;
            try {
                idEdit = R.id.class.getDeclaredField("cb_rifiuto_p_" + i);
                int id = idEdit.getInt(null);
                CheckBox chk = (CheckBox) bm.findViewById(id);
                chk.setEnabled(editable);
                idEdit = R.id.class.getDeclaredField("txt_rifiuto_per_" + i);
                id = idEdit.getInt(null);
                EditText editField = (EditText) bm.findViewById(id);
                editField.setEnabled(editable && chk.isChecked());

            } catch (NoSuchFieldException e) {
                e.printStackTrace();
            } catch (IllegalArgumentException e) {
                e.printStackTrace();
            } catch (IllegalAccessException e) {
                e.printStackTrace();
            }
        }
        ((EditText) bm.findViewById(R.id.txt_liquidi_ChMq)).setEnabled(editable);
        ((EditText) bm.findViewById(R.id.txt_striscia_Ml)).setEnabled(editable);
        ((EditText) bm.findViewById(R.id.txt_Detriti_Mq)).setEnabled(editable);
        ((EditText) bm.findViewById(R.id.txt_Liquidi_lt)).setEnabled(editable);
        ((CheckBox) bm.findViewById(R.id.cb_fotoNonPermesse)).setEnabled(editable);
        ((CheckBox) bm.findViewById(R.id.cb_veicoliNonPresenti)).setEnabled(editable);
        ((CheckBox) bm.findViewById(R.id.cb_InfrastruttureDanneggiate)).setEnabled(editable);

        ((EditText) bm.findViewById(R.id.note)).setEnabled(editable);
        ((EditText) bm.findViewById(R.id.txtOperatore)).setEnabled(editable);
        ((Spinner) bm.findViewById(R.id.spVeicolo)).setEnabled(editable);

        rdg = ((RadioGroup) bm.findViewById(R.id.radioIncGra));
        for (int i = 0; i < rdg.getChildCount(); i++) {
            RadioButton rb = (RadioButton) rdg.getChildAt(i);
            rb.setEnabled(editable);
        }
    }

    @Override
    public ModuloBase save(ModuloBase mb) {
        ModuloSversamento modulo = (ModuloSversamento) mb;
        try {
            //AutoCert
            modulo.setAuto_NomeCognomeOper(((EditText) bm.findViewById(R.id.et_NomeCognome)).getText().toString());
            modulo.setAuto_LuogoNascitaOper(((EditText) bm.findViewById(R.id.et_luogoNascita)).getText().toString());

            if (((EditText) bm.findViewById(R.id.dateDisplayNascita)).getText().toString() != null
                    && !((EditText) bm.findViewById(R.id.dateDisplayNascita)).getText().toString().equalsIgnoreCase("")) {
                SimpleDateFormat sdf = new SimpleDateFormat("dd/MM/yyyy HH:mm");
                String data = ((EditText) bm.findViewById(R.id.dateDisplayNascita)).getText().toString();
                data += " 00:00";
                modulo.setAuto_DataNascitaOper(sdf.parse(data));
            }

            modulo.setAuto_NomeCognomeCond(((EditText) bm.findViewById(R.id.et_NomeCognomeConducente)).getText().toString());
            modulo.setAuto_TargaCond(((EditText) bm.findViewById(R.id.et_Targa)).getText().toString());
            modulo.setAuto_LuogoIncCond(((EditText) bm.findViewById(R.id.et_LuogoIncidente)).getText().toString());
            modulo.setAuto_ViaIncCond(((EditText) bm.findViewById(R.id.et_ViaIncidente)).getText().toString());
            if (((EditText) bm.findViewById(R.id.dateDisplayIncidente)).getText().toString() != null
                    && !((EditText) bm.findViewById(R.id.dateDisplayIncidente)).getText().toString().equalsIgnoreCase("")) {
                SimpleDateFormat sdf = new SimpleDateFormat("dd/MM/yyyy HH:mm");
                String data = ((EditText) bm.findViewById(R.id.dateDisplayIncidente)).getText().toString();
                data += " 00:00";
                modulo.setAuto_DataIncCond(sdf.parse(data));
            }
            //-----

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
            modulo.setCorpoInLoco(((EditText) bm.findViewById(R.id.lb_pattuglia)).getText().toString());
            modulo.setComuneCorpoInLoco(((EditText) bm.findViewById(R.id.txt_comuneCorpoInLoco)).getText().toString());
            modulo.setComuneCorpoVerbaleIntegrale(((EditText) bm.findViewById(R.id.txt_comuneCorpoVerbale)).getText().toString());
            modulo.setCorpoVerbaleIntegrale(((EditText) bm.findViewById(R.id.txt_corpoVerbale)).getText().toString());
            modulo.setCorpoInLocoNonPresente(((CheckBox) bm.findViewById(R.id.cb_CorpoInLocoNonPresente)).isChecked());
            modulo.setCorpoVerbaleIntegraleNonPresente(((CheckBox) bm.findViewById(R.id.cb_CorpoVerbNonPresente)).isChecked());
            modulo.setVeicoliIgnoti(((CheckBox) bm.findViewById(R.id.cb_veicoliIgnoti)).isChecked());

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

            radio = (RadioButton) bm.findViewById(R.id.radioFeriti).findViewById(((RadioGroup) bm.findViewById(R.id.radioFeriti)).getCheckedRadioButtonId());
            if (radio != null) {
                modulo.setIDCasualitaIncidente(radio.getId() - 40);
                modulo.setCasualitaIncidente(radio.getText().toString());
            }

            radio = (RadioButton) bm.findViewById(R.id.radioIncGra).findViewById(((RadioGroup) bm.findViewById(R.id.radioIncGra)).getCheckedRadioButtonId());
            if (radio != null) {
                modulo.setIDIncidenteGravita(radio.getId() - 60);
                modulo.setIncidenteGravita(radio.getText().toString());
            }

            modulo.setNote(((EditText) bm.findViewById(R.id.note)).getText().toString());
            modulo.setNomeScarSegn(((EditText) bm.findViewById(R.id.et_nomeScaricoSegn)).getText().toString());
            modulo.setCognomeScarSegn(((EditText) bm.findViewById(R.id.et_cognomeScaricoSegn)).getText().toString());

            modulo.setCompilatoreModulo(((EditText) bm.findViewById(R.id.txtOperatore)).getText().toString());
            modulo.setFotoNonPermesse(((CheckBox) bm.findViewById(R.id.cb_fotoNonPermesse)).isChecked());
            modulo.setVeicoliNonPresenti(((CheckBox) bm.findViewById(R.id.cb_veicoliNonPresenti)).isChecked());
            modulo.setInfrastruttureDanneggiate(((CheckBox) bm.findViewById(R.id.cb_InfrastruttureDanneggiate)).isChecked());

            Spinner spVeicolo = (Spinner) bm.findViewById(R.id.spVeicolo);
            if (listve.get(spVeicolo.getSelectedItemPosition()).getId() > 0)
                modulo.setIDVeicoloFornitore(listve.get(spVeicolo.getSelectedItemPosition()).getId());
            else
                modulo.setIDVeicoloFornitore(null);

            modulo.setRifiutiPericolosi(new ArrayList<Rifiuto>());
            modulo.setRifiutiNonPericolosi(new ArrayList<Rifiuto>());

            for (int i = 1; i <= 6; i++) {
                Field idEdit = R.id.class.getDeclaredField("txt_rifiuto_per_" + i);
                int id = idEdit.getInt(null);
                EditText editField = (EditText) bm.findViewById(id);
                idEdit = R.id.class.getDeclaredField("txt_rifiuto_per_" + i);
                if (!editField.getText().toString().equalsIgnoreCase("")) {
                    Rifiuto rf = new Rifiuto();
                    rf.setIDRifiuto(i);
                    rf.setQuantita(Float.parseFloat(editField.getText().toString().replace(",", ".")));
                    if ((i % 2) == 0)
                        modulo.getRifiutiPericolosi().add(rf);
                    else
                        modulo.getRifiutiNonPericolosi().add(rf);
                }
            }

            if (!((EditText) bm.findViewById(R.id.txt_liquidi_ChMq)).getText().toString().equals(""))
                modulo.setChiazza(Float.parseFloat(((EditText) bm.findViewById(R.id.txt_liquidi_ChMq)).getText().toString().replace(",", ".")));

            if (!((EditText) bm.findViewById(R.id.txt_striscia_Ml)).getText().toString().equals(""))
                modulo.setStriscia(Float.parseFloat(((EditText) bm.findViewById(R.id.txt_striscia_Ml)).getText().toString().replace(",", ".")));

            if (!((EditText) bm.findViewById(R.id.txt_Detriti_Mq)).getText().toString().equals(""))
                modulo.setDetriti(Float.parseFloat(((EditText) bm.findViewById(R.id.txt_Detriti_Mq)).getText().toString().replace(",", ".")));

            if (!((EditText) bm.findViewById(R.id.txt_Liquidi_lt)).getText().toString().equals(""))
                modulo.setLiquidiUsati(Float.parseFloat(((EditText) bm.findViewById(R.id.txt_Liquidi_lt)).getText().toString().replace(",", ".")));

        } catch (Exception ex) {

        }
        return super.save(mb);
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
}