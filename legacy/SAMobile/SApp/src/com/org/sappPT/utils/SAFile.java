package com.org.sappPT.utils;

import android.content.Context;
import android.graphics.Bitmap;
import android.graphics.Canvas;
import android.graphics.Paint;
import android.net.Uri;

import com.org.sappPT.R;

import java.io.BufferedOutputStream;
import java.io.ByteArrayOutputStream;
import java.io.File;
import java.io.FileInputStream;
import java.io.FileNotFoundException;
import java.io.FileOutputStream;
import java.io.IOException;
import java.io.InputStream;
import java.io.OutputStream;
import java.text.DateFormat;
import java.text.SimpleDateFormat;

public class SAFile {

    public static Uri saveImgWithDataTime(File flfoto, Bitmap loadedBitmap, Context context)
    {
        Uri uri = null;

        BufferedOutputStream bos = null;
        File file = null;
        try {
            String filePath = flfoto.getPath();
            Bitmap drawableBitmap = loadedBitmap.copy(Bitmap.Config.ARGB_8888, true);

            Canvas canvas = new Canvas(drawableBitmap);
            canvas.drawBitmap(drawableBitmap, 0, 0, null);
            float indice= (canvas.getHeight()/100)*2f;
            Paint paint = new Paint();
            paint.setColor(context.getResources().getColor(R.color.sa_yellow));
            paint.setTextSize(indice);
            DateFormat dateFormatter1 = new SimpleDateFormat("dd-MM-yyyy");
            DateFormat dateFormatter2 = new SimpleDateFormat("hh:mm:ss");
            dateFormatter1.setLenient(false);
            dateFormatter2.setLenient(false);
            java.util.Date today = new java.util.Date();
            String d = dateFormatter1.format(today);
            String t = dateFormatter2.format(today);
            canvas.drawText("" + d + ", " + t, 20f , indice + 20f, paint);

            ByteArrayOutputStream bytes = new ByteArrayOutputStream();
            drawableBitmap.compress(Bitmap.CompressFormat.JPEG, 100, bytes);

            file = new File(filePath);
            file.createNewFile();
            //FileOutputStream fo = new FileOutputStream(file);

            bos = new BufferedOutputStream(new FileOutputStream(file));
            bos.write(bytes.toByteArray());
            bos.flush();
            //bos.close();
        } catch (FileNotFoundException e1) {
            //e1.printStackTrace();
            SALogger.log("PhotoDataTime 1", e1.getMessage());
        } catch (IOException e) {
            //e.printStackTrace();
            SALogger.log("PhotoDataTime 2", e.getMessage());
        } finally {
            try {
                if (bos != null)
                    bos.close();
                    bos=null;
            } catch (IOException e) {
                //e.printStackTrace();
                SALogger.log("PhotoDataTime finally", e.getMessage());
            }
        }
        if (file.exists()) uri = Uri.parse(file.getAbsolutePath());
        return uri;
    }

    public static Uri saveBitmap(File flfoto, Bitmap bmp) {
        Uri uri = null;
        ByteArrayOutputStream stream = null;
        byte[] byteArray = null;
        try {
            stream = new ByteArrayOutputStream();
            bmp.compress(Bitmap.CompressFormat.PNG, 100, stream);
            bmp.recycle();
            byteArray = stream.toByteArray();
        } catch (Exception e) {
            SALogger.log("saveBitmap conversione", e.getMessage());
        } finally {
            if (stream != null)
                try {
                    stream.close();
                    stream = null;
                } catch (IOException e1) {
                    SALogger.log("saveBitmap conversione finally", e1.getMessage());
                    //e1.printStackTrace();
                }
        }
        bmp = null;
        BufferedOutputStream bos = null;
        try {
            bos = new BufferedOutputStream(new FileOutputStream(flfoto));
            bos.write(byteArray);
            bos.flush();
        } catch (FileNotFoundException e1) {
            SALogger.log("saveBitmap scrittura", e1.getMessage());
        } catch (IOException e) {
            SALogger.log("saveBitmap scrittura", e.getMessage());
        } finally {
            try {
                if (bos != null)
                    bos.close();
                    bos = null;
            } catch (IOException e) {
                SALogger.log("saveBitmap scrittura finally", e.getMessage());
                //e.printStackTrace();
            }
            byteArray=null;
        }
        if (flfoto.exists()) uri = Uri.parse(flfoto.getAbsolutePath());
        //System.gc();
        return uri;
    }

    public static void copyfile(File f1, File f2) throws Exception {
        InputStream in = null;
        OutputStream out = null;
        byte[] buf = null;
        try {

            in = new FileInputStream(f1);
            out = new FileOutputStream(f2);
            buf = new byte[1024];
            int len;
            while ((len = in.read(buf)) > 0) {
                out.write(buf, 0, len);
            }

        } catch (FileNotFoundException ex) {
            SALogger.log("copyfile 1", ex.getMessage());
            throw ex;
        } catch (IOException e) {
            SALogger.log("copyfile 2", e.getMessage());
            throw e;
        } finally {
            try {
                if (in != null) {
                    in.close();
                    in = null;
                }
            } catch (IOException e) {
                e.printStackTrace();
                SALogger.log("copyfile 3", e.getMessage());
            }
            try {
                if (out != null) {
                    out.close();
                    out = null;
                }
            } catch (IOException e) {
                e.printStackTrace();
                SALogger.log("copyfile 4", e.getMessage());
            }
            buf = null;
        }
        //  System.gc();
    }
}