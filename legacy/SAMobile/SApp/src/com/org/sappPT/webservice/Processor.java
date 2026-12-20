package com.org.sappPT.webservice;

import java.io.BufferedOutputStream;
import java.io.ByteArrayOutputStream;
import java.io.File;
import java.io.FileNotFoundException;
import java.io.FileOutputStream;
import java.io.IOException;
import java.io.UnsupportedEncodingException;
import java.lang.reflect.Type;
import java.net.SocketTimeoutException;
import java.util.Date;


import org.apache.http.client.ClientProtocolException;
import org.json.JSONException;
import org.json.JSONObject;


import android.app.DownloadManager.Request;
import android.content.Context;
import android.graphics.Bitmap;
import android.graphics.BitmapFactory;
import android.os.Environment;
import android.util.Log;

import com.google.gson.Gson;
import com.google.gson.GsonBuilder;
import com.google.gson.JsonElement;
import com.google.gson.JsonPrimitive;
import com.google.gson.JsonSerializationContext;
import com.google.gson.JsonSerializer;
import com.org.sappPT.entities.AuthorizationToken;
import com.org.sappPT.entities.Utente;
import com.org.sappPT.entities.moduli.ModuloSversamento;
import com.org.sappPT.entities.moduli.ModuloTrasparenza;
import com.org.sappPT.errors.SAPError;
import com.org.sappPT.login.LoginManager;
import com.org.sappPT.serviceentities.request.ModuloSettaArrivoRequest;
import com.org.sappPT.serviceentities.request.ServiceSversamentoUpdateRequest;
import com.org.sappPT.serviceentities.request.ServiceTrasparenzaUpdateRequest;
import com.org.sappPT.serviceentities.response.SendFileResponse;
import com.org.sappPT.serviceentities.response.ModuloSettaArrivoResponse;
import com.org.sappPT.serviceentities.response.ServiceSversamentoUpdateResponse;
import com.org.sappPT.serviceentities.response.ServiceTrasparenzaUpdateResponse;
import com.org.sappPT.utils.SALogger;
import com.org.sappPT.utils.Serializer;

public class Processor {
    public static final String TAG = "Processor";
    Context ctx;

    public Processor(Context ctx, String token) {
        this.token = token;
        this.ctx = ctx;
    }

    private String token;

    private static Gson gson = new GsonBuilder()
            .registerTypeAdapter(Date.class, new JsonSerializer<Date>() {
                public JsonElement serialize(Date date, Type type, JsonSerializationContext context) {
                    return new JsonPrimitive("/Date(" + date.getTime() + "+0100)/");
                }
            }).create();


