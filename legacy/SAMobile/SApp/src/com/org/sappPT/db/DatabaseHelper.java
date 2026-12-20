package com.org.sappPT.db;

import android.content.ContentValues;
import android.content.Context;
import android.database.Cursor;
import android.database.sqlite.SQLiteDatabase;
import android.database.sqlite.SQLiteOpenHelper;
import android.util.Log;

import com.org.sappPT.entities.anagrafica.Assicurazione;
import com.org.sappPT.entities.anagrafica.Dinamica;
import com.org.sappPT.entities.anagrafica.GradoDanno;
import com.org.sappPT.entities.anagrafica.Marca;
import com.org.sappPT.entities.anagrafica.Modello;
import com.org.sappPT.entities.anagrafica.Operatore;
import com.org.sappPT.entities.anagrafica.Segnaletica;
import com.org.sappPT.entities.anagrafica.Task;
import com.org.sappPT.entities.anagrafica.TipoVeicolo;
import com.org.sappPT.entities.anagrafica.Veicolo;
import com.org.sappPT.utils.SALogger;

import java.text.MessageFormat;
import java.text.ParseException;
import java.text.SimpleDateFormat;
import java.util.ArrayList;
import java.util.Calendar;
import java.util.List;

public class DatabaseHelper extends SQLiteOpenHelper {
    private static final String DATABASE_NAME = "SAPPCLO.db";

    private static final int SCHEMA_VERSION = 1;
    Context context;

    public DatabaseHelper(Context context) {
        super(context, DATABASE_NAME, null, SCHEMA_VERSION);
        this.context = context;
    }

    @Override
    public void onCreate(SQLiteDatabase db) {
        String sql = "CREATE TABLE {0} ({1} INTEGER PRIMARY KEY, {2} TEXT NOT NULL);";
        db.execSQL(MessageFormat.format(sql, MarcaTable.TABLE_NAME, MarcaTable._ID, MarcaTable.MARCA));
        db.execSQL(MessageFormat.format(sql, AssicurazioneTable.TABLE_NAME, AssicurazioneTable._ID, AssicurazioneTable.ASSICURAZIONE));
        db.execSQL(MessageFormat.format(sql, GradoDannoTable.TABLE_NAME, GradoDannoTable._ID, GradoDannoTable.GRADODANNO));
        db.execSQL(MessageFormat.format(sql, SegnaleticaTable.TABLE_NAME, SegnaleticaTable._ID, SegnaleticaTable.SEGNALETICA));
        db.execSQL(MessageFormat.format(sql, DinamicaTable.TABLE_NAME, DinamicaTable._ID, DinamicaTable.DINAMICA));

        sql = "CREATE TABLE {0} ({1} INTEGER PRIMARY KEY, {2} TEXT NOT NULL, {3} BOOLEAN NOT NULL);";
        db.execSQL(MessageFormat.format(sql, ConfigurazioneTable.TABLE_NAME, ConfigurazioneTable._ID, ConfigurazioneTable.CONFIGURAZIONE, ConfigurazioneTable.STATO));

        sql = "CREATE TABLE {0} ({1} INTEGER PRIMARY KEY, {2} INTEGER NOT NULL, {3} TEXT NOT NULL);";
        db.execSQL(MessageFormat.format(sql, ModelloTable.TABLE_NAME, ModelloTable._ID, ModelloTable.IDMARCA, ModelloTable.MODELLO));

        sql = "CREATE TABLE {0} ({1} INTEGER PRIMARY KEY, {2} TEXT NOT NULL, {3} TEXT NOT NULL);";
        db.execSQL(MessageFormat.format(sql, TipoVeicoloTable.TABLE_NAME, TipoVeicoloTable._ID, TipoVeicoloTable.CODICE, TipoVeicoloTable.TIPOVEICOLO));

        sql = "CREATE TABLE {0} ({1} INTEGER PRIMARY KEY, {2} TEXT NOT NULL, {3} TEXT NOT NULL);";
        db.execSQL(MessageFormat.format(sql, VeicoloTable.TABLE_NAME, VeicoloTable._ID, VeicoloTable.MARCA, VeicoloTable.TARGA));

        sql = "CREATE TABLE {0} ({1} INTEGER PRIMARY KEY AUTOINCREMENT, {2} INTEGER NOT NULL, {3} TEXT NOT NULL);";
        db.execSQL(MessageFormat.format(sql, OperatoreTable.TABLE_NAME, OperatoreTable._ID, OperatoreTable.IDUTENTE, OperatoreTable.NOMEOPERATORE));

        sql = "CREATE TABLE {0} ({1} INTEGER PRIMARY KEY AUTOINCREMENT," +
                " {2} INTEGER NOT NULL, {3} TEXT NOT NULL, {4} DATETIME NOT NULL, {5} DATETIME NULL, {6} TEXT NULL, {7} TEXT NULL, {8} INT NULL, {9} TEXT NULL);";
        db.execSQL(MessageFormat.format(sql, TaskTable.TABLE_NAME, TaskTable._ID, TaskTable.IDTIPOTASK, TaskTable.DESCRIZIONE, TaskTable.DATAINSERIMENTO, TaskTable.DATAFINE, TaskTable.PROTOCOLLO, TaskTable.ERRORE, TaskTable.PAUSA, TaskTable.JSON));

        sql = "CREATE TABLE {0} ({1} INTEGER PRIMARY KEY AUTOINCREMENT, {2} TEXT NOT NULL, {3} TEXT NOT NULL , {4} BLOB NOT NULL , {5} INTEGER NOT NULL);";
        db.execSQL(MessageFormat.format(sql, ModuloBLOBTable.TABLE_NAME, ModuloBLOBTable._ID, ModuloBLOBTable.TIPOMODULO, ModuloBLOBTable.PROTOCOLLO, ModuloBLOBTable.MODULO, ModuloBLOBTable.STATOINVIO));

//		sql = "CREATE TABLE {0} ({1} INTEGER PRIMARY KEY AUTOINCREMENT, {2} DATETIME NOT NULL, {3} TEXT NOT NULL, {4} BOOLEAN NOT NULL, {5} BOOLEAN NOT NULL, {6} BOOLEAN NOT NULL, {7} BLOB NOT NULL, {8} BLOB NOT NULL, {9} TEXT NOT NULL);";
//		db.execSQL(MessageFormat.format(sql, ModuloCAITable.TABLE_NAME, ModuloCAITable._ID, ModuloCAITable.P1, ModuloCAITable.P2, ModuloCAITable.P3, ModuloCAITable.P4_1, ModuloCAITable.P4_2, ModuloCAITable.A, ModuloCAITable.B, ModuloCAITable.P13));
//
//		sql = "CREATE TABLE {0} ({1} INTEGER PRIMARY KEY AUTOINCREMENT," + 
//				" {2} TEXT NOT NULL, {3} TEXT NOT NULL, {4} TEXT NOT NULL, {5} TEXT NOT NULL, {6} TEXT NOT NULL, {7} TEXT NOT NULL, {8} TEXT NOT NULL, {9} TEXT NOT NULL,"+
//				" {10} TEXT NOT NULL, {11} TEXT NOT NULL, {12} TEXT NOT NULL, {13} TEXT NOT NULL, {14} TEXT NOT NULL, {15} TEXT NOT NULL, {16} TEXT NOT NULL, {17} TEXT NOT NULL,"+
//				" {18} TEXT NOT NULL, {19} TEXT NOT NULL, {20} TEXT NOT NULL, {21} TEXT NOT NULL, {22} TEXT NOT NULL, {23} TEXT NOT NULL, {24} TEXT NOT NULL, {25} BOOLEAN NOT NULL,"+
//				" {26} TEXT NOT NULL, {27} TEXT NOT NULL, {28} TEXT NOT NULL, {29} TEXT NOT NULL, {30} TEXT NOT NULL, {31} TEXT NOT NULL, {32} TEXT NOT NULL, {33} TEXT NOT NULL,"+
//				" {34} TEXT NOT NULL, {35} TEXT NOT NULL, {36} TEXT NOT NULL, {37} TEXT NOT NULL, {38} BLOB NOT NULL, {39} TEXT NOT NULL, {40} TEXT NOT NULL);";
//		db.execSQL(MessageFormat.format(sql, VeicoloCAITable.TABLE_NAME, VeicoloCAITable._ID, VeicoloCAITable.P5, VeicoloCAITable.P6_1,VeicoloCAITable.P6_2 ,VeicoloCAITable.P6_3 ,VeicoloCAITable.P6_4,VeicoloCAITable.P6_5,
//										VeicoloCAITable.P6_6,VeicoloCAITable.P6_7,VeicoloCAITable.P7_1,VeicoloCAITable.P7_2,VeicoloCAITable.P7_3,VeicoloCAITable.P7_4,VeicoloCAITable.P7_5,VeicoloCAITable.P8_1,
//										VeicoloCAITable.P8_2,VeicoloCAITable.P8_3,VeicoloCAITable.P8_4_1,VeicoloCAITable.P8_4_2,VeicoloCAITable.P8_5,VeicoloCAITable.P8_6,VeicoloCAITable.P8_7,VeicoloCAITable.P8_8,
//										VeicoloCAITable.P8_9,VeicoloCAITable.P8_10,VeicoloCAITable.P9_1,VeicoloCAITable.P9_2, VeicoloCAITable.P9_3,VeicoloCAITable.P9_4,VeicoloCAITable.P9_5,VeicoloCAITable.P9_6,
//										VeicoloCAITable.P9_7,VeicoloCAITable.P9_8,VeicoloCAITable.P9_10,VeicoloCAITable.P9_11, VeicoloCAITable.P10, VeicoloCAITable.P11,VeicoloCAITable.P12,
//										VeicoloCAITable.P14,VeicoloCAITable.P15));
//		
//		sql = "CREATE TABLE {0} ({1} INTEGER PRIMARY KEY AUTOINCREMENT, {2} TEXT NOT NULL, {3} TEXT NOT NULL, {4} BLOB NOT NULL);";
//		db.execSQL(MessageFormat.format(sql, DataCAITable.TABLE_NAME, DataCAITable._ID, DataCAITable.U, DataCAITable.CTL, DataCAITable.CID));

    }

