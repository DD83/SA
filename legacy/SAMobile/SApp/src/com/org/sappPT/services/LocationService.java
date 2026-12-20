package com.org.sappPT.services;

import java.util.Date;
import com.org.sappPT.db.DatabaseHelper;
import com.org.sappPT.entities.AuthorizationToken;
import com.org.sappPT.entities.Coordinata;
import com.org.sappPT.entities.anagrafica.Task;
import com.org.sappPT.serviceentities.request.ModuloSettaArrivoRequest;
import com.org.sappPT.utils.JSonBuilder;

import com.org.sappPT.R;
import android.app.Service;
import android.content.Intent;
import android.location.Criteria;
import android.location.Location;
import android.location.LocationListener;
import android.location.LocationManager;
import android.os.Bundle;
import android.os.Handler;
import android.os.IBinder;
import android.util.Log;
import android.widget.Toast;

public class LocationService extends Service implements LocationListener {
	LocationManager locManager ;
	Criteria crit;
	Coordinata coo;
	boolean gpsEnabled ;
	private Handler mPeriodicEventHandler;
	private final int PERIODIC_EVENT_TIMEOUT = 10*1000;
    private final int PERIODIC_EVENT_PAUSA = 1*1000;
    int time=0;
	
	@Override
	public IBinder onBind(Intent arg0) {
		return null;
	}
	     protected Task getTask(){
	    	 Task task=null;
	    	 DatabaseHelper dbh = new DatabaseHelper(this);
				try{
						 task=dbh.getFirstCoordinateTask();
						
				}catch(Exception ex){
					Log.e(getString(R.string.ErroreTaskTrasparenza),ex.getMessage());
				}
				finally{dbh.close();}
	    	 return task;
	     }
	protected void startUpdates(){ locManager.requestLocationUpdates(LocationManager.GPS_PROVIDER, 0, 0, this);}
	protected void removeUpdates(){ locManager.removeUpdates(this);}
	
	public void setArrivo(Coordinata coord,Task tsk){
		ModuloSettaArrivoRequest hrhr = new ModuloSettaArrivoRequest();
		hrhr.setProtocollo(tsk.getProtocollo());
		hrhr.setDataArrivo(coord==null?new Date():coord.getData());
		hrhr.setLatitudine(coord==null?0:coord.getLatitudine());
		hrhr.setLongitudine(coord==null?0:coord.getLongitudine());
		AuthorizationToken authorizationToken=new AuthorizationToken();
		authorizationToken.setSecurityToken(null);
		hrhr.setAuthorizationToken(authorizationToken);
		tsk.setJSON( JSonBuilder.toJson(hrhr));
		DatabaseHelper dbh = new DatabaseHelper(this);
			try{
				dbh.updateTask(tsk);
			}catch(Exception ex){
				Log.e(getString(R.string.ErroreTaskTrasparenza),ex.getMessage());
			}
			finally{dbh.close();}
	}
	
	@Override
	public int onStartCommand(Intent intent, int flags, int startId) {
		String Servizio_Partito_Location = getString(R.string.Servizio_Partito_Location);
		Toast.makeText(this,Servizio_Partito_Location, Toast.LENGTH_LONG).show();
		locManager= (LocationManager) this.getSystemService(LocationService.LOCATION_SERVICE);
        crit = new Criteria();
        crit.setAccuracy(Criteria.ACCURACY_FINE);
        gpsEnabled=locManager.isProviderEnabled(LocationManager.GPS_PROVIDER);
        mPeriodicEventHandler = new Handler();
        mPeriodicEventHandler.postDelayed(doPeriodicTask, 1000);
		return super.onStartCommand(intent, flags, startId);
	}
	 private Runnable doPeriodicTask = new Runnable()
	    {
	        public void run() 
	        {
	        	Task tsk=getTask();
	            if(tsk==null || !gpsEnabled)
	            	 mPeriodicEventHandler.postDelayed(doPeriodicTask, PERIODIC_EVENT_TIMEOUT);
	            else{
	            	if(time==0)
	            	startUpdates();
	            	if(coo!=null || time>60){
	            		removeUpdates();
	            		 while(tsk!=null){
	     			    	setArrivo(coo,tsk);
	     			    	tsk=getTask();
	     			    }
	            		 time=0;
	            		 coo=null;
	            		 mPeriodicEventHandler.postDelayed(doPeriodicTask, PERIODIC_EVENT_TIMEOUT);
	            	}else{
	            		time+=1;
	            		mPeriodicEventHandler.postDelayed(doPeriodicTask, PERIODIC_EVENT_PAUSA);
	            	}
	            }    	   
	        }
	    };
	    
	public void onLocationChanged(Location arg0) {
		Location userLoc = null;
		userLoc = locManager.getLastKnownLocation(locManager.getBestProvider(crit , true));
		float acc= userLoc.getAccuracy();
		
			 Coordinata coord=new Coordinata();
			 coord.setLatitudine(userLoc.getLatitude());
			 coord.setLongitudine(userLoc.getLongitude());
			 Date date = new Date(userLoc.getTime());
			// DateFormat dateFormat = android.text.format.DateFormat.getDateFormat(getApplicationContext());
			// SALogger.log("LOCATION","lat: "+coord.getLatitudine()+" lng: "+coord.getLongitudine()+ " accuracy:"+acc +" date:"+dateFormat.format(date)); 
			 coord.setData(date);
			 if(acc<=48){
				 coo=coord;
			 } 
	}

	public void onProviderDisabled(String arg0) {
		gpsEnabled=false;
	}

	public void onProviderEnabled(String arg0) {
		gpsEnabled=true;
		locManager= (LocationManager) this.getSystemService(LocationService.LOCATION_SERVICE);
        //Location userLoc = null;
        if(locManager.isProviderEnabled(LocationManager.GPS_PROVIDER)||locManager.isProviderEnabled(LocationManager.NETWORK_PROVIDER)){
        	crit = new Criteria();
            crit.setAccuracy(Criteria.ACCURACY_FINE);
            Location userLoc = locManager.getLastKnownLocation(locManager.getBestProvider(crit , true));
        }
	}

	public void onStatusChanged(String arg0, int arg1, Bundle arg2) {
		// TODO Auto-generated method stub
	}
}