<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Search.aspx.cs" Inherits="Search" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <link href="Themes/Public/Paging/Search.css" rel="stylesheet" />
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder2" runat="Server">

    <div class="Search-pg container fullPage">
        <div class="col-md-12 col-sm-12 col-xs-12 search-page SearchMain">
            
                <div class="TitleSearch1 col-md-12 col-sm-12 col-xs-12"><span><%=Resources.Resource.Subject %> </span>
                    <asp:Label ID="lbltext" runat="server"></asp:Label></div>
                <div id="div1" runat="server" class="DivSearchRight col-md-4 col-xs-12 col-sm-12">
                </div>
                <div id="divproduct" runat="server" class="DivSearchCenter col-md-4 col-xs-12 col-sm-12">
                </div>
                <div id="divNews" runat="server" class="DivSearchLeft col-md-4 col-xs-12 col-sm-12">
                </div>
            
        </div>
    </div>
</asp:Content>
