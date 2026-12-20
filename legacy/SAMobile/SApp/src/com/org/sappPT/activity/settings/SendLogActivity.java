package com.org.sappPT.activity.settings;

import java.io.File;
import java.text.SimpleDateFormat;
import java.util.Date;

import android.content.Intent;
import android.net.Uri;
import android.os.Bundle;
import android.os.Environment;
import android.widget.Toast;

import com.org.sappPT.activity.BaseActivity;

public class SendLogActivity extends BaseActivity {
    @Override
    protected void onCreate(Bundle savedInstanceState) {
        super.onCreate(savedInstanceState);
        Intent intent = new Intent(Intent.ACTION_SEND);
        intent.setType("text/plain");
        intent.putExtra(Intent.EXTRA_EMAIL, new String[]{"luca.didonato@gmail.com"});
        intent.putExtra(Intent.EXTRA_SUBJECT, "subject here");
        intent.putExtra(Intent.EXTRA_TEXT, "body text");
        File root = Environment.getExternalStorageDirectory();
        File dir = new File(Environment.getExternalStorageDirectory().getPath() + "/sappandroidCLOPT/log");
        SimpleDateFormat sdf = new SimpleDateFormat("yyyy_MM_dd");
        File file = new File(dir, "log_" + sdf.format(new Date()) + ".log");
        if (!file.exists() || !file.canRead()) {
            Toast.makeText(this, "Attachment Error", Toast.LENGTH_SHORT).show();
            finish();
            return;
        }
        try {
        Uri uri = Uri.fromFile(file);
        intent.putExtra(Intent.EXTRA_STREAM, uri);
        intent.addFlags(Intent.FLAG_GRANT_READ_URI_PERMISSION | Intent.FLAG_GRANT_WRITE_URI_PERMISSION);
        startActivity(Intent.createChooser(intent, "Send email..."));
        } catch (IllegalArgumentException e) {
            e.printStackTrace();
        }
    }

}