    public void insertFirstConfig()
    {
        String sql1;
        SQLiteDatabase db1 = this.getWritableDatabase();
        sql1 = "CREATE TABLE IF NOT EXISTS {0} ({1} INTEGER PRIMARY KEY, {2} TEXT NOT NULL, {3} BOOLEAN NOT NULL);";
        db1.execSQL(MessageFormat.format(sql1, ConfigurazioneTable.TABLE_NAME, ConfigurazioneTable._ID, ConfigurazioneTable.CONFIGURAZIONE, ConfigurazioneTable.STATO));

        SQLiteDatabase db = this.getWritableDatabase();
        db.beginTransaction();
        try {
            ContentValues values = new ContentValues();
            values.put(ConfigurazioneTable.CONFIGURAZIONE, "PHOTO");
            values.put(ConfigurazioneTable.STATO, false);
            db.insert(ConfigurazioneTable.TABLE_NAME, null, values);
            db.setTransactionSuccessful();
        } catch (Exception ex) {
            SALogger.log("Errore Inser Config ", ex.getMessage());
        } finally {
            db.endTransaction();
            db.close();
        }
    }

    public boolean getConfDataOraPhoto()
    {
        boolean stato = false;
        // Select All Query
        String sql1;
        SQLiteDatabase db1 = this.getWritableDatabase();
        sql1 = "CREATE TABLE IF NOT EXISTS {0} ({1} INTEGER PRIMARY KEY, {2} TEXT NOT NULL, {3} BOOLEAN NOT NULL);";
        db1.execSQL(MessageFormat.format(sql1, ConfigurazioneTable.TABLE_NAME, ConfigurazioneTable._ID, ConfigurazioneTable.CONFIGURAZIONE, ConfigurazioneTable.STATO));

        String selectQuery = "SELECT * FROM " + ConfigurazioneTable.TABLE_NAME;
        selectQuery += " WHERE " + ConfigurazioneTable.CONFIGURAZIONE + " = 'PHOTO'";
        SQLiteDatabase db = this.getWritableDatabase();
        Cursor cursor = null;
        try {
            cursor = db.rawQuery(selectQuery, null);
            // looping through all rows and adding to list

            if (cursor.getCount()==0)
            {
                insertFirstConfig();
                stato= Boolean.parseBoolean("false");
            }
            if (cursor.moveToFirst()) {
                do {
                    if (cursor.getInt(2)==1)
                    {
                        stato= Boolean.parseBoolean("true");
                    }
                    else
                    {
                        stato= Boolean.parseBoolean("false");
                    }
                } while (cursor.moveToNext());
            }
        } catch (Exception e) {
            SALogger.log("Errore GET config", e.getMessage());
        } finally {
            cursor.close();
            db.close();
        }
        // return Config
        return stato;
    }

