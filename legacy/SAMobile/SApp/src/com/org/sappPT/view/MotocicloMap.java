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

public class MotocicloMap extends TipoMezzoMap {
	

	Paint paint2 = new Paint();

	public MotocicloMap(Context context, ElementiDialog d){
    	super(context,d);
		creaPunti();
		setWillNotDraw(false);
	}

	public MotocicloMap(Context context) {
		super(context);
		creaPunti();
		setWillNotDraw(false);

		// Arrays.sort(points);
	}

	private void creaPunti() {
		points = new Point[40];
		paint1=new Paint();
		paint1.setColor(Color.RED);
		paint2.setColor(Color.BLUE);
		paint1.setStyle(Paint.Style.STROKE);
		paint1.setStrokeWidth(3);
		Resources res = getContext().getResources();
		int id = R.drawable.motociclo;
		this.mBitmapFromSdcard = BitmapFactory.decodeResource(res, id);
		Resources r = getResources();
		/*
		 * for (int i = 0; i < points.length; i++) { points[i] = new Point();
		 * points[i].x = (float) (Math.random() * 320); points[i].y = (float)
		 * (Math.random() * 480); }
		 */
		// float density = context.getResources().getDisplayMetrics().density;

		Point p = new Point();
		p = new Point();
		p.x = 20;
		p.y = 640;
		points[0] = p;

		p = new Point();
		p.x = 77;
		p.y = 640;
		points[1] = p;

		p = new Point();
		p.x = 126;
		p.y = 640;
		points[2] = p;

		p = new Point();
		p.x = 182;
		p.y = 640;
		points[3] = p;

		p = new Point();
		p.x = 231;
		p.y = 640;
		points[4] = p;
		
		p = new Point();
		p.x = 284;
		p.y = 640;
		points[5] = p;

		p = new Point();
		p.x = 347;
		p.y = 640;
		points[6] = p;
        //--
		p = new Point();
		p.x = 400;
		p.y = 453;
		points[7] = p;

		p = new Point();
		p.x = 400;
		p.y = 391;
		points[8] = p;
		
		p = new Point();
		p.x = 400;
		p.y = 328;
		points[9] = p;

		p = new Point();
		p.x = 400;
		p.y = 281;
		points[10] = p;

		p = new Point();
		p.x = 400;
		p.y = 230;
		points[11] = p;

		p = new Point();
		p.x = 400;
		p.y = 179;
		points[12] = p;
		//---
		p = new Point();
		p.x = 245;
		p.y = 16;
		points[13] = p;

		p = new Point();
		p.x = 173;
		p.y = 16;
		points[14] = p;
		
		p = new Point();
		p.x = 123;
		p.y = 16;
		points[15] = p;

		p = new Point();
		p.x = 70;
		p.y = 16;
		points[16] = p;
		//--
		p = new Point();
		p.x = 14;
		p.y = 101;
		points[17] = p;

		p = new Point();
		p.x = 14;
		p.y = 149;
		points[18] = p;

		p = new Point();
		p.x = 14;
		p.y = 200;
		points[19] = p;
		
		p = new Point();
		p.x = 14;
		p.y = 247;
		points[20] = p;
		
		p = new Point();
		p.x = 14;
		p.y = 302;
		points[21] = p;

		p = new Point();
		p.x = 14;
		p.y = 360;
		points[22] = p;

		p = new Point();
		p.x = 14;
		p.y = 402;
		points[23] = p;
        //--
		p = new Point();
		p.x = 507;
		p.y = 16;
		points[24] = p;

		p = new Point();
		p.x = 568;
		p.y = 16;
		points[25] = p;

		p = new Point();
		p.x = 624;
		p.y = 16;
		points[26] = p;

		p = new Point();
		p.x = 677;
		p.y = 16;
		points[27] = p;

		p = new Point();
		p.x = 732;
		p.y = 16;
		points[28] = p;
		//--
		p = new Point();
		p.x = 846;
		p.y = 237;
		points[29] = p;

		p = new Point();
		p.x = 846;
		p.y = 317;
		points[30] = p;

		p = new Point();
		p.x = 846;
		p.y = 371;
		points[31] = p;

		p = new Point();
		p.x = 846;
		p.y = 420;
		points[32] = p;
		//--
		p = new Point();
		p.x = 704;
		p.y = 640;
		points[33] = p;

		p = new Point();
		p.x = 649;
		p.y = 640;
		points[34] = p;

		p = new Point();
		p.x = 590;
		p.y = 640;
		points[35] = p;
		//--
		p = new Point();
		p.x = 498;
		p.y = 445;
		points[36] = p;

		p = new Point();
		p.x = 498;
		p.y = 330;
		points[37] = p;
		
		p = new Point();
		p.x = 498;
		p.y = 281;
		points[38] = p;

		p = new Point();
		p.x = 498;
		p.y = 238;
		points[39] = p;
	}
}
