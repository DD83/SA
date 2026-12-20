package com.org.sappPT.activity.moduli;

import android.app.DialogFragment;
import android.content.Context;
import android.content.Intent;
import android.content.pm.PackageManager.NameNotFoundException;
import android.graphics.Bitmap;
import android.graphics.BitmapFactory;
import android.location.LocationManager;
import android.net.Uri;
import android.os.Bundle;
import android.os.Environment;
import android.util.Log;
import android.view.LayoutInflater;
import android.view.View;
import android.widget.ArrayAdapter;
import android.widget.Button;
import android.widget.LinearLayout;
import android.widget.RadioButton;
import android.widget.TabHost;
import android.widget.TabHost.TabContentFactory;
import android.widget.TabHost.TabSpec;
import android.widget.TextView;

import com.org.sappPT.R;
import com.org.sappPT.activity.ErroriDialog;
import com.org.sappPT.activity.ListaSversamentoActivity;
import com.org.sappPT.db.DatabaseHelper;
import com.org.sappPT.entities.AuthorizationToken;
import com.org.sappPT.entities.anagrafica.Task;
import com.org.sappPT.entities.anagrafica.Veicolo;
import com.org.sappPT.entities.moduli.ModuloBase;
import com.org.sappPT.entities.moduli.ModuloSversamento;
import com.org.sappPT.eventlistner.OnDeleteRowEventListner;
import com.org.sappPT.fragment.BaseFragment;
import com.org.sappPT.fragment.DatePickerFragment;
import com.org.sappPT.fragment.FotoFragment;
import com.org.sappPT.fragment.InfoSversamentoFragment;
import com.org.sappPT.fragment.TimePickerFragment;
import com.org.sappPT.fragment.VeicoliSversamentoFragment;
import com.org.sappPT.list.adapter.LazyAdapter;
import com.org.sappPT.listener.TabManager;
import com.org.sappPT.login.LogInTest;
import com.org.sappPT.serviceentities.request.ServiceSversamentoUpdateRequest;
import com.org.sappPT.services.LocationService;
import com.org.sappPT.services.TaskService;
import com.org.sappPT.system.MySecurityApp;
import com.org.sappPT.utils.FotoFileFilter;
import com.org.sappPT.utils.GeneralUtilities;
import com.org.sappPT.utils.SAFile;
import com.org.sappPT.utils.SALogger;
import com.org.sappPT.utils.SchedaStorer;
import com.org.sappPT.utils.stampe.StampaSversamento;
import com.org.sappPT.view.HorizontalListView;

import java.io.File;
import java.util.ArrayList;
import java.util.Date;
import java.util.Enumeration;
import java.util.List;

public class ModuloSversamentoActivity extends BaseModuleActivity {
    public static final int SIGNATURE_ACTIVITY = 1;
    public static final int DISEGNOINCIDENTE_ACTIVITY = 3;
    private ModuloSversamento modulo;
    private List<Uri> pictures;
    private List<String> picturesNew;
    List<String> errori = new ArrayList<String>();
    List<String> listImages = new ArrayList<String>();
    protected TabHost mTabHost;
    protected TabManager mTabManager;
    //GPSTracker gps;
    public HorizontalListView _images;
    Context context;

    @Override
    public ModuloBase getModulo() {
        return modulo;
    }

    @Override
    public void setModulo(ModuloBase modulo) {
        this.modulo = (ModuloSversamento) modulo;
    }

    @Override
    public List<String> getPictures() {
        return listImages;
    }

