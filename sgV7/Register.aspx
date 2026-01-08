<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Register.aspx.cs" Inherits="Register" %>

<%@ Register Src="~/Module/Info.ascx" TagPrefix="Info" TagName="Info" %>
<%@ Register Src="~/Module/Registration.ascx" TagPrefix="Info" TagName="Registration" %>



<asp:content id="Content1" contentplaceholderid="head" runat="Server">
    <link href='<%=ResolveUrl("Themes/Public/Paging/Register.css")%>' rel="stylesheet" />
</asp:content>
<asp:content id="Content2" contentplaceholderid="ContentPlaceHolder2" runat="Server">
        <%--<asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>--%>
    <div class="Register-pg container fullPage">
                <div id="register" class="col-md-12 col-sm-12 col-xs-12 noPad register-main">
                    <div class="col-md-12 col-sm-12 col-xs-12 noPad">
                        <h3 class="title-Register titr-pg">
                            <asp:Label ID="lblHeader" runat="server" Text=""></asp:Label>
                        </h3> 
                    </div>
                <div runat="server" id="divInfo" class="rightregister col-md-6 col-sm-6 col-xs-12 brL-log">
                    <Info:Registration runat="server" id="ucRegistration" />
                </div>
                <div class="leftregister col-md-6 col-sm-6 col-xs-12">
                    <Info:Info runat="server" ID="Info" PublicId="15" />
                </div>

                </div>

    </div>
</asp:content>