    public boolean setConfDataOraPhoto(boolean stato)
    {
        String sql1;
        SQLiteDatabase db1 = this.getWritableDatabase();
        sql1 = "CREATE TABLE IF NOT EXISTS {0} ({1} INTEGER PRIMARY KEY, {2} TEXT NOT NULL, {3} BOOLEAN NOT NULL);";
        db1.execSQL(MessageFormat.format(sql1, ConfigurazioneTable.TABLE_NAME, ConfigurazioneTable._ID, ConfigurazioneTable.CONFIGURAZIONE, ConfigurazioneTable.STATO));

        SQLiteDatabase db = this.getWritableDatabase();
        ContentValues values = new ContentValues();
        values.put(ConfigurazioneTable.STATO, stato);

        try {
                db.update(ConfigurazioneTable.TABLE_NAME,values, ConfigurazioneTable.CONFIGURAZIONE + "='PHOTO'", null);
        } catch (Exception e) {
            SALogger.log("Errore SET config", e.getMessage());
        } finally {
            db.close();
        }
        // return Config
        return stato;
    }
    @Override
    public void onUpgrade(SQLiteDatabase arg0, int arg1, int arg2) {
    }

    public void addCaiID(int CaiID) {
        SQLiteDatabase db = this.getWritableDatabase();
        ContentValues values = new ContentValues();
        values.put(ModuloCAITable._ID, CaiID);
        db.insert(ModuloCAITable.TABLE_NAME, null, values);
        db.close();
    }

    public void addMarca(Marca marca) {
        SQLiteDatabase db = this.getWritableDatabase();
        ContentValues values = new ContentValues();
        values.put(MarcaTable.MARCA, marca.getDescrizione());
        values.put(MarcaTable._ID, marca.getIdMarca());
        db.insert(MarcaTable.TABLE_NAME, null, values);
        db.close();
    }

    public void addModello(Modello modello) {
        SQLiteDatabase db = this.getWritableDatabase();
        db.beginTransaction();
        ContentValues values = new ContentValues();
        values.put(ModelloTable.MODELLO, modello.getDescrizione());
        values.put(ModelloTable._ID, modello.getIdModello());
        values.put(ModelloTable.IDMARCA, modello.getIdMarca());
        db.insert(ModelloTable.TABLE_NAME, null, values);
        db.setTransactionSuccessful();
        db.endTransaction();
        db.close();
    }

    public void addAssicurazione(Assicurazione assicurazione) {
        SQLiteDatabase db = this.getWritableDatabase();
        ContentValues values = new ContentValues();
        values.put(AssicurazioneTable.ASSICURAZIONE, assicurazione.getDescrizione());
        values.put(AssicurazioneTable._ID, assicurazione.getIdAssicurazione());
        db.insert(AssicurazioneTable.TABLE_NAME, null, values);
        db.close();
    }

    public void addTipoVeicolo(TipoVeicolo tipoveicolo) {
        SQLiteDatabase db = this.getWritableDatabase();
        ContentValues values = new ContentValues();
        values.put(TipoVeicoloTable.CODICE, tipoveicolo.getCodice());
        values.put(TipoVeicoloTable.TIPOVEICOLO, tipoveicolo.getDescrizione());
        values.put(TipoVeicoloTable._ID, tipoveicolo.getIdTipoVeicolo());
        db.insert(TipoVeicoloTable.TABLE_NAME, null, values);
        db.close();
    }

    public void addGradoDanno(GradoDanno gradodanno) {
        SQLiteDatabase db = this.getWritableDatabase();
        ContentValues values = new ContentValues();
        values.put(GradoDannoTable.GRADODANNO, gradodanno.getDescrizione());
        values.put(GradoDannoTable._ID, gradodanno.getIdGradoDanno());
        db.insert(GradoDannoTable.TABLE_NAME, null, values);
        db.close();
    }

    public Operatore addOperatore(Operatore operatore) {
        SQLiteDatabase db = this.getWritableDatabase();
        ContentValues values = new ContentValues();
        values.put(OperatoreTable.NOMEOPERATORE, operatore.getNomeOperatore());
        values.put(OperatoreTable.IDUTENTE, operatore.getIdUtente());
        operatore.setIdOperatore((int) db.insert(OperatoreTable.TABLE_NAME, null, values));
        db.close();
        return operatore;
    }

    public void addListaVeicoli(List<Veicolo> lista) {
        SQLiteDatabase db = this.getWritableDatabase();
        db.beginTransaction();
        try {
            for (int i = 0; i < lista.size(); i++) {
                ContentValues values = new ContentValues();
                values.put(VeicoloTable.TARGA, lista.get(i).getTarga());
                values.put(VeicoloTable.MARCA, lista.get(i).getMarca());
                values.put(VeicoloTable._ID, lista.get(i).getID());
                db.insert(VeicoloTable.TABLE_NAME, null, values);
            }
            db.setTransactionSuccessful();
        } catch (Exception ex) {
            SALogger.log("Errore nell'inserimento dell'anagrafica veicoli fornitore", ex.getMessage());
        } finally {
            db.endTransaction();
            db.close();
        }
    }

    public void addListaGradiDanno(List<GradoDanno> lista) {
        SQLiteDatabase db = this.getWritableDatabase();
        db.beginTransaction();
        try {
            for (int i = 0; i < lista.size(); i++) {
                ContentValues values = new ContentValues();
                values.put(GradoDannoTable.GRADODANNO, lista.get(i).getDescrizione());
                values.put(GradoDannoTable._ID, lista.get(i).getIdGradoDanno());
                db.insert(GradoDannoTable.TABLE_NAME, null, values);
            }
            db.setTransactionSuccessful();
        } catch (Exception ex) {
            SALogger.log("Errore nell'inserimento dell'anagrafica gradidanno", ex.getMessage());
        } finally {
            db.endTransaction();
            db.close();
        }
    }

    public void addListaSegnaletica(List<Segnaletica> lista) {
        SQLiteDatabase db = this.getWritableDatabase();
        db.beginTransaction();
        try {
            for (int i = 0; i < lista.size(); i++) {
                ContentValues values = new ContentValues();
                values.put(SegnaleticaTable.SEGNALETICA, lista.get(i).getDescrizione());
                values.put(SegnaleticaTable._ID, lista.get(i).getIDSegnaletica());
                db.insert(SegnaleticaTable.TABLE_NAME, null, values);
            }
            db.setTransactionSuccessful();
        } catch (Exception ex) {
            SALogger.log("Errore nell'inserimento dell'anagrafica Segnaletica", ex.getMessage());
        } finally {
            db.endTransaction();
            db.close();
        }
    }

