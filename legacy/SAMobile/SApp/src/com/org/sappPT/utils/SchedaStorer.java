package com.org.sappPT.utils;

import android.content.Context;
import android.graphics.Bitmap;
import android.graphics.BitmapFactory;
import android.graphics.Canvas;
import android.graphics.Paint;
import android.net.Uri;
import android.os.Environment;
import android.util.Log;

import com.org.sappPT.R;
import com.org.sappPT.db.DatabaseHelper;
import com.org.sappPT.entities.moduli.ModuloBase;

import java.io.BufferedOutputStream;
import java.io.ByteArrayOutputStream;
import java.io.File;
import java.io.FileInputStream;
import java.io.FileNotFoundException;
import java.io.FileOutputStream;
import java.io.IOException;
import java.text.DateFormat;
import java.text.SimpleDateFormat;
import java.util.ArrayList;
import java.util.List;

public class SchedaStorer {
    private String tipoScheda;
    private String protocollo;
    private Context context;

    public SchedaStorer(String tipoScheda, String protocollo, Context context) {
        this.tipoScheda = tipoScheda;
        this.protocollo = protocollo;
        this.context = context;
    }

    public void salva(ModuloBase modulo) {
        File dir = new File(Environment.getExternalStorageDirectory().getPath() + "/sappandroidCLOPT/" + tipoScheda + "/" + protocollo + "/");
        if (!dir.exists()) dir.mkdirs();
        //File fl = new File(dir, "modulo.xml");
        if (modulo.getFoto() != null) {
            for (int i = 0; i < modulo.getFoto().size(); i++) {
                BufferedOutputStream bos = null;
                try {
                    File flfoto = new File(dir, "foto_" + i + ".jpg");

                    String filePath = flfoto.getPath();
                    Bitmap drawableBitmap = BitmapFactory.decodeFile(filePath);

                    Canvas canvas = new Canvas(drawableBitmap);
                    canvas.drawBitmap(drawableBitmap, 0, 0, null);
                    Paint paint = new Paint();
                    paint.setColor(context.getResources().getColor(R.color.white));
                    paint.setTextSize(22);
                    DateFormat dateFormatter1 = new SimpleDateFormat("dd-MM-yyyy");
                    DateFormat dateFormatter2 = new SimpleDateFormat("hh:mm:ss");
                    dateFormatter1.setLenient(false);
                    dateFormatter2.setLenient(false);
                    java.util.Date today = new java.util.Date();
                    String d = dateFormatter1.format(today);
                    String t = dateFormatter2.format(today);
                    canvas.drawText("" + d + ", " + t, 20f , drawableBitmap.getHeight() - 24, paint);

                    ByteArrayOutputStream bytes = new ByteArrayOutputStream();
                    drawableBitmap.compress(Bitmap.CompressFormat.JPEG, 40, bytes);


                    //String path = Environment.getExternalStorageDirectory()+ "/Pictures/" + "pic_" + imagename + ".jpg";
                    File file = new File(filePath);
                    file.createNewFile();
                    FileOutputStream fo = new FileOutputStream(file);

                    bos = new BufferedOutputStream(new FileOutputStream(file));
                    //bos.write(modulo.getFoto().get(i));
                    bos.write(bytes.toByteArray());
                    bos.flush();
                    bos.close();
                } catch (FileNotFoundException e1) {
                    e1.printStackTrace();
                } catch (IOException e) {
                    e.printStackTrace();
                } finally {
                    try {
                        if (bos != null)
                            bos.close();
                    } catch (IOException e) {
                        e.printStackTrace();
                    }
                }
            }
        }
        modulo.setFoto(null);
        modulo.setPhotos(null);
        Serializer.SerializeObject(modulo, context);
    }

    public ModuloBase get() {
        ModuloBase modulo = null;
        File dir = new File(Environment.getExternalStorageDirectory().getPath() + "/sappandroidCLOPT/" + tipoScheda + "/" + protocollo + "/");
        File fl = new File(dir, "modulo.xml");
        boolean bl = fl.exists();
        modulo = (ModuloBase) Serializer.DeserializeObject(tipoScheda, protocollo, context);
        File fls[] = dir.listFiles(new FotoFileFilter());
        //List<byte[]> foto=new ArrayList<byte[]>();
        List<Uri> photos = new ArrayList<Uri>();
        for (int i = 0; i < fls.length; i++) {
            Uri uri = Uri.parse(fls[i].getAbsolutePath());
            photos.add(uri);
             /* FileInputStream fin=null;
            try {
				fin = new FileInputStream(fls[i]);
				byte fileContent[] = new byte[(int)fls[i].length()];
				fin.read(fileContent);
				foto.add(fileContent);
				Bitmap bmp=BitmapFactory.decodeByteArray(fileContent,0,fileContent.length);
				photos.add(bmp);
			} catch (FileNotFoundException e) {
				e.printStackTrace();
			}
			catch (IOException e) {
				// TODO Auto-generated catch block
				e.printStackTrace();
			}finally{
				if(fin!=null)try{fin.close();} catch (IOException e) {
					Log.e("Errore nella chiusura del fileinput",e.getMessage());
				}
			}*/

        }
        //modulo.setFoto(foto);
        modulo.setPhotos(photos);
        return modulo;
    }

