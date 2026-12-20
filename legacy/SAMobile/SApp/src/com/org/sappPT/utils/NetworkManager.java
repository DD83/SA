package com.org.sappPT.utils;

import android.content.Context;
import android.net.ConnectivityManager;
import android.net.NetworkInfo;

public class NetworkManager {
	public static boolean checkStatusNetwork(Context ctx){
		boolean connected=false;
		ConnectivityManager cm= (ConnectivityManager) ctx.getSystemService(Context.CONNECTIVITY_SERVICE);
	    NetworkInfo netInfo = cm.getActiveNetworkInfo();   
	    if (netInfo != null && netInfo.isConnectedOrConnecting()) {
	        return true;
	    }
		return connected;
		
	}

}
