<%@ Page Title="" Language="C#" AutoEventWireup="true" CodeFile="FormOrderFollow.aspx.cs" Inherits="FormOrderFollow" %>

<%@ Register Src="Module/FormOrderFollow.ascx" TagName="FormOrderFollow" TagPrefix="uc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <link href='<%=ResolveUrl("Themes/Public/Paging/FormOrderFollow.css")%>' rel="stylesheet" />
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder2" runat="Server">
    <div class="menuouter">
        <div class="container FormOrderFollow-pg fullPage">
            <div class="col-md-12 main-formOrder noPad">
                <div class="col-md-12 noPad">
                    <h3 class="title-formOrder titr-pg">پیگیری سفارش</h3>
                </div>
                <div class="col-md-12 noPad">
                    <uc1:FormOrderFollow ID="FormOrderFollow1" runat="server" />
                </div>
            </div>
        </div>
    </div>

</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
</asp:Content>
<asp:Content ID="Content4" ContentPlaceHolderID="ContentPlaceHolder3" runat="Server">
</asp:Content>

