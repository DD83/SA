package com.org.sappPT.entities.moduli;

import java.util.ArrayList;
import java.util.Date;
import java.util.LinkedList;
import java.util.List;
import java.util.Vector;

import org.ksoap2.serialization.SoapObject;

import com.org.sappPT.entities.anagrafica.DSVeicoli;
import com.org.sappPT.entities.anagrafica.Rifiuto;
import com.org.sappPT.entities.anagrafica.ScaricoSegnaletica;
import com.org.sappPT.entities.anagrafica.Veicolo;
import com.org.sappPT.entities.anagrafica.VeicoloTrasparenza;

public class ModuloSversamento extends ModuloBase {
    private static final long serialVersionUID = 1000L;
    public static final String tipoModulo = "sversamento";

    @Override
    public String getTipoModulo() {
        return tipoModulo;
    }

    private List<Veicolo> ListaVeicoli;
    private Boolean FotoNonPermesse;
    private List<Rifiuto> rifiutiPericolosi;
    private List<Rifiuto> rifiutiNonPericolosi;
    private Float Chiazza;
    private Float Striscia;
    private Float Detriti;
    private Boolean VeicoliNonPresenti;
    private Boolean VeicoliIgnoti;
    private String ComuneCorpoInLoco;
    private Boolean CorpoInLocoNonPresente;
    private String ComuneCorpoVerbaleIntegrale;
    private String CorpoVerbaleIntegrale;
    private Boolean CorpoVerbaleIntegraleNonPresente;
    private Double LatTermine;
    private Double LngTermine;
    private Float LiquidiUsati;
    private String CasualitaIncidente;
    private Integer IDCasualitaIncidente;
    private DataCAI CAI;
    //New 2016
    private boolean PraticaAnnullataCLO = false;

    private boolean Fase1;
    private boolean EsitoFase1;

    private boolean Fase2;
    private boolean EsitoFase2;

    private boolean Fase3Milano;
    private boolean EsitoFase3Milano;

    private boolean Fase4autCert;

    private boolean FasePratica;
    //AutoCertificazione start
    private String Auto_NomeCognomeOper;
    private String Auto_LuogoNascitaOper;
    private Date Auto_DataNascitaOper;

    private String Auto_NomeCognomeCond;
    private String Auto_TargaCond;
    private String Auto_LuogoIncCond;
    private String Auto_ViaIncCond;
    private Date Auto_DataIncCond;
    //AutoCertificazione

    private String IncidenteGravita;
    private Integer IDIncidenteGravita;

    //DinamicaSinistro start
    private boolean Dom1;
    private boolean EsitoDom1;
    private boolean Dom2;
    private boolean EsitoDom2;
    private boolean Dom3;
    private boolean EsitoDom3;

    private String NomeScarSegn;
    private String CognomeScarSegn;
    private List<ScaricoSegnaletica> scaricoSegnaleticaList= new LinkedList<ScaricoSegnaletica>();
    //DinamicaSinistro end

    //New 2016
    public String getCognomeScarSegn() {
        return CognomeScarSegn;
    }

    public void setCognomeScarSegn(String cognomeScarSegn) {
        CognomeScarSegn = cognomeScarSegn;
    }

    public String getNomeScarSegn() {
        return NomeScarSegn;
    }

    public void setNomeScarSegn(String nomeScarSegn) {
        NomeScarSegn = nomeScarSegn;
    }

    public List<ScaricoSegnaletica> getScaricoSegnaleticaList() {
        return scaricoSegnaleticaList;
    }

    public void setScaricoSegnaleticaList(List<ScaricoSegnaletica> scaricoSegnaleticaList) {
        this.scaricoSegnaleticaList = scaricoSegnaleticaList;
    }

    public Boolean getEsitoDom3() {
        return EsitoDom3;
    }

    public void setEsitoDom3(Boolean esitoDom3) {
        EsitoDom3 = esitoDom3;
    }

    public Boolean getDom3() {
        return Dom3;
    }

    public void setDom3(Boolean dom3) {
        Dom3 = dom3;
    }

    public Boolean getEsitoDom2() {
        return EsitoDom2;
    }

    public void setEsitoDom2(Boolean esitoDom2) {
        EsitoDom2 = esitoDom2;
    }

    public Boolean getDom2() {
        return Dom2;
    }

