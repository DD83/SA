package com.org.sappPT.services;

import com.org.sappPT.system.MySecurityApp;

import android.app.Activity;
import android.content.BroadcastReceiver;
import android.content.Context;
import android.content.Intent;

public class UpgradeBroadcastReceiver extends BroadcastReceiver {

    @Override
    public void onReceive(Context context, Intent intent) {
        if (intent == null)
            return;
        if (context == null)
            return;

        String action = intent.getAction();
        if (action == null)
            return;

        if (action.equals(Intent.ACTION_PACKAGE_REPLACED) || action.equals(Intent.ACTION_PACKAGE_ADDED)
        		|| action.equals(Intent.ACTION_PACKAGE_CHANGED)) {
        	MySecurityApp myApp = ((MySecurityApp)((Activity)context).getApplication());

            myApp.setAppIsUpgrade(true);
        }
    }
}