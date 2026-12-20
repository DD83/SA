package com.org.sappPT.entities.moduli;

import java.text.ParseException;
import java.text.SimpleDateFormat;
import java.util.Date;
import java.util.Hashtable;
import java.util.List;

import org.ksoap2.serialization.KvmSerializable;
import org.ksoap2.serialization.PropertyInfo;
import org.ksoap2.serialization.SoapObject;

import android.net.Uri;

import com.org.sappPT.entities.IBaseEntity;

import java.io.Serializable;

@SuppressWarnings("serial")
public abstract class ModuloBase implements IBaseEntity, KvmSerializable, Serializable {

    protected List<Uri> photos;
    protected List<byte[]> foto;
    protected String Protocollo;
    private Date DataIncidente;
    protected Date DataArrivo;
    protected Integer IDUtenteInserimento;
    protected Date DataInserimento;
    protected Integer ID;
    protected Integer IDUtenteModifica;
    protected Date DataModifica;
    protected boolean inviato;
    protected Double Latitudine;
    protected Double Longitudine;
    protected Integer NumeroFoto;
    protected boolean nuovo;
    private String ComuneIncidente;
    private String ProvinciaIncidente;
    private String IndirizzoIncidente;
    private String Note;
    private String CompilatoreModulo;
    private String TipoChiamante;
    private String DenominazioneChiamante;
    private String IndirizzoChiamante;
    private String CorpoInLoco;
    private Integer IDVeicoloFornitore;
    private Integer IDMeteo;
    private String Meteo;
    private String FondoStradale;
    private Integer IDFondoStradale;
    private Date DataTermine;
    private Boolean Annullare;
    private String Versione;
    protected Double latRilevamento;
    protected Double lngRilevamento;
    //ADD 2020
    private Boolean InfrastruttureDanneggiate;
    //-------

    public String getVersione() {
        return Versione;
    }

    public void setVersione(String versione) {
        Versione = versione;
    }

    public Boolean getAnnullare() {
        return Annullare;
    }

    //public void setAnnullare(Boolean annullare) {
     //   Annullare = annullare;
    //}

    public Date getDataTermine() {
        return DataTermine;
    }

    public void setDataTermine(Date dataTermine) {
        DataTermine = dataTermine;
    }

    public Date getDataIncidente() {
        return DataIncidente;
    }

    public void setDataIncidente(Date dataIncidente) {
        DataIncidente = dataIncidente;
    }

    public abstract String getTipoModulo();

    public Integer getIDVeicoloFornitore() {
        return IDVeicoloFornitore;
    }

    public void setIDVeicoloFornitore(Integer iDVeicoloFornitore) {
        IDVeicoloFornitore = iDVeicoloFornitore;
    }

    public String getComuneIncidente() {
        return ComuneIncidente;
    }

    public void setComuneIncidente(String comuneIncidente) {
        this.ComuneIncidente = comuneIncidente;
    }

    public String getProvinciaIncidente() {
        return ProvinciaIncidente;
    }

    public void setProvinciaIncidente(String provinciaIncidente) {
        this.ProvinciaIncidente = provinciaIncidente;
    }

    public String getIndirizzoIncidente() {
        return IndirizzoIncidente;
    }

    public void setIndirizzoIncidente(String indirizzoIncidente) {
        this.IndirizzoIncidente = indirizzoIncidente;
    }

    public boolean isNuovo() {
        return nuovo;
    }

    public void setNuovo(boolean nuovo) {
        this.nuovo = nuovo;
    }

    public Integer getNumeroFoto() {
        return NumeroFoto;
    }

    public void setNumeroFoto(Integer numeroFoto) {
        NumeroFoto = numeroFoto;
    }

    public Integer getIDUtenteInserimento() {
        return IDUtenteInserimento;
    }

    public void setIDUtenteInserimento(Integer iDUtenteInserimento) {
        IDUtenteInserimento = iDUtenteInserimento;
    }

    public Integer getIDUtenteModifica() {
        return IDUtenteModifica;
    }

    public void setIDUtenteModifica(Integer iDUtenteModifica) {
        IDUtenteModifica = iDUtenteModifica;
    }

    public Double getLatitudine() {
        return Latitudine;
    }

    public void setLatitudine(Double latitudine) {
        Latitudine = latitudine;
    }

