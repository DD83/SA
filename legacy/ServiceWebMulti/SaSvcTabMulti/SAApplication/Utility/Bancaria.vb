Imports System.Text
Imports System.Globalization

Namespace Utility
    ''' <summary>
    '''Data la particolarità del calcolo IBAN 
    '''(fa una funzione MODULO 97 con dei valori che eccedono i limiti di double) 
    '''ho dovuto farmi in casa una funzione di divisione e l'ho realizzata "come si faceva a scuola".
    '''questo perchè l'IBAN "italiano" è standardizzato a 27 caratteri.
    '''
    '''Il Codice IBAN per l'Italia è composto da:
    '''
    '''2 caratteri per il codice dello stato 
    '''2 caratteri per il check digit 
    '''1 carattere CIN 
    '''5 caratteri ABI 
    '''5 caratteri CAB 
    '''12 caratteri Conto Corrente
    '''
    '''Per l'IBAN esistono due algoritmi diversi rispettivamente 
    '''per il calcolo check digit e verifica del check digit
    '''
    '''Calcolo
    '''Si prende il codice BBAN, a questo si antepone il codice dello stato seguito da due zeri.
    '''Si spostano i primi 4 caratteri in fondo alla stringa ottenuta
    '''Si applica la tabella di conversione sostituendo i caratteri
    '''alfabetici: ABCDEFGHIJKLMNOPQRSTUVWXYZ con il loro valore posizionale nella 
    '''stringa incrementato di 10 (A = 0).
    '''Alla stringa (stringona) ottenuta convertita in numero si applica il modulo 
    '''(resto della divisione intera) 97.
    '''Si toglie il resto da 98, il risultato è un numero da 1 a 98 che rappresenta 
    '''il check digit (va sempre convertito su due cifre aggiungendo eventualmente uno 
    '''zero se il check digit è di una sola cifra).
    '''
    '''Verifica
    '''Si prende il codice IBAN
    '''Si spostano i primi 4 caratteri in fondo al codice IBAN
    '''Si applica la tabella di conversione descritta nel calcolo
    '''Si applica il modulo 97
    '''Se il check digit è corretto il resto dell'operazione è 1       
    ''' </summary>
    ''' <remarks></remarks>
    Public Class Bancaria

        ''' <summary>
        ''' Questa classe permette di creare, partendo dal numero di conto corrente dal codice ABI e dal codice CAB, un oggetto capace di calcolare e verificare tutti gli altri codici bancari.
        ''' In particolare la classe permette di calcolare e verificare il codice CIN, il codice IBAN ed il codice BBAN.
        ''' </summary>
        ''' <remarks></remarks>

        Private Const L_CONTO As Integer = 12
        Private Const L_ABI As Integer = 5
        Private Const L_CAB As Integer = 5

        Private Const Divisore97 As Integer = 97

        Private Function NormalizzaDati(ByVal codice As String, ByVal lunghezza As Integer) As String
            codice = codice.Trim()
            Dim k As Integer = codice.Length
            If k < lunghezza Then
                codice = "".PadLeft(lunghezza, "0"c) + codice
                k += lunghezza
            End If

            k -= lunghezza

            If k < 0 Then k = 0

            codice = codice.Substring(k)

            Return codice.ToUpper

        End Function

        ''' <summary>
        ''' Questo metodo restituisce il numero di conto corrente bancario privo di spazi e di zeri.
        ''' </summary>
        ''' <param name="contoCorrenteValue"></param>
        ''' <returns></returns>
        ''' <remarks></remarks>
        ''' 
        Public Function NormalizzaContoCorrente(ByVal contoCorrenteValue As String) As String
            contoCorrenteValue = contoCorrenteValue.Trim()

            Dim k As Integer = contoCorrenteValue.IndexOf(" "c)

            While k >= 0
                contoCorrenteValue = contoCorrenteValue.Remove(k, 1)
                k = contoCorrenteValue.IndexOf(" "c)
            End While

            Return NormalizzaDati(contoCorrenteValue, L_CONTO)

        End Function

        ''' <summary>
        ''' Questo metodo verifica l'esattezza del codice CIN passato in entrata in riferimento agli altri codici bancari forniti in ingresso.
        ''' Per effettuare questa operazione il sistema effettuerà il calcolo esatto del codice e lo confronterà con quello fornito in ingresso.
        ''' </summary>
        ''' <param name="Cin"></param>
        ''' <param name="Abi"></param>
        ''' <param name="Cab"></param>
        ''' <param name="ContoCorrente"></param>
        ''' <returns></returns>
        ''' <remarks></remarks>
        Public Function VerificaCin(ByVal Cin As String, ByVal Abi As String, ByVal Cab As String, ByVal ContoCorrente As String) As Boolean
            Return Cin = CalcolaCin(Abi, Cab, ContoCorrente)
        End Function

        ''' <summary>
        ''' Questo metodo permette il calcolo del codice CIN partendo dai codici ABI, CAB e numero conto corrente bancario.<br />
        ''' <br />
        ''' Il CIN (Control Internal Number) è una lettera dell’alfabeto che rappresenta un checksum per ABI, CAB e Numero di conto corrente. 
        ''' Per calcolare il CIN il metodo segue i seguenti passi:<br />
        ''' - Ottiene una stringa concatenando ABI, CAB e Numero di conto (davanti al numero di conto si aggiunge tanti zeri quanti sono necessari a far sì che la stringa sia di 22 caratteri) <br />
        ''' - Converte ogni carattere in posizione dispari (primo, terzo, quinto…) in una cifra tra 0 e 25, in base al seguente schema:<br />
        '''       A oppure 0 => 1, B oppure 1 => 0, C oppure 2 => 5, D oppure 3 => 7, E oppure 4 => 9, F oppure 5 => 13, G oppure 6 => 15, H oppure 7 => 17, I oppure 8 => 19, J oppure 9 => 21, K => 2, L => 4, M => 18, N => 20, O => 11, P => 3, Q => 6, R => 8, S => 12, T => 14, U => 16, V => 10, W => 22, X => 25, Y=> 24, Z => 23<br/>
        ''' - Converte ogni carattere alfabetico in posizione pari (secondo, quarto…) in una cifra tra 0 e 25 (A=0, B=1, …, K=10, …, Z=25).<br/> 
        ''' - Somma le cifre così ottenute.<br/> 
        ''' - Divide per 26: al resto della divisione (mod26) si fa corrispondere una lettera dell’alfabeto (0=A, 1=B, …, 25=Z)<br/> 
        ''' E’ da notare che i caratteri in posizione pari vanno convertiti solo se sono lettere: se sono già numeri non è necessaria alcuna conversione.
        ''' </summary>
        ''' <param name="Abi"></param>
        ''' <param name="Cab"></param>
        ''' <param name="ContoCorrente"></param>
        ''' <returns></returns>
        ''' <remarks></remarks>
        Public Function CalcolaCin(ByVal Abi As String, ByVal Cab As String, ByVal ContoCorrente As String) As String
            ' costanti e variabili per calcolo pesi 
            Const numeri As String = "0123456789"
            Const lettere As String = "ABCDEFGHIJKLMNOPQRSTUVWXYZ-. "
            Const DIVISORE As Integer = 26

            Dim listaPari As Integer() = {0, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, _
            12, 13, 14, 15, 16, 17, 18, 19, 20, 21, 22, 23, 24, 25, 26, 27, 28}

            Dim listaDispari As Integer() = {1, 0, 5, 7, 9, 13, 15, 17, 19, 21, 2, 4, _
            18, 20, 11, 3, 6, 8, 12, 14, 16, 10, 22, 25, 24, 23, 27, 28, 26}

            ' normalizzazione dati 

            If Abi.Length <> L_ABI Then Abi = NormalizzaDati(Abi, L_ABI)
            If Cab.Length <> L_CAB Then Cab = NormalizzaDati(Cab, L_CAB)
            ContoCorrente = NormalizzaContoCorrente(ContoCorrente)
            If ContoCorrente.Length <> L_CONTO Then ContoCorrente = ContoCorrente.PadRight(L_CONTO)

            ' codice normalizzato 
            Dim codice As String = Abi & Cab & ContoCorrente

            ' calcolo valori caratteri 
            Dim somma As Integer = 0

            Dim c As Char() = codice.ToUpper().ToCharArray()
            For k As Integer = 0 To (L_CONTO + L_ABI + L_CAB) - 1

                Dim i As Integer = numeri.IndexOf(c(k))

                If i < 0 Then i = lettere.IndexOf(c(k))

                ' se ci sono caratteri errati usciamo con un valore 
                ' impossibile da trovare sul cin 

                If i < 0 Then Return Environment.NewLine

                If (k Mod 2) = 0 Then
                    ' valore dispari 
                    somma += listaDispari(i)
                Else
                    ' valore pari 
                    somma += listaPari(i)
                End If
            Next

            Return lettere.Substring(somma Mod DIVISORE, 1)
        End Function

        ''' <summary>
        ''' Questo metodo permette la verifica del codice IBAN fornito come parametro d'ingresso. <br/>
        ''' Per effettuare questa verifica il metodo compie le seguenti operazione:<br />
        ''' - Trasforma il codice spostando i primi 4 caratteri dell'IBAN  in fondo al codice.<br />
        ''' - Applica la tabella di conversione descritta nel calcolo.<br />
        ''' - Applica il modulo 97.<br />
        ''' Se l'IBAN in ingresso è corretto il resto dell'operazione deve essere uguale ad 1.
        ''' </summary>
        ''' <param name="IBAN"></param>
        ''' <returns></returns>
        ''' <remarks></remarks>
        Public Function CheckIBAN(ByVal IBAN As String) As Boolean
            Dim codice As String = NormalizzaIBAN(IBAN)

            codice = codice.Substring(4) + codice.Substring(0, 4)

            Dim r As String() = DivisioneIntera(AlfaToNumber(codice), Divisore97.ToString())

            Dim resto As Integer = Integer.Parse(r(1))

            Return (resto = 1)

        End Function

        ''' <summary>
        ''' Il BBAN (Basik Bank Account Number) è la coordinata bancaria nazionale che consente di identificare, in maniera standard ed univoca, il conto corrente del beneficiario permettendo all'ordinante o alla banca di quest'ultimo di verificarne la correttezza grazie alla presenza del carattere di controllo.
        ''' La struttura del codice BBAN è fissa ed è dettata, per il nostro paese, dall'ABI (Associazione Bancaria Italiana); la lunghezza di 23 caratteri è fissa ed è composta come segue:
        '''     CIN (1 lettera) + ABI (5 cifre) + CAB (5 cifre) + Numero Conto Corrente (12 Caratteri)
        ''' Il BBAN non puo' contenere caratteri speciali, deve essere composto da numeri e lettere maiuscole; il numero conto effettivo deve essere allineato a destra e riempito, eventualmente, di zeri a sinistra fino all'effettivo riempimento del campo.
        ''' </summary>
        ''' <param name="Abi"></param>
        ''' <param name="Cab"></param>
        ''' <param name="ContoCorrente"></param>
        ''' <param name="Cin"></param>
        ''' <returns></returns>
        ''' <remarks></remarks>
        Public Function CalcolaBBAN(ByVal Abi As String, ByVal Cab As String, ByVal ContoCorrente As String, Optional ByVal Cin As String = "") As String
            Dim codice As String

            If Cin = "" Then Cin = CalcolaCin(Abi, Cab, ContoCorrente)
            codice = Cin & NormalizzaDati(Abi, L_ABI) & NormalizzaDati(Cab, L_CAB) & NormalizzaContoCorrente(ContoCorrente)

            Return codice

        End Function

        ''' <summary>
        ''' Questo metodo permette di calcolare il check digit partendo dal codice IBAN e dall'identificaticvo del paese.
        ''' Per effettuare questa operazione la function effettuera il calcolo del codice IBAN e prenderà i due caratteri corrispondenti dallo stesso.
        ''' </summary>
        ''' <param name="Paese"></param>
        ''' <param name="BBAN"></param>
        ''' <returns></returns>
        ''' <remarks></remarks>
        Public Function CalcolaCheckIBAN(ByVal Paese As String, ByVal BBAN As String) As String

            Return CalcolaIBAN(Paese, BBAN).Substring(2, 2)

        End Function

        Public Function CalcolaIBAN(ByVal Paese As String, ByVal ABI As String, ByVal Cab As String, ByVal ContoCorrente As String, Optional ByVal Cin As String = "") As String
            Dim BBAN As String = CalcolaBBAN(ABI, Cab, ContoCorrente, Cin)

            Return CalcolaIBAN(Paese, BBAN)

        End Function
        ''' <summary>
        ''' Questo metodo permette il calcolo del codice IBAN partendo dall'identificativo del paese e dal codice BBAN. <br />
        ''' Per compiere tale operazione la funzione eseguirà i seguenti passi:<br />
        ''' - Prende il codice BBAN ed a questo antepone il codice dello stato seguito da due zeri.<br />
        ''' - Sposta i primi 4 caratteri in fondo alla stringa ottenuta<br />
        ''' - Applica la tabella di conversione sostituendo i caratteri alfabetici: ABCDEFGHIJKLMNOPQRSTUVWXYZ con il loro valore posizionale nella stringa incrementato di 10 (A = 0).<br />
        ''' - Alla stringa (stringona) ottenuta convertita in numero si applica il modulo (resto della divisione intera) 97.<br />
        ''' - Sottrae al numero 98 il resto ottenuto dall'operazione precedente. Il risultato è un numero da 1 a 98 che rappresenta il check digit (va sempre convertito su due cifre aggiungendo eventualmente uno zero se il check digit è di una sola cifra.<br />
        ''' - Calcola il codice IBAN costruendo la stringa così formata:<br />
        '''    Identificativo Paese + check digit + Codice BBAN
        ''' </summary>
        ''' <param name="Paese"></param>
        ''' <param name="BBAN"></param>
        ''' <returns></returns>
        ''' <remarks></remarks>
        Private Function CalcolaIBAN(ByVal Paese As String, ByVal BBAN As String) As String

            BBAN = NormalizzaIBAN(BBAN)

            Dim codice As String = Paese + "00" + BBAN

            codice = codice.Substring(4) + codice.Substring(0, 4)

            Dim numcode As String = AlfaToNumber(codice)

            Dim r As String() = DivisioneIntera(numcode, Divisore97.ToString())

            Dim resto As Integer = Integer.Parse(r(1))

            resto = (Divisore97 + 1) - resto

            Return Paese + resto.ToString("00") + BBAN

        End Function

        Public Function NormalizzaIBAN(ByVal pCodice As String) As String
            Const alfanum As String = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789"

            Dim sb As New StringBuilder()

            For Each c As Char In pCodice
                If alfanum.IndexOf(c) <> -1 Then sb.Append(c)
            Next

            Return sb.ToString.ToUpper

        End Function

        Private Function AlfaToNumber(ByVal pCodice As String) As String
            Const alfachars As String = "ABCDEFGHIJKLMNOPQRSTUVWXYZ"

            Dim sb As New StringBuilder()

            For Each c As Char In pCodice
                Dim k As Integer = alfachars.IndexOf(c)

                If k <> -1 Then
                    sb.Append(k + 10)
                Else
                    sb.Append(c)
                End If
            Next

            Return sb.ToString.ToUpper

        End Function

        Public Shared Function DivisioneIntera(ByVal pDividendo As String, ByVal pDivisore As String) As String()
            Dim Intero As New StringBuilder()
            Dim Resto As New StringBuilder()
            Dim divisore As Double

            If Not Double.TryParse(pDivisore, System.Globalization.NumberStyles.[Integer], System.Globalization.NumberFormatInfo.InvariantInfo, divisore) Then
                Throw New Exception("Divisore errato")
            End If
            For x As Integer = 0 To pDividendo.Length - 1

                Resto.Append(pDividendo.Substring(x, 1))

                Dim s As String = Resto.ToString()

                Dim dividendo As Double = 0

                If Not Double.TryParse(s, NumberStyles.[Integer], NumberFormatInfo.InvariantInfo, dividendo) Then
                    Throw New Exception("Dividendo Errato")
                End If

                Dim volte As Integer = 0

                While dividendo >= divisore
                    dividendo -= divisore
                    volte += 1
                End While

                Intero.Append(volte)

                Dim r As String = dividendo.ToString("0")

                Resto = New StringBuilder()

                Resto.Append(r)
            Next

            Dim result As String() = New String(1) {}

            result(1) = Resto.ToString()

            result(0) = Intero.ToString()

            While result(0).StartsWith("0")
                result(0) = result(0).Substring(1)
            End While

            If result(0) = "" Then result(0) = "0"

            Return result

        End Function

        Public Shared Function GetBanca(ByVal IBAN As String) As String

            Dim Risultato As New StringBuilder

            Dim ABI As String = IBAN.Substring(5, 5)
            Dim CAB As String = IBAN.Substring(10, 5)
            Dim dm As New DataManager
            Dim dt As New DataTable

            Try
                dt = dm.GetDataTable("Select * from banche where abi='" & ABI & "' and cab='" & CAB & "'")
                If dt.Rows.Count = 1 Then
                    Dim dr As DataRow = dt.Rows(0)
                    Risultato.Append("<b>" & dr("Banca").ToString & "</b>")
                    If Not String.IsNullOrEmpty(dr("Agenzia")) Then Risultato.Append("<br>Agenzia:&nbsp;" & dr("Agenzia").ToString)
                    Risultato.Append("<br>")
                    Risultato.Append("<i>" & dr("Indirizzo").ToString)
                    Risultato.Append("<br>")
                    Risultato.Append(dr("Cap").ToString() & " " & dr("Comune").ToString() & " (" & dr("Provincia").ToString() & ")")
                    Risultato.Append("</i>")
                End If

            Catch ex As Exception
                Throw New SAApplication.Eccezioni.GretaEasyEccezione("Istituto bancario non trovato in archivio", Eccezioni.GretaEasyEccezione.TipiErrore.NOT_FOUND_PUSH)
                'Throw New Exception("Istituto bancario non trovato in archivio")
            Finally
                dm.Dispose()
            End Try


            Return Risultato.ToString

        End Function

    End Class
End Namespace