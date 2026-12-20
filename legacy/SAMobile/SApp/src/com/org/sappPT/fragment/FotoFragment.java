package com.org.sappPT.fragment;

import java.io.File;

import android.content.Intent;
import android.net.Uri;
import android.os.Bundle;
import android.os.Environment;
import android.provider.MediaStore;
import android.util.Log;
import android.view.LayoutInflater;
import android.view.View;
import android.view.ViewGroup;
import android.widget.Button;
import android.widget.TextView;

import com.org.sappPT.R;
import com.org.sappPT.entities.moduli.ModuloBase;
import com.org.sappPT.list.adapter.LazyAdapter;
import com.org.sappPT.view.HorizontalListView;

public class FotoFragment extends BaseFragment {
    protected Button _button;
    protected HorizontalListView _images;
    protected TextView _field;
    String _path;
    //String[] filePath;

    @Override
    protected String getName() {

        return "Photo";
    }

    @Override
    public void onCreate(Bundle savedInstanceState) {
        super.onCreate(savedInstanceState);
        /*Log.e("Test", "hello");
        if(!bm.hash.containsKey("photo"))
		bm.hash.put("photo", this);*/
        bind(bm.getModulo());
    }

    public class ButtonClickHandler implements View.OnClickListener {
        public void onClick(View view) {
            Log.i("MakeMachine", "ButtonClickHandler.onClick()");
            startCameraActivity();
        }
    }

    protected void startCameraActivity() {
        Log.i("MakeMachine", "startCameraActivity()");
        File file = new File(_path);
        Uri outputFileUri = Uri.fromFile(file);

        Intent intent = new Intent(android.provider.MediaStore.ACTION_IMAGE_CAPTURE);
        intent.putExtra(MediaStore.EXTRA_OUTPUT, outputFileUri);

        startActivityForResult(intent, 0);
    }

    @Override
    public void onActivityCreated(Bundle savedInstanceState) {
        super.onActivityCreated(savedInstanceState);
        _images = (HorizontalListView) bm.findViewById(R.id.listImages);
        if (bm != null && bm.getPictures() != null && bm.getPictures().size() != 0) {
            /*	filePath=new String[bm.getPictures().size()];
                for(int i=0;i<filePath.length;i++){
                filePath[i]=bm.getPictures().get(i).getPath();
			}*/
            _images.setAdapter(new LazyAdapter(bm, (String[]) bm.getPictures().toArray(new String[bm.getPictures().size()])));
        }

        _field = (TextView) bm.findViewById(R.id.field);
        _field.setVisibility((bm != null && bm.getPictures() != null && bm.getPictures().size() != 0) ? View.GONE : View.VISIBLE);
        _button = (Button) bm.findViewById(R.id.button);
        _button.setOnClickListener(new ButtonClickHandler());
        File dir = new File(Environment.getExternalStorageDirectory() + "/sappandroidCLOPT/temp/");
        if (!dir.exists()) dir.mkdir();
        _path = dir.getAbsolutePath() + "/temp_image.png";
        bm._pathFoto = _path;
    }

    @Override
    public View onCreateView(LayoutInflater inflater, ViewGroup container, Bundle savedInstanceState) {
        View view = inflater.inflate(R.layout.foto_trasparenza, container, false);
        return view;
    }

    @Override
    public void onDestroyView() {
        Log.i("MakeMachine", "Mi sto distrugendo");
        super.onDestroyView();
    }

    @Override
    public ModuloBase save(ModuloBase mb) {
        //List<byte[]> foto=new ArrayList<byte[]>();
        //List<Uri> photos=bm.getPictures();
        /*for(int i=0;i<photos.size();i++){
			try {
				Bitmap bmp = photos.get(i);
				ByteArrayOutputStream stream = new ByteArrayOutputStream();
				bmp.compress(Bitmap.CompressFormat.PNG, 100, stream);
				byte[] byteArray = stream.toByteArray();
			    foto.add(byteArray);
			}
			catch (BufferUnderflowException e)
			{
			    Log.e("Errore nella conversione foto",e.getMessage());
			}
		}*/
        //mb.setFoto(foto);
        return super.save(mb);
    }

    @Override
    public void setEditable(boolean editable) {
        if (((Button) bm.findViewById(R.id.button)) != null)
            ((Button) bm.findViewById(R.id.button)).setEnabled(editable);
    }
}