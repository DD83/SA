package com.org.sappPT.services;

import android.app.Service;
import android.content.Context;
import android.content.Intent;
import android.os.Handler;
import android.os.IBinder;
import android.widget.Toast;

import com.org.sappPT.db.DatabaseHelper;
import com.org.sappPT.entities.anagrafica.Task;
import com.org.sappPT.utils.NetworkManager;
import com.org.sappPT.utils.SALogger;
import com.org.sappPT.webservice.WebServiceHelper;

public class TaskService extends Service {
	//private static final String TAG = "TaskService";
	public static boolean STARTED=false;
	public TaskService me;
	private Handler mPeriodicEventHandler;
	public Context cont;
    private final int PERIODIC_EVENT_TIMEOUT = 120*1000;
    private final int PERIODIC_EVENT_PAUSA = 5*1000;
    Task tsk = null;
	
	@Override
	public IBinder onBind(Intent intent) {
		return null;
	}
	
	@Override
    public void onCreate() {
      super.onCreate();

      mPeriodicEventHandler = new Handler();
      mPeriodicEventHandler.postDelayed(doPeriodicTask, 10000);
      me = this;
      cont = this.getApplicationContext();
    }

	public Task eseguiTask(Task tsk){
		//boolean send=true;
		WebServiceHelper helper=null;
        try {
        	if(tsk!=null){
        		//System.gc();
        		switch(tsk.idTipoTask){
        		case Task.UPDATETRASPARENZA:
        			helper=new WebServiceHelper(cont,WebServiceHelper.UPDATE,"trasparenza");
        			break;
        		case Task.INVIOFOTOTRASPARENZA:
        			helper=new WebServiceHelper(cont,WebServiceHelper.PHOTO,"trasparenza");
        			break;
        		case Task.INVIOARRIVOTRASPARENZA:
        			helper=new WebServiceHelper(cont,WebServiceHelper.ARRIVO,"trasparenza");
        			break;
        		case Task.UPDATESVERSAMENTO:
        			helper=new WebServiceHelper(cont,WebServiceHelper.UPDATE,"sversamento");
        			break;
        		case Task.INVIOFOTOSVERSAMENTO:
        			helper=new WebServiceHelper(cont,WebServiceHelper.PHOTO,"sversamento");
        			break;
        		case Task.INVIOARRIVOSVERSAMENTO:
        			helper=new WebServiceHelper(cont,WebServiceHelper.ARRIVO,"sversamento");
        			break;
        		case Task.INVIOTERMINESVERSAMENTO:
        			helper=new WebServiceHelper(cont,WebServiceHelper.TERMINE,"sversamento");
        			break;
//        		case Task.GETCAI:
//        			helper=new WebServiceHelper(cont,WebServiceHelper.GETIDCAI,"sversamento");
//        			break;
        		}
        		if(helper!=null)
        			helper.execute(tsk);
        	}
			tsk=UpdateTask(tsk);
		} catch (Exception e) {
			SALogger.log("TASK SERVICE", e.getMessage());
			}
        return tsk;
	}
	
	private Task UpdateTask(Task tsk){
		DatabaseHelper dbh=new DatabaseHelper(cont);
		try{
			 tsk=dbh.getFirstActivedTask();
			 if(tsk!=null){
					tsk.setPausa(1);
					dbh.updateTask(tsk);
				}
		} catch (Exception e) {
			SALogger.log("TASK SERVICE UpdateTask", e.getMessage());
		}finally{dbh.close();}
		return tsk;
	}
	
    private Runnable doPeriodicTask = new Runnable()
    {
        public void run() 
        {
            boolean brecca=false;
            	if(NetworkManager.checkStatusNetwork(cont)){
            		  tsk = eseguiTask(tsk);
            		  if(tsk==null)
            			  brecca=true;
            		  else
            			  brecca=false;
            	}else{brecca=true;}
           if(brecca)
        	   mPeriodicEventHandler.postDelayed(doPeriodicTask, PERIODIC_EVENT_TIMEOUT);
           else
        	   mPeriodicEventHandler.postDelayed(doPeriodicTask, PERIODIC_EVENT_PAUSA);
        }
    };

	@Override
	public void onDestroy() {
		SALogger.log("TASK SERVICE Stop", "");
		this.STARTED = false;
	}
	
	@Override
	public void onStart(Intent intent, int startid) {
		Toast.makeText(this, "TaskService Started", Toast.LENGTH_LONG).show();

		SALogger.log("TASK SERVICE Start", "");
		/* try {
			//Thread.sleep(60000);
		} catch (InterruptedException e) {
			// TODO Auto-generated catch block
			e.printStackTrace();
		}*/
		//this.stopSelf();
		
	}
	
	/*@Override
	public int onStartCommand(Intent intent, int flags, int startId) {
		boolean brecca=false;
        if(!NetworkManager.checkStatusNetwork(cont)){
        	brecca=true;
        }else{
        	//Task tsk=null;
        //	do{
        		if(NetworkManager.checkStatusNetwork(cont)){
        		  tsk=eseguiTask(tsk);
        		  mPeriodicEventHandler.postDelayed(doPeriodicTask, PERIODIC_EVENT_PAUSA);
        		  brecca=false;
        		}else{brecca=true;}
        	//}while(tsk!=null);
        }
       if(brecca)
    	   mPeriodicEventHandler.postDelayed(doPeriodicTask, PERIODIC_EVENT_TIMEOUT);
       else
        me.stopSelf();

		return super.onStartCommand(intent, flags, startId);
	}*/
    
}