    public void setDom2(Boolean dom2) {
        Dom2 = dom2;
    }

    public Boolean getEsitoDom1() {
        return EsitoDom1;
    }

    public void setEsitoDom1(Boolean esitoDom1) {
        EsitoDom1 = esitoDom1;
    }

    public Boolean getDom1() {
        return Dom1;
    }

    public void setDom1(Boolean dom1) {
        Dom1 = dom1;
    }

    public String getIncidenteGravita() {
        return IncidenteGravita;
    }

    public void setIncidenteGravita(String incidenteGravita) {
        IncidenteGravita = incidenteGravita;
    }

    public Integer getIDIncidenteGravita() {
        return IDIncidenteGravita;
    }

    public void setIDIncidenteGravita(Integer iDIncidenteGravita) {
        IDIncidenteGravita = iDIncidenteGravita;
    }

    public Date getAuto_DataIncCond() {
        return Auto_DataIncCond;
    }

    public void setAuto_DataIncCond(Date auto_DataIncCond) {
        Auto_DataIncCond = auto_DataIncCond;
    }

    public String getAuto_ViaIncCond() {
        return Auto_ViaIncCond;
    }

    public void setAuto_ViaIncCond(String auto_ViaIncCond) {
        Auto_ViaIncCond = auto_ViaIncCond;
    }

    public String getAuto_LuogoIncCond() {
        return Auto_LuogoIncCond;
    }

    public void setAuto_LuogoIncCond(String auto_LuogoIncCond) {
        Auto_LuogoIncCond = auto_LuogoIncCond;
    }

    public String getAuto_TargaCond() {
        return Auto_TargaCond;
    }

    public void setAuto_TargaCond(String auto_TargaCond) {
        Auto_TargaCond = auto_TargaCond;
    }

    public String getAuto_NomeCognomeCond() {
        return Auto_NomeCognomeCond;
    }

    public void setAuto_NomeCognomeCond(String auto_NomeCognomeCond) {
        Auto_NomeCognomeCond = auto_NomeCognomeCond;
    }

    public Date getAuto_DataNascitaOper() {
        return Auto_DataNascitaOper;
    }

    public void setAuto_DataNascitaOper(Date auto_DataNascitaOper) {
        Auto_DataNascitaOper = auto_DataNascitaOper;
    }

    public String getAuto_LuogoNascitaOper() {
        return Auto_LuogoNascitaOper;
    }

    public void setAuto_LuogoNascitaOper(String auto_LuogoNascitaOper) {
        Auto_LuogoNascitaOper = auto_LuogoNascitaOper;
    }

    public String getAuto_NomeCognomeOper() {
        return Auto_NomeCognomeOper;
    }

    public void setAuto_NomeCognomeOper(String auto_NomeCognomeOper) {
        Auto_NomeCognomeOper = auto_NomeCognomeOper;
    }

    public Boolean getPraticaAnnulataCLO() {
        return PraticaAnnullataCLO;
    }

    public void setPraticaAnnulataCLO(Boolean praticaAnnulataCLO) {
        PraticaAnnullataCLO = praticaAnnulataCLO;
    }

    public Boolean getFase1() {
        return Fase1;
    }

    public void setFase1(Boolean fase1) {
        Fase1 = fase1;
    }

    public Boolean getEsitoFase1() {
        return EsitoFase1;
    }

    public void setEsitoFase1(Boolean Esitofase1) {
        EsitoFase1 = Esitofase1;
    }

    public Boolean getFase2() {
        return Fase2;
    }

    public void setFase2(Boolean fase2) {
        Fase2 = fase2;
    }

    public Boolean getEsitoFase2() {
        return EsitoFase2;
    }

    public void setEsitoFase2(Boolean esitoFase2) {
        EsitoFase2 = esitoFase2;
    }

    public Boolean getFase3Milano() {
        return Fase3Milano;
    }

    public void setFase3Milano(Boolean fase3milano) {
        Fase3Milano = fase3milano;
    }

    public Boolean getEsitoFase3Milano() {
        return EsitoFase3Milano;
    }

    public void setEsitoFase3Milano(Boolean esitoFase3Milano) {
        EsitoFase3Milano = esitoFase3Milano;
    }

    public Boolean getFase4autCert() {
        return Fase4autCert;
    }

