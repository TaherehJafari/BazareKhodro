<%@ Control Language="C#" AutoEventWireup="true" CodeFile="NewShoppingCart.ascx.cs"
    Inherits="UserControls_NewShoppingCart" %>
<div dir="rtl" style="font-size: 13px">
    <p>
        <asp:Label ID="titleLabel" runat="server" Text=""
            CssClass="CatalogTitle" Font-Bold="True" />
    </p>
    <p>
        <asp:Label ID="statusLabel" runat="server" />
    </p>
    <asp:GridView ID="grid" runat="server" AutoGenerateColumns="False" GridLines="None"
        Width="100%" DataKeyNames="EventDayID" Font-Bold="False"  
        OnRowDeleting="grid_RowDeleting">
        <HeaderStyle HorizontalAlign="Center" />
        <RowStyle BackColor="#eeeeee" BorderColor="#b1b1b1" BorderStyle="Solid" BorderWidth="1px"
            HorizontalAlign="Center" />
        <AlternatingRowStyle BorderColor="#b1b1b1" BorderStyle="Solid" BorderWidth="1px" />
        <Columns>
            <asp:TemplateField HeaderText="ردیف">
                <ItemTemplate>
                    <asp:Literal ID="Literal1" runat="server"  Text="<%# Container.DataItemIndex+1 %>"></asp:Literal>
                </ItemTemplate>
                <ControlStyle  Font-Bold="false"/>
            </asp:TemplateField>
              <%--<asp:TemplateField HeaderText="عنوان برنامه">
                <ItemTemplate>
                    <asp:Label ID="lblConcetName" Height="50px" runat="server" Text='<%#Bind("ConcertName") %>'></asp:Label>
                </ItemTemplate>
            </asp:TemplateField>--%>
            <asp:TemplateField HeaderText="سالن اجرا">
                <ItemTemplate>
                    <asp:Label ID="lblSalonName" runat="server" Height="50px" Text='<%#Bind("SalonName") %>'></asp:Label>
                </ItemTemplate>
            </asp:TemplateField>
             <asp:TemplateField HeaderText="روز">
                <ItemTemplate>
                    <asp:Label ID="ConcertDate" runat="server" Height="50px" Text='<%# Eval("ConcertDate") %>'></asp:Label>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="ساعت">
                <ItemTemplate>
                    <asp:Label ID="lblTime" runat="server" Height="50px" Text='<%#Bind("ConcertTime") %>'></asp:Label>
                </ItemTemplate>
            </asp:TemplateField>
             <asp:TemplateField HeaderText="موقعیت">
                <ItemTemplate>
                    <asp:Label ID="lblPositionName" runat="server" Height="50px" Text='<%#Bind("PositionName") %>'></asp:Label>
                </ItemTemplate>
            </asp:TemplateField>
             <asp:TemplateField HeaderText="جایگاه">
                <ItemTemplate>
                    <asp:Label ID="lblBlockName" runat="server" Height="50px" Text='<%#Bind("BlockName") %>'></asp:Label>
                </ItemTemplate>
            </asp:TemplateField>
             <asp:TemplateField HeaderText="ردیف">
                <ItemTemplate>
                    <asp:Label ID="lblChairCaption" runat="server" Height="50px" Text='<%#Bind("ChairCaption") %>'></asp:Label>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="صندلی">
                <ItemTemplate>
                    <asp:Label ID="lblChair2" runat="server" Height="50px" Text='<%#Bind("ChairCodeCaption") %>'></asp:Label>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="صندلی"  Visible="false">
                <ItemTemplate>
                    <asp:Label ID="lblChair" runat="server" Height="50px" Text='<%#Bind("ChairCode") %>'></asp:Label>
                </ItemTemplate>
            </asp:TemplateField>
              
           
          <%--  <asp:TemplateField HeaderText="تعداد بلیت">
                <ItemTemplate>
                    <asp:Label ID="lblquantity" runat="server" Height="50px"  Text='<%# Bind("Quantity") %>'></asp:Label>
                </ItemTemplate>
                <ItemTemplate>
                    <asp:Label ID="Label1" runat="server" Height="50px" Text='<%# Bind("Quantity") %>'></asp:Label>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:BoundField DataField="Price" DataFormatString=" {0:N0} " HeaderText="قیمت(ریال)"
                ReadOnly="True"></asp:BoundField>--%>
            <asp:TemplateField HeaderText="قیمت بلیت (ریال)">
                <ItemTemplate>
                    <asp:Label ID="lblTotal" runat="server" Height="50px"  Text='<%#string.Format("{0:#,#;#,#;0}", GetTotal(Eval("Quantity"),Eval("Price"))) %>'></asp:Label>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField>
                <ItemTemplate>
                    <%--<asp:Label Id="lblCartId" runat="server" Text='<%# Eval("CartID") %>' Visible="False"></asp:Label>--%>
                    <asp:Label ID="lblEventId" runat="server" Text='<%# Eval("EventID") %>' Visible="False"></asp:Label>
                    <asp:Label ID="lblEventDayID" runat="server" Text='<%# Eval("EventDayID") %>' Visible="False"></asp:Label>
                    <asp:Label ID="lblTicketId" runat="server" Text='<%# Eval("TicketID") %>' Visible="False"></asp:Label>
                </ItemTemplate>
               
            </asp:TemplateField>
            <asp:TemplateField HeaderText="حذف">
                <ItemTemplate>
                    <asp:ImageButton ID="btnDelete" OnClientClick="javascript:return Delete(this)" ImageUrl="~/Themes/Admin/Image/Grid/delete.png"  runat="server" />
                </ItemTemplate>
            </asp:TemplateField>
            <%--<asp:CommandField CancelText="انصراف" DeleteText="حذف" 
                ItemStyle-ForeColor="#444444" ItemStyle-Font-Underline="true" EditText="ویرایش" HeaderText="حذف"
                SelectText="انتخاب" ShowDeleteButton="True" 
                DeleteImageUrl="~/Themes/Admin/Image/Grid/delete.png" ButtonType="Image">
               
            
<ItemStyle Font-Underline="True" ForeColor="#444444" ></ItemStyle>
               
            </asp:CommandField>--%>
        </Columns>
        <EditRowStyle HorizontalAlign="Center" />
        <EmptyDataRowStyle BorderColor="#7787BE" BorderStyle="Solid" BorderWidth="1px" />
        <EmptyDataTemplate>
            <span style="font-size: 12px">شما هیچ کدام از صندلی ها را در حالت انتخاب قرار نداده
                اید. .</span>
        </EmptyDataTemplate>
    </asp:GridView>
    <p align="left" style=" font:normal 17px byekan; padding:10px;" >
     
        <span>مبلغ کل قابل پرداخت : </span>
        <asp:Label ID="totalAmountLabel" runat="server" />
        &nbsp; </p>
</div>
<p style="direction: ltr">
    &nbsp;</p>
<script type="text/javascript">
    function Delete() {
        alert("برای حذف صندلی به نمایش صندلی ها برگردید و روی صندلی کلیک کنید")                    
        }
    </script>

