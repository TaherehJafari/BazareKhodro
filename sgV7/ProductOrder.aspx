<%@ Page Language="C#" AutoEventWireup="true" CodeFile="ProductOrder.aspx.cs" Inherits="ProductOrder" %>

<%@ Register Src="~/Module/Registration.ascx" TagPrefix="uc1" TagName="Registration" %>
<%@ Register Src="~/Module/Login.ascx" TagName="login" TagPrefix="NN" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <link href='<%= ResolveUrl("~/Themes/Public/shop/css/domtab-detail.css")%>' rel="stylesheet" />
    <link href='<%=ResolveUrl("~/Themes/Public/Paging/login.css")%>' rel="stylesheet" />
    <style>
        .s {
            position: relative;
            top: 33px
        }

        .pre-invoice {
            position: relative;
            top: 10px;
        }
    </style>
    <script src="Themes/Public/scripts-main/jquery-1.11.1.min.js"></script>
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
            $('#RegEditProfile').on('show.bs.modal', function (e) {
                if (document.getElementById("<%=ucRegEditProfile.FindControl("Img_Captcha").ClientID %>") != null &&
                    document.getElementById("<%=ucRegEditProfile.FindControl("Img_Captcha").ClientID %>") != undefined) {
                    var randomnumber = Math.floor(Math.random() * (1000 + 1) + 1); // la fonction magique
                    document.getElementById("<%=ucRegEditProfile.FindControl("Img_Captcha").ClientID %>").setAttribute('src', '<%: this.ResolveClientUrl("~/GenerateCaptcha.ashx") %>' + "?c=" + randomnumber.toString());
                }
            });

            $('#gridSystemModal').on('hidden.bs.modal', function (e) {
                document.getElementById('<%=btnHidden.ClientID %>').click();
                $('#<%=btnHidden.ClientID %>').click();
            });
        });

        function LoadEditModal() {
        }

        function CloseRegistration() {
            btnRegisterModal.click();
        }

        function RadioCheck(rb) {
            var gv = document.getElementById("<%=grdTransfer.ClientID%>");
            var rbs = gv.getElementsByTagName("input");
            var row = rb.parentNode.parentNode;
            for (var i = 0; i < rbs.length; i++) {
                if (rbs[i].type == "radio") {
                    if (rbs[i].checked && rbs[i] != rb) {
                        rbs[i].checked = false;
                        break;
                    }
                }
            }
        }

        function CloseLogin() {
            btnModalLoginClose.click();
        }

        function CloseEdit() {
            btnCloseEdit.click();
        }
    </script>
    <%--//////////////////////////////////////////////////////////--%>
    <style>
        .top-area {
            height: 16%;
            position: relative;
            width: 100%;
        }

        .ProductOrder-pg.container.fullPage {
            direction: rtl;
        }
    </style>
    <style type="text/css">
        .loading2 {
            /*display: none;*/
            position: fixed;
            top: 0;
            left: 0;
            right: 0;
            bottom: 0;
            width: 100%;
            /*background: rgba(0,0,0,0.55) url(Themes/Concert/images/loading1.gif) no-repeat center center;*/
            z-index: 10000;
        }
    </style>
    <%--//////////////////////////////////////////////////////////--%>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder2" runat="Server">

    <asp:HiddenField ID="HfService" runat="server" />
    <div class="ProductOrder-pg container fullPage">
        <%--<asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>--%>
        <asp:UpdatePanel ID="UpdatePanel2" runat="server" UpdateMode="Conditional">
            <Triggers>
                <asp:AsyncPostBackTrigger ControlID="btnHidden" EventName="Click" />
                <asp:AsyncPostBackTrigger ControlID="Wizard1" EventName="PreRender" />
                <asp:AsyncPostBackTrigger ControlID="Wizard1" EventName="NextButtonClick" />

            </Triggers>
            <ContentTemplate>
                <div id="LoadingSave" style="display: none; text-align: center" class="loading2">
                    <img src="/Themes/Concert/images/loading1.gif" />
                    <%-- <p>در حال اتصال به بانک</p>--%>
                </div>
                <asp:Button ID="btn1" runat="server" UseSubmitBehavior="false" Text="" OnClick="btn1_Click"></asp:Button>
                <asp:Button ID="btnHidden" runat="server" Style="display: none;" Text="" OnClick="btnHidden_Click"></asp:Button>
                <asp:Panel ID="PanelGrid" runat="server">
                    <div class="col-md-12 col-sm-12 col-xs-12 noPad ProductOrder-main">
                        <div id="MainDiv" class="col-md-12 col-sm-12 col-xs-12">
                            <div class="card_content">
                                <h3>سبد خرید
                                </h3>
                                <p>
                                    سبد خرید شامل کلیه محصولات درخواست شده 
		توسط شما می باشد.
                                </p>
                                <p>
                                    لطفا کالای مورد نظر و تعداد مورد نیاز 
		خود را بررسی نمایید.
                                </p>
                                <p>
                                    در صورت نیاز امکان خارج کردن محصولات از 
		سبد خرید و یا تغییر تعداد سفارشی از هریک موجود می باشد.
                                </p>
                                <p>
                                    خواهشمند است پس از اطمینان از صحت سفارش 
		بر روی کلید نهایی کردن سفارش کلیک کنید.
                                </p>
                            </div>
                        </div>
                        <div class="table-responsive">
                            <div>
                                <a style="font-size: 17px; padding: 4px; background-color: #275caa; color: white !important; padding: 4px; border-radius: 4px;"
                                    onclick="GetUrl();" class="button pre-invoice" target="_blank" rel="nofollow">پیش فاکتور</a>
                            </div>
                            <div id="alarmmsg" style="display: none" class="alert alert-warning col-md-12 col-sm-12 col-xs-12"></div>
                            <asp:Wizard ID="Wizard1" runat="server" ActiveStepIndex="0" OnInit="Wizard1_Init" OnActiveStepChanged="Wizard1_ActiveStepChanged" CssClass="table s"
                                OnNextButtonClick="Wizard1_NextButtonClick" OnFinishButtonClick="Wizard1_FinishButtonClick" DisplaySideBar="false"
                                StartNextButtonStyle-CssClass="Submit continu" StepPreviousButtonStyle-CssClass="Submit pervbt" StepPreviousButtonText="مرحله ی قبلی"
                                StartNextButtonText="مرحله ی بعد" StepNextButtonStyle-CssClass="Submit continu" StepNextButtonText="مرحله ی بعد"
                                FinishCompleteButtonText="ثبت نهایی" FinishPreviousButtonStyle-CssClass="Submit pervbt" FinishCompleteButtonStyle-CssClass="Submit continu"
                                FinishPreviousButtonText="مرحله ی قبلی" OnPreviousButtonClick="Wizard1_PreviousButtonClick">
                                <FinishCompleteButtonStyle CssClass="Submit continu" />
                                <FinishPreviousButtonStyle CssClass="Submit pervbt" />
                                <HeaderTemplate>
                                    <div class="levelofshop">
                                        <ul id="wizHeader" class="wizHeader col-md-8 col-md-offset-2 col-sm-12 col-xs-12 noPad" style="list-style-type: none">
                                            <div class="berder"></div>
                                            <asp:Repeater ID="SideBarList" runat="server">
                                                <ItemTemplate>
                                                    <li class="<%# GetClassForWizardStep(Container.DataItem) %>">
                                                        <div class="berder pervbor"></div>
                                                        <div class="leveltitle">
                                                            <span class="top-menuicon"><i></i></span>
                                                            <a title="<%#Eval("Name")%>">
                                                                <%# Eval("Name")%></a>
                                                        </div>
                                                        <div class="berder nextbor"></div>
                                                    </li>
                                                </ItemTemplate>
                                            </asp:Repeater>
                                            <div class="berder"></div>
                                        </ul>
                                    </div>
                                </HeaderTemplate>
                                <StartNextButtonStyle CssClass="Submit continu" />
                                <StepNextButtonStyle CssClass="Submit continu" />
                                <StepPreviousButtonStyle CssClass="Submit pervbt" />
                                <StartNavigationTemplate>
                                    <div style="float: right; padding-top: 3px; padding-left: 3px; margin-top: 24px; margin-bottom: 24px;">
                                        <asp:Button ID="btnWizardNext" CssClass="Submit btn btn-info" UseSubmitBehavior="false" runat="server" Text="مرحله ی بعد" CommandName="MoveNext" />
                                    </div>
                                </StartNavigationTemplate>
                                <StepNavigationTemplate>
                                    <div style="float: right; padding-top: 3px; padding-left: 3px; margin-bottom: 30px;">
                                        <asp:Button ID="btnWizardNext1" runat="server" CssClass="Submit btn btn-info" Text="مرحله ی بعد" CommandName="MoveNext" />
                                    </div>
                                    <div style="float: right; padding-top: 3px; padding-left: 3px">
                                        <asp:Button ID="btnWizardPrevious1" CausesValidation="false" CssClass="Submit btn btn-primary" runat="server" Text="مرحله ی قبل" CommandName="MovePrevious" />
                                    </div>
                                </StepNavigationTemplate>
                                <FinishNavigationTemplate>
                                    <div style="float: right; padding-top: 3px; padding-left: 3px; margin-bottom: 30px">
                                        <asp:Button ID="FinishButton" CssClass="Submit btn btn-info" runat="server" Text="ثبت نهایی" CommandName="MoveComplete" />
                                    </div>
                                    <div style="float: right; padding-top: 3px; padding-left: 3px">
                                        <asp:Button ID="btnWizardPrevious1" CausesValidation="false" CssClass="Submit btn btn-primary" runat="server" Text="مرحله ی قبل" CommandName="MovePrevious" />
                                    </div>
                                </FinishNavigationTemplate>
                                <WizardSteps>
                                    <asp:WizardStep ID="WizardStep1" runat="server" Title="سبد کالا">
                                        <asp:GridView ID="GridViewBasket" runat="server" AutoGenerateColumns="False" BorderColor="#f0f1f2" BorderStyle="solid"
                                            BorderWidth="1px" CssClass="alldata" DataKeyNames="Id" GridLines="None" OnRowCommand="GridViewBasket_RowCommand"
                                            OnRowDataBound="GridViewBasket_RowDataBound" ShowFooter="True" Style="margin: auto" Width="100%">
                                            <Columns>
                                                <asp:TemplateField HeaderText="عنوان" ItemStyle-HorizontalAlign="Center">
                                                    <ItemTemplate>
                                                        <%#Eval("Title") %><br />
                                                        <a href='/ListProduct/ProId/<%#Eval("UserId") %>' style="font-size: small"><span>فروشنده : <%#Eval("CompanyName") %></span></a>
                                                    </ItemTemplate>
                                                    <ItemStyle HorizontalAlign="Center" />
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="فی محصول" ItemStyle-HorizontalAlign="Center">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblPrice" runat="server" EnableViewState="true" ForeColor="red" Text='<%# SplitMoney(Eval("Price").ToString()) %>' ViewStateMode="Enabled"></asp:Label>
                                                        <%#Eval("Price").ToString()!="" ? Eval("priceType"):"-" %>
                                                    </ItemTemplate>
                                                    <ItemStyle HorizontalAlign="Center" />
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="تعداد" ItemStyle-HorizontalAlign="Center">
                                                    <ItemTemplate>
                                                        
                                                        <asp:HiddenField ID="hfCount" Value='<%#Eval("Count") %>' runat="server"></asp:HiddenField>
                                                        <asp:HiddenField ID="hfOrderType" Value='<%#Eval("OrderType") %>' runat="server"></asp:HiddenField>
                                                        <asp:TextBox runat="server" Text="1" class="txtQuantity add-to-cut" 
                                                            maxValue='<%#Eval("MaxVal") %>'
                                                            minValue='<%#Eval("MinVal") %>' 
                                                            orderPrice='<%#Eval("OrderPrice") %>'
                                                            ID="txtCountProduct" OrderIsActive='<%#Eval("OrderIsActive") %>'
                                                            OnTextChanged="txtCountProduct_TextChanged"
                                                            OrderType='<%#Eval("OrderType") %>'
                                                            OPrice='<%#Eval("OPrice") %>'
                                                            Price='<%#Eval("Price") %>' 
                                                            data-id='<%#Eval("ProductId") %> '
                                                            data-price='<%#Eval("Price") %> '
                                                          
                                                            onkeyup="KeyDown00(this.value,this);"
                                                            onblur="KeyDown00(this.value,this);"
                                                            >  

                                                        </asp:TextBox>
                                                    </ItemTemplate>
                                                    <ItemStyle HorizontalAlign="Center" />
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="قیمت">
                                                    <ItemTemplate>
                                                        <asp:Label ID="LabelPriceRed" runat="server" EnableViewState="true" ForeColor="red" Text='<%# SplitMoney((Convert.ToInt64(Eval("Price"))*Convert.ToInt32(Eval("Count"))).ToString()) %>' ViewStateMode="Enabled"></asp:Label>
                                                        <%#Eval("Price").ToString()!="" ? Eval("priceType"):"-" %>
                                                    </ItemTemplate>
                                                    <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                                                    <FooterTemplate>
                                                        قیمت کل خرید:
                                                        <asp:Label ID="LblAllPriceRed" CssClass="asdfasdf" runat="server" Text=""></asp:Label>
                                                        <%#Eval("priceType")%>
                                                    </FooterTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="مبلغ قابل پرداخت">
                                                    <ItemTemplate>
                                                        <asp:Label ID="LabelPricePay" runat="server" EnableViewState="true" ForeColor="red" Text='<%# SplitMoney((Convert.ToInt64(Eval("OrderPrice"))*Convert.ToInt32(Eval("Count"))).ToString()) %>' ViewStateMode="Enabled"></asp:Label>
                                                        <%#Eval("OrderPrice").ToString()!="" ? Eval("priceType"):"-" %>
                                                    </ItemTemplate>
                                                    <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                                                    <FooterTemplate>
                                                        قابل پرداخت:
                                                <asp:Label ID="LblAllPrice" runat="server" CssClass="footerprice sdfsdf" Text=""></asp:Label>
                                                        <%#Eval("priceType")%>
                                                    </FooterTemplate>
                                                </asp:TemplateField>
                                                <asp:BoundField DataField="OrderTypeDesc" HeaderText="نوع">
                                                    <ItemStyle HorizontalAlign="Center" />
                                                </asp:BoundField>
                                                <asp:TemplateField HeaderText="حذف">
                                                    <ItemTemplate>

                                                        <asp:ImageButton ID="imgDelete" CausesValidation="false" runat="server" CommandName="DeleteOrder" ImageUrl="~/Themes/Public/Paging/images/delete.png"   /> <%--OnClientClick="javascript:return selectedRowInGridView(this)"--%>
                                                       <%-- <asp:LinkButton CommandName="DeleteOrder" runat="server">
                                                            <span class="ms-2" href="" data-id='<%# Eval("ProductId") %>' onclick="handleRemoveFromCart(this,'0')"> <img  src="/Themes/Public/Paging/images/delete.png"/></span>
                                                        </asp:LinkButton>--%>
                                                           </ItemTemplate>
                                                    <ItemStyle HorizontalAlign="Center" />
                                                </asp:TemplateField>



                                                <asp:BoundField DataField="OrderLineId" HeaderText="OrderLineId" Visible="False" />
                                            </Columns>
                                            <HeaderStyle Font-Size="14px" />
                                            <RowStyle BorderColor="#f0f1f2" BorderStyle="solid" BorderWidth="1px" />
                                            <EmptyDataTemplate>
                                            </EmptyDataTemplate>
                                        </asp:GridView>
                                    </asp:WizardStep>
                                    <asp:WizardStep ID="WizardStep2" runat="server" Title="تکمیل اطلاعات">
                                        <div id="divNoAddress" runat="server" class="col-md-12 col-sm-12 col-xs-12">
                                            <button type="button" class="btn btn-info center-block" style="background-color: #428bca!important" data-toggle="modal" data-target="#RegEditProfile">به منظور تکمیل اطلاعات ، اینجا کلیک نمایید . </button>
                                        </div>
                                        <div id="divLogedIn" runat="server" class="col-md-12 col-sm-12 col-xs-12 noPad">
                                            <div class="col-md-12 text-center" style="margin-bottom: 15px">
                                                <button type="button" id="btnNewAddress" class="btn btn-info" style="background-color: #428bca!important" data-toggle="modal" data-backdrop="static"
                                                    data-keyboard="false" data-target="#RegisterModal">
                                                    <i class="glyphicon glyphicon-plus-sign"></i>
                                                    برای ثبت مشخصات جدید اینجا کلیک کنید.
                                                </button>
                                            </div>
                                            <div class="col-md-6">
                                                <asp:RadioButton runat="server" Checked="true" GroupName="gpAddressInfo" ID="rbProfileInfo" Text="مشخصات پروفایل"></asp:RadioButton>
                                                <table class="col-md-12 table-profile table table-bordered">
                                                    <tr>
                                                        <td class="col-md-6">
                                                            <span>نام و نام خانوادگی:</span>
                                                            <asp:Label runat="server" ID="lblName" Text=""></asp:Label>
                                                        </td>
                                                        <td class="col-md-6">
                                                            <span>موبایل :</span>
                                                            <asp:Label runat="server" ID="lblMobile" Text=""></asp:Label>
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td class="col-md-6">
                                                            <span>استان:</span>
                                                            <asp:Label runat="server" ID="lblProvince" Text=""></asp:Label>
                                                        </td>
                                                        <td class="col-md-6">
                                                            <span>شهر:</span>
                                                            <asp:Label runat="server" ID="lblCity" Text=""></asp:Label>
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td class="col-md-6">
                                                            <span>کدپستی:</span>
                                                            <asp:Label runat="server" ID="lblPostalCode" Text=""></asp:Label>
                                                        </td>
                                                        <td class="col-md-6">
                                                            <span>تلفن:</span>
                                                            <asp:Label runat="server" ID="lblPhone" Text=""></asp:Label>
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td class="" colspan="2">
                                                            <span>آدرس:</span>
                                                            <asp:Label runat="server" ID="lblAddress" Text=""></asp:Label>
                                                        </td>
                                                    </tr>
                                                </table>
                                            </div>
                                            <div id="divNewInf" runat="server" style="display: none" class="col-md-6">
                                                <div class="col-xs-12">
                                                    <asp:RadioButton runat="server" GroupName="gpAddressInfo" ID="rbNewInfo" Text="مشخصات جدید تحویل گیرنده"></asp:RadioButton>

                                                    <table class="col-md-12 table-profile table table-bordered">
                                                        <tr>
                                                            <td class="col-md-6">
                                                                <span>نام و نام خانوادگی:</span>
                                                                <asp:Label runat="server" ID="lblNewName" Text=""></asp:Label>
                                                            </td>
                                                            <td class="col-md-6">
                                                                <span>موبایل :</span>
                                                                <asp:Label runat="server" ID="lblNewMobile" Text=""></asp:Label>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td class="col-md-6">
                                                                <span>استان:</span>
                                                                <asp:Label runat="server" ID="lblNewProvince" Text=""></asp:Label>
                                                            </td>
                                                            <td class="col-md-6">
                                                                <span>شهر:</span>
                                                                <asp:Label runat="server" ID="lblNewCity" Text=""></asp:Label>
                                                            </td>
                                                        </tr>

                                                        <tr>
                                                            <td class="col-md-6">
                                                                <span>کدپستی:</span>
                                                                <asp:Label runat="server" ID="lblNewPostalCode" Text=""></asp:Label>
                                                            </td>
                                                            <td class="col-md-6">
                                                                <span>تلفن:</span>
                                                                <asp:Label runat="server" ID="lblNewPhone" Text=""></asp:Label>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td class="" colspan="2">
                                                                <span>آدرس:</span>
                                                                <asp:Label runat="server" ID="lblNewAddress" Text=""></asp:Label>
                                                            </td>
                                                        </tr>
                                                    </table>


                                                </div>
                                            </div>
                                        </div>
                                        <div id="divNotLogedIn" runat="server" class="col-md-12 col-sm-12 col-xs-12  noPad">
                                            <div class="col-md-6 col-sm-6 col-xs-12 seprate-L" id="divRegister" runat="server" style="padding: 15px">
                                                <div class="col-md-12 col-sm-12 col-xs-12 noPad matn-login">
                                                    <p>تازه وارد هستید؟</p>
                                                    <p>برای تکمیل فرآیند خرید خود ثبت نام کنید</p>
                                                </div>
                                                <uc1:Registration runat="server" ID="ucRegistration" />
                                            </div>
                                            <div class="col-md-6 col-sm-6 col-xs-12 text-center" id="divlogin" runat="server" style="padding: 15px">
                                                <i class="fas fa-lock lock-custom"></i>
                                                <p>عضو  هستید؟</p>
                                                <p>برای تکمیل فرآیند خرید خود وارد شوید  </p>
                                                <button type="button" class="btn btn-primary" data-toggle="modal" data-target="#gridSystemModal">ورود </button>
                                            </div>
                                        </div>
                                    </asp:WizardStep>
                                    <asp:WizardStep ID="WizardStep3" runat="server" Title="نحوه ارسال">
                                        <asp:GridView ID="grdTransfer" runat="server" AllowPaging="true" AutoGenerateColumns="false" BorderWidth="0px" CellSpacing="10" CssClass="descriptiont" DataKeyNames="Id,Price" Font-Size="13px" SortedDescendingHeaderStyle-BorderWidth="0px" Width="100%">
                                            <Columns>
                                                <asp:TemplateField>
                                                    <ItemTemplate>
                                                        <asp:RadioButton ID="RadioButton1" runat="server" onclick="RadioCheck(this);" />
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField>
                                                    <ItemTemplate>
                                                        <asp:Image ID="ImgImage" runat="server" Height="50" ImageUrl='<%#"~/Upload/Transfer/Small/"+Eval("Image") %>' Width="60" />
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField>
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblTitle" runat="server" CssClass="send-kala" Text='<%#Eval("Title") %>'></asp:Label>
                                                        <asp:Label ID="lblDesc" runat="server" Text='<%#Eval("Description") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField>
                                                    <ItemTemplate>
                                                        <span class="sendprice">هزینه ارسال : </span>
                                                        <asp:Label ID="lblDescription" runat="server" CssClass="sendpricedt" Text='<%# Convert.ToBoolean(Eval("PriceIsDefine"))==true?SplitMoney(Eval("Price").ToString())+TypePrice():Eval("PriceDesc")  %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                            </Columns>
                                            <SortedDescendingHeaderStyle BorderWidth="0px" />
                                        </asp:GridView>
                                    </asp:WizardStep>
                                    <asp:WizardStep ID="WizardStep4" runat="server" Title="نحوه پرداخت">
                                        <asp:GridView ID="grdPrice" runat="server" AutoGenerateColumns="False" BorderColor="#f0f1f2" BorderStyle="solid" BorderWidth="0px" CssClass="lastlevel" GridLines="None" OnRowCommand="GridViewBasket_RowCommand" OnRowDataBound="grdPrice_RowDataBound" ShowFooter="True" Style="margin: auto" Width="100%">
                                            <Columns>
                                                <asp:BoundField DataField="Title" HeaderText="عنوان">
                                                    <ItemStyle HorizontalAlign="Center" />
                                                </asp:BoundField>
                                                <asp:TemplateField HeaderText="فی محصول" ItemStyle-HorizontalAlign="Center">
                                                    <ItemTemplate>
                                                        <asp:HiddenField ID="hfDiscountId" Value='<%#Eval("DiscountId") %>' runat="server"></asp:HiddenField>
                                                        <asp:HiddenField ID="hfDiscountValue" Value='<%#Eval("DiscountValue") %>' runat="server"></asp:HiddenField>
                                                        <asp:HiddenField ID="hfDiscountType" Value='<%#Eval("DiscountType") %>' runat="server"></asp:HiddenField>
                                                        <asp:Label ID="lblPrice" runat="server" EnableViewState="true" ForeColor="red" Text='<%# SplitMoney(Eval("Price").ToString()) %>' ViewStateMode="Enabled"></asp:Label>
                                                        <%#Eval("Price").ToString()!="" ? Eval("priceType"):"-" %>
                                                    </ItemTemplate>
                                                    <ItemStyle HorizontalAlign="Center" />
                                                </asp:TemplateField>
                                                <asp:BoundField DataField="Count" HeaderText="تعداد">
                                                    <ItemStyle HorizontalAlign="Center" />
                                                </asp:BoundField>
                                                <asp:BoundField DataField="OrderTypeDesc" HeaderText="نوع ">
                                                    <ItemStyle HorizontalAlign="Center" />
                                                </asp:BoundField>
                                                <asp:TemplateField HeaderText="قیمت">
                                                    <ItemTemplate>
                                                        <asp:Label ID="LabelPayPriceRed" runat="server" EnableViewState="true" ForeColor="red" Text='<%# SplitMoney((Convert.ToInt64(Eval("Price"))*Convert.ToInt32(Eval("Count"))).ToString()) %>' ViewStateMode="Enabled"></asp:Label>
                                                        <%#Eval("Price").ToString() != "" ? Eval("priceType"):"-" %>
                                                    </ItemTemplate>
                                                    <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="مبلغ قابل پرداخت">
                                                    <ItemTemplate>
                                                        <asp:Label ID="LabelPayPrice" runat="server" EnableViewState="true" ForeColor="red" Text='<%# SplitMoney((Convert.ToInt64(Eval("OrderPrice"))*Convert.ToInt32(Eval("Count"))).ToString()) %>' ViewStateMode="Enabled"></asp:Label>
                                                        <%#Eval("OrderPrice").ToString()!="" ? Eval("priceType"):"-" %>
                                                    </ItemTemplate>
                                                    <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                                                    <FooterTemplate>
                                                        <div class="finalprice">
                                                            <p>
                                                                <span class="lbll">جمع کل خرید شما: </span><span class="pricenumber">
                                                                    <asp:Label ID="LblAllPriceRed" runat="server" CssClass="leftprices" Text=""></asp:Label>
                                                                    <%#TypePrice() %></span>
                                                            </p>
                                                            <p>
                                                                <span class="lbll">قابل پرداخت: </span><span class="pricenumber">
                                                                    <asp:Label ID="LblAllPrice" runat="server" CssClass="leftprices" Text=""></asp:Label>
                                                                    <%#TypePrice() %></span>
                                                            </p>
                                                            <asp:PlaceHolder ID="plcTrasfer" runat="server" Visible="false">
                                                                <p>
                                                                    <span class="lbll">هزینه ارسال: </span><span class="pricenumber">
                                                                        <asp:Label ID="lblTransfer" runat="server" CssClass="leftprices" Text=""></asp:Label>
                                                                        <%#TypePrice() %></span>
                                                                </p>
                                                            </asp:PlaceHolder>
                                                            <p>
                                                                <span class="lbll">جمع کل قابل پرداخت: </span><span class="pricenumber">
                                                                    <asp:Label ID="lblSumPrice" runat="server" CssClass="leftprices" Text=""></asp:Label>
                                                                    <%#TypePrice()%></span>
                                                            </p>
                                                        </div>
                                                    </FooterTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="مبلغ پس از تخفیف" Visible="false">
                                                    <ItemTemplate>
                                                        <asp:Label runat="server" ID="lblWithDiscount" EnableViewState="true" ForeColor="red" Text='<%# SplitMoney((Convert.ToInt64(Eval("OrderPrice"))*Convert.ToInt32(Eval("Count"))).ToString()) %>' ViewStateMode="Enabled"></asp:Label>
                                                        <%#Eval("OrderPrice").ToString()!="" ? Eval("priceType"):"-" %>
                                                    </ItemTemplate>
                                                    <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                                                </asp:TemplateField>
                                                <asp:BoundField DataField="OrderLineId" HeaderText="OrderLineId" Visible="False" />
                                            </Columns>
                                            <HeaderStyle Font-Size="14px" />
                                            <RowStyle BorderColor="#f0f1f2" BorderStyle="solid" BorderWidth="1px" />
                                            <EmptyDataTemplate>
                                                <img src="images/me1.gif" />
                                            </EmptyDataTemplate>
                                        </asp:GridView>
                                        <div class="alert alert-info form-inline col-md-6 col-md-offset-3 col-sm-6 col-xs-6 text-center" style="margin-top: 15px;">
                                            <asp:UpdatePanel ID="UpdatePanel3" runat="server" UpdateMode="Conditional">
                                                <ContentTemplate>
                                                    <h4><i class="fas fa-tags"></i>
                                                        استفاده از کد تخفیف</h4>
                                                    <p>با ثبت کد تخفیف، مبلغ کد تخفیف از "مبلغ قابل پرداخت" کسر می‌شود.</p>
                                                    <asp:TextBox runat="server" ID="txtDiscount" class="form-control" Style="width: auto; display: inline-block"></asp:TextBox>
                                                    <asp:Button runat="server" ID="btnApplyDiscount" Text="" OnClick="btnApplyDiscount_Click" class="btn btn-primary"></asp:Button>
                                                    <div runat="server" id="divDesc"></div>
                                                </ContentTemplate>
                                            </asp:UpdatePanel>
                                        </div>
                                        <div class="col-md-8">
                                            در صورتیکه توضیحاتی برای سفارش خود دارید در کادر زیر وارد نمایید
                                            <br />
                                            <asp:TextBox ID="txtOrderDesc" CssClass="form-control" runat="server" TextMode="multiLine"></asp:TextBox>
                                        </div>
                                        <asp:UpdatePanel ID="UpdatePanel1" runat="server" UpdateMode="Conditional">
                                            <ContentTemplate>
                                                <asp:RadioButtonList ID="rblPayment" runat="server" AutoPostBack="True" CssClass="selectway" DataTextField="Name"
                                                    DataValueField="Value" OnSelectedIndexChanged="rblPayment_SelectedIndexChanged" RepeatDirection="Horizontal"
                                                    RepeatLayout="Table" Width="100%">
                                                </asp:RadioButtonList>
                                                <asp:RequiredFieldValidator ID="RequiredFieldValidator6" runat="server" ControlToValidate="rblPayment" ErrorMessage="*" ForeColor="Red" InitialValue="" SetFocusOnError="True"> </asp:RequiredFieldValidator>
                                                <div class="alrigt" style="margin-top: 5px">
                                                    <asp:Label ID="lblDescPayment" runat="server" Text=""></asp:Label>
                                                </div>
                                                <div class="DivFieldsContainerSection alrigt">
                                                    <div id="Div4" class="alrigt firstselect">
                                                        <asp:DropDownList ID="drpPayment" runat="server" DataTextField="Text" DataValueField="Id" Font-Size="13px" Visible="false">
                                                        </asp:DropDownList>
                                                    </div>
                                                </div>
                                                <asp:PlaceHolder ID="plcPayment" runat="server" Visible="false">
                                                    <div class="alrigt">
                                                        <asp:Label ID="lblTextNumber" runat="server" CssClass="Label" Text=""></asp:Label>
                                                        <asp:TextBox ID="txtNumber" runat="server"></asp:TextBox>
                                                    </div>
                                                    <div class="alrigt">
                                                        <asp:Label ID="lblDate" runat="server" CssClass="Label" Text=""></asp:Label>
                                                        <asp:TextBox ID="txtDate" runat="server"></asp:TextBox>
                                                    </div>
                                                    <div class="alrigt">
                                                        <span class="Label">مبلغ:</span>
                                                        <asp:TextBox ID="txtPrice" runat="server" onkeyup="this.value=price(this.value);"></asp:TextBox>
                                                        <asp:Label ID="lblTypePrice" runat="server"></asp:Label>
                                                    </div>
                                                </asp:PlaceHolder>
                                            </ContentTemplate>
                                        </asp:UpdatePanel>
                                    </asp:WizardStep>
                                </WizardSteps>
                            </asp:Wizard>
                        </div>
                        <asp:Label ID="lblError" runat="server" Text="" CssClass="errororder"></asp:Label>
                    </div>
                    <asp:HiddenField ID="hfTransferId" runat="server"></asp:HiddenField>
                </asp:Panel>
            </ContentTemplate>
        </asp:UpdatePanel>
        <asp:UpdatePanel runat="server" ID="updatePanelTop" UpdateMode="Conditional" ChildrenAsTriggers="True">
            <ContentTemplate>
                <div class="modal fade" tabindex="-1" role="dialog" aria-labelledby="RegEditProfileLabel" id="RegEditProfile" data-backdrop="static">
                    <div class="modal-dialog RegEditProfile" role="document">
                        <div class="modal-content">
                            <div class="modal-header">
                                <button type="button" class="close" data-dismiss="modal" id="btnCloseEdit" aria-label="Close"><span aria-hidden="true">&times;</span></button>
                                <h4 class="modal-title" id="RegEditProfileLabel"><%=Resources.Resource.EditProfile %></h4>
                            </div>
                            <div class="modal-body">
                                <asp:UpdatePanel runat="server">
                                    <ContentTemplate>
                                        <uc1:Registration runat="server" ID="ucRegEditProfile" />
                                    </ContentTemplate>
                                    <Triggers>
                                        <asp:AsyncPostBackTrigger ControlID="ucRegEditProfile" />
                                    </Triggers>
                                </asp:UpdatePanel>
                            </div>
                            <div class="modal-footer">
                            </div>
                        </div>
                        <!-- /.modal-content -->
                    </div>
                    <!-- /.modal-dialog -->
                </div>
                <!-- /.modal -->
            </ContentTemplate>
        </asp:UpdatePanel>
        <div class="modal fade logModal" tabindex="-1" role="dialog" aria-labelledby="gridSystemModalLabel" id="gridSystemModal">
            <div class="modal-dialog" role="document">
                <div class="modal-content">
                    <%--<div class="modal-header">--%>
                    <button id="btnModalLoginClose" type="button" class="close" data-dismiss="modal" aria-label="Close" style="padding: 0 10px"><span aria-hidden="true">&times;</span></button>
                    <%-- <h4 class="modal-title" id="gridSystemModalLabel"><%=Resources.Resource.Login %></h4>--%>
                    <%--</div>--%>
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
                <!-- /.modal-content -->
            </div>
            <!-- /.modal-dialog -->
        </div>
        <!-- /.modal -->
        <div class="modal fade" tabindex="-1" role="dialog" aria-labelledby="RegisterModalLabel" id="RegisterModal">
            <div class="modal-dialog" role="document">
                <div class="modal-content">
                    <div class="modal-header">
                        <button id="btnRegisterModal" type="button" class="close" data-dismiss="modal" aria-label="Close"><span aria-hidden="true">&times;</span></button>
                        <h4 class="modal-title" id="RegisterModalLabel"><%=Resources.Resource.Register %></h4>
                    </div>
                    <div class="modal-body">
                        <asp:UpdatePanel ID="upNewInf" UpdateMode="Conditional" runat="server">
                            <ContentTemplate>
                                <div id="divOName" runat="server" class="form-group col-md-7">
                                    <asp:RequiredFieldValidator ID="rfvOName" runat="server"
                                        ControlToValidate="txtOName" Display="Dynamic" ErrorMessage="*"
                                        ForeColor="Red" ValidationGroup="vgNewInfo"></asp:RequiredFieldValidator>
                                    <asp:Label runat="server" ID="lblOName" Text=""></asp:Label>
                                    <asp:TextBox ID="txtOName" runat="server" Rows="3" CssClass="form-control"></asp:TextBox>
                                </div>
                                <div id="divLastName" runat="server" class="form-group col-md-7">
                                    <asp:RequiredFieldValidator ID="rfvLastName" runat="server"
                                        ControlToValidate="txtLastName" Display="Dynamic" ErrorMessage="*"
                                        ForeColor="Red" ValidationGroup="vgNewInfo"></asp:RequiredFieldValidator>
                                    <asp:Label runat="server" ID="lblLastName" Text=""></asp:Label>
                                    <asp:TextBox ID="txtLastName" runat="server" Rows="3" CssClass="form-control"></asp:TextBox>
                                </div>
                                <asp:UpdatePanel ID="UpProvince" UpdateMode="Conditional" runat="server">
                                    <ContentTemplate>
                                        <div id="divProvince" runat="server" class="form-group col-md-7">
                                            <asp:RequiredFieldValidator ID="rfvProvince" runat="server" InitialValue=" "
                                                ControlToValidate="drpProvince" Display="Dynamic" ErrorMessage="*"
                                                ForeColor="Red" ValidationGroup="vgNewInfo"></asp:RequiredFieldValidator>
                                            <asp:Label runat="server" ID="lblOProvince" Text=""></asp:Label>
                                            <asp:DropDownList ID="drpProvince" AutoPostBack="true" OnSelectedIndexChanged="drpProvince_SelectedIndexChanged"
                                                CssClass="form-control" runat="server">
                                                <asp:ListItem Selected="True" Value=""></asp:ListItem>
                                            </asp:DropDownList>
                                        </div>
                                        <div id="divCity" runat="server" class="form-group col-md-7">
                                            <%=Resources.Resource.City %>
                                            <asp:Label ID="Label2" runat="server" Text=""></asp:Label>
                                            <asp:DropDownList ID="drpCity" CssClass="form-control" runat="server">
                                            </asp:DropDownList>
                                        </div>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                                <div id="divAdress" runat="server" class="form-group col-md-7">
                                    <asp:RequiredFieldValidator ID="rfvAddress" runat="server"
                                        ControlToValidate="txtAddress" Display="Dynamic" ErrorMessage="*"
                                        ForeColor="Red" ValidationGroup="vgNewInfo"></asp:RequiredFieldValidator>
                                    <asp:Label runat="server" ID="lblOAddress" Text=""></asp:Label>
                                    <asp:TextBox ID="txtAddress" runat="server" TextMode="MultiLine" Rows="3" CssClass="form-control"></asp:TextBox>
                                </div>
                                <div class="form-group col-md-7" id="divPostalcode" runat="server">
                                    <asp:RequiredFieldValidator ID="rfvPostalCode" runat="server"
                                        ControlToValidate="txtpostalcode" Display="Dynamic" ErrorMessage="*"
                                        ForeColor="Red" ValidationGroup="vgNewInfo"></asp:RequiredFieldValidator>
                                    <asp:Label runat="server" ID="lblOPostalcode" Text=""></asp:Label>
                                    <asp:TextBox ID="txtpostalcode" runat="server" MaxLength="10" CssClass="form-control"></asp:TextBox>
                                    <asp:RegularExpressionValidator ValidationGroup="vgNewInfo" ID="RgPostalcode" runat="server"
                                        ControlToValidate="txtpostalcode" Display="Dynamic" ForeColor="Red"
                                        ErrorMessage="کد پستی وارد شده صحیح نیست" ValidationExpression="^\d{10}"> </asp:RegularExpressionValidator>
                                </div>
                                <div id="divPhonenumber" runat="server" class="form-group col-md-7">
                                    <asp:RequiredFieldValidator ID="rfvPhoneNum" runat="server"
                                        ControlToValidate="txtTell" Display="Dynamic" ErrorMessage="*"
                                        ForeColor="Red" ValidationGroup="vgNewInfo"></asp:RequiredFieldValidator>
                                    <asp:TextBox ID="txtTell" runat="server" CssClass="form-control"></asp:TextBox>
                                    <asp:Label runat="server" ID="lblOPhonenumber" Text=""></asp:Label>
                                    <asp:RegularExpressionValidator ValidationGroup="vgNewInfo" ID="RegularExpressionValidator1" runat="server"
                                        ControlToValidate="txtTell" Display="Dynamic" ForeColor="Red"
                                        ErrorMessage="لطفا عدد وارد نمایید" ValidationExpression="^\d+$"> </asp:RegularExpressionValidator>
                                </div>
                                <div class="form-group col-md-7" id="divMobile" runat="server">
                                    <asp:RequiredFieldValidator ID="rfvMobile" runat="server"
                                        ControlToValidate="txtMobile" Display="Dynamic" ErrorMessage="*"
                                        ForeColor="Red" ValidationGroup="vgNewInfo"></asp:RequiredFieldValidator>
                                    <asp:Label runat="server" ID="lblOMobilePhone" Text=""></asp:Label>
                                    <asp:TextBox ID="txtMobile" runat="server" CssClass="form-control" MaxLength="11"></asp:TextBox>
                                    <asp:RegularExpressionValidator ValidationGroup="vgNewInfo" ID="RgMobile" runat="server" ControlToValidate="txtMobile" Display="Dynamic" ForeColor="Red"
                                        ErrorMessage="تلفن همراه وارد شده صحیح نیست" ValidationExpression="^09[0-9]{9}$"> </asp:RegularExpressionValidator>
                                </div>
                                <div class="form-group col-md-12">
                                    <asp:Button ID="btnNewCDetail" runat="server" class="btn btn-success" Text="ثبت" ValidationGroup="vgNewInfo" OnClick="btnNewCDetail_Click"></asp:Button>
                                    <asp:Button ID="btnClose" runat="server" data-dismiss="modal" class="btn btn-danger" Text="بستن فرم"></asp:Button>

                                    <%-- <input onclick="FillNewInfo();" id="btnNewCDetail" type="button" value="ثبت" validationgroup="vgNewInfo" />--%>
                                </div>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </div>
                    <div class="modal-footer">
                    </div>
                </div>
                <!-- /.modal-content -->
            </div>
            <!-- /.modal-dialog -->
        </div>
        <!-- /.modal -->
    </div>
    <script src='<%=ResolveUrl("~/Themes/Public/shop/js/Custom.js")%>' type="text/javascript"></script>

    <script type="text/javascript">
        function GetUrl() {
            window.location = "Prefactor.aspx?TId=" + $("#<%= hfTransferId.ClientID %>").val();
        }
        function CheckDiscountCode() {
            var discountCode = $("#<%= txtDiscount.ClientID %>").val();
            $.ajax({
                type: "POST",
                url: "WebMethods.aspx/CheckDiscount",
                data: '{"discount":"' + discountCode + '"}',
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                async: true,
                cache: false,
                success: function (data) {
                    if (data.d != "-1") {
                        var arrInfo = data.d.split(";");
                        if (arrInfo[0] == "0")
                            alert(arrInfo[1]);
                        else {
                        }
                    }
                    else
                        alert("عملیات با خطا مواجه شد، لطفا مجددا تلاش فرمایید.");
                },
                fail: function (data) {
                    alert("عملیات با خطا مواجه شد، لطفا مجددا تلاش فرمایید.");
                }
            });
        }

        function ShowError(Msg) {
            $('#alarmmsg').html(Msg);
            $('#alarmmsg').fadeIn().delay(5000).fadeOut();
        }

        function SetPrice(e) {
            var cnt = e.value;

            var unitPrice = e.parentElement.previousElementSibling.childNodes[1].innerText.replace(/,/g, '');
            var price = unitPrice * cnt;
            e.parentElement.nextElementSibling.childNodes[1].innerText = SplitMoney(price);

            var OrderPrice = e.getAttribute("orderPrice");
            var minCnt = e.getAttribute("minvalue");
            var maxCnt = e.getAttribute("maxvalue");
            var Price = e.getAttribute("Price");
            var OPrice = e.getAttribute("OPrice");
            var OrderIsActive = (e.getAttribute("OrderIsActive")).toLowerCase() == "true" ? true : false;

            if (parseInt(cnt) > parseInt(maxCnt)) {
                if (OrderIsActive) {
                    //تغییر orderType و دکمه خرید به سفارش
                    e.setAttribute("OrderType", '2');
                    e.previousElementSibling.value = '2';
                    OrderPrice = OPrice;
                    if (parseInt(cnt) < parseInt(minCnt)) {
                        cnt = minCnt;
                        e.value = minCnt;
                    }
                    e.parentElement.nextElementSibling.nextElementSibling.nextElementSibling.childNodes[0].data = "سفارش";
                }
                else {
                    cnt = maxCnt;
                    e.value = maxCnt;
                }
            }
            else {
                OrderPrice = Price;
                if (e.previousElementSibling.value == '2') {
                    e.previousElementSibling.value = '1';
                    e.parentElement.nextElementSibling.nextElementSibling.nextElementSibling.childNodes[0].data = "خرید";
                }
            }
            e.parentElement.nextElementSibling.nextElementSibling.childNodes[1].innerText = SplitMoney(cnt * OrderPrice);


            var AllPrice = 0;
            $("#<%=GridViewBasket.ClientID %> span[id*=LabelPriceRed]").each(function () {
                AllPrice += parseInt(this.innerText.replace(/,/g, ''));
            });
            $(".asdfasdf")[0].innerText = SplitMoney(AllPrice) + ' ريال';
            //document.getElementById("<=GridViewBasket.FooterRow.FindControl("LblAllPriceRed") %>")[0].innerText = SplitMoney(AllPrice) + ' ريال';
            //$('#<=GridViewBasket.FooterRow.FindControl("LblAllPriceRed").ClientID %>')[0].innerText = SplitMoney(AllPrice) + ' ريال';

            var PayPrice = 0;
            $("#<%=GridViewBasket.ClientID %> span[id*=LabelPricePay]").each(function () {
                PayPrice += parseInt(this.innerText.replace(/,/g, ''));
            });

            $(".footerprice")[0].innerText = SplitMoney(PayPrice) + ' ريال';
        }

        $(document).ready(function () {
        });

        function KeyDown00(p, e) {

            SetPrice(e);
            var t = p,
                a = p;
            if (a >= 1776 && a <= 1785) {
                i = a - 1728;
                t = String.fromCharCode(i)
            } else if (a >= 1632 && a <= 1641) {
                var i = a - 1584;
                t = String.fromCharCode(i);
            }

            return t.replace(/[^0-9\.]/g, "")
        }

        function SplitMoney(Price) {
            var Value = "";
            var Money = Price.toString();
            while (Money.length > 3) {
                Value = Money.substring(Money.length - 3, Money.length) + Value;
                Value = ',' + Value;

                Money = Money.substring(0, Money.length - 3);
            }
            if (Money.length != 0)
                Value = Money + Value;
            return Value;
        }

        function change_send(e, c, MV) {
            var v = $('#' + e).parent().find(".txtQuantity").val();
            if (isNaN(v))
                return false;
            var val = parseInt(v) + (c == 1 ? 1 : (v > 1 ? -1 : 0));
            if (MV > 0 && val < MV)
                val = MV;
            if ((c == 0) && (MV == -1))
                val = v;

            $('#' + e).parent().find(".txtQuantity").val(val);

            SetPrice(document.getElementById($('#' + e).parent().find(".txtQuantity").attr('id')));

            return false;
        }
    </script>
    <%--  <script>
        function rb0101() {           
            $("#ProgressBar").css('display', 'block');
            $("#Progress").css({ 'height': $("#divImpactBuy").height() + 'px', 'width': $("#divImpactBuy").width() + 'px' });
            //, 'top': $("#divImpactBuy").offset().top(), 'left': $("#left").offset().left()        
            // $("#Progress").css({ top: $("#divImpactBuy").offset().top, left: $("#divImpactBuy").offset().left, position: 'absolute' });
            $("#Progress").css({ top: 0, left: 0, position: 'absolute' });
            $("#Progress").show();
            var st = "";
            $("#divImpactBuy").find("table").each(function () {
                st = st + "<i><Id>" + $(this).find('input:checked').val() + "</Id></i>";
            });
            $("#divImpactBuy").find("select").each(function () {
                st = st + "<i><Id>" + $(this).find('option:selected').val() + "</Id></i>";
            });
            $.ajax({
                type: "POST",
                url: "/WebService/WebService.asmx/GetP",
                data: '{"Id":"' + "<r>" + st + "</r>" + '","Count":"' + $("#txtCountProduct").val() + '","ProductId":"' + Idquery + '"}',
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                async: true,
                cache: false,
                success: function (data) {
                    $("#lblprice").html(price(String(data.d[0].Price)));
                    //alert(data.d[0].ButtonAdd);
                    $("#OnlineShop_btnAdd").prop('value', data.d[0].ButtonAdd);
                    if (data.d[0].PriceOff != "" && data.d[0].Price != "") {
                        // alert(price(String(data.d[0].Price - data.d[0].PriceOff)));
                        $("#lblOff").html(data.d[0].Price - data.d[0].PriceOff);

                        $("#divoff").show();

                        $("#OnlineShop_btnAdd").prop('disabled', false);

                    }
                    var myBool = Boolean(data.d[0].Check);
                    //alert(Boolean(data.d[0].OrderIsActive));
                    //alert(myBool);
                    if (myBool == false) {
                        if (Boolean(data.d[0].OrderIsActive) == false) {
                            $("#OnlineShop_btnAdd").prop('disabled', true);

                            $(".dvOrder").css('display', 'none');

                            // if (Boolean(data.d[0].ComingSoon) == false)
                            // $(".DivAlarm").css('display', 'none');
                            $("#hfOrderType").attr('value', '1');
                        }


                        else {
                            $(".dvOrder").css('display', 'block');
                            // $(".DivAlarm").css('display', 'block');

                            $(".lblPriceOrder").html(data.d[0].lblPriceOrder);

                            //$(".lblPriceOrder").prop('value', 'حداقل مبلغ قابل پرداخت جهت سفارش ' + data.d[0].PriceOrder + 'است و سفارش شما تا ' + data.d[0].prepareTime + ' روز دیگر آماده تحویل است.');

                            $("#hfOrderType").attr('value', '2');

                            if (Boolean(data.d[0].IsMinOrder) == false) {
                                $(".lblMinOrdermsg").css('display', 'block');
                                $(".lblMinOrdermsg").css('color', 'green');
                                $(".lblMinOrdermsg").html(data.d[0].lblMinOrdermsg);
                            }
                            else { $(".lblMinOrdermsg").css('display', 'none'); }

                            // alert($("#OnlineShop_btnAdd").prop('disabled'));
                            // __doPostBack('OnlineShop_btnAdd', '');
                        }
                    }
                    else {
                        $(".dvOrder").css('display', 'none');
                        // $(".DivAlarm").css('display', 'none');
                        $("#hfOrderType").attr('value', '1');
                    }

                    $("#Progress").hide();
                }
            });

            //$.ajax({
            //    type: "POST",
            //    url: "/WebService/WebService.asmx/GetP",
            //    data: '{"Id":"' + "<r>" + st + "</r>" + '","Count":"' + $("#txtQuantity").val() + '","ProductId":"' + Idquery + '"}',
            //    contentType: "application/json; charset=utf-8",
            //    dataType: "json",
            //    async: true,
            //    cache: false,
            //    success: function (data) {
            //        $("#lblprice").html(price(String(data.d[0].Price)));
            //       // alert(data.d[0].ButtonAdd);
            //        $("#OnlineShop_btnAdd").prop('value', data.d[0].ButtonAdd);
            //        if (data.d[0].PriceOff != "" && data.d[0].Price != "") {
            //           // alert(price(String(data.d[0].Price - data.d[0].PriceOff)));
            //            $("#lblOff").html(data.d[0].Price - data.d[0].PriceOff);

            //            $("#divoff").show();

            //            $("#OnlineShop_btnAdd").prop('disabled', false);

            //        }
            //        var myBool = Boolean(data.d[0].Check);
            //        //alert(Boolean(data.d[0].OrderIsActive));
            //        //alert(myBool);
            //        if (myBool == false) {
            //            if (Boolean(data.d[0].OrderIsActive) == false) {
            //                $("#OnlineShop_btnAdd").prop('disabled', true);

            //                $(".dvOrder").css('display', 'none');

            //               // if (Boolean(data.d[0].ComingSoon) == false)
            //                   // $(".DivAlarm").css('display', 'none');
            //                $("#hfOrderType").attr('value','1');
            //            }


            //            else {
            //                $(".dvOrder").css('display', 'block');
            //               // $(".DivAlarm").css('display', 'block');

            //                $(".lblPriceOrder").html(data.d[0].lblPriceOrder);

            //                //$(".lblPriceOrder").prop('value', 'حداقل مبلغ قابل پرداخت جهت سفارش ' + data.d[0].PriceOrder + 'است و سفارش شما تا ' + data.d[0].prepareTime + ' روز دیگر آماده تحویل است.');

            //                $("#hfOrderType").attr('value', '2');

            //                if (Boolean(data.d[0].IsMinOrder) == false) {
            //                    $(".lblMinOrdermsg").css('display', 'block');
            //                    $(".lblMinOrdermsg").css('color', 'green');
            //                    $(".lblMinOrdermsg").html(data.d[0].lblMinOrdermsg);
            //                }
            //                else { $(".lblMinOrdermsg").css('display', 'none'); }

            //                // alert($("#OnlineShop_btnAdd").prop('disabled'));
            //                // __doPostBack('OnlineShop_btnAdd', '');
            //            }
            //        }
            //        else {
            //            $(".dvOrder").css('display', 'none');
            //           // $(".DivAlarm").css('display', 'none');
            //            $("#hfOrderType").attr('value','1');
            //        }

            //        $("#Progress").hide();
            //    }
            //});

            $("#ProgressBar").css('display', 'none');

            //alert($('#' + Id).find('input:checked').val());

        }
    </script>--%>
</asp:Content>