    public SAPError trasparenzaUpdate(ModuloTrasparenza request) {
        SALogger.log("Trasparenza update prot. n. " + request.getProtocollo(), "");
        String resultString = null;
        SAPError result = null;
        ServiceTrasparenzaUpdateRequest hrhr = new ServiceTrasparenzaUpdateRequest();
        hrhr.ModuloTrasparenza = request;
        AuthorizationToken authorizationToken = new AuthorizationToken();
        authorizationToken.setSecurityToken(token);
        hrhr.setAuthorizationToken(authorizationToken);
        //	Date ll=new Date();
        try {
            String json = gson.toJson(hrhr);
            SALogger.log("Trasparenza update prot. n. " + request.getProtocollo(), json);
            String response = RestClient.TrasparenzaUpdate(json);
            if (!response.toLowerCase().contains("bad request")) {
                ServiceTrasparenzaUpdateResponse saveResult = new ServiceTrasparenzaUpdateResponse();

                saveResult.fillObjectfromJSON(new JSONObject(response));
                if (!saveResult.IsSuccess)
                    if (saveResult.FormErrors != null && saveResult.FormErrors.size() > 0) {
                        result = new SAPError(saveResult.FormErrors.get(0).getErrorDescription(), SAPError.TipiErrori.getTipoErrore(saveResult.FormErrors.get(0).getErrorCode()));
                        resultString = "Error :" + saveResult.FormErrors.get(0).getErrorDescription();
                        SALogger.log("PROCESSOR trasparenzaUpdate", resultString);
                    } else {
                        if (saveResult.getError().getErrorCode() == 102)
                            Login();
                        result = new SAPError(saveResult.getError().getErrorDescription(), SAPError.TipiErrori.getTipoErrore(saveResult.getError().getErrorCode()));
                        resultString = "Error :" + saveResult.getError().getErrorDescription();
                        SALogger.log("PROCESSOR trasparenzaUpdate", resultString);
                    }
            } else {
                result = new SAPError("Errore nella comunicazione", SAPError.TipiErrori.BAD_REQUEST);
                SALogger.log("Errore  " + request.getProtocollo(), response);
            }

        } catch (JSONException e) {
            result = new SAPError("Error: " + e.getMessage(), SAPError.TipiErrori.CAST);
            SALogger.log("PROCESSOR trasparenzaUpdate", e.getMessage());
        } catch (SocketTimeoutException e) {
            SALogger.log("PROCESSOR trasparenzaUpdate", e.getMessage());
            result = new SAPError("Errore nella comunicazione: " + e.getMessage(), SAPError.TipiErrori.BAD_REQUEST);
        } catch (UnsupportedEncodingException e) {
            SALogger.log("PROCESSOR trasparenzaUpdate", e.getMessage());
            result = new SAPError("Errore nella comunicazione: " + e.getMessage(), SAPError.TipiErrori.BAD_REQUEST);
        } catch (ClientProtocolException e) {
            SALogger.log("PROCESSOR trasparenzaUpdate", e.getMessage());
            result = new SAPError("Errore nella comunicazione: " + e.getMessage(), SAPError.TipiErrori.BAD_REQUEST);
        } catch (IOException e) {
            SALogger.log("PROCESSOR trasparenzaUpdate", e.getMessage());
            result = new SAPError("Errore nella comunicazione: " + e.getMessage(), SAPError.TipiErrori.BAD_REQUEST);
        } catch (Exception e) {
            SALogger.log("PROCESSOR trasparenzaUpdate", e.getMessage());
            result = new SAPError("Errore nella comunicazione: " + e.getMessage(), SAPError.TipiErrori.GENERIC_ERROR);
        }
        return result;
    }