    public void setFase4autCert(Boolean fase4autCert) {
        Fase4autCert = fase4autCert;
    }

    public Boolean getFasePratica() {
        return FasePratica;
    }

    public void setFasePratica(Boolean fasePratica) {
        FasePratica = fasePratica;
    }

    public DataCAI getCAI() {
        return CAI;
    }

    public void setCAI(DataCAI cAI) {
        CAI = cAI;
    }

    public Boolean getVeicoliIgnoti() {
        return VeicoliIgnoti;
    }

    public void setVeicoliIgnoti(Boolean veicoliIgnoti) {
        VeicoliIgnoti = veicoliIgnoti;
    }

    public Double getLatTermine() {
        return LatTermine;
    }

    public Boolean getCorpoInLocoNonPresente() {
        return CorpoInLocoNonPresente;
    }

    public void setCorpoInLocoNonPresente(Boolean corpoInLocoNonPresente) {
        CorpoInLocoNonPresente = corpoInLocoNonPresente;
    }

    public Boolean getCorpoVerbaleIntegraleNonPresente() {
        return CorpoVerbaleIntegraleNonPresente;
    }

    public void setCorpoVerbaleIntegraleNonPresente(Boolean corpoVerbaleIntegraleNonPresente) {
        CorpoVerbaleIntegraleNonPresente = corpoVerbaleIntegraleNonPresente;
    }

    public void setLatTermine(Double latTermine) {
        LatTermine = latTermine;
    }

    public Double getLngTermine() {
        return LngTermine;
    }

    public void setLngTermine(Double lngTermine) {
        LngTermine = lngTermine;
    }

    public String getComuneCorpoInLoco() {
        return ComuneCorpoInLoco;
    }

    public void setComuneCorpoInLoco(String comuneCorpoInLoco) {
        ComuneCorpoInLoco = comuneCorpoInLoco;
    }

    public String getComuneCorpoVerbaleIntegrale() {
        return ComuneCorpoVerbaleIntegrale;
    }

    public void setComuneCorpoVerbaleIntegrale(String comuneCorpoVerbaleIntegrale) {
        ComuneCorpoVerbaleIntegrale = comuneCorpoVerbaleIntegrale;
    }

    public String getCorpoVerbaleIntegrale() {
        return CorpoVerbaleIntegrale;
    }

    public void setCorpoVerbaleIntegrale(String corpoVerbaleIntegrale) {
        CorpoVerbaleIntegrale = corpoVerbaleIntegrale;
    }

    public Float getChiazza() {
        return Chiazza;
    }

    public void setChiazza(Float chiazza) {
        Chiazza = chiazza;
    }

    public Float getStriscia() {
        return Striscia;
    }

    public void setStriscia(Float striscia) {
        Striscia = striscia;
    }

    public Float getDetriti() {
        return Detriti;
    }

    public void setDetriti(Float detriti) {
        Detriti = detriti;
    }

    public Float getLiquidiUsati() {
        return LiquidiUsati;
    }

    public void setLiquidiUsati(Float liquidiUsati) {
        LiquidiUsati = liquidiUsati;
    }

    public ModuloSversamento() {
        this.ListaVeicoli = new ArrayList<Veicolo>();
    }

    public List<Rifiuto> getRifiutiPericolosi() {
        return rifiutiPericolosi;
    }

    public void setRifiutiPericolosi(List<Rifiuto> rifiutiPericolosi) {
        this.rifiutiPericolosi = rifiutiPericolosi;
    }

    public List<Rifiuto> getRifiutiNonPericolosi() {
        return rifiutiNonPericolosi;
    }

    public void setRifiutiNonPericolosi(List<Rifiuto> rifiutiNonPericolosi) {
        this.rifiutiNonPericolosi = rifiutiNonPericolosi;
    }

    public Boolean getFotoNonPermesse() {
        return FotoNonPermesse;
    }

    public void setFotoNonPermesse(Boolean fotoNonPermesse) {
        FotoNonPermesse = fotoNonPermesse;
    }

    public Boolean getVeicoliNonPresenti() {
        return VeicoliNonPresenti;
    }

    public void setVeicoliNonPresenti(Boolean veicoliNonPresenti) {
        VeicoliNonPresenti = veicoliNonPresenti;
    }

