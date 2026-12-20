package com.org.sappPT.utils;



import java.util.Date;

import android.location.Location;
import android.location.LocationListener;
import android.os.Bundle;

public class SAppLocationListener implements LocationListener {

    public static double latitude;
    public static double longitude;
    public static Date data=null;

    @Override
	public void onLocationChanged(Location loc)
	{
		data=new Date(loc.getTime());
		latitude=loc.getLatitude();
		longitude=loc.getLongitude();
	}

	@Override
	public void onProviderDisabled(String provider)
	{
		//print "Currently GPS is Disabled";
	}
	@Override
	public void onProviderEnabled(String provider)
	{
		//print "GPS got Enabled";
	}
	@Override
	public void onStatusChanged(String provider, int status, Bundle extras)
	{
	}
	
}

