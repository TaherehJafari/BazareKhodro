<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Ticket.aspx.cs" Inherits="Ticket" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <link href="Themes/Public/Paging/Bank.css" rel="stylesheet" />
    <link href="Themes/Concert/css/Chair.css" rel="stylesheet" />
    <script>

        function newtab(url) {
          
            var sURL = url;
            window.open(sURL, '_blank');
        }
    </script>
    <script type="text/javascript">
        function RefreshWindow() {
            
            setTimeout(function () {
                window.location = "temp233index.aspx";
            }, 2000);
            return false;
        }
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder2" runat="Server">
             <asp:Label ID="lbl1" runat="server" visible="false" Text=""></asp:Label>

    <div class="paymentp container bank-pg fullPage">
        <div class="col-md-12 col-sm-12 col-xs-12 text-left">
             <%--<asp:Label ID="lblbank" runat="server" Text=" bank"></asp:Label>--%>
            <asp:Button ID="btnBack" Visible="false" ClientIDMode="Static" runat="server" Text="بازگشت به خرید  صندلی" CssClass="btn btn-success" />

            <asp:Button ID="btnAdmin" ClientIDMode="Static" Visible="false" runat="server" Text="بازگشت به مدیریت" CssClass="btn btn-success" />
        </div>
        <asp:PlaceHolder ID="PlcMessage" runat="server" Visible="false">
            <div id="divfinal" runat="server" class="finall col-md-12 col-sm-12 col-xs-12 pd-30">
                <%--<p>هنر دوست گرامی،خرید شما با موفقیت انجام شد(تکمیل عملیات خرید منوط به دریافت بلیت از سایت است).</p>
                <p>از اینکه توانستیم امکان فروش اینترنتی بلیت توسط انتخاب ردیف و صندلی را برای شما عزیزان فراهم کنیم بر خود می بالیم.</p>

                <p>
                    <img src="Themes/Concert/images/tik.png" />
                    در این مرحله،حتما می بایست دکمه <b>دانلود بلیت </b>را زده و بلیت را پرینت نمایید.دقت فرمایید میبایست به تعداد بلیت های خریداری شده ،پرینت داشته باشید و هر بلیت دارای بارکد باشد.پس از این مرحله دیگر نیازی به تماس یا مراجعه حضوری نخواهید داشت.
                </p>--%>
                <p>
                    رزرو شما با موفقیت انجام شد
                </p>
            </div>




        </asp:PlaceHolder>
         
        <asp:PlaceHolder ID="plcMessageFish" runat="server" Visible="false">

            <div class="finall col-md-12 col-sm-12 col-xs-12 pd-30">
                <asp:Literal ID="lblMessageByFish" Mode="PassThrough" runat="server"></asp:Literal>

                <%-- <p>هنر دوست گرامی،صندلی های انتخابی شما با موفقیت رزرو شد.</p>
            <p>از اینکه توانستیم امکان فروش اینترنتی بلیت توسط انتخاب ردیف و صندلی را برای شما عزیزان فراهم کنیم بر خود می بالیم.</p>
            
            <p>
                <img src="Themes/Concert/images/tik.png" />
                دقت نمایید که بلیت های رزرو شده  فقط به مدت 24 ساعت  رزرو شده باقی می مانند و پس از آن ، آزاد شده و قابل خریداری توسط عموم می باشند. 
                 </p>--%>
            </div>
        </asp:PlaceHolder>
        <div class="col-md-12 col-sm-12 col-xs-12 text-center" style="margin-bottom: 20px">

            <div id="divshowTicket" runat="server" visible="false" class="select-ticket mb-5">
                <h2 class="select-ticket__heading d-flex justify-content-start align-items-center mb-2">
                    <img src="Themes/Temp228/assets/images/all-concerts-black.svg" alt="" class="me-2" width="24px" height="26px">
                    بلیت خریداری شده                    
                </h2>
                <ul class="select-ticket__list my-5">
                    <asp:Literal ID="litrticket" runat="server"></asp:Literal>

                </ul>
                <div class="select-ticket__more ms-auto px-3">
                    <div class="d-flex flex-wrap justify-content-sm-between justify-content-center">
                        <ul class="nav justify-content-start align-items-end">
                            <li class="nav-item me-3 mb-2">
                                <asp:Repeater ID="RpPrintCustome" runat="server">
                                    <ItemTemplate>
                                        <asp:HyperLink ID="btndown" CssClass="select-ticket__more--download nav-link d-flex justify-content-start align-items-center" NavigateUrl='<%# "~/"+Eval("Value1").ToString()+"?i="+Eval("TicketId").ToString()+ "&g=" +Eval("TrackingCode").ToString() %>' runat="server">
                                            <img src="Themes/Temp228/assets/images/document-download.svg" alt="" class="me-2" width="20px" height="20px">
                                    دانلود pdf
                                        </asp:HyperLink>
                                    </ItemTemplate>

                                </asp:Repeater>
                             
                            </li>
                            <li class="nav-item me-3 mb-2">
                                <a class="select-ticket__more--print nav-link d-flex justify-content-start align-items-center" href="#">
                                    <img src="Themes/Temp228/assets/images/note-2.svg" alt="" class="me-2" width="24px" height="24px">
                                    پرینت                      
                                </a>
                            </li>
                        </ul>

                    </div>
                </div>
            </div>
            <div id="divDefaultPrint" runat="server">
                <asp:Repeater ID="RpPrint" runat="server">
                    <ItemTemplate>
                        <asp:HyperLink ID="btndown" CssClass="btn btn-primary" NavigateUrl='<%# "~/"+Eval("Value1").ToString()+"?i="+Eval("TicketId").ToString()+ "&g=" +Eval("TrackingCode").ToString() %>' runat="server"><%# Eval("Name").ToString() %></asp:HyperLink>
                    </ItemTemplate>

                </asp:Repeater>
            </div>
           <%--  <div id="divDirectPrint" runat="server">
              <asp:Button ID="btndown" CssClass="btn btn-primary"  runat="server" Text="چاپ بلیت" OnClick="btndown_Click"></asp:Button>
              </div>--%>
        </div>
        <div id="divShowResult" runat="server" class="alert alert-danger text-center col-md-12 col-sm-12 col-xs-12 noPad" style="font-size: 20px; padding: 15px">
            
            <asp:Label ID="lblMessage" runat="server" Text=" "></asp:Label>

        </div>


    </div>

    <div>
    </div>

</asp:Content>
