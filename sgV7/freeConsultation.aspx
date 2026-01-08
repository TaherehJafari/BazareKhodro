<%@ Page Title="" Language="C#"  AutoEventWireup="true" CodeFile="freeConsultation.aspx.cs" Inherits="freeConsultation" %>

<%@ Register src="Module/Bime.ascx" tagname="Bime" tagprefix="uc1" %>
<%@ Register Src="~/Module/Info.ascx" TagName="Info" TagPrefix="Info" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder2" Runat="Server">
    <div class="menuouter">
    <div class="menuinner">
        <div class="menuinnercontent">
             <div style="float:right;width:100%;margin-bottom:10px;">
                 <Info:Info PublicId="23" runat="server" />
                </div>
            <div class="forminner formorder">

                
              <p class="frmtitl">  <span class="frmttl">مشاوره و سفارش بیمه عمر</span></p>
               
                 <uc1:Bime ID="Bime1" runat="server" />
                
            </div></div></div></div>
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
</asp:Content>
<asp:Content ID="Content4" ContentPlaceHolderID="ContentPlaceHolder3" Runat="Server">
</asp:Content>