    public Double getLongitudine() {
        return Longitudine;
    }

    public void setLongitudine(Double longitudine) {
        Longitudine = longitudine;
    }

    public boolean isInviato() {
        return inviato;
    }

    public void setInviato(boolean inviato) {
        this.inviato = inviato;
    }

    public Double getLatRilevamento() {
        return latRilevamento;
    }

    public void setLatRilevamento(Double latRilevamento) {
        this.latRilevamento = latRilevamento;
    }

    public Double getLngRilevamento() {
        return lngRilevamento;
    }

    public void setLngRilevamento(Double lngRilevamento) {
        this.lngRilevamento = lngRilevamento;
    }

    public Date getDataArrivo() {
        return DataArrivo;
    }

    public void setDataArrivo(Date dataArrivo) {
        this.DataArrivo = dataArrivo;
    }

    public String getProtocollo() {
        return Protocollo;
    }

    public void setProtocollo(String protocollo) {
        this.Protocollo = protocollo;
    }

    public Integer getIdUtenteInserimento() {
        return IDUtenteInserimento;
    }

    public void setIdUtenteInserimento(Integer idUtenteInserimento) {
        this.IDUtenteInserimento = idUtenteInserimento;
    }

    public Date getDataInserimento() {
        return DataInserimento;
    }

    public void setDataInserimento(Date dataInserimento) {
        this.DataInserimento = dataInserimento;
    }

    public Integer getID() {
        return ID;
    }

    public void setID(Integer id) {
        this.ID = id;
    }

    public Integer getIdUtenteModifica() {
        return IDUtenteModifica;
    }

    public void setIdUtenteModifica(Integer idUtenteModifica) {
        this.IDUtenteModifica = idUtenteModifica;
    }

    public Date getDataModifica() {
        return DataModifica;
    }

    public void setDataModifica(Date dataModifica) {
        this.DataModifica = dataModifica;
    }

    public String getNote() {
        return Note;
    }

    public void setNote(String note) {
        this.Note = note;
    }

    public String getCompilatoreModulo() {
        return CompilatoreModulo;
    }

    public void setCompilatoreModulo(String rilevatore) {
        this.CompilatoreModulo = rilevatore;
    }

    public String getTipoChiamante() {
        return TipoChiamante;
    }

    public void setTipoChiamante(String tipoChiamante) {
        this.TipoChiamante = tipoChiamante;
    }

    public String getDenominazioneChiamante() {
        return DenominazioneChiamante;
    }

    public void setDenominazioneChiamante(String denominazioneChiamante) {
        this.DenominazioneChiamante = denominazioneChiamante;
    }

    public String getIndirizzoChiamante() {
        return IndirizzoChiamante;
    }

    public void setIndirizzoChiamante(String indirizzoChiamante) {
        this.IndirizzoChiamante = indirizzoChiamante;
    }

    public String getCorpoInLoco() {
        return CorpoInLoco;
    }

    public void setCorpoInLoco(String pattuglia) {
        this.CorpoInLoco = pattuglia;
    }

    public List<Uri> getPhotos() {
        return photos;
    }

    public void setPhotos(List<Uri> photos) {
        this.photos = photos;
    }

    public List<byte[]> getFoto() {
        return foto;
    }

    public void setFoto(List<byte[]> foto) {
        this.foto = foto;
    }

    public Integer getIDMeteo() {
        return IDMeteo;
    }

    public void setIDMeteo(Integer iDMeteo) {
        IDMeteo = iDMeteo;
    }

    public Integer getIDFondoStradale() {
        return IDFondoStradale;
    }

    public String getMeteo() {
        return Meteo;
    }

    public void setMeteo(String meteo) {
        Meteo = meteo;
    }

    public String getFondoStradale() {
        return FondoStradale;
    }

    public void setFondoStradale(String fondoStradale) {
        FondoStradale = fondoStradale;
    }

    public void setIDFondoStradale(Integer iDFondoStradale) {
        IDFondoStradale = iDFondoStradale;
    }

    //ADD 2020
    public Boolean getInfrastruttureDanneggiate() {
        return InfrastruttureDanneggiate;
    }

    public void setInfrastruttureDanneggiate(Boolean infrastruttureDanneggiate) {
        InfrastruttureDanneggiate = infrastruttureDanneggiate;
    }
    //------

