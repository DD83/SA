package com.org.sappPT.fragment;

import java.util.Calendar;
import com.org.sappPT.R;

import android.app.DialogFragment;
import android.app.Dialog;
import android.os.Bundle;
import android.text.format.DateFormat;
import android.widget.TextView;
import android.widget.TimePicker;
import android.app.TimePickerDialog;

public class TimePickerFragment extends DialogFragment
implements TimePickerDialog.OnTimeSetListener {

	@Override
	public Dialog onCreateDialog(Bundle savedInstanceState) {
		// Use the current time as the default values for the picker
		final Calendar c = Calendar.getInstance();
		int hour = c.get(Calendar.HOUR_OF_DAY);
		int minute = c.get(Calendar.MINUTE);
		
		// Create a new instance of TimePickerDialog and return it
		return new TimePickerDialog(getActivity(), this, hour, minute,
		DateFormat.is24HourFormat(getActivity()));
	}
	
	public void onTimeSet(TimePicker view, int hourOfDay, int minute) {
	// Do something with the time chosen by the user
		StringBuilder task = new StringBuilder();
		task.append(hourOfDay);
		task.append(":");
		task.append(minute);
		String x=task.toString();
		
		TextView mDateDisplay = (TextView) getActivity().findViewById(R.id.orarioDisplay);
		mDateDisplay.setText(x);
	}
}