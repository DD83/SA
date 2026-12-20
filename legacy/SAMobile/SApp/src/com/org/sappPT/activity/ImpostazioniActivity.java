package com.org.sappPT.activity;

import java.util.ArrayList;
import java.util.List;

import com.org.sappPT.R;
import com.org.sappPT.list.adapter.TextIconArrayAdapter;
import com.org.sappPT.list.item.TextIconItem;

import android.content.Intent;
import android.content.pm.PackageManager;
import android.content.pm.ResolveInfo;
import android.graphics.Bitmap;
import android.graphics.drawable.BitmapDrawable;
import android.graphics.drawable.Drawable;
import android.os.Bundle;
import android.view.View;
import android.widget.AdapterView;
import android.widget.GridView;
import android.widget.AdapterView.OnItemClickListener;

public class ImpostazioniActivity extends BaseActivity implements OnItemClickListener {

    private GridView gv1;
    TextIconArrayAdapter ada1 = null;

    @Override
    public void onCreate(Bundle savedInstanceState) {

        super.onCreate(savedInstanceState);
        setContentView(R.layout.activity_menu);
        gv1 = (GridView) findViewById(R.id.gvMenu);
        ada1 = new TextIconArrayAdapter(ImpostazioniActivity.this, R.layout.list_item_text_icon, querySampleActivities());
        gv1.setAdapter(ada1);
        gv1.setOnItemClickListener(this);

    }

    @Override
    public void onItemClick(AdapterView<?> arg0, View arg1, int position, long id) {
        TextIconItem info = (TextIconItem) ada1.getItem(position);
        startActivity(info.intent);

    }

    protected List<TextIconItem> querySampleActivities() {
        Intent intent = new Intent(Intent.ACTION_MAIN, null);
        intent.setPackage(getPackageName());
        intent.addCategory(Intent.CATEGORY_INFO);

        PackageManager pm = getPackageManager();
        List<ResolveInfo> infos = pm.queryIntentActivities(intent, 0);

        ArrayList<TextIconItem> samples = new ArrayList<TextIconItem>();

        final int count = infos.size();
        for (int i = 0; i < count; i++) {
            final ResolveInfo info = infos.get(i);
            final CharSequence labelSeq = info.loadLabel(pm);
            String label = labelSeq != null ? labelSeq.toString() : info.activityInfo.name;
            Drawable dw = info.loadIcon(pm);
            Bitmap bitmap = ((BitmapDrawable) dw).getBitmap();
            Intent target = new Intent();
            target.setClassName(info.activityInfo.applicationInfo.packageName, info.activityInfo.name);
            TextIconItem sample = new TextIconItem(label, bitmap, target);
            samples.add(sample);
        }
        return samples;
    }
}