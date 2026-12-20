package com.org.sappPT.activity.moduli;

import android.app.ActivityManager;
import android.app.ActivityManager.RunningServiceInfo;
import android.app.AlertDialog;
import android.content.DialogInterface;
import android.content.Intent;
import android.location.Criteria;
import android.location.LocationManager;
import android.net.Uri;
import android.os.Bundle;
import android.provider.MediaStore;
import android.provider.Settings;
import androidx.core.app.NavUtils;
import android.util.Log;
import android.view.Gravity;
import android.view.View;
import android.widget.Toast;

import com.actionbarsherlock.view.Menu;
import com.actionbarsherlock.view.MenuItem;
import com.google.gson.Gson;
import com.google.gson.GsonBuilder;
import com.google.gson.JsonElement;
import com.google.gson.JsonPrimitive;
import com.google.gson.JsonSerializationContext;
import com.google.gson.JsonSerializer;
import com.org.sappPT.R;
import com.org.sappPT.activity.BaseActivity;
import com.org.sappPT.entities.moduli.ModuloBase;
import com.org.sappPT.fragment.BaseFragment;

import java.io.File;
import java.lang.reflect.Type;
import java.util.Date;
import java.util.Hashtable;
import java.util.List;

//import java.util.ArrayList;
//import com.org.sappPT.entities.Coordinata;
//import com.org.sappPT.utils.SALogger;
//import com.org.sappPT.list.item.ImageAdapter;
//import com.org.sappPT.listener.TabManager;
//import android.app.ProgressDialog;
//import android.graphics.BitmapFactory;
//import android.location.Location;
//import android.location.LocationListener;
//import android.os.Handler;
//import android.os.Message;
//import android.view.KeyEvent;

public abstract class BaseModuleActivity extends BaseActivity {

    public static final int SIGNATURE_ACTIVITY = 1;
    //public static final int PHOTO_ACTIVITY = 2;
    public static final int DISEGNOINCIDENTE_ACTIVITY = 3;
    public Hashtable<String, BaseFragment> hash;
    protected File fileImg;
    public boolean edit = false;
    //protected Coordinata coo;
    protected static Gson gson = new GsonBuilder()
            .registerTypeAdapter(Date.class, new JsonSerializer<Date>() {
                public JsonElement serialize(Date date, Type type, JsonSerializationContext context) {
                    return new JsonPrimitive("/Date(" + date.getTime() + "+0100)/");
                }
            }).create();

    LocationManager locManager;
    Criteria crit;
    protected boolean gpsEnabled;

    public ModuloBase getModulo() {
        return null;
    }

    public void setModulo(ModuloBase modulo) {
    }

    public List<String> getPictures() {
        return null;
    }

    public String _pathFoto;
    protected boolean _taken;

    protected static final String PHOTO_TAKEN = "photo_taken";

    public void onCreate(Bundle savedInstanceState) {
        super.onCreate(savedInstanceState);
        hash = new Hashtable<String, BaseFragment>();
        locManager = (LocationManager) getSystemService(LOCATION_SERVICE);
        //locManager.requestLocationUpdates(LocationManager.GPS_PROVIDER, 0, 0, this);
        if (locManager.isProviderEnabled(LocationManager.GPS_PROVIDER)) {
            gpsEnabled = true;

        } else {
            gpsEnabled = false;
        }
    }

    public class ButtonClickHandler implements View.OnClickListener {
        public void onClick(View view) {
            Log.i("MakeMachine", "ButtonClickHandler.onClick()");
            startCameraActivity();
        }
    }

    protected void startCameraActivity() {
        Log.i("MakeMachine", "startCameraActivity()");

        Uri outputFileUri = Uri.fromFile(fileImg);

        Intent intent = new Intent(android.provider.MediaStore.ACTION_IMAGE_CAPTURE);
        intent.putExtra(MediaStore.EXTRA_OUTPUT, outputFileUri);

        startActivityForResult(intent, 0);
    }