    public void addListaDinamica(List<Dinamica> lista) {
        SQLiteDatabase db = this.getWritableDatabase();
        db.beginTransaction();
        try {
            for (int i = 0; i < lista.size(); i++) {
                ContentValues values = new ContentValues();
                values.put(DinamicaTable.DINAMICA, lista.get(i).getDescrizione());
                values.put(DinamicaTable._ID, lista.get(i).getIDDinamica());
                db.insert(DinamicaTable.TABLE_NAME, null, values);
            }
            db.setTransactionSuccessful();
        } catch (Exception ex) {
            SALogger.log("Errore nell'inserimento dell'anagrafica Dinamica", ex.getMessage());
        } finally {
            db.endTransaction();
            db.close();
        }
    }

    public void addListaMarche(List<Marca> lista) {
        SQLiteDatabase db = this.getWritableDatabase();
        db.beginTransaction();
        try {
            for (int i = 0; i < lista.size(); i++) {
                ContentValues values = new ContentValues();
                values.put(MarcaTable.MARCA, lista.get(i).getDescrizione());
                values.put(MarcaTable._ID, lista.get(i).getIdMarca());
                db.insert(MarcaTable.TABLE_NAME, null, values);
            }
            db.setTransactionSuccessful();
        } catch (Exception ex) {
            SALogger.log("Errore nell'inserimento dell'anagrafica ", ex.getMessage());
        } finally {
            db.endTransaction();
            db.close();
        }
    }

    public void addListaModelli(List<Modello> lista) {
        SQLiteDatabase db = this.getWritableDatabase();
        db.beginTransaction();
        try {
            for (int i = 0; i < lista.size(); i++) {
                ContentValues values = new ContentValues();
                values.put(ModelloTable.MODELLO, lista.get(i).getDescrizione());
                values.put(ModelloTable._ID, lista.get(i).getIdModello());
                values.put(ModelloTable.IDMARCA, lista.get(i).getIdMarca());
                db.insert(ModelloTable.TABLE_NAME, null, values);
            }
            db.setTransactionSuccessful();
        } catch (Exception ex) {
            SALogger.log("Errore nell'inserimento dell'anagrafica ", ex.getMessage());
        } finally {
            db.endTransaction();
            db.close();
        }
    }

    public void addListaTipiVeicoli(List<TipoVeicolo> lista) {
        SQLiteDatabase db = this.getWritableDatabase();
        db.beginTransaction();
        try {
            for (int i = 0; i < lista.size(); i++) {
                ContentValues values = new ContentValues();
                values.put(TipoVeicoloTable.CODICE, lista.get(i).getCodice());
                values.put(TipoVeicoloTable.TIPOVEICOLO, lista.get(i).getDescrizione());
                values.put(TipoVeicoloTable._ID, lista.get(i).getIdTipoVeicolo());
                db.insert(TipoVeicoloTable.TABLE_NAME, null, values);
            }
            db.setTransactionSuccessful();
        } catch (Exception ex) {
            SALogger.log("Errore nell'inserimento dell'anagrafica ", ex.getMessage());
        } finally {
            db.endTransaction();
            db.close();
        }
    }

    public void addListaAssicurazioni(List<Assicurazione> lista) {
        SQLiteDatabase db = this.getWritableDatabase();
        db.beginTransaction();
        try {
            for (int i = 0; i < lista.size(); i++) {
                ContentValues values = new ContentValues();
                values.put(AssicurazioneTable.ASSICURAZIONE, lista.get(i).getDescrizione());
                values.put(AssicurazioneTable._ID, lista.get(i).getIdAssicurazione());
                db.insert(AssicurazioneTable.TABLE_NAME, null, values);
            }
            db.setTransactionSuccessful();
        } catch (Exception ex) {
            SALogger.log("Errore nell'inserimento dell'anagrafica ", ex.getMessage());
        } finally {
            db.endTransaction();
            db.close();
        }
    }

    public List<Veicolo> getAllVeicolo() {
        List<Veicolo> list = new ArrayList<Veicolo>();
        // Select All Query
        String selectQuery = "SELECT  * FROM " + VeicoloTable.TABLE_NAME;
        selectQuery += " ORDER BY " + VeicoloTable.TARGA;
        SQLiteDatabase db = this.getWritableDatabase();
        Cursor cursor = db.rawQuery(selectQuery, null);
        try {
            // looping through all rows and adding to list
            if (cursor.moveToFirst()) {
                do {
                    Veicolo obj = new Veicolo();
                    obj.setID(Integer.parseInt(cursor.getString(0)));
                    obj.setMarca(cursor.getString(1));
                    obj.setTarga(cursor.getString(2));
                    list.add(obj);
                } while (cursor.moveToNext());
            }
        } catch (Exception e) {
            SALogger.log("Errore nella lista", e.getMessage());
        } finally {
            cursor.close();
            db.close();
        }

        // return contact list
        return list;
    }

    public List<Modello> getAllModelli(Integer idMarca) {
        List<Modello> list = new ArrayList<Modello>();
        // Select All Query
        String selectQuery = "SELECT  * FROM " + ModelloTable.TABLE_NAME;
        if (idMarca != null)
            selectQuery += " WHERE " + ModelloTable.IDMARCA + "=" + idMarca.toString();
        selectQuery += " ORDER BY " + ModelloTable.MODELLO;

        SQLiteDatabase db = this.getWritableDatabase();
        Cursor cursor = db.rawQuery(selectQuery, null);
        try {
            // looping through all rows and adding to list
            if (cursor.moveToFirst()) {
                do {
                    Modello modello = new Modello();
                    modello.setIdModello(Integer.parseInt(cursor.getString(0)));
                    modello.setIdMarca(Integer.parseInt(cursor.getString(1)));
                    modello.setDescrizione(cursor.getString(2));
                    list.add(modello);
                } while (cursor.moveToNext());
            }
        } catch (Exception e) {
            SALogger.log("Errore nella lista", e.getMessage());
        } finally {
            cursor.close();
            db.close();
        }
        // return contact list
        return list;
    }

