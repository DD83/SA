package com.org.sappPT.utils;

import android.content.Context;
import android.content.Intent;

public class CommonUtilities {
	/**
     * Base URL of the Demo Server (such as http://my_host:8080/gcm-demo)
     */
   public static final String SERVER_URL = " http://10.1.1.3:8080/Sender/";

    /**
     * Google API project id registered to use GCM.
     */
    public static final String SENDER_ID = "379463826557";

    /**
     * Tag used on log messages.
     */
    public static final String TAG = "GCMSApp";

    /**
     * Intent used to display a message in the screen.
     */
    static final String DISPLAY_MESSAGE_ACTION =
            "com.org.sappPT.DISPLAY_MESSAGE";

    /**
     * Intent's extra that contains the message to be displayed.
     */
    static final String EXTRA_MESSAGE = "message";

    /**
     * Notifies UI to display a message.
     * <p>
     * This method is defined in the common helper because it's used both by
     * the UI and the background service.
     *
     * @param context application's context.
     * @param message message to be displayed.
     */
    static void displayMessage(Context context, String message) {
        Intent intent = new Intent(DISPLAY_MESSAGE_ACTION);
        intent.putExtra(EXTRA_MESSAGE, message);
        context.sendBroadcast(intent);
    }
}
