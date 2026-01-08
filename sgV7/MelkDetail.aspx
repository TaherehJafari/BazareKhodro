<%@ Page Language="C#" AutoEventWireup="true" CodeFile="MelkDetail.aspx.cs" Inherits="MelkDetail" %>


<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">

       <link href='<%=ResolveUrl("Themes/Admin/Styles/Amlak.css")%>' rel="stylesheet" />
</asp:Content>

<%--
        <NN:ProDetail runat="server"  ID="DetailProduct"/>
</asp:Content>--%>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder2" runat="Server">

    
    
        <div class="product_title_top">
            <div class="product_title_map">
                <a href="default.aspx">جزئیات ملک</a>
                <img src="/Themes/Admin/Image/1.png" />
                <a href="product.aspx">
                    <asp:Label ID="lblTitle" runat="server"></asp:Label><%#Eval("Title")%></a>
            </div>
        </div>
    <div id="MelkdetailDiv">
        <div class="ApartmentImg">
            <div  style="background: none" id="divImg" runat="server">
                <asp:Image ID="MainImg" runat="server" Width="180px" Height="220px" BorderWidth="1px" />
            </div>
        </div>

        <div>
            <div class="DivMelkDetailsInner" >
                <img src="/Themes/Admin/Image/iconType.jpg" width="20px" />
                <asp:Label ID="Label1" runat="server" ForeColor="#990033">نوع ملک :</asp:Label>
              
                <asp:Label ID="lblmelkType" runat="server"></asp:Label>

            </div>
             <div class="DivMelkDetailsInner" >
                <img src="/Themes/Admin/Image/iconType.jpg" width="20px" />
                <asp:Label ID="Label12" runat="server" ForeColor="#990033">کد مسکن :</asp:Label>
              
                <asp:Label ID="lblCode" runat="server"></asp:Label>

            </div>

            <div class="DivMelkDetailsInner" >
                <img src="/Themes/Admin/Image/iconSale.jpg" width="20px"/>
                <asp:Label ID="Label2" runat="server" ForeColor="#990033">واگذاری :</asp:Label>
                <asp:Label ID="lblMelkAssin" runat="server"></asp:Label>

            </div>
           
          <div class="DivMelkDetailsInner" >
                  <img src="/Themes/Admin/Image/iconDollar.jpg" width="20px"/>
                <asp:Label ID="Label3" runat="server" ForeColor="#990033">قیمت : </asp:Label>
                <asp:Label ID="lblprice" runat="server"> </asp:Label>
              <%--  <asp:Label ID="lblPriceValue1" runat="server"></asp:Label>
               --%>

              <asp:Label ID="lblPriceRent" runat="server"> </asp:Label>
                <%--<asp:Label ID="lblPriceRentValue" runat="server"></asp:Label>

                <asp:Label ID="lblPriceMortageTitle" runat="server"> </asp:Label>--%>
                <asp:Label ID="lblPrinceMortage" runat="server"></asp:Label>

              <%--<asp:Label ID="lblPriceOnMeterTitle" runat="server"> </asp:Label>--%>
                <asp:Label ID="lblPriceOnMeter" runat="server"></asp:Label>
              


            </div>
           <div class="DivMelkDetailsInner" >
                <img src="/Themes/Admin/Image/iconArea.jpg"  width="20px" />
                <asp:Label ID="Label4" runat="server" ForeColor="#990033">محدوده :</asp:Label>
                <asp:Label ID="lblRange" runat="server"></asp:Label>

            </div>
          
             <div class="DivMelkDetailsInner" >
                <img src="/Themes/Admin/Image/iconArea.jpg"  width="20px" />
                <asp:Label ID="Label11" runat="server" ForeColor="#990033">آدرس :</asp:Label>
                <asp:Label ID="lblAddress" runat="server"></asp:Label>

            </div>
           <div class="DivMelkDetailsInner" >
                <img src="/Themes/Admin/Image/icontree.jpg" width="20px" />
                <asp:Label ID="Label5" runat="server" ForeColor="#990033">مشخصات عرصه :</asp:Label>
                <asp:Label ID="lblConfig" runat="server"></asp:Label>

            </div>
           <div class="DivMelkDetailsInner" >
                <img src="/Themes/Admin/Image/iconEmtiazat.png" width="20px" />
                <asp:Label ID="lbl1" runat="server" ForeColor="#990033">امتیازات :</asp:Label>
                <asp:Label ID="lblFacility" runat="server"></asp:Label>

            </div>

            <div class="DivMelkDetailsInner" >
                <img src="/Themes/Admin/Image/iconZirbana.jpg" width="20px"  />
                <asp:Label ID="Label7" runat="server" ForeColor="#990033">مشخصات زیر بنا :</asp:Label>
                <asp:Label ID="lblInfrastructure" runat="server"></asp:Label>

            </div>
            <div style="float:right;width:300px;">
            <div class="DivMelkDetailsInner" >
                <img src="/Themes/Admin/Image/iconSanad.jpg" width="20px" />
                <asp:Label ID="Label6" runat="server" ForeColor="#990033">وضعیت سند : </asp:Label>
                <asp:Label ID="lblstatusdoc" runat="server"></asp:Label>
            </div>

                     <div class="DivMelkDetailsInner" >
                <img src="/Themes/Admin/Image/iconSanad.jpg" width="20px" />
                <asp:Label ID="Label13" runat="server" ForeColor="#990033">وضعیت سکونت : </asp:Label>
                <asp:Label ID="lblStatusResidence" runat="server"></asp:Label>
            </div>

            <div style="width:300px">
                <div class="DivMelkDetailsInner" >
                <img src="/Themes/Admin/Image/iconEquipment.jpg" width="20px" />
                <asp:Label ID="Label8" runat="server" ForeColor="#990033">تجهیزات : </asp:Label>
                <asp:Label ID="lblAllFacility" runat="server"></asp:Label>
            </div></div>
     
            <div style="width:300px"><div class="DivMelkDetailsInner" >
                <img src="/Themes/Admin/Image/iconDocument.jpg" width="20px" />
                <asp:Label ID="Label9" runat="server" ForeColor="#990033">توضیحات : </asp:Label>
                <asp:Label ID="lblDesc" runat="server"></asp:Label>
            </div></div>

            <div style="width:300px"><div class="DivMelkDetailsInner" >
                <img src="/Themes/Admin/Image/iconDocument.jpg" width="20px" />
                <asp:Label ID="Label10" runat="server" ForeColor="#990033">سایر امکانات : </asp:Label>
                <asp:Label ID="lblotherFacility" runat="server"></asp:Label>
            </div></div>
            </div>

            <%--  <div class="ApartmentGoogleArt" style="width:220px;float:left">
                 <div>
                 <asp:Image ID="Image1" runat="server" Width="250px" Height="220px" />
            </div>
   </div>--%>
        </div>
         
       
    </div> <div style="clear:both">
            <asp:FormView ID="FmView" runat="server" CellPadding="4" ForeColor="#333333" Width="726px">
                <FooterStyle BackColor="#990000" Font-Bold="True" ForeColor="White" />
                <HeaderStyle BackColor="#990000" Font-Bold="True" ForeColor="White" />
                <HeaderTemplate>
                   مشخصات مالک

                </HeaderTemplate>
                <ItemTemplate>

            <div class="DivMelkDetailsInner" >
                <img src="/Themes/Admin/Image/name.png"/>
                <asp:Label ID="Label14" runat="server" ForeColor="#990033">نام :</asp:Label>
              
                <asp:Label ID="lblAdress" Text='<%#Eval("Name")+" "+Eval("Family") %>' runat="server"></asp:Label>

            </div>
             <div class="DivMelkDetailsInner" >
                <img src="/Themes/Admin/Image/tell.png"  />
                <asp:Label ID="Label16" runat="server" ForeColor="#990033">تلفن تماس:</asp:Label>
              
                <asp:Label ID="lblName"  Text='<%#Eval("Tell") %>'   runat="server"></asp:Label>

            </div>

                <div class="DivMelkDetailsInner" >
                <img src="/Themes/Admin/Image/mobile.png"  />
                <asp:Label ID="Label15" runat="server" ForeColor="#990033">موبایل:</asp:Label>
              
                <asp:Label ID="lblTell"  Text='<%#Eval("Mobile") %>'  runat="server"></asp:Label>

            </div>
       <div class="DivMelkDetailsInner" >
                <img src="/Themes/Admin/Image/email.png"  />
                <asp:Label ID="Label17" runat="server" ForeColor="#990033">ایمیل:</asp:Label>
              
                <asp:Label ID="Label18"  Text='<%#Eval("Email") %>'   runat="server"></asp:Label>

            </div>

</ItemTemplate>
                <PagerStyle BackColor="#fcfcef" ForeColor="#333333" HorizontalAlign="Center" />
                <RowStyle BackColor="#fcfcef" ForeColor="#333333" />
            </asp:FormView>
            </div>
</asp:Content>
