package com.org.sappPT.list.adapter;


import java.util.List;

import com.org.sappPT.R;

import android.content.Context;
import android.content.res.TypedArray;
import android.graphics.Bitmap;
import android.net.Uri;
import android.view.View;
import android.view.ViewGroup;
import android.widget.BaseAdapter;
import android.widget.Gallery;
import android.widget.ImageView;


public class ImageAdapter extends BaseAdapter {
	 
    int mGalleryItemBackground;  
    // Context object 
    private Context mContext;  
    // Picture array 
    private List<Uri> mImageIds=null;
    // ImageAdapter Constructor 
    public ImageAdapter(Context c,List<Uri> mImageIds) {
      this.mContext = c;
      this.mImageIds=mImageIds;
      TypedArray a = c.obtainStyledAttributes(R.styleable.SherlockActionBar);
      mGalleryItemBackground = a.getResourceId(
        R.styleable.SherlockActionBar_background,0);
       a.recycle();
    }
    // Get  number of items 
    @Override
    public int getCount() {
        // TODO Auto-generated method stub
        return mImageIds.size();  
    }

    @Override
    public Object getItem(int position) {
        // TODO Auto-generated method stub
        return position;
    }

    @Override
    public long getItemId(int position) {
        // TODO Auto-generated method stub
        return position;
    }
    //Return  view 
    @Override
    public View getView(int position, View convertView, 
               ViewGroup parent) {
        // TODO Auto-generated method stub
        ImageView iv = new ImageView(mContext); 
        
        iv.setImageURI(mImageIds.get(position));
        iv.setId(position);  
        iv.setLayoutParams(new Gallery.LayoutParams(400, 400));  
        iv.setScaleType(ImageView.ScaleType.FIT_XY);
        iv.setBackgroundResource(mGalleryItemBackground); 
        return iv;
    }
}
 