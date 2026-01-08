<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Ticket2.aspx.cs" Inherits="Ticket2" %>

<asp:content id="Content1" contentplaceholderid="head" runat="Server">
    <link href="Themes/Public/Paging/Bank.css" rel="stylesheet" />
        <link href="Themes/Concert/css/Chair.css" rel="stylesheet" />

</asp:content>
<asp:content id="Content2" contentplaceholderid="ContentPlaceHolder2" runat="Server">
    <div class="paymentp container bank-pg fullPage">
        <div class="col-md-12 col-sm-12 col-xs-12 text-left">
        <asp:Button ID="btnBack" Visible="false"  runat="server" Text="بازگشت به خرید  صندلی" CssClass="btn btn-success" />

        <asp:Button ID="btnAdmin"  Visible="false"  runat="server" Text="بازگشت به مدیریت" CssClass="btn btn-success" />
            </div>
  <asp:PlaceHolder ID="PlcMessage" runat="server" Visible="false">
        <div class="finall col-md-12 col-sm-12 col-xs-12 pd-30">
            <p>هنر دوست گرامی،خرید شما با موفقیت انجام شد.</p>
            <p>از اینکه توانستیم امکان فروش اینترنتی بلیت توسط انتخاب ردیف و صندلی را برای شما عزیزان فراهم کنیم بر خود می بالیم.</p>
            
            <p>
                <img src="Themes/Concert/images/tik.png" />
                در این مرحله،حتما می بایست دکمه <b>دانلود بلیت </b> را زده و بلیت را پرینت نمایید.دقت فرمایید میبایست به تعداد بلیت های خریداری شده ،پرینت داشته باشید و هر بلیت دارای بارکد باشد.پس از این مرحله دیگر نیازی به تماس یا مراجعه حضوری نخواهید داشت.
            </p> 
            <p>
                با سپاس
            </p>
        </div>
      <div class="col-md-12 col-sm-12 col-xs-12 text-center" style="margin-bottom:20px">
          <%--<asp:HyperLink ID="btnDownload" CssClass="btn btn-primary"   runat="server">دانلود</asp:HyperLink>--%>
          <asp:Repeater ID="RpPrint" runat="server" >
             <ItemTemplate>
                   <asp:HyperLink ID="btndown" CssClass="btn btn-primary"  NavigateUrl =<%# "~/"+Eval("Value1").ToString()+"?i="+Eval("TicketId").ToString()+ "&g=" +Eval("TrackingCode").ToString() %>   runat="server"><%# Eval("Name").ToString() %></asp:HyperLink>
                 </ItemTemplate>
        
         </asp:Repeater>   

          </div>



     </asp:PlaceHolder>
         <asp:PlaceHolder ID="plcMessageFish" runat="server" Visible="false">

               <div class="finall col-md-12 col-sm-12 col-xs-12 pd-30">
                <asp:Literal id="lblMessageByFish"  Mode="PassThrough" runat="server"></asp:Literal>
                    
           <%-- <p>هنر دوست گرامی،صندلی های انتخابی شما با موفقیت رزرو شد.</p>
            <p>از اینکه توانستیم امکان فروش اینترنتی بلیت توسط انتخاب ردیف و صندلی را برای شما عزیزان فراهم کنیم بر خود می بالیم.</p>
            
            <p>
                <img src="Themes/Concert/images/tik.png" />
                دقت نمایید که بلیت های رزرو شده  فقط به مدت 24 ساعت  رزرو شده باقی می مانند و پس از آن ، آزاد شده و قابل خریداری توسط عموم می باشند. 
                 </p>--%>
           
        </div>
             </asp:PlaceHolder>

        <div class="alert alert-danger text-center col-md-12 col-sm-12 col-xs-12 noPad" style="font-size: 20px;padding:15px">
            <asp:Label ID="lblMessage" runat="server"  Text=" "></asp:Label>
           
        </div>
        

    </div>

    <div>
        


      


    </div>

</asp:content>
