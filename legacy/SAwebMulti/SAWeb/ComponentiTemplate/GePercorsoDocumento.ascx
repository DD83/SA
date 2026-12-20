<%@ Control Language="vb" AutoEventWireup="false" CodeBehind="GePercorsoDocumento.ascx.vb" Inherits="SAWeb.GePercorsoDocumento" %>

<Gec:GeGridView ID="GV_Tracce" runat="server" AutoGenerateColumns="false" Caption="Lista Tracce WorkFlow">
    <Columns>
        <asp:TemplateField HeaderText="Data<br>Creazione" ItemStyle-Wrap="false">
            <ItemTemplate>
                <asp:Literal runat="server" ID="ltr_Codice" Text='<%#eval("DataCreazione") %>' />
            </ItemTemplate>
        </asp:TemplateField>
        <asp:TemplateField HeaderText="Processo">
            <ItemTemplate>
                <asp:label runat="server" ID="lbl_Processo" Text='<%#eval("Passo.WorkflowCodice") %>' ToolTip='<%#eval("Passo.WorkflowDescrizione") %>' />
            </ItemTemplate>
        </asp:TemplateField>
        <asp:TemplateField HeaderText="Passo">
            <ItemTemplate>
                <asp:Literal runat="server" ID="ltr_Passo" Text='<%#eval("Passo.Nome") %>' />
            </ItemTemplate>
        </asp:TemplateField>
        <asp:TemplateField HeaderText="Data<br>Presa Visione">
            <ItemTemplate>
                <asp:Literal runat="server" ID="ltr_DataPresaVisione" Text='<%#eval("DataPresaVisione","{0:d}") %>' />
            </ItemTemplate>
        </asp:TemplateField>
        <asp:TemplateField HeaderText="Utente<br>Presa Visione">
            <ItemTemplate>
                <asp:Literal runat="server" ID="ltr_Utente" Text='<%#eval("UtentePresaVisione.Denominazione") %>' />
            </ItemTemplate>
        </asp:TemplateField>
        <asp:TemplateField HeaderText="Data<br>Esecuzione" ItemStyle-Wrap="false">
            <ItemTemplate>
                <asp:Literal runat="server" ID="ltr_Nome" Text='<%#eval("DataFine") %>' />
            </ItemTemplate>
        </asp:TemplateField>
        <asp:TemplateField HeaderText="Esecutore<br>Passo">
            <ItemTemplate>
                <asp:Literal runat="server" ID="ltr_Esecutore" Text='<%#eval("Esecutore.Denominazione")%>' />
            </ItemTemplate>
        </asp:TemplateField>
        <asp:TemplateField HeaderText="Stato<br>Traccia">
            <ItemTemplate>
                <asp:Literal runat="server" ID="ltr_Stato" Text='<%#Stato(eval("Stato"))%>' />
            </ItemTemplate>
        </asp:TemplateField>
        <asp:TemplateField HeaderText="Note">
            <ItemTemplate>
                <asp:Literal runat="server" ID="ltr_Nota" Text='<%#eval("Note")%>' />
            </ItemTemplate>
        </asp:TemplateField>
    </Columns>
   </Gec:GeGridView>
