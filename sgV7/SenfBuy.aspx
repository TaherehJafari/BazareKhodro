<%@ Page Title="" Language="C#" AutoEventWireup="true" CodeFile="SenfBuy.aspx.cs"
    Inherits="SenfBuy" %>

<%@ Register Src="~/Module/Registration.ascx" TagName="login" TagPrefix="NN" %>
<asp:content id="Content1" contentplaceholderid="head" runat="Server">
    <link href='<%=ResolveUrl("~/Themes/Public/Paging/login.css")%>' rel="stylesheet" />
    <style>
        .centerAlign {
            text-align: center;
        }

        h1 {
            font-size: 20px;
            text-align: center;
            border-bottom: solid 2px #7a7374;
            margin-top: 20px;
            padding: 30px;
            margin-top: 0%;
            margin-bottom: 1%;
        }


        td {
            text-align: center;
            padding: 2px 2px 2px 2px;
            padding: 6px;
        }

        .datatt {
            width: 100% !important;
        }

       
    </style>
    <script type="text/javascript">
        function postRefId(refIdValue) {
            var form = document.createElement("form");
            form.setAttribute("method", "POST");
            form.setAttribute("action", "https://bpm.shaparak.ir/pgwchannel/startpay.mellat");
            form.setAttribute("target", "_self");
            var hiddenField = document.createElement("input");
            hiddenField.setAttribute("name", "RefId");
            hiddenField.setAttribute("value", refIdValue);
            form.appendChild(hiddenField);
            document.body.appendChild(form);
            form.submit();
            document.body.removeChild(form);
        }

        function postTejId(ordValue, paiceValue, merchantId, revertVale) {
            var form = document.createElement("form");
            form.setAttribute("method", "POST");
            form.setAttribute("action", "https://pg.tejaratbank.net/paymentGateway/page");
            form.setAttribute("target", "_self");
            var hiddenField = document.createElement("input");
            hiddenField.setAttribute("name", "amount");
            hiddenField.setAttribute("value", ordValue);

            var hiddenFieldUrl = document.createElement("input");
            hiddenFieldUrl.setAttribute("name", "paymentId");
            hiddenFieldUrl.setAttribute("value", paiceValue);

            var hiddenFieldUrl = document.createElement("input");
            hiddenFieldUrl.setAttribute("name", "merchantId");
            hiddenFieldUrl.setAttribute("value", merchantId);

            var hiddenFieldUrl = document.createElement("input");
            hiddenFieldUrl.setAttribute("name", "revertURL");
            hiddenFieldUrl.setAttribute("value", revertVale);

            form.appendChild(hiddenField);
            form.appendChild(hiddenFieldUrl);
            document.body.appendChild(form);
            form.submit();
            document.body.removeChild(form);
        }
        $(document).ready(function () {
            $('#gridSystemModal').on('hidden.bs.modal', function (e) {
                document.getElementById('<%=btnHidden.ClientID %>').click();
                $('#<%=btnHidden.ClientID %>').click();
            });
        });

        function CloseLogin() {
            btnModalLoginClose.click();
        }
    </script>
</asp:content>
<asp:content id="Content2" contentplaceholderid="ContentPlaceHolder2" runat="Server">
</asp:content>
<asp:content id="Content3" contentplaceholderid="ContentPlaceHolder1" runat="Server">
</asp:content>
<asp:content id="Content4" contentplaceholderid="ContentPlaceHolder3" runat="Server">
    <asp:Button ID="btnHidden" runat="server" Style="display: none;" Text="" OnClick="btnHidden_Click"></asp:Button>
    <h1>دانلود بانک اطلاعات
        <asp:Label ID="lblTitle" runat="server"></asp:Label>
        <asp:Label ID="lblBoundry" Text="کشور" runat="server"></asp:Label>
        ،
        خرید شماره موبایل اتحادیه
        <asp:Label ID="lblTitle2" runat="server"></asp:Label>
        <asp:Label ID="lblBoundry2" Text="ایران" runat="server"></asp:Label>
    </h1>
    این پکیج شامل اطلاعات صنف <asp:Label ID="lblTitle3" runat="server"></asp:Label>
        <asp:Label ID="lblBoundry3" Text="کشور" runat="server"></asp:Label> میباشد. با خرید و دانلود بانک اطلاعات و شماره موبایل <asp:Label ID="lblTitle4" runat="server"></asp:Label> میتوانید تبلیغات خود را هدفمند نمایید و درصد اثر بخشی آن را افزایش دهید.
    <br />
    <div class="col-md-3" style="
