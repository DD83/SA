package com.org.sappPT.fragment;

import android.os.Bundle;

import com.actionbarsherlock.app.SherlockFragment;
import com.org.sappPT.activity.moduli.BaseModuleActivity;
import com.org.sappPT.entities.moduli.ModuloBase;

public class BaseFragment extends SherlockFragment {
    protected BaseModuleActivity bm = null;
    protected boolean isPostBack = false;

    protected String getName() {
        return "";
    }

    @Override
    public void onCreate(Bundle savedInstanceState) {
        super.onCreate(savedInstanceState);
        bm = ((BaseModuleActivity) this.getActivity());
        bm.hash.put(this.getId() + "", this);
    }

    public void bind(ModuloBase mb) {
    }

    public void setEditable(boolean editable) {
    }

    public ModuloBase save(ModuloBase mb) {
        return mb;
    }

    @Override
    public void onStart() {
        // TODO Auto-generated method stub
        super.onStart();
        this.setEditable(bm.getModulo().getDataArrivo() != null);
        if (!this.isPostBack) {
            bind(bm.getModulo());
            isPostBack = true;
        }
    }

    @Override
    public void onStop() {
        bm.setModulo(this.save(bm.getModulo()));
        super.onStop();
    }
}