    public boolean exists(String name) {
        boolean exi = false;
        File fl = null;
        File dir = new File(Environment.getExternalStorageDirectory().getPath() + "/sappandroidCLOPT/" + tipoScheda + "/" + protocollo + "/");
        if (name == null)
            fl = new File(dir, "modulo.xml");
        else
            fl = new File(dir, name);
        exi = fl.exists();
        return exi;
    }

    public void deleteAll() {
        File dir = new File(Environment.getExternalStorageDirectory().getPath() + "/sappandroidCLOPT/" + tipoScheda + "/" + protocollo + "/");
        File files[] = dir.listFiles();
        for (int i = 0; i < files.length; i++) {
            files[i].delete();
        }
        dir.delete();
        delete();
    }

    public void delete() {
        DatabaseHelper db = new DatabaseHelper(context);
        try {
            db.deleteModulo(tipoScheda, protocollo);
        } catch (Exception e) {
            SALogger.log("Delete modulo", e.getMessage());
        } finally {
            db.close();
        }
    }

    public void deleteFoto(String name) {
        File dir = new File(Environment.getExternalStorageDirectory().getPath() + "/sappandroidCLOPT/" + tipoScheda + "/" + protocollo + "/");
        File fl = new File(dir, name);
        boolean delete = false;
        int indice = 0;
        while (!delete && indice < 6) {
            delete = fl.delete();
            indice++;
        }
        if (dir.listFiles() == null || dir.listFiles().length == 0)
            dir.delete();
    }

    public byte[] getFoto(String name) {
        File dir = new File(Environment.getExternalStorageDirectory().getPath() + "/sappandroidCLOPT/" + tipoScheda + "/" + protocollo + "/");
        File fl = new File(dir, name);
        byte fileContent[] = null;
        FileInputStream fin = null;
        try {
            fin = new FileInputStream(fl);
            fileContent = new byte[(int) fl.length()];
            fin.read(fileContent);
        } catch (FileNotFoundException e) {
            e.printStackTrace();
        } catch (IOException e) {
            // TODO Auto-generated catch block
            e.printStackTrace();
        } finally {
            if (fin != null) try {
                fin.close();
            } catch (IOException e) {
                Log.e("Errore nella chiusura del fileinput", e.getMessage());
            }
        }
        return fileContent;
    }

    public String getPathFoto(String name) {
        String path = "";
        File dir = new File(Environment.getExternalStorageDirectory().getPath() + "/sappandroidCLOPT/" + tipoScheda + "/" + protocollo + "/");
        File fl = new File(dir, name);
        if (fl.exists()) path = fl.getAbsolutePath();
        return path;
    }

    public void copiaModulo() throws Exception {
        File dir = new File(Environment.getExternalStorageDirectory().getPath() + "/sappandroidCLOPT/" + tipoScheda + "/" + protocollo + "/");
        File fl1 = new File(dir, "modulo.xml");
        File dir2 = new File(Environment.getExternalStorageDirectory().getPath() + "/SAppModulistica/" + tipoScheda + "/" + protocollo + "/");
        if (!dir2.exists()) dir2.mkdirs();
        File fl2 = new File(dir2, "modulo.xml");
        SAFile.copyfile(fl1, fl2);
    }

    public void copiaFoto(String nomeFile) throws Exception {
        File dir = new File(Environment.getExternalStorageDirectory().getPath() + "/sappandroidCLOPT/" + tipoScheda + "/" + protocollo + "/");
        File fl1 = new File(dir, nomeFile);
        File dir2 = new File(Environment.getExternalStorageDirectory().getPath() + "/SAppModulistica/" + tipoScheda + "/" + protocollo + "/");
        if (!dir2.exists()) dir2.mkdirs();
        File fl2 = new File(dir2, nomeFile);
        SAFile.copyfile(fl1, fl2);
    }

    public void moodificaStato(int stato) {
        DatabaseHelper db = new DatabaseHelper(context);
        try {
            db.updateModulo(tipoScheda, protocollo, stato);
        } catch (Exception e) {
            SALogger.log("Delete modulo", e.getMessage());
        } finally {
            db.close();
        }
    }
}