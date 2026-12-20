package com.org.sappPT.view;

import com.org.sappPT.R;
import com.org.sappPT.R.drawable;
import com.org.sappPT.activity.moduli.ElementiDialog;

import android.content.Context;
import android.content.res.Resources;
import android.graphics.BitmapFactory;
import android.graphics.Canvas;
import android.graphics.Color;
import android.graphics.Paint;
import android.util.AttributeSet;
import android.util.TypedValue;
import android.view.MotionEvent;
import android.widget.Toast;

public class BiciclettaMap extends TipoMezzoMap {
	
	public BiciclettaMap(Context context, ElementiDialog d){
    	super(context,d);
		creaPunti();
		setWillNotDraw(false);
	}

	public BiciclettaMap(Context context) {
		super(context);
		creaPunti();
		setWillNotDraw(false);

		// Arrays.sort(points);
	}

	private void creaPunti() {
		points = new Point[6];
		paint1 = new Paint();
		paint1.setColor(Color.RED);
		paint1.setStyle(Paint.Style.STROKE);
		paint1.setStrokeWidth(3);
		Resources res = getContext().getResources();
		int id = R.drawable.bicicletta;
		this.mBitmapFromSdcard = BitmapFactory.decodeResource(res, id);
		Point p = new Point();
		p = new Point();
		p.x = 27;
		p.y = 48;
		points[0] = p;

		p = new Point();
		p.x = 27;
		p.y = 202;
		points[1] = p;

		p = new Point();
		p.x = 446;
		p.y = 627;
		points[2] = p;

		p = new Point();
		p.x = 641;
		p.y = 627;
		points[3] = p;

		p = new Point();
		p.x = 1020;
		p.y = 204;
		points[4] = p;

		p = new Point();
		p.x = 1020;
		p.y = 50;
		points[5] = p;
	}	
}
