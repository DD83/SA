package com.org.sappPT.entities;

import java.util.Date;

public class Coordinata {
	private int ID;
	public int getID() {
		return ID;
	}
	public void setID(int iD) {
		ID = iD;
	}
	private Double Latitudine;
	private Double Longitudine;
	private Date Data;
	private Boolean Send;
	public Boolean getSend() {
		return Send;
	}
	public void setSend(Boolean send) {
		Send = send;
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
	public Date getData() {
		return Data;
	}
	public void setData(Date data) {
		Data = data;
	}
	

}
