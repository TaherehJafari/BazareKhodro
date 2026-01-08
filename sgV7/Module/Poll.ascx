<%@ Control Language="C#" AutoEventWireup="true" CodeFile="Poll.ascx.cs" Inherits="Module_Poll" %>
<%@ Register Assembly="System.Web.DataVisualization, Version=4.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35" Namespace="System.Web.UI.DataVisualization.Charting" TagPrefix="asp" %>
<link href='<%=ResolveUrl("../Themes/ModuleCss/Poll.css")%>' rel="stylesheet" />

<asp:PlaceHolder ID="PcPoll" runat="server">
    <asp:Repeater ID="rpPoll" OnItemDataBound="rpPoll_ItemDataBound" OnItemCommand="rpPoll_ItemCommand" runat="server">
        <ItemTemplate>
            <div class="Poll">              
                <div>
                    <asp:Image runat="server" CssClass="img-poll" AlternateText='<%#Eval("Name") %>' Visible='<%# Eval("Picture").ToString() == "" ? false : true%>' ImageUrl='<%# (Eval("Picture").ToString().ToLower().StartsWith("http")) ? Eval("Picture") : ("~/Upload/Poll/Small/"+ Eval("Picture")) %>'></asp:Image>
                    <span class="pd-10"><%#Eval("Name")%></span>
                </div>
                <div class="mt-8">
                    <asp:HiddenField ID="hf" Value='<%#Eval("Id")%>' runat="server" />
                    <asp:RadioButtonList ID="rdDetail" ClientIDMode="Static" runat="server"></asp:RadioButtonList>
                </div>
                <div>
                    <asp:Button ID="btn" CommandName="Submit" CssClass="btn btn-primary" CommandArgument='<%#Eval("Id")%>' runat="server" Text="<%$Resources:Resource, Save %>" />
                    <asp:Button ID="btnShowResult" ClientIDMode="Static" CommandName="ShowDetail" CssClass="btn btn-primary" CommandArgument='<%#Eval("Id")%>' runat="server" Text="<%$Resources:Resource, Results %>" />
                </div>
            </div>
        </ItemTemplate>
    </asp:Repeater>
</asp:PlaceHolder>
<script type="text/jscript">
    function OpenChart() {

        $("#Add").empty();
        $("#Add").dialog('open');
    }
    function success(msg, Id) {
        alert(msg);
    }
</script>


