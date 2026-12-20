package com.org.sappPT.fragment;

import android.app.DatePickerDialog;
import android.app.Dialog;
import android.app.DialogFragment;
import android.os.Bundle;
import android.widget.DatePicker;
import android.widget.TextView;

import java.util.Calendar;

import com.org.sappPT.R;

public class DatePickerFragment extends DialogFragment
        implements DatePickerDialog.OnDateSetListener {

    @Override
    public Dialog onCreateDialog(Bundle savedInstanceState) {
        // Use the current date as the default date in the picker
        final Calendar c = Calendar.getInstance();
        int year = c.get(Calendar.YEAR);
        int month = c.get(Calendar.MONTH);
        int day = c.get(Calendar.DAY_OF_MONTH);

        // Create a new instance of DatePickerDialog and return it
        return new DatePickerDialog(getActivity(), this, year, month, day);
    }

    public void onDateSet(DatePicker view, int year, int month, int day) {
        // Do something with the date chosen by the user
        StringBuilder task = new StringBuilder();
        task.append(day);
        task.append("/");
        task.append(month + 1);
        task.append("/");
        task.append(year);
        String x = task.toString();

        String myTag = this.getTag().toString();
        if ("datePicker".equals(myTag)) {
            TextView mDateDisplay = (TextView) getActivity().findViewById(R.id.dateDisplay);
            mDateDisplay.setText(x);
        } else if ("datePickerNascita".equals(myTag)) {
            TextView mDateDisplayN = (TextView) getActivity().findViewById(R.id.dateDisplayNascita);
            mDateDisplayN.setText(x);
        } else if ("datePickerIncidente".equals(myTag)) {
            TextView mDateDisplayI = (TextView) getActivity().findViewById(R.id.dateDisplayIncidente);
            mDateDisplayI.setText(x);
        }
    }
}