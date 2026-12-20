package com.org.sappPT.activity;

import android.Manifest;
import android.content.Context;
import android.content.Intent;
import android.content.pm.PackageManager;
import android.os.Build;
import android.os.Bundle;
import android.provider.Settings;
import android.view.Gravity;
import android.view.View;
import android.widget.TextView;
import android.widget.Toast;

import com.actionbarsherlock.app.SherlockFragmentActivity;
import com.org.sappPT.R;
import com.org.sappPT.login.LoginManager;
import com.org.sappPT.login.OnLoginEventListner;
import com.org.sappPT.utils.NetworkManager;

public class LoginActivity extends SherlockFragmentActivity {
    public final static String EXTRA_MESSAGE = "com.example.myapp.MESSAGE";
    private static final int REQUEST_CAMERARESULT=201;

    @Override
    protected void onCreate(Bundle savedInstanceState) {
        super.onCreate(savedInstanceState);
        setContentView(R.layout.login);


        if (Build.VERSION.SDK_INT >= Build.VERSION_CODES.M) {
            if(this.checkSelfPermission(Manifest.permission.CAMERA) == PackageManager.PERMISSION_GRANTED && this.checkSelfPermission(Manifest.permission.ACCESS_FINE_LOCATION) == PackageManager.PERMISSION_GRANTED && this.checkSelfPermission(Manifest.permission.INTERNET) == PackageManager.PERMISSION_GRANTED && this.checkSelfPermission(Manifest.permission.GET_ACCOUNTS) == PackageManager.PERMISSION_GRANTED && this.checkSelfPermission(Manifest.permission.READ_PHONE_STATE) == PackageManager.PERMISSION_GRANTED){
            }else{
                if(shouldShowRequestPermissionRationale(Manifest.permission.CAMERA)){
                    Toast.makeText(this,"Your Permission is needed to get access the camera,gps",Toast.LENGTH_LONG).show();
                }
                requestPermissions(new String[]{ Manifest.permission.WRITE_EXTERNAL_STORAGE,Manifest.permission.READ_EXTERNAL_STORAGE,Manifest.permission.CAMERA,Manifest.permission.ACCESS_NETWORK_STATE, Manifest.permission.ACCESS_FINE_LOCATION, Manifest.permission.ACCESS_COARSE_LOCATION, Manifest.permission.INTERNET, Manifest.permission.GET_ACCOUNTS, Manifest.permission.READ_PHONE_STATE, Manifest.permission.VIBRATE, Manifest.permission.WAKE_LOCK, Manifest.permission.RECEIVE_BOOT_COMPLETED}, REQUEST_CAMERARESULT);
            }
        }

    }

	  /*  @Override
        public boolean onOptionsItemSelected(MenuItem item) {
	        if (item.getItemId() == android.R.id.home) {
	            NavUtils.navigateUpFromSameTask(this);
	            return true;
	        }
	        return super.onOptionsItemSelected(item);
	    }*/

    public void sendMessage(View view) {
        if (NetworkManager.checkStatusNetwork(this)) {
            Intent intent = new Intent(this, SoapCallActivity.class);
            TextView tv_user;
            TextView tv_pswd;
            tv_user = (TextView) findViewById(R.id.user_id);
            tv_pswd = (TextView) findViewById(R.id.passwd);
            String android_id = Settings.Secure.getString(getBaseContext().getContentResolver(), Settings.Secure.ANDROID_ID);
            String user = tv_user.getText().toString();
            String pswd = tv_pswd.getText().toString();
            LoginManager lm = new LoginManager(this, user, pswd, android_id);
            lm.setOnLoginEventListner(new OnLoginEventListner() {

                @Override
                public void onLogon(Context context, String result) {
                    if (result == null || result.equalsIgnoreCase("")) {
                        Intent intent = new Intent(context, MenuActivity.class);
                        startActivity(intent);
                        finish();
                    } else {
                        ErroriDialog err = new ErroriDialog(context, getString(R.string.credenzialiErrate));
                        err.show();
                    }
                }
            });
            lm.Login(true);

        } else {
            Toast toast = Toast
                    .makeText(
                            getApplicationContext(),
                            getString(R.string.connessioneNonTrovata),
                            Toast.LENGTH_LONG);
            toast.setGravity(Gravity.CENTER, 0, 0);
            toast.show();
        }
    }
}