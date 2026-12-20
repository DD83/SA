package com.org.sappPT.utils;

import java.lang.reflect.Type;
import java.util.Date;

import com.google.gson.Gson;
import com.google.gson.GsonBuilder;
import com.google.gson.JsonElement;
import com.google.gson.JsonPrimitive;
import com.google.gson.JsonSerializationContext;
import com.google.gson.JsonSerializer;

public class JSonBuilder {
	protected static Gson gson = new GsonBuilder()
	.registerTypeAdapter(Date.class, new JsonSerializer<Date>(){
	public JsonElement serialize(Date date, Type type, JsonSerializationContext context) {
	return new JsonPrimitive("/Date(" + date.getTime() + "+0100)/");
	}
	}).create();
	
	public static String toJson(Object txt){
		try{
			return	gson.toJson(txt);
		}catch (Exception e) {
			SALogger.log("JSonBuilder", e.getMessage());
			return "";
		}
		
	}

}
