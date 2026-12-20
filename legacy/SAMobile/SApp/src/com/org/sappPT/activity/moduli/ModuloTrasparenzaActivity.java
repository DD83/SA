package com.org.sappPT.activity.moduli;

import java.io.File;
import java.util.ArrayList;
import java.util.Date;
import java.util.Enumeration;
import java.util.List;

import com.org.sappPT.R;
import com.org.sappPT.activity.ErroriDialog;
import com.org.sappPT.activity.ListaTrasparenzeActivity;
import com.org.sappPT.db.DatabaseHelper;
import com.org.sappPT.entities.AuthorizationToken;
import com.org.sappPT.entities.anagrafica.ElementoDanneggiato;
import com.org.sappPT.entities.anagrafica.Task;
import com.org.sappPT.entities.moduli.ModuloBase;
import com.org.sappPT.entities.moduli.ModuloTrasparenza;
import com.org.sappPT.fragment.BaseFragment;
import com.org.sappPT.fragment.DatePickerFragment;
import com.org.sappPT.fragment.FotoFragment;
import com.org.sappPT.fragment.InfoTrasparenzaFragment;
import com.org.sappPT.fragment.TimePickerFragment;
import com.org.sappPT.fragment.VeicoliTrasparenzaFragment;
import com.org.sappPT.list.adapter.LazyAdapter;
import com.org.sappPT.listener.GPSTracker;
import com.org.sappPT.listener.TabManager;
import com.org.sappPT.serviceentities.request.ServiceTrasparenzaUpdateRequest;
import com.org.sappPT.services.LocationService;
import com.org.sappPT.services.TaskService;
import com.org.sappPT.system.MySecurityApp;
import com.org.sappPT.utils.FotoFileFilter;
import com.org.sappPT.utils.SAFile;
import com.org.sappPT.utils.SALogger;
import com.org.sappPT.utils.SchedaStorer;
import com.org.sappPT.utils.stampe.StampaTrasparenza;
import com.org.sappPT.view.HorizontalListView;

import android.app.DialogFragment;
import android.content.Context;
import android.content.Intent;
import android.content.pm.PackageManager.NameNotFoundException;
import android.graphics.drawable.Drawable;
import android.location.LocationManager;
import android.net.Uri;
import android.os.Bundle;
import android.os.Environment;
import android.util.Log;
import android.view.LayoutInflater;
import android.view.View;
import android.widget.Button;
import android.widget.TabHost;
import android.widget.TabHost.TabSpec;
import android.widget.TextView;
import android.widget.TabHost.TabContentFactory;

public class ModuloTrasparenzaActivity extends BaseModuleActivity {
    private List<Uri> pictures;
    private List<String> picturesNew;
    private ModuloTrasparenza modulo;
    protected TabHost mTabHost;
    protected TabManager mTabManager;
    public HorizontalListView _images;
    final Context context = this;
    Drawable unselected = null;
    Drawable selected = null;
    List<String> errori = new ArrayList<String>();
    List<String> listImages = new ArrayList<String>();
    GPSTracker gps;

    @Override
    public ModuloBase getModulo() {
        return modulo;
    }

    @Override
    public void setModulo(ModuloBase modulo) {
        this.modulo = (ModuloTrasparenza) modulo;
    }