    public SAPError trasparenzaUpdate(String Protocollo, String json) {
        SALogger.log("Trasparenza update prot. n. " + Protocollo, "");
        String resultString = null;
        SAPError result = null;
        try {
            SALogger.log("Trasparenza update prot. n. " + Protocollo, json);
            String response = RestClient.TrasparenzaUpdate(json);
            if (!response.toLowerCase().contains("bad request")) {
                ServiceTrasparenzaUpdateResponse saveResult = new ServiceTrasparenzaUpdateResponse();

                saveResult.fillObjectfromJSON(new JSONObject(response));
                if (!saveResult.IsSuccess)
                    if (saveResult.FormErrors != null && saveResult.FormErrors.size() > 0) {
                        result = new SAPError(saveResult.FormErrors.get(0).getErrorDescription(), SAPError.TipiErrori.getTipoErrore(saveResult.FormErrors.get(0).getErrorCode()));
                        resultString = "Error :" + saveResult.FormErrors.get(0).getErrorDescription();
                        SALogger.log("PROCESSOR trasparenzaUpdate", resultString);
                    } else {
                        if (saveResult.getError().getErrorCode() == 102)
                            Login();
                        result = new SAPError(saveResult.getError().getErrorDescription(), SAPError.TipiErrori.getTipoErrore(saveResult.getError().getErrorCode()));
                        resultString = "Error :" + saveResult.getError().getErrorDescription();
                        SALogger.log("PROCESSOR trasparenzaUpdate", resultString);
                    }
            } else {
                result = new SAPError("Errore nella comunicazione", SAPError.TipiErrori.BAD_REQUEST);
                SALogger.log("Errore  " + Protocollo, response);
            }

        } catch (JSONException e) {
            result = new SAPError("Error: " + e.getMessage(), SAPError.TipiErrori.CAST);
            SALogger.log("PROCESSOR trasparenzaUpdate", e.getMessage());
        } catch (SocketTimeoutException e) {
            SALogger.log("PROCESSOR trasparenzaUpdate", e.getMessage());
            result = new SAPError("Errore nella comunicazione: " + e.getMessage(), SAPError.TipiErrori.BAD_REQUEST);
        } catch (UnsupportedEncodingException e) {
            SALogger.log("PROCESSOR trasparenzaUpdate", e.getMessage());
            result = new SAPError("Errore nella comunicazione: " + e.getMessage(), SAPError.TipiErrori.BAD_REQUEST);
        } catch (ClientProtocolException e) {
            SALogger.log("PROCESSOR trasparenzaUpdate", e.getMessage());
            result = new SAPError("Errore nella comunicazione: " + e.getMessage(), SAPError.TipiErrori.BAD_REQUEST);
        } catch (IOException e) {
            SALogger.log("PROCESSOR trasparenzaUpdate", e.getMessage());
            result = new SAPError("Errore nella comunicazione: " + e.getMessage(), SAPError.TipiErrori.BAD_REQUEST);
        } catch (Exception e) {
            SALogger.log("PROCESSOR trasparenzaUpdate", e.getMessage());
            result = new SAPError("Errore nella comunicazione: " + e.getMessage(), SAPError.TipiErrori.GENERIC_ERROR);
        }
        return result;
    }


    public SAPError sversamentoUpdate(ModuloSversamento request) {
        SALogger.log("Sversamento update prot. n. " + request.getProtocollo(), "");
        String resultString = null;
        SAPError result = null;
        ServiceSversamentoUpdateRequest hrhr = new ServiceSversamentoUpdateRequest();
        hrhr.Pratica = request;
        AuthorizationToken authorizationToken = new AuthorizationToken();
        authorizationToken.setSecurityToken(token);
        hrhr.setAuthorizationToken(authorizationToken);
        //	Date ll=new Date();
        try {
            String json = gson.toJson(hrhr);
            SALogger.log("Sversamento update prot. n. " + request.getProtocollo(), json);
            String response = RestClient.SversamentoUpdate(json);
            if (!response.toLowerCase().contains("bad request")) {
                ServiceSversamentoUpdateResponse saveResult = new ServiceSversamentoUpdateResponse();

                saveResult.fillObjectfromJSON(new JSONObject(response));
                if (!saveResult.IsSuccess)
                    if (saveResult.FormErrors != null && saveResult.FormErrors.size() > 0) {
                        result = new SAPError(saveResult.FormErrors.get(0).getErrorDescription(), SAPError.TipiErrori.getTipoErrore(saveResult.FormErrors.get(0).getErrorCode()));
                        resultString = "Error :" + saveResult.FormErrors.get(0).getErrorDescription();
                        SALogger.log("PROCESSOR trasparenzaUpdate", resultString);
                    } else {
                        if (saveResult.getError().getErrorCode() == 102)
                            Login();
                        result = new SAPError(saveResult.getError().getErrorDescription(), SAPError.TipiErrori.getTipoErrore(saveResult.getError().getErrorCode()));
                        resultString = "Error :" + saveResult.getError().getErrorDescription();
                        SALogger.log("PROCESSOR trasparenzaUpdate", resultString);
                    }
            } else {
                result = new SAPError("Errore nella comunicazione", SAPError.TipiErrori.BAD_REQUEST);
                SALogger.log("Errore  " + request.getProtocollo(), response);
            }

        } catch (JSONException e) {
            result = new SAPError("Error: " + e.getMessage(), SAPError.TipiErrori.CAST);
            SALogger.log("PROCESSOR trasparenzaUpdate", e.getMessage());
        } catch (SocketTimeoutException e) {
            SALogger.log("PROCESSOR trasparenzaUpdate", e.getMessage());
            result = new SAPError("Errore nella comunicazione: " + e.getMessage(), SAPError.TipiErrori.BAD_REQUEST);
        } catch (UnsupportedEncodingException e) {
            SALogger.log("PROCESSOR trasparenzaUpdate", e.getMessage());
            result = new SAPError("Errore nella comunicazione: " + e.getMessage(), SAPError.TipiErrori.BAD_REQUEST);
        } catch (ClientProtocolException e) {
            SALogger.log("PROCESSOR trasparenzaUpdate", e.getMessage());
            result = new SAPError("Errore nella comunicazione: " + e.getMessage(), SAPError.TipiErrori.BAD_REQUEST);
        } catch (IOException e) {
            SALogger.log("PROCESSOR trasparenzaUpdate", e.getMessage());
            result = new SAPError("Errore nella comunicazione: " + e.getMessage(), SAPError.TipiErrori.BAD_REQUEST);
        } catch (Exception e) {
            SALogger.log("PROCESSOR trasparenzaUpdate", e.getMessage());
            result = new SAPError("Errore nella comunicazione: " + e.getMessage(), SAPError.TipiErrori.GENERIC_ERROR);
        }
        return result;

    }


