<%@ Page Language="C#" AutoEventWireup="true" CodeFile="ListSearch.aspx.cs"   EnableEventValidation="false" Inherits="ListSearch" %>

<%@ Register Src="~/Module/PagingControl.ascx" TagName="PagingControl" TagPrefix="uc1" %>
    <%@ Register Src="~/Module/MelkSearch.ascx" TagName="melksearch" TagPrefix="melksearch" %>
<asp:content id="Content1" contentplaceholderid="head" runat="Server">
    <link href="/Themes/Public/Paging/css/PagingStyle.css" rel="stylesheet" />
    <link href='<%=ResolveUrl("Themes/Admin/Styles/grd.css")%>'  rel="stylesheet" />
        <link href='<%=ResolveUrl("Themes/Public/Paging/css/CSS.css")%>' rel="stylesheet" />

</asp:content>
<asp:content id="Content2" contentplaceholderid="ContentPlaceHolder2" runat="Server">

    <div class="menuouter">
    <div class="menuinner">
        <div class="menuinnercontent">

        <div class="DivSearchRight" style="clear:both;background-color:#990002;width:100%">
        <melksearch:melksearch runat="server" ID="search1" />
         </div>

<div id="melklist" style="clear:both">
      <table class="myGrid">
 <asp:Repeater ID="repListMelk" runat="server"  OnItemCommand="repListMelk_ItemCommand">
                                <HeaderTemplate>
                                   <tr>
                                       <th>کد مسکن</th>
                                       <th>تاریخ</th>
                                       <th>شهر</th>
                                      <%-- <th>شهر</th>--%>
                                       <th>منطقه</th>
                                       <th>نوع ملک</th>
                                       <th>نوع واگذاری</th>
                                       <th>خواب</th>
                                       <th>سن بنا</th> 
                                       <th>متراژ</th>
                                       <th>قیمت کل</th>
                                       <th>مبلغ رهن</th>
                                       <th>مبلغ اجاره</th>
                                       <th>مشاهده جزئیات</th>


                                   </tr>
                                </HeaderTemplate>
  
     <ItemTemplate>
     <div class="product">
         <tr>
               <td>
              <%#Eval("Code")%>
          </td>
                 <td>
              <%#Eval("CreateDate")%>
          </td>
             <td>
              <%#Eval("ProvinceName")%>
          </td>
          <td>
              <%#Eval("RegionName")%>
          </td>
             <td>
              <%#Eval("MelkTypeId_fk")%>
          </td>
              <td>
              <%#Eval("AssignmentTypeName")%>
          </td>
              <td>
              <%#Eval("NumberBedroomId_fk")%>
          </td>
              <td>
              <%#Eval("AgeId_fk")%>
          </td>
               <td>
              <%#Eval("Meter")%>
          </td>
          <td>
              <%#Eval("PriceAll")%>
                 <%#Eval("PriceAll").ToString()!="" ? Eval("UnitPriceAllName"):"-" %>
             
          </td>
             <td>
              <%#Eval("Pricemortgage")%>
                  <%#Eval("Pricemortgage").ToString()!="" ? Eval("UnitPricemortgageName"):"-" %>
                
          </td>
               <td>
              <%#Eval("PriceRent")%>
                      <%#Eval("PriceRent").ToString()!="" ? Eval("UnitPriceRentName"):"-" %>
                 
          </td>
           
      <td>
          <asp:ImageButton ID="btnEdit" CommandName="ShowRow" runat="server" ImageUrl="~/Themes/Admin/Image/application_view_detail.png"
                           CssClass="btnFavorit"       ToolTip="ویرایش" CommandArgument='<%# Eval("Id")%>' />
      </td>
           
         </tr>  
      </div>
</ItemTemplate>
      <FooterTemplate>
                           
                        </FooterTemplate>
     </asp:Repeater>
</table>  
       <div class="PagingControlLink">
           <div class="pagination1">
 

    <asp:HyperLink ID="hfFirst" class="pagenav" Target="_parent" runat="server">شروع »»</asp:HyperLink>



  <asp:HyperLink ID="hfPrev" class="pagenav" Target="_parent" runat ="server"> قبل »</asp:HyperLink>
    <asp:PlaceHolder ID="plcPage" runat="server"></asp:PlaceHolder>

  <asp:HyperLink ID="hfNext" ClientIDMode="Static" class="pagenav" Target="_parent"  runat="server">بعد » </asp:HyperLink>

  <asp:HyperLink class="pagenav" ClientIDMode="Static" ID="hfLast" Target="_parent" runat="server"> آخر »» </asp:HyperLink>

</div>

  <%--    <uc1:PagingControl ID="PagingControl1" runat="server" PageSize="10" />--%>
   </div>
  </div>


            </div></div></div>
   </asp:content>
