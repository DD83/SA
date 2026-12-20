<%@ Page Language="VB" AutoEventWireup="false" Inherits="SAWeb.SveFaxSchedulazioni" MasterPageFile="~/MasterPage.Master" Codebehind="SveFaxSchedulazioni.aspx.vb" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="CPH_Centrale" runat="server">
    <Gec:GePannello runat="server" ID="GePannello1" Titolo="Schedulazioni fax" StileCentrale="true">
    <Gec:GeSezione Descrizione="Ricerca" ID="sez_Ric" runat="server">
        <Gec:GeDropDownList ID="cmbAnagraficaxFax" runat="server" AutoPostBack="True" OnSelectedIndexChanged="CaricaAnagrafica" />
        <Gec:GeCheckBox ID="chkGestoriSenzaFax" runat="server" AutoPostBack="True" Text="Solo Anagrafiche senza schedulazione" />
    </Gec:GeSezione>    
        
    <Gec:GeSezione Descrizione="Schedulazione" ID="sez_Sched" runat="server">
    <table class="Modello">
        <tr>
            <th>Giorni della settimana</th>
            <th>Giorni del mese</th>
        </tr>
        <tr>
            <td>
                <Gec:GeCheckBoxList ID="SveFaxWeekSchedule" runat="server">
                    <asp:ListItem Value="1">Luned&#236;</asp:ListItem>
                    <asp:ListItem Value="2">Marted&#236;</asp:ListItem>
                    <asp:ListItem Value="3">Mecoled&#236;</asp:ListItem>
                    <asp:ListItem Value="4">Gioved&#236;</asp:ListItem>
                    <asp:ListItem Value="5">Venerd&#236;</asp:ListItem>
                    <asp:ListItem Value="6">Sabato</asp:ListItem>
                    <asp:ListItem Value="7">Domenica</asp:ListItem>
                </Gec:GeCheckBoxList>
            </td>
            <td>
                <Gec:GeCheckBoxList ID="SveFaxMonthSchedule" runat="server" RepeatColumns="5" RepeatDirection="Horizontal">
                    <asp:ListItem>1</asp:ListItem>
                    <asp:ListItem>2</asp:ListItem>
                    <asp:ListItem>3</asp:ListItem>
                    <asp:ListItem>4</asp:ListItem>
                    <asp:ListItem>5</asp:ListItem>
                    <asp:ListItem>6</asp:ListItem>
                    <asp:ListItem>7</asp:ListItem>
                    <asp:ListItem>8</asp:ListItem>
                    <asp:ListItem>9</asp:ListItem>
                    <asp:ListItem>10</asp:ListItem>
                    <asp:ListItem>11</asp:ListItem>
                    <asp:ListItem>12</asp:ListItem>
                    <asp:ListItem>13</asp:ListItem>
                    <asp:ListItem>14</asp:ListItem>
                    <asp:ListItem>15</asp:ListItem>
                    <asp:ListItem>16</asp:ListItem>
                    <asp:ListItem>17</asp:ListItem>
                    <asp:ListItem>18</asp:ListItem>
                    <asp:ListItem>19</asp:ListItem>
                    <asp:ListItem>20</asp:ListItem>
                    <asp:ListItem>21</asp:ListItem>
                    <asp:ListItem>22</asp:ListItem>
                    <asp:ListItem>23</asp:ListItem>
                    <asp:ListItem>24</asp:ListItem>
                    <asp:ListItem>25</asp:ListItem>
                    <asp:ListItem>26</asp:ListItem>
                    <asp:ListItem>27</asp:ListItem>
                    <asp:ListItem>28</asp:ListItem>
                    <asp:ListItem>29</asp:ListItem>
                    <asp:ListItem>30</asp:ListItem>
                    <asp:ListItem>31</asp:ListItem>
                </Gec:GeCheckBoxList>
            </td>
        </tr>
    </table>
    <Gec:GeCheckBox ID="SveFaxAbilitaSchedulazione" runat="server" Text="disabilita schedulazione" />
    </Gec:GeSezione>

    <br />
    <Gec:GeLinkButton ID="cmd_Salva" OnClick="SalvaSchedulazione" runat="server" Text="Salva schedulazione" ImageUrl="~/images/simboli/Save16x16.png" />
    </Gec:GePannello>

</asp:Content>