    public List<Marca> getAllMarche() {
        List<Marca> list = new ArrayList<Marca>();
        // Select All Query
        String selectQuery = "SELECT  * FROM " + MarcaTable.TABLE_NAME +
                " ORDER BY " + MarcaTable.MARCA;

        SQLiteDatabase db = this.getWritableDatabase();
        Cursor cursor = db.rawQuery(selectQuery, null);
        try {
            // looping through all rows and adding to list
            if (cursor.moveToFirst()) {
                do {
                    Marca obj = new Marca();
                    obj.setIdMarca(Integer.parseInt(cursor.getString(0)));
                    obj.setDescrizione(cursor.getString(1));
                    list.add(obj);
                } while (cursor.moveToNext());
            }
        } catch (Exception e) {
            SALogger.log("Errore nella lista", e.getMessage());
        } finally {
            cursor.close();
            db.close();
        }

        // return contact list
        return list;
    }

    public List<TipoVeicolo> getAllTipiVeicoli() {
        List<TipoVeicolo> list = new ArrayList<TipoVeicolo>();
        // Select All Query
        String selectQuery = "SELECT  * FROM " + TipoVeicoloTable.TABLE_NAME +
                " WHERE " + TipoVeicoloTable.TEXT + "<> 'Ciclomotore'";

        SQLiteDatabase db = this.getWritableDatabase();
        Cursor cursor = db.rawQuery(selectQuery, null);
        try {
            // looping through all rows and adding to list
            if (cursor.moveToFirst()) {
                do {
                    TipoVeicolo obj = new TipoVeicolo();
                    obj.setIdTipoVeicolo(Integer.parseInt(cursor.getString(0)));
                    obj.setCodice(cursor.getString(1));
                    obj.setDescrizione(cursor.getString(2));
                    list.add(obj);
                } while (cursor.moveToNext());
            }
        } catch (Exception e) {
            SALogger.log("Errore nella lista", e.getMessage());
        } finally {
            cursor.close();
            db.close();
        }
        // return contact list
        return list;
    }

    public String getCodiceByTipiVeicoliID(int IDTipoVeicolo) {
        SQLiteDatabase db = this.getWritableDatabase();

        String result = "";
        String selectQuery = "SELECT Codice FROM " + TipoVeicoloTable.TABLE_NAME +
                " WHERE " + TipoVeicoloTable._ID + " = " + IDTipoVeicolo;

        Cursor cursor = db.rawQuery(selectQuery, null);
        try {
            // looping through all rows and adding to list
            if (cursor.moveToFirst()) {
                do {
                    result = cursor.getString(0);
                } while (cursor.moveToNext());
            }
        } catch (Exception e) {
            SALogger.log("Errore Codice By ID", e.getMessage());
        } finally {
            cursor.close();
            db.close();
        }
        return result;
    }

    public List<GradoDanno> getAllGradiDanno() {
        List<GradoDanno> list = new ArrayList<GradoDanno>();
        // Select All Query
        String selectQuery = "SELECT  * FROM " + GradoDannoTable.TABLE_NAME;

        SQLiteDatabase db = this.getWritableDatabase();
        Cursor cursor = db.rawQuery(selectQuery, null);
        try {
            // looping through all rows and adding to list
            if (cursor.moveToFirst()) {
                do {
                    GradoDanno obj = new GradoDanno();
                    obj.setIdGradoDanno(Integer.parseInt(cursor.getString(0)));
                    obj.setDescrizione(cursor.getString(1));
                    list.add(obj);
                } while (cursor.moveToNext());
            }
        } catch (Exception e) {
            SALogger.log("Errore nella lista", e.getMessage());
        } finally {
            cursor.close();
            db.close();
        }
        // return contact list
        return list;
    }

    public List<Segnaletica> getAllSegnaletica() {
        List<Segnaletica> list = new ArrayList<Segnaletica>();
        // Select All Query
        String selectQuery = "SELECT  * FROM " + SegnaleticaTable.TABLE_NAME;

        SQLiteDatabase db = this.getWritableDatabase();
        Cursor cursor = db.rawQuery(selectQuery, null);
        try {
            // looping through all rows and adding to list
            if (cursor.moveToFirst()) {
                do {
                    Segnaletica obj = new Segnaletica();
                    obj.setIDSegnaletica(Integer.parseInt(cursor.getString(0)));
                    obj.setDescrizione(cursor.getString(1));
                    list.add(obj);
                } while (cursor.moveToNext());
            }
        } catch (Exception e) {
            SALogger.log("Errore nella lista", e.getMessage());
        } finally {
            cursor.close();
            db.close();
        }
        // return contact list
        return list;
    }

    public List<Dinamica> getAllDimanica() {
        List<Dinamica> list = new ArrayList<Dinamica>();
        // Select All Query
        String selectQuery = "SELECT  * FROM " + DinamicaTable.TABLE_NAME;

        SQLiteDatabase db = this.getWritableDatabase();
        Cursor cursor = db.rawQuery(selectQuery, null);
        try {
            // looping through all rows and adding to list
            if (cursor.moveToFirst()) {
                do {
                    Dinamica obj = new Dinamica();
                    obj.setIDDinamica(Integer.parseInt(cursor.getString(0)));
                    obj.setDescrizione(cursor.getString(1));
                    list.add(obj);
                } while (cursor.moveToNext());
            }
        } catch (Exception e) {
            SALogger.log("Errore nella lista", e.getMessage());
        } finally {
            cursor.close();
            db.close();
        }
        // return contact list
        return list;
    }

    public List<Assicurazione> getAllAssicurazioni() {
        List<Assicurazione> list = new ArrayList<Assicurazione>();
        // Select All Query
        String selectQuery = "SELECT  * FROM " + AssicurazioneTable.TABLE_NAME +
                " ORDER BY " + AssicurazioneTable.ASSICURAZIONE;

        SQLiteDatabase db = this.getWritableDatabase();
        Cursor cursor = db.rawQuery(selectQuery, null);
        try {
            // looping through all rows and adding to list
            if (cursor.moveToFirst()) {
                do {
                    Assicurazione obj = new Assicurazione();
                    obj.setIdAssicurazione(Integer.parseInt(cursor.getString(0)));
                    obj.setDescrizione(cursor.getString(1));
                    list.add(obj);
                } while (cursor.moveToNext());
            }
        } catch (Exception e) {
            SALogger.log("Errore nella lista", e.getMessage());
        } finally {
            cursor.close();
            db.close();
        }
        // return contact list
        return list;
    }