    public SAPError sversamentoUpdate(String Protocollo, String json) {
        SALogger.log("Sversamento update prot. n. " + Protocollo, "");
        String resultString = null;
        SAPError result = null;

        try {
            SALogger.log("Sversamento update prot. n. " + Protocollo, json);
            String response = RestClient.SversamentoUpdate(json);
            if (!response.toLowerCase().contains("bad request")) {
                ServiceSversamentoUpdateResponse saveResult = new ServiceSversamentoUpdateResponse();

                saveResult.fillObjectfromJSON(new JSONObject(response));
                if (!saveResult.IsSuccess)
                    if (saveResult.FormErrors != null && saveResult.FormErrors.size() > 0) {
                        result = new SAPError(saveResult.FormErrors.get(0).getErrorDescription(), SAPError.TipiErrori.getTipoErrore(saveResult.FormErrors.get(0).getErrorCode()));
                        resultString = "Error :" + saveResult.FormErrors.get(0).getErrorDescription();
                        SALogger.log("PROCESSOR trasparenzaUpdate", resultString);
                    } else {
                        if (saveResult.getError().getErrorCode() == 102)
                            Login();
                        result = new SAPError(saveResult.getError().getErrorDescription(), SAPError.TipiErrori.getTipoErrore(saveResult.getError().getErrorCode()));
                        resultString = "Error :" + saveResult.getError().getErrorDescription();
                        SALogger.log("PROCESSOR trasparenzaUpdate", resultString);
                    }
            } else {
                result = new SAPError("Errore nella comunicazione", SAPError.TipiErrori.BAD_REQUEST);
                SALogger.log("Errore  " + Protocollo, response);
            }

        } catch (JSONException e) {
            result = new SAPError("Error: " + e.getMessage(), SAPError.TipiErrori.CAST);
            SALogger.log("PROCESSOR trasparenzaUpdate", e.getMessage());
        } catch (SocketTimeoutException e) {
            SALogger.log("PROCESSOR trasparenzaUpdate", e.getMessage());
            result = new SAPError("Errore nella comunicazione: " + e.getMessage(), SAPError.TipiErrori.BAD_REQUEST);
        } catch (UnsupportedEncodingException e) {
            SALogger.log("PROCESSOR trasparenzaUpdate", e.getMessage());
            result = new SAPError("Errore nella comunicazione: " + e.getMessage(), SAPError.TipiErrori.BAD_REQUEST);
        } catch (ClientProtocolException e) {
            SALogger.log("PROCESSOR trasparenzaUpdate", e.getMessage());
            result = new SAPError("Errore nella comunicazione: " + e.getMessage(), SAPError.TipiErrori.BAD_REQUEST);
        } catch (IOException e) {
            SALogger.log("PROCESSOR trasparenzaUpdate", e.getMessage());
            result = new SAPError("Errore nella comunicazione: " + e.getMessage(), SAPError.TipiErrori.BAD_REQUEST);
        } catch (Exception e) {
            SALogger.log("PROCESSOR trasparenzaUpdate", e.getMessage());
            result = new SAPError("Errore nella comunicazione: " + e.getMessage(), SAPError.TipiErrori.GENERIC_ERROR);
        }
        return result;

    }


