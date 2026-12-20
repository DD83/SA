package com.org.sappPT.entities.anagrafica;

import com.org.sappPT.list.serializable.SerializableListElementi;

import org.ksoap2.serialization.KvmSerializable;
import org.ksoap2.serialization.PropertyInfo;
import org.ksoap2.serialization.SoapObject;

import java.io.Serializable;
import java.util.ArrayList;
import java.util.Hashtable;
import java.util.List;

public class VeicoloTrasparenza implements Serializable, KvmSerializable {
    private static final long serialVersionUID = 1000L;

    private Veicolo Veicolo;
    private List<ElementoDanneggiato> ListaElementiDanneggiati;
    private Boolean TrasportoCarroattrezzi, AirBagEsplosi, ElementiDanneggiatiNonPresenti;
    private boolean NumeroOccupantiVerificato, NumeroOccupantiRiferito;
    public Integer NumeroOccupanti;

    public VeicoloTrasparenza() {
        this.ListaElementiDanneggiati = new ArrayList<ElementoDanneggiato>();
    }

    public Integer getNumeroOccupanti() {
        return NumeroOccupanti;
    }

    public void setNumeroOccupanti(Integer numeroOccupanti) {
        this.NumeroOccupanti = numeroOccupanti;
    }

    public Veicolo getVeicolo() {
        return Veicolo;
    }

    public void setVeicolo(Veicolo veicolo) {
        this.Veicolo = veicolo;
    }

    public List<ElementoDanneggiato> getListaElementiDanneggiati() {
        return ListaElementiDanneggiati;
    }

    public void setListaElementiDanneggiati(List<ElementoDanneggiato> listaElementiDanneggiati) {
        this.ListaElementiDanneggiati = listaElementiDanneggiati;
    }

    public Boolean isTrasportoCarroattrezzi() {
        return TrasportoCarroattrezzi;
    }

    public void setTrasportoCarroattrezzi(Boolean carroAttrezzi) {
        this.TrasportoCarroattrezzi = carroAttrezzi;
    }

    public Boolean isAirBagEsplosi() {
        return AirBagEsplosi;
    }

    public void setAirBagEsplosi(Boolean airbagEsplosi) {
        this.AirBagEsplosi = airbagEsplosi;
    }

    public boolean isNumeroOccupantiVerificato() {
        return NumeroOccupantiVerificato;
    }

    public void setNumeroOccupantiVerificato(boolean numeroOccupantiVerificato) {
        this.NumeroOccupantiVerificato = numeroOccupantiVerificato;
    }

    public boolean isNumeroOccupantiRiferito() {
        return NumeroOccupantiRiferito;
    }

    public void setNumeroOccupantiRiferito(boolean numeroOccupantiRiferito) {
        this.NumeroOccupantiRiferito = numeroOccupantiRiferito;
    }

    public Boolean getElementiDanneggiatiNonPresenti() {
        return ElementiDanneggiatiNonPresenti;
    }

    public void setElementiDanneggiatiNonPresenti(Boolean elementiDanneggiatiNonPresenti) {
        ElementiDanneggiatiNonPresenti = elementiDanneggiatiNonPresenti;
    }

    public Object getProperty(int arg0) {
        switch (arg0) {
            case 0:
                return NumeroOccupanti;
            case 1:

                return Veicolo;
            case 2:
                return ListaElementiDanneggiati;

            case 3:
                return TrasportoCarroattrezzi;

            case 4:
                return AirBagEsplosi;

            case 5:
                return NumeroOccupantiVerificato;

            case 6:
                return NumeroOccupantiRiferito;
        }
        return null;
    }

    public int getPropertyCount() {
        return 7;
    }

    public void getPropertyInfo(int index, Hashtable arg1, PropertyInfo info) {
        switch (index) {

            case 0:
                info.type = TipoVeicolo.class;
                info.name = "TipoVeicolo";
                break;
            case 1:
                info.type = PropertyInfo.INTEGER_CLASS;
                info.name = "NumeroOccupanti";
                break;
            case 2:
                info.type = Veicolo.class;
                info.name = "Veicolo";
                break;
            case 3:
                info.type = SerializableListElementi.class;
                info.name = "ListaElementiDanneggiati";
                break;
            case 4:
                info.type = PropertyInfo.BOOLEAN_CLASS;
                info.name = "VeicoloInSosta";
                break;

            case 5:
                info.type = PropertyInfo.BOOLEAN_CLASS;
                info.name = "CarroAttrezzi";
                break;

            case 6:
                info.type = PropertyInfo.BOOLEAN_CLASS;
                info.name = "AirbagEsplosi";
                break;

            case 7:
                info.type = PropertyInfo.BOOLEAN_CLASS;
                info.name = "NumeroOccupantiVerificato";
                break;

            case 8:
                info.type = PropertyInfo.BOOLEAN_CLASS;
                info.name = "NumeroOccupantiRiferito";
                break;

            default:
                break;
        }
    }

    public VeicoloTrasparenza clona() {
        VeicoloTrasparenza veicolo = null;
        veicolo = new VeicoloTrasparenza();
        veicolo.setVeicolo(this.getVeicolo().clona());
        veicolo.setAirBagEsplosi(this.isAirBagEsplosi());
        veicolo.setNumeroOccupanti(this.getNumeroOccupanti());
        veicolo.setTrasportoCarroattrezzi(this.isTrasportoCarroattrezzi());
        veicolo.setListaElementiDanneggiati(new ArrayList<ElementoDanneggiato>());
        for (int i = 0; i < this.getListaElementiDanneggiati().size(); i++) {
            ElementoDanneggiato ed = new ElementoDanneggiato();
            ed.setCodiceElemento(this.getListaElementiDanneggiati().get(i).getCodiceElemento());
            ed.setGradoDanno(this.getListaElementiDanneggiati().get(i).getGradoDanno());
            ed.setIdGradoDanno(this.getListaElementiDanneggiati().get(i).getIdGradoDanno());
            veicolo.getListaElementiDanneggiati().add(ed);
        }
        return veicolo;
    }

    @Override
    public void setProperty(int arg0, Object arg1) {
        // TODO Auto-generated method stub

    }

    public void fillObject(SoapObject soap) {
        if (soap.hasProperty("Veicolo")) {
            Veicolo obj = new Veicolo();
            obj.fillObject((SoapObject) soap.getProperty("Veicolo"));
            this.Veicolo = obj;
        }
    }
}