    public List<Operatore> getAllOperatori(Integer idutente) {
        List<Operatore> list = new ArrayList<Operatore>();
        // Select All Query
        String selectQuery = "SELECT  * FROM " + OperatoreTable.TABLE_NAME +
                " WHERE " + OperatoreTable.IDUTENTE + "=" + idutente +
                " ORDER BY " + OperatoreTable.NOMEOPERATORE;

        SQLiteDatabase db = this.getWritableDatabase();
        Cursor cursor = db.rawQuery(selectQuery, null);
        try {
            // looping through all rows and adding to list
            if (cursor.moveToFirst()) {
                do {
                    Operatore obj = new Operatore();
                    obj.setIdOperatore(Integer.parseInt(cursor.getString(0)));
                    obj.setNomeOperatore(cursor.getString(2));
                    obj.setIdUtente(Integer.parseInt(cursor.getString(1)));
                    list.add(obj);
                } while (cursor.moveToNext());
            }
        } catch (Exception e) {
            SALogger.log("Errore nella lista", e.getMessage());
        } finally {
            cursor.close();
            db.close();
        }
        // return contact list
        return list;
    }

    public void deleteAllAnagrafica() {
        SQLiteDatabase db = this.getWritableDatabase();
        db.delete(AssicurazioneTable.TABLE_NAME, null, null);
        db.delete(ModelloTable.TABLE_NAME, null, null);
        db.delete(MarcaTable.TABLE_NAME, null, null);
        db.delete(TipoVeicoloTable.TABLE_NAME, null, null);
        db.delete(GradoDannoTable.TABLE_NAME, null, null);
        db.delete(VeicoloTable.TABLE_NAME, null, null);
        db.close();
    }

    public void addTask(Task task) {
        deleteOldTask();
        SQLiteDatabase db = this.getWritableDatabase();
        ContentValues values = new ContentValues();
        values.put(TaskTable.DESCRIZIONE, task.getDescrizione());
        values.put(TaskTable._ID, task.getIdTask());
        values.put(TaskTable.IDTIPOTASK, task.getIdTipoTask());
        values.put(TaskTable.DATAINSERIMENTO, task.getDataInserimento().getTime());
        values.put(TaskTable.DATAFINE, task.getDataFine().getTime());
        values.put(TaskTable.PROTOCOLLO, task.getProtocollo());
        values.put(TaskTable.JSON, task.getJSON());
        db.insert(TaskTable.TABLE_NAME, null, values);
        db.close();
    }

    public void addListaTask(List<Task> lista) {
        deleteOldTask();
        SQLiteDatabase db = this.getWritableDatabase();
        db.beginTransaction();
        try {
            for (int i = 0; i < lista.size(); i++) {
                SimpleDateFormat sdf = new SimpleDateFormat("yyyy-MM-dd HH:mm:ss");
                ContentValues values = new ContentValues();
                values.put(TaskTable.DESCRIZIONE, lista.get(i).getDescrizione());
                values.put(TaskTable.DATAINSERIMENTO, sdf.format(lista.get(i).getDataInserimento()));
                if (lista.get(i).getDataFine() != null)
                    values.put(TaskTable.DATAFINE, sdf.format(lista.get(i).getDataFine()));
                values.put(TaskTable.PROTOCOLLO, lista.get(i).getProtocollo());
                values.put(TaskTable.IDTIPOTASK, lista.get(i).getIdTipoTask());
                values.put(TaskTable.JSON, lista.get(i).getJSON());
                db.insert(TaskTable.TABLE_NAME, null, values);
            }
            db.setTransactionSuccessful();
        } catch (Exception ex) {
            SALogger.log("Errore nell'inserimento dell'anagrafica ", ex.getMessage());
        } finally {
            db.endTransaction();
            db.close();
        }
    }

    public List<Task> getAllTask() {
        List<Task> tasktList = new ArrayList<Task>();
        // Select All Query
        SimpleDateFormat sdf = new SimpleDateFormat("yyyy-MM-dd");
        Calendar c1 = Calendar.getInstance();
        c1.add(Calendar.DATE, -3);
        String selectQuery = "SELECT  * FROM " + TaskTable.TABLE_NAME +
                " WHERE " + TaskTable.DATAFINE + " is null OR " + TaskTable.DATAFINE + "=''" +
                " OR " + TaskTable.DATAFINE + " > date('" + sdf.format(c1.getTime()) + " 00:00:00')" +
                " ORDER BY " + TaskTable.DATAINSERIMENTO;

        SQLiteDatabase db = this.getWritableDatabase();

        Cursor cursor = db.rawQuery(selectQuery, null);
        sdf = new SimpleDateFormat("yyyy-MM-dd HH:mm:ss");
        // looping through all rows and adding to list
        try {
            if (cursor.moveToFirst()) {
                do {
                    Task task = new Task();
                    task.setIdTask(Integer.parseInt(cursor.getString(cursor.getColumnIndexOrThrow(TaskTable._ID))));
                    task.setIdTipoTask(Integer.parseInt(cursor.getString(cursor.getColumnIndexOrThrow(TaskTable.IDTIPOTASK))));
                    task.setDescrizione(cursor.getString(cursor.getColumnIndexOrThrow(TaskTable.DESCRIZIONE)));
                    task.setErrore(cursor.getString(cursor.getColumnIndexOrThrow(TaskTable.ERRORE)));
                    task.setJSON(cursor.getString(cursor.getColumnIndexOrThrow(TaskTable.JSON)));
                    //task.setDataInserimento(sdf.parse(cursor.getString(cursor.getColumnIndexOrThrow(TaskTable.DATAINSERIMENTO));
                    try {
                        task.setDataInserimento(sdf.parse(cursor.getString(cursor.getColumnIndexOrThrow(TaskTable.DATAINSERIMENTO))));
                        String fine = cursor.getString(cursor.getColumnIndexOrThrow(TaskTable.DATAFINE));
                        if (fine != null && !fine.equalsIgnoreCase(""))
                            task.setDataFine(sdf.parse(fine));
                    } catch (IllegalArgumentException e) {
                        // TODO Auto-generated catch block
                        e.printStackTrace();
                    } catch (ParseException e) {
                        // TODO Auto-generated catch block
                        e.printStackTrace();
                    }
                    //task.setDataFine(new Date(cursor.getLong(cursor.getColumnIndexOrThrow(TaskTable.DATAFINE))));
                    task.setProtocollo(cursor.getString(cursor.getColumnIndexOrThrow(TaskTable.PROTOCOLLO)));
                    tasktList.add(task);
                } while (cursor.moveToNext());
            }
        } catch (Exception e) {
            Log.e("Errore nel get degli invii", e.getMessage());
        } finally {
            cursor.close();
            db.close();
        }
        // return contact list
        return tasktList;
    }