    public SAPError sendArrivo(String protocollo, Date dataArrivo, Double latitudine, Double longitudine, String tipoModulo) {
        String resultString = null;
        SAPError result = null;
        ModuloSettaArrivoRequest hrhr = new ModuloSettaArrivoRequest();
        hrhr.setProtocollo(protocollo);
        hrhr.setDataArrivo(dataArrivo);
        hrhr.setLatitudine(latitudine);
        hrhr.setLongitudine(longitudine);
        AuthorizationToken authorizationToken = new AuthorizationToken();
        authorizationToken.setSecurityToken(token);
        hrhr.setAuthorizationToken(authorizationToken);
        //	Date ll=new Date();
        try {

            String json = gson.toJson(hrhr);
            SALogger.log("PROCESSOR sendArrivo json", json);
            Log.i(TAG, json);
            String response = RestClient.settaArrivo(json, tipoModulo.equalsIgnoreCase("trasparenza") ? "ServiceTrasparenza" : "ServiceSversamento");
            if (!response.toLowerCase().contains("bad request")) {
                ModuloSettaArrivoResponse saveResult = new ModuloSettaArrivoResponse();

                saveResult.fillObjectfromJSON(new JSONObject(response));
                if (!saveResult.IsSuccess)
                    if (saveResult.FormErrors != null && saveResult.FormErrors.size() > 0) {
                        result = new SAPError(saveResult.FormErrors.get(0).getErrorDescription(), SAPError.TipiErrori.getTipoErrore(saveResult.FormErrors.get(0).getErrorCode()));
                        resultString = "Error :" + saveResult.FormErrors.get(0).getErrorDescription();
                        SALogger.log("PROCESSOR trasparenzaUpdate", resultString);
                    } else {
                        if (saveResult.getError().getErrorCode() == 102)
                            Login();
                        result = new SAPError(saveResult.getError().getErrorDescription(), SAPError.TipiErrori.getTipoErrore(saveResult.getError().getErrorCode()));
                        resultString = "Error :" + saveResult.getError().getErrorDescription();
                        SALogger.log("PROCESSOR trasparenzaUpdate", resultString);
                    }
            } else {
                result = new SAPError("Errore nella comunicazione", SAPError.TipiErrori.BAD_REQUEST);
                SALogger.log("Errore  " + protocollo, response);
            }

        } catch (JSONException e) {
            result = new SAPError("Error: " + e.getMessage(), SAPError.TipiErrori.CAST);
            SALogger.log("PROCESSOR trasparenzaUpdate", e.getMessage());
        } catch (SocketTimeoutException e) {
            SALogger.log("PROCESSOR trasparenzaUpdate", e.getMessage());
            result = new SAPError("Errore nella comunicazione: " + e.getMessage(), SAPError.TipiErrori.BAD_REQUEST);
        } catch (UnsupportedEncodingException e) {
            SALogger.log("PROCESSOR trasparenzaUpdate", e.getMessage());
            result = new SAPError("Errore nella comunicazione: " + e.getMessage(), SAPError.TipiErrori.BAD_REQUEST);
        } catch (ClientProtocolException e) {
            SALogger.log("PROCESSOR trasparenzaUpdate", e.getMessage());
            result = new SAPError("Errore nella comunicazione: " + e.getMessage(), SAPError.TipiErrori.BAD_REQUEST);
        } catch (IOException e) {
            SALogger.log("PROCESSOR trasparenzaUpdate", e.getMessage());
            result = new SAPError("Errore nella comunicazione: " + e.getMessage(), SAPError.TipiErrori.BAD_REQUEST);
        } catch (Exception e) {
            SALogger.log("PROCESSOR trasparenzaUpdate", e.getMessage());
            result = new SAPError("Errore nella comunicazione: " + e.getMessage(), SAPError.TipiErrori.GENERIC_ERROR);
        }
        return result;
    }


