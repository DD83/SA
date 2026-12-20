<%@ Control Language="vb" AutoEventWireup="false" CodeBehind="GeAutoCompleter.ascx.vb" Inherits="SAWeb.Componenti.GeAutoCompleter" %>

<Gec:GeHidden ID="hdf_Value" runat="server" />
<Gec:GeHidden ID="hdf_Settato" runat="server" />
<Gec:GeTextBox ID="txt_Label" runat="server" Columns="50" />

<AjaxTool:AutoCompleteExtender
    ID="AutoCompleteExtender1" runat="server"
    TargetControlID="txt_Label"
    ServicePath="~/Servizi/AutoCompleter.asmx"
    OnClientItemSelected="SetItemCompleter"
    CompletionInterval="100"
    MinimumPrefixLength="1"
    EnableCaching="true"
    CompletionSetCount="12" />

<Gec:GeLinkButton ID="btnStkNumSelectedTrigger" runat="server" Style="display: none;" />

<asp:CustomValidator ID="AutoComplete_Validator"
    runat="server"
    ControlToValidate="txt_Label"
    Text="*"
    Display="Dynamic"
    ForeColor="Red" />