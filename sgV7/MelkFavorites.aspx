<%@ Page Language="C#" AutoEventWireup="true" CodeFile="MelkFavorites.aspx.cs" Inherits="MelkFavorites" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
    <link href="Themes/Admin/Styles/grd.css" rel="stylesheet" />
    </asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder2" Runat="Server">
 <div style="width:100%" id="divFavorite" runat="server">
     <div class="myGrid" >

    <asp:Repeater ID="repFavoriteMelk" runat="server" OnItemDataBound="repFavoriteMelk_ItemDataBound"  >
        
        <HeaderTemplate>
            <table><tr>
                <th>استان</th>
                <th>منطقه</th>
                <th>نوع واگذاری</th>
                <th>قیمت رهن</th>
                 <th>قیمت اجاره</th>
                 <th>قیمت </th>
                <th>مشاهده جزئیات</th>
                   </tr>
        </HeaderTemplate>
        <ItemTemplate>
           <%-- <asp:Panel id="divfavorit" runat="server">--%>
            <tr runat="server" id="row">
                <td>       <asp:Label ID="Label1" runat="server" Text='<%#Eval("ProvinceName")%>'></asp:Label></td>
                <td>  <asp:Label ID="Label2" runat="server" Text='<%#Eval("RegionId_fk")%>'></asp:Label> </td>
                <td> <asp:Label ID="Label3" runat="server" Text='<%#Eval("AssignmentTypeName")%>'></asp:Label> </td>
                
                  <td> <asp:Label ID="Label4" runat="server" Text='<%#Eval("Pricemortgage")%>'></asp:Label>  
                      <asp:Label ID="Label9" runat="server" Text='<%#Eval("Pricemortgage").ToString()!="" ? Eval("UnitPricemortgageName"):"-" %>'></asp:Label>
                       
                    </td>

                  <td> <asp:Label ID="Label5" runat="server" Text='<%#Eval("PriceRent")%>'></asp:Label>  
                      <asp:Label ID="Label8" runat="server" Text='<%#Eval("PriceRent").ToString()!="" ? Eval("UnitPriceRentName"):"-" %>'></asp:Label>
                       
                     </td>

                <td><asp:Label ID="Label6" runat="server" Text='<%#Eval("PriceAll")%>'></asp:Label>  
                    <asp:Label ID="Label7" runat="server" Text='<%#Eval("PriceAll").ToString()!="" ? Eval("UnitPriceAllName"):"-" %>'></asp:Label>  
                     
                   </td>
               <%-- <td>
                    <asp:Label ID="lbl" runat="server" Text='<%#Eval("Visible")%>'></asp:Label>
                   
                </td>
                
                <td> 
                     <%#Eval("Visible").ToString()!="" ? Eval("Visible"):"-" %>
                   
                </td> --%>
                                            <td>
                                                  <asp:HiddenField  ID="hdvisible" runat="server" Value='<%#Eval("Visible")%>'/>
                                <asp:Button ID="btnEdit" CommandArgument='<%#Eval("ID") %>' runat="server" Text="" CssClass="btnFavorit"
                                    OnClick="btnEdit_Click" />
                            </td>
               <%--</asp:Panel>--%>
            </tr>
        </ItemTemplate>
        <FooterTemplate></table></FooterTemplate>
    </asp:Repeater>

      </div>
     </div>
    <div id="divmassage" runat="server">
        
        <asp:Label ID="lblMessage" Font-Size="11px" ForeColor="Red"   runat="server" Text="تاکنون هیچ ملکی مطابق با درخواست شما وارد نشده است."></asp:Label>
    </div>
    </asp:Content>