    public SAPError sendArrivo(String json, String tipoModulo) {
        String resultString = null;
        SAPError result = null;

        try {
            SALogger.log("PROCESSOR sendArrivo json", json);
            Log.i(TAG, json);
            String response = RestClient.settaArrivo(json, tipoModulo.equalsIgnoreCase("trasparenza") ? "ServiceTrasparenza" : "ServiceSversamento");
            if (!response.toLowerCase().contains("bad request")) {
                ModuloSettaArrivoResponse saveResult = new ModuloSettaArrivoResponse();

                saveResult.fillObjectfromJSON(new JSONObject(response));
                if (!saveResult.IsSuccess)
                    if (saveResult.FormErrors != null && saveResult.FormErrors.size() > 0) {
                        result = new SAPError(saveResult.FormErrors.get(0).getErrorDescription(), SAPError.TipiErrori.getTipoErrore(saveResult.FormErrors.get(0).getErrorCode()));
                        resultString = "Error :" + saveResult.FormErrors.get(0).getErrorDescription();
                        SALogger.log("PROCESSOR trasparenzaUpdate", resultString);
                    } else {
                        if (saveResult.getError().getErrorCode() == 102)
                            Login();
                        result = new SAPError(saveResult.getError().getErrorDescription(), SAPError.TipiErrori.getTipoErrore(saveResult.getError().getErrorCode()));
                        resultString = "Error :" + saveResult.getError().getErrorDescription();
                        SALogger.log("PROCESSOR trasparenzaUpdate", resultString);
                    }
            } else {
                result = new SAPError("Errore nella comunicazione", SAPError.TipiErrori.BAD_REQUEST);
                SALogger.log("Errore  ", response);
            }

        } catch (JSONException e) {
            result = new SAPError("Error: " + e.getMessage(), SAPError.TipiErrori.CAST);
            SALogger.log("PROCESSOR trasparenzaUpdate", e.getMessage());
        } catch (SocketTimeoutException e) {
            SALogger.log("PROCESSOR trasparenzaUpdate", e.getMessage());
            result = new SAPError("Errore nella comunicazione: " + e.getMessage(), SAPError.TipiErrori.BAD_REQUEST);
        } catch (UnsupportedEncodingException e) {
            SALogger.log("PROCESSOR trasparenzaUpdate", e.getMessage());
            result = new SAPError("Errore nella comunicazione: " + e.getMessage(), SAPError.TipiErrori.BAD_REQUEST);
        } catch (ClientProtocolException e) {
            SALogger.log("PROCESSOR trasparenzaUpdate", e.getMessage());
            result = new SAPError("Errore nella comunicazione: " + e.getMessage(), SAPError.TipiErrori.BAD_REQUEST);
        } catch (IOException e) {
            SALogger.log("PROCESSOR trasparenzaUpdate", e.getMessage());
            result = new SAPError("Errore nella comunicazione: " + e.getMessage(), SAPError.TipiErrori.BAD_REQUEST);
        } catch (Exception e) {
            SALogger.log("PROCESSOR trasparenzaUpdate", e.getMessage());
            result = new SAPError("Errore nella comunicazione: " + e.getMessage(), SAPError.TipiErrori.GENERIC_ERROR);
        }
        return result;
    }


