package com.org.sappPT.serviceentities.response;

import com.org.sappPT.entities.IBaseEntity;
import com.org.sappPT.entities.anagrafica.Assicurazione;
import com.org.sappPT.entities.anagrafica.Dinamica;
import com.org.sappPT.entities.anagrafica.GradoDanno;
import com.org.sappPT.entities.anagrafica.Marca;
import com.org.sappPT.entities.anagrafica.Modello;
import com.org.sappPT.entities.anagrafica.Segnaletica;
import com.org.sappPT.entities.anagrafica.TipoVeicolo;
import com.org.sappPT.entities.anagrafica.Veicolo;

import org.ksoap2.serialization.KvmSerializable;
import org.ksoap2.serialization.PropertyInfo;
import org.ksoap2.serialization.SoapObject;

import java.util.ArrayList;
import java.util.Hashtable;
import java.util.List;
import java.util.Vector;

public class GetAllAnagraficaResponse extends ResponseBase implements KvmSerializable, IBaseEntity {
    public GetAllAnagraficaResponse() {
        this.ListaAssicurazioni = new ArrayList<Assicurazione>();
        this.ListaMarche = new ArrayList<Marca>();
        this.ListaModelli = new ArrayList<Modello>();
        this.ListaTipiVeicoli = new ArrayList<TipoVeicolo>();
        this.ListaGradiDanno = new ArrayList<GradoDanno>();
        this.ListaSegnaletica = new ArrayList<Segnaletica>();
        this.ListaDinamica = new ArrayList<Dinamica>();
        this.ListaVeicoli = new ArrayList<Veicolo>();

    }

    public List<Assicurazione> ListaAssicurazioni;
    public List<Modello> ListaModelli;
    public List<Marca> ListaMarche;
    public List<TipoVeicolo> ListaTipiVeicoli;
    public List<GradoDanno> ListaGradiDanno;
    public List<Segnaletica> ListaSegnaletica;
    public List<Dinamica> ListaDinamica;
    public List<Veicolo> ListaVeicoli;

    public Object getProperty(int arg0) {

        switch (arg0) {
            case 0:
                return ListaAssicurazioni;
            case 1:
                return ListaMarche;
            case 2:
                return ListaModelli;
            case 3:
                return ListaTipiVeicoli;
            case 4:
                return ListaGradiDanno;
            case 5:
                return ListaSegnaletica;
            case 6:
                return ListaDinamica;

        }

        return null;
    }

    public int getPropertyCount() {
        return 7;
    }

    public void getPropertyInfo(int index, Hashtable arg1, PropertyInfo info) {
        switch (index) {
            case 0:
                info.type = new ArrayList<Assicurazione>().getClass();
                info.name = "ListaAssicurazioni";
                break;
            case 1:
                info.type = new ArrayList<Marca>().getClass();
                info.name = "ListaMarche";
                break;
            case 2:
                info.type = new ArrayList<Modello>().getClass();
                info.name = "ListaModelli";
                break;
            case 3:
                info.type = new ArrayList<TipoVeicolo>().getClass();
                info.name = "ListaTipiVeicoli";
                break;
            case 4:
                info.type = new ArrayList<GradoDanno>().getClass();
                info.name = "ListaGradiDanno";
                break;
            case 5:
                info.type = new ArrayList<Segnaletica>().getClass();
                info.name = "ListaSegnalita";
                break;
            case 6:
                info.type = new ArrayList<Dinamica>().getClass();
                info.name = "ListaDinamica";
                break;
            default:
                break;
        }
    }

    @SuppressWarnings("unchecked")
    public void setProperty(int index, Object value) {

        switch (index) {
            case 0:
                ListaAssicurazioni = (ArrayList<Assicurazione>) value;
                break;
            case 1:
                ListaMarche = (ArrayList<Marca>) value;
                break;
            case 2:
                ListaModelli = (ArrayList<Modello>) value;
                break;
            case 3:
                ListaTipiVeicoli = (ArrayList<TipoVeicolo>) value;
                break;
            case 4:
                ListaGradiDanno = (ArrayList<GradoDanno>) value;
                break;
            case 5:
                ListaSegnaletica = (ArrayList<Segnaletica>) value;
                break;
            case 6:
                ListaDinamica = (ArrayList<Dinamica>) value;
                break;
            default:
                break;
        }
    }

    @SuppressWarnings("rawtypes")
    public void fillObject(SoapObject response) {
        super.fillObject(response);
        if (this.IsSuccess && response.hasProperty("ListaAssicurazioni")) {

            Vector nds = (Vector) response.getProperty("ListaAssicurazioni");
            for (int i = 0; i < nds.size(); i++) {
                Assicurazione obj = new Assicurazione();
                obj.fillObject((SoapObject) nds.get(i));
                this.ListaAssicurazioni.add(obj);
            }
        }
        if (this.IsSuccess && response.hasProperty("ListaModelli")) {

            Vector nds = (Vector) response.getProperty("ListaModelli");
            for (int i = 0; i < nds.size(); i++) {
                Modello obj = new Modello();
                obj.fillObject((SoapObject) nds.get(i));
                this.ListaModelli.add(obj);
            }
        }
        if (this.IsSuccess && response.hasProperty("ListaMarche")) {

            Vector nds = (Vector) response.getProperty("ListaMarche");
            for (int i = 0; i < nds.size(); i++) {
                Marca obj = new Marca();
                obj.fillObject((SoapObject) nds.get(i));
                this.ListaMarche.add(obj);
            }
        }

        if (this.IsSuccess && response.hasProperty("ListaGradiDanno")) {
            Vector nds = (Vector) response.getProperty("ListaGradiDanno");
            for (int i = 0; i < nds.size(); i++) {
                GradoDanno obj = new GradoDanno();
                obj.fillObject((SoapObject) nds.get(i));
                this.ListaGradiDanno.add(obj);
            }
        }

        if (this.IsSuccess && response.hasProperty("ListaTipiSegnaletica")) {
            Vector nds = (Vector) response.getProperty("ListaTipiSegnaletica");
            for (int i = 0; i < nds.size(); i++) {
                Segnaletica obj = new Segnaletica();
                obj.fillObject((SoapObject) nds.get(i));
                this.ListaSegnaletica.add(obj);
            }
        }

        if (this.IsSuccess && response.hasProperty("ListaTipiDinamica")) {
            Vector nds = (Vector) response.getProperty("ListaTipiDinamica");
            for (int i = 0; i < nds.size(); i++) {
                Dinamica obj = new Dinamica();
                obj.fillObject((SoapObject) nds.get(i));
                this.ListaDinamica.add(obj);
            }
        }

        if (this.IsSuccess && response.hasProperty("ListaTipiVeicoli")) {

            Vector nds = (Vector) response.getProperty("ListaTipiVeicoli");
            for (int i = 0; i < nds.size(); i++) {
                TipoVeicolo obj = new TipoVeicolo();
                obj.fillObject((SoapObject) nds.get(i));
                this.ListaTipiVeicoli.add(obj);
            }
        }

        if (this.IsSuccess && response.hasProperty("ListaVeicoli")) {

            Vector nds = (Vector) response.getProperty("ListaVeicoli");
            for (int i = 0; i < nds.size(); i++) {
                Veicolo obj = new Veicolo();
                obj.fillObject((SoapObject) nds.get(i));
                this.ListaVeicoli.add(obj);
            }
        }
    }
}