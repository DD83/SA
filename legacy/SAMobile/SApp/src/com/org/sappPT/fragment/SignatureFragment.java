package com.org.sappPT.fragment;

import android.os.Bundle;
import android.util.Log;
import android.view.LayoutInflater;
import android.view.View;
import android.view.ViewGroup;
import android.widget.Button;

import com.org.sappPT.R;
import com.org.sappPT.activity.moduli.ModuloSversamentoActivity;
import com.org.sappPT.entities.moduli.ModuloBase;

public class SignatureFragment extends BaseFragment  {
	public static final int SIGNATURE_ACTIVITY = 1;
	String _path;
	@Override
	protected String getName() {
	
		return "Signature";
	}
	@Override
	public void onCreate(Bundle savedInstanceState) {
		super.onCreate(savedInstanceState);
		/*Log.e("Test", "hello");	
		if(!bm.hash.containsKey("photo"))
		bm.hash.put("photo", this);*/
		bind(bm.getModulo());
	}
	
	
	@Override
	public void onActivityCreated(Bundle savedInstanceState) {
		super.onActivityCreated(savedInstanceState);
		Button getSignature = (Button) bm.findViewById(R.id.signature);
    	if(getSignature!=null)
        getSignature.setOnClickListener(new View.OnClickListener() {
            public void onClick(View view) {
               ((ModuloSversamentoActivity)bm).openDialogFirma();
            }
        });
	}

	@Override
	public View onCreateView(LayoutInflater inflater, ViewGroup container,
			Bundle savedInstanceState) {
		View view = inflater.inflate(R.layout.activity_capture_signature, container, false);
		return view;
	}
	
	@Override
	public void onDestroyView() {
		Log.i("MakeMachine","Mi sto distrugendo");
		super.onDestroyView();
	}
	
	@Override
	public ModuloBase save(ModuloBase mb) {
		
		
		return super.save(mb);
	}
	
	@Override
	public void setEditable(boolean editable) {
		if(((Button)bm.findViewById(R.id.signature))!=null)
		((Button)bm.findViewById(R.id.signature)).setEnabled(editable);
	}
}