package com.org.sappPT.activity;

import com.org.sappPT.R;
import com.org.sappPT.entities.anagrafica.Operatore;

import android.app.Dialog;
import android.content.Context;
import android.view.View;
import android.widget.Button;
import android.widget.EditText;

public class OperatoreDialog extends Dialog {

    Button btAddOp;

    EditText txtNomeOp;
    Context cont;
    Dialog dd;

    public void onPostCreated() {
        txtNomeOp = (EditText) this.findViewById(R.id.txtNomeOp);
        btAddOp = (Button) findViewById(R.id.btAddOp);

    }


    public OperatoreDialog(final Context context) {
        super(context);
        cont = context;
        dd = this;
        createDialog();

    }

    private void createDialog() {
        setTitle("Nuovo Operatore");
        setContentView(R.layout.operatore_dialog);
        onPostCreated();

        btAddOp.setOnClickListener(new ButtonClickHandler());

    }

    public class ButtonClickHandler implements View.OnClickListener {
        public void onClick(View view) {
            Operatore operatore = new Operatore();
            operatore.setNomeOperatore(txtNomeOp.getText().toString());
            ((OperatoriSfanculataActivity) cont).salvaOperatore(operatore);
            dd.dismiss();
        }
    }


}