    public Task getFirstActivedTask() {
        Task task = null;
        // Select All Query
        SimpleDateFormat sdf = new SimpleDateFormat("yyyy-MM-dd HH:mm:ss");
        String selectQuery = "SELECT  * FROM " + TaskTable.TABLE_NAME +
                " WHERE " + TaskTable.DATAFINE + " is null" +
                " AND (( " + TaskTable.IDTIPOTASK + "<>" + Task.INVIOARRIVOSVERSAMENTO +
                " AND " + TaskTable.IDTIPOTASK + "<>" + Task.INVIOARRIVOTRASPARENZA +
                " AND " + TaskTable.IDTIPOTASK + "<>" + Task.INVIOTERMINESVERSAMENTO + " )" +
                " OR (( " + TaskTable.IDTIPOTASK + "=" + Task.INVIOARRIVOTRASPARENZA +
                " OR  " + TaskTable.IDTIPOTASK + "=" + Task.INVIOARRIVOSVERSAMENTO +
                " OR " + TaskTable.IDTIPOTASK + "=" + Task.INVIOTERMINESVERSAMENTO + " ) AND " + TaskTable.JSON + " is not null))" +
                " ORDER BY " + TaskTable.ERRORE + " ASC," + TaskTable.DATAINSERIMENTO + " ASC  LIMIT 1";

        SQLiteDatabase db = this.getWritableDatabase();

        Cursor cursor = db.rawQuery(selectQuery, null);
        try {
            if (cursor.moveToFirst()) {
                do {
                    task = new Task();
                    task.setIdTask(Integer.parseInt(cursor.getString(cursor.getColumnIndexOrThrow(TaskTable._ID))));
                    task.setIdTipoTask(Integer.parseInt(cursor.getString(cursor.getColumnIndexOrThrow(TaskTable.IDTIPOTASK))));
                    task.setDescrizione(cursor.getString(cursor.getColumnIndexOrThrow(TaskTable.DESCRIZIONE)));
                    task.setJSON(cursor.getString(cursor.getColumnIndexOrThrow(TaskTable.JSON)));
                    //task.setDataInserimento(sdf.parse(cursor.getString(cursor.getColumnIndexOrThrow(TaskTable.DATAINSERIMENTO));
                    try {
                        task.setDataInserimento(sdf.parse(cursor.getString(cursor.getColumnIndexOrThrow(TaskTable.DATAINSERIMENTO))));
                        String fine = cursor.getString(cursor.getColumnIndexOrThrow(TaskTable.DATAFINE));
                        if (fine != null && !fine.equalsIgnoreCase(""))
                            task.setDataFine(sdf.parse(fine));
                    } catch (IllegalArgumentException e) {
                        // TODO Auto-generated catch block
                        e.printStackTrace();
                    } catch (ParseException e) {
                        // TODO Auto-generated catch block
                        e.printStackTrace();
                    }
                    //task.setDataFine(new Date(cursor.getLong(cursor.getColumnIndexOrThrow(TaskTable.DATAFINE))));
                    task.setProtocollo(cursor.getString(cursor.getColumnIndexOrThrow(TaskTable.PROTOCOLLO)));

                } while (cursor.moveToNext());
            }
        } catch (Exception e) {
        } finally {
            cursor.close();
            db.close();
        }
        // return contact list
        return task;
    }

    // Updating single contact
    public int updateTask(Task task) {
        SQLiteDatabase db = this.getWritableDatabase();
        SimpleDateFormat sdf = new SimpleDateFormat("yyyy-MM-dd HH:mm:ss");
        ContentValues values = new ContentValues();
        values.put(TaskTable.DESCRIZIONE, task.getDescrizione());
        values.put(TaskTable.IDTIPOTASK, task.getIdTipoTask());
        values.put(TaskTable.DATAINSERIMENTO, sdf.format(task.getDataInserimento()));
        if (task.getDataFine() != null)
            values.put(TaskTable.DATAFINE, sdf.format(task.getDataFine()));
        values.put(TaskTable.PROTOCOLLO, task.getProtocollo());
        values.put(TaskTable.ERRORE, task.getErrore());
        values.put(TaskTable.JSON, task.getJSON());
        // updating row
        int i = db.update(TaskTable.TABLE_NAME, values, TaskTable._ID + " = ?",
                new String[]{String.valueOf(task.getIdTask())});
        db.close();
        return i;
    }

    // Deleting single contact
    public void deleteTask(Task task) {
        SQLiteDatabase db = this.getWritableDatabase();
        db.delete(TaskTable.TABLE_NAME, TaskTable._ID + " = ?",
                new String[]{String.valueOf(task.getIdTask())});
        db.close();
    }

    public void deleteOldTask() {
        Calendar c1 = Calendar.getInstance();
        c1.add(Calendar.MINUTE, -1);
        SimpleDateFormat sdf = new SimpleDateFormat("dd/MM/yyyy HH:mm:ss");
        SQLiteDatabase db = this.getWritableDatabase();
        db.delete(TaskTable.TABLE_NAME, TaskTable.DATAFINE + " is not null AND " + TaskTable.DATAFINE + " < date('" + sdf.format(c1.getTime()) + "')", null);
        db.close();
    }

    public Task getFirstCoordinateTask() {
        Task task = null;
        // Select All Query
        SimpleDateFormat sdf = new SimpleDateFormat("yyyy-MM-dd HH:mm:ss");
        String selectQuery = "SELECT  * FROM " + TaskTable.TABLE_NAME +
                " WHERE " + TaskTable.DATAFINE + " is null" +
                " AND (" + TaskTable.IDTIPOTASK + " = " + Task.INVIOARRIVOSVERSAMENTO +
                " OR " + TaskTable.IDTIPOTASK + " = " + Task.INVIOARRIVOTRASPARENZA + "" +
                " OR " + TaskTable.IDTIPOTASK + " = " + Task.INVIOTERMINESVERSAMENTO + ")" +
                " AND " + TaskTable.JSON + " is null " +
                " ORDER BY " + TaskTable.DATAINSERIMENTO + " ASC  LIMIT 1";

        SQLiteDatabase db = this.getWritableDatabase();

        Cursor cursor = db.rawQuery(selectQuery, null);
        try {
            if (cursor.moveToFirst()) {
                do {
                    task = new Task();
                    task.setIdTask(Integer.parseInt(cursor.getString(cursor.getColumnIndexOrThrow(TaskTable._ID))));
                    task.setIdTipoTask(Integer.parseInt(cursor.getString(cursor.getColumnIndexOrThrow(TaskTable.IDTIPOTASK))));
                    task.setDescrizione(cursor.getString(cursor.getColumnIndexOrThrow(TaskTable.DESCRIZIONE)));
                    task.setJSON(cursor.getString(cursor.getColumnIndexOrThrow(TaskTable.JSON)));
                    //task.setDataInserimento(sdf.parse(cursor.getString(cursor.getColumnIndexOrThrow(TaskTable.DATAINSERIMENTO));
                    try {
                        task.setDataInserimento(sdf.parse(cursor.getString(cursor.getColumnIndexOrThrow(TaskTable.DATAINSERIMENTO))));
                        String fine = cursor.getString(cursor.getColumnIndexOrThrow(TaskTable.DATAFINE));
                        if (fine != null && !fine.equalsIgnoreCase(""))
                            task.setDataFine(sdf.parse(fine));
                    } catch (IllegalArgumentException e) {
                        // TODO Auto-generated catch block
                        e.printStackTrace();
                    } catch (ParseException e) {
                        // TODO Auto-generated catch block
                        e.printStackTrace();
                    }
                    //task.setDataFine(new Date(cursor.getLong(cursor.getColumnIndexOrThrow(TaskTable.DATAFINE))));
                    task.setProtocollo(cursor.getString(cursor.getColumnIndexOrThrow(TaskTable.PROTOCOLLO)));

                } while (cursor.moveToNext());
            }
        } catch (Exception e) {
        } finally {
            cursor.close();
            db.close();
        }
        // return contact list
        return task;
    }

