package com.org.sappPT.utils;

import java.security.MessageDigest;

public class Utility {
	
	   public static String MD5Hash(String password)
	   {
		   String result="";
		   
	       try {
	    	   
	           // Create MD5 Hash
	           MessageDigest digest = java.security.MessageDigest.getInstance("MD5");
	           digest.update(password.getBytes());
	           byte messageDigest[] = digest.digest();
	     
	           StringBuffer MD5Hash = new StringBuffer();
	           for (int i = 0; i < messageDigest.length; i++)
	           {
	               String h = Integer.toHexString(0xFF & messageDigest[i]);
	               while (h.length() < 2)
	                   h = "0" + h;
	               MD5Hash.append(h);
	           }
	                 
	           //result.setText("MD5 hash generated is: " + " " + MD5Hash);
	           result = "" + MD5Hash;
	            
	           } 
	           catch (Exception e) 
	           {
	           e.printStackTrace();
	           }
	       return result;
	        
	   }
}


