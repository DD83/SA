package com.org.sappPT.login;

import java.util.Date;

import com.org.sappPT.entities.AuthorizationToken;
import com.org.sappPT.entities.Utente;
import com.org.sappPT.system.MySecurityApp;
import com.org.sappPT.utils.Serializer;

import android.content.Context;
import android.os.Environment;

public class LoginManager {
    private OnLoginEventListner onLoginEventListner;

    private String userName, password, alfaNum;

    public void setOnLoginEventListner(OnLoginEventListner onLoginEventListner) {
        this.onLoginEventListner = onLoginEventListner;
    }

    private Context context;

    public LoginManager(Context context, String userName, String password, String alfaNum) {
        this.context = context;
        this.userName = userName;
        this.password = password;
        this.alfaNum = alfaNum;
    }

    public void Login(boolean progress) {
        new LoginAsynTask(context, this, userName, password, alfaNum, progress).execute();
    }

    protected void onPostLogOn(AuthorizationToken auth) {
        String result = "";
        if (auth != null) {
            Utente user = new Utente();
            user.userid = this.userName;
            user.password = this.password;
            user.alfaNum = this.alfaNum;
            user.setSecurityToken(auth.getSecurityToken());
            MySecurityApp appState = ((MySecurityApp) context.getApplicationContext());
            appState.setSecurityToken(auth.getSecurityToken());
            appState.setIdUtente(auth.getIDUtente());
            appState.setOperatoreMilano(auth.getOperatoreMilano());
            appState.setDataSecurityToken(new Date());
            try {
                Serializer.SerializeObject(user, Environment.getExternalStorageDirectory().getPath() + "/sappandroidCLOPT/user.data");
            }
            catch (Exception e)
            {
                String a = e.getMessage();
            }
        } else
            result = "Error";

        if (this.onLoginEventListner != null) onLoginEventListner.onLogon(context, result);
    }
}