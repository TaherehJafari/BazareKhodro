<%@ Page Title="" Language="C#" AutoEventWireup="true" CodeFile="ListCinema.aspx.cs" Inherits="ListCinema" %>
<%@ Register Src="~/Module/Cinema_Event_TopImage.ascx" TagPrefix="uc1" TagName="Cinema_Event_TopImage" %>
<%@ Register Src="~/Module/Paging.ascx" TagName="Paging" TagPrefix="Paging" %>



<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <link href='<%=ResolveUrl("Themes/Public/Paging/ListPoll.css")%>' rel="stylesheet" />
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder2" runat="Server">
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
</asp:Content>
<asp:content id="Content4" contentplaceholderid="ContentPlaceHolder3" runat="Server">


    <div class="ListConcert-pg container fullPage">
        <div class="col-md-12 col-sm-12 col-xs-12  ListConcert">
              <div id="Events" runat="server">                                 
               <asp:PlaceHolder ID="PlcEvent" runat="server"></asp:PlaceHolder>   
                <Paging:Paging runat="server" ID="PageId" />                              
            </div>
           <%-- <uc1:Cinema_Event_TopImage runat="server" id="Cinema_Event_TopImage" />        --%>    
        </div>
    </div>
</asp:content>

