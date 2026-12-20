package com.org.sappPT.webservice;

import java.io.File;
import java.util.Date;

import com.org.sappPT.db.DatabaseHelper;
import com.org.sappPT.entities.AuthorizationToken;
import com.org.sappPT.entities.Utente;
import com.org.sappPT.entities.anagrafica.Task;
import com.org.sappPT.entities.moduli.ModuloBase;
import com.org.sappPT.entities.moduli.ModuloSversamento;
import com.org.sappPT.entities.moduli.ModuloTrasparenza;
import com.org.sappPT.errors.SAPError;
import com.org.sappPT.utils.JSonBuilder;
import com.org.sappPT.utils.SALogger;
import com.org.sappPT.utils.SchedaStorer;
import com.org.sappPT.utils.Serializer;

import android.content.Context;
import android.os.Environment;

public class WebServiceHelper {
    public static final int UPDATE = 10001;
    public static final int PHOTO = 10002;
    public static final int ARRIVO = 10003;
    public static final int TERMINE = 10004;

//	public static final int GETIDCAI = 10005;

    private int action = -1;
    private Context context;
    private String securityToken;
    private String tipoModulo;

    public WebServiceHelper(Context context, int action, String tipoModulo) {
        this.action = action;
        this.context = context;
        this.tipoModulo = tipoModulo;
        File homedir = new File(Environment.getExternalStorageDirectory()
                .getPath() + "/sappandroidCLOPT/");
        if (!homedir.exists())
            homedir.mkdirs();
        File logged = new File(homedir, "user.data");
        Utente user = new Utente();
        user = (Utente) Serializer.DeserializeObject(logged.getPath());
        securityToken = user.getSecurityToken();
    }

    private SAPError trasparenzaModulo(Context context, ModuloBase modulo,
                                       String json) {
        /*
		 * MySecurityApp appState =null; appState =
		 * ((MySecurityApp)context.getApplicationContext());
		 */
        SAPError result = null;
        Processor processor = new Processor(context, securityToken);
        if (modulo instanceof ModuloTrasparenza)
            if (json != null && !json.equalsIgnoreCase("")) {
                AuthorizationToken aut = new AuthorizationToken();
                aut.setSecurityToken(securityToken);
                json = json.replace("\"AuthorizationToken\":{}",
                        "\"AuthorizationToken\":" + JSonBuilder.toJson(aut));
                result = processor.trasparenzaUpdate(modulo.getProtocollo(),
                        json);
            } else
                result = processor
                        .trasparenzaUpdate((ModuloTrasparenza) modulo);
        else if (json != null && !json.equalsIgnoreCase("")) {
            AuthorizationToken aut = new AuthorizationToken();
            aut.setSecurityToken(securityToken);
            json = json.replace("\"AuthorizationToken\":{}",
                    "\"AuthorizationToken\":" + JSonBuilder.toJson(aut));
            result = processor.sversamentoUpdate(modulo.getProtocollo(), json);
        } else
            result = processor.sversamentoUpdate((ModuloSversamento) modulo);
        return result;
    }

    public void execute(Task tsk) {
        tsk = doInBackground(tsk);
        onPostExecute(tsk);
    }

    private SAPError sendAttach(Context context, String protocollo,
                                String nome, String fotoPath, String tipoModulo) {
        SAPError result = null;
        Processor processor = new Processor(context, securityToken);
        result = processor.sendAttach(protocollo, nome, fotoPath, tipoModulo);
        return result;
    }

