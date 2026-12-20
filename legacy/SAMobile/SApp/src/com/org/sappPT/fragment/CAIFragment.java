package com.org.sappPT.fragment;

//import java.security.MessageDigest;
//import java.util.List;
//
//import org.ksoap2.SoapEnvelope;
//import org.ksoap2.serialization.PropertyInfo;
//import org.ksoap2.serialization.SoapObject;
//import org.ksoap2.serialization.SoapSerializationEnvelope;
//import org.ksoap2.transport.HttpTransportSE;

//import android.app.Dialog;

import android.app.Dialog;
import android.os.Bundle;
//import android.os.Environment;
import android.util.Log;
import android.view.LayoutInflater;
import android.view.View;
import android.view.ViewGroup;
import android.view.WindowManager;
import android.widget.Button;
import android.widget.TabHost;

import com.org.sappPT.R;
import com.org.sappPT.activity.moduli.CAIDialog;
//import com.org.sappPT.entities.Utente;
//import com.org.sappPT.entities.anagrafica.VeicoloTrasparenza;
import com.org.sappPT.entities.moduli.DataCAI;
import com.org.sappPT.entities.moduli.ModuloBase;
import com.org.sappPT.entities.moduli.ModuloSversamento;
import com.org.sappPT.eventlistner.OnCloseEventListner;
//import com.org.sappPT.entities.moduli.ModuloSversamento;
//import com.org.sappPT.eventlistner.OnCloseEventListner;
import com.org.sappPT.list.adapter.VeicoliArrayAdapter;
import com.org.sappPT.listener.TabManager;
//import com.org.sappPT.utils.Serializer;
//import com.org.sappPT.utils.StringheUtili;

public class CAIFragment extends BaseFragment {

    CAIDialog dialog;
    protected Button _button;
    protected TabHost mTabHost;
    protected TabManager mTabManager;
    int index = -1;
    VeicoliArrayAdapter ada1 = null;

    DataCAI cai;

    private ModuloBase modulo;

    @Override

    protected String getName() {
        return "CAI";
    }

    @Override
    public void onCreate(Bundle savedInstanceState) {
        super.onCreate(savedInstanceState);
        Log.e("Test", "hello");
        if (!bm.hash.containsKey("cai"))
            bm.hash.put("cai", this);
    }

    public void showDialog(View v) {

        dialog = new CAIDialog(bm, this.cai);
        dialog.setTitle(getString(R.string.DialogCAI));
        dialog.setOnCloseEventListner(new OnCloseEventListner() {

            @Override
            public void onClose(Dialog d) {
                cai = dialog.save();
                //ada1.notifyDataSetChanged();
            }
        });

        WindowManager.LayoutParams lp = new WindowManager.LayoutParams();
        lp.copyFrom(dialog.getWindow().getAttributes());
        lp.width = WindowManager.LayoutParams.FILL_PARENT;
        lp.height = WindowManager.LayoutParams.FILL_PARENT;
        dialog.show();
        dialog.getWindow().setAttributes(lp);
    }

    @Override
    public void onActivityCreated(Bundle savedInstanceState) {
        super.onActivityCreated(savedInstanceState);
        _button = (Button) bm.findViewById(R.id.button1);
        _button.setOnClickListener(new ButtonClickHandler());
    }

    public class ButtonClickHandler implements View.OnClickListener {
        public void onClick(View view) {
            ModuloSversamento sv = (ModuloSversamento) bm.getModulo();
            _button = (Button) bm.findViewById(R.id.button1);
            showDialog(view);
        }
    }

    //	private static final String PAROLA = "1nt3!11tr0n1kasic5r377a3am2!3nt3";
//	private static final String SOAP_ACTION = "http://tempuri.org/GetIdCai";
//	private static final String NAMESPACE = "http://tempuri.org/";
//	private static final String METHOD_NAME = "GetIdCai";
//	private static final String URL = "http://mob.sicurezzaeambientespa.com/handler/caitablet.asmx?WSDL";
//		
//	public String GetIdCAI(int CodUtente,String CodiceControllo) throws Exception
//	{
//	SoapObject request = new SoapObject(NAMESPACE, METHOD_NAME);
//
//	PropertyInfo info = new PropertyInfo();
//	info.setName("CodUtente");
//	info.setValue(new Integer(CodUtente).toString());
//	request.addProperty(info);
//	
//	PropertyInfo info2 = new PropertyInfo();
//	info2.setName("CodiceControllo");
//	info2.setValue(CodiceControllo);
//	request.addProperty(info2);
//
//	SoapSerializationEnvelope envelope = new
//	SoapSerializationEnvelope(SoapEnvelope.VER11);
//	envelope.dotNet = true;
//	envelope.setOutputSoapObject(request);
//
//	HttpTransportSE androidHttpTransport = new HttpTransportSE(URL);
//	androidHttpTransport.setXmlVersionTag("<?xml version=\"1.0\"encoding=\"utf-8\"?>");
//	androidHttpTransport.call(SOAP_ACTION, envelope);
//
//	SoapObject resultsRequestSOAP = (SoapObject) envelope.bodyIn;
//	return resultsRequestSOAP.getProperty(0).toString();
//	}
    @Override
    public void bind(ModuloBase mb) {

        ModuloSversamento mt = (ModuloSversamento) mb;
        this.cai = mt.getCAI();
        //Da inserire un bind per il preview del modulo CAI
        super.bind(mb);
    }


    @Override
    public View onCreateView(LayoutInflater inflater, ViewGroup container,
                             Bundle savedInstanceState) {
        View view = inflater.inflate(R.layout.info_cai, container, false);
        return view;
    }

    @Override
    public void onDestroyView() {
        Log.i("MakeMachine", "Mi sto distrugendo");
        super.onDestroyView();
    }

    @Override
    public ModuloBase save(ModuloBase mb) {
        ((ModuloSversamento) mb).setCAI(cai);
        return super.save(mb);
    }

    @Override
    public void setEditable(boolean editable) {
        if (((Button) bm.findViewById(R.id.button)) != null)
            ((Button) bm.findViewById(R.id.button)).setEnabled(editable);
    }
}