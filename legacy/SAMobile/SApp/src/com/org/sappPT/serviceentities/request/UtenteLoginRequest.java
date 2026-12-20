package com.org.sappPT.serviceentities.request;

import java.util.Hashtable;

import org.ksoap2.serialization.KvmSerializable;
import org.ksoap2.serialization.PropertyInfo;

public class UtenteLoginRequest implements KvmSerializable {
    public UtenteLoginRequest(String UserId, String Pswd, String AlfPen) {

        this.Username = UserId;
        this.Password = Pswd;
        this.AlfanumericoPenna = AlfPen;
    }

    public UtenteLoginRequest() {}

    public String Username;

    public String getUsername() {
        return Username;
    }

    public void setUsername(String username) {
        Username = username;
    }

    public String AlfanumericoPenna;

    public String getAlfanumericoPenna() {
        return AlfanumericoPenna;
    }

    public void setAlfanumericoPenna(String alfanumericoPenna) {
        AlfanumericoPenna = alfanumericoPenna;
    }

    public String getPassword() {
        return Password;
    }

    public void setPassword(String password) {
        Password = password;
    }

    public String Password;

    public Object getProperty(int arg0) {

        switch (arg0) {
            case 0:
                return Username;
            case 1:
                return Password;
            case 2:
                return AlfanumericoPenna;
        }
        return null;
    }

    public int getPropertyCount() {
        return 3;
    }

    public void getPropertyInfo(int index, Hashtable arg1, PropertyInfo info) {
        switch (index) {
            case 0:
                info.type = PropertyInfo.STRING_CLASS;
                info.name = "Username";
                break;
            case 1:
                info.type = PropertyInfo.STRING_CLASS;
                info.name = "Password";
                break;
            case 2:
                info.type = PropertyInfo.STRING_CLASS;
                info.name = "AlfanumericoPenna";
                break;
            default:
                break;
        }
    }

    public void setProperty(int index, Object value) {
        switch (index) {
            case 0:
                Username = value.toString();
                break;
            case 1:
                Password = value.toString();
                break;
            case 2:
                AlfanumericoPenna = value.toString();

            default:
                break;
        }
    }
}