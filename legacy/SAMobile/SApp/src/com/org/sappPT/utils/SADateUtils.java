package com.org.sappPT.utils;

import java.text.SimpleDateFormat;
import java.util.Calendar;
import java.util.Date;
import java.util.TimeZone;

import android.content.ContentResolver;
import android.content.res.Configuration;
import android.provider.Settings;

public class SADateUtils {

	public static String dateToTimeZoneFormattedString( Date date, TimeZone timeZone ) {
		try {
			final SimpleDateFormat simpleDateFormat = new SimpleDateFormat("yyyy-MM-dd HH:mm:ss");
			simpleDateFormat.setTimeZone(timeZone);
			return simpleDateFormat.format(date);
		}
		catch( Exception e ) {
			return "";
		}
		
	}
	
	public static Date dateToTimeZoneDate( Date date, TimeZone timeZone ) {
		try {
			final SimpleDateFormat simpleDateFormat = new SimpleDateFormat("yyyy-MM-dd HH:mm:ss");
			simpleDateFormat.setTimeZone(timeZone);
			String dt=simpleDateFormat.format(date);
			return simpleDateFormat.parse(dt);
		}
		catch( Exception e ) {
			return null;
		}
		
	}
	
	public static TimeZone getTimeZone( ContentResolver contentResolver ) {
		
		try {
			Configuration userConfig = new Configuration();
			Settings.System.getConfiguration( contentResolver , userConfig );
			Calendar calendar = Calendar.getInstance( userConfig.locale );
			calendar.getTime();
			return calendar.getTimeZone();
		}
		catch( Exception e ) {
			return TimeZone.getDefault();
		}
		
	}
	
}