    @Override
    public void onCreate(Bundle savedInstanceState) {
        super.onCreate(savedInstanceState);
        setContentView(R.layout.info_sversamento);

        pictures = new ArrayList<Uri>();
        picturesNew = new ArrayList<String>();
        modulo = new ModuloSversamento();

        try {
            Bundle bundle = this.getIntent().getExtras();
            String param1= null;

            if (bundle != null)
            {
                param1 = bundle.getString("protocollo");
            }

            if (param1 != null) {
                SchedaStorer ss = new SchedaStorer(ModuloSversamento.tipoModulo, param1, this);
                modulo = (ModuloSversamento) ss.get();
            } else {
                modulo.setNuovo(true);
            }
        } catch (Exception e) {
            modulo.setNuovo(true);
        }
        try {
            modulo.setVersione(getPackageManager().getPackageInfo(getPackageName(), 0).versionName);
        } catch (NameNotFoundException e1) {
            SALogger.log("GET VERSION", e1.getMessage());
        }
        pictures = modulo.getPhotos();
        if (pictures != null && pictures.size() != 0) {
            for (int jj = 0; jj < pictures.size(); jj++) {
                listImages.add(pictures.get(jj).getPath());
            }
        }
        setContentView(R.layout.modulo_base);
        this.mTabHost = (TabHost) findViewById(android.R.id.tabhost);
        this.mTabHost.setup();
        mTabHost.getTabWidget().setDividerDrawable(R.drawable.split_web);
        this.mTabManager = new TabManager(this, this.mTabHost, R.id.realtabcontent);

        String InfoGenerali = getString(R.string.InfoGenerali);
        String Veicoli = getString(R.string.Veicoli);
        String Foto = getString(R.string.Foto);
        String DinSin = getString(R.string.DinamicaSinistro);
        //String Cai = getString(R.string.CAI);

        this.mTabManager.addTab(setupTab(new TextView(this), InfoGenerali), InfoSversamentoFragment.class, null);
        this.mTabManager.addTab(setupTab(new TextView(this), Veicoli), VeicoliSversamentoFragment.class, null);
        this.mTabManager.addTab(setupTab(new TextView(this), Foto), FotoFragment.class, null);
        this.mTabManager.addTab(setupTab(new TextView(this), DinSin), com.org.sappPT.fragment.DinamicaSinistro.class, null);

        //this.mTabManager.addTab(setupTab(new TextView(this), Cai), com.org.sappPT.fragment.CAIFragment.class, null);
        //this.mTabManager.addTab(setupTab(new TextView(this),"Firma"),com.org.sappPT.fragment.SignatureFragment.class, null);

        if (savedInstanceState != null) {
            int currentTab = savedInstanceState.getInt("CurrentTab", 0);
            this.mTabHost.setCurrentTab(currentTab);
            this.mTabHost.setCurrentTabByTag(savedInstanceState.getString("tab"));
        }
    }

    public class ElementoRemoveHandler implements OnDeleteRowEventListner {
        public void onDelete(ArrayAdapter<?> adapter, int position) {

        }
    }