    public List<Veicolo> getListaVeicoli() {
        return ListaVeicoli;
    }

    public void setListaVeicoli(List<Veicolo> listaVeicoli) {
        ListaVeicoli = listaVeicoli;
    }

    @Override
    public void fillObject(SoapObject response) {
        super.fillObject(response);
        if (response.hasProperty("ListaVeicoli")) {

            Vector nds = (Vector) response.getProperty("ListaVeicoli");
            for (int i = 0; i < nds.size(); i++) {
                Veicolo obj = new Veicolo();
                obj.fillObject((SoapObject) nds.get(i));
                this.getListaVeicoli().add(obj);
            }
        }
    }

    @Override
    public ModuloBase createModuleFromModule(String className)
            throws ClassNotFoundException, InstantiationException,
            IllegalAccessException {
        ModuloBase modulo = null;
        modulo = (ModuloBase) super.createModuleFromModule(className);
        if (modulo instanceof ModuloSversamento) {
            ((ModuloSversamento) modulo).setFotoNonPermesse(this.getFotoNonPermesse());
            ((ModuloSversamento) modulo).setInfrastruttureDanneggiate(this.getInfrastruttureDanneggiate());
            ((ModuloSversamento) modulo).setVeicoliNonPresenti(this.getVeicoliNonPresenti());
            ((ModuloSversamento) modulo).setRifiutiNonPericolosi(new ArrayList<Rifiuto>());
            ((ModuloSversamento) modulo).setRifiutiPericolosi(new ArrayList<Rifiuto>());
            for (int i = 0; i < this.getRifiutiNonPericolosi().size(); i++) {
                Rifiuto rf = new Rifiuto();
                rf.setIDRifiuto(this.getRifiutiNonPericolosi().get(i).getIDRifiuto());
                rf.setDescrizioneRifiuto(this.getRifiutiNonPericolosi().get(i).getDescrizioneRifiuto());
                rf.setQuantita(this.getRifiutiNonPericolosi().get(i).getQuantita());
                ((ModuloSversamento) modulo).getRifiutiNonPericolosi().add(rf);
            }
            for (int i = 0; i < this.getRifiutiPericolosi().size(); i++) {
                Rifiuto rf = new Rifiuto();
                rf.setIDRifiuto(this.getRifiutiPericolosi().get(i).getIDRifiuto());
                rf.setDescrizioneRifiuto(this.getRifiutiPericolosi().get(i).getDescrizioneRifiuto());
                rf.setQuantita(this.getRifiutiPericolosi().get(i).getQuantita());
                ((ModuloSversamento) modulo).getRifiutiPericolosi().add(rf);
            }
            ((ModuloSversamento) modulo).setChiazza(this.getChiazza());
            ((ModuloSversamento) modulo).setStriscia(this.getStriscia());
            ((ModuloSversamento) modulo).setDetriti(this.getDetriti());
            ((ModuloSversamento) modulo).setLiquidiUsati(this.getLiquidiUsati());
        }
        List<Veicolo> lista = this.getListaVeicoli();
        if (modulo instanceof ModuloSversamento)
            ((ModuloSversamento) modulo).setListaVeicoli(new ArrayList<Veicolo>());
        else
            ((ModuloTrasparenza) modulo).setListaVeicoliTrasparenza(new ArrayList<VeicoloTrasparenza>());
        for (int i = 0; i < lista.size(); i++) {
            if (modulo instanceof ModuloSversamento)
                ((ModuloSversamento) modulo).getListaVeicoli().add(lista.get(i).clona());
            else {
                VeicoloTrasparenza vt = new VeicoloTrasparenza();
                vt.setVeicolo(lista.get(i).clona());
                ((ModuloTrasparenza) modulo).getListaVeicoliTrasparenza().add(vt);
            }
        }
        return modulo;
    }

    public String getCasualitaIncidente() {
        return CasualitaIncidente;
    }

    public void setCasualitaIncidente(String casualitaIncidente) {
        CasualitaIncidente = casualitaIncidente;
    }

    public Integer getIDCasualitaIncidente() {
        return IDCasualitaIncidente;
    }

    public void setIDCasualitaIncidente(Integer iDCasualitaIncidente) {
        IDCasualitaIncidente = iDCasualitaIncidente;
    }
}