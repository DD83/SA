package com.org.sappPT.activity.moduli;

import java.text.SimpleDateFormat;
import java.util.ArrayList;
import java.util.Calendar;
import java.util.Date;
import java.util.List;
import java.util.Locale;

import com.org.sappPT.R;
//import com.org.sappPT.entities.anagrafica.Veicolo;
//import com.org.sappPT.entities.anagrafica.VeicoloTrasparenza;
import com.org.sappPT.entities.moduli.DataCAI;
import com.org.sappPT.entities.moduli.ModuloCAI;
import com.org.sappPT.entities.moduli.VeicoloCAI;
import com.org.sappPT.eventlistner.OnCloseEventListner;

import android.app.AlertDialog;
import android.app.Dialog;
import android.content.Context;
import android.content.DialogInterface;
import android.content.Intent;
//import android.content.DialogInterface.OnKeyListener;
import android.graphics.Color;
import android.graphics.Typeface;
import android.net.ParseException;
//import android.util.SparseBooleanArray;
import android.text.format.DateFormat;
import android.view.Gravity;
import android.view.KeyEvent;
import android.view.LayoutInflater;
import android.view.View;
//import android.view.ViewGroup.LayoutParams;
import android.widget.ArrayAdapter;
import android.widget.Button;
import android.widget.CheckBox;
import android.widget.DatePicker;
import android.widget.EditText;
import android.widget.ImageButton;
import android.widget.LinearLayout;
import android.widget.ListView;
import android.widget.RadioButton;
import android.widget.RadioGroup;
import android.widget.ScrollView;
import android.widget.TabHost;
import android.widget.TextView;
import android.widget.TabHost.TabContentFactory;
import android.widget.TabHost.TabSpec;
import android.widget.TimePicker;

public class CAIDialog extends Dialog {
    //public static final int SIGNATURE_ACTIVITY = 1;
    private DataCAI cai;
    protected TabHost mTabHost;
    CAIDialog d;

    private ImageButton datePickerShowDialogButton;
    private ImageButton pickTimeShowDialogButton;

    private TextView displayData;
    private TextView displayTime;

    private int pHour;
    private int pMinute;

    private OnCloseEventListner onCloseEventListner;

    //private SimpleDateFormat timeFormatter;
    private SimpleDateFormat formatter;

    private ArrayList<String> appointmentVeiA;
    private ArrayAdapter<String> aaVeiA;
    private EditText ed_VeiA;
    private Button addButtonVeiA;
    private Button delButtonVeiA;
    private ListView listViewVeiA;

    private ArrayList<String> appointmentVeiB;
    private ArrayAdapter<String> aaVeiB;
    private EditText ed_VeiB;
    private Button addButtonVeiB;
    private Button delButtonVeiB;
    private ListView listViewVeiB;

    private EditText ed_Luogo;
    private RadioGroup rg_feriti;
    private RadioGroup rg_DanniVeicoli;
    private RadioGroup rg_DanniNoVeicoli;

    private EditText ed_CognomeA;
    private EditText ed_NomeA;
    private EditText ed_CFPIA;
    private EditText ed_IndirizzoA;
    private EditText ed_CAPA;
    private EditText ed_StatoA;
    private EditText ed_TelEmailA;
    private EditText ed_MarcaA;
    private EditText ed_TargaA;
    private EditText ed_ImmatricolazioneA;
    private EditText ed_TargaRA;
    private EditText ed_ImmatricolazioneRA;
    private EditText ed_DenominazioneA;
    private EditText ed_NumPolizzaA;
    private EditText ed_NumCartaVerdeA;
    private TextView tv_CertificatoDalA;
    private ImageButton dp_ShowDialogCertificatoDalA;
    private TextView tv_CertificatoAlA;
    private ImageButton dp_ShowDialogCertificatoAlA;
    private EditText ed_AgenziaA;
    private EditText ed_DenominazioneAgenziaA;
    private EditText ed_IndirizzoAgenziaA;
    private EditText ed_StatoAgenziaA;
    private EditText ed_TelEmailAgenziaA;
    private RadioGroup rgPolizzaDanniMaterialiA;
    private EditText ed_ConducenteCognomeA;
    private EditText ed_ConducenteNomeA;
    private TextView tv_ConducenteDataNascitaA;
    private ImageButton dp_ShowDialogDataNascitaA;
    private EditText ed_ConducenteCodiceFiscaleA;
    private EditText ed_ConducenteIndirizzoA;
    private EditText ed_ConducenteStatoA;
    private EditText ed_ConducenteTelEmailA;
    private EditText ed_ConducentePatenteA;
    private EditText ed_ConducenteCategoriaPatenteA;
    private TextView tv_ConducenteValiditaPatenteA;
    private ImageButton dp_ShowDialogValiditaA;
    private EditText ed_DanniVisibiliA;
    private EditText ed_OsservazioniA;

    private EditText ed_CognomeB;
    private EditText ed_NomeB;
    private EditText ed_CFPIB;
    private EditText ed_IndirizzoB;
    private EditText ed_CAPB;
    private EditText ed_StatoB;
    private EditText ed_TelEmailB;
    private EditText ed_MarcaB;
    private EditText ed_TargaB;
    private EditText ed_ImmatricolazioneB;
    private EditText ed_TargaRB;
    private EditText ed_ImmatricolazioneRB;
    private EditText ed_DenominazioneB;
    private EditText ed_NumPolizzaB;
    private EditText ed_NumCartaVerdeB;
    private TextView tv_CertificatoDalB;
    private ImageButton dp_ShowDialogCertificatoDalB;
    private TextView tv_CertificatoAlB;
    private ImageButton dp_ShowDialogCertificatoAlB;
    private EditText ed_AgenziaB;
    private EditText ed_DenominazioneAgenziaB;
    private EditText ed_IndirizzoAgenziaB;
    private EditText ed_StatoAgenziaB;
    private EditText ed_TelEmailAgenziaB;
    private RadioGroup rgPolizzaDanniMaterialiB;
    private EditText ed_ConducenteCognomeB;
    private EditText ed_ConducenteNomeB;
    private TextView tv_ConducenteDataNascitaB;
    private ImageButton dp_ShowDialogDataNascitaB;
    private EditText ed_ConducenteCodiceFiscaleB;
    private EditText ed_ConducenteIndirizzoB;
    private EditText ed_ConducenteStatoB;
    private EditText ed_ConducenteTelEmailB;
    private EditText ed_ConducentePatenteB;
    private EditText ed_ConducenteCategoriaPatenteB;
    private TextView tv_ConducenteValiditaPatenteB;
    private ImageButton dp_ShowDialogValiditaB;
    private EditText ed_DanniVisibiliB;
    private EditText ed_OsservazioniB;

    private CheckBox cb_FermataSostaA;
    private CheckBox cb_FermataSostaB;
    private CheckBox cb_RipartivaFA;
    private CheckBox cb_RipartivaFB;
    private CheckBox cb_StavaParcheggiandoA;
    private CheckBox cb_StavaParcheggiandoB;
    private CheckBox cb_UscivaDaUnParcheggioA;
    private CheckBox cb_UscivaDaUnParcheggioB;
    private CheckBox cb_EntravaInParcheggioA;
    private CheckBox cb_EntravaInParcheggioB;
    private CheckBox cb_ImmettevaInUnaPiazzaRotativoA;
    private CheckBox cb_ImmettevaInUnaPiazzaRotativoB;
    private CheckBox cb_CircolavaInUnaPiazzaRotativoA;
    private CheckBox cb_CircolavaInUnaPiazzaRotativoB;
    private CheckBox cb_TamponavaA;
    private CheckBox cb_TamponavaB;
    private CheckBox cb_ProcedevaStessoVersoFilaDiversaA;
    private CheckBox cb_ProcedevaStessoVersoFilaDiversaB;
    private CheckBox cb_CambiavaFilaA;
    private CheckBox cb_CambiavaFilaB;
    private CheckBox cb_SorpassavaA;
    private CheckBox cb_SorpassavaB;
    private CheckBox cb_GiravaDestraA;
    private CheckBox cb_GiravaDestraB;
    private CheckBox cb_GiravaSinistraA;
    private CheckBox cb_GiravaSinistraB;
    private CheckBox cb_RetrocedevaA;
    private CheckBox cb_RetrocedevaB;
    private CheckBox cb_InvadevaSensoContrarioA;
    private CheckBox cb_InvadevaSensoContrarioB;
    private CheckBox cb_PrevenivaDaDestraA;
    private CheckBox cb_PrevenivaDaDestraB;
    private CheckBox cb_NonAvevaOsservatoSegnaleA;
    private CheckBox cb_NonAvevaOsservatoSegnaleB;

    public void setOnCloseEventListner(OnCloseEventListner onCloseEventListner) {
        this.onCloseEventListner = onCloseEventListner;
    }

    public void onPostCreated() {
        d = this;
    }

    public CAIDialog(final Context context, DataCAI cai) {
        super(context);
        this.cai = cai;
        createDialog(context);
    }

    private void updateDisplay() {
        displayTime.setText(
                new StringBuilder()
                        .append(pad(pHour)).append(":")
                        .append(pad(pMinute)));
    }

