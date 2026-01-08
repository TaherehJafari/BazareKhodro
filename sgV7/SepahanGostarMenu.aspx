<%@ Page Title="" Language="C#" AutoEventWireup="true" CodeFile="SepahanGostarMenu.aspx.cs" Inherits="SepahanGostarMenu" %>
 <%@ Register Src="~/Module/MenuMultiResponsive.ascx" TagName="VMenu" TagPrefix="Menu" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder2" Runat="Server">

    <div class="Title">
    <asp:PlaceHolder ID="LblSiteMap" runat="server" ClientIDMode="Static"  ></asp:PlaceHolder>
   </div>
  
    <div class="menu_cont">
     <asp:Label ID="LblDescription" runat="server" Text="" ClientIDMode="Static" ClientID="LblDescription"></asp:Label>
    

     <%--<asp:Panel ID="Panel1" ClientIDMode="Static" runat="server" GroupingText=" " Style ="direction:rtl;clear:both;" >--%>
         <div  id="menuContent"  class="cssmenu1" runat="server" style="direction:rtl;">  
           <Menu:VMenu  ID="LsitMenu" ClientIDMode="AutoID"  runat="Server" />
         </div>
    <%-- </asp:Panel>--%>
    </div>
    
    <asp:PlaceHolder ID="plcKeyword" runat="server">
      <div class="keyword">
        کلمات کلیدی:
        <asp:Label ID="lblKeyword" runat="server" Text=""></asp:Label>
      </div>
    </asp:PlaceHolder>

    <asp:PlaceHolder ID="PlaceHolder1" runat="server">
        <%--<div id="menuContent" class="cssmenu" runat="server" style="direction:rtl;">  
           <Menu:VMenu  ID="LsitMenu" ClientIDMode="AutoID"  runat="Server" />
        </div>--%>
     </asp:PlaceHolder>

</asp:Content>


