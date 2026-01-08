<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Prefactor.aspx.cs" Inherits="Prefactor" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <style>
        @media print {
            .no-print, .no-print * {
                display: none !important;

            }
        }
        #form1 {
        direction:rtl}
        #grdProductOrder {
  font-family: Arial, Helvetica, sans-serif;
  border-collapse: collapse;
  width: 100%;
}

#grdProductOrder td, #grdProductOrder th {
  border: 1px solid #0d0c0c;
  padding: 8px;
  text-align: center;
}

#grdProductOrder tr:nth-child(even){background-color: #f2f2f2;}

#grdProductOrder tr:hover {background-color: #ddd;}

#grdProductOrder th {
  padding-top: 12px;
  padding-bottom: 12px;
  text-align: center;
background-color: #D1D1D1;
color: black;
font-size: 15px;
}

     .cart-total-table{
         width: 48%;
float: left;
  font-family: Arial, Helvetica, sans-serif;
  border-collapse: collapse;

}

.cart-total-table td, .cart-total-table th {
  border: 1px solid #0d0c0c !important;
  padding: 8px;
  text-align: center;
}

.cart-total-table tr:nth-child(even){background-color: #f2f2f2;}

.cart-total-table tr:hover {background-color: #ddd;}

.cart-total-table th {
  padding-top: 12px;
  padding-bottom: 12px;
  text-align: center;
background-color: #D1D1D1;
color: black;
font-size: 15px;
 font-family: iransans;
}
        .cart-total-table {
             font-family: iransans;
        }
.button{
background: #FF6348;
color: white !important;
padding: 14px;}
        .no-print {
            position: relative;
            z-index: 10;
top: 38px;
text-align: center;
   font-family: iransans;
        }
@font-face {
    font-family: iransans;
    src: url(/Themes/Public/Fonts/iranian-sans-fontface/IRANSansWeb.eot?#iefix) format('embedded-opentype'), url(/Themes/Public/Fonts/iranian-sans-fontface/IRANSansWeb.woff) format('woff'), url(/Themes/Public/Fonts/iranian-sans-fontface/IRANSansWeb.ttf) format('truetype')
}
        #grdProductOrder {
            font-family:iransans;
        }
        .matnsite {
             font-family:iransans;
        }
        .title {
            font-weight: 600;
font-size:16px;
        }
        .invoice-title {
        font-size: 22px;
font-weight: 600;}
    </style>
    <link href="Themes/Public/bootstrap/css/bootstrap.min.css" rel="stylesheet" />
</head>
<body>
    <form id="form1" runat="server" >
        <div class="col-lg-12 col-md-12 col-sm-12 matnsite" > 
             <div class="col-lg-6 col-md-6 col-sm-6 col-xs-12" style="line-height: 2.5;text-align: center;">
                            <strong class="invoice-title">پیش فاکتور</strong>
                            <div class="component print-date"><span class="content"><span class="title">تاریخ چاپ:</span><asp:Label ID="lblDate" runat="server"></asp:Label></span></div>
                        </div>
                        <div class="col-lg-6 col-md-6 col-sm-6 col-xs-12" style="line-height: 2.5;text-align: center;">
                            <div class="component title"><span class="content"><span class="title">عنوان:</span><asp:Label ID="lblTitle" runat="server" Text=""></asp:Label></span></div>
                            <div class="component url"><span class="content"><span class="title">وب‌سایت:</span><asp:Label ID="lblWebsite" runat="server" Text=""></asp:Label></span></div>
                            <div class="component email"><span class="content"><span class="title">ایمیل:</span><asp:Label ID="lblEmail" runat="server" Text=""></asp:Label></span></div>
                        </div>
                 
                        <div class="col-lg-12 col-md-12 col-sm-12"  style="text-align:center;background-color: #d1d1d1;padding: 14px;display: inline-block;">
                            <span class="component address"><span class="content"><span class="title">آدرس:</span><asp:Label ID="lblAddress" runat="server" Text=""></asp:Label></span></span>
                            <span class="component postcode"><span class="content"><span class="title">کدپستی:</span><asp:Label ID="lblPostalCode" runat="server" Text=""></asp:Label></span></span>
                        </div>
               <div class="table-responsive">
            <asp:GridView ID="grdProductOrder" runat="server" PagerStyle-CssClass="FooterGrid" AllowPaging="True"
                PagerSettings-Visible="false" Width="100%" HeaderStyle-CssClass="HeadGrid" AutoGenerateColumns="False" OnRowDataBound="grdProductOrder_RowDataBound"
                DataKeyNames="Id" OnPageIndexChanging="grdProductOrder_PageIndexChanging" OnRowCommand="grdProductOrder_RowCommand" CssClass="table table-bordered">
                <Columns>
                    <asp:TemplateField HeaderText="ردیف">
                        <ItemTemplate>
                            <%# Container.DataItemIndex + 1 %>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:BoundField DataField="Title" HeaderText="عنوان محصول" />
                    <asp:TemplateField HeaderText="قیمت">
                        <ItemTemplate>
                            <%# SplitMoney(Eval("Price").ToString())%>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="مبلغ تخفیف">
                        <ItemTemplate>
                            
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:BoundField DataField="Count" HeaderText="تعداد" />
                    <asp:TemplateField HeaderText="قیمت کل">
                        <ItemTemplate>
                            <%# SplitMoney((Convert.ToInt32(Eval("Price")) * Convert.ToInt32(Eval("Count"))).ToString())%>
                        </ItemTemplate>
                    </asp:TemplateField>
                </Columns>
                <EmptyDataTemplate>
                    تاکنون هیچ اطلاعاتی ثبت نشده است
                </EmptyDataTemplate>
                <HeaderStyle CssClass="HeadGrid" />
                <PagerSettings Position="TopAndBottom" />
                <PagerStyle CssClass="FooterGrid" />
            </asp:GridView></div>
            <table class="cart-total-table table-responsive table-bordered">
                <tbody>
                    <tr class="cart-subtotal">
                        <th>مبلغ کل</th>
                        <td><asp:Label ID="lblPrice" runat="server" Text=""></asp:Label></td>
                    </tr>
                    <tr class="total-shipping">
                        <th>مبلغ حمل و نقل</th>
                        <td><asp:Label ID="lblTransport" runat="server" Text="0"></asp:Label>
                        </td>
                    </tr>
                    <tr class="order-total">
                        <th>مبلغ نهایی</th>
                        <td><asp:Label ID="lblWholePrice" runat="server" Text=""></asp:Label></td>
                    </tr>
                </tbody>
            </table>
        </div>
        <div class="no-print">
            <a href="#" class="button" onclick="print()">چاپ این برگه</a>
            <a href="#" onclick="location.href = document.referrer; return false;" class="button">بازگشت</a>
            <a href="ProductOrder.aspx" class="button">ادامه جهت تسویه حساب</a>
        </div>
    </form>
</body>
</html>
