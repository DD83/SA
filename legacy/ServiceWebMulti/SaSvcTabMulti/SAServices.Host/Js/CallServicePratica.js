
function praticaInsertJSON() {
    var CLO1 = { "IdClo": 1, "DataChiamata": new Date(), "Principale": true };
    var CLO2 = { "IdClo": 2, "DataChiamata": new Date(), "Principale": false };
    var Veicolo1 = { "IdModello": 1, "Targa": 'DB7865D', "IdAssicurazione": 1 };
    var Veicolo2 = { "IdModello": 2, "Targa": 'AC7865D', "IdAssicurazione": 2 };
    var Pratica = {"IdCorpoChiamante":1,"IdComune":2,"IdCircoscrizione":3,
                    "IdTipoStrada":1,"Indirizzo":'Via Po,5',"NomeAutostrada":'A1',"KmAutostrada":12,"DirezioneAutostrada":'MILANO'
                    ,"DescrizioneIncidente":'Prova',"MqChiazza":12.10,"MlStriscia":1.00,"MqDetriti":3.00,"Dm460":1.01,
                    "IncidenteMortale":true,"IncidenteConFeriti":false,"ListaCLO":[CLO1,CLO2],"ListaVeicoli":[Veicolo1,Veicolo2]};
                var data = { "IDPratica": 6 };
                alert('Pippo');
    $.ajax(
    {
        type: "GET",
        contentType: "application/json; charset=utf-8",
        url:  "Svc/Pratica.svc/Prova",
        data: '{"_Str":"Ciao"}',
        dataType: "json",
        success: function (result) {
            alert(result.d); 

        },
        error: function () { alert("PraticaInsert Not Done"); }
    });
}