    public void onCreate(Bundle savedInstanceState) {
        setTheme(R.style.Theme_sa);
        super.onCreate(savedInstanceState);

        pictures = new ArrayList<Uri>();
        picturesNew = new ArrayList<String>();

        modulo = new ModuloTrasparenza();

        try {
            Bundle bundle = this.getIntent().getExtras();
            String param1 = bundle.getString("protocollo");
            if (param1 != null) {
                SchedaStorer ss = new SchedaStorer(ModuloTrasparenza.tipoModulo, param1, this);
                modulo = (ModuloTrasparenza) ss.get();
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

        unselected = this.getResources().getDrawable(R.drawable.ab_stacked_solid_sa);
        selected = this.getResources().getDrawable(R.drawable.tab_selected_sa);
        this.mTabHost = (TabHost) findViewById(android.R.id.tabhost);

        String InfoGenerali = getString(R.string.InfoGenerali);
        String Veicoli = getString(R.string.Veicoli);
        String Foto = getString(R.string.Foto);

        this.mTabHost.setup();
        mTabHost.getTabWidget().setDividerDrawable(R.drawable.split_web);
        this.mTabManager = new TabManager(this, this.mTabHost, R.id.realtabcontent);
        this.mTabManager.addTab(setupTab(new TextView(this), InfoGenerali), InfoTrasparenzaFragment.class, null);
        this.mTabManager.addTab(setupTab(new TextView(this), Veicoli), VeicoliTrasparenzaFragment.class, null);
        this.mTabManager.addTab(setupTab(new TextView(this), Foto), FotoFragment.class, null);

        if (savedInstanceState != null) {
            this.mTabHost.setCurrentTabByTag(savedInstanceState.getString("tab"));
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

    @Override
    protected void onStart() {
        super.onStart();
        if (modulo.getDataArrivo() != null) {
            if (((Button) findViewById(R.id.bt_arrivoSulPosto)) != null)
                ((Button) findViewById(R.id.bt_arrivoSulPosto)).setVisibility(View.GONE);
        } else {
            Button bt = ((Button) findViewById(R.id.bt_arrivoSulPosto));
            bt.setOnClickListener(new ButtonClick2Handler());
        }
    }

    @Override
    protected void onSaveInstanceState(Bundle outState) {
        super.onSaveInstanceState(outState);
        outState.putString("tab", this.mTabHost.getCurrentTabTag());
    }

    @Override
    protected void onPhotoTaken() {
        super.onPhotoTaken();
        _images = (HorizontalListView) findViewById(R.id.listImages);
        TextView _field = (TextView) findViewById(R.id.field);
        _taken = true;

        fileImg = new File(_pathFoto);
         /*BitmapFactory.Options options = new BitmapFactory.Options();
	    options.inSampleSize = 2;
	 	Bitmap bitmap = BitmapFactory.decodeFile( _path, options );*/
        File dir = new File(Environment.getExternalStorageDirectory().getPath() + "/sappandroidCLOPT/" + modulo.tipoModulo + "/" + modulo.getProtocollo() + "/");
        if (!dir.exists()) dir.mkdir();
        File fls[] = dir.listFiles(new FotoFileFilter());
        File fl = new File(dir, "foto_" + fls.length + ".png");
        try {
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
        fl = null;
        fls = null;
        dir = null;
        if (getPictures().size() != 0) {
            _field.setVisibility(View.GONE);
            _images.setAdapter(new LazyAdapter(this, (String[]) listImages.toArray(new String[listImages.size()])));

        }
    }

    @Override
    public void save() {
        super.save();
        boolean result = salva();
        if (result) {
            Intent i = new Intent(this, ListaTrasparenzeActivity.class);
            startActivity(i);
        }
    }

    private boolean salva() {
        boolean result = true;
        Enumeration<String> e = this.hash.keys();
        while (e.hasMoreElements()) {
            BaseFragment bf = (BaseFragment) this.hash.get(e.nextElement());
            modulo = (ModuloTrasparenza) bf.save(this.modulo);
        }
        errori = new ArrayList<String>();
        if (modulo.getProtocollo() == null || modulo.getProtocollo().equals("")) {
            result = false;
            String ContattareCentrale = getString(R.string.ContattareCentrale);
            errori.add(ContattareCentrale);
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
            StampaTrasparenza stTra = new StampaTrasparenza(this, modulo);
            stTra.stampaDocument();
            DatabaseHelper dbh = new DatabaseHelper(this);
            try {
                SchedaStorer ss = new SchedaStorer(modulo.tipoModulo, modulo.getProtocollo(), this);
                modulo = (ModuloTrasparenza) ss.get();
                modulo.setPhotos(null);
                modulo.setFoto(null);
                List<Task> lista = new ArrayList<Task>();
                MySecurityApp appState = ((MySecurityApp) this.getApplicationContext());
                ServiceTrasparenzaUpdateRequest hrhr = new ServiceTrasparenzaUpdateRequest();
                modulo.setPhotos(null);
                hrhr.ModuloTrasparenza = modulo;
                AuthorizationToken authorizationToken = new AuthorizationToken();
                authorizationToken.setSecurityToken(appState.getSecurityToken());
                hrhr.setAuthorizationToken(authorizationToken);
                String InvioTras = getString(R.string.InvioTras);

                Task tsk = new Task();
                tsk.setDataInserimento(new Date());
                tsk.setDescrizione(InvioTras + modulo.getProtocollo());
                tsk.setIdTipoTask(Task.UPDATETRASPARENZA);
                tsk.setProtocollo(modulo.getProtocollo());
                try {
                    tsk.setJSON(gson.toJson(hrhr));
                } catch (Exception e) {
                }
                lista.add(tsk);
                modulo = (ModuloTrasparenza) ss.get();
                for (int i = 0; i < modulo.getPhotos().size(); i++) {
                    tsk = new Task();
                    tsk.setDataInserimento(new Date());
                    tsk.setDescrizione("foto_" + i + ".png");
                    tsk.setIdTipoTask(Task.INVIOFOTOTRASPARENZA);
                    tsk.setProtocollo(modulo.getProtocollo());
                    lista.add(tsk);
                }
                dbh.addListaTask(lista);
                modulo.setInviato(true);
                ss.moodificaStato(1);
                salva();
                picturesNew.clear();
                if (!this.isServiceRunning("com.org.sappPT.services.TaskService")) {
                    Intent myIntent = new Intent(context, TaskService.class);
                    startService(myIntent);
                }
            } catch (Exception e) {
                String ErroreTaskTrasparenza = getString(R.string.ErroreTaskTrasparenza);
                Log.e(ErroreTaskTrasparenza, e.getMessage());
            } finally {
                dbh.close();
            }
            super.send();
            Intent i = new Intent(this, ListaTrasparenzeActivity.class);
            startActivity(i);
        } else {
            ErroriDialog ed = new ErroriDialog(this, errori);
            ed.show();
        }
    }

    @Override
    public List<String> getPictures() {
        return listImages;
    }

    public void showDatePickerDialog(View v) {
        DialogFragment DataFra = new DatePickerFragment();
        DataFra.show(getFragmentManager(), "datePicker");
    }

    public void showTimePickerDialog(View v) {
        DialogFragment newFragment = new TimePickerFragment();
        newFragment.show(getFragmentManager(), "timePicker");
    }

    @Override
    protected void onDestroy() {
		/*for(int i=0;i<picturesNew.size();i++){
				File fl=new File(picturesNew.get(i));
				fl.delete();
		}*/
        //	salva();
        super.onDestroy();
    }

    public void setArrivo() {
        ((Button) findViewById(R.id.bt_arrivoSulPosto)).setVisibility(View.GONE);
        DatabaseHelper dbh = new DatabaseHelper(this);
        try {
            List<Task> lista = new ArrayList<Task>();
            Task tsk = new Task();
            tsk.setDataInserimento(new Date());
            String ArrivoTras = getString(R.string.ArrivoTras);
            tsk.setDescrizione(ArrivoTras + modulo.getProtocollo());
            tsk.setIdTipoTask(Task.INVIOARRIVOTRASPARENZA);
            tsk.setProtocollo(modulo.getProtocollo());
            lista.add(tsk);
            dbh.addListaTask(lista);
            modulo.setDataArrivo(new Date());
            salva();
            if (!this.isServiceRunning("com.org.sappPT.services.LocationService")) {
                Intent myIntent = new Intent(context, LocationService.class);
                startService(myIntent);
            }
            if (!this.isServiceRunning("com.org.sappPT.services.TaskService")) {
                Intent myIntent = new Intent(context, TaskService.class);
                startService(myIntent);
            }
        } catch (Exception ex) {
            String ErroreTaskTrasparenza = getString(R.string.ErroreTaskTrasparenza);
            Log.e(ErroreTaskTrasparenza, ex.getMessage());
        } finally {
            dbh.close();
        }
        edit = true;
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

        if ((modulo.getAnnullare() == null || !modulo.getAnnullare()) && (modulo.isPertinenzeDanneggiate() == null)) {
            result = false;
            errori.add(getString(R.string.Attenzione2000Caratteri));
        }

        if ((modulo.getAnnullare() == null || !modulo.getAnnullare()) && (modulo.isPresenzaTestimoni() == null)) {
            result = false;
            errori.add(getString(R.string.AttenzionePertinenzeDanneggiate));
        }

        if ((modulo.getAnnullare() == null || !modulo.getAnnullare()) && (modulo.isFeriti() == null)) {
            result = false;
            errori.add(getString(R.string.AttenzioneFeriti));
        }

        if ((modulo.getAnnullare() == null || !modulo.getAnnullare()) && (modulo.isPedoni() == null)) {
            result = false;
            errori.add(getString(R.string.AttenzionePedoni));
        }

        if ((modulo.getAnnullare() == null || !modulo.getAnnullare()) && (modulo.isMorti() == null)) {
            result = false;
            errori.add(getString(R.string.AttenzioneCampoMorti));
        }

        if ((modulo.getAnnullare() == null || !modulo.getAnnullare()) && (modulo.isCAI() == null)) {
            result = false;
            errori.add(getString(R.string.AttenzioneCAI));
        }


        if ((modulo.getCompilatoreModulo() == null || modulo.getCompilatoreModulo().equals(""))) {
            result = false;
            errori.add(getString(R.string.AttenzioneNomeCompilatore));
        }
		
	/*	if(modulo.getDataIncidente()==null){
			result=false;
			errori.add("Attenzione à necessario inserire la data dell'incidente");
		}*/

        if ((modulo.getAnnullare() == null || !modulo.getAnnullare()) && (modulo.getIDFondoStradale() == null || modulo.getIDFondoStradale() == -31)) {
            result = false;
            errori.add(getString(R.string.AttenzioneFondoStradale));
        }

        if ((modulo.getAnnullare() == null || !modulo.getAnnullare()) && (modulo.getIDMeteo() == null || modulo.getIDMeteo() == -21)) {
            result = false;
            errori.add(getString(R.string.AttenzioneTipoMeteo));
        }

        if ((modulo.getIDVeicoloFornitore() == null || modulo.getIDVeicoloFornitore() <= 0)) {
            result = false;
            errori.add(getString(R.string.AttenzioneVeicoloIntervento));
        }
        if ((modulo.getAnnullare() == null || !modulo.getAnnullare())) {
            if (modulo.getListaVeicoliTrasparenza() != null && modulo.getListaVeicoliTrasparenza().size() > 0) {
                boolean veicolo = true;
                boolean ele = true;
                for (int i = 0; i < modulo.getListaVeicoliTrasparenza().size(); i++) {
                    if (modulo.getListaVeicoliTrasparenza().get(i).getVeicolo() == null
                            || modulo.getListaVeicoliTrasparenza().get(i).getVeicolo().getTipoMezzo() == null || modulo.getListaVeicoliTrasparenza().get(i).getVeicolo().getTipoMezzo().getIdTipoVeicolo() == null
                            || modulo.getListaVeicoliTrasparenza().get(i).getVeicolo().getTipoMezzo().getIdTipoVeicolo() < 1) {
                        veicolo = false;
                        errori.add(getString(R.string.AttenzioneTipoVeicolo));
                    }
                    if (modulo.getListaVeicoliTrasparenza().get(i).getVeicolo() == null
                            || modulo.getListaVeicoliTrasparenza().get(i).getNumeroOccupanti() == null || modulo.getListaVeicoliTrasparenza().get(i).getNumeroOccupanti() < 0) {
                        veicolo = false;
                        errori.add(getString(R.string.AttenzioneOccupantiVeicolo));
                    }
                    if (modulo.getListaVeicoliTrasparenza().get(i).getVeicolo() == null
                            || modulo.getListaVeicoliTrasparenza().get(i).getVeicolo().getTarga() == null
                            || modulo.getListaVeicoliTrasparenza().get(i).getVeicolo().getTarga().equals("")) {
                        veicolo = false;
                        errori.add(getString(R.string.AttenzioneTargaVeicolo));
                    } else {
                        if (modulo.getListaVeicoliTrasparenza().get(i).getListaElementiDanneggiati() != null && modulo.getListaVeicoliTrasparenza().get(i).getListaElementiDanneggiati().size() > 0)
                            for (int j = 0; j < modulo.getListaVeicoliTrasparenza().get(i).getListaElementiDanneggiati().size(); j++) {
                                ElementoDanneggiato elemento = modulo.getListaVeicoliTrasparenza().get(i).getListaElementiDanneggiati().get(j);
                                if (elemento.getCodiceElemento() == null || elemento.getIdGradoDanno() == null
                                        || elemento.getCodiceElemento().equals("") || elemento.getIdGradoDanno().equals("")) {
                                    ele = false;
                                    errori.add(getString(R.string.AttenzioneElementoDanneggiato) + elemento.getCodiceElemento() + getString(R.string.VeicoloTarga) + modulo.getListaVeicoliTrasparenza().get(i).getVeicolo().getTarga() + getString(R.string.SegnalaTipoDanno));
                                }
                            }
                        else {
                            if ((modulo.getListaVeicoliTrasparenza().get(i).getElementiDanneggiatiNonPresenti() == null || !modulo.getListaVeicoliTrasparenza().get(i).getElementiDanneggiatiNonPresenti()) && (modulo.getListaVeicoliTrasparenza().get(i).getListaElementiDanneggiati() == null || modulo.getListaVeicoliTrasparenza().get(i).getListaElementiDanneggiati().size() == 0)) {
                                veicolo = false;
                                errori.add(getString(R.string.AttenzioneElementoDanneggiato));
                            }
                        }
                    }
                }
                result = result & (ele && veicolo);
            } else {
                result = false;
                errori.add(getString(R.string.AttenzioneAlmenoUnVeicolo));
            }
        }
        if ((pictures == null || pictures.size() == 0)) {
            result = false;
            errori.add(getString(R.string.AttenzioneAlmenoUnaFoto));
        }
        return result;
    }

    public void setHandlertoButton(Button bt) {
        bt.setOnClickListener(new ButtonClick2Handler());
    }

    public class ButtonClick2Handler implements View.OnClickListener {
        public void onClick(View view) {
            salvArrivo();
        }
    }
}