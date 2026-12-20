package com.org.sappPT.system;

import java.util.Date;
import com.org.sappPT.entities.anagrafica.Operatore;
import android.app.Application;

public class MySecurityApp extends Application {
	private String securityToken;
	private Integer idUtente;
	private Operatore operatore;
	private Date dataSecurityToken;
	private boolean appIsUpgrade;
	private boolean gpsEnabled;
	private boolean OperatoreMilano;

	public boolean isOperatoreMilano() {
		return OperatoreMilano;
	}
	public void setOperatoreMilano(boolean operatoreMilano) {
		this.OperatoreMilano = operatoreMilano;
	}

	public boolean isGpsEnabled() {
		return gpsEnabled;
	}
	public void setGpsEnabled(boolean gpsEnabled) {
		this.gpsEnabled = gpsEnabled;
	}

	public boolean isAppIsUpgrade() {
		return appIsUpgrade;
	}
	public void setAppIsUpgrade(boolean appIsUpgrade) {
		this.appIsUpgrade = appIsUpgrade;
	}

	public Date getDataSecurityToken() {
		return dataSecurityToken;
	}
	public void setDataSecurityToken(Date dataSecurityToken) {
		this.dataSecurityToken = dataSecurityToken;
	}

	public Integer getIdUtente() {
		return idUtente;
	}
	public void setIdUtente(Integer idUtente) {
		this.idUtente = idUtente;
	}

	public Operatore getOperatore() {
		return operatore;
	}
	public void setOperatore(Operatore operatore) {
		this.operatore = operatore;
	}

	public String getSecurityToken(){
	    return securityToken;
	}
	public void setSecurityToken(String s){
		securityToken = s;
	}
}