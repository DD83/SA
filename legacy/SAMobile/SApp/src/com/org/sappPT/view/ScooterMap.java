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



public class ScooterMap extends TipoMezzoMap
{
   
    
    Paint paint2 = new Paint();
   

    
    public ScooterMap(Context context, ElementiDialog d){
    	super(context,d);
    	creaPunti();
    	setWillNotDraw(false);
    }
    
    public ScooterMap(Context context)
    {
        super(context);
        creaPunti();
        setWillNotDraw(false);
         
         // Arrays.sort(points);
    }
    
    
    
    private void creaPunti(){
    	  paint1 = new Paint();
    	 points = new Point[43];
    	paint1.setColor(Color.RED);
        paint2.setColor(Color.BLUE);
        paint1.setStyle(Paint.Style.STROKE);
        paint1.setStrokeWidth(3);
        Resources res = getContext().getResources();
        int id = R.drawable.scooter; 
       this. mBitmapFromSdcard = BitmapFactory.decodeResource(res,id);
       Resources r = getResources();
       /* for (int i = 0; i < points.length; i++)
        {
            points[i] = new Point();
            points[i].x = (float) (Math.random() * 320);
            points[i].y = (float) (Math.random() * 480);
        }*/
      //float density = context.getResources().getDisplayMetrics().density;
       
       Point p=new Point();
       p=new Point();
       p.x=20;
       p.y=636;
       points[0]=p;

       p=new Point();
       p.x=60;
       p.y=636;
       points[1]=p;
       
       p=new Point();
       p.x=97;
       p.y=636;
       points[2]=p;
       
       p=new Point();
       p.x= 136;
       p.y= 636;
       points[3]=p;
       
       p=new Point();
       p.x=180;
       p.y=636;
       points[4]=p;
       
       p=new Point();
       p.x=227;
       p.y=636;
       points[5]=p;
       
       p=new Point();
       p.x=265;
       p.y=636;
       points[6]=p;
       
       p=new Point();       
       p.x=308;
       p.y=636;
       points[7]=p;
       
       p=new Point();
       p.x=351;
       p.y=636;
       points[8]=p;
       //-       
       p=new Point();
       p.x=396;
       p.y=491;
       points[9]=p;
       
       p=new Point();
       p.x=396;
       p.y=450;
       points[10]=p;
       
       p=new Point();
       p.x=396;
       p.y=405;
       points[11]=p;
       
       p=new Point();
       p.x=396;
       p.y=358;
       points[12]=p;
       
       p=new Point();
       p.x=396;
       p.y=311;
       points[13]=p;
       
       p=new Point();
       p.x=396;
       p.y=262;
       points[14]=p;
       
       p=new Point();
       p.x=396;
       p.y=215;
       points[15]=p;

       p=new Point();
       p.x=396;
       p.y=170;
       points[16]=p;
       //-       
       p=new Point();
       p.x=303;
       p.y=14;
       points[17]=p;
       
       p=new Point();
       p.x=242;
       p.y=14;
       points[18]=p;
       
       p=new Point();
       p.x=184;
       p.y=14;
       points[19]=p;
       
       p=new Point();
       p.x=122;
       p.y=14;
       points[20]=p;
       //-       
       p=new Point();
       p.x=18;
       p.y=65;
       points[21]=p;
              
       p=new Point();
       p.x=18;
       p.y=118;
       points[22]=p;
       
       p=new Point();
       p.x=18;
       p.y=171;
       points[23]=p;

       p=new Point();
       p.x=18;
       p.y=330;
       points[24]=p;

       p=new Point();
       p.x=18;
       p.y=365;
       points[25]=p;
       
       //_________

       p=new Point();
       p.x=462;
       p.y=18;
       points[26]=p;

       p=new Point();
       p.x=524;
       p.y=18;
       points[27]=p;

       p=new Point();
       p.x=583;
       p.y=18;
       points[28]=p;

       p=new Point();
       p.x=647;
       p.y=18;
       points[29]=p;

       p=new Point();
       p.x=706;
       p.y=18;
       points[30]=p;
       
       //-
       p=new Point();
       p.x=833;
       p.y=203;
       points[31]=p;

       p=new Point();
       p.x=833;
       p.y=247;
       points[32]=p;

       p=new Point();
       p.x=833;
       p.y=288;
       points[33]=p;

       p=new Point();
       p.x=833;
       p.y=333;
       points[34]=p; 
       
       //-
       p=new Point();
       p.x=702;
       p.y=636;
       points[35]=p;

       p=new Point();
       p.x=652;
       p.y=636;
       points[36]=p;

       p=new Point();
       p.x=606;
       p.y=636;
       points[37]=p;       
     //----
       p=new Point();
       p.x=478;
       p.y=508;
       points[38]=p;

       p=new Point();
       p.x=478;
       p.y=465;
       points[39]=p;

       p=new Point();
       p.x=478;
       p.y=417;
       points[40]=p;

       p=new Point();
       p.x=478;
       p.y=313;
       points[41]=p;

       p=new Point();
       p.x=478;
       p.y=264;
       points[42]=p;
    }

   
}
