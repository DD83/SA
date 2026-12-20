package com.org.sappPT.utils;

import java.io.File;
import java.io.FileOutputStream;
import java.io.IOException;
import java.text.SimpleDateFormat;
import java.util.Date;

import android.os.Environment;

public class SALogger {

    public static void log(String TAG, String MESSAGE) {
        FileOutputStream fos = null;
        File dir = new File(Environment.getExternalStorageDirectory().getPath() + "/sappandroidCLOPT/log");
        if (!dir.exists()) dir.mkdir();
        SimpleDateFormat sdf = new SimpleDateFormat("yyyy_MM_dd");
        String strFilePath = dir.getAbsolutePath() + "/log_" + sdf.format(new Date()) + ".log";
        sdf = new SimpleDateFormat("HH_mm_ss");
        String logText = sdf.format(new Date()) + "\t\t" + TAG + "\t\t" + MESSAGE;
        try {
            fos = new FileOutputStream(strFilePath, true);
            fos.write(logText.getBytes());

        } catch (Exception ex) {

        } finally {
            if (fos != null) {
                try {
                    fos.close();
                } catch (IOException e) {
                    // TODO Auto-generated catch block
                    e.printStackTrace();
                }
                fos = null;
            }
        }
    }
}