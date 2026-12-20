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

public class AutocarroMap extends TipoMezzoMap {
	
	Paint paint2 = new Paint();
	

	public AutocarroMap(Context context, ElementiDialog d){
    	super(context,d);
		creaPunti();
		setWillNotDraw(false);
	}

	public AutocarroMap(Context context) {
		super(context);
		creaPunti();
		setWillNotDraw(false);

		// Arrays.sort(points);
	}

	private void creaPunti() {
		 paint1 = new Paint();
		 points = new Point[44];
		paint1.setColor(Color.RED);
		paint2.setColor(Color.BLUE);
		paint1.setStyle(Paint.Style.STROKE);
		paint1.setStrokeWidth(3);
		Resources res = getContext().getResources();
		int id = R.drawable.autocarro;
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
		p.x = 16;
		p.y = 259;
		points[0] = p;

		p = new Point();
		p.x = 16;
		p.y = 330;
		points[1] = p;

		p = new Point();
		p.x = 16;
		p.y = 398;
		points[2] = p;
		// --
		p = new Point();
		p.x = 60;
		p.y = 459;
		points[3] = p;
		// --
		p = new Point();
		p.x = 207;
		p.y = 588;
		points[4] = p;
		// --
		p = new Point();
		p.x = 301;
		p.y = 638;
		points[5] = p;

		p = new Point();
		p.x = 381;
		p.y = 638;
		points[6] = p;

		p = new Point();
		p.x = 442;
		p.y = 638;
		points[7] = p;

		p = new Point();
		p.x = 504;
		p.y = 638;
		points[8] = p;
		
		p = new Point();
		p.x = 616;
		p.y = 638;
		points[9] = p;

		p = new Point();
		p.x = 716;
		p.y = 638;
		points[10] = p;

		p = new Point();
		p.x = 811;
		p.y = 638;
		points[11] = p;

		p = new Point();
		p.x = 897;
		p.y = 638;
		points[12] = p;

		p = new Point();
		p.x =667;
		p.y = 470;
		points[13] = p;

		p = new Point();
		p.x = 979;
		p.y = 638;
		points[14] = p;
		//-
		p = new Point();
		p.x = 1048;
		p.y = 473;
		points[15] = p;

		p = new Point();
		p.x = 1216;
		p.y = 425;
		points[16] = p;
		
		p = new Point();
		p.x = 1216;
		p.y = 336;
		points[17] = p;

		p = new Point();
		p.x = 1216;
		p.y = 248;
		points[18] = p;

		p = new Point();
		p.x = 1048;
		p.y = 183;
		points[19] = p;
		// -
		p = new Point();
		p.x = 1047;
		p.y = 298;
		points[20] = p;
		
		p = new Point();
		p.x = 1047;
		p.y = 368;
		points[21] = p;

		p = new Point();
		p.x = 667;
		p.y = 330;
		points[22] = p;

		p = new Point();
		p.x = 995;
		p.y = 14;
		points[23] = p;

		p = new Point();
		p.x = 903;
		p.y = 14;
		points[24] = p;

		p = new Point();
		p.x = 809;
		p.y = 14;
		points[25] = p;

		p = new Point();
		p.x = 719;
		p.y = 14;
		points[26] = p;

		// _________
		p = new Point();
		p.x = 670;
		p.y = 189;
		points[27] = p;
		//--
		p = new Point();
		p.x = 632;
		p.y = 14;
		points[28] = p;

		p = new Point();
		p.x = 515;
		p.y = 14;
		points[29] = p;

		p = new Point();
		p.x = 451;
		p.y = 14;
		points[30] = p;

		p = new Point();
		p.x = 390;
		p.y = 14;
		points[31] = p;

		p = new Point();
		p.x = 314;
		p.y = 14;
		points[32] = p;
		//---
		p = new Point();
		p.x = 211;
		p.y = 58;
		points[33] = p;

		p = new Point();
		p.x = 209;
		p.y = 180;
		points[34] = p;

		// -
		p = new Point();
		p.x = 304;
		p.y = 333;
		points[35] = p;

		p = new Point();
		p.x = 94;
		p.y = 194;
		points[36] = p;

		p = new Point();
		p.x = 174;
		p.y = 328;
		points[37] = p;
		
		p = new Point();
		p.x = 234;
		p.y = 445;
		points[38] = p;

		p = new Point();
		p.x = 212;
		p.y = 496;
		points[39] = p;

		p = new Point();
		p.x = 169;
		p.y = 230;
		points[40] = p;

		p = new Point();
		p.x = 169;
		p.y = 442;
		points[41] = p;

		p = new Point();
		p.x = 242;
		p.y = 638;
		points[42] = p;
		
		p = new Point();
		p.x = 261;
		p.y = 14;
		points[43] = p;
	}

	
}