    public SAPError sendTermine(String json, String tipoModulo) {
        String resultString = null;
        SAPError result = null;

        try {

            Log.i(TAG, json);
            SALogger.log("PROCESSOR sendTermine json", json);
            String response = RestClient.settaTermine(json, tipoModulo.equalsIgnoreCase("trasparenza") ? "ServiceTrasparenza" : "ServiceSversamento");
            if (!response.toLowerCase().contains("bad request")) {
                ModuloSettaArrivoResponse saveResult = new ModuloSettaArrivoResponse();

                saveResult.fillObjectfromJSON(new JSONObject(response));
                if (!saveResult.IsSuccess)
                    if (saveResult.FormErrors != null && saveResult.FormErrors.size() > 0) {
                        result = new SAPError(saveResult.FormErrors.get(0).getErrorDescription(), SAPError.TipiErrori.getTipoErrore(saveResult.FormErrors.get(0).getErrorCode()));
                        resultString = "Error :" + saveResult.FormErrors.get(0).getErrorDescription();
                        SALogger.log("PROCESSOR trasparenzaUpdate", resultString);
                    } else {
                        if (saveResult.getError().getErrorCode() == 102)
                            Login();
                        result = new SAPError(saveResult.getError().getErrorDescription(), SAPError.TipiErrori.getTipoErrore(saveResult.getError().getErrorCode()));
                        resultString = "Error :" + saveResult.getError().getErrorDescription();
                        SALogger.log("PROCESSOR trasparenzaUpdate", resultString);
                    }
            } else {
                result = new SAPError("Errore nella comunicazione", SAPError.TipiErrori.BAD_REQUEST);
                SALogger.log("Errore  ", response);
            }

        } catch (JSONException e) {
            result = new SAPError("Error: " + e.getMessage(), SAPError.TipiErrori.CAST);
            SALogger.log("PROCESSOR trasparenzaUpdate", e.getMessage());
        } catch (SocketTimeoutException e) {
            SALogger.log("PROCESSOR trasparenzaUpdate", e.getMessage());
            result = new SAPError("Errore nella comunicazione: " + e.getMessage(), SAPError.TipiErrori.BAD_REQUEST);
        } catch (UnsupportedEncodingException e) {
            SALogger.log("PROCESSOR trasparenzaUpdate", e.getMessage());
            result = new SAPError("Errore nella comunicazione: " + e.getMessage(), SAPError.TipiErrori.BAD_REQUEST);
        } catch (ClientProtocolException e) {
            SALogger.log("PROCESSOR trasparenzaUpdate", e.getMessage());
            result = new SAPError("Errore nella comunicazione: " + e.getMessage(), SAPError.TipiErrori.BAD_REQUEST);
        } catch (IOException e) {
            SALogger.log("PROCESSOR trasparenzaUpdate", e.getMessage());
            result = new SAPError("Errore nella comunicazione: " + e.getMessage(), SAPError.TipiErrori.BAD_REQUEST);
        } catch (Exception e) {
            SALogger.log("PROCESSOR trasparenzaUpdate", e.getMessage());
            result = new SAPError("Errore nella comunicazione: " + e.getMessage(), SAPError.TipiErrori.GENERIC_ERROR);
        }
        return result;
    }