margin: auto;
box-shadow: black;
box-shadow: 2px 2px 10px 3px #d5c2c4;">
        <asp:HyperLink ID="hlMainImage" runat="server" Style="display: block;
background-size: 256px 269px !important;
background: url('../Themes/Public/img/Senf.jpeg') center no-repeat;
    background-position-x: center;
    background-position-y: center;
    background-size: auto;
height:247px;
opacity: 0.7;
padding-top: 17px;">
      <div style="text-align:center;text-align: center;
font-size: 12px;
padding-top: 20px;
color: white;display: block;" > دانلود بانک اطلاعات و شماره موبایل   <br />
            <asp:Label ID="lblMainTitle" runat="server" Text=""></asp:Label> <br />
            <asp:Label ID="lblMainWhere" runat="server" Text=" کل کشور"></asp:Label> <br />
           </div>
        </asp:HyperLink>
    </div>
    <div class="col-md-6">
     <div class="col-md-12 color" style="padding:6px;"> - تعداد ردیف اطلاعات :
   <span style="font-weight:600"> <asp:Label ID="lblTCount" runat="server" Text=""></asp:Label>
        ردیف<br /></span> </div>
 
        <asp:GridView ID="grdProductPrice" runat="server" AllowPaging="true"
            PagerSettings-Visible="false" Width="95%" HeaderStyle-CssClass="HeadGrid" AutoGenerateColumns="False" CssClass="datatt">
            <Columns>
                <asp:TemplateField HeaderText="تعداد">
                    <ItemTemplate>
                        <asp:Label ID="Lblcn" runat="server" Text='<%# Eval("cn") %>'></asp:Label>
                    </ItemTemplate>
                    <ItemStyle CssClass="centerAlign" />
                </asp:TemplateField>
                <asp:BoundField DataField="Description" HeaderText="" />
                <asp:TemplateField HeaderText="قیمت (ريال)">
                    <ItemTemplate>
                        <asp:Label ID="LblPrice" runat="server" Text='<%# SplitMoney( Convert.ToInt32(Eval("Price")).ToString())%>'></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
            <EmptyDataTemplate>
                تاکنون هیچ اطلاعاتی ثبت نشده است
            </EmptyDataTemplate>
            <HeaderStyle CssClass="HeadGrid" />
            <PagerSettings Position="TopAndBottom" />
        </asp:GridView>
          
          
      <div class="col-lg-12 color" style="padding:6px">  - تعداد شماره های موبایل :
     <span style="font-weight:600"><asp:Label ID="lblMobCount" runat="server" Text="Label"></asp:Label>
        ردیف<br /></span></div>
         <div class="col-lg-12 color1" style="padding:6px;color:white">- فرمت فایل excel<br /></div>
          <div class="col-lg-12 color" style="padding:6px"> - دریافت فایل اکسل بلافاصله پس از خرید<br /></div>
          <div class="col-lg-12 color1" style="padding:6px;color:white"> - اطلاعات فایل اکسل شامل ستون های زیر است : نام واحد صنفی، نام مدیریت، شماره تماس، موبایل، آدرس، استان<br /></div>
    </div>
    <div class="col-md-3">
      <div class="col-lg-12 color">  قیمت :
   <span style="font-weight:600"><asp:Label ID="lblPrice" runat="server" Text=""></asp:Label>
            <asp:Label ID="lblType1" runat="server" Text=""></asp:Label><br /></span> </div>
        <p class="btnlbl p3a  col-lg-12 color">
            <b style="font-weight: inherit;">تخفیف:   </b>
            <span style="font-weight:600"> <asp:Label ID="lblDiscount" runat="server" Text=""></asp:Label>
            <asp:Label ID="lblType" runat="server" Text=""></asp:Label></span>
        </p>

        <p class="btnlbl p4a col-lg-12 color">
            <b style="font-weight: inherit;" >قیمت کل:  </b>
             <span style="font-weight:600"><asp:Label ID="LblPriceAll" runat="server" Text=""></asp:Label>
            <asp:Label ID="lblType2" runat="server" Text=""></asp:Label></span>
        </p>
        <div runat="server" id="divModal">
            <button type="button" class="btn btn-primary" data-toggle="modal" data-target="#gridSystemModal">خرید </button>
        </div>
        <div runat="server" id="divPay">
            <div class="DivFieldsContainerSection alrigt">
                <div id="Div4" class="alrigt firstselect">
                    <asp:DropDownList ID="drpPayment" runat="server" DataTextField="Text" DataValueField="Id" Font-Size="13px">
                    </asp:DropDownList>
                </div>
            </div>
            <asp:Button runat="server" Text="خرید" ID="btnBuy" OnClick="btnBuy_Click" />
            <asp:Label ID="lblError" runat="server" Text="" CssClass="errororder"></asp:Label>
        </div>
        <div runat="server" visible="false" id="divInfo">
            امکان خرید بانکهای اطلاعاتی با ارزش کمتر از 50،000 ریال وجود ندارد <br />
            <asp:HyperLink ID="hlBuyAll" style="color:blue" runat="server">خرید بانک کل کشور</asp:HyperLink>
        </div>
    </div>
    <div class="col-md-12 col-xs-12 col-sm-12 " style="text-align: justify;
