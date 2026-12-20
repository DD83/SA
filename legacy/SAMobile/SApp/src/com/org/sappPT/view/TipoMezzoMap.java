package com.org.sappPT.view;


import com.org.sappPT.activity.moduli.ElementiDialog;

import android.content.Context;
import android.graphics.Bitmap;
import android.graphics.Canvas;
import android.graphics.Paint;
import android.util.AttributeSet;
import android.view.MotionEvent;
import android.view.View;
import android.widget.Toast;

public class TipoMezzoMap extends View {
	Paint paint1 = null;
	 protected  Bitmap mBitmapFromSdcard=null;
	 Point[] points;
	 ElementiDialog dialog;
	 public TipoMezzoMap(Context context, ElementiDialog d){
	    	super(context);
	    	this.dialog=d;
	    }
	public TipoMezzoMap(Context context) {
		super(context);
	}
	
	@Override
	protected void onDraw(Canvas canvas) {
		if (mBitmapFromSdcard != null) {
			canvas.drawBitmap(mBitmapFromSdcard, 0, 0, null);
		}
		for (int i = 0; i < points.length; i++) {
			canvas.drawCircle(points[i].x, points[i].y, 15, paint1);
		}
		super.onDraw(canvas);
	}
	
	
	@Override
	public boolean onTouchEvent(MotionEvent event) {
		
		switch (event.getAction()) {
		case MotionEvent.ACTION_DOWN: {
			float x = event.getX();
			float y = event.getY();

			int hitPoint = -1;
			int closestLeft = -1;
			int closestRight = -1;

			for (int i = 0; i < points.length; i++) {
				float dx = x - points[i].x;
				float dy = y - points[i].y;

				if (i < points.length - 1) {
					if (points[i].x < x && x < points[i + 1].x) {
						closestLeft = i;
						closestRight = i + 1;
					}
				}

				if (Math.abs(dx) <= 16.0f && Math.abs(dy) <= 16.0f) {
					hitPoint = i;
					break;
				}
			}
			if (hitPoint != -1) {
				dialog.getPunto(hitPoint+1);
				
				/*Toast.makeText(getContext(), "Hit Point: " + hitPoint,
						Toast.LENGTH_SHORT).show();*/
			}
			
		}
		}
		return super.onTouchEvent(event);
	}

	public class Point implements Comparable<Point> {
		float x;
		float y;

		@Override
		public int compareTo(Point other) {
			if (x < other.x)
				return -1;
			if (x > other.x)
				return 1;
			return 0;
		}
	}

}