    public void fillObject(SoapObject response) {

        this.Protocollo = response.getProperty("Protocollo").toString();
        if (response.hasProperty("IDUtenteInserimento"))
            this.IDUtenteInserimento = Integer.parseInt(response.getProperty("IDUtenteInserimento").toString());
        if (response.hasProperty("DataIncidente")) {
            SimpleDateFormat sdf = new SimpleDateFormat("yyyy-MM-dd'T'HH:mm:ss");
            String date = response.getProperty("DataIncidente").toString();
            try {
                this.DataIncidente = sdf.parse(date);
            } catch (ParseException e) {
                // TODO Auto-generated catch block
                e.printStackTrace();
            }
        }
        if (response.hasProperty("DataInserimento")) {
            SimpleDateFormat sdf = new SimpleDateFormat("yyyy-MM-dd'T'HH:mm:ss.S");
            String date = response.getProperty("DataInserimento").toString();
            try {
                this.DataInserimento = sdf.parse(date);
            } catch (ParseException e) {
                // TODO Auto-generated catch block
                e.printStackTrace();
            }
        }

        if (response.hasProperty("IDUtenteInserimento"))
            this.IDUtenteInserimento = Integer.parseInt(response.getProperty("IDUtenteInserimento").toString());
        if (response.hasProperty("Latitudine"))
            this.Latitudine = Double.parseDouble(response.getProperty("Latitudine").toString());
        if (response.hasProperty("Longitudine"))
            this.Longitudine = Double.parseDouble(response.getProperty("Longitudine").toString());
        if (response.hasProperty("ComuneIncidente"))
            this.ComuneIncidente = response.getProperty("ComuneIncidente").toString();
        if (response.hasProperty("ProvinciaIncidente"))
            this.ProvinciaIncidente = response.getProperty("ProvinciaIncidente").toString();
        if (response.hasProperty("IndirizzoIncidente"))
            this.IndirizzoIncidente = response.getProperty("IndirizzoIncidente").toString();
        if (response.hasProperty("Note"))
            this.Note = response.getProperty("Note").toString();
        if (response.hasProperty("Rilevatore"))
            this.CompilatoreModulo = response.getProperty("CompilatoreModulo").toString();
        if (response.hasProperty("TipoChiamante"))
            this.TipoChiamante = response.getProperty("TipoChiamante").toString();
        if (response.hasProperty("DenominazioneChiamante"))
            this.DenominazioneChiamante = response.getProperty("DenominazioneChiamante").toString();
        if (response.hasProperty("IndirizzoChiamante"))
            this.IndirizzoChiamante = response.getProperty("IndirizzoChiamante").toString();
        if (response.hasProperty("CorpoInLoco"))
            this.CorpoInLoco = response.getProperty("CorpoInLoco").toString();
        if (response.hasProperty("Meteo"))
            this.Meteo = response.getProperty("Meteo").toString();
        if (response.hasProperty("FondoStradale"))
            this.FondoStradale = response.getProperty("FondoStradale").toString();
        if (response.hasProperty("IDMeteo"))
            this.IDMeteo = Integer.parseInt(response.getProperty("IDMeteo").toString());
        if (response.hasProperty("IDFondoStradale"))
            this.IDFondoStradale = Integer.parseInt(response.getProperty("IDFondoStradale").toString());
        if (response.hasProperty("InfrastruttureDanneggiate"))
            this.InfrastruttureDanneggiate = Boolean.parseBoolean(response.getProperty("InfrastruttureDanneggiate").toString());
    }

    public Object getProperty(int arg0) {
        SimpleDateFormat sdf = new SimpleDateFormat("yyyy-MM-dd'T'HH:mm:ss.S");
        switch (arg0) {
            case 0:
                return IDUtenteInserimento;
            case 1:
                return Protocollo;
            case 2:
                return DataInserimento != null ? sdf.format(DataInserimento) : null;
            case 3:
                return IDUtenteModifica;
            case 4:
                return DataModifica != null ? sdf.format(DataModifica) : null;
            case 5:
                return DataArrivo != null ? sdf.format(DataArrivo) : null;
            case 6:
                return latRilevamento;
            case 7:
                return lngRilevamento;
        }
        return null;
    }