    public SAPError sendAttach(String protocollo, String nome, String request, String tipoModulo) {
        String resultString = null;
        SAPError result = null;
        try {
            String response = RestClient.TrasferimentoAllegati(token, protocollo, nome, request, tipoModulo);
            if (!response.toLowerCase().contains("bad request")) {
                SendFileResponse saveResult = new SendFileResponse();
                saveResult.fillObjectfromJSON(new JSONObject(response));
                if (!saveResult.IsSuccess)
                    if (saveResult.FormErrors != null && saveResult.FormErrors.size() > 0) {
                        result = new SAPError(saveResult.FormErrors.get(0).getErrorDescription(), SAPError.TipiErrori.getTipoErrore(saveResult.FormErrors.get(0).getErrorCode()));
                        resultString = "Error :" + saveResult.FormErrors.get(0).getErrorDescription();
                        SALogger.log("PROCESSOR trasparenzaUpdate", resultString);
                    } else {
                        if (saveResult.getError().getErrorCode() == 102)
                            Login();
                        result = new SAPError(saveResult.getError().getErrorDescription(), SAPError.TipiErrori.getTipoErrore(saveResult.getError().getErrorCode()));
                        resultString = "Error :" + saveResult.getError().getErrorDescription();
                        SALogger.log("PROCESSOR trasparenzaUpdate", resultString);
                    }
            } else {
                result = new SAPError("Errore nella comunicazione", SAPError.TipiErrori.BAD_REQUEST);
                SALogger.log("Errore  " + protocollo, response);
            }

        } catch (JSONException e) {
            result = new SAPError("Error: " + e.getMessage(), SAPError.TipiErrori.CAST);
            SALogger.log("PROCESSOR trasparenzaUpdate", e.getMessage());
        } catch (SocketTimeoutException e) {
            SALogger.log("PROCESSOR trasparenzaUpdate", e.getMessage());
            result = new SAPError("Errore nella comunicazione: " + e.getMessage(), SAPError.TipiErrori.BAD_REQUEST);
        } catch (UnsupportedEncodingException e) {
            SALogger.log("PROCESSOR trasparenzaUpdate", e.getMessage());
            result = new SAPError("Errore nella comunicazione: " + e.getMessage(), SAPError.TipiErrori.BAD_REQUEST);
        } catch (ClientProtocolException e) {
            SALogger.log("PROCESSOR trasparenzaUpdate", e.getMessage());
            result = new SAPError("Errore nella comunicazione: " + e.getMessage(), SAPError.TipiErrori.BAD_REQUEST);
        } catch (IOException e) {
            SALogger.log("PROCESSOR trasparenzaUpdate", e.getMessage());
            result = new SAPError("Errore nella comunicazione: " + e.getMessage(), SAPError.TipiErrori.BAD_REQUEST);
        } catch (Exception e) {
            SALogger.log("PROCESSOR trasparenzaUpdate", e.getMessage());
            result = new SAPError("Errore nella comunicazione: " + e.getMessage(), SAPError.TipiErrori.GENERIC_ERROR);
        }

        return result;
    }


    public byte[] compressJpegFile(byte[] foto) {
        byte[] fileContent = null;
        File dir = new File(Environment.getExternalStorageDirectory().getPath() + "/sappandroidCLOPT/");
        BitmapFactory.Options imageOpts = new BitmapFactory.Options();
        Bitmap thumb = Bitmap.createScaledBitmap(BitmapFactory.decodeByteArray(foto, 0, foto.length, imageOpts), 800, 560, false);
        ByteArrayOutputStream stream = new ByteArrayOutputStream();
        thumb.compress(Bitmap.CompressFormat.JPEG, 100, stream);
        fileContent = stream.toByteArray();
        BufferedOutputStream bos = null;
        try {
            File flfoto = new File(dir, "foto_temp.jpg");
            bos = new BufferedOutputStream(new FileOutputStream(flfoto));
            bos.write(fileContent);
            bos.flush();
            bos.close();
        } catch (FileNotFoundException e1) {
            SALogger.log("PROCESSOR trasparenzaUpdate", e1.getMessage());
        } catch (IOException e) {
            SALogger.log("PROCESSOR trasparenzaUpdate", e.getMessage());
        } finally {
            try {
                if (bos != null)
                    bos.close();
            } catch (IOException e) {
                SALogger.log("PROCESSOR trasparenzaUpdate", e.getMessage());
            }
        }
        return fileContent;
    }

    private void Login() {
        File homedir = new File(Environment.getExternalStorageDirectory().getPath() + "/sappandroidCLOPT/");
        File logged = new File(homedir, "user.data");
        if (logged.exists()) {
            Utente user = new Utente();
            user = (Utente) Serializer.DeserializeObject(logged.getPath());
            LoginManager lm = new LoginManager(ctx, user.userid, user.password, user.alfaNum);
            lm.Login(false);
        }

    }

}