    /*****************
     * STORING MODULO
     ***************/

    public void storeModulo(String tipo, String protocollo, byte[] data) {
        String selectQuery = "SELECT  * FROM " + ModuloBLOBTable.TABLE_NAME +
                " WHERE " + ModuloBLOBTable.TIPOMODULO + " ='" + tipo + "'" +
                " AND " + ModuloBLOBTable.PROTOCOLLO + " = '" + protocollo + "'";
        SQLiteDatabase db = this.getWritableDatabase();
        boolean sw = false;
        Cursor cursor = db.rawQuery(selectQuery, null);
        try {
            sw = cursor.moveToFirst();
        } catch (Exception e) {
            SALogger.log("storeModulo", e.getMessage());
        } finally {
            cursor.close();
        }
        ContentValues values = new ContentValues();
        values.put(ModuloBLOBTable.TIPOMODULO, tipo);
        values.put(ModuloBLOBTable.PROTOCOLLO, protocollo);
        values.put(ModuloBLOBTable.MODULO, data);
        values.put(ModuloBLOBTable.STATOINVIO, 0);
        try {
            if (sw) {
                db.update(ModuloBLOBTable.TABLE_NAME, values, ModuloBLOBTable.PROTOCOLLO + " = ? AND " + ModuloBLOBTable.TIPOMODULO + "= ?",
                        new String[]{protocollo, tipo});
            } else {
                db.insert(ModuloBLOBTable.TABLE_NAME, null, values);
            }

        } catch (Exception e) {
            SALogger.log("storeModulo", e.getMessage());
        } finally {
            db.close();
        }
    }

    public byte[] getModulo(String tipo, String protocollo) {

        SimpleDateFormat sdf = new SimpleDateFormat("yyyy-MM-dd HH:mm:ss");
        String selectQuery = "SELECT  * FROM " + ModuloBLOBTable.TABLE_NAME +
                " WHERE " + ModuloBLOBTable.TIPOMODULO + " ='" + tipo + "'" +
                " AND " + ModuloBLOBTable.PROTOCOLLO + " = '" + protocollo + "'";

        byte[] data = null;
        SQLiteDatabase db = this.getWritableDatabase();

        Cursor cursor = db.rawQuery(selectQuery, null);
        try {
            if (cursor.moveToFirst()) {
                try {
                    data = cursor.getBlob(cursor.getColumnIndexOrThrow(ModuloBLOBTable.MODULO));
                } catch (IllegalArgumentException e) {
                    e.printStackTrace();
                }
            }
        } catch (Exception e) {
            SALogger.log("getModulo", e.getMessage());
        } finally {
            cursor.close();
            db.close();
        }
        return data;
    }

    public List<byte[]> getAllModuli(String tipo) {
        List<byte[]> list = new ArrayList<byte[]>();
        SimpleDateFormat sdf = new SimpleDateFormat("yyyy-MM-dd HH:mm:ss");
        String selectQuery = "SELECT * FROM " + ModuloBLOBTable.TABLE_NAME +
                " WHERE " + ModuloBLOBTable.TIPOMODULO + " ='" + tipo + "'" +
                " AND " + ModuloBLOBTable.STATOINVIO + " =0";

        SQLiteDatabase db = this.getWritableDatabase();

        Cursor cursor = db.rawQuery(selectQuery, null);
        try {
            if (cursor.moveToFirst()) {
                do {
                    try {
                        list.add(cursor.getBlob(cursor.getColumnIndexOrThrow(ModuloBLOBTable.MODULO)));
                    } catch (IllegalArgumentException e) {
                        e.printStackTrace();
                    }
                } while (cursor.moveToNext());

            }
        } catch (Exception e) {
            SALogger.log("getAllModulo", e.getMessage());
        } finally {
            cursor.close();
            db.close();
        }
        return list;
    }

    public void addModulo(String tipo, String protocollo, byte[] data) {
        deleteOldTask();
        SQLiteDatabase db = this.getWritableDatabase();
        ContentValues values = new ContentValues();
        values.put(ModuloBLOBTable.TIPOMODULO, tipo);
        values.put(ModuloBLOBTable.PROTOCOLLO, protocollo);
        values.put(ModuloBLOBTable.MODULO, data);
        values.put(ModuloBLOBTable.STATOINVIO, 0);
        db.insert(ModuloBLOBTable.TABLE_NAME, null, values);
        db.close();
    }

    public int updateModulo(String tipo, String protocollo, int statoInvio) {
        SQLiteDatabase db = this.getWritableDatabase();
        ContentValues values = new ContentValues();
        values.put(ModuloBLOBTable.STATOINVIO, statoInvio);
        int i = db.update(ModuloBLOBTable.TABLE_NAME, values, ModuloBLOBTable.PROTOCOLLO + " = ? AND " + ModuloBLOBTable.TIPOMODULO + "=?", new String[]{protocollo, tipo});
        db.close();
        return i;
    }

    public void deleteModulo(String tipo, String protocollo) {
        SQLiteDatabase db = this.getWritableDatabase();
        db.delete(ModuloBLOBTable.TABLE_NAME, ModuloBLOBTable.PROTOCOLLO + " = ? AND " + ModuloBLOBTable.TIPOMODULO + "=?",
                new String[]{protocollo, tipo});
        db.close();
    }
}