    public int getPropertyCount() {
        return 8;
    }

    @Override
    public void getPropertyInfo(int index, Hashtable arg1, PropertyInfo info) {
        switch (index) {
            case 0:
                info.type = PropertyInfo.INTEGER_CLASS;
                info.name = "IDUtenteInserimento";
                break;
            case 1:
                info.type = PropertyInfo.STRING_CLASS;
                info.name = "Protocollo";
                break;
            case 2:
                info.type = PropertyInfo.STRING_CLASS;
                info.name = "DataInserimento";
                break;
            case 3:
                info.type = PropertyInfo.INTEGER_CLASS;
                info.name = "IDUtenteModifica";
                break;
            case 4:
                info.type = PropertyInfo.STRING_CLASS;
                info.name = "DataModifica";
                break;
            case 5:
                info.type = PropertyInfo.STRING_CLASS;
                info.name = "DataArrivo";
                break;
            case 6:
                info.type = PropertyInfo.OBJECT_CLASS;
                info.name = "LatRilevamento";
                break;
            case 7:
                info.type = PropertyInfo.OBJECT_CLASS;
                info.name = "LngRilevamento";
                break;
            default:
                break;
        }
    }

    public void setProperty(int index, Object value) {
        SimpleDateFormat sdf = new SimpleDateFormat("yyyy-MM-dd'T'HH:mm:ss.S");
        switch (index) {
            case 0:
                IDUtenteInserimento = Integer.parseInt(value.toString());
                break;

            case 1:
                Protocollo = value.toString();
                break;
            case 2:
                try {
                    DataInserimento = sdf.parse(value.toString());
                } catch (ParseException e) {
                    // TODO Auto-generated catch block
                    e.printStackTrace();
                }
                break;
            case 3:
                IDUtenteModifica = Integer.parseInt(value.toString());
                break;
            case 4:
                try {
                    DataModifica = sdf.parse(value.toString());
                } catch (ParseException e) {
                    // TODO Auto-generated catch block
                    e.printStackTrace();
                }
                break;
            case 5:
                try {
                    DataArrivo = sdf.parse(value.toString());
                } catch (ParseException e) {
                    // TODO Auto-generated catch block
                    e.printStackTrace();
                }
                ;
                break;
            case 6:
                latRilevamento = Double.parseDouble(value.toString());
                break;
            case 7:
                lngRilevamento = Double.parseDouble(value.toString());
                break;
            default:
                break;
        }
    }

    public ModuloBase createModuleFromModule(String className) throws ClassNotFoundException, InstantiationException, IllegalAccessException {
        ModuloBase modulo = null;
        Class moduleClass = Class.forName(className);
        modulo = (ModuloBase) moduleClass.newInstance();
        modulo.setCompilatoreModulo(this.getCompilatoreModulo());
        modulo.setComuneIncidente(this.getComuneIncidente());
        modulo.setCorpoInLoco(this.getCorpoInLoco());
        modulo.setDataArrivo(this.getDataArrivo());
        modulo.setDataIncidente(this.getDataIncidente());
        modulo.setDenominazioneChiamante(this.getDenominazioneChiamante());
        modulo.setPhotos(this.getPhotos());
        modulo.setIDVeicoloFornitore(this.getIDVeicoloFornitore());
        modulo.setIndirizzoChiamante(this.getIndirizzoChiamante());
        modulo.setIndirizzoIncidente(this.getIndirizzoIncidente());
        modulo.setLatitudine(this.getLatitudine());
        modulo.setLongitudine(this.getLongitudine());
        modulo.setLatRilevamento(this.getLatRilevamento());
        modulo.setLngRilevamento(this.getLngRilevamento());
        modulo.setNote(this.getNote());
        modulo.setNumeroFoto(this.getNumeroFoto());
        modulo.setNuovo(true);
        modulo.setProvinciaIncidente(this.getProvinciaIncidente());
        modulo.setTipoChiamante(this.getTipoChiamante());
        modulo.setFondoStradale(this.getFondoStradale());
        modulo.setIDFondoStradale(this.getIDFondoStradale());
        modulo.setIDMeteo(this.getIDMeteo());
        modulo.setMeteo(this.getMeteo());
        modulo.setInfrastruttureDanneggiate(this.InfrastruttureDanneggiate);
        return modulo;
    }
}