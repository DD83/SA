package com.org.sappPT.activity;

import android.app.Activity;
import android.app.AlertDialog;
import android.app.ProgressDialog;
import android.content.Context;
import android.content.DialogInterface;
import android.content.Intent;
import android.os.AsyncTask;
import android.os.Bundle;
import android.os.Message;
import android.provider.Settings.Secure;
import android.view.View;
import android.widget.AdapterView;
import android.widget.AdapterView.OnItemClickListener;
import android.widget.LinearLayout;
import android.widget.ListView;

import com.org.sappPT.R;
import com.org.sappPT.action.NotificheAction;
import com.org.sappPT.activity.moduli.ModuloTrasparenzaActivity;
import com.org.sappPT.entities.anagrafica.Notifica;
import com.org.sappPT.entities.moduli.ModuloBase;
import com.org.sappPT.errors.ErrorCodes;
import com.org.sappPT.errors.ErrorSeverity;
import com.org.sappPT.errors.SAException;
import com.org.sappPT.list.adapter.NotificaArrayAdapter;
import com.org.sappPT.list.item.NotificaItem;
import com.org.sappPT.system.MySecurityApp;
import com.org.sappPT.utils.NetworkManager;
import com.org.sappPT.utils.SALogger;
import com.org.sappPT.utils.SchedaStorer;

import java.net.SocketTimeoutException;
import java.util.ArrayList;
import java.util.List;

public class NotificheActivity extends BaseActivity implements OnItemClickListener {
    private Integer idAlert;
    private ListView lv1;
    NotificaArrayAdapter ada1 = null;

    @Override
    protected void onCreate(Bundle savedInstanceState) {
        super.onCreate(savedInstanceState);
        setContentView(R.layout.lista_notifiche);
        lv1 = (ListView) findViewById(R.id.listaNotifiche);
        new NotificheAsynTask1(this).execute();
        //ada1=new NotificaArrayAdapter(NotificheActivity.this,R.layout.list_notifica, getListaNotifiche());
        //lv1.setAdapter(ada1);
        lv1.setOnItemClickListener(this);
    }

    protected void onStart() {
        // TODO Auto-generated method stub
        super.onStart();
    }

    public void bindLista(List<Notifica> list) {
        List<NotificaItem> listItem = getListaNotifiche(list);
        ada1.addAll(listItem);
    }

    protected List<NotificaItem> getListaNotifiche(List<Notifica> list) {

        ArrayList<NotificaItem> samples = new ArrayList<NotificaItem>();

        if (list != null) {
            final int count = list.size();
            for (int i = 0; i < count; i++) {

                final Notifica info = list.get(i);
                Intent intent = new Intent(this, ModuloTrasparenzaActivity.class);
                NotificaItem sample = new NotificaItem(info.getProtocollo(), info.getDescrizione(), info.getTipoNotifica(), info.getID(), intent);
                samples.add(sample);
            }
        }
        return samples;
    }

    public void prendiInCarico(NotificaItem item) {
        //ModuloTrasparenza modulo;
        try {
            //MySecurityApp appState = ((MySecurityApp)getApplicationContext());
            //NotificheAction action= new NotificheAction(this.getApplicationContext(),appState.getSecurityToken());
            String android_id = Secure.getString(getBaseContext().getContentResolver(),
                    Secure.ANDROID_ID);
            new NotificheAsynTask1(this, item.getId(), android_id).execute(item);
            //modulo = action.PresaInCaricoNotifica(item.getId(), android_id);
            //SchedaStorer ss=new SchedaStorer("trasparenza",modulo.getProtocollo());
            //ss.salva(modulo);

        } catch (Exception e) {
            SAException sae = new SAException(ErrorCodes.TIME_OUT_ERROR, "Collegamento ad internet non presente!", ErrorSeverity.HIGH);
            this.logErrore(sae);
        }
        //Intent intent= new Intent(this, NotificheActivity.class);
        //startActivity(intent);
    }

    public void onItemClick(AdapterView<?> arg0, View arg1, int position, long id) {
        idAlert = position;
        AlertDialog.Builder alertDialogBuilder = new AlertDialog.Builder(
                this);
        alertDialogBuilder.setTitle(R.string.Conferma);
        alertDialogBuilder
                .setMessage(R.string.PresaInCarico)
                .setCancelable(false)
                .setPositiveButton(R.string.si, new DialogInterface.OnClickListener() {
                    public void onClick(DialogInterface dialog, int id) {
                        NotificheActivity.this.prendiInCarico(ada1.getItem(idAlert));
                        ada1.remove(ada1.getItem(idAlert));
                    }
                })
                .setNegativeButton(R.string.no, new DialogInterface.OnClickListener() {
                    public void onClick(DialogInterface dialog, int id) {
                        dialog.cancel();
                    }
                });

        AlertDialog alertDialog = alertDialogBuilder.create();
        alertDialog.show();
    }

    private class NotificheAsynTask1 extends AsyncTask<NotificaItem, Void, List<Notifica>> {
        private ProgressDialog dialog;
        List<Message> titles;
        private Activity activity;
        private Context context;
        private LinearLayout layout;
        private int action;
        private static final int GETNUMBER = 1001;
        private static final int GETNOTIFICHE = 1002;
        private static final int PRENDINOTIFICANOTIFICA = 1003;
        private Integer id;
        private String serial;

        public NotificheAsynTask1(Activity activity) {
            this.activity = activity;
            context = activity;
            dialog = new ProgressDialog(this.context);
            this.action = GETNOTIFICHE;
        }

        public NotificheAsynTask1(Activity activity, Integer id, String nt) {
            this.activity = activity;
            context = activity;
            dialog = new ProgressDialog(this.context);
            this.id = id;
            this.serial = nt;
            this.action = PRENDINOTIFICANOTIFICA;
        }

        Integer number = null;

        protected void onPreExecute() {
            this.dialog.setMessage("Waiting......");
            this.dialog.show();
        }

        @SuppressWarnings("deprecation")
        @Override
        protected void onPostExecute(final List<Notifica> lista) {
            if (dialog.isShowing()) {
                dialog.dismiss();
            }
            if (action == GETNOTIFICHE) {
                ada1 = new NotificaArrayAdapter(NotificheActivity.this, R.layout.list_notifica, getListaNotifiche(lista));
                lv1.setAdapter(ada1);
            }
        }

        protected List<Notifica> doInBackground(final NotificaItem... args) {
            List<Notifica> lista = new ArrayList<Notifica>();
            try {
                MySecurityApp appState = ((MySecurityApp) context.getApplicationContext());
                NotificheAction actionNot = new NotificheAction(context.getApplicationContext(), appState.getSecurityToken());
                if (NetworkManager.checkStatusNetwork(context)) {
                    ModuloBase modulo;
                    if (action == PRENDINOTIFICANOTIFICA) {
                        if (args[0].tipo.equalsIgnoreCase("trasparenza"))
                            modulo = actionNot.PresaInCaricoNotifica(id, serial);
                        else
                            modulo = actionNot.PresaInCaricoNotificaSv(id, serial);
                        SchedaStorer ss = new SchedaStorer(args[0].tipo, modulo.getProtocollo(), context);
                        ss.salva(modulo);

                    } else
                        lista = actionNot.GetAllNotifiche();
                }
            } catch (SocketTimeoutException e) {
                SALogger.log("TextIconArrayAdapter", e.getMessage());
            } catch (SAException e) {
                SALogger.log("TextIconArrayAdapter", e.getMessage());
            } catch (Exception e) {
                SALogger.log("TextIconArrayAdapter", e.getMessage());
            }
            return lista;
        }
    }
}