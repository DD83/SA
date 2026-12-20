package com.org.sappPT.activity.settings;

import java.io.File;

import com.org.sappPT.activity.LoginActivity;



import android.app.Activity;
import android.content.Intent;
import android.os.Bundle;
import android.os.Environment;

public class LogOutActivity extends Activity {
	@Override
    protected void onCreate(Bundle savedInstanceState) {
		super.onCreate(savedInstanceState);
		
		Intent intent =null;
		File homedir = new File(Environment.getExternalStorageDirectory().getPath()+ "/sappandroidCLOPT/");
		if(!homedir.exists())homedir.mkdirs();
		File logged=new File(homedir,"user.data");
		if(logged.exists()) logged.delete();
	intent= new Intent(this, LoginActivity.class);
	 startActivity(intent);
     finish();
    }
}
