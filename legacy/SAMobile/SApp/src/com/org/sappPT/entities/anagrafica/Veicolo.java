package com.org.sappPT.entities.anagrafica;

import java.io.Serializable;
import java.util.LinkedList;
import java.util.List;

import org.ksoap2.serialization.SoapObject;

import com.org.sappPT.entities.IBaseEntity;

public class Veicolo implements Serializable, IBaseEntity, BaseAnagrafica {

    private static final long serialVersionUID = 1000L;

    private Integer ID;
    private Boolean ForseCAI;
    private String Assicurazione;
    private String Marca;
    private String Modello;
    private Integer IDAssicurazione;
    private Integer IDMarca;
    private Integer IDModello;
    private Boolean VeicoloInSosta;
    private String Targa;
    private List<DSVeicoli> dsVeicoliList= new LinkedList<DSVeicoli>();

    public List<DSVeicoli> getDsVeicoliList() {
        return dsVeicoliList;
    }

    public void setDsVeicoliList(List<DSVeicoli> DsVeicoliList) {
        this.dsVeicoliList = DsVeicoliList;
    }

    public Boolean getForseCAI() {
        return ForseCAI;
    }

    public void setForseCAI(Boolean forseCAI) {
        ForseCAI = forseCAI;
    }

    public Boolean isVeicoloInSosta() {
        return VeicoloInSosta;
    }

    public void setVeicoloInSosta(Boolean veicoloInSosta) {
        this.VeicoloInSosta = veicoloInSosta;
    }

    public TipoVeicolo TipoMezzo;

    public TipoVeicolo getTipoMezzo() {
        return TipoMezzo;
    }

    public void setTipoMezzo(TipoVeicolo tipoVeicolo) {
        this.TipoMezzo = tipoVeicolo;
    }

    public String getTarga() {
        return Targa;
    }

    public void setTarga(String targa) {
        this.Targa = targa;
    }

    public String getAssicurazione() {
        return Assicurazione;
    }

    public void setAssicurazione(String assicurazione) {
        this.Assicurazione = assicurazione;
    }

    public String getMarca() {
        return Marca;
    }

    public void setMarca(String marca) {
        this.Marca = marca;
    }

    public String getModello() {
        return Modello;
    }

    public void setModello(String modello) {
        this.Modello = modello;
    }

    public Integer getID() {
        return ID;
    }

    public void setID(Integer iD) {
        ID = iD;
    }

    public Integer getIDAssicurazione() {
        return IDAssicurazione;
    }

    public void setIDAssicurazione(Integer iDAssicurazione) {
        IDAssicurazione = iDAssicurazione;
    }

    public Integer getIDMarca() {
        return IDMarca;
    }

    public void setIDMarca(Integer iDMarca) {
        IDMarca = iDMarca;
    }

    public Integer getIDModello() {
        return IDModello;
    }

    public void setIDModello(Integer iDModello) {
        IDModello = iDModello;
    }

    public void fillObject(SoapObject soap) {
        if (soap.hasProperty("ID") && soap.getProperty("ID") != null)
            this.ID = Integer.parseInt(soap.getProperty("ID").toString());
        if (soap.hasProperty("Marca") && soap.getProperty("Marca") != null)
            this.setMarca(soap.getProperty("Marca").toString());
        if (soap.hasProperty("Modello") && soap.getProperty("Modello") != null)
            this.setModello(soap.getProperty("Modello").toString());
        if (soap.hasProperty("Targa") && soap.getProperty("Targa") != null)
            this.setTarga(soap.getProperty("Targa").toString());
        if (soap.hasProperty("TipoMezzo") && soap.getProperty("TipoMezzo") != null) {
            TipoVeicolo obj = new TipoVeicolo();
            obj.fillObject((SoapObject) soap.getProperty("TipoMezzo"));
            this.TipoMezzo = (obj);
        }
        if (soap.hasProperty("IDAssicurazione") && soap.getProperty("IDAssicurazione") != null)
            this.setIDAssicurazione(Integer.parseInt(soap.getProperty("IDAssicurazione").toString()));
        if (soap.hasProperty("Assicurazione") && soap.getProperty("Assicurazione") != null)
            this.setAssicurazione(soap.getProperty("Assicurazione").toString());
    }

    @Override
    public Integer getId() {
        return ID;
    }

    @Override
    public String getDescrizione() {
        return (Targa == null || Targa.equals("") ? "" : Targa + "-") + (Marca == null ? "" : Marca);
    }

    public Veicolo clona() {
        Veicolo veicolo = null;
        veicolo = new Veicolo();
        veicolo.setAssicurazione(this.getAssicurazione());
        veicolo.setIDAssicurazione(this.getIDAssicurazione());
        veicolo.setIDMarca(this.getIDMarca());
        veicolo.setIDModello(this.getIDModello());
        veicolo.setMarca(this.getMarca());
        veicolo.setModello(this.getModello());
        veicolo.setTarga(this.getTarga());
        veicolo.setTipoMezzo(this.getTipoMezzo());
        veicolo.setVeicoloInSosta(this.isVeicoloInSosta());
        return veicolo;
    }
}