    private SAPError sendArrivo(Context context, String protocollo,
                                Date dataArrivo, Double latitudine, Double longitudine,
                                String json, String tipoModulo) {
        SAPError result = null;
        Processor processor = new Processor(context, securityToken);
        if (json != null && !json.equalsIgnoreCase("")) {
            AuthorizationToken aut = new AuthorizationToken();
            aut.setSecurityToken(securityToken);
            json = json.replace("\"AuthorizationToken\":{}",
                    "\"AuthorizationToken\":" + JSonBuilder.toJson(aut));
            result = processor.sendArrivo(json, tipoModulo);
        } else
            result = processor.sendArrivo(protocollo, dataArrivo, latitudine,
                    longitudine, tipoModulo);
        return result;
    }


//	private SAPError getCAI(Context context, String protocollo,
//			Date dataArrivo, Double latitudine, Double longitudine,
//			String json, String tipoModulo) {
//		SAPError result = null;
//		Processor processor = new Processor(context, securityToken);
//		/*if (json != null && !json.equalsIgnoreCase("")) {
//			AuthorizationToken aut = new AuthorizationToken();
//			aut.setSecurityToken(securityToken);
//			json = json.replace("\"AuthorizationToken\":{}",
//					"\"AuthorizationToken\":" + JSonBuilder.toJson(aut));
//			result = processor.sendArrivo(json, tipoModulo);
//		} else
//			result = processor.sendArrivo(protocollo, dataArrivo, latitudine,
//					longitudine, tipoModulo);*/
//		359175, com.org.sappPT.utils.Utility.MD5Hash("359175" + PAROLA)
//		return result;
//	}


    private SAPError sendTermine(Context context, String json, String tipoModulo) {
        SAPError result = null;
        Processor processor = new Processor(context, securityToken);
        AuthorizationToken aut = new AuthorizationToken();
        aut.setSecurityToken(securityToken);
        json = json.replace("\"AuthorizationToken\":{}",
                "\"AuthorizationToken\":" + JSonBuilder.toJson(aut));
        result = processor.sendTermine(json, tipoModulo);
        return result;
    }

    protected Task doInBackground(Task arg) {
        Task tsk = arg;
        SchedaStorer sd = new SchedaStorer(tipoModulo, tsk.protocollo, context);
        SAPError result = null;
        switch (action) {
            case UPDATE:
                try {
                    ModuloBase modulo = (ModuloBase) sd.get();
                    modulo.setPhotos(null);
                    modulo.setFoto(null);
                    result = trasparenzaModulo(context, modulo, tsk.getJSON());
                    modulo = null;
                    if (result != null
                            && !result
                            .getErrore()
                            .equalsIgnoreCase(
                                    "Documento "
                                            + tipoModulo
                                            + " non aggiornabile poiché ha superato il primo step di validazione")) {
                        tsk.setErrore(result.getErrore());
                        tsk.setCodeError(result.getTipoErrore());
                    } else
                        tsk.setErrore(null);

                } catch (Exception e) {
                    SALogger.log("TASK SERVICE", e.getMessage());
                    tsk.setErrore(e.getMessage());
                    tsk.setCodeError(SAPError.TipiErrori.GENERIC_ERROR);
                }
                break;
            case PHOTO:
                try {
                    if (sd.exists(tsk.getDescrizione())) {
                        String fotoPath = sd.getPathFoto(tsk.getDescrizione());
                        result = sendAttach(context, tsk.protocollo,
                                tsk.getDescrizione(), fotoPath, tipoModulo);
                        if (result != null) {
                            tsk.setErrore(result.getErrore());
                            tsk.setCodeError(result.getTipoErrore());
                        } else
                            tsk.setErrore(null);
                    } else
                        tsk.setErrore(null);
                } catch (Exception e) {
                    SALogger.log("TASK SERVICE", e.getMessage());
                    tsk.setErrore(e.getMessage());
                    tsk.setCodeError(SAPError.TipiErrori.GENERIC_ERROR);
                }

                break;
            case ARRIVO:
                try {
                    sd = new SchedaStorer(tipoModulo, tsk.protocollo, context);
                    ModuloBase modulo = sd.get();
                    result = sendArrivo(context, tsk.protocollo,
                            modulo.getDataArrivo(), modulo.getLatRilevamento(),
                            modulo.getLngRilevamento(), tsk.getJSON(), tipoModulo);
                    if (result != null
                            && !result
                            .getErrore()
                            .equalsIgnoreCase(
                                    "Error :Documento Trasparenza non aggiornabile poichè ha superato il primo step di validazione")
                            && !result
                            .getErrore()
                            .equalsIgnoreCase(
                                    "Error :Documento Sversamento non aggiornabile poichè ha superato il primo step di validazione")) {
                        tsk.setErrore(result.getErrore());
                        tsk.setCodeError(result.getTipoErrore());
                    } else
                        tsk.setErrore(null);
                    modulo = null;

                } catch (Exception e) {
                    SALogger.log("TASK SERVICE", e.getMessage());
                    tsk.setErrore(e.getMessage());
                    tsk.setCodeError(SAPError.TipiErrori.GENERIC_ERROR);
                }

                break;
            case TERMINE:
                try {
                    result = sendTermine(context, tsk.getJSON(), tipoModulo);
                    if (result != null
                            && !result
                            .getErrore()
                            .equalsIgnoreCase(
                                    "Error :Documento Trasparenza non aggiornabile poichè ha superato il primo step di validazione")
                            && !result
                            .getErrore()
                            .equalsIgnoreCase(
                                    "Error :Documento Sversamento non aggiornabile poichè ha superato il primo step di validazione")) {
                        tsk.setErrore(result.getErrore());
                        tsk.setCodeError(result.getTipoErrore());
                    } else
                        tsk.setErrore(null);

                } catch (Exception e) {
                    SALogger.log("TASK SERVICE", e.getMessage());
                    tsk.setErrore(e.getMessage());
                    tsk.setCodeError(SAPError.TipiErrori.GENERIC_ERROR);
                }
                break;
//		case GETIDCAI:
//			try {
//				sd = new SchedaStorer(tipoModulo, tsk.protocollo, context);
//				ModuloBase modulo = sd.get();
//				result = sendArrivo(context, tsk.protocollo,
//						modulo.getDataArrivo(), modulo.getLatRilevamento(),
//						modulo.getLngRilevamento(), tsk.getJSON(), tipoModulo);
//				if (result != null
//						&& !result
//								.getErrore()
//								.equalsIgnoreCase(
//										"Error :Documento Trasparenza non aggiornabile poichè ha superato il primo step di validazione")
//						&& !result
//								.getErrore()
//								.equalsIgnoreCase(
//										"Error :Documento Sversamento non aggiornabile poichè ha superato il primo step di validazione")) {
//					tsk.setErrore(result.getErrore());
//					tsk.setCodeError(result.getTipoErrore());
//				} else
//					tsk.setErrore(null);
//				modulo = null;
//
//			} catch (Exception e) {
//				SALogger.log("TASK SERVICE", e.getMessage());
//				tsk.setErrore(e.getMessage());
//				tsk.setCodeError(SAPError.TipiErrori.GENERIC_ERROR);
//			}
//			break;
        }
        sd = null;
        return tsk;
    }

