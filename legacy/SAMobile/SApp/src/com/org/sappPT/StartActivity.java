package com.org.sappPT;

import com.org.sappPT.view.ImageMap;

import android.os.Bundle;
import android.app.Activity;

public class StartActivity extends Activity {
    ImageMap mImageMap;

    @Override
    public void onCreate(Bundle savedInstanceState) {
        super.onCreate(savedInstanceState);
        setContentView(R.layout.tipomezzo_map);

        // find the image map in the view
        mImageMap = (ImageMap) findViewById(R.id.map);
        mImageMap.scaleBitmap(1300, 1000);
        // add a click handler to react when areas are tapped
        mImageMap.addOnImageMapClickedHandler(new ImageMap.OnImageMapClickedHandler() {
            @Override
            public void onImageMapClicked(int id) {
                // when the area is tapped, show the name in a
                // text bubble
                mImageMap.showBubble(id);
            }

            @Override
            public void onBubbleClicked(int id) {
                // react to info bubble for area being tapped
            }
        });
    }
}