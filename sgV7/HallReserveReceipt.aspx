<%@ Page Language="C#" AutoEventWireup="true" CodeFile="HallReserveReceipt.aspx.cs" Inherits="HallReserveReceipt" %>

<asp:content id="Content1" contentplaceholderid="head" runat="Server">
    <link href="Themes/Public/Paging/Bank.css" rel="stylesheet" />
        <link href="Themes/Concert/css/Chair.css" rel="stylesheet" />

</asp:content>
<asp:content id="Content2" contentplaceholderid="ContentPlaceHolder2" runat="Server">
    <div class="paymentp container bank-pg fullPage">
        <div class="col-md-12 col-sm-12 col-xs-12 text-left">
        <asp:Button ID="btnBack" Visible="false"  runat="server" Text="بازگشت به صفحه رزرو سالن" CssClass="btn btn-success" />
        <asp:Button ID="btnAdmin"  Visible="false"  runat="server" Text="بازگشت به مدیریت" CssClass="btn btn-success" />
            </div>
  <asp:PlaceHolder ID="PlcMessage" runat="server" Visible="true">
        <div class="finall col-md-12 col-sm-12 col-xs-12 pd-30">
            <div id="divSuccess" runat="server" visible="false">
            <p>کاربر گرامی، عملیات رزرو  با موفقیت انجام شد.</p>
                </div>
             <div id="divPaymentByOrder" runat="server" visible="false">
            <p>کاربر گرامی، عملیات رزرو به صورت <b>موقت</b> با موفقیت انجام شد.</p><br />
                 <p>سانس های انتخابی شما ، پس از تایید مدیریت به صورت نهایی ثبت خواهند شد.</p>
                </div>
             <div class="alert alert-danger text-center col-md-12 col-sm-12 col-xs-12 noPad" style="font-size: 20px;">
            <asp:Label ID="lblMessage" runat="server" Text=" "></asp:Label>
             </div>

             <div ID="lblInstallmentPayment" visible="false"   runat="server" class="alert alert-danger text-center col-md-12 col-sm-12 col-xs-12 noPad" style="font-size: 20px;background-color:#e7e9ec !important">
            <asp:Label  id="lblinstalpayment" runat="server" Text="کاربر گرامی ،رزرو شما به صورت موقت انجام شد.برای قطعی کردن عملیات رزرو خود تا 5 روز آینده با در دست داشتن مدارک به واحد درآمد ،سازمان فرهنگی تفریحی شهرداری مراجعه کنید.  "></asp:Label>
             </div>
            <%--<p>از اینکه توانستیم امکان فروش اینترنتی بلیت توسط انتخاب ردیف و صندلی را برای شما عزیزان فراهم کنیم بر خود می بالیم.</p>
            
            <p>
                <img src="Themes/Concert/images/tik.png" />
                در این مرحله،حتما می بایست دکمه 
                <b>دانلود بلیت </b>
                را زده و بلیت را پرینت نمایید.دقت فرمایید میبایست به تعداد بلیت های خریداری شده ،پرینت داشته باشید و هر بلیت دارای بارکد باشد.پس از این مرحله دیگر نیازی به تماس یا مراجعه حضوری نخواهید داشت.
            </p>--%>
            <%--<p>
                با سپاس
            </p>--%>
        </div>
      <div class="col-md-12 col-sm-12 col-xs-12 text-center" style="margin-bottom:20px">
       
          <asp:Repeater ID="RpPrint" runat="server" >
             <ItemTemplate>
                   <asp:HyperLink ID="btndown" CssClass="btn btn-primary"  NavigateUrl =<%# "~/"+Eval("Value1").ToString()+"?i="+Eval("TicketId").ToString()+ "&g=" +Eval("TrackingCode").ToString() %>   runat="server"><%# Eval("Name").ToString() %></asp:HyperLink>
                 </ItemTemplate>
        
         </asp:Repeater>   

          </div>



     </asp:PlaceHolder>
       

    </div>

    <div>
        


      


    </div>

</asp:content>