    protected void onPostExecute(Task result) {
        SchedaStorer sd = new SchedaStorer(tipoModulo, result.protocollo,
                context);
        switch (action) {
            case UPDATE:
                if (result.getErrore() == null || result.getErrore().equals("")) {
                    try {
                        // sd.copiaModulo();
                        sd.delete();
                    } catch (Exception e) {
                        SALogger.log("Copia modulo error", e.getMessage());
                    }
                } else if (result.getCodeError() == SAPError.TipiErrori.PERMISSION_ERROR) {
                    ModuloBase modulo = sd.get();
                    modulo.setInviato(false);
                    sd.salva(modulo);
                }
                break;
            case PHOTO:
                if (result.getErrore() == null || result.getErrore().equals("")) {
                    try {
                        sd.copiaFoto(result.getDescrizione());
                        sd.deleteFoto(result.getDescrizione());
                    } catch (Exception e) {
                        SALogger.log("Copia foto error", e.getMessage());
                    }
                }
                break;
            case ARRIVO:
                break;
            case TERMINE:
                break;
        }
        if (result.getErrore() == null || result.getErrore().equals(""))
            result.setDataFine(new Date());

        result.setPausa(0);
        updateTask(result);
        sd = null;
        result = null;
    }

    private void updateTask(Task tsk) {
        DatabaseHelper dbh = new DatabaseHelper(context);
        try {
            if (tsk.getCodeError() == SAPError.TipiErrori.PERMISSION_ERROR)
                dbh.deleteTask(tsk);
            else
                dbh.updateTask(tsk);
        } catch (Exception e) {
            SALogger.log("TASK SERVICE UpdateTask", e.getMessage());
        } finally {
            dbh.close();
        }
    }
}