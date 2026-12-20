package com.org.sappPT.listener;

import android.app.Activity;
import android.app.AlertDialog;
import android.app.ProgressDialog;
import android.content.Context;
import android.content.DialogInterface;
import android.content.Intent;
import android.location.Criteria;
import android.location.LocationManager;
import android.os.AsyncTask;
import android.os.Message;
import android.provider.Settings;
import android.util.Log;

import com.org.sappPT.entities.Coordinata;

import java.util.List;



public class SAppLocationListener extends AsyncTask<String, Void, Coordinata> //implements LocationListener 
{
	LocationManager locManager ;
	Criteria crit;
	Coordinata coo=null;
    private ProgressDialog dialog;
    List<Message> titles;
    private Activity activity;
    private Context context;
    protected AlertDialog alertDialog ;
    public boolean gpsEnabled=false;
    
    
@SuppressWarnings("static-access")
public SAppLocationListener(Activity activity) {
    this.activity = activity;
    context = activity;
    dialog = new ProgressDialog(context);
    locManager= (LocationManager) context.getSystemService(context.LOCATION_SERVICE);
    //locManager.requestLocationUpdates(LocationManager.GPS_PROVIDER, 0, 0, this);
    if(locManager.isProviderEnabled(LocationManager.GPS_PROVIDER)){
    	gpsEnabled=true;
    	
    }
    else{
    	gpsEnabled=false;
    	this.showSettingsAlert();
    }
    	
    	
}

@Override
protected Coordinata doInBackground(String... arg0) {
	Log.i("PIPPOA","PIPPOA");
	try{    
		Log.i("PIPPOT","TIME -1");
    	//int timeOut=0;
    	Log.i("PIPPOT","TIME0");
    	/*while(coo==null && timeOut<60){
    		Log.i("PIPPOT","TIME"+timeOut);
    		timeOut+=1;
    		//Thread.sleep(1000);
    		
    	}*/
    } catch(Exception ex){
    		 Log.e("Errore in db", ex.getMessage());
    		 Log.i("PIPPOT","TIME-2");
    	 }
    return coo;
}


@SuppressWarnings("deprecation")
	@Override
protected void onPostExecute(final Coordinata success) {
	Log.i("PIPPO2A","PIPPO2A");
 //	locManager.removeUpdates(this);
 //	BaseModuleActivity bma=(BaseModuleActivity) this.activity;
 //	bma.setArrivo(success);
 	if (dialog.isShowing()) {
         dialog.dismiss();
     }
 
}

protected void onPreExecute() {
    this.dialog.setMessage("Progress start");
    this.dialog.show();
}


/*
 

protected Coordinata doInBackground(final String... args) {
	
    try{    
    	int timeOut=0;
    	while(coo==null && timeOut<60){
    		timeOut+=1;
    		Thread.sleep(1000);
    	}
    } catch(Exception ex){
    		 Log.e("Errore in db", ex.getMessage());
    	 }
    return coo;
      }



@Override
public void onLocationChanged(Location arg0) {
	 Location userLoc = null;
	 Criteria crit = new Criteria();
     crit.setAccuracy(Criteria.ACCURACY_FINE);
	 userLoc = locManager.getLastKnownLocation(locManager.getBestProvider(crit , true));
	float acc= userLoc.getAccuracy();
	 
	 try{
		 Coordinata cooApp=new Coordinata();
		 cooApp.setLatitudine(userLoc.getLatitude());
		 cooApp.setLongitudine(userLoc.getLongitude());
		 Date date = new Date(userLoc.getTime());
		 DateFormat dateFormat = android.text.format.DateFormat.getDateFormat(context.getApplicationContext());
		 SALogger.log("LOCATION","lat: "+cooApp.getLatitudine()+" lng: "+cooApp.getLongitudine()+ " accuracy:"+acc +" date:"+dateFormat.format(date)); 
		 cooApp.setData(date);
		// dbh.addCoordinata(coo);
	 }
	 catch(Exception ex){
		 Log.e("Errore in db", ex.getMessage());
	 }finally{
		
	 }
	
}


@Override
public void onProviderDisabled(String arg0) {
	MySecurityApp appState = ((MySecurityApp)context.getApplicationContext()); 
	appState.setGpsEnabled(false);
	
}


@Override
public void onProviderEnabled(String arg0) {
	MySecurityApp appState = ((MySecurityApp)context.getApplicationContext()); 
	appState.setGpsEnabled(true);
	locManager= (LocationManager) context.getSystemService(context.LOCATION_SERVICE);
	locManager.requestLocationUpdates(LocationManager.GPS_PROVIDER, 0, 0, this);
    Location userLoc = null;
    if(locManager.isProviderEnabled(LocationManager.GPS_PROVIDER)||locManager.isProviderEnabled(LocationManager.NETWORK_PROVIDER)){
             crit = new Criteria();
            crit.setAccuracy(Criteria.ACCURACY_FINE);
            userLoc = locManager.getLastKnownLocation(locManager.getBestProvider(crit , true));
            
    }
	
}


@Override
public void onStatusChanged(String arg0, int arg1, Bundle arg2) {
	// TODO Auto-generated method stub
	
}

*/

public void showSettingsAlert(){
	AlertDialog.Builder alertDialog = new AlertDialog.Builder(context);
	 
    // Setting Dialog Title
    alertDialog.setTitle("GPS is settings");

    // Setting Dialog Message
    alertDialog.setMessage("GPS is not enabled. Do you want to go to settings menu?");

    // On pressing Settings button
    alertDialog.setPositiveButton("Settings", new DialogInterface.OnClickListener() {
        public void onClick(DialogInterface dialog,int which) {
        	Intent intent = new Intent(Settings.ACTION_LOCATION_SOURCE_SETTINGS);
        	context.startActivity(intent);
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