    private void createDialog(final Context c) {
        setTitle(c.getString(R.string.DialogCAI));
        setContentView(R.layout.cai_dialog);
        onPostCreated();
        final Context cont_graf = c;
        //timeFormatter = new SimpleDateFormat("HH:mm:ss", Locale.ITALIAN);
        formatter = new SimpleDateFormat("dd/MM/yyyy", Locale.ITALIAN);

        final Calendar now = Calendar.getInstance();

        datePickerShowDialogButton = new ImageButton(getContext());
        datePickerShowDialogButton.setImageResource(R.drawable.calendar);

        datePickerShowDialogButton.setOnClickListener(
                new View.OnClickListener() {
                    public void onClick(View v) {
                        showDatePicker(displayData);
                    }
                });

        pickTimeShowDialogButton = new ImageButton(getContext());
        pickTimeShowDialogButton.setImageResource(R.drawable.watch);

        pickTimeShowDialogButton.setOnClickListener(
                new View.OnClickListener() {
                    public void onClick(View v) {
                        showTimePicker();
                    }
                });

        displayData = new TextView(getContext());
        displayData.setTextSize(18);
        displayData.setText(formatter.format(now.getTime()));

        displayTime = new TextView(getContext());
        displayTime.setTextSize(18);
        //displayTime.setText(formatter.format(now.getTimeZone()));
        updateDisplay();

        mTabHost = (TabHost) this.findViewById(android.R.id.tabhost);
        mTabHost.setup();
        mTabHost.getTabWidget().setDividerDrawable(R.drawable.split_web);

        // create tab 1
        TabHost.TabSpec tab1 = setupTab(new TextView(this.getContext()), c.getString(R.string.DialogCAIInizioCompilazione));
        tab1.setContent(new TabContentFactory() {

            @Override
            public View createTabContent(String tag) {
                ScrollView sw = new ScrollView(c);
                LinearLayout LL_root = new LinearLayout(c);
                LL_root.setPadding(10, 10, 10, 10);
                LL_root.setOrientation(LinearLayout.VERTICAL);

                LinearLayout LL1 = new LinearLayout(c);
                LL1.setPadding(10, 10, 10, 10);
                LL1.setOrientation(LinearLayout.HORIZONTAL);

                final TextView tv = new TextView(c);
                tv.setTextSize(30);
                tv.setTypeface(null, Typeface.BOLD);
                tv.setText(R.string.DialogCAICompTitolo);
                LL1.addView(tv);
                LL_root.addView(LL1);

                LinearLayout LL2 = new LinearLayout(c);
                LL2.setPadding(10, 10, 10, 10);
                LL2.setGravity(Gravity.CENTER_VERTICAL);
                LL2.setOrientation(LinearLayout.HORIZONTAL);

                final TextView tv1 = new TextView(c);
                tv1.setTextSize(18);
                tv1.setTypeface(null, Typeface.BOLD);
                tv1.setText(R.string.DialogDataIncidente);

                final TextView tv2 = new TextView(c);
                tv2.setTextSize(18);
                tv2.setTypeface(null, Typeface.BOLD);
                tv2.setText(R.string.DialogOra);

                LL2.addView(tv1);
                LL2.addView(displayData);
                LL2.addView(datePickerShowDialogButton);

                LL2.addView(tv2);
                LL2.addView(displayTime);
                LL2.addView(pickTimeShowDialogButton);

                LL_root.addView(LL2);

                LinearLayout LL3 = new LinearLayout(c);
                LL3.setPadding(10, 10, 10, 10);
                LL3.setGravity(Gravity.CENTER_VERTICAL);
                LL3.setOrientation(LinearLayout.HORIZONTAL);

                final TextView tv3 = new TextView(c);
                tv3.setTextSize(18);
                tv3.setTypeface(null, Typeface.BOLD);
                tv3.setText(R.string.DialogLuogo);

                ed_Luogo = new EditText(c);
                ed_Luogo.setWidth(450);

                LL3.addView(tv3);
                LL3.addView(ed_Luogo);
                LL_root.addView(LL3);

                LinearLayout LL4 = new LinearLayout(c);
                LL4.setPadding(10, 10, 10, 10);
                LL4.setGravity(Gravity.CENTER_VERTICAL);
                LL4.setOrientation(LinearLayout.HORIZONTAL);
                final TextView tv4 = new TextView(c);
                tv4.setTypeface(null, Typeface.BOLD);
                tv4.setTextSize(18);
                tv4.setText(R.string.DialogFeriti);

                final RadioButton[] rb = new RadioButton[2];

                rg_feriti = new RadioGroup(c);
                rg_feriti.setOrientation(RadioGroup.HORIZONTAL);

                rb[0] = new RadioButton(c);
                rg_feriti.addView(rb[0]);
                rb[0].setId(1);
                rb[0].setText(R.string.check_si);

                rb[1] = new RadioButton(c);
                rg_feriti.addView(rb[1]);
                rb[1].setId(0);
                rb[1].setText(R.string.check_no);

                LL4.addView(tv4);
                LL4.addView(rg_feriti);

                LL_root.addView(LL4);

                LinearLayout LL5 = new LinearLayout(c);
                LL5.setPadding(10, 10, 10, 10);
                LL5.setGravity(Gravity.CENTER_VERTICAL);
                LL5.setOrientation(LinearLayout.HORIZONTAL);

                final TextView tv5 = new TextView(c);
                tv5.setTextSize(18);
                tv5.setTypeface(null, Typeface.BOLD);
                tv5.setText(R.string.DialogDanni);

                LinearLayout LLp5 = new LinearLayout(c);
                LLp5.setPadding(7, 7, 7, 7);
                LLp5.setGravity(Gravity.CENTER_VERTICAL);
                LLp5.setOrientation(LinearLayout.VERTICAL);

                LinearLayout LLp5_1 = new LinearLayout(c);
                LLp5_1.setGravity(Gravity.CENTER_VERTICAL);
                LLp5_1.setOrientation(LinearLayout.HORIZONTAL);

                LinearLayout LLp5_2 = new LinearLayout(c);
                LLp5_2.setGravity(Gravity.CENTER_VERTICAL);
                LLp5_2.setOrientation(LinearLayout.HORIZONTAL);

                final TextView tv6 = new TextView(c);
                tv6.setTextSize(18);
                tv6.setText(R.string.DanniVeicoliOltreAB);

                final RadioButton[] rbDanniVeicoli = new RadioButton[2];
                rg_DanniVeicoli = new RadioGroup(c);
                rg_DanniVeicoli.setOrientation(RadioGroup.HORIZONTAL);

                rbDanniVeicoli[0] = new RadioButton(c);
                rg_DanniVeicoli.addView(rbDanniVeicoli[0]);
                rbDanniVeicoli[0].setId(1);
                rbDanniVeicoli[0].setText(R.string.check_si);

                rbDanniVeicoli[1] = new RadioButton(c);
                rg_DanniVeicoli.addView(rbDanniVeicoli[1]);
                rbDanniVeicoli[1].setId(0);
                rbDanniVeicoli[1].setText(R.string.check_no);

                final TextView tv7 = new TextView(c);
                tv7.setTextSize(18);
                tv7.setText(R.string.DanniNoVeicoli);

                final RadioButton[] rbDanniNoVeicoli = new RadioButton[2];
                rg_DanniNoVeicoli = new RadioGroup(c);
                rg_DanniNoVeicoli.setOrientation(RadioGroup.HORIZONTAL);

                rbDanniNoVeicoli[0] = new RadioButton(c);
                rg_DanniNoVeicoli.addView(rbDanniNoVeicoli[0]);
                rbDanniNoVeicoli[0].setId(1);
                rbDanniNoVeicoli[0].setText(R.string.check_si);

                rbDanniNoVeicoli[1] = new RadioButton(c);
                rg_DanniNoVeicoli.addView(rbDanniNoVeicoli[1]);
                rbDanniNoVeicoli[1].setId(0);
                rbDanniNoVeicoli[1].setText(R.string.check_no);

                LL5.addView(tv5);

                LLp5_1.addView(tv6);
                LLp5_1.addView(rg_DanniVeicoli);

                LLp5_2.addView(tv7);
                LLp5_2.addView(rg_DanniNoVeicoli);

                LLp5.addView(LLp5_1);
                LLp5.addView(LLp5_2);

                LL5.addView(LLp5);

                LL_root.addView(LL5);

                LinearLayout LL6 = new LinearLayout(c);
                LL6.setPadding(10, 10, 10, 10);
                LL6.setGravity(Gravity.CENTER_VERTICAL);
                LL6.setOrientation(LinearLayout.HORIZONTAL);

                final TextView tv8 = new TextView(c);
                tv8.setTextSize(18);
                tv8.setTypeface(null, Typeface.BOLD);
                tv8.setText(R.string.DialogTestimoni);

                LL6.addView(tv8);
                LL_root.addView(LL6);

                LinearLayout LL7 = new LinearLayout(c);
                LL7.setPadding(10, 10, 10, 10);
                LL7.setGravity(Gravity.CENTER_VERTICAL);
                LL7.setOrientation(LinearLayout.HORIZONTAL);

                final TextView tv9 = new TextView(c);
                tv9.setTextSize(18);
                tv9.setTypeface(null, Typeface.BOLD);
                tv9.setText(R.string.TestimoniA);

                ed_VeiA = new EditText(c);
                ed_VeiA.setWidth(600);

                addButtonVeiA = new Button(c);
                addButtonVeiA.setText("Add");
                addButtonVeiA.setOnClickListener(new View.OnClickListener() {
                    public void onClick(View v) {
                        addItemsVeiA(ed_VeiA.getText().toString());
                    }
                });

                delButtonVeiA = new Button(c);
                delButtonVeiA.setText("Del");
                delButtonVeiA.setOnClickListener(new View.OnClickListener() {
                    public void onClick(View v) {
                        //da fare
                    }
                });
                listViewVeiA = new ListView(c);

                ed_VeiA.setOnKeyListener(new EditText.OnKeyListener() {
                    public boolean onKey(View v, int keyCode, KeyEvent event) {
                        if (event.getAction() == KeyEvent.ACTION_DOWN && keyCode == KeyEvent.KEYCODE_DPAD_CENTER)
                            addItemsVeiA(ed_VeiA.getText().toString());
                        return false;
                    }
                });

                appointmentVeiA = new ArrayList<String>();
                aaVeiA = new ArrayAdapter<String>(c, android.R.layout.simple_list_item_multiple_choice, appointmentVeiA);
                listViewVeiA.setChoiceMode(ListView.CHOICE_MODE_MULTIPLE);
                listViewVeiA.setAdapter(aaVeiA);

                LL7.addView(tv9);
                LL7.addView(ed_VeiA);
                LL7.addView(addButtonVeiA);
                LL7.addView(delButtonVeiA);

                LL_root.addView(LL7);

                LinearLayout LL8 = new LinearLayout(c);
                LL8.setPadding(10, 10, 10, 10);
                LL8.setGravity(Gravity.CENTER_VERTICAL);
                LL8.setOrientation(LinearLayout.HORIZONTAL);

                LL8.addView(listViewVeiA);

                LL_root.addView(LL8);

                LinearLayout LL9 = new LinearLayout(c);
                LL9.setPadding(10, 10, 10, 10);
                LL9.setGravity(Gravity.CENTER_VERTICAL);
                LL9.setOrientation(LinearLayout.HORIZONTAL);

                final TextView tv10 = new TextView(c);
                tv10.setTextSize(18);
                tv10.setTypeface(null, Typeface.BOLD);
                tv10.setText(R.string.TestimoniB);

                ed_VeiB = new EditText(c);
                ed_VeiB.setWidth(600);

                addButtonVeiB = new Button(c);
                addButtonVeiB.setText("Add");
                addButtonVeiB.setOnClickListener(new View.OnClickListener() {
                    public void onClick(View v) {
                        addItemsVeiB(ed_VeiA.getText().toString());
                    }
                });

                delButtonVeiB = new Button(c);
                delButtonVeiB.setText("Del");
                delButtonVeiB.setOnClickListener(new View.OnClickListener() {
                    public void onClick(View v) {
                        //da fare
                    }
                });
                listViewVeiB = new ListView(c);

                ed_VeiB.setOnKeyListener(new EditText.OnKeyListener() {
                    public boolean onKey(View v, int keyCode, KeyEvent event) {
                        if (event.getAction() == KeyEvent.ACTION_DOWN && keyCode == KeyEvent.KEYCODE_DPAD_CENTER)
                            addItemsVeiB(ed_VeiB.getText().toString());
                        return false;
                    }
                });

                appointmentVeiB = new ArrayList<String>();
                aaVeiB = new ArrayAdapter<String>(c, android.R.layout.simple_list_item_multiple_choice, appointmentVeiA);
                listViewVeiB.setChoiceMode(ListView.CHOICE_MODE_MULTIPLE);
                listViewVeiB.setAdapter(aaVeiB);

                LL9.addView(tv10);
                LL9.addView(ed_VeiB);
                LL9.addView(addButtonVeiB);
                LL9.addView(delButtonVeiB);

                LL_root.addView(LL9);

                LinearLayout LL10 = new LinearLayout(c);
                LL10.setPadding(10, 10, 10, 10);
                LL10.setGravity(Gravity.CENTER_VERTICAL);
                LL10.setOrientation(LinearLayout.HORIZONTAL);

                LL10.addView(listViewVeiB);

                LL_root.addView(LL10);

                sw.addView(LL_root);

                bindTab1();
                return sw;
            }
        });
        mTabHost.addTab(tab1);

        // create tab 2
        TabHost.TabSpec tab2 = setupTab(new TextView(this.getContext()), c.getString(R.string.DialogCAIVeicoloA));
        tab2.setContent(new TabContentFactory() {
            public View createTabContent(String tag) {
                ScrollView sw = new ScrollView(c);
                LinearLayout LL_root = new LinearLayout(c);
                LL_root.setPadding(10, 10, 10, 10);
                LL_root.setBackgroundColor(Color.rgb(224, 240, 255));
                LL_root.setOrientation(LinearLayout.VERTICAL);

                LinearLayout LL1 = new LinearLayout(c);
                LL1.setPadding(10, 10, 10, 10);
                LL1.setOrientation(LinearLayout.HORIZONTAL);

                final TextView tv = new TextView(c);
                tv.setTextSize(30);
                tv.setTypeface(null, Typeface.BOLD);
                tv.setText(R.string.DialogContraeneteAssicurato);
                LL1.addView(tv);
                LL_root.addView(LL1);

                LinearLayout LL2 = new LinearLayout(c);
                LL2.setPadding(10, 10, 10, 10);
                LL2.setGravity(Gravity.CENTER_VERTICAL);
                LL2.setOrientation(LinearLayout.HORIZONTAL);

                final TextView tv1 = new TextView(c);
                tv1.setTextSize(18);
                tv1.setTypeface(null, Typeface.BOLD);
                tv1.setText(R.string.DialogCognome);
                tv1.setWidth(300);

                ed_CognomeA = new EditText(c);
                ed_CognomeA.setWidth(600);

                LL2.addView(tv1);
                LL2.addView(ed_CognomeA);
                LL_root.addView(LL2);

                LinearLayout LL3 = new LinearLayout(c);
                LL3.setPadding(10, 10, 10, 10);
                LL3.setGravity(Gravity.CENTER_VERTICAL);
                LL3.setOrientation(LinearLayout.HORIZONTAL);

                final TextView tv2 = new TextView(c);
                tv2.setTextSize(18);
                tv2.setTypeface(null, Typeface.BOLD);
                tv2.setText(R.string.DialogNome);
                tv2.setWidth(300);

                ed_NomeA = new EditText(c);
                ed_NomeA.setWidth(600);

                LL3.addView(tv2);
                LL3.addView(ed_NomeA);
                LL_root.addView(LL3);

                LinearLayout LL4 = new LinearLayout(c);
                LL4.setPadding(10, 10, 10, 10);
                LL4.setGravity(Gravity.CENTER_VERTICAL);
                LL4.setOrientation(LinearLayout.HORIZONTAL);

                final TextView tv3 = new TextView(c);
                tv3.setTextSize(18);
                tv3.setTypeface(null, Typeface.BOLD);
                tv3.setText(R.string.DialogCFPI);
                tv3.setWidth(300);

                ed_CFPIA = new EditText(c);
                ed_CFPIA.setWidth(600);

                LL4.addView(tv3);
                LL4.addView(ed_CFPIA);
                LL_root.addView(LL4);

                LinearLayout LL5 = new LinearLayout(c);
                LL5.setPadding(10, 10, 10, 10);
                LL5.setGravity(Gravity.CENTER_VERTICAL);
                LL5.setOrientation(LinearLayout.HORIZONTAL);

                final TextView tv4 = new TextView(c);
                tv4.setTextSize(18);
                tv4.setTypeface(null, Typeface.BOLD);
                tv4.setText(R.string.DialogIndirizzo);
                tv4.setWidth(300);

                ed_IndirizzoA = new EditText(c);
                ed_IndirizzoA.setWidth(600);

                LL5.addView(tv4);
                LL5.addView(ed_IndirizzoA);
                LL_root.addView(LL5);

                LinearLayout LL6 = new LinearLayout(c);
                LL6.setPadding(10, 10, 10, 10);
                LL6.setGravity(Gravity.CENTER_VERTICAL);
                LL6.setOrientation(LinearLayout.HORIZONTAL);

                final TextView tv5 = new TextView(c);
                tv5.setTextSize(18);
                tv5.setTypeface(null, Typeface.BOLD);
                tv5.setText(R.string.DialogCAP);
                tv5.setWidth(300);

                ed_CAPA = new EditText(c);
                ed_CAPA.setWidth(300);

                LL6.addView(tv5);
                LL6.addView(ed_CAPA);
                LL_root.addView(LL6);

                LinearLayout LL7 = new LinearLayout(c);
                LL7.setPadding(10, 10, 10, 10);
                LL7.setGravity(Gravity.CENTER_VERTICAL);
                LL7.setOrientation(LinearLayout.HORIZONTAL);

                final TextView tv6 = new TextView(c);
                tv6.setTextSize(18);
                tv6.setTypeface(null, Typeface.BOLD);
                tv6.setText(R.string.DialogStato);
                tv6.setWidth(300);

                ed_StatoA = new EditText(c);
                ed_StatoA.setWidth(300);

                LL7.addView(tv6);
                LL7.addView(ed_StatoA);
                LL_root.addView(LL7);

                LinearLayout LL8 = new LinearLayout(c);
                LL8.setPadding(10, 10, 10, 10);
                LL8.setGravity(Gravity.CENTER_VERTICAL);
                LL8.setOrientation(LinearLayout.HORIZONTAL);

                final TextView tv7 = new TextView(c);
                tv7.setTextSize(18);
                tv7.setTypeface(null, Typeface.BOLD);
                tv7.setText(R.string.DialogTelEmail);
                tv7.setWidth(300);

                ed_TelEmailA = new EditText(c);
                ed_TelEmailA.setWidth(600);

                LL8.addView(tv7);
                LL8.addView(ed_TelEmailA);
                LL_root.addView(LL8);

                LinearLayout LL9 = new LinearLayout(c);
                LL9.setPadding(10, 10, 10, 10);
                LL9.setGravity(Gravity.CENTER_VERTICAL);
                LL9.setOrientation(LinearLayout.HORIZONTAL);

                final TextView tv8 = new TextView(c);
                tv8.setTextSize(30);
                tv8.setTypeface(null, Typeface.BOLD);
                tv8.setText(R.string.DialogVeicolo);

                LL9.addView(tv8);
                LL_root.addView(LL9);

                LinearLayout LL10 = new LinearLayout(c);
                LL10.setPadding(10, 10, 10, 10);
                LL10.setGravity(Gravity.CENTER_VERTICAL);
                LL10.setOrientation(LinearLayout.HORIZONTAL);

                final TextView tv9 = new TextView(c);
                tv9.setTextSize(25);
                tv9.setTypeface(null, Typeface.BOLD);
                tv9.setText(R.string.DialogMotore);

                LL10.addView(tv9);
                LL_root.addView(LL10);

                LinearLayout LL11 = new LinearLayout(c);
                LL11.setPadding(10, 10, 10, 10);
                LL11.setGravity(Gravity.CENTER_VERTICAL);
                LL11.setOrientation(LinearLayout.HORIZONTAL);

                final TextView tv10 = new TextView(c);
                tv10.setTextSize(18);
                tv10.setTypeface(null, Typeface.BOLD);
                tv10.setText(R.string.DialogMarcaTipo);
                tv10.setWidth(300);

                ed_MarcaA = new EditText(c);
                ed_MarcaA.setWidth(600);

                LL11.addView(tv10);
                LL11.addView(ed_MarcaA);
                LL_root.addView(LL11);

                LinearLayout LL12 = new LinearLayout(c);
                LL12.setPadding(10, 10, 10, 10);
                LL12.setGravity(Gravity.CENTER_VERTICAL);
                LL12.setOrientation(LinearLayout.HORIZONTAL);

                final TextView tv11 = new TextView(c);
                tv11.setTextSize(18);
                tv11.setTypeface(null, Typeface.BOLD);
                tv11.setText(R.string.DialogTargaTelaio);
                tv11.setWidth(300);

                ed_TargaA = new EditText(c);
                ed_TargaA.setWidth(600);

                LL12.addView(tv11);
                LL12.addView(ed_TargaA);
                LL_root.addView(LL12);

                LinearLayout LL13 = new LinearLayout(c);
                LL13.setPadding(10, 10, 10, 10);
                LL13.setGravity(Gravity.CENTER_VERTICAL);
                LL13.setOrientation(LinearLayout.HORIZONTAL);

                final TextView tv12 = new TextView(c);
                tv12.setTextSize(18);
                tv12.setTypeface(null, Typeface.BOLD);
                tv12.setText(R.string.DialogStatoImmatricolazione);
                tv12.setWidth(300);

                ed_ImmatricolazioneA = new EditText(c);
                ed_ImmatricolazioneA.setWidth(600);

                LL13.addView(tv12);
                LL13.addView(ed_ImmatricolazioneA);
                LL_root.addView(LL13);

                LinearLayout LL14 = new LinearLayout(c);
                LL14.setPadding(10, 10, 10, 10);
                LL14.setGravity(Gravity.CENTER_VERTICAL);
                LL14.setOrientation(LinearLayout.HORIZONTAL);

                final TextView tv13 = new TextView(c);
                tv13.setTextSize(25);
                tv13.setTypeface(null, Typeface.BOLD);
                tv13.setText(R.string.DialogRimorchio);

                LL14.addView(tv13);
                LL_root.addView(LL14);

                LinearLayout LL15 = new LinearLayout(c);
                LL15.setPadding(10, 10, 10, 10);
                LL15.setGravity(Gravity.CENTER_VERTICAL);
                LL15.setOrientation(LinearLayout.HORIZONTAL);

                final TextView tv14 = new TextView(c);
                tv14.setTextSize(18);
                tv14.setTypeface(null, Typeface.BOLD);
                tv14.setText(R.string.DialogTargaTelaio);
                tv14.setWidth(300);

                ed_TargaRA = new EditText(c);
                ed_TargaRA.setWidth(600);

                LL15.addView(tv14);
                LL15.addView(ed_TargaRA);
                LL_root.addView(LL15);

                LinearLayout LL16 = new LinearLayout(c);
                LL16.setPadding(10, 10, 10, 10);
                LL16.setGravity(Gravity.CENTER_VERTICAL);
                LL16.setOrientation(LinearLayout.HORIZONTAL);

                final TextView tv15 = new TextView(c);
                tv15.setTextSize(18);
                tv15.setTypeface(null, Typeface.BOLD);
                tv15.setText(R.string.DialogStatoImmatricolazione);
                tv15.setWidth(300);

                ed_ImmatricolazioneRA = new EditText(c);
                ed_ImmatricolazioneRA.setWidth(600);

                LL16.addView(tv15);
                LL16.addView(ed_ImmatricolazioneRA);
                LL_root.addView(LL16);
                //--------8. Compagnia d'assicurazione-----
                LinearLayout LL17 = new LinearLayout(c);
                LL17.setPadding(10, 10, 10, 10);
                LL17.setGravity(Gravity.CENTER_VERTICAL);
                LL17.setOrientation(LinearLayout.HORIZONTAL);

                final TextView tv16 = new TextView(c);
                tv16.setTextSize(30);
                tv16.setTypeface(null, Typeface.BOLD);
                tv16.setText(R.string.DialogAssicurazione);

                LL17.addView(tv16);
                LL_root.addView(LL17);

                LinearLayout LL18 = new LinearLayout(c);
                LL18.setPadding(10, 10, 10, 10);
                LL18.setGravity(Gravity.CENTER_VERTICAL);
                LL18.setOrientation(LinearLayout.HORIZONTAL);

                final TextView tv17 = new TextView(c);
                tv17.setTextSize(18);
                tv17.setTypeface(null, Typeface.BOLD);
                tv17.setText(R.string.DialogDenominazione);
                tv17.setWidth(300);

                ed_DenominazioneA = new EditText(c);
                ed_DenominazioneA.setWidth(600);

                LL18.addView(tv17);
                LL18.addView(ed_DenominazioneA);
                LL_root.addView(LL18);

                LinearLayout LL19 = new LinearLayout(c);
                LL19.setPadding(10, 10, 10, 10);
                LL19.setGravity(Gravity.CENTER_VERTICAL);
                LL19.setOrientation(LinearLayout.HORIZONTAL);

                final TextView tv18 = new TextView(c);
                tv18.setTextSize(18);
                tv18.setTypeface(null, Typeface.BOLD);
                tv18.setText(R.string.DialogNpolizza);
                tv18.setWidth(300);

                ed_NumPolizzaA = new EditText(c);
                ed_NumPolizzaA.setWidth(600);

                LL19.addView(tv18);
                LL19.addView(ed_NumPolizzaA);
                LL_root.addView(LL19);

                LinearLayout LL20 = new LinearLayout(c);
                LL20.setPadding(10, 10, 10, 10);
                LL20.setGravity(Gravity.CENTER_VERTICAL);
                LL20.setOrientation(LinearLayout.HORIZONTAL);

                final TextView tv19 = new TextView(c);
                tv19.setTextSize(18);
                tv19.setTypeface(null, Typeface.BOLD);
                tv19.setText(R.string.DialogNcartaVerde);
                tv19.setWidth(300);

                ed_NumCartaVerdeA = new EditText(c);
                ed_NumCartaVerdeA.setWidth(600);

                LL20.addView(tv19);
                LL20.addView(ed_NumCartaVerdeA);
                LL_root.addView(LL20);

                LinearLayout LL21 = new LinearLayout(c);
                LL21.setPadding(10, 10, 10, 10);
                LL21.setGravity(Gravity.CENTER_VERTICAL);
                LL21.setOrientation(LinearLayout.HORIZONTAL);

                final TextView tv20 = new TextView(c);
                tv20.setTextSize(18);
                tv20.setTypeface(null, Typeface.BOLD);
                tv20.setText(R.string.DialogCertCartVerdDa);
                tv20.setWidth(300);

                tv_CertificatoDalA = new EditText(c);
                tv_CertificatoDalA.setText(formatter.format(now.getTime()));

                dp_ShowDialogCertificatoDalA = new ImageButton(getContext());
                dp_ShowDialogCertificatoDalA.setImageResource(R.drawable.calendar);

                dp_ShowDialogCertificatoDalA.setOnClickListener(
                        new View.OnClickListener() {
                            public void onClick(View v) {
                                showDatePicker(tv_CertificatoDalA);
                            }
                        });

                LL21.addView(tv20);
                LL21.addView(tv_CertificatoDalA);
                LL21.addView(dp_ShowDialogCertificatoDalA);
                LL_root.addView(LL21);

                LinearLayout LL22 = new LinearLayout(c);
                LL22.setPadding(10, 10, 10, 10);
                LL22.setGravity(Gravity.CENTER_VERTICAL);
                LL22.setOrientation(LinearLayout.HORIZONTAL);

                final TextView tv21 = new TextView(c);
                tv21.setTextSize(18);
                tv21.setTypeface(null, Typeface.BOLD);
                tv21.setText(R.string.DialogCertCartVerdAl);
                tv21.setWidth(300);

                tv_CertificatoAlA = new EditText(c);
                tv_CertificatoAlA.setText(formatter.format(now.getTime()));

                dp_ShowDialogCertificatoAlA = new ImageButton(getContext());
                dp_ShowDialogCertificatoAlA.setImageResource(R.drawable.calendar);

                dp_ShowDialogCertificatoAlA.setOnClickListener(
                        new View.OnClickListener() {
                            public void onClick(View v) {
                                showDatePicker(tv_CertificatoAlA);
                            }
                        });

                LL22.addView(tv21);
                LL22.addView(tv_CertificatoAlA);
                LL22.addView(dp_ShowDialogCertificatoAlA);
                LL_root.addView(LL22);

                LinearLayout LL23 = new LinearLayout(c);
                LL23.setPadding(10, 10, 10, 10);
                LL23.setGravity(Gravity.CENTER_VERTICAL);
                LL23.setOrientation(LinearLayout.HORIZONTAL);

                final TextView tv22 = new TextView(c);
                tv22.setTextSize(18);
                tv22.setTypeface(null, Typeface.BOLD);
                tv22.setText(R.string.DialogAgenzia);
                tv22.setWidth(300);

                ed_AgenziaA = new EditText(c);
                ed_AgenziaA.setWidth(600);

                LL23.addView(tv22);
                LL23.addView(ed_AgenziaA);
                LL_root.addView(LL23);

                LinearLayout LL24 = new LinearLayout(c);
                LL24.setPadding(10, 10, 10, 10);
                LL24.setGravity(Gravity.CENTER_VERTICAL);
                LL24.setOrientation(LinearLayout.HORIZONTAL);

                final TextView tv23 = new TextView(c);
                tv23.setTextSize(18);
                tv23.setTypeface(null, Typeface.BOLD);
                tv23.setText(R.string.DialogDenominazione);
                tv23.setWidth(300);

                ed_DenominazioneAgenziaA = new EditText(c);
                ed_DenominazioneAgenziaA.setWidth(600);

                LL24.addView(tv23);
                LL24.addView(ed_DenominazioneAgenziaA);
                LL_root.addView(LL24);

                LinearLayout LL25 = new LinearLayout(c);
                LL25.setPadding(10, 10, 10, 10);
                LL25.setGravity(Gravity.CENTER_VERTICAL);
                LL25.setOrientation(LinearLayout.HORIZONTAL);

                final TextView tv24 = new TextView(c);
                tv24.setTextSize(18);
                tv24.setTypeface(null, Typeface.BOLD);
                tv24.setText(R.string.DialogIndirizzo);
                tv24.setWidth(300);

                ed_IndirizzoAgenziaA = new EditText(c);
                ed_IndirizzoAgenziaA.setWidth(600);

                LL25.addView(tv24);
                LL25.addView(ed_IndirizzoAgenziaA);
                LL_root.addView(LL25);

                LinearLayout LL26 = new LinearLayout(c);
                LL26.setPadding(10, 10, 10, 10);
                LL26.setGravity(Gravity.CENTER_VERTICAL);
                LL26.setOrientation(LinearLayout.HORIZONTAL);

                final TextView tv25 = new TextView(c);
                tv25.setTextSize(18);
                tv25.setTypeface(null, Typeface.BOLD);
                tv25.setText(R.string.DialogStato);
                tv25.setWidth(300);

                ed_StatoAgenziaA = new EditText(c);
                ed_StatoAgenziaA.setWidth(600);

                LL26.addView(tv25);
                LL26.addView(ed_StatoAgenziaA);
                LL_root.addView(LL26);

                LinearLayout LL27 = new LinearLayout(c);
                LL27.setPadding(10, 10, 10, 10);
                LL27.setGravity(Gravity.CENTER_VERTICAL);
                LL27.setOrientation(LinearLayout.HORIZONTAL);

                final TextView tv26 = new TextView(c);
                tv26.setTextSize(18);
                tv26.setTypeface(null, Typeface.BOLD);
                tv26.setText(R.string.DialogTelEmail);
                tv26.setWidth(300);

                ed_TelEmailAgenziaA = new EditText(c);
                ed_TelEmailAgenziaA.setWidth(600);

                LL27.addView(tv26);
                LL27.addView(ed_TelEmailAgenziaA);
                LL_root.addView(LL27);

                LinearLayout LL28 = new LinearLayout(c);
                LL28.setPadding(10, 10, 10, 10);
                LL28.setGravity(Gravity.CENTER_VERTICAL);
                LL28.setOrientation(LinearLayout.HORIZONTAL);

                final TextView tv27 = new TextView(c);
                tv27.setTextSize(18);
                tv27.setTypeface(null, Typeface.BOLD);
                tv27.setText(R.string.DialogPolizza);
                tv27.setWidth(550);

                final RadioButton[] rb = new RadioButton[2];

                rgPolizzaDanniMaterialiA = new RadioGroup(c);
                rgPolizzaDanniMaterialiA.setOrientation(RadioGroup.HORIZONTAL);

                rb[0] = new RadioButton(c);
                rgPolizzaDanniMaterialiA.addView(rb[0]);
                rb[0].setText("SI");

                rb[1] = new RadioButton(c);
                rgPolizzaDanniMaterialiA.addView(rb[1]);
                rb[1].setText("NO");

                LL28.addView(tv27);
                LL28.addView(rgPolizzaDanniMaterialiA);
                LL_root.addView(LL28);

                LinearLayout LL29 = new LinearLayout(c);
                LL29.setPadding(10, 10, 10, 10);
                LL29.setOrientation(LinearLayout.HORIZONTAL);

                final TextView tv28 = new TextView(c);
                tv28.setTextSize(30);
                tv28.setTypeface(null, Typeface.BOLD);
                tv28.setText(R.string.DialogConducente);
                LL29.addView(tv28);
                LL_root.addView(LL29);

                LinearLayout LL30 = new LinearLayout(c);
                LL30.setPadding(10, 10, 10, 10);
                LL30.setGravity(Gravity.CENTER_VERTICAL);
                LL30.setOrientation(LinearLayout.HORIZONTAL);

                final TextView tv29 = new TextView(c);
                tv29.setTextSize(18);
                tv29.setTypeface(null, Typeface.BOLD);
                tv29.setText(R.string.DialogCognome);
                tv29.setWidth(300);

                ed_ConducenteCognomeA = new EditText(c);
                ed_ConducenteCognomeA.setWidth(600);

                LL30.addView(tv29);
                LL30.addView(ed_ConducenteCognomeA);
                LL_root.addView(LL30);

                LinearLayout LL31 = new LinearLayout(c);
                LL31.setPadding(10, 10, 10, 10);
                LL31.setGravity(Gravity.CENTER_VERTICAL);
                LL31.setOrientation(LinearLayout.HORIZONTAL);

                final TextView tv30 = new TextView(c);
                tv30.setTextSize(18);
                tv30.setTypeface(null, Typeface.BOLD);
                tv30.setText(R.string.DialogNome);
                tv30.setWidth(300);

                ed_ConducenteNomeA = new EditText(c);
                ed_ConducenteNomeA.setWidth(600);

                LL31.addView(tv30);
                LL31.addView(ed_ConducenteNomeA);
                LL_root.addView(LL31);

                LinearLayout LL32 = new LinearLayout(c);
                LL32.setPadding(10, 10, 10, 10);
                LL32.setGravity(Gravity.CENTER_VERTICAL);
                LL32.setOrientation(LinearLayout.HORIZONTAL);

                final TextView tv31 = new TextView(c);
                tv31.setTextSize(18);
                tv31.setTypeface(null, Typeface.BOLD);
                tv31.setText(R.string.DialogDataNascita);
                tv31.setWidth(300);

                tv_ConducenteDataNascitaA = new TextView(c);
                tv_ConducenteDataNascitaA.setText(formatter.format(now.getTime()));

                dp_ShowDialogDataNascitaA = new ImageButton(getContext());
                dp_ShowDialogDataNascitaA.setImageResource(R.drawable.calendar);

                dp_ShowDialogDataNascitaA.setOnClickListener(
                        new View.OnClickListener() {
                            public void onClick(View v) {
                                showDatePicker(tv_ConducenteDataNascitaA);
                            }
                        });

                LL32.addView(tv31);
                LL32.addView(tv_ConducenteDataNascitaA);
                LL32.addView(dp_ShowDialogDataNascitaA);
                LL_root.addView(LL32);

                LinearLayout LL33 = new LinearLayout(c);
                LL33.setPadding(10, 10, 10, 10);
                LL33.setGravity(Gravity.CENTER_VERTICAL);
                LL33.setOrientation(LinearLayout.HORIZONTAL);

                final TextView tv32 = new TextView(c);
                tv32.setTextSize(18);
                tv32.setTypeface(null, Typeface.BOLD);
                tv32.setText(R.string.DialogCF);
                tv32.setWidth(300);

                ed_ConducenteCodiceFiscaleA = new EditText(c);
                ed_ConducenteCodiceFiscaleA.setWidth(600);

                LL33.addView(tv32);
                LL33.addView(ed_ConducenteCodiceFiscaleA);
                LL_root.addView(LL33);

                LinearLayout LL34 = new LinearLayout(c);
                LL34.setPadding(10, 10, 10, 10);
                LL34.setGravity(Gravity.CENTER_VERTICAL);
                LL34.setOrientation(LinearLayout.HORIZONTAL);

                final TextView tv33 = new TextView(c);
                tv33.setTextSize(18);
                tv33.setTypeface(null, Typeface.BOLD);
                tv33.setText(R.string.DialogIndirizzo);
                tv33.setWidth(300);

                ed_ConducenteIndirizzoA = new EditText(c);
                ed_ConducenteIndirizzoA.setWidth(600);

                LL34.addView(tv33);
                LL34.addView(ed_ConducenteIndirizzoA);
                LL_root.addView(LL34);

                LinearLayout LL35 = new LinearLayout(c);
                LL35.setPadding(10, 10, 10, 10);
                LL35.setGravity(Gravity.CENTER_VERTICAL);
                LL35.setOrientation(LinearLayout.HORIZONTAL);

                final TextView tv34 = new TextView(c);
                tv34.setTextSize(18);
                tv34.setTypeface(null, Typeface.BOLD);
                tv34.setText(R.string.DialogStato);
                tv34.setWidth(300);

                ed_ConducenteStatoA = new EditText(c);
                ed_ConducenteStatoA.setWidth(600);

                LL35.addView(tv34);
                LL35.addView(ed_ConducenteStatoA);
                LL_root.addView(LL35);

                LinearLayout LL36 = new LinearLayout(c);
                LL36.setPadding(10, 10, 10, 10);
                LL36.setGravity(Gravity.CENTER_VERTICAL);
                LL36.setOrientation(LinearLayout.HORIZONTAL);

                final TextView tv35 = new TextView(c);
                tv35.setTextSize(18);
                tv35.setTypeface(null, Typeface.BOLD);
                tv35.setText(R.string.DialogTelEmail);
                tv35.setWidth(300);

                ed_ConducenteTelEmailA = new EditText(c);
                ed_ConducenteTelEmailA.setWidth(600);

                LL36.addView(tv35);
                LL36.addView(ed_ConducenteTelEmailA);
                LL_root.addView(LL36);

                LinearLayout LL37 = new LinearLayout(c);
                LL37.setPadding(10, 10, 10, 10);
                LL37.setGravity(Gravity.CENTER_VERTICAL);
                LL37.setOrientation(LinearLayout.HORIZONTAL);

                final TextView tv36 = new TextView(c);
                tv36.setTextSize(18);
                tv36.setTypeface(null, Typeface.BOLD);
                tv36.setText(R.string.DialogPatente);
                tv36.setWidth(300);

                ed_ConducentePatenteA = new EditText(c);
                ed_ConducentePatenteA.setWidth(600);

                LL37.addView(tv36);
                LL37.addView(ed_ConducentePatenteA);
                LL_root.addView(LL37);

                LinearLayout LL38 = new LinearLayout(c);
                LL38.setPadding(10, 10, 10, 10);
                LL38.setGravity(Gravity.CENTER_VERTICAL);
                LL38.setOrientation(LinearLayout.HORIZONTAL);

                final TextView tv37 = new TextView(c);
                tv37.setTextSize(18);
                tv37.setTypeface(null, Typeface.BOLD);
                tv37.setText(R.string.DialogPatenteCat);
                tv37.setWidth(300);

                ed_ConducenteCategoriaPatenteA = new EditText(c);
                ed_ConducenteCategoriaPatenteA.setWidth(600);

                LL38.addView(tv37);
                LL38.addView(ed_ConducenteCategoriaPatenteA);
                LL_root.addView(LL38);

                LinearLayout LL39 = new LinearLayout(c);
                LL39.setPadding(10, 10, 10, 10);
                LL39.setGravity(Gravity.CENTER_VERTICAL);
                LL39.setOrientation(LinearLayout.HORIZONTAL);

                final TextView tv38 = new TextView(c);
                tv38.setTextSize(18);
                tv38.setTypeface(null, Typeface.BOLD);
                tv38.setText(R.string.DialogPatenteValida);
                tv38.setWidth(300);

                tv_ConducenteValiditaPatenteA = new TextView(c);
                tv_ConducenteValiditaPatenteA.setText(formatter.format(now.getTime()));

                dp_ShowDialogValiditaA = new ImageButton(getContext());
                dp_ShowDialogValiditaA.setImageResource(R.drawable.calendar);

                dp_ShowDialogValiditaA.setOnClickListener(
                        new View.OnClickListener() {
                            public void onClick(View v) {
                                showDatePicker(tv_ConducenteValiditaPatenteA);
                            }
                        });

                LL39.addView(tv38);
                LL39.addView(tv_ConducenteValiditaPatenteA);
                LL39.addView(dp_ShowDialogValiditaA);
                LL_root.addView(LL39);

                LinearLayout LL40 = new LinearLayout(c);
                LL40.setPadding(10, 10, 10, 10);
                LL40.setOrientation(LinearLayout.HORIZONTAL);

                final TextView tv39 = new TextView(c);
                tv39.setTextSize(30);
                tv39.setTypeface(null, Typeface.BOLD);
                tv39.setText(R.string.DialogPuntoUrto);
                LL40.addView(tv39);
                LL_root.addView(LL40);

                LinearLayout LL40_1 = new LinearLayout(c);
                LL40_1.setPadding(10, 10, 10, 10);
                LL40_1.setOrientation(LinearLayout.HORIZONTAL);

                Button getUrtoA = new Button(c);
                getUrtoA.setText("Urto A");

                if (getUrtoA != null)
                    getUrtoA.setOnClickListener(new View.OnClickListener() {
                        public void onClick(View view) {
                            Intent intent = new Intent(c, PuntoUrto.class);
                            c.startActivity(intent);
                        }
                    });
                LL40_1.addView(getUrtoA);
                LL_root.addView(LL40_1);

                LinearLayout LL41 = new LinearLayout(c);
                LL41.setPadding(10, 10, 10, 10);
                LL41.setOrientation(LinearLayout.HORIZONTAL);

                final TextView tv40 = new TextView(c);
                tv40.setTextSize(30);
                tv40.setTypeface(null, Typeface.BOLD);
                tv40.setText(R.string.DialogDanniVisibile);
                LL41.addView(tv40);
                LL_root.addView(LL41);

                LinearLayout LL42 = new LinearLayout(c);
                LL42.setPadding(10, 10, 10, 10);
                LL42.setGravity(Gravity.CENTER_VERTICAL);
                LL42.setOrientation(LinearLayout.HORIZONTAL);

                ed_DanniVisibiliA = new EditText(c);
                ed_DanniVisibiliA.setWidth(600);

                LL42.addView(ed_DanniVisibiliA);
                LL_root.addView(LL42);

                LinearLayout LL43 = new LinearLayout(c);
                LL43.setPadding(10, 10, 10, 10);
                LL43.setOrientation(LinearLayout.HORIZONTAL);

                final TextView tv41 = new TextView(c);
                tv41.setTextSize(30);
                tv41.setTypeface(null, Typeface.BOLD);
                tv41.setText(R.string.DialogOsservazioni);

                LL43.addView(tv41);
                LL_root.addView(LL43);

                LinearLayout LL44 = new LinearLayout(c);
                LL44.setPadding(10, 10, 10, 10);
                LL44.setGravity(Gravity.CENTER_VERTICAL);
                LL44.setOrientation(LinearLayout.HORIZONTAL);

                ed_OsservazioniA = new EditText(c);
                ed_OsservazioniA.setWidth(600);

                LL44.addView(ed_OsservazioniA);
                LL_root.addView(LL44);

                sw.addView(LL_root);
                bindTab2();
                return sw;
            }
        });
        mTabHost.addTab(tab2);

        // create tab 3
        TabHost.TabSpec tab3 = setupTab(new TextView(this.getContext()), c.getString(R.string.DialogCAIVeicoloB));
        tab3.setContent(new TabContentFactory() {
            public View createTabContent(String tag) {
                ScrollView sw = new ScrollView(c);
                LinearLayout LL_root = new LinearLayout(c);
                LL_root.setPadding(10, 10, 10, 10);
                LL_root.setBackgroundColor(Color.rgb(255, 255, 224));
                LL_root.setOrientation(LinearLayout.VERTICAL);

                LinearLayout LL1 = new LinearLayout(c);
                LL1.setPadding(10, 10, 10, 10);
                LL1.setOrientation(LinearLayout.HORIZONTAL);

                final TextView tv = new TextView(c);
                tv.setTextSize(30);
                tv.setTypeface(null, Typeface.BOLD);
                tv.setText(R.string.DialogContraeneteAssicurato);
                LL1.addView(tv);
                LL_root.addView(LL1);

                LinearLayout LL2 = new LinearLayout(c);
                LL2.setPadding(10, 10, 10, 10);
                LL2.setGravity(Gravity.CENTER_VERTICAL);
                LL2.setOrientation(LinearLayout.HORIZONTAL);

                final TextView tv1 = new TextView(c);
                tv1.setTextSize(18);
                tv1.setTypeface(null, Typeface.BOLD);
                tv1.setText(R.string.DialogCognome);
                tv1.setWidth(300);

                ed_CognomeB = new EditText(c);
                ed_CognomeB.setWidth(600);

                LL2.addView(tv1);
                LL2.addView(ed_CognomeB);
                LL_root.addView(LL2);

                LinearLayout LL3 = new LinearLayout(c);
                LL3.setPadding(10, 10, 10, 10);
                LL3.setGravity(Gravity.CENTER_VERTICAL);
                LL3.setOrientation(LinearLayout.HORIZONTAL);

                final TextView tv2 = new TextView(c);
                tv2.setTextSize(18);
                tv2.setTypeface(null, Typeface.BOLD);
                tv2.setText(R.string.DialogNome);
                tv2.setWidth(300);

                ed_NomeB = new EditText(c);
                ed_NomeB.setWidth(600);

                LL3.addView(tv2);
                LL3.addView(ed_NomeB);
                LL_root.addView(LL3);

                LinearLayout LL4 = new LinearLayout(c);
                LL4.setPadding(10, 10, 10, 10);
                LL4.setGravity(Gravity.CENTER_VERTICAL);
                LL4.setOrientation(LinearLayout.HORIZONTAL);

                final TextView tv3 = new TextView(c);
                tv3.setTextSize(18);
                tv3.setTypeface(null, Typeface.BOLD);
                tv3.setText(R.string.DialogCFPI);
                tv3.setWidth(300);

                ed_CFPIB = new EditText(c);
                ed_CFPIB.setWidth(600);

                LL4.addView(tv3);
                LL4.addView(ed_CFPIB);
                LL_root.addView(LL4);

                LinearLayout LL5 = new LinearLayout(c);
                LL5.setPadding(10, 10, 10, 10);
                LL5.setGravity(Gravity.CENTER_VERTICAL);
                LL5.setOrientation(LinearLayout.HORIZONTAL);

                final TextView tv4 = new TextView(c);
                tv4.setTextSize(18);
                tv4.setTypeface(null, Typeface.BOLD);
                tv4.setText(R.string.DialogIndirizzo);
                tv4.setWidth(300);

                ed_IndirizzoB = new EditText(c);
                ed_IndirizzoB.setWidth(600);

                LL5.addView(tv4);
                LL5.addView(ed_IndirizzoB);
                LL_root.addView(LL5);

                LinearLayout LL6 = new LinearLayout(c);
                LL6.setPadding(10, 10, 10, 10);
                LL6.setGravity(Gravity.CENTER_VERTICAL);
                LL6.setOrientation(LinearLayout.HORIZONTAL);

                final TextView tv5 = new TextView(c);
                tv5.setTextSize(18);
                tv5.setTypeface(null, Typeface.BOLD);
                tv5.setText(R.string.DialogCAP);
                tv5.setWidth(300);

                ed_CAPB = new EditText(c);
                ed_CAPB.setWidth(300);

                LL6.addView(tv5);
                LL6.addView(ed_CAPB);
                LL_root.addView(LL6);

                LinearLayout LL7 = new LinearLayout(c);
                LL7.setPadding(10, 10, 10, 10);
                LL7.setGravity(Gravity.CENTER_VERTICAL);
                LL7.setOrientation(LinearLayout.HORIZONTAL);

                final TextView tv6 = new TextView(c);
                tv6.setTextSize(18);
                tv6.setTypeface(null, Typeface.BOLD);
                tv6.setText(R.string.DialogStato);
                tv6.setWidth(300);

                ed_StatoB = new EditText(c);
                ed_StatoB.setWidth(300);

                LL7.addView(tv6);
                LL7.addView(ed_StatoB);
                LL_root.addView(LL7);

                LinearLayout LL8 = new LinearLayout(c);
                LL8.setPadding(10, 10, 10, 10);
                LL8.setGravity(Gravity.CENTER_VERTICAL);
                LL8.setOrientation(LinearLayout.HORIZONTAL);

                final TextView tv7 = new TextView(c);
                tv7.setTextSize(18);
                tv7.setTypeface(null, Typeface.BOLD);
                tv7.setText(R.string.DialogTelEmail);
                tv7.setWidth(300);

                ed_TelEmailB = new EditText(c);
                ed_TelEmailB.setWidth(600);

                LL8.addView(tv7);
                LL8.addView(ed_TelEmailB);
                LL_root.addView(LL8);

                LinearLayout LL9 = new LinearLayout(c);
                LL9.setPadding(10, 10, 10, 10);
                LL9.setGravity(Gravity.CENTER_VERTICAL);
                LL9.setOrientation(LinearLayout.HORIZONTAL);

                final TextView tv8 = new TextView(c);
                tv8.setTextSize(30);
                tv8.setTypeface(null, Typeface.BOLD);
                tv8.setText(R.string.DialogVeicolo);

                LL9.addView(tv8);
                LL_root.addView(LL9);

                LinearLayout LL10 = new LinearLayout(c);
                LL10.setPadding(10, 10, 10, 10);
                LL10.setGravity(Gravity.CENTER_VERTICAL);
                LL10.setOrientation(LinearLayout.HORIZONTAL);

                final TextView tv9 = new TextView(c);
                tv9.setTextSize(25);
                tv9.setTypeface(null, Typeface.BOLD);
                tv9.setText(R.string.DialogMotore);

                LL10.addView(tv9);
                LL_root.addView(LL10);

                LinearLayout LL11 = new LinearLayout(c);
                LL11.setPadding(10, 10, 10, 10);
                LL11.setGravity(Gravity.CENTER_VERTICAL);
                LL11.setOrientation(LinearLayout.HORIZONTAL);

                final TextView tv10 = new TextView(c);
                tv10.setTextSize(18);
                tv10.setTypeface(null, Typeface.BOLD);
                tv10.setText(R.string.DialogMarcaTipo);
                tv10.setWidth(300);

                ed_MarcaB = new EditText(c);
                ed_MarcaB.setWidth(600);

                LL11.addView(tv10);
                LL11.addView(ed_MarcaB);
                LL_root.addView(LL11);

                LinearLayout LL12 = new LinearLayout(c);
                LL12.setPadding(10, 10, 10, 10);
                LL12.setGravity(Gravity.CENTER_VERTICAL);
                LL12.setOrientation(LinearLayout.HORIZONTAL);

                final TextView tv11 = new TextView(c);
                tv11.setTextSize(18);
                tv11.setTypeface(null, Typeface.BOLD);
                tv11.setText(R.string.DialogTargaTelaio);
                tv11.setWidth(300);

                ed_TargaB = new EditText(c);
                ed_TargaB.setWidth(600);

                LL12.addView(tv11);
                LL12.addView(ed_TargaB);
                LL_root.addView(LL12);

                LinearLayout LL13 = new LinearLayout(c);
                LL13.setPadding(10, 10, 10, 10);
                LL13.setGravity(Gravity.CENTER_VERTICAL);
                LL13.setOrientation(LinearLayout.HORIZONTAL);

                final TextView tv12 = new TextView(c);
                tv12.setTextSize(18);
                tv12.setTypeface(null, Typeface.BOLD);
                tv12.setText(R.string.DialogStatoImmatricolazione);
                tv12.setWidth(300);

                ed_ImmatricolazioneB = new EditText(c);
                ed_ImmatricolazioneB.setWidth(600);

                LL13.addView(tv12);
                LL13.addView(ed_ImmatricolazioneB);
                LL_root.addView(LL13);

                LinearLayout LL14 = new LinearLayout(c);
                LL14.setPadding(10, 10, 10, 10);
                LL14.setGravity(Gravity.CENTER_VERTICAL);
                LL14.setOrientation(LinearLayout.HORIZONTAL);

                final TextView tv13 = new TextView(c);
                tv13.setTextSize(25);
                tv13.setTypeface(null, Typeface.BOLD);
                tv13.setText(R.string.DialogRimorchio);

                LL14.addView(tv13);
                LL_root.addView(LL14);

                LinearLayout LL15 = new LinearLayout(c);
                LL15.setPadding(10, 10, 10, 10);
                LL15.setGravity(Gravity.CENTER_VERTICAL);
                LL15.setOrientation(LinearLayout.HORIZONTAL);

                final TextView tv14 = new TextView(c);
                tv14.setTextSize(18);
                tv14.setTypeface(null, Typeface.BOLD);
                tv14.setText(R.string.DialogTargaTelaio);
                tv14.setWidth(300);

                ed_TargaRB = new EditText(c);
                ed_TargaRB.setWidth(600);

                LL15.addView(tv14);
                LL15.addView(ed_TargaRB);
                LL_root.addView(LL15);

                LinearLayout LL16 = new LinearLayout(c);
                LL16.setPadding(10, 10, 10, 10);
                LL16.setGravity(Gravity.CENTER_VERTICAL);
                LL16.setOrientation(LinearLayout.HORIZONTAL);

                final TextView tv15 = new TextView(c);
                tv15.setTextSize(18);
                tv15.setTypeface(null, Typeface.BOLD);
                tv15.setText(R.string.DialogStatoImmatricolazione);
                tv15.setWidth(300);

                ed_ImmatricolazioneRB = new EditText(c);
                ed_ImmatricolazioneRB.setWidth(600);

                LL16.addView(tv15);
                LL16.addView(ed_ImmatricolazioneRB);
                LL_root.addView(LL16);
                //--------8. Compagnia d'assicurazione-----
                LinearLayout LL17 = new LinearLayout(c);
                LL17.setPadding(10, 10, 10, 10);
                LL17.setGravity(Gravity.CENTER_VERTICAL);
                LL17.setOrientation(LinearLayout.HORIZONTAL);

                final TextView tv16 = new TextView(c);
                tv16.setTextSize(30);
                tv16.setTypeface(null, Typeface.BOLD);
                tv16.setText(R.string.DialogAssicurazione);

                LL17.addView(tv16);
                LL_root.addView(LL17);

                LinearLayout LL18 = new LinearLayout(c);
                LL18.setPadding(10, 10, 10, 10);
                LL18.setGravity(Gravity.CENTER_VERTICAL);
                LL18.setOrientation(LinearLayout.HORIZONTAL);

                final TextView tv17 = new TextView(c);
                tv17.setTextSize(18);
                tv17.setTypeface(null, Typeface.BOLD);
                tv17.setText(R.string.DialogDenominazione);
                tv17.setWidth(300);

                ed_DenominazioneB = new EditText(c);
                ed_DenominazioneB.setWidth(600);

                LL18.addView(tv17);
                LL18.addView(ed_DenominazioneB);
                LL_root.addView(LL18);

                LinearLayout LL19 = new LinearLayout(c);
                LL19.setPadding(10, 10, 10, 10);
                LL19.setGravity(Gravity.CENTER_VERTICAL);
                LL19.setOrientation(LinearLayout.HORIZONTAL);

                final TextView tv18 = new TextView(c);
                tv18.setTextSize(18);
                tv18.setTypeface(null, Typeface.BOLD);
                tv18.setText(R.string.DialogNpolizza);
                tv18.setWidth(300);

                ed_NumPolizzaB = new EditText(c);
                ed_NumPolizzaB.setWidth(600);

                LL19.addView(tv18);
                LL19.addView(ed_NumPolizzaB);
                LL_root.addView(LL19);

                LinearLayout LL20 = new LinearLayout(c);
                LL20.setPadding(10, 10, 10, 10);
                LL20.setGravity(Gravity.CENTER_VERTICAL);
                LL20.setOrientation(LinearLayout.HORIZONTAL);

                final TextView tv19 = new TextView(c);
                tv19.setTextSize(18);
                tv19.setTypeface(null, Typeface.BOLD);
                tv19.setText(R.string.DialogNcartaVerde);
                tv19.setWidth(300);

                ed_NumCartaVerdeB = new EditText(c);
                ed_NumCartaVerdeB.setWidth(600);

                LL20.addView(tv19);
                LL20.addView(ed_NumCartaVerdeB);
                LL_root.addView(LL20);

                LinearLayout LL21 = new LinearLayout(c);
                LL21.setPadding(10, 10, 10, 10);
                LL21.setGravity(Gravity.CENTER_VERTICAL);
                LL21.setOrientation(LinearLayout.HORIZONTAL);

                final TextView tv20 = new TextView(c);
                tv20.setTextSize(18);
                tv20.setTypeface(null, Typeface.BOLD);
                tv20.setText(R.string.DialogCertCartVerdDa);
                tv20.setWidth(300);

                tv_CertificatoDalB = new EditText(c);
                tv_CertificatoDalB.setText(formatter.format(now.getTime()));

                dp_ShowDialogCertificatoDalB = new ImageButton(getContext());
                dp_ShowDialogCertificatoDalB.setImageResource(R.drawable.calendar);

                dp_ShowDialogCertificatoDalB.setOnClickListener(
                        new View.OnClickListener() {
                            public void onClick(View v) {
                                showDatePicker(tv_CertificatoDalB);
                            }
                        });

                LL21.addView(tv20);
                LL21.addView(tv_CertificatoDalB);
                LL21.addView(dp_ShowDialogCertificatoDalB);
                LL_root.addView(LL21);

                LinearLayout LL22 = new LinearLayout(c);
                LL22.setPadding(10, 10, 10, 10);
                LL22.setGravity(Gravity.CENTER_VERTICAL);
                LL22.setOrientation(LinearLayout.HORIZONTAL);

                final TextView tv21 = new TextView(c);
                tv21.setTextSize(18);
                tv21.setTypeface(null, Typeface.BOLD);
                tv21.setText(R.string.DialogCertCartVerdAl);
                tv21.setWidth(300);

                tv_CertificatoAlB = new EditText(c);
                tv_CertificatoAlB.setText(formatter.format(now.getTime()));

                dp_ShowDialogCertificatoAlB = new ImageButton(getContext());
                dp_ShowDialogCertificatoAlB.setImageResource(R.drawable.calendar);

                dp_ShowDialogCertificatoAlB.setOnClickListener(
                        new View.OnClickListener() {
                            public void onClick(View v) {
                                showDatePicker(tv_CertificatoAlB);
                            }
                        });

                LL22.addView(tv21);
                LL22.addView(tv_CertificatoAlB);
                LL22.addView(dp_ShowDialogCertificatoAlB);
                LL_root.addView(LL22);

                LinearLayout LL23 = new LinearLayout(c);
                LL23.setPadding(10, 10, 10, 10);
                LL23.setGravity(Gravity.CENTER_VERTICAL);
                LL23.setOrientation(LinearLayout.HORIZONTAL);

                final TextView tv22 = new TextView(c);
                tv22.setTextSize(18);
                tv22.setTypeface(null, Typeface.BOLD);
                tv22.setText(R.string.DialogAgenzia);
                tv22.setWidth(300);

                ed_AgenziaB = new EditText(c);
                ed_AgenziaB.setWidth(600);

                LL23.addView(tv22);
                LL23.addView(ed_AgenziaB);
                LL_root.addView(LL23);

                LinearLayout LL24 = new LinearLayout(c);
                LL24.setPadding(10, 10, 10, 10);
                LL24.setGravity(Gravity.CENTER_VERTICAL);
                LL24.setOrientation(LinearLayout.HORIZONTAL);

                final TextView tv23 = new TextView(c);
                tv23.setTextSize(18);
                tv23.setTypeface(null, Typeface.BOLD);
                tv23.setText(R.string.DialogDenominazione);
                tv23.setWidth(300);

                ed_DenominazioneAgenziaB = new EditText(c);
                ed_DenominazioneAgenziaB.setWidth(600);

                LL24.addView(tv23);
                LL24.addView(ed_DenominazioneAgenziaB);
                LL_root.addView(LL24);

                LinearLayout LL25 = new LinearLayout(c);
                LL25.setPadding(10, 10, 10, 10);
                LL25.setGravity(Gravity.CENTER_VERTICAL);
                LL25.setOrientation(LinearLayout.HORIZONTAL);

                final TextView tv24 = new TextView(c);
                tv24.setTextSize(18);
                tv24.setTypeface(null, Typeface.BOLD);
                tv24.setText(R.string.DialogIndirizzo);
                tv24.setWidth(300);

                ed_IndirizzoAgenziaB = new EditText(c);
                ed_IndirizzoAgenziaB.setWidth(600);

                LL25.addView(tv24);
                LL25.addView(ed_IndirizzoAgenziaB);
                LL_root.addView(LL25);

                LinearLayout LL26 = new LinearLayout(c);
                LL26.setPadding(10, 10, 10, 10);
                LL26.setGravity(Gravity.CENTER_VERTICAL);
                LL26.setOrientation(LinearLayout.HORIZONTAL);

                final TextView tv25 = new TextView(c);
                tv25.setTextSize(18);
                tv25.setTypeface(null, Typeface.BOLD);
                tv25.setText(R.string.DialogStato);
                tv25.setWidth(300);

                ed_StatoAgenziaB = new EditText(c);
                ed_StatoAgenziaB.setWidth(600);

                LL26.addView(tv25);
                LL26.addView(ed_StatoAgenziaB);
                LL_root.addView(LL26);

                LinearLayout LL27 = new LinearLayout(c);
                LL27.setPadding(10, 10, 10, 10);
                LL27.setGravity(Gravity.CENTER_VERTICAL);
                LL27.setOrientation(LinearLayout.HORIZONTAL);

                final TextView tv26 = new TextView(c);
                tv26.setTextSize(18);
                tv26.setTypeface(null, Typeface.BOLD);
                tv26.setText(R.string.DialogTelEmail);
                tv26.setWidth(300);

                ed_TelEmailAgenziaB = new EditText(c);
                ed_TelEmailAgenziaB.setWidth(600);

                LL27.addView(tv26);
                LL27.addView(ed_TelEmailAgenziaB);
                LL_root.addView(LL27);

                LinearLayout LL28 = new LinearLayout(c);
                LL28.setPadding(10, 10, 10, 10);
                LL28.setGravity(Gravity.CENTER_VERTICAL);
                LL28.setOrientation(LinearLayout.HORIZONTAL);

                final TextView tv27 = new TextView(c);
                tv27.setTextSize(18);
                tv27.setTypeface(null, Typeface.BOLD);
                tv27.setText(R.string.DialogPolizza);
                tv27.setWidth(550);

                final RadioButton[] rb = new RadioButton[2];

                rgPolizzaDanniMaterialiB = new RadioGroup(c);
                rgPolizzaDanniMaterialiB.setOrientation(RadioGroup.HORIZONTAL);

                rb[0] = new RadioButton(c);
                rgPolizzaDanniMaterialiB.addView(rb[0]);
                rb[0].setText("SI");

                rb[1] = new RadioButton(c);
                rgPolizzaDanniMaterialiB.addView(rb[1]);
                rb[1].setText("NO");

                LL28.addView(tv27);
                LL28.addView(rgPolizzaDanniMaterialiB);
                LL_root.addView(LL28);

                LinearLayout LL29 = new LinearLayout(c);
                LL29.setPadding(10, 10, 10, 10);
                LL29.setOrientation(LinearLayout.HORIZONTAL);

                final TextView tv28 = new TextView(c);
                tv28.setTextSize(30);
                tv28.setTypeface(null, Typeface.BOLD);
                tv28.setText(R.string.DialogConducente);
                LL29.addView(tv28);
                LL_root.addView(LL29);

                LinearLayout LL30 = new LinearLayout(c);
                LL30.setPadding(10, 10, 10, 10);
                LL30.setGravity(Gravity.CENTER_VERTICAL);
                LL30.setOrientation(LinearLayout.HORIZONTAL);

                final TextView tv29 = new TextView(c);
                tv29.setTextSize(18);
                tv29.setTypeface(null, Typeface.BOLD);
                tv29.setText(R.string.DialogCognome);
                tv29.setWidth(300);

                ed_ConducenteCognomeB = new EditText(c);
                ed_ConducenteCognomeB.setWidth(600);

                LL30.addView(tv29);
                LL30.addView(ed_ConducenteCognomeB);
                LL_root.addView(LL30);

                LinearLayout LL31 = new LinearLayout(c);
                LL31.setPadding(10, 10, 10, 10);
                LL31.setGravity(Gravity.CENTER_VERTICAL);
                LL31.setOrientation(LinearLayout.HORIZONTAL);

                final TextView tv30 = new TextView(c);
                tv30.setTextSize(18);
                tv30.setTypeface(null, Typeface.BOLD);
                tv30.setText(R.string.DialogNome);
                tv30.setWidth(300);

                ed_ConducenteNomeB = new EditText(c);
                ed_ConducenteNomeB.setWidth(600);

                LL31.addView(tv30);
                LL31.addView(ed_ConducenteNomeB);
                LL_root.addView(LL31);

                LinearLayout LL32 = new LinearLayout(c);
                LL32.setPadding(10, 10, 10, 10);
                LL32.setGravity(Gravity.CENTER_VERTICAL);
                LL32.setOrientation(LinearLayout.HORIZONTAL);

                final TextView tv31 = new TextView(c);
                tv31.setTextSize(18);
                tv31.setTypeface(null, Typeface.BOLD);
                tv31.setText(R.string.DialogDataNascita);
                tv31.setWidth(300);

                tv_ConducenteDataNascitaB = new TextView(c);
                tv_ConducenteDataNascitaB.setText(formatter.format(now.getTime()));

                dp_ShowDialogDataNascitaB = new ImageButton(getContext());
                dp_ShowDialogDataNascitaB.setImageResource(R.drawable.calendar);

                dp_ShowDialogDataNascitaB.setOnClickListener(
                        new View.OnClickListener() {
                            public void onClick(View v) {
                                showDatePicker(tv_ConducenteDataNascitaB);
                            }
                        });

                LL32.addView(tv31);
                LL32.addView(tv_ConducenteDataNascitaB);
                LL32.addView(dp_ShowDialogDataNascitaB);
                LL_root.addView(LL32);

                LinearLayout LL33 = new LinearLayout(c);
                LL33.setPadding(10, 10, 10, 10);
                LL33.setGravity(Gravity.CENTER_VERTICAL);
                LL33.setOrientation(LinearLayout.HORIZONTAL);

                final TextView tv32 = new TextView(c);
                tv32.setTextSize(18);
                tv32.setTypeface(null, Typeface.BOLD);
                tv32.setText(R.string.DialogCF);
                tv32.setWidth(300);

                ed_ConducenteCodiceFiscaleB = new EditText(c);
                ed_ConducenteCodiceFiscaleB.setWidth(600);

                LL33.addView(tv32);
                LL33.addView(ed_ConducenteCodiceFiscaleB);
                LL_root.addView(LL33);

                LinearLayout LL34 = new LinearLayout(c);
                LL34.setPadding(10, 10, 10, 10);
                LL34.setGravity(Gravity.CENTER_VERTICAL);
                LL34.setOrientation(LinearLayout.HORIZONTAL);

                final TextView tv33 = new TextView(c);
                tv33.setTextSize(18);
                tv33.setTypeface(null, Typeface.BOLD);
                tv33.setText(R.string.DialogIndirizzo);
                tv33.setWidth(300);

                ed_ConducenteIndirizzoB = new EditText(c);
                ed_ConducenteIndirizzoB.setWidth(600);

                LL34.addView(tv33);
                LL34.addView(ed_ConducenteIndirizzoB);
                LL_root.addView(LL34);

                LinearLayout LL35 = new LinearLayout(c);
                LL35.setPadding(10, 10, 10, 10);
                LL35.setGravity(Gravity.CENTER_VERTICAL);
                LL35.setOrientation(LinearLayout.HORIZONTAL);

                final TextView tv34 = new TextView(c);
                tv34.setTextSize(18);
                tv34.setTypeface(null, Typeface.BOLD);
                tv34.setText(R.string.DialogStato);
                tv34.setWidth(300);

                ed_ConducenteStatoB = new EditText(c);
                ed_ConducenteStatoB.setWidth(600);

                LL35.addView(tv34);
                LL35.addView(ed_ConducenteStatoB);
                LL_root.addView(LL35);

                LinearLayout LL36 = new LinearLayout(c);
                LL36.setPadding(10, 10, 10, 10);
                LL36.setGravity(Gravity.CENTER_VERTICAL);
                LL36.setOrientation(LinearLayout.HORIZONTAL);

                final TextView tv35 = new TextView(c);
                tv35.setTextSize(18);
                tv35.setTypeface(null, Typeface.BOLD);
                tv35.setText(R.string.DialogTelEmail);
                tv35.setWidth(300);

                ed_ConducenteTelEmailB = new EditText(c);
                ed_ConducenteTelEmailB.setWidth(600);

                LL36.addView(tv35);
                LL36.addView(ed_ConducenteTelEmailB);
                LL_root.addView(LL36);

                LinearLayout LL37 = new LinearLayout(c);
                LL37.setPadding(10, 10, 10, 10);
                LL37.setGravity(Gravity.CENTER_VERTICAL);
                LL37.setOrientation(LinearLayout.HORIZONTAL);

                final TextView tv36 = new TextView(c);
                tv36.setTextSize(18);
                tv36.setTypeface(null, Typeface.BOLD);
                tv36.setText(R.string.DialogPatente);
                tv36.setWidth(300);

                ed_ConducentePatenteB = new EditText(c);
                ed_ConducentePatenteB.setWidth(600);

                LL37.addView(tv36);
                LL37.addView(ed_ConducentePatenteB);
                LL_root.addView(LL37);

                LinearLayout LL38 = new LinearLayout(c);
                LL38.setPadding(10, 10, 10, 10);
                LL38.setGravity(Gravity.CENTER_VERTICAL);
                LL38.setOrientation(LinearLayout.HORIZONTAL);

                final TextView tv37 = new TextView(c);
                tv37.setTextSize(18);
                tv37.setTypeface(null, Typeface.BOLD);
                tv37.setText(R.string.DialogPatenteCat);
                tv37.setWidth(300);

                ed_ConducenteCategoriaPatenteB = new EditText(c);
                ed_ConducenteCategoriaPatenteB.setWidth(600);

                LL38.addView(tv37);
                LL38.addView(ed_ConducenteCategoriaPatenteB);
                LL_root.addView(LL38);

                LinearLayout LL39 = new LinearLayout(c);
                LL39.setPadding(10, 10, 10, 10);
                LL39.setGravity(Gravity.CENTER_VERTICAL);
                LL39.setOrientation(LinearLayout.HORIZONTAL);

                final TextView tv38 = new TextView(c);
                tv38.setTextSize(18);
                tv38.setTypeface(null, Typeface.BOLD);
                tv38.setText(R.string.DialogPatenteValida);
                tv38.setWidth(300);

                tv_ConducenteValiditaPatenteB = new TextView(c);
                tv_ConducenteValiditaPatenteB.setText(formatter.format(now.getTime()));

                dp_ShowDialogValiditaB = new ImageButton(getContext());
                dp_ShowDialogValiditaB.setImageResource(R.drawable.calendar);

                dp_ShowDialogValiditaB.setOnClickListener(
                        new View.OnClickListener() {
                            public void onClick(View v) {
                                showDatePicker(tv_ConducenteValiditaPatenteB);
                            }
                        });

                LL39.addView(tv38);
                LL39.addView(tv_ConducenteValiditaPatenteB);
                LL39.addView(dp_ShowDialogValiditaB);
                LL_root.addView(LL39);

                LinearLayout LL40 = new LinearLayout(c);
                LL40.setPadding(10, 10, 10, 10);
                LL40.setOrientation(LinearLayout.HORIZONTAL);

                final TextView tv39 = new TextView(c);
                tv39.setTextSize(30);
                tv39.setTypeface(null, Typeface.BOLD);
                tv39.setText(R.string.DialogPuntoUrto);
                LL40.addView(tv39);
                LL_root.addView(LL40);

                LinearLayout LL40_1 = new LinearLayout(c);
                LL40_1.setPadding(10, 10, 10, 10);
                LL40_1.setOrientation(LinearLayout.HORIZONTAL);

                Button getUrtoB = new Button(c);
                getUrtoB.setText("Urto B");

                if (getUrtoB != null)
                    getUrtoB.setOnClickListener(new View.OnClickListener() {
                        public void onClick(View view) {
                            Intent intent = new Intent(c, PuntoUrto.class);
                            c.startActivity(intent);
                        }
                    });
                LL40_1.addView(getUrtoB);
                LL_root.addView(LL40_1);

                LinearLayout LL41 = new LinearLayout(c);
                LL41.setPadding(10, 10, 10, 10);
                LL41.setOrientation(LinearLayout.HORIZONTAL);

                final TextView tv40 = new TextView(c);
                tv40.setTextSize(30);
                tv40.setTypeface(null, Typeface.BOLD);
                tv40.setText(R.string.DialogDanniVisibile);
                LL41.addView(tv40);
                LL_root.addView(LL41);

                LinearLayout LL42 = new LinearLayout(c);
                LL42.setPadding(10, 10, 10, 10);
                LL42.setGravity(Gravity.CENTER_VERTICAL);
                LL42.setOrientation(LinearLayout.HORIZONTAL);

                ed_DanniVisibiliB = new EditText(c);
                ed_DanniVisibiliB.setWidth(600);

                LL42.addView(ed_DanniVisibiliB);
                LL_root.addView(LL42);

                LinearLayout LL43 = new LinearLayout(c);
                LL43.setPadding(10, 10, 10, 10);
                LL43.setOrientation(LinearLayout.HORIZONTAL);

                final TextView tv41 = new TextView(c);
                tv41.setTextSize(30);
                tv41.setTypeface(null, Typeface.BOLD);
                tv41.setText(R.string.DialogOsservazioni);

                LL43.addView(tv41);
                LL_root.addView(LL43);

                LinearLayout LL44 = new LinearLayout(c);
                LL44.setPadding(10, 10, 10, 10);
                LL44.setGravity(Gravity.CENTER_VERTICAL);
                LL44.setOrientation(LinearLayout.HORIZONTAL);

                ed_OsservazioniB = new EditText(c);
                ed_OsservazioniB.setWidth(600);

                LL44.addView(ed_OsservazioniB);
                LL_root.addView(LL44);

                sw.addView(LL_root);
                bindTab3();
                return sw;
            }
        });
        mTabHost.addTab(tab3);

        // create tab 4
        TabHost.TabSpec tab4 = setupTab(new TextView(this.getContext()), c.getString(R.string.DialogCAICircostanze));
        tab4.setContent(new TabContentFactory() {
            public View createTabContent(String tag) {
                ScrollView sw = new ScrollView(c);
                LinearLayout LL_root = new LinearLayout(c);
                //LL_root.setPadding(10, 10, 10, 10);
                LL_root.setOrientation(LinearLayout.VERTICAL);

                LinearLayout LL1 = new LinearLayout(c);
                //LL1.setPadding(10, 10, 10, 10);
                LL1.setOrientation(LinearLayout.HORIZONTAL);

                final TextView tv1 = new TextView(c);
                tv1.setTextSize(30);
                tv1.setPadding(10, 0, 0, 0);
                tv1.setBackgroundColor(Color.rgb(224, 240, 255));
                tv1.setTypeface(null, Typeface.BOLD);
                tv1.setText(R.string.DialogCAIVeicoloA);

                final TextView tv2 = new TextView(c);
                tv2.setTextSize(30);
                tv2.setPadding(10, 0, 0, 0);
                tv2.setBackgroundColor(Color.rgb(255, 255, 224));
                tv2.setTypeface(null, Typeface.BOLD);
                tv2.setText(R.string.DialogCAIVeicoloB);

                LL1.addView(tv1, new LinearLayout.LayoutParams(0, LinearLayout.LayoutParams.WRAP_CONTENT, 0.5f));
                LL1.addView(tv2, new LinearLayout.LayoutParams(0, LinearLayout.LayoutParams.WRAP_CONTENT, 0.5f));
                LL_root.addView(LL1);

                LinearLayout LL2 = new LinearLayout(c);
                LL2.setOrientation(LinearLayout.HORIZONTAL);

                cb_FermataSostaA = new CheckBox(c);
                cb_FermataSostaA.setPadding(0, 10, 0, 10);
                cb_FermataSostaA.setBackgroundColor(Color.rgb(224, 240, 255));

                final TextView tv3 = new TextView(c);
                tv3.setTextSize(18);
                tv3.setTypeface(null, Typeface.BOLD);
                tv3.setGravity(Gravity.CENTER);
                tv3.setText(R.string.DialogFermataSosta);

                cb_FermataSostaB = new CheckBox(c);
                cb_FermataSostaB.setPadding(0, 10, 0, 10);
                cb_FermataSostaB.setBackgroundColor(Color.rgb(255, 255, 224));

                LL2.addView(cb_FermataSostaA);
                LL2.addView(tv3, new LinearLayout.LayoutParams(0, LinearLayout.LayoutParams.WRAP_CONTENT, 0.5f));
                LL2.addView(cb_FermataSostaB);
                LL_root.addView(LL2);

                LinearLayout LL3 = new LinearLayout(c);
                LL3.setOrientation(LinearLayout.HORIZONTAL);

                cb_RipartivaFA = new CheckBox(c);
                cb_RipartivaFA.setPadding(0, 10, 0, 10);
                cb_RipartivaFA.setBackgroundColor(Color.rgb(224, 240, 255));

                final TextView tv4 = new TextView(c);
                tv4.setTextSize(18);
                tv4.setTypeface(null, Typeface.BOLD);
                tv4.setGravity(Gravity.CENTER);
                tv4.setText(R.string.DialogRipartiva);

                cb_RipartivaFB = new CheckBox(c);
                cb_RipartivaFB.setPadding(0, 10, 0, 10);
                cb_RipartivaFB.setBackgroundColor(Color.rgb(255, 255, 224));

                LL3.addView(cb_RipartivaFA);
                LL3.addView(tv4, new LinearLayout.LayoutParams(0, LinearLayout.LayoutParams.WRAP_CONTENT, 0.5f));
                LL3.addView(cb_RipartivaFB);
                LL_root.addView(LL3);

                LinearLayout LL4 = new LinearLayout(c);
                LL4.setOrientation(LinearLayout.HORIZONTAL);

                cb_StavaParcheggiandoA = new CheckBox(c);
                cb_StavaParcheggiandoA.setPadding(0, 10, 0, 10);
                cb_StavaParcheggiandoA.setBackgroundColor(Color.rgb(224, 240, 255));

                final TextView tv5 = new TextView(c);
                tv5.setTextSize(18);
                tv5.setTypeface(null, Typeface.BOLD);
                tv5.setGravity(Gravity.CENTER);
                tv5.setText(R.string.DialogStavaParcheggiando);

                cb_StavaParcheggiandoB = new CheckBox(c);
                cb_StavaParcheggiandoB.setPadding(0, 10, 0, 10);
                cb_StavaParcheggiandoB.setBackgroundColor(Color.rgb(255, 255, 224));

                LL4.addView(cb_StavaParcheggiandoA);
                LL4.addView(tv5, new LinearLayout.LayoutParams(0, LinearLayout.LayoutParams.WRAP_CONTENT, 0.5f));
                LL4.addView(cb_StavaParcheggiandoB);
                LL_root.addView(LL4);

                LinearLayout LL5 = new LinearLayout(c);
                LL5.setOrientation(LinearLayout.HORIZONTAL);

                cb_UscivaDaUnParcheggioA = new CheckBox(c);
                cb_UscivaDaUnParcheggioA.setPadding(0, 10, 0, 10);
                cb_UscivaDaUnParcheggioA.setBackgroundColor(Color.rgb(224, 240, 255));

                final TextView tv6 = new TextView(c);
                tv6.setTextSize(18);
                tv6.setTypeface(null, Typeface.BOLD);
                tv6.setGravity(Gravity.CENTER);
                tv6.setText(R.string.DialogUscivaDaUnParcheggio);

                cb_UscivaDaUnParcheggioB = new CheckBox(c);
                cb_UscivaDaUnParcheggioB.setPadding(0, 10, 0, 10);
                cb_UscivaDaUnParcheggioB.setBackgroundColor(Color.rgb(255, 255, 224));

                LL5.addView(cb_UscivaDaUnParcheggioA);
                LL5.addView(tv6, new LinearLayout.LayoutParams(0, LinearLayout.LayoutParams.WRAP_CONTENT, 0.5f));
                LL5.addView(cb_UscivaDaUnParcheggioB);
                LL_root.addView(LL5);

                LinearLayout LL6 = new LinearLayout(c);
                LL6.setOrientation(LinearLayout.HORIZONTAL);

                cb_EntravaInParcheggioA = new CheckBox(c);
                cb_EntravaInParcheggioA.setPadding(0, 10, 0, 10);
                cb_EntravaInParcheggioA.setBackgroundColor(Color.rgb(224, 240, 255));

                final TextView tv7 = new TextView(c);
                tv7.setTextSize(18);
                tv7.setTypeface(null, Typeface.BOLD);
                tv7.setGravity(Gravity.CENTER);
                tv7.setText(R.string.DialogEntravaInParcheggio);

                cb_EntravaInParcheggioB = new CheckBox(c);
                cb_EntravaInParcheggioB.setPadding(0, 10, 0, 10);
                cb_EntravaInParcheggioB.setBackgroundColor(Color.rgb(255, 255, 224));

                LL6.addView(cb_EntravaInParcheggioA);
                LL6.addView(tv7, new LinearLayout.LayoutParams(0, LinearLayout.LayoutParams.WRAP_CONTENT, 0.5f));
                LL6.addView(cb_EntravaInParcheggioB);
                LL_root.addView(LL6);

                LinearLayout LL7 = new LinearLayout(c);
                LL7.setOrientation(LinearLayout.HORIZONTAL);

                cb_ImmettevaInUnaPiazzaRotativoA = new CheckBox(c);
                cb_ImmettevaInUnaPiazzaRotativoA.setPadding(0, 10, 0, 10);
                cb_ImmettevaInUnaPiazzaRotativoA.setBackgroundColor(Color.rgb(224, 240, 255));

                final TextView tv8 = new TextView(c);
                tv8.setTextSize(18);
                tv8.setTypeface(null, Typeface.BOLD);
                tv8.setGravity(Gravity.CENTER);
                tv8.setText(R.string.DialogImmettevaInUnaPiazzaRotativo);

                cb_ImmettevaInUnaPiazzaRotativoB = new CheckBox(c);
                cb_ImmettevaInUnaPiazzaRotativoB.setPadding(0, 10, 0, 10);
                cb_ImmettevaInUnaPiazzaRotativoB.setBackgroundColor(Color.rgb(255, 255, 224));

                LL7.addView(cb_ImmettevaInUnaPiazzaRotativoA);
                LL7.addView(tv8, new LinearLayout.LayoutParams(0, LinearLayout.LayoutParams.WRAP_CONTENT, 0.5f));
                LL7.addView(cb_ImmettevaInUnaPiazzaRotativoB);
                LL_root.addView(LL7);

                LinearLayout LL8 = new LinearLayout(c);
                LL8.setOrientation(LinearLayout.HORIZONTAL);

                cb_CircolavaInUnaPiazzaRotativoA = new CheckBox(c);
                cb_CircolavaInUnaPiazzaRotativoA.setPadding(0, 10, 0, 10);
                cb_CircolavaInUnaPiazzaRotativoA.setBackgroundColor(Color.rgb(224, 240, 255));

                final TextView tv9 = new TextView(c);
                tv9.setTextSize(18);
                tv9.setTypeface(null, Typeface.BOLD);
                tv9.setGravity(Gravity.CENTER);
                tv9.setText(R.string.DialogCircolavaInUnaPiazzaRotativo);

                cb_CircolavaInUnaPiazzaRotativoB = new CheckBox(c);
                cb_CircolavaInUnaPiazzaRotativoB.setPadding(0, 10, 0, 10);
                cb_CircolavaInUnaPiazzaRotativoB.setBackgroundColor(Color.rgb(255, 255, 224));

                LL8.addView(cb_CircolavaInUnaPiazzaRotativoA);
                LL8.addView(tv9, new LinearLayout.LayoutParams(0, LinearLayout.LayoutParams.WRAP_CONTENT, 0.5f));
                LL8.addView(cb_CircolavaInUnaPiazzaRotativoB);
                LL_root.addView(LL8);

                LinearLayout LL9 = new LinearLayout(c);
                LL9.setOrientation(LinearLayout.HORIZONTAL);

                cb_TamponavaA = new CheckBox(c);
                cb_TamponavaA.setPadding(0, 10, 0, 10);
                cb_TamponavaA.setBackgroundColor(Color.rgb(224, 240, 255));

                final TextView tv10 = new TextView(c);
                tv10.setTextSize(18);
                tv10.setTypeface(null, Typeface.BOLD);
                tv10.setGravity(Gravity.CENTER);
                tv10.setText(R.string.DialogTamponava);

                cb_TamponavaB = new CheckBox(c);
                cb_TamponavaB.setPadding(0, 10, 0, 10);
                cb_TamponavaB.setBackgroundColor(Color.rgb(255, 255, 224));

                LL9.addView(cb_TamponavaA);
                LL9.addView(tv10, new LinearLayout.LayoutParams(0, LinearLayout.LayoutParams.WRAP_CONTENT, 0.5f));
                LL9.addView(cb_TamponavaB);
                LL_root.addView(LL9);

                LinearLayout LL11 = new LinearLayout(c);
                LL11.setOrientation(LinearLayout.HORIZONTAL);

                cb_ProcedevaStessoVersoFilaDiversaA = new CheckBox(c);
                cb_ProcedevaStessoVersoFilaDiversaA.setPadding(0, 10, 0, 10);
                cb_ProcedevaStessoVersoFilaDiversaA.setBackgroundColor(Color.rgb(224, 240, 255));

                final TextView tv12 = new TextView(c);
                tv12.setTextSize(18);
                tv12.setTypeface(null, Typeface.BOLD);
                tv12.setGravity(Gravity.CENTER);
                tv12.setText(R.string.DialogProcedevaStessoVersoFilaDiversa);

                cb_ProcedevaStessoVersoFilaDiversaB = new CheckBox(c);
                cb_ProcedevaStessoVersoFilaDiversaB.setPadding(0, 10, 0, 10);
                cb_ProcedevaStessoVersoFilaDiversaB.setBackgroundColor(Color.rgb(255, 255, 224));

                LL11.addView(cb_ProcedevaStessoVersoFilaDiversaA);
                LL11.addView(tv12, new LinearLayout.LayoutParams(0, LinearLayout.LayoutParams.WRAP_CONTENT, 0.5f));
                LL11.addView(cb_ProcedevaStessoVersoFilaDiversaB);
                LL_root.addView(LL11);

                LinearLayout LL12 = new LinearLayout(c);
                LL12.setOrientation(LinearLayout.HORIZONTAL);

                cb_CambiavaFilaA = new CheckBox(c);
                cb_CambiavaFilaA.setPadding(0, 10, 0, 10);
                cb_CambiavaFilaA.setBackgroundColor(Color.rgb(224, 240, 255));

                final TextView tv13 = new TextView(c);
                tv13.setTextSize(18);
                tv13.setTypeface(null, Typeface.BOLD);
                tv13.setGravity(Gravity.CENTER);
                tv13.setText(R.string.DialogCambiavaFila);

                cb_CambiavaFilaB = new CheckBox(c);
                cb_CambiavaFilaB.setPadding(0, 10, 0, 10);
                cb_CambiavaFilaB.setBackgroundColor(Color.rgb(255, 255, 224));

                LL12.addView(cb_CambiavaFilaA);
                LL12.addView(tv13, new LinearLayout.LayoutParams(0, LinearLayout.LayoutParams.WRAP_CONTENT, 0.5f));
                LL12.addView(cb_CambiavaFilaB);
                LL_root.addView(LL12);

                LinearLayout LL13 = new LinearLayout(c);
                LL13.setOrientation(LinearLayout.HORIZONTAL);

                cb_SorpassavaA = new CheckBox(c);
                cb_SorpassavaA.setPadding(0, 10, 0, 10);
                cb_SorpassavaA.setBackgroundColor(Color.rgb(224, 240, 255));

                final TextView tv14 = new TextView(c);
                tv14.setTextSize(18);
                tv14.setTypeface(null, Typeface.BOLD);
                tv14.setGravity(Gravity.CENTER);
                tv14.setText(R.string.DialogSorpassava);

                cb_SorpassavaB = new CheckBox(c);
                cb_SorpassavaB.setPadding(0, 10, 0, 10);
                cb_SorpassavaB.setBackgroundColor(Color.rgb(255, 255, 224));

                LL13.addView(cb_SorpassavaA);
                LL13.addView(tv14, new LinearLayout.LayoutParams(0, LinearLayout.LayoutParams.WRAP_CONTENT, 0.5f));
                LL13.addView(cb_SorpassavaB);
                LL_root.addView(LL13);

                LinearLayout LL14 = new LinearLayout(c);
                LL14.setOrientation(LinearLayout.HORIZONTAL);

                cb_GiravaDestraA = new CheckBox(c);
                cb_GiravaDestraA.setPadding(0, 10, 0, 10);
                cb_GiravaDestraA.setBackgroundColor(Color.rgb(224, 240, 255));

                final TextView tv15 = new TextView(c);
                tv15.setTextSize(18);
                tv15.setTypeface(null, Typeface.BOLD);
                tv15.setGravity(Gravity.CENTER);
                tv15.setText(R.string.DialogGiravaDestra);

                cb_GiravaDestraB = new CheckBox(c);
                cb_GiravaDestraB.setPadding(0, 10, 0, 10);
                cb_GiravaDestraB.setBackgroundColor(Color.rgb(255, 255, 224));

                LL14.addView(cb_GiravaDestraA);
                LL14.addView(tv15, new LinearLayout.LayoutParams(0, LinearLayout.LayoutParams.WRAP_CONTENT, 0.5f));
                LL14.addView(cb_GiravaDestraB);
                LL_root.addView(LL14);

                LinearLayout LL15 = new LinearLayout(c);
                LL15.setOrientation(LinearLayout.HORIZONTAL);

                cb_GiravaSinistraA = new CheckBox(c);
                cb_GiravaSinistraA.setPadding(0, 10, 0, 10);
                cb_GiravaSinistraA.setBackgroundColor(Color.rgb(224, 240, 255));

                final TextView tv16 = new TextView(c);
                tv16.setTextSize(18);
                tv16.setTypeface(null, Typeface.BOLD);
                tv16.setGravity(Gravity.CENTER);
                tv16.setText(R.string.DialogGiravaSinistra);

                cb_GiravaSinistraB = new CheckBox(c);
                cb_GiravaSinistraB.setPadding(0, 10, 0, 10);
                cb_GiravaSinistraB.setBackgroundColor(Color.rgb(255, 255, 224));

                LL15.addView(cb_GiravaSinistraA);
                LL15.addView(tv16, new LinearLayout.LayoutParams(0, LinearLayout.LayoutParams.WRAP_CONTENT, 0.5f));
                LL15.addView(cb_GiravaSinistraB);
                LL_root.addView(LL15);

                LinearLayout LL16 = new LinearLayout(c);
                LL16.setOrientation(LinearLayout.HORIZONTAL);

                cb_RetrocedevaA = new CheckBox(c);
                cb_RetrocedevaA.setPadding(0, 10, 0, 10);
                cb_RetrocedevaA.setBackgroundColor(Color.rgb(224, 240, 255));

                final TextView tv17 = new TextView(c);
                tv17.setTextSize(18);
                tv17.setTypeface(null, Typeface.BOLD);
                tv17.setGravity(Gravity.CENTER);
                tv17.setText(R.string.DialogGiravaSinistra);

                cb_RetrocedevaB = new CheckBox(c);
                cb_RetrocedevaB.setPadding(0, 10, 0, 10);
                cb_RetrocedevaB.setBackgroundColor(Color.rgb(255, 255, 224));

                LL16.addView(cb_RetrocedevaA);
                LL16.addView(tv17, new LinearLayout.LayoutParams(0, LinearLayout.LayoutParams.WRAP_CONTENT, 0.5f));
                LL16.addView(cb_RetrocedevaB);
                LL_root.addView(LL16);

                LinearLayout LL17 = new LinearLayout(c);
                LL17.setOrientation(LinearLayout.HORIZONTAL);

                cb_InvadevaSensoContrarioA = new CheckBox(c);
                cb_InvadevaSensoContrarioA.setPadding(0, 10, 0, 10);
                cb_InvadevaSensoContrarioA.setBackgroundColor(Color.rgb(224, 240, 255));

                final TextView tv18 = new TextView(c);
                tv18.setTextSize(18);
                tv18.setTypeface(null, Typeface.BOLD);
                tv18.setGravity(Gravity.CENTER);
                tv18.setText(R.string.DialogInvadevaSensoContrario);

                cb_InvadevaSensoContrarioB = new CheckBox(c);
                cb_InvadevaSensoContrarioB.setPadding(0, 10, 0, 10);
                cb_InvadevaSensoContrarioB.setBackgroundColor(Color.rgb(255, 255, 224));

                LL17.addView(cb_InvadevaSensoContrarioA);
                LL17.addView(tv18, new LinearLayout.LayoutParams(0, LinearLayout.LayoutParams.WRAP_CONTENT, 0.5f));
                LL17.addView(cb_InvadevaSensoContrarioB);
                LL_root.addView(LL17);

                LinearLayout LL18 = new LinearLayout(c);
                LL18.setOrientation(LinearLayout.HORIZONTAL);

                cb_PrevenivaDaDestraA = new CheckBox(c);
                cb_PrevenivaDaDestraA.setPadding(0, 10, 0, 10);
                cb_PrevenivaDaDestraA.setBackgroundColor(Color.rgb(224, 240, 255));

                final TextView tv19 = new TextView(c);
                tv19.setTextSize(18);
                tv19.setTypeface(null, Typeface.BOLD);
                tv19.setGravity(Gravity.CENTER);
                tv19.setText(R.string.DialogPrevenivaDaDestra);

                cb_PrevenivaDaDestraB = new CheckBox(c);
                cb_PrevenivaDaDestraB.setPadding(0, 10, 0, 10);
                cb_PrevenivaDaDestraB.setBackgroundColor(Color.rgb(255, 255, 224));

                LL18.addView(cb_PrevenivaDaDestraA);
                LL18.addView(tv19, new LinearLayout.LayoutParams(0, LinearLayout.LayoutParams.WRAP_CONTENT, 0.5f));
                LL18.addView(cb_PrevenivaDaDestraB);
                LL_root.addView(LL18);

                LinearLayout LL19 = new LinearLayout(c);
                LL19.setOrientation(LinearLayout.HORIZONTAL);

                cb_NonAvevaOsservatoSegnaleA = new CheckBox(c);
                cb_NonAvevaOsservatoSegnaleA.setPadding(0, 10, 0, 10);
                cb_NonAvevaOsservatoSegnaleA.setBackgroundColor(Color.rgb(224, 240, 255));

                final TextView tv20 = new TextView(c);
                tv20.setTextSize(18);
                tv20.setTypeface(null, Typeface.BOLD);
                tv20.setGravity(Gravity.CENTER);
                tv20.setText(R.string.DialogNonAvevaOsservatoSegnale);

                cb_NonAvevaOsservatoSegnaleB = new CheckBox(c);
                cb_NonAvevaOsservatoSegnaleB.setPadding(0, 10, 0, 10);
                cb_NonAvevaOsservatoSegnaleB.setBackgroundColor(Color.rgb(255, 255, 224));

                LL19.addView(cb_NonAvevaOsservatoSegnaleA);
                LL19.addView(tv20, new LinearLayout.LayoutParams(0, LinearLayout.LayoutParams.WRAP_CONTENT, 0.5f));
                LL19.addView(cb_NonAvevaOsservatoSegnaleB);
                LL_root.addView(LL19);

                sw.addView(LL_root);
                return sw;
            }
        });
        mTabHost.addTab(tab4);

        // create tab 5
        TabHost.TabSpec tab5 = setupTab(new TextView(this.getContext()), c.getString(R.string.DialogCAIGrafico));
        tab5.setContent(new TabContentFactory() {
            public View createTabContent(String tag) {
                ScrollView sw = new ScrollView(c);

                Button getGrafico = new Button(c);
                getGrafico.setText(R.string.DialogAddGraficoIncidente);

                if (getGrafico != null)
                    getGrafico.setOnClickListener(new View.OnClickListener() {
                        public void onClick(View view) {
                            Intent intent = new Intent(cont_graf, ScriviTouch.class);
                            c.startActivity(intent);
                        }
                    });

                sw.addView(getGrafico);
                return sw;
            }
        });

        mTabHost.addTab(tab5);

        // create tab 6
        TabHost.TabSpec tab6 = setupTab(new TextView(this.getContext()), c.getString(R.string.DialogCAIFirme));
        tab6.setContent(new TabContentFactory() {
            public View createTabContent(String tag) {
                ScrollView sw = new ScrollView(c);

                LinearLayout LL_root = new LinearLayout(c);
                LL_root.setPadding(10, 10, 10, 10);
                LL_root.setOrientation(LinearLayout.VERTICAL);

                LinearLayout LL1 = new LinearLayout(c);
                LL1.setPadding(10, 10, 10, 10);
                LL1.setOrientation(LinearLayout.HORIZONTAL);

                Button getFirmaA = new Button(c);
                getFirmaA.setText(R.string.DialogAddFirmaA);

                if (getFirmaA != null)
                    getFirmaA.setOnClickListener(new View.OnClickListener() {
                        public void onClick(View view) {
                            Intent intent = new Intent(c, ScriviTouch.class);
                            c.startActivity(intent);
                        }
                    });
                LL1.addView(getFirmaA);
                LL_root.addView(LL1);

                LinearLayout LL2 = new LinearLayout(c);
                LL2.setPadding(10, 10, 10, 10);
                LL2.setOrientation(LinearLayout.HORIZONTAL);

                Button getFirmaB = new Button(c);
                getFirmaB.setText(R.string.DialogAddFirmaB);

                if (getFirmaB != null)
                    getFirmaB.setOnClickListener(new View.OnClickListener() {
                        public void onClick(View view) {
                            Intent intent = new Intent(c, ScriviTouch.class);
                            c.startActivity(intent);
                        }
                    });
                LL2.addView(getFirmaB);
                LL_root.addView(LL2);

                sw.addView(LL_root);
                return sw;
            }
        });
        mTabHost.addTab(tab6);

//	        // create tab 7
//	        TabHost.TabSpec tab7 = setupTab(new TextView(this.getContext()),c.getString(R.string.DialogCAIFoto));
//	        tab6.setContent(R.id.LinearLayout7);
//	        mTabHost.addTab(tab7);
//        
        // create tab 8
        TabHost.TabSpec tab8 = setupTab(new TextView(this.getContext()), c.getString(R.string.DialogCAISalva));
        tab8.setContent(new TabContentFactory() {
            public View createTabContent(String tag) {
                ScrollView sw = new ScrollView(c);

                LinearLayout LL_root = new LinearLayout(c);
                LL_root.setPadding(10, 10, 10, 10);
                LL_root.setOrientation(LinearLayout.VERTICAL);

                LinearLayout LL1 = new LinearLayout(c);
                LL1.setPadding(10, 10, 10, 10);
                LL1.setOrientation(LinearLayout.HORIZONTAL);

                Button btn_salva = new Button(c);
                btn_salva.setText(R.string.DialogCAISalva);

                if (btn_salva != null)
                    btn_salva.setOnClickListener(new View.OnClickListener() {
                        public void onClick(View view) {
                            if (onCloseEventListner != null) onCloseEventListner.onClose(d);
                            //save();
                            d.dismiss();
                        }
                    });
                LL1.addView(btn_salva);
                LL_root.addView(LL1);

                sw.addView(LL_root);
                return sw;
            }
        });
        mTabHost.addTab(tab8);
    }

