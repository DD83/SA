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

public class AutomobileMap extends TipoMezzoMap {
	

	Paint paint2 = new Paint();

	public AutomobileMap(Context context, ElementiDialog d){
    	super(context,d);
		creaPunti();
		setWillNotDraw(false);
	}

	public AutomobileMap(Context context) {
		super(context);
		creaPunti();
		setWillNotDraw(false);

		// Arrays.sort(points);
	}

	private void creaPunti() {
		points = new Point[39];
		paint1=new Paint();
		paint1.setColor(Color.RED);
		paint2.setColor(Color.BLUE);
		paint1.setStyle(Paint.Style.STROKE);
		paint1.setStrokeWidth(3);
		Resources res = getContext().getResources();
		int id = R.drawable.automobile;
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
		p.x = 17;
		p.y = 193;
		points[0] = p;

		p = new Point();
		p.x = 17;
		p.y = 287;
		points[1] = p;

		p = new Point();
		p.x = 17;
		p.y = 373;
		points[2] = p;
		
		p = new Point();
		p.x = 17;
		p.y = 478;
		points[3] = p;
		// --
		p = new Point();
		p.x = 219;
		p.y = 637;
		points[4] = p;
		
		p = new Point();
		p.x = 275;
		p.y = 637;
		points[5] = p;

		p = new Point();
		p.x = 331;
		p.y = 637;
		points[6] = p;

		p = new Point();
		p.x = 384;
		p.y = 637;
		points[7] = p;

		p = new Point();
		p.x = 431;
		p.y = 637;
		points[8] = p;
		
		p = new Point();
		p.x = 478;
		p.y = 637;
		points[9] = p;

		p = new Point();
		p.x = 523;
		p.y = 637;
		points[10] = p;

		p = new Point();
		p.x = 573;
		p.y = 637;
		points[11] = p;

		p = new Point();
		p.x = 624;
		p.y = 637;
		points[12] = p;

		p = new Point();
		p.x = 678;
		p.y = 637;
		points[13] = p;
		// --
		p = new Point();
		p.x = 776;
		p.y = 577;
		points[14] = p;
		
		p = new Point();
		p.x = 776;
		p.y = 510;
		points[15] = p;
		//--
		p = new Point();
		p.x = 875;
		p.y = 497;
		points[16] = p;
		
		p = new Point();
		p.x = 932;
		p.y = 417;
		points[17] = p;
		//---central---
		p = new Point();
		p.x = 932;
		p.y = 331;
		points[18] = p;

		p = new Point();
		p.x = 932;
		p.y = 252;
		points[19] = p;
		
		p = new Point();
		p.x = 875;
		p.y = 164;
		points[20] = p;
		//---
		p = new Point();
		p.x = 776;
		p.y = 143;
		points[21] = p;

		p = new Point();
		p.x = 776;
		p.y = 83;
		points[22] = p;
		//--
		p = new Point();
		p.x = 677;
		p.y = 19;
		points[23] = p;

		p = new Point();
		p.x = 627;
		p.y = 19;
		points[24] = p;

		p = new Point();
		p.x = 573;
		p.y = 19;
		points[25] = p;

		p = new Point();
		p.x = 524;
		p.y = 19;
		points[26] = p;

		p = new Point();
		p.x = 477;
		p.y = 19;
		points[27] = p;

		p = new Point();
		p.x = 432;
		p.y = 19;
		points[28] = p;

		p = new Point();
		p.x = 386;
		p.y = 19;
		points[29] = p;

		p = new Point();
		p.x = 331;
		p.y = 19;
		points[30] = p;
		
		p = new Point();
		p.x = 276;
		p.y = 19;
		points[31] = p;

		p = new Point();
		p.x = 218;
		p.y = 19;
		points[32] = p;
		//---

		p = new Point();
		p.x = 309;
		p.y = 327;
		points[33] = p;
		
		p = new Point();
		p.x = 412;
		p.y = 327;
		points[34] = p;
		
		p = new Point();
		p.x = 480;
		p.y = 327;
		points[35] = p;
		
		p = new Point();
		p.x = 563;
		p.y = 327;
		points[36] = p;
		
		p = new Point();
		p.x = 632;
		p.y = 327;
		points[37] = p;
		
		p = new Point();
		p.x = 687;
		p.y = 327;
		points[38] = p;
	}	
}