    @Override
    protected void onActivityResult(int requestCode, int resultCode, Intent data) {
        switch (requestCode) {
            case SIGNATURE_ACTIVITY:
                if (resultCode == RESULT_OK) {

                    Bundle bundle = data.getExtras();
                    String status = bundle.getString("status");
                    if (status.equalsIgnoreCase("done")) {
                        Toast toast = Toast.makeText(this, "Signature capture successful!", Toast.LENGTH_SHORT);
                        toast.setGravity(Gravity.TOP, 105, 50);
                        toast.show();
                    }
                }
                break;
            case DISEGNOINCIDENTE_ACTIVITY:
                if (resultCode == RESULT_OK) {

                    Bundle bundle = data.getExtras();
                    String status = bundle.getString("status");
                    if (status.equalsIgnoreCase("done")) {
                        Toast toast = Toast.makeText(this, "Disegno salvato correttamente!", Toast.LENGTH_SHORT);
                        toast.setGravity(Gravity.TOP, 105, 50);
                        toast.show();
                    }
                }
                break;

            default:
                Log.i("MakeMachine", "resultCode: " + resultCode);

                switch (resultCode) {
                    case 0:
                        Log.i("MakeMachine", "User cancelled");
                        break;

                    case -1:
                        onPhotoTaken();
                        break;
                }
                break;
        }
//	 	Log.i( "MakeMachine", "resultCode: " + resultCode );
//	 	switch( resultCode )
//	 	{
//	 		case 0:
//	 			Log.i( "MakeMachine", "User cancelled" );
//	 			break;
//	 			
//	 		case -1:
//	 			onPhotoTaken();
//	 			break;
//	 	}
    }

    protected void onPhotoTaken() {
        Log.i("MakeMachine", "onPhotoTaken");
    }

    @Override
    protected void onRestoreInstanceState(Bundle savedInstanceState) {
        Log.i("MakeMachine", "onRestoreInstanceState()");
        if (savedInstanceState.getBoolean(BaseModuleActivity.PHOTO_TAKEN)) {
            onPhotoTaken();
        }
    }

    @Override
    protected void onSaveInstanceState(Bundle outState) {
        outState.putBoolean(BaseModuleActivity.PHOTO_TAKEN, _taken);
    }

    public void save() {
    }

    public void send() {
    }

    public void delete() {
    }

    public void undo() {
    }

    @Override
    public boolean onCreateOptionsMenu(Menu menu) {

        menu.add("Salva")
                .setOnMenuItemClickListener(new MenuItem.OnMenuItemClickListener() {
                    @Override
                    public boolean onMenuItemClick(MenuItem item) {
                        save();
                        return true;
                    }
                })
                .setIcon(R.drawable.ic_content_save)
                .setShowAsAction(MenuItem.SHOW_AS_ACTION_IF_ROOM);
        menu.add("Invia")
                .setOnMenuItemClickListener(new MenuItem.OnMenuItemClickListener() {
                    @Override
                    public boolean onMenuItemClick(MenuItem item) {
                        send();
                        return true;
                    }
                })
                .setIcon(R.drawable.ic_social_send_now)
                .setShowAsAction(MenuItem.SHOW_AS_ACTION_IF_ROOM);
        super.onCreateOptionsMenu(menu);
        return true;
    }

    @Override
    public boolean onOptionsItemSelected(MenuItem item) {
        if (this.getModulo().getProtocollo() == null || this.getModulo().getProtocollo().trim().equals("")) {
            switch (item.getItemId()) {
                case android.R.id.home:
                    NavUtils.navigateUpFromSameTask(this);
                    return true;
            }
            return super.onOptionsItemSelected(item);
        } else
            return false;
    }

    protected boolean isServiceRunning(String serviceName) {

        ActivityManager activityManager = (ActivityManager) getSystemService(ACTIVITY_SERVICE);
        for (RunningServiceInfo runningServiceInfo : activityManager.getRunningServices(Integer.MAX_VALUE)) {
            if (serviceName.equals(runningServiceInfo.service.getClassName())) {
                return true;
            }
        }
        return false;
    }

    public void salvArrivo() {
    }

    public void showSettingsAlert() {
        AlertDialog.Builder alertDialog = new AlertDialog.Builder(this);

        // Setting Dialog Title
        alertDialog.setTitle("GPS is settings");

        // Setting Dialog Message
        alertDialog.setMessage("GPS is not enabled. Do you want to go to settings menu?");

        // On pressing Settings button
        alertDialog.setPositiveButton("Settings", new DialogInterface.OnClickListener() {
            public void onClick(DialogInterface dialog, int which) {
                Intent intent = new Intent(Settings.ACTION_LOCATION_SOURCE_SETTINGS);
                startActivity(intent);
            }
        });
        // on pressing cancel button
        alertDialog.setNegativeButton("Cancel", new DialogInterface.OnClickListener() {
            public void onClick(DialogInterface dialog, int which) {
                dialog.cancel();
            }
        });
        // Showing Alert Message
        alertDialog.show();
    }
}