    public DataCAI save() {
        ModuloCAI mcai = null;
        if (cai != null) {
            mcai = cai.getCid();
            cai.setU("");
            cai.setCtl("");
        } else {
            cai = new DataCAI();
            mcai = new ModuloCAI();
        }

        mcai.setP1(displayData.getText().toString());
        mcai.setP2(ed_Luogo.getText().toString());

        mcai.setP3(rg_feriti.getCheckedRadioButtonId() != 0);
        mcai.setP4_1(rg_DanniVeicoli.getCheckedRadioButtonId() != 0);
        mcai.setP4_2(rg_DanniNoVeicoli.getCheckedRadioButtonId() != 0);

        VeicoloCAI VeicoloA = new VeicoloCAI();
        VeicoloCAI VeicoloB = new VeicoloCAI();

        String listStringA = "";
        for (String s : appointmentVeiA) {
            listStringA += s + ",";
        }

        VeicoloA.setP5(listStringA);                                                    //Contraente/Assicurato - Testimoni
        if (ed_CognomeA != null) {
            VeicoloA.setP6_1(ed_CognomeA.getText().toString());                        //Contraente/Assicurato - Cognome
            VeicoloA.setP6_2(ed_NomeA.getText().toString());                            //Contraente/Assicurato - Nome
            VeicoloA.setP6_3(ed_CFPIA.getText().toString());                            //Contraente/Assicurato - CodiceFiscale/Piva
            VeicoloA.setP6_4(ed_IndirizzoA.getText().toString());                        //Contraente/Assicurato - Indirizzo
            VeicoloA.setP6_5(ed_CAPA.getText().toString());                            //Contraente/Assicurato - CAP
            VeicoloA.setP6_6(ed_StatoA.getText().toString());                            //Contraente/Assicurato - Stato
            VeicoloA.setP6_7(ed_TelEmailA.getText().toString());                        //Contraente/Assicurato - N.Tel/Email
            VeicoloA.setP7_1(ed_MarcaA.getText().toString());                            //Veicolo - A motore - Marca Tipo
            VeicoloA.setP7_2(ed_TargaA.getText().toString());                            //Veicolo - A motore - Targa/Telaio
            VeicoloA.setP7_3(ed_ImmatricolazioneA.getText().toString());                //Veicolo - A motore - Stato immatricolazione
            VeicoloA.setP7_4(ed_TargaRA.getText().toString());                        //Veicolo - Rimorchio - Targa/Telaio
            VeicoloA.setP7_5(ed_ImmatricolazioneRA.getText().toString());                //Veicolo - Rimorchio - Stato immatricolazione
            VeicoloA.setP8_1(ed_DenominazioneA.getText().toString());                    //Assicurazione - Denominazione
            VeicoloA.setP8_2(ed_NumPolizzaA.getText().toString());                    //Assicurazione - N. Polizza
            VeicoloA.setP8_3(ed_NumCartaVerdeA.getText().toString());                    //Assicurazione - N. carta verde
            VeicoloA.setP8_4_1(tv_CertificatoDalA.getText().toString());                //Assicurazione - Certificato valido dal
            VeicoloA.setP8_4_2(tv_CertificatoAlA.getText().toString());                //Assicurazione - Certificato valido al
            VeicoloA.setP8_5(ed_AgenziaA.getText().toString());                        //Assicurazione - Agenzia
            VeicoloA.setP8_6(ed_DenominazioneAgenziaA.getText().toString());            //Assicurazione - Agenzia Denominazione
            VeicoloA.setP8_7(ed_IndirizzoAgenziaA.getText().toString());                //Assicurazione - Agenzia indirizzo
            VeicoloA.setP8_8(ed_StatoAgenziaA.getText().toString());                    //Assicurazione - Agenzia stato
            VeicoloA.setP8_9(ed_TelEmailAgenziaA.getText().toString());                //Assicurazione - Tel/Email
            VeicoloA.setP8_10(rgPolizzaDanniMaterialiA.getCheckedRadioButtonId() != 0);    //Assicurazione - Copertura danni materiali al proprio veicolo
            VeicoloA.setP9_1(ed_ConducenteCognomeA.getText().toString());            //Conducente - Cognome
            VeicoloA.setP9_2(ed_ConducenteNomeA.getText().toString());                //Conducente - Nome
            VeicoloA.setP9_3(tv_ConducenteDataNascitaA.getText().toString());           //Conducente - Data nascita
            VeicoloA.setP9_4(ed_ConducenteCodiceFiscaleA.getText().toString());         //Conducente - Codice Fiscale
            VeicoloA.setP9_5(ed_ConducenteIndirizzoA.getText().toString());            //Conducente - Indirizzo
            VeicoloA.setP9_6(ed_ConducenteStatoA.getText().toString());                //Conducente - Stato
            VeicoloA.setP9_7(ed_ConducenteTelEmailA.getText().toString());            //Conducente - Tel/Email
            VeicoloA.setP9_8(ed_ConducentePatenteA.getText().toString());            //Conducente - Patente N
            VeicoloA.setP9_10(ed_ConducenteCategoriaPatenteA.getText().toString());     //Conducente - Categoria patente
            VeicoloA.setP9_11(tv_ConducenteValiditaPatenteA.getText().toString());      //Conducente - Validità patente
            //	    VeicoloA.setP10(ed_TelEmailAgenziaA.getText().toString());            		//Punto d'urto (base 64)
            VeicoloA.setP11(ed_DanniVisibiliA.getText().toString());                    //Danni visibili

            if (cb_FermataSostaA != null) {
                List<Integer> p12_a = new ArrayList<Integer>();
                p12_a.add((cb_FermataSostaA.isChecked()) ? 1 : 0);
                p12_a.add((cb_RipartivaFA.isChecked()) ? 1 : 0);
                p12_a.add((cb_StavaParcheggiandoA.isChecked()) ? 1 : 0);
                p12_a.add((cb_UscivaDaUnParcheggioA.isChecked()) ? 1 : 0);
                p12_a.add((cb_EntravaInParcheggioA.isChecked()) ? 1 : 0);
                p12_a.add((cb_ImmettevaInUnaPiazzaRotativoA.isChecked()) ? 1 : 0);
                p12_a.add((cb_CircolavaInUnaPiazzaRotativoA.isChecked()) ? 1 : 0);
                p12_a.add((cb_TamponavaA.isChecked()) ? 1 : 0);
                p12_a.add((cb_ProcedevaStessoVersoFilaDiversaA.isChecked()) ? 1 : 0);
                p12_a.add((cb_CambiavaFilaA.isChecked()) ? 1 : 0);
                p12_a.add((cb_SorpassavaA.isChecked()) ? 1 : 0);
                p12_a.add((cb_GiravaDestraA.isChecked()) ? 1 : 0);
                p12_a.add((cb_GiravaSinistraA.isChecked()) ? 1 : 0);
                p12_a.add((cb_RetrocedevaA.isChecked()) ? 1 : 0);
                p12_a.add((cb_InvadevaSensoContrarioA.isChecked()) ? 1 : 0);
                p12_a.add((cb_PrevenivaDaDestraA.isChecked()) ? 1 : 0);
                p12_a.add((cb_NonAvevaOsservatoSegnaleA.isChecked()) ? 1 : 0);
                VeicoloA.setP12(p12_a);                                                    //Circostanze dell'incidente Array
            }
            VeicoloA.setP14(ed_OsservazioniA.getText().toString());                        //osservazioni
            //	    VeicoloA.setP15(ed_TelEmailAgenziaA.getText().toString()); 			 		//Firma (base 64)
        }

        String listStringB = "";
        for (String s : appointmentVeiB) {
            listStringB += s + ",";
        }
        VeicoloB.setP5(listStringB);                                                    //Contraente/Assicurato - Testimoni
        if (ed_CognomeB != null) {
            VeicoloB.setP6_1(ed_CognomeB.getText().toString());                        //Contraente/Assicurato - Cognome
            VeicoloB.setP6_2(ed_NomeB.getText().toString());                            //Contraente/Assicurato - Nome
            VeicoloB.setP6_3(ed_CFPIB.getText().toString());                            //Contraente/Assicurato - CodiceFiscale/Piva
            VeicoloB.setP6_4(ed_IndirizzoB.getText().toString());                    //Contraente/Assicurato - Indirizzo
            VeicoloB.setP6_5(ed_CAPB.getText().toString());                            //Contraente/Assicurato - CAP
            VeicoloB.setP6_6(ed_StatoB.getText().toString());                        //Contraente/Assicurato - Stato
            VeicoloB.setP6_7(ed_TelEmailB.getText().toString());                        //Contraente/Assicurato - N.Tel/Email
            VeicoloB.setP7_1(ed_MarcaB.getText().toString());                        //Veicolo - A motore - Marca Tipo
            VeicoloB.setP7_2(ed_TargaB.getText().toString());                            //Veicolo - A motore - Targa/Telaio
            VeicoloB.setP7_3(ed_ImmatricolazioneB.getText().toString());                //Veicolo - A motore - Stato immatricolazione
            VeicoloB.setP7_4(ed_TargaRB.getText().toString());                        //Veicolo - Rimorchio - Targa/Telaio
            VeicoloB.setP7_5(ed_ImmatricolazioneRB.getText().toString());            //Veicolo - Rimorchio - Stato immatricolazione
            VeicoloB.setP8_1(ed_DenominazioneB.getText().toString());                //Assicurazione - Denominazione
            VeicoloB.setP8_2(ed_NumPolizzaB.getText().toString());                    //Assicurazione - N. Polizza
            VeicoloB.setP8_3(ed_NumCartaVerdeB.getText().toString());                //Assicurazione - N. carta verde
            VeicoloB.setP8_4_1(tv_CertificatoDalB.getText().toString());                //Assicurazione - Certificato valido dal
            VeicoloB.setP8_4_2(tv_CertificatoAlB.getText().toString());                //Assicurazione - Certificato valido al
            VeicoloB.setP8_5(ed_AgenziaB.getText().toString());                        //Assicurazione - Agenzia
            VeicoloB.setP8_6(ed_DenominazioneAgenziaB.getText().toString());            //Assicurazione - Agenzia Denominazione
            VeicoloB.setP8_7(ed_IndirizzoAgenziaB.getText().toString());                //Assicurazione - Agenzia indirizzo
            VeicoloB.setP8_8(ed_StatoAgenziaB.getText().toString());                    //Assicurazione - Agenzia stato
            VeicoloB.setP8_9(ed_TelEmailAgenziaB.getText().toString());                //Assicurazione - Tel/Email
            VeicoloB.setP8_10(rgPolizzaDanniMaterialiB.getCheckedRadioButtonId() != 0); //Assicurazione - Copertura danni materiali al proprio veicolo
            VeicoloB.setP8_10(rgPolizzaDanniMaterialiB.getCheckedRadioButtonId() != 0);    //Assicurazione - Copertura danni materiali al proprio veicolo
            VeicoloB.setP9_1(ed_ConducenteCognomeB.getText().toString());            //Conducente - Cognome
            VeicoloB.setP9_2(ed_ConducenteNomeB.getText().toString());                //Conducente - Nome
            VeicoloB.setP9_3(tv_ConducenteDataNascitaB.getText().toString());           //Conducente - Data nascita
            VeicoloB.setP9_4(ed_ConducenteCodiceFiscaleB.getText().toString());         //Conducente - Codice Fiscale
            VeicoloB.setP9_5(ed_ConducenteIndirizzoB.getText().toString());            //Conducente - Indirizzo
            VeicoloB.setP9_6(ed_ConducenteStatoB.getText().toString());                //Conducente - Stato
            VeicoloB.setP9_7(ed_ConducenteTelEmailB.getText().toString());            //Conducente - Tel/Email
            VeicoloB.setP9_8(ed_ConducentePatenteB.getText().toString());            //Conducente - Patente N
            VeicoloB.setP9_10(ed_ConducenteCategoriaPatenteB.getText().toString());     //Conducente - Categoria patente
            VeicoloB.setP9_11(tv_ConducenteValiditaPatenteB.getText().toString());      //Conducente - Validità patente
            //	    VeicoloB.setP10(ed_TelEmailAgenziaA.getText().toString());            		//Punto d'urto (base 64)
            VeicoloB.setP11(ed_DanniVisibiliB.getText().toString());                    //Danni visibili

            if (cb_FermataSostaB != null) {
                List<Integer> p12_b = new ArrayList<Integer>();
                p12_b.add((cb_FermataSostaB.isChecked()) ? 1 : 0);
                p12_b.add((cb_RipartivaFB.isChecked()) ? 1 : 0);
                p12_b.add((cb_StavaParcheggiandoB.isChecked()) ? 1 : 0);
                p12_b.add((cb_UscivaDaUnParcheggioB.isChecked()) ? 1 : 0);
                p12_b.add((cb_EntravaInParcheggioB.isChecked()) ? 1 : 0);
                p12_b.add((cb_ImmettevaInUnaPiazzaRotativoB.isChecked()) ? 1 : 0);
                p12_b.add((cb_CircolavaInUnaPiazzaRotativoB.isChecked()) ? 1 : 0);
                p12_b.add((cb_TamponavaB.isChecked()) ? 1 : 0);
                p12_b.add((cb_ProcedevaStessoVersoFilaDiversaB.isChecked()) ? 1 : 0);
                p12_b.add((cb_CambiavaFilaB.isChecked()) ? 1 : 0);
                p12_b.add((cb_SorpassavaB.isChecked()) ? 1 : 0);
                p12_b.add((cb_GiravaDestraB.isChecked()) ? 1 : 0);
                p12_b.add((cb_GiravaSinistraB.isChecked()) ? 1 : 0);
                p12_b.add((cb_RetrocedevaB.isChecked()) ? 1 : 0);
                p12_b.add((cb_InvadevaSensoContrarioB.isChecked()) ? 1 : 0);
                p12_b.add((cb_PrevenivaDaDestraB.isChecked()) ? 1 : 0);
                p12_b.add((cb_NonAvevaOsservatoSegnaleB.isChecked()) ? 1 : 0);
                VeicoloB.setP12(p12_b);                                                    //Circostanze dell'incidente Array
            }

            VeicoloB.setP14(ed_OsservazioniB.getText().toString());                        //osservazioni
            //	    VeicoloB.setP15(ed_TelEmailAgenziaA.getText().toString()); 			 		//Firma (base 64)
        }
        mcai.setA(VeicoloA);
        mcai.setB(VeicoloB);

//      Public p13 As String   //??

        cai.setCid(mcai);
        return cai;
    }

