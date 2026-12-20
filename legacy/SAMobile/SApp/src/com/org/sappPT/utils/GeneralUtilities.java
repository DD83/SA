package com.org.sappPT.utils;

public class GeneralUtilities {
	public static boolean nullOrEmpty(String valore){
		boolean value=(valore==null || valore.trim().equals(""));
		return value;
	}

}