padding: 21px;
background-color: #f4f4f4;

margin-top: 30px;">
        <asp:Label ID="LblHtml" runat="server" Text=""></asp:Label>
    </div>
    <div class="col-md-12 col-xs-12 col-sm-12" style="text-align: center;
padding-top: 21px;
padding-bottom: 21px;
background-color: #f4f4f4;
border-radius: 8px;
">
        <asp:Panel ID="pnlRelatedSenf" GroupingText="اتحادیه های مرتبط" runat="server">
            <asp:Repeater ID="rptRelated" OnItemDataBound="rptRelated_ItemDataBound" runat="server">
                <ItemTemplate>
                    <div class="col-md-2">
                    <asp:HyperLink ID="hlImage" runat="server" NavigateUrl='<%# "~/SenfBuy.aspx?SId=" + Eval("Id") %>'
                            Style="display: block; background-size: 214px 210px !important; background: url('../Themes/Public/img/Senf.jpeg') center no-repeat; background-position: 1px 1px; height: 200px; width: 200px; opacity: 0.7;border: solid 1px #777071;">
                     <span class="col-lg-12" style="
color: white;padding-top:28px;
font-size: 10px;display: block;"> دانلود بانک اطلاعات و<br /> شماره موبایل <%# Eval("Title") %>
                         <br />
                            <asp:Label ID="lblWhere" runat="server" Text=" کل کشور"></asp:Label>
                        </asp:HyperLink></div> 
              </span>
                </ItemTemplate>
            </asp:Repeater>
        </asp:Panel>
    </div>
    <br />
    <asp:HiddenField ID="hfPTitle" runat="server" />
    <div class="modal fade logModal" tabindex="-1" role="dialog" aria-labelledby="gridSystemModalLabel" id="gridSystemModal">
        <div class="modal-dialog" role="document">
            <div class="modal-content">
                <button id="btnModalLoginClose" type="button" class="close" data-dismiss="modal" aria-label="Close" style="padding: 0 10px"><span aria-hidden="true">&times;</span></button>

                <div class="modal-body">
                    <asp:UpdatePanel runat="server">
                        <ContentTemplate>
                            <NN:login runat="server" ID="ucloginUser" />
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </div>
                <div class="modal-footer">
                </div>
            </div>
        </div>
    </div>
</asp:content>