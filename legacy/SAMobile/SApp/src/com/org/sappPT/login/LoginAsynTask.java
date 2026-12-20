package com.org.sappPT.login;

import java.net.SocketTimeoutException;
import java.util.List;

import android.app.ProgressDialog;
import android.content.Context;
import android.os.AsyncTask;
import android.os.Message;

import com.org.sappPT.entities.AuthorizationToken;
import com.org.sappPT.errors.SAException;
import com.org.sappPT.utils.SALogger;

public class LoginAsynTask extends AsyncTask<String, Void, AuthorizationToken> {
    private ProgressDialog dialog;
    List<Message> titles;
    private Context context;
    private String userName, password, alfaNum;
    private LoginManager manager;

    public LoginAsynTask(Context context, LoginManager manager, String userName, String password, String alfaNum, boolean progress) {
        this.context = context;
        this.userName = userName;
        this.password = password;
        this.alfaNum = alfaNum;
        this.manager = manager;
        if (progress)
            this.dialog = new ProgressDialog(this.context);
    }


    protected void onPreExecute() {
        if (this.dialog != null) {
            this.dialog.setMessage("Progress start");
            this.dialog.show();
        }
    }

    @SuppressWarnings("deprecation")
    @Override
    protected void onPostExecute(final AuthorizationToken success) {
        if (this.dialog != null && this.dialog.isShowing()) {
            this.dialog.dismiss();
        }
        manager.onPostLogOn(success);
    }

    protected AuthorizationToken doInBackground(final String... args) {
        AuthorizationToken result = null;
        try {

            LogOn login = new LogOn(context, userName, password, alfaNum);
            result = login.Loggati();

        } catch (SocketTimeoutException e) {
            SALogger.log("TextIconArrayAdapter", e.getMessage());
        } catch (SAException e) {
            SALogger.log("TextIconArrayAdapter", e.getMessage());
        } catch (Exception e) {
            SALogger.log("TextIconArrayAdapter", e.getMessage());
        }
        return result;
    }
}