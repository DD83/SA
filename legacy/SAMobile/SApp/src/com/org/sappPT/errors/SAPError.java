package com.org.sappPT.errors;

import java.util.HashMap;
import java.util.Map;

public class SAPError {
	public enum TipiErrori {
		NOT_FOUND(101),
		MISALIGNED_SECURITYTOKEN(2),
		GENERIC_ERROR(103),
		CONNECTION_ERROR(104),
        SQL_ERROR(105),
        OUT_OF_BOUND(106),
        PERMISSION_ERROR(107),
        IRREGULAR_PROPERTY(108),
        REQUIRED_PROPERTY(109),
        CAST(110),
        EXPIRED_TOKEN(111),
        BAD_REQUEST(112),
        REQUIRED_FIELD(201),
        IRREGULAR_FIELD(202),
        GENERIC_FORM_ERROR(203),
        DUPLICATE_ERROR(204),
        CONCURRENCY_ERROR(205);
		   private int value;
		   private TipiErrori(int value) {
		      this.value = value;
		   }
		   public int getValue() {
		      return value;
		   }
		   private static Map<Integer, TipiErrori> codeToStatusMapping;
		   public static TipiErrori getTipoErrore(int i) {
		        if (codeToStatusMapping == null) {
		            initMapping();
		        }
		        TipiErrori result = null;
		        for (TipiErrori s : values()) {
		            result = codeToStatusMapping.get(i);
		        }
		        return result;
		    }
		   
		   private static void initMapping() {
		        codeToStatusMapping = new HashMap<Integer, TipiErrori>();
		        for (TipiErrori s : values()) {
		            codeToStatusMapping.put(s.value, s);
		        }
		    }
		}
	
	public SAPError(String errore,TipiErrori tipoErrore){
		this.TipoErrore=tipoErrore;
		this.Errore=errore;
	}
	
	
	private TipiErrori TipoErrore;
	private String Errore;
	
	
	public String getErrore() {
		return Errore;
	}

	public void setErrore(String errore) {
		Errore = errore;
	}

	public TipiErrori getTipoErrore() {
		return TipoErrore;
	}

	public void setTipoErrore(TipiErrori tipoErrore) {
		TipoErrore = tipoErrore;
	}
}