    private static View createTabView(final Context context, final String text) {
        View view = LayoutInflater.from(context).inflate(R.layout.tabs_bg, null);
        TextView tv = (TextView) view.findViewById(R.id.tabsText);
        tv.setText(text);
        return view;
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

    //handler Arrivo
    public void setHandlertoButton(Button bt) {
        bt.setOnClickListener(new ButtonClick2Handler());
    }

    public class ButtonClick2Handler implements View.OnClickListener {
        public void onClick(View view) {
            salvArrivo();
            getIntent().putExtra("protocollo", modulo.getProtocollo());
        }
    }

    //handler D1
    public void setHandlertoButtonD1(Button bt) {
        bt.setOnClickListener(new ButtonClickHandlerD1());
    }

    public class ButtonClickHandlerD1 implements View.OnClickListener {
        public void onClick(View view) {
            ((LinearLayout) findViewById(R.id.ll_dom1)).setVisibility(View.GONE);

            RadioButton rb_si = (RadioButton) findViewById(R.id.radio_siD1);
            RadioButton rb_no = (RadioButton) findViewById(R.id.radio_noD1);

            if (rb_si.isChecked()) {
                modulo.setEsitoDom1(true);
                ((LinearLayout) findViewById(R.id.ll_dom2)).setVisibility(View.VISIBLE);
                modulo.setDom1(true);
            } else if (rb_no.isChecked()) {
                modulo.setEsitoDom1(false);
                ((LinearLayout) findViewById(R.id.ll_dom3)).setVisibility(View.VISIBLE);
                modulo.setDom2(true);
            }
            salva();
        }
    }

    //handler D2
    public void setHandlertoButtonD2(Button bt) {
        bt.setOnClickListener(new ButtonClickHandlerD2());
    }

    public class ButtonClickHandlerD2 implements View.OnClickListener {
        public void onClick(View view) {

            ((LinearLayout) findViewById(R.id.ll_dom2)).setVisibility(View.GONE);

            RadioButton rb_si = (RadioButton) findViewById(R.id.radio_siD2);
            RadioButton rb_no = (RadioButton) findViewById(R.id.radio_noD2);

            if (rb_si.isChecked()) {
                modulo.setEsitoDom2(true);
                ((TextView) findViewById(R.id.tv_insVeicoli)).setVisibility(View.VISIBLE);
                ((TextView) findViewById(R.id.tv_insVeicoli)).setText("Sessione Terminata!");
            } else if (rb_no.isChecked()) {
                modulo.setEsitoDom2(false);
                ((LinearLayout) findViewById(R.id.ll_dom3)).setVisibility(View.VISIBLE);
            }
            modulo.setDom2(true);
            salva();
        }
    }

    //handler D3
    public void setHandlertoButtonD3(Button bt) {
        bt.setOnClickListener(new ButtonClickHandlerD3());
    }

    public class ButtonClickHandlerD3 implements View.OnClickListener {
        public void onClick(View view) {

            ((LinearLayout) findViewById(R.id.ll_dom3)).setVisibility(View.GONE);
            RadioButton rb_si = (RadioButton) findViewById(R.id.radio_siD3);
            RadioButton rb_no = (RadioButton) findViewById(R.id.radio_noD3);

            if (rb_si.isChecked()) {
                modulo.setEsitoDom3(true);

                if (modulo.getListaVeicoli().size() < 2) {
                    ((TextView) findViewById(R.id.tv_insVeicoli)).setVisibility(View.VISIBLE);
                } else if (modulo.getListaVeicoli().size() > 3) {
                    ((LinearLayout) findViewById(R.id.ll_treVeicoli)).setVisibility(View.VISIBLE);
                } else {
                    ((LinearLayout) findViewById(R.id.ll_treVeicoli)).setVisibility(View.VISIBLE);
                }
            } else if (rb_no.isChecked()) {
                modulo.setEsitoDom3(false);

                ((TextView) findViewById(R.id.tv_insVeicoli)).setVisibility(View.VISIBLE);
                ((TextView) findViewById(R.id.tv_insVeicoli)).setText("Sessione Terminata!");
            }
            modulo.setDom3(true);
            salva();
        }
    }

    //handler F1
    public void setHandlertoButtonF1(Button bt) {
        bt.setOnClickListener(new ButtonClickHandlerF1());
    }

    public class ButtonClickHandlerF1 implements View.OnClickListener {
        public void onClick(View view) {
            ((LinearLayout) findViewById(R.id.ll_fase1)).setVisibility(View.GONE);
            ((LinearLayout) findViewById(R.id.ll_fase2)).setVisibility(View.VISIBLE);

            RadioButton rb_si = (RadioButton) findViewById(R.id.radio_si1);
            RadioButton rb_no = (RadioButton) findViewById(R.id.radio_no1);

            if (rb_si.isChecked()) {
                modulo.setEsitoFase1(true);
                modulo.setPraticaAnnulataCLO(false);
                ((LinearLayout) findViewById(R.id.ll_fase2)).setVisibility(View.VISIBLE);
            } else if (rb_no.isChecked()) {
                modulo.setEsitoFase1(false);
                modulo.setPraticaAnnulataCLO(true);
                ((TextView) findViewById(R.id.tv_praticaAnnullata)).setVisibility(View.VISIBLE);
            }
            modulo.setFase2(true);
            salva();
        }
    }

    //handler F2
    public void setHandlertoButtonF2(Button bt) {
        bt.setOnClickListener(new ButtonClickHandlerF2());
    }

    public class ButtonClickHandlerF2 implements View.OnClickListener {
        public void onClick(View view) {

            ((LinearLayout) findViewById(R.id.ll_fase2)).setVisibility(View.GONE);
            MySecurityApp appState = ((MySecurityApp) getApplicationContext());

            RadioButton rb_si = (RadioButton) findViewById(R.id.radio_si2);
            RadioButton rb_no = (RadioButton) findViewById(R.id.radio_no2);

            if (rb_si.isChecked()) {
                modulo.setEsitoFase2(true);
                ((LinearLayout) findViewById(R.id.ll_pratica)).setVisibility(View.VISIBLE);
                modulo.setFasePratica(true);
            } else if (rb_no.isChecked()) {
                modulo.setEsitoFase2(false);
                if (appState.isOperatoreMilano()) {
                    ((LinearLayout) findViewById(R.id.ll_fase3Milano)).setVisibility(View.VISIBLE);
                } else {
                    ((LinearLayout) findViewById(R.id.ll_pratica)).setVisibility(View.VISIBLE);
                }
                modulo.setFase3Milano(true);
            }
            salva();
        }
    }

    //handler Fase3
    public void setHandlertoButtonF3(Button bt) {
        bt.setOnClickListener(new ButtonClickHandlerF3());
    }

    public class ButtonClickHandlerF3 implements View.OnClickListener {
        public void onClick(View view) {

            ((LinearLayout) findViewById(R.id.ll_fase3Milano)).setVisibility(View.GONE);
            RadioButton rb_si = (RadioButton) findViewById(R.id.radio_si3Milano);
            RadioButton rb_no = (RadioButton) findViewById(R.id.radio_no3Milano);

            if (rb_si.isChecked()) {
                modulo.setEsitoFase3Milano(true);
                modulo.setPraticaAnnulataCLO(false);
                ((LinearLayout) findViewById(R.id.ll_faseAutoCert)).setVisibility(View.VISIBLE);
            } else if (rb_no.isChecked()) {
                modulo.setEsitoFase3Milano(false);
                modulo.setPraticaAnnulataCLO(true);
                ((TextView) findViewById(R.id.tv_praticaAnnullata)).setVisibility(View.VISIBLE);
            }
            modulo.setFase4autCert(true);
            salva();
        }
    }

    //handler FaseAutoCertificazione
    public void setHandlertoButtonFAutoCert(Button bt) {
        bt.setOnClickListener(new ButtonClickHandlerFAutoCert());
    }

    public class ButtonClickHandlerFAutoCert implements View.OnClickListener {
        public void onClick(View view) {
            salvaAuto();
        }
    }

    //Test Servizi Esterni
    public void sendMessageTest(View view) throws Exception {

        LogInTest logon = new LogInTest("nome", "cognome", "cellulare", "email");
        logon.LoggatiJson();
    }

    @Override
    public void save() {
        super.save();
        boolean result = salva();
        if (result) {
            Intent i = new Intent(this, ListaSversamentoActivity.class);
            startActivity(i);
        }
    }

    @Override
    public void onRestoreInstanceState(Bundle savedInstanceState) {

    }

    @Override
    protected void onSaveInstanceState(Bundle outState) {
        super.save();
        salva();
        outState.putInt("CurrentTab", mTabHost.getCurrentTab());
    }

    public void setArrivo() {
        boolean rseult = salva();
        if (rseult) {
            ((Button) findViewById(R.id.bt_arrivoSulPosto)).setVisibility(View.GONE);

            MySecurityApp appState = ((MySecurityApp) getApplicationContext());
            if (appState.isOperatoreMilano()) {
                LinearLayout ll_fase1 = (LinearLayout) findViewById(R.id.ll_fase1);
                ll_fase1.setVisibility(View.VISIBLE);
                ;
            } else {
                LinearLayout ll_fase2 = (LinearLayout) findViewById(R.id.ll_fase2);
                ll_fase2.setVisibility(View.VISIBLE);
            }

            //((LinearLayout) findViewById(R.id.ll_fase1)).setVisibility(View.VISIBLE);

            DatabaseHelper dbh = new DatabaseHelper(this);
            try {
                //SchedaStorer ss=new SchedaStorer(modulo.tipoModulo,modulo.getProtocollo());
                List<Task> lista = new ArrayList<Task>();
                Task tsk = new Task();
                tsk.setDataInserimento(new Date());
                tsk.setDescrizione(getString(R.string.ArrivoSversamento) + modulo.getProtocollo());
                tsk.setIdTipoTask(Task.INVIOARRIVOSVERSAMENTO);
                tsk.setProtocollo(modulo.getProtocollo());
                lista.add(tsk);
                dbh.addListaTask(lista);
                //TODO si potrebbe mettere un controllo sul new date() perchè a volte manda la data a cavolo
                modulo.setDataArrivo(new Date());
                modulo.setFase1(true);
                salva();
                if (!this.isServiceRunning("com.org.sappPT.services.LocationService")) {
                    Intent myIntent = new Intent(this, LocationService.class);
                    startService(myIntent);
                }
                if (!this.isServiceRunning("com.org.sappPT.services.TaskService")) {
                    Intent myIntent = new Intent(this, TaskService.class);
                    startService(myIntent);
                }
            } catch (Exception ex) {
                SALogger.log("Errore nell'insert del task sversamento", ex.getMessage());
            } finally {
                dbh.close();
            }
            edit = true;
        }
    }

    private void setTermine() {
        MySecurityApp appState = ((MySecurityApp) this.getApplicationContext());
        locManager = (LocationManager) getSystemService(LOCATION_SERVICE);

        if (locManager.isProviderEnabled(LocationManager.GPS_PROVIDER)) {
            gpsEnabled = true;
            appState.setGpsEnabled(true);
            DatabaseHelper dbh = new DatabaseHelper(this);
            try {
                //SchedaStorer ss=new SchedaStorer(modulo.tipoModulo,modulo.getProtocollo());
                List<Task> lista = new ArrayList<Task>();
                Task tsk = new Task();
                tsk.setDataInserimento(new Date());
                tsk.setDescrizione(getString(R.string.TermineSversamento) + modulo.getProtocollo());
                tsk.setIdTipoTask(Task.INVIOTERMINESVERSAMENTO);
                tsk.setProtocollo(modulo.getProtocollo());
                lista.add(tsk);
                dbh.addListaTask(lista);
                salva();
                if (!this.isServiceRunning("com.org.sappPT.services.LocationService")) {
                    Intent myIntent = new Intent(this, LocationService.class);
                    startService(myIntent);
                }
                if (!this.isServiceRunning("com.org.sappPT.services.TaskService")) {
                    Intent myIntent = new Intent(this, TaskService.class);
                    startService(myIntent);
                }
            } catch (Exception ex) {
                SALogger.log("Errore nell'insert del task sversamento", ex.getMessage());
            }
        } else {
            appState.setGpsEnabled(false);
            this.showSettingsAlert();
        }
    }

    @Override
    public void salvArrivo() {
        boolean rseult = salva();
        MySecurityApp appState = ((MySecurityApp) this.getApplicationContext());
        if (rseult) {
            locManager = (LocationManager) getSystemService(LOCATION_SERVICE);
            if (locManager.isProviderEnabled(LocationManager.GPS_PROVIDER)) {
                gpsEnabled = true;
                appState.setGpsEnabled(true);
                Enumeration<String> e = hash.keys();
                setArrivo();
                while (e.hasMoreElements()) {
                    BaseFragment bf = (BaseFragment) hash.get(e.nextElement());
                    bf.setEditable(true);
                }
            } else {
                appState.setGpsEnabled(false);
                this.showSettingsAlert();
            }
        }
    }

    private boolean salva() {
        boolean result = true;
        Enumeration<String> e = this.hash.keys();
        while (e.hasMoreElements()) {
            BaseFragment bf = (BaseFragment) this.hash.get(e.nextElement());
            modulo = (ModuloSversamento) bf.save(this.modulo);
        }
        errori = new ArrayList<String>();
        if (modulo.getProtocollo() == null || modulo.getProtocollo().equals("")) {
            result = false;
            errori.add(getString(R.string.ContattareCentrale));
            ErroriDialog ed = new ErroriDialog(this, errori);
            ed.show();
        } else {

            modulo.setPhotos(pictures);
            SchedaStorer ss = new SchedaStorer(modulo.tipoModulo, modulo.getProtocollo(), this);
            ss.salva(modulo);
            picturesNew.clear();
        }
        return result;
    }

    @Override
    public void send() {
        salva();
        invia();
    }

    private void invia() {
        if (controlli()) {
            if (modulo.getDataTermine() == null) {
                setTermine();
            }
            StampaSversamento stTra = new StampaSversamento(this, modulo);
            stTra.stampaDocument();
            DatabaseHelper dbh = new DatabaseHelper(this);
            try {
                SchedaStorer ss = new SchedaStorer(modulo.tipoModulo, modulo.getProtocollo(), this);
                modulo = (ModuloSversamento) ss.get();
                List<Task> lista = new ArrayList<Task>();
                MySecurityApp appState = ((MySecurityApp) this.getApplicationContext());
                ServiceSversamentoUpdateRequest hrhr = new ServiceSversamentoUpdateRequest();
                modulo.setPhotos(null);
                hrhr.Pratica = modulo;
                AuthorizationToken authorizationToken = new AuthorizationToken();
                authorizationToken.setSecurityToken(appState.getSecurityToken());
                hrhr.setAuthorizationToken(authorizationToken);

                Task tsk = new Task();
                tsk.setDataInserimento(new Date());
                tsk.setDescrizione(getString(R.string.InvioSversamento) + modulo.getProtocollo());
                tsk.setIdTipoTask(Task.UPDATESVERSAMENTO);
                tsk.setProtocollo(modulo.getProtocollo());
                try {
                    tsk.setJSON(gson.toJson(hrhr));
                } catch (Exception e) {
                }
                lista.add(tsk);
                modulo = (ModuloSversamento) ss.get();
                for (int i = 0; i < modulo.getPhotos().size(); i++) {
                    tsk = new Task();
                    tsk.setDataInserimento(new Date());
                    tsk.setDescrizione("foto_" + i + ".png");
                    tsk.setIdTipoTask(Task.INVIOFOTOSVERSAMENTO);
                    tsk.setProtocollo(modulo.getProtocollo());
                    lista.add(tsk);
                }
                dbh.addListaTask(lista);
                modulo.setInviato(true);
                ss.moodificaStato(1);
                salva();
                picturesNew.clear();
                if (!this.isServiceRunning("com.org.sappPT.services.TaskService")) {
                    Intent myIntent = new Intent(ModuloSversamentoActivity.this, TaskService.class);
                    startService(myIntent);
                }
            } catch (Exception e) {
                Log.e("Errore nell'insert del task sversamento", e.getMessage());
            } finally {
                dbh.close();
            }
            super.send();
            Intent i = new Intent(this, ListaSversamentoActivity.class);
            startActivity(i);
        } else {
            ErroriDialog ed = new ErroriDialog(this, errori);
            ed.show();
        }
    }

    private void salvaAuto() {
        salva();
        if (controlliAuto()) {
            ((LinearLayout) findViewById(R.id.ll_faseAutoCert)).setVisibility(View.GONE);
            ((LinearLayout) findViewById(R.id.ll_pratica)).setVisibility(View.VISIBLE);

            MySecurityApp appState = ((MySecurityApp) getApplicationContext());
            if (appState.isOperatoreMilano()) {
                ((LinearLayout) findViewById(R.id.ll_segnaletica)).setVisibility(View.VISIBLE);
            }

            modulo.setFasePratica(true);
            salva();
        } else {
            ErroriDialog ed = new ErroriDialog(this, errori);
            ed.show();
        }
    }

    private boolean controlliAuto() {
        boolean result = true;
        errori = new ArrayList<String>();

        if (modulo.getAuto_NomeCognomeOper() == null || modulo.getAuto_NomeCognomeOper().equals("")) {
            result = false;
            errori.add(getString(R.string.AttenzioneNomeCognomeOper));
        }

        if (modulo.getAuto_LuogoNascitaOper() == null || modulo.getAuto_LuogoNascitaOper().equals("")) {
            result = false;
            errori.add(getString(R.string.AttenzioneLuogoNascitaOper));
        }

        if (modulo.getAuto_DataNascitaOper() == null) {
            result = false;
            errori.add(getString(R.string.AttenzioneDataNascitaOper));
        }

        if (modulo.getAuto_NomeCognomeCond() == null || modulo.getAuto_NomeCognomeCond().equals("")) {
            result = false;
            errori.add(getString(R.string.AttenzioneNomeCognomeCond));
        }

        if (modulo.getAuto_TargaCond() == null || modulo.getAuto_TargaCond().equals("")) {
            result = false;
            errori.add(getString(R.string.AttenzioneTargaCond));
        }

        if (modulo.getAuto_LuogoIncCond() == null || modulo.getAuto_LuogoIncCond().equals("")) {
            result = false;
            errori.add(getString(R.string.AttenzioneLuogoInc));
        }

        if (modulo.getAuto_ViaIncCond() == null || modulo.getAuto_ViaIncCond().equals("")) {
            result = false;
            errori.add(getString(R.string.AttenzioneViaInc));
        }

        if (modulo.getAuto_DataIncCond() == null) {
            result = false;
            errori.add(getString(R.string.AttenzioneDataIncidente));
        }

        return result;
    }

    private boolean controlli() {
        boolean result = true;
        errori = new ArrayList<String>();

        if (modulo.getDataIncidente() == null) {
            result = false;
            errori.add(getString(R.string.AttenzioneDataIncidente));
        }

        if (modulo.getProtocollo() == null || modulo.getProtocollo().equals("")) {
            result = false;
            errori.add(getString(R.string.AttenzioneProtoIncidente));
        }

        if (modulo.getNote() != null && modulo.getNote().length() > 1999) {
            result = false;
            errori.add(getString(R.string.Attenzione2000Caratteri));
        }

        if (modulo.getCompilatoreModulo() == null || modulo.getCompilatoreModulo().equals("")) {
            result = false;
            errori.add(getString(R.string.AttenzioneNomeCompilatore));
        }

        if ((modulo.getAnnullare() == null || !modulo.getAnnullare()) && (modulo.getIDFondoStradale() == null || modulo.getIDFondoStradale() == -31)) {
            result = false;
            errori.add(getString(R.string.AttenzioneFondoStradale));
        }

        if ((modulo.getAnnullare() == null || !modulo.getAnnullare()) && (modulo.getIDMeteo() == null || modulo.getIDMeteo() == -21)) {
            result = false;
            errori.add(getString(R.string.AttenzioneTipoMeteo));
        }

        if (modulo.getIDVeicoloFornitore() == null || modulo.getIDVeicoloFornitore() <= 0) {
            result = false;
            errori.add(getString(R.string.AttenzioneVeicoloIntervento));
        }

        if ((modulo.getAnnullare() == null || !modulo.getAnnullare()) && (!modulo.getCorpoInLocoNonPresente())) {
            if ((GeneralUtilities.nullOrEmpty(modulo.getCorpoInLoco()) || GeneralUtilities.nullOrEmpty(modulo.getComuneCorpoInLoco()))) {
                result = false;
                errori.add(getString(R.string.AttenzioneComuneCorpoLoco));
            }
        }

        if ((modulo.getAnnullare() == null || !modulo.getAnnullare()) && (!modulo.getCorpoVerbaleIntegraleNonPresente())) {
            if ((GeneralUtilities.nullOrEmpty(modulo.getComuneCorpoVerbaleIntegrale()) || GeneralUtilities.nullOrEmpty(modulo.getCorpoVerbaleIntegrale()))) {
                result = false;
                errori.add(getString(R.string.AttenzioneComuneCorpoVerbale));
            }
        }
        if ((modulo.getAnnullare() == null || !modulo.getAnnullare()) && (!modulo.getVeicoliIgnoti() && !modulo.getVeicoliNonPresenti()))
            if (modulo.getListaVeicoli() != null && modulo.getListaVeicoli().size() != 0) {
                boolean veicolo = true;
                boolean ele = true;
                for (int i = 0; i < modulo.getListaVeicoli().size(); i++) {
                    if (modulo.getListaVeicoli().get(i) == null
                            || modulo.getListaVeicoli().get(i).getTipoMezzo() == null || modulo.getListaVeicoli().get(i).getTipoMezzo().getIdTipoVeicolo() == null
                            || modulo.getListaVeicoli().get(i).getTipoMezzo().getIdTipoVeicolo() < 1) {
                        veicolo = false;
                        errori.add(getString(R.string.AttenzioneTipoVeicolo));
                    }
                    if (modulo.getListaVeicoli().get(i) == null
                            || modulo.getListaVeicoli().get(i).getTarga() == null
                            || modulo.getListaVeicoli().get(i).getTarga().equals("")) {
                        veicolo = false;
                        errori.add(getString(R.string.AttenzioneTargaVeicolo));
                    }
                }
                result = result & (ele && veicolo);
            } else {
                result = false;
                errori.add(getString(R.string.AttenzioneVeicoliNonPresenti));
            }
        if (((pictures == null || pictures.size() < 3)) && (modulo.getFotoNonPermesse() == null || !modulo.getFotoNonPermesse())) {
            result = false;
            errori.add(getString(R.string.AttenzioneAlmenoUnaFoto));
        }

        MySecurityApp appState = ((MySecurityApp) getApplicationContext());

        if ((modulo.getIDIncidenteGravita() == null) && appState.isOperatoreMilano()) {
            result = false;
            errori.add("Attenzione inserire incidente gravissimo!");
        }

        if (appState.isOperatoreMilano() && modulo.getEsitoDom1() && modulo.getListaVeicoli() != null && modulo.getDom3()) {
            if (!checkDS(modulo.getListaVeicoli())) {
                result = false;
                errori.add("Inserire almeno una dinamica sinistro!");
            }
        }

        return result;
    }

    private boolean checkDS(List<Veicolo> veicoli) {
        boolean result = false;
        for (int i = 0; i < veicoli.size(); i++) {

            for (int f = 0; f < veicoli.get(i).getDsVeicoliList().size(); f++) {
                if(veicoli.get(i).getDsVeicoliList().get(f).getIsCheck())
                {
                    result = true;
                    break;
                }
            }
            if (result)
                break;
        }
        return result;
    }

    @Override
    protected void onPhotoTaken() {
        super.onPhotoTaken();
        //setContentView(R.layout.foto_trasparenza);

        _images = (HorizontalListView) findViewById(R.id.listImages);
        TextView _field = (TextView) findViewById(R.id.field);
        _taken = true;

        fileImg = new File(_pathFoto);

        //Foto Compresse
        BitmapFactory.Options options = new BitmapFactory.Options();
        //options.inSampleSize = 4;
        Bitmap bitmap = BitmapFactory.decodeFile(_pathFoto, options);

        File dir = new File(Environment.getExternalStorageDirectory().getPath() + "/sappandroidCLOPT/" + modulo.tipoModulo + "/" + modulo.getProtocollo() + "/");
        if (!dir.exists()) dir.mkdir();
        File fls[] = dir.listFiles(new FotoFileFilter());
        File fl = new File(dir, "foto_" + fls.length + ".png");
        try {
            //Salva foto compresse
            //SAFile.saveBitmap(fl, bitmap);

            if(getStato()) {
                SAFile.saveImgWithDataTime(fileImg, bitmap, getBaseContext());
            }
            //Salva foto in formato originale
            SAFile.copyfile(fileImg, fl);
        } catch (Exception e) {
            SALogger.log("Copia foto temp error", e.getMessage());
        }
        Uri uri = Uri.parse(fl.getAbsolutePath());
        if (uri != null) {
            if (pictures == null) pictures = new ArrayList<Uri>();
            pictures.add(uri);
            if (picturesNew == null) picturesNew = new ArrayList<String>();
            picturesNew.add(fl.getAbsolutePath());
            if (listImages == null) listImages = new ArrayList<String>();
            listImages.add(fl.getAbsolutePath());
        }
        //fl = null;
        //fls = null;
        //dir = null;
        if (getPictures().size() != 0) {
            _field.setVisibility(View.GONE);
            _images.setAdapter(new LazyAdapter(this, (String[]) listImages.toArray(new String[listImages.size()])));
        }
    }

    @Override
    protected void onDestroy() {
        salva();
        super.onDestroy();
    }

    public void openDialogFirma() {
        Intent intent = new Intent(ModuloSversamentoActivity.this, CaptureSignature.class);
        startActivityForResult(intent, SIGNATURE_ACTIVITY);
    }

    public void openDialogDisegnoIncidente() {
        Intent intent = new Intent(ModuloSversamentoActivity.this, CaptureDisegnoIncidente.class);
        startActivityForResult(intent, DISEGNOINCIDENTE_ACTIVITY);
    }
//			protected void onActivityResult(int requestCode, int resultCode, Intent data)
//		    {
//		        switch(requestCode) {
//		        case SIGNATURE_ACTIVITY: 
//		            if (resultCode == RESULT_OK) {
//		 
//		                Bundle bundle = data.getExtras();
//		                String status  = bundle.getString("status");
//		                if(status.equalsIgnoreCase("done")){
//		                    Toast toast = Toast.makeText(this, "Signature capture successful!", Toast.LENGTH_SHORT);
//		                    toast.setGravity(Gravity.TOP, 105, 50);
//		                    toast.show();
//		                }
//		            }
//		            break;
//		        }
//		    }

    public void showDatePickerDialog(View v) {

        switch (v.getId()) {
            case (R.id.bt_dateDisplay):

                DialogFragment DataFra = new DatePickerFragment();
                DataFra.show(getFragmentManager(), "datePicker");

                break;
            case (R.id.bt_dateDisplayNascita):

                DialogFragment DataFraN = new DatePickerFragment();
                DataFraN.show(getFragmentManager(), "datePickerNascita");

                break;
            case (R.id.bt_dateDisplayIncidente):

                DialogFragment DataFraI = new DatePickerFragment();
                DataFraI.show(getFragmentManager(), "datePickerIncidente");

                break;
        }
    }

    public void showTimePickerDialog(View v) {
        DialogFragment newFragment = new TimePickerFragment();
        newFragment.show(getFragmentManager(), "timePicker");
    }

    protected boolean getStato() {
        DatabaseHelper dbh = new DatabaseHelper(this);
        boolean stato =false;
        try {
            stato = dbh.getConfDataOraPhoto();

        } catch (Exception e) {
            Log.e("Get stato from modulo", e.getMessage());
        } finally {
            dbh.close();
        }
        return stato;
    }
}