    private void addItemsVeiA(String item) {
        if (item.length() > 0) {
            this.appointmentVeiA.add(item);
            this.aaVeiA.notifyDataSetChanged();
            this.ed_VeiA.setText("");
        }
    }

    private void addItemsVeiB(String item) {
        if (item.length() > 0) {
            this.appointmentVeiB.add(item);
            this.aaVeiB.notifyDataSetChanged();
            this.ed_VeiB.setText("");
        }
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

    public void bindTab1() {
        if (cai != null) {
            ModuloCAI mcai = cai.getCid();
            if (mcai.getP1() != null) displayData.setText(mcai.getP1().toString());
            ed_Luogo.setText(mcai.getP2());

            if (mcai.getP3() != null) rg_feriti.check((mcai.getP3()) ? 1 : 0);
            if (mcai.getP4_1() != null) rg_DanniVeicoli.check((mcai.getP4_1()) ? 1 : 0);
            if (mcai.getP4_2() != null) rg_DanniNoVeicoli.check((mcai.getP4_2()) ? 1 : 0);

            VeicoloCAI VeicoloA = cai.getCid().getA();
            String VeiA = VeicoloA.getP5();

            String[] array = VeiA.split(",");
            for (String str : array) {
                appointmentVeiA.add(str);
                //System.out.println(str.replace('#',' '));
            }

            String listStringA = "";
            for (String s : appointmentVeiA) {
                listStringA += s + ",";
            }

            VeicoloA.setP5(listStringA);
        }
    }

    public void bindTab2() {
        if (cai != null) {
            VeicoloCAI VeicoloA = cai.getCid().getA();

//		String listStringA = "";
//		for (String s : appointmentVeiA){listStringA += s + ",";}
//		
//		VeicoloA.setP5(listStringA);		             					 		//Contraente/Assicurato - Testimoni

            if (VeicoloA.getP6_1() != null)
                ed_CognomeA.setText(VeicoloA.getP6_1().toString());                        //Contraente/Assicurato - Cognome
            if (VeicoloA.getP6_2() != null)
                ed_NomeA.setText(VeicoloA.getP6_2().toString());                            //Contraente/Assicurato - Nome
            if (VeicoloA.getP6_3() != null)
                ed_CFPIA.setText(VeicoloA.getP6_3().toString());                            //Contraente/Assicurato - CodiceFiscale/Piva
            if (VeicoloA.getP6_4() != null)
                ed_IndirizzoA.setText(VeicoloA.getP6_4().toString());                        //Contraente/Assicurato - Indirizzo
            if (VeicoloA.getP6_5() != null)
                ed_CAPA.setText(VeicoloA.getP6_5().toString());                            //Contraente/Assicurato - CAP
            if (VeicoloA.getP6_6() != null)
                ed_StatoA.setText(VeicoloA.getP6_6().toString());                            //Contraente/Assicurato - Stato
            if (VeicoloA.getP6_7() != null)
                ed_TelEmailA.setText(VeicoloA.getP6_7().toString());                        //Contraente/Assicurato - N.Tel/Email
            if (VeicoloA.getP7_1() != null)
                ed_MarcaA.setText(VeicoloA.getP7_1().toString());                            //Veicolo - A motore - Marca Tipo
            if (VeicoloA.getP7_2() != null)
                ed_TargaA.setText(VeicoloA.getP7_2().toString());                            //Veicolo - A motore - Targa/Telaio
            if (VeicoloA.getP7_3() != null)
                ed_ImmatricolazioneA.setText(VeicoloA.getP7_3().toString());                //Veicolo - A motore - Stato immatricolazione
            if (VeicoloA.getP7_4() != null)
                ed_TargaRA.setText(VeicoloA.getP7_4().toString());                        //Veicolo - Rimorchio - Targa/Telaio
            if (VeicoloA.getP7_5() != null)
                ed_ImmatricolazioneRA.setText(VeicoloA.getP7_5().toString());                //Veicolo - Rimorchio - Stato immatricolazione
            if (VeicoloA.getP8_1() != null)
                ed_DenominazioneA.setText(VeicoloA.getP8_1().toString());                    //Assicurazione - Denominazione
            if (VeicoloA.getP8_2() != null)
                ed_NumPolizzaA.setText(VeicoloA.getP8_2().toString());                    //Assicurazione - N. Polizza
            if (VeicoloA.getP8_3() != null)
                ed_NumCartaVerdeA.setText(VeicoloA.getP8_3().toString());                    //Assicurazione - N. carta verde
            if (VeicoloA.getP8_4_1() != null)
                tv_CertificatoDalA.setText(VeicoloA.getP8_4_1().toString());                //Assicurazione - Certificato valido dal
            if (VeicoloA.getP8_4_2() != null)
                tv_CertificatoAlA.setText(VeicoloA.getP8_4_2().toString());                //Assicurazione - Certificato valido al
            if (VeicoloA.getP8_5() != null)
                ed_AgenziaA.setText(VeicoloA.getP8_5().toString());                        //Assicurazione - Agenzia
            if (VeicoloA.getP8_6() != null)
                ed_DenominazioneAgenziaA.setText(VeicoloA.getP8_6().toString());            //Assicurazione - Agenzia Denominazione
            if (VeicoloA.getP8_7() != null)
                ed_IndirizzoAgenziaA.setText(VeicoloA.getP8_7().toString());                //Assicurazione - Agenzia indirizzo
            if (VeicoloA.getP8_8() != null)
                ed_StatoAgenziaA.setText(VeicoloA.getP8_8().toString());                    //Assicurazione - Agenzia stato
            if (VeicoloA.getP8_9() != null)
                ed_TelEmailAgenziaA.setText(VeicoloA.getP8_9().toString());                //Assicurazione - Tel/Email
            if (VeicoloA.getP8_10() != null)
                rgPolizzaDanniMaterialiA.setSelected(VeicoloA.getP8_10().toString() != "0");    //Assicurazione - Copertura danni materiali al proprio veicolo
            if (VeicoloA.getP9_1() != null)
                ed_ConducenteCognomeA.setText(VeicoloA.getP9_1().toString());            //Conducente - Cognome
            if (VeicoloA.getP9_2() != null)
                ed_ConducenteNomeA.setText(VeicoloA.getP9_2().toString());                //Conducente - Nome
            if (VeicoloA.getP9_3() != null)
                tv_ConducenteDataNascitaA.setText(VeicoloA.getP9_3().toString());           //Conducente - Data nascita
            if (VeicoloA.getP9_4() != null)
                ed_ConducenteCodiceFiscaleA.setText(VeicoloA.getP9_4().toString());         //Conducente - Codice Fiscale
            if (VeicoloA.getP9_5() != null)
                ed_ConducenteIndirizzoA.setText(VeicoloA.getP9_5().toString());            //Conducente - Indirizzo
            if (VeicoloA.getP9_6() != null)
                ed_ConducenteStatoA.setText(VeicoloA.getP9_6().toString());                //Conducente - Stato
            if (VeicoloA.getP9_7() != null)
                ed_ConducenteTelEmailA.setText(VeicoloA.getP9_7().toString());            //Conducente - Tel/Email
            if (VeicoloA.getP9_8() != null)
                ed_ConducentePatenteA.setText(VeicoloA.getP9_8().toString());            //Conducente - Patente N
            if (VeicoloA.getP9_10() != null)
                ed_ConducenteCategoriaPatenteA.setText(VeicoloA.getP9_10().toString());     //Conducente - Categoria patente
            if (VeicoloA.getP9_11() != null)
                tv_ConducenteValiditaPatenteA.setText(VeicoloA.getP9_11().toString());      //Conducente - Validità patente
//	    VeicoloA.setP10(ed_TelEmailAgenziaA.getText().toString());            		//Punto d'urto (base 64)
            if (VeicoloA.getP11() != null)
                ed_DanniVisibiliA.setText(VeicoloA.getP11().toString());                    //Danni visibili
//	    VeicoloA.setP12(ed_TelEmailAgenziaA.getText().toString());     		 		//Circostanze dell'incidente Array 
            if (VeicoloA.getP14() != null)
                ed_OsservazioniA.setText(VeicoloA.getP14().toString());                        //osservazioni
//	    VeicoloA.setP15(ed_TelEmailAgenziaA.getText().toString()); 			 		//Firma (base 64)
        }
    }

    public void bindTab3() {
        if (cai != null) {
            VeicoloCAI VeicoloB = cai.getCid().getB();
            String listStringB = "";
            for (String s : appointmentVeiB) {
                listStringB += s + ",";
            }
            VeicoloB.setP5(listStringB);                                                //Contraente/Assicurato - Testimoni

            if (VeicoloB.getP6_1() != null)
                ed_CognomeB.setText(VeicoloB.getP6_1().toString());                        //Contraente/Assicurato - Cognome
            if (VeicoloB.getP6_2() != null)
                ed_NomeB.setText(VeicoloB.getP6_2().toString());                            //Contraente/Assicurato - Nome
            if (VeicoloB.getP6_3() != null)
                ed_CFPIB.setText(VeicoloB.getP6_3().toString());                            //Contraente/Assicurato - CodiceFiscale/Piva
            if (VeicoloB.getP6_4() != null)
                ed_IndirizzoB.setText(VeicoloB.getP6_4().toString());                    //Contraente/Assicurato - Indirizzo
            if (VeicoloB.getP6_5() != null)
                ed_CAPB.setText(VeicoloB.getP6_5().toString());                            //Contraente/Assicurato - CAP
            if (VeicoloB.getP6_6() != null)
                ed_StatoB.setText(VeicoloB.getP6_6().toString());                        //Contraente/Assicurato - Stato
            if (VeicoloB.getP6_7() != null)
                ed_TelEmailB.setText(VeicoloB.getP6_7().toString());                        //Contraente/Assicurato - N.Tel/Email
            if (VeicoloB.getP7_1() != null)
                ed_MarcaB.setText(VeicoloB.getP7_1().toString());                        //Veicolo - A motore - Marca Tipo
            if (VeicoloB.getP7_2() != null)
                ed_TargaB.setText(VeicoloB.getP7_2().toString());                            //Veicolo - A motore - Targa/Telaio
            if (VeicoloB.getP7_3() != null)
                ed_ImmatricolazioneB.setText(VeicoloB.getP7_3().toString());                //Veicolo - A motore - Stato immatricolazione
            if (VeicoloB.getP7_4() != null)
                ed_TargaRB.setText(VeicoloB.getP7_4().toString());                        //Veicolo - Rimorchio - Targa/Telaio
            if (VeicoloB.getP7_5() != null)
                ed_ImmatricolazioneRB.setText(VeicoloB.getP7_5().toString());            //Veicolo - Rimorchio - Stato immatricolazione
            if (VeicoloB.getP8_1() != null)
                ed_DenominazioneB.setText(VeicoloB.getP8_1().toString());                //Assicurazione - Denominazione
            if (VeicoloB.getP8_2() != null)
                ed_NumPolizzaB.setText(VeicoloB.getP8_2().toString());                    //Assicurazione - N. Polizza
            if (VeicoloB.getP8_3() != null)
                ed_NumCartaVerdeB.setText(VeicoloB.getP8_3().toString());                //Assicurazione - N. carta verde
            if (VeicoloB.getP8_4_1() != null)
                tv_CertificatoDalB.setText(VeicoloB.getP8_4_1().toString());                //Assicurazione - Certificato valido dal
            if (VeicoloB.getP8_4_2() != null)
                tv_CertificatoAlB.setText(VeicoloB.getP8_4_2().toString());                //Assicurazione - Certificato valido al
            if (VeicoloB.getP8_5() != null)
                ed_AgenziaB.setText(VeicoloB.getP8_5().toString());                        //Assicurazione - Agenzia
            if (VeicoloB.getP8_6() != null)
                ed_DenominazioneAgenziaB.setText(VeicoloB.getP8_6().toString());            //Assicurazione - Agenzia Denominazione
            if (VeicoloB.getP8_7() != null)
                ed_IndirizzoAgenziaB.setText(VeicoloB.getP8_7().toString());                //Assicurazione - Agenzia indirizzo
            if (VeicoloB.getP8_8() != null)
                ed_StatoAgenziaB.setText(VeicoloB.getP8_8().toString());                    //Assicurazione - Agenzia stato
            if (VeicoloB.getP8_9() != null)
                ed_TelEmailAgenziaB.setText(VeicoloB.getP8_9().toString());                //Assicurazione - Tel/Email
            if (VeicoloB.getP8_10() != null)
                rgPolizzaDanniMaterialiB.setSelected(VeicoloB.getP8_10().toString() != "0");    //Assicurazione - Copertura danni materiali al proprio veicolo
            if (VeicoloB.getP9_1() != null)
                ed_ConducenteCognomeB.setText(VeicoloB.getP9_1().toString());            //Conducente - Cognome
            if (VeicoloB.getP9_2() != null)
                ed_ConducenteNomeB.setText(VeicoloB.getP9_2().toString());                //Conducente - Nome
            if (VeicoloB.getP9_3() != null)
                tv_ConducenteDataNascitaB.setText(VeicoloB.getP9_3().toString());           //Conducente - Data nascita
            if (VeicoloB.getP9_4() != null)
                ed_ConducenteCodiceFiscaleB.setText(VeicoloB.getP9_4().toString());         //Conducente - Codice Fiscale
            if (VeicoloB.getP9_5() != null)
                ed_ConducenteIndirizzoB.setText(VeicoloB.getP9_5().toString());            //Conducente - Indirizzo
            if (VeicoloB.getP9_6() != null)
                ed_ConducenteStatoB.setText(VeicoloB.getP9_6().toString());                //Conducente - Stato
            if (VeicoloB.getP9_7() != null)
                ed_ConducenteTelEmailB.setText(VeicoloB.getP9_7().toString());            //Conducente - Tel/Email
            if (VeicoloB.getP9_8() != null)
                ed_ConducentePatenteB.setText(VeicoloB.getP9_8().toString());            //Conducente - Patente N
            if (VeicoloB.getP9_10() != null)
                ed_ConducenteCategoriaPatenteB.setText(VeicoloB.getP9_10().toString());     //Conducente - Categoria patente
            if (VeicoloB.getP9_11() != null)
                tv_ConducenteValiditaPatenteB.setText(VeicoloB.getP9_11().toString());      //Conducente - Validità patente
//	    VeicoloB.setP10(ed_TelEmailAgenziaA.getText().toString());            		//Punto d'urto (base 64)
            if (VeicoloB.getP11() != null)
                ed_DanniVisibiliB.setText(VeicoloB.getP11().toString());                    //Danni visibili
//	    VeicoloB.setP12(ed_TelEmailAgenziaA.getText().toString());     		 		//Circostanze dell'incidente Array 
            if (VeicoloB.getP14() != null)
                ed_OsservazioniB.setText(VeicoloB.getP14().toString());                        //osservazioni
//	    VeicoloB.setP15(ed_TelEmailAgenziaA.getText().toString()); 			 		//Firma (base 64)

//		mcai.setA(VeicoloA);
//		mcai.setB(VeicoloB);
//
////      Public p13 As String   //??
//		
//		cai.setCid(mcai);
        }
    }

    public void showTimePicker() {

        LayoutInflater inflater = (LayoutInflater) getLayoutInflater();
        final AlertDialog.Builder dialogBuilder = new AlertDialog.Builder(this.getContext());
        View customView = inflater.inflate(R.layout.timepicker_layout, null);
        dialogBuilder.setView(customView);

        final TimePicker timePicker = (TimePicker) customView.findViewById(R.id.timePicker);
        timePicker.setIs24HourView(true);

        dialogBuilder.setPositiveButton("Scegli",
                new DialogInterface.OnClickListener() {
                    @Override
                    public void onClick(DialogInterface dialog, int which) {
                        String aTime = new StringBuilder().append(timePicker.getCurrentHour()).append(':').append(timePicker.getCurrentMinute()).toString();
                        displayTime.setText(aTime);
                        dialog.dismiss();
                    }
                }
        );

        dialogBuilder.setNegativeButton(
                "Annulla",
                new DialogInterface.OnClickListener() {
                    @Override
                    public void onClick(DialogInterface dialog, int which) {
                        dialog.dismiss();
                    }
                }
        );

        final AlertDialog dialog = dialogBuilder.create();
        dialogBuilder.setTitle(R.string.DialogDataIncidente);
        dialog.show();
    }

    private static String pad(int c) {
        if (c >= 10)
            return String.valueOf(c);
        else
            return "0" + String.valueOf(c);
    }

    public void showDatePicker(final TextView a) {
        // Initialization
        LayoutInflater inflater = (LayoutInflater) getLayoutInflater();
        final AlertDialog.Builder dialogBuilder = new AlertDialog.Builder(this.getContext());
        View customView = inflater.inflate(R.layout.datepicker_layout, null);
        dialogBuilder.setView(customView);

        //final Calendar now = Calendar.getInstance();
        final DatePicker datePicker = (DatePicker) customView.findViewById(R.id.dialog_datepicker);
        final TextView dateTextView = (TextView) customView.findViewById(R.id.dialog_dateview);

        // Minimum date
        Calendar minDate = Calendar.getInstance();
        try {
            try {
                minDate.setTime(formatter.parse("12/12/2010"));
            } catch (java.text.ParseException e) {
                // TODO Auto-generated catch block
                e.printStackTrace();
            }
        } catch (ParseException e) {
            e.printStackTrace();
        }
        datePicker.setMinDate(minDate.getTimeInMillis());
        // View settings
        dialogBuilder.setTitle(R.string.DialogDataIncidente);
        Calendar choosenDate = Calendar.getInstance();
        int year = choosenDate.get(Calendar.YEAR);
        int month = choosenDate.get(Calendar.MONTH);
        int day = choosenDate.get(Calendar.DAY_OF_MONTH);
        try {
            Date choosenDateFromUI = formatter.parse(displayData.getText().toString());
            choosenDate.setTime(choosenDateFromUI);
            year = choosenDate.get(Calendar.YEAR);
            month = choosenDate.get(Calendar.MONTH);
            day = choosenDate.get(Calendar.DAY_OF_MONTH);
        } catch (Exception e) {
            e.printStackTrace();
        }
        Calendar dateToDisplay = Calendar.getInstance();
        dateToDisplay.set(year, month, day);
        dateTextView.setText(formatter.format(dateToDisplay.getTime()));
        // Buttons
        dialogBuilder.setNegativeButton(
                "Annulla",
                new DialogInterface.OnClickListener() {
                    @Override
                    public void onClick(DialogInterface dialog, int which) {
                        dialog.dismiss();
                    }
                }
        );
        dialogBuilder.setPositiveButton(
                "Scegli",
                new DialogInterface.OnClickListener() {
                    @Override
                    public void onClick(DialogInterface dialog, int which) {
                        Calendar choosen = Calendar.getInstance();
                        choosen.set(
                                datePicker.getYear(),
                                datePicker.getMonth(),
                                datePicker.getDayOfMonth()
                        );
                        a.setText(
                                formatter.format(choosen.getTime())
                        );
                        dialog.dismiss();
                    }
                }
        );
        final AlertDialog dialog = dialogBuilder.create();
        datePicker.init(
                year,
                month,
                day,
                new DatePicker.OnDateChangedListener() {
                    public void onDateChanged(DatePicker view, int year,
                                              int monthOfYear, int dayOfMonth) {
                        Calendar choosenDate = Calendar.getInstance();
                        choosenDate.set(year, monthOfYear, dayOfMonth);
                        dateTextView.setText(formatter.format(choosenDate.getTime()));
                    }
                }
        );
        // Finish 
        dialog.show();
    }
}