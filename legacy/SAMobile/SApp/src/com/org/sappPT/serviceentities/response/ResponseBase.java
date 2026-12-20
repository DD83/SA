package com.org.sappPT.serviceentities.response;

import com.org.sappPT.entities.IBaseEntity;
import com.org.sappPT.errors.FormError;
import com.org.sappPT.utils.SALogger;

import org.json.JSONArray;
import org.json.JSONException;
import org.json.JSONObject;
import org.ksoap2.serialization.SoapObject;

import java.util.ArrayList;
import java.util.List;
import java.util.Vector;

public class ResponseBase implements IBaseEntity {

    public List<FormError> FormErrors;

    public List<FormError> getFormErrors() {
        return FormErrors;
    }

    public void setFormErrors(List<FormError> formErrors) {
        FormErrors = formErrors;
    }

    private com.org.sappPT.errors.Error error;

    public com.org.sappPT.errors.Error getError() {
        return error;
    }

    public void setError(com.org.sappPT.errors.Error error) {
        this.error = error;
    }

    public Boolean IsSuccess;

    public Boolean getIsSuccess() {
        return IsSuccess;
    }

    public void setIsSuccess(Boolean isSuccess) {
        IsSuccess = isSuccess;
    }

    public Boolean getIsError() {
        return IsError;
    }

    public void setIsError(Boolean isError) {
        IsError = isError;
    }

    public Boolean IsError;

    public void fillObject(SoapObject response) {
        this.IsError = Boolean.parseBoolean(response.getProperty("IsError").toString());
        this.IsSuccess = Boolean.parseBoolean(response.getProperty("IsSuccess").toString());
        try {
            this.FormErrors = new ArrayList<FormError>();
            if (response.hasProperty("FormErrors")) {
                Vector formerrors = (Vector) response.getProperty("FormErrors");
                for (int i = 0; i < formerrors.size(); i++) {
                    FormError fe = new FormError();
                    fe.fillObject((SoapObject) formerrors.get(i));
                    this.FormErrors.add(fe);
                }
            }
            if (response.hasProperty("Error")) {
                this.error = new com.org.sappPT.errors.Error();
                this.error.fillObject((SoapObject) response.getProperty("Error"));
            }
        } catch (Exception e) {
        }
    }

    public void fillObjectfromJSON(JSONObject response) {

        try {
            if (response.has("IsError"))
                this.IsError = response.getBoolean("IsError");
            if (response.has("IsSuccess"))
                this.IsSuccess = response.getBoolean("IsSuccess");
            this.FormErrors = new ArrayList<FormError>();
            if (response.has("FormErrors") && !response.isNull("FormErrors") && response.getJSONArray("FormErrors") != null) {
                JSONArray formerrors = response.getJSONArray("FormErrors");
                for (int i = 0; i < formerrors.length(); i++) {
                    FormError fe = new FormError();
                    fe.fillObjectfromJSON((JSONObject) formerrors.getJSONObject(i));
                    this.FormErrors.add(fe);
                }
            }
            if (response.has("Error") && !response.isNull("Error")) {
                this.error = new com.org.sappPT.errors.Error();
                this.error.fillObjectfromJSON((JSONObject) response.getJSONObject("Error"));
            }
        } catch (JSONException e) {
            SALogger.log("Errore nel parsing di FormError", e.getMessage());
        } catch (Exception e) {
        }
    }
}