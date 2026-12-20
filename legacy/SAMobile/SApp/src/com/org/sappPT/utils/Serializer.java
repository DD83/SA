package com.org.sappPT.utils;

import java.io.ByteArrayInputStream;
import java.io.ByteArrayOutputStream;
import java.io.File;
import java.io.FileInputStream;
import java.io.FileOutputStream;
import java.io.IOException;
import java.io.ObjectInputStream;
import java.io.ObjectOutput;
import java.io.ObjectOutputStream;
import java.util.ArrayList;
import java.util.List;

import com.org.sappPT.db.DatabaseHelper;
import com.org.sappPT.entities.moduli.ModuloBase;

import android.content.Context;
import android.util.Log;

public class Serializer {

    public static void SerializeObject(Object obj, String filepath) {
        ObjectOutput out = null;
        ByteArrayOutputStream bos = null;
        try {
            out = new ObjectOutputStream(new FileOutputStream(filepath));
            out.writeObject(obj);
        } catch (IOException e) {
            Log.i("Errore in serializzazione", e.getMessage());
        } finally {
            try {
                if (out != null)
                    out.close();
                if (bos != null)
                    bos.close();
            } catch (IOException e) {
                Log.i("Errore in serializzazione", e.getMessage());
            }
        }
    }

    public static Object DeserializeObject(String filepath) {
        Object obj = null;
        ObjectInputStream in = null;
        try {
            File file = new File(filepath);
            in = new ObjectInputStream(new FileInputStream(file));
            obj = in.readObject();
        } catch (ClassNotFoundException e) {
            Log.i("Errore in serializzazione", e.getMessage());
        } catch (IOException e) {
            Log.i("Errore in serializzazione", e.getMessage());
        } catch (Exception e) {
            Log.i("Errore in serializzazione", e.getMessage());
        } finally {
            if (in != null) try {
                in.close();
            } catch (IOException e) {
                Log.i("Errore in serializzazione", e.getMessage());
            }
        }
        return obj;
    }

    public static void SerializeObject(ModuloBase obj, Context context) {
        ObjectOutput out = null;
        ByteArrayOutputStream bos = null;
        DatabaseHelper db = null;
        try {
            ByteArrayOutputStream baos = new ByteArrayOutputStream();
            ObjectOutputStream os = new ObjectOutputStream(baos);
            os.writeObject(obj);
            db = new DatabaseHelper(context);
            db.storeModulo(obj.getTipoModulo(), obj.getProtocollo(), baos.toByteArray());//
        } catch (IOException e) {
            Log.i("Errore in serializzazione", e.getMessage());
        } finally {
            try {
                if (out != null)
                    out.close();
                if (bos != null)
                    bos.close();
            } catch (IOException e) {
                Log.i("Errore in serializzazione", e.getMessage());
            }
            db.close();
        }
    }

    public static ModuloBase DeserializeObject(String tipo, String protocollo, Context context) {
        ModuloBase obj = null;
        ObjectInputStream in = null;
        try {
            DatabaseHelper db = new DatabaseHelper(context);
            in = new ObjectInputStream(new ByteArrayInputStream(db.getModulo(tipo, protocollo)));
            obj = (ModuloBase) in.readObject();
        } catch (ClassNotFoundException e) {
            Log.i("Errore in serializzazione", e.getMessage());
        } catch (IOException e) {
            Log.i("Errore in serializzazione", e.getMessage());
        } catch (Exception e) {
            Log.i("Errore in serializzazione", e.getMessage());
        } finally {
            if (in != null)
                try {
                    in.close();
                } catch (IOException e) {
                    Log.i("Errore in serializzazione", e.getMessage());
                }
        }
        return obj;
    }

    public static List<ModuloBase> DeserializeAllObject(String tipo, Context context) {
        ModuloBase obj = null;
        List<ModuloBase> moduli = new ArrayList<ModuloBase>();
        ObjectInputStream in = null;
        try {
            DatabaseHelper db = new DatabaseHelper(context);
            List<byte[]> dati = db.getAllModuli(tipo);
            for (int i = 0; i < dati.size(); i++) {
                in = new ObjectInputStream(new ByteArrayInputStream(dati.get(i)));
                obj = (ModuloBase) in.readObject();
                moduli.add(obj);
            }
        } catch (ClassNotFoundException e) {
            Log.i("Errore in serializzazione", e.getMessage());
        } catch (IOException e) {
            Log.i("Errore in serializzazione", e.getMessage());
        } catch (Exception e) {
            Log.i("Errore in serializzazione", e.getMessage());
        } finally {
            if (in != null)
                try {
                    in.close();
                } catch (IOException e) {
                    Log.i("Errore in serializzazione", e.getMessage());
                }
        }
        return moduli;
    }
}