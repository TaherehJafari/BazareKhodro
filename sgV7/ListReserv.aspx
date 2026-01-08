<%@ Page Title="" Language="C#" AutoEventWireup="true" CodeFile="ListReserv.aspx.cs" Inherits="ListReserv" %>

<%@ Register Src="~/Module/Info.ascx" TagName="Info" TagPrefix="Info" %>
<%@ Register Src="~/UserControl/NewShoppingCart.ascx" TagPrefix="Info" TagName="NewShoppingCart" %>


<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <link href="../Themes/Concert/css/concert.css" rel="stylesheet" type="text/css" />
    <link href="../Themes/Admin/Module/jquery-ui-1.9.1.custom.css" rel="stylesheet"
        type="text/css" />

    <link href="../Themes/Admin/Styles/Grid.css" rel="stylesheet" type="text/css" />
    <style>
      </style>
    <script src='<%=ResolveUrl("Themes/Admin/Module/jquery-ui-1.8.24.custom.min.js")%>' type="text/javascript"></script>
    <script src='<%=ResolveUrl("Themes/Admin/Js/jquery.js")%>' type="text/javascript"></script>
    <script src='<%=ResolveUrl("Themes/Admin/Js/Grid.js")%>' type="text/javascript"></script>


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

        function postTejaratId(merchantId, tokenval) {
            var form = document.createElement("form");
            form.setAttribute("method", "POST");
            form.setAttribute("action", "https://ikc.shaparak.ir/tpayment/payment/Index");
            form.setAttribute("target", "_self");

            var hiddenField = document.createElement("input");
            // hiddenField.setAttribute("Id", "token");
            hiddenField.setAttribute("name", "token");
            hiddenField.setAttribute("value", tokenval);

            //              var hiddenFieldUrl = document.createElement("input");
            //              hiddenFieldUrl.setAttribute("name", "paymentId");
            //              hiddenFieldUrl.setAttribute("value", PaymentId);

            var hiddenFieldUrl = document.createElement("input");
            // hiddenFieldUrl.setAttribute("Id", "merchantId");
            hiddenFieldUrl.setAttribute("name", "merchantId");
            hiddenFieldUrl.setAttribute("value", merchantId);

            //var hiddenFieldUrl = document.createElement("input");
            //hiddenFieldUrl.setAttribute("name", "revertURL");
            //hiddenFieldUrl.setAttribute("value", revertVale);

            form.appendChild(hiddenField);
            form.appendChild(hiddenFieldUrl);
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

        function OpenShowChair(blockId, eId, edId, HallId, HallName) {


            $("#Add").css('display', 'block');
            $("#Add").empty();
            $("#Add").append('<iframe id="I1"  onload="resizeIframe(this)"   style="border: 1px dotted #000000; background-color: White;width:100%; name="I1" src=ShowChair.aspx?blockId=' + blockId + '&eId=' + eId + '&edId=' + edId + '&HallId=' + HallId + '&HallName=' + HallName + '></iframe>');

            $("#Add").dialog('open');
            //$("#Add").parent().css("top", "10px");
            return false;
        }

    </script>


</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder2" runat="Server">
   <%-- <asp:ScriptManager ID="ScriptManager" runat="server" ScriptMode="Release">--%>
        <%--<CompositeScript>
            <Scripts>

                <asp:ScriptReference Path="~/Themes/Admin/Module/jquery-1.8.2.min.js" />
                <asp:ScriptReference Path="~/Themes/Admin/Js/jquery.blockUI.js" />
                <asp:ScriptReference Path="~/Themes/Admin/Module/jquery-ui-1.8.24.custom.min.js" />
                <asp:ScriptReference Path="~/Themes/Admin/Module/jquery-pdfjs.min.js" />
                <asp:ScriptReference Path="~/Themes/Admin/Module/jQuery-pdfjs.js" />

            </Scripts>
        </CompositeScript>--%>
    <%--</asp:ScriptManager>--%>

       <asp:UpdatePanel ID="UpdatePanel" runat="server" UpdateMode="Always">
                    <Triggers>
                        <asp:AsyncPostBackTrigger ControlID="btnPayment" />
                        <asp:AsyncPostBackTrigger ControlID="btnsaveUserInfo" />
                    </Triggers>
                    <ContentTemplate>
    <div class="mainDiv container">

        <%-- <div id="Add" style="overflow: none; display: none;">
        </div>--%>


        <div class="col-md-12 noPad">
           <h3>  <asp:Label ID="lblEventName" runat="server" Text=""></asp:Label></h3>
            <div class="toparticle-title col-md-12 noPad">
                <h3 class="h3">راهنمای دریافت فایل بلیت</h3>
                <Info:Info ID="Info1" PublicId="32" runat="server" />
            </div>
            <div class="col-md-12 hr noPad" id="router">
                <div class="msi">
                    <span class="msis ">انتخاب کنسرت</span>
                    <span class="point">></span>

                    <span class="msis">انتخاب سانس</span>
                    <span class="point">></span>

                    <span class="msis">انتخاب صندلی</span>
                    <span class="point">></span>

                    <span class="msis activmsi">پرداخت هزینه</span>
                    <span class="point">></span>

                    <span class="msis">دریافت بلیت</span>
                </div>
            </div>
            <div class="col-md-12 noPad">
                <asp:HiddenField runat="server" ID="hfCurrentId" Visible="false" />
                <asp:HiddenField runat="server" ID="hfCaptchaValue" Visible="false" />
                <div class="col-md-12 noPad" style="margin-bottom: 40px;">
                   
                    
                    <Info:NewShoppingCart runat="server" ID="NewShoppingCart" />


                </div>
             
                        <asp:UpdateProgress ID="updateProgress" runat="server">
                            <ProgressTemplate>
                                <div>
                                    <div class="raDiv">
                                    </div>
                                    <div class="raTransp">
                                    </div>
                                </div>
                            </ProgressTemplate>
                        </asp:UpdateProgress>
                        <asp:MultiView ID="MultiView1" runat="server">
                            <asp:View ID="View1" runat="server">
                                <div runat="server" id="divRegister" class="contactm col-md-12 noPad">
                                    <div class="info">ورود مشخصات خریدار</div>

                                    <div class="register">
                                        <div class="registerRow">
                                            <div class="registertitle">جنسیت</div>
                                            <div class="registercontent">
                                                <asp:DropDownList CssClass="txt form-control" runat="server" ID="drpJender">
                                                    <asp:ListItem Text="انتخاب کنید" Value="-1"></asp:ListItem>
                                                    <asp:ListItem Text="زن" Value="1"></asp:ListItem>
                                                    <asp:ListItem Text="مرد" Value="2"></asp:ListItem>
                                                </asp:DropDownList>
                                                <asp:RequiredFieldValidator ValidationGroup="confirm" runat="server" ID="rqjender" ForeColor="Red" Display="Dynamic" ControlToValidate="drpJender" InitialValue="-1" ErrorMessage="*" Style="position: relative; bottom: 34px; right: -12px;"></asp:RequiredFieldValidator>
                                            </div>

                                        </div>
                                        <div class="registerRow">
                                            <div class="registertitle">نام</div>
                                            <div class="registercontent">
                                                <asp:TextBox CssClass="txt fa form-control" runat="server" ID="txtName" Text=""></asp:TextBox>
                                                <asp:RegularExpressionValidator ValidationGroup="confirm" runat="server" ID="RegularExpressionValidator1" ForeColor="Red" Display="Dynamic" ControlToValidate="txtName" ErrorMessage="فارسی تایپ شود" ValidationExpression="^\s*[ابپتثجچحخدذرزژئسشصضطظعغفق  کگلمنوهیآیيك,\s]+\s*$"></asp:RegularExpressionValidator>

                                                <asp:RequiredFieldValidator Style="position: relative; bottom: 34px; right: -12px;" ValidationGroup="confirm" runat="server" ID="rqnam" ForeColor="Red" Display="Dynamic" ControlToValidate="txtName" ErrorMessage="*"></asp:RequiredFieldValidator>
                                            </div>
                                        </div>
                                        <div class="registerRow">
                                            <div class="registertitle">نام خانوادگی</div>
                                            <div class="registercontent">
                                                <asp:TextBox runat="server" CssClass="txt fa form-control" ID="txtFamily" Text=""></asp:TextBox>
                                                <asp:RegularExpressionValidator ValidationGroup="confirm" runat="server" ID="RegularExpressionValidator2" ForeColor="Red" Display="Dynamic" ControlToValidate="txtFamily" ErrorMessage="فارسی تایپ شود" ValidationExpression="^\s*[ابپتثجچحخدذرزژئسشصضطظعغفق  کگلمنوهیآیيك,\s]+\s*$"></asp:RegularExpressionValidator>

                                                <asp:RequiredFieldValidator Style="position: relative; bottom: 34px; right: -12px;" ValidationGroup="confirm" runat="server" ID="rqFamily" ForeColor="Red" Display="Dynamic" ControlToValidate="txtFamily" ErrorMessage="*"></asp:RequiredFieldValidator>
                                            </div>
                                        </div>
                                        <div class="registerRow">
                                            <div class="registertitle">کد ملی</div>
                                            <div class="registercontent">
                                                <asp:TextBox runat="server" CssClass="txt form-control" ID="txtNationalCod" Text=""></asp:TextBox>
                                                <%-- <asp:RequiredFieldValidator ValidationGroup="confirm" runat="server" ID="rqNationalCod" ForeColor="Red" Display="Dynamic" ControlToValidate="txtNationalCod" ErrorMessage="*"></asp:RequiredFieldValidator>
                                                --%>
                                                <asp:RegularExpressionValidator ValidationGroup="confirm" ID="rqnationalc" runat="server" ControlToValidate="txtNationalCod"
                                                    ErrorMessage="کد ملی وارد شده صحیح نیست" ForeColor="Red" ValidationExpression="^\d{1,12}"> </asp:RegularExpressionValidator>
                                            </div>
                                        </div>
                                        <div class="registerRow">
                                            <div class="registertitle">تلفن همراه</div>
                                            <div class="registercontent">
                                                <asp:TextBox runat="server" CssClass="txt form-control" ID="txtMob" Text=""></asp:TextBox>
                                                <asp:RequiredFieldValidator Style="position: relative; bottom: 34px; right: -12px;" ValidationGroup="confirm" runat="server" ID="rqmob1" ForeColor="Red" Display="Dynamic" ControlToValidate="txtMob" ErrorMessage="*"></asp:RequiredFieldValidator>
                                                <asp:RegularExpressionValidator ValidationGroup="confirm" ID="rqmob2" runat="server" ControlToValidate="txtMob"
                                                    ErrorMessage="تلفن همراه وارد شده صحیح نیست" ForeColor="Red" ValidationExpression="^\d{1,12}"> </asp:RegularExpressionValidator>
                                            </div>
                                        </div>
                                        <div class="registerRow">
                                            <div class="registertitle">ایمیل</div>
                                            <div class="registercontent">
                                                <asp:TextBox runat="server" CssClass="txt form-control" ID="txtEmail" Text=""></asp:TextBox>
                                                <asp:RegularExpressionValidator ValidationGroup="confirm" runat="server" ID="rqEmail" ForeColor="Red" Display="Dynamic" ControlToValidate="txtEmail" ErrorMessage="فرمت ایمیل صحیح نیست" ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*"></asp:RegularExpressionValidator>
                                            </div>
                                        </div>
                                        <div id="dvCaptcha" runat="server">
                                            <span>کد امنیتی زیر را وارد نمائید:</span>
                                            <div class="movecap">
                                                <br />
                                                <div class="registerRow">
                                                    <asp:Image ID="ImgCaptcha" runat="server" />
                                                    <asp:ImageButton ID="btnReGenerate" runat="server" ImageUrl="~/Themes/Temp65/Images/Refresh.jpg" OnClick="btnReGenerate_Click" Style="width: 25px; height: 25px; margin: 0 10px; border-radius: 12px;" ToolTip="بارگذاری کد جدید" />
                                                    <asp:Label ID="lblStatus" runat="server" ForeColor="Red" Visible="false"></asp:Label>
                                                </div>
                                                <div class="registerRow">
                                                    <asp:TextBox ID="txtCaptchaText" runat="server" CssClass="txt form-control"></asp:TextBox>
                                                    <asp:RequiredFieldValidator Style="position: relative; bottom: 34px; right: -12px;" ID="RequiredFieldValidator1" runat="server" ControlToValidate="txtCaptchaText" Display="Dynamic" ErrorMessage="*" ForeColor="Red" ValidationGroup="confirm"></asp:RequiredFieldValidator>
                                                </div>
                                            </div>
                                            <br>
                                        </div>
                                        <div>
                                           <asp:Button ID="btnReturn" runat="server"     CssClass="btn btn-danger"   Text="بازگشت"  OnClick="btnReturn_Click1" />
                                             <asp:Button ID="btnsaveUserInfo" runat="server" CssClass="btn btn-success" OnClick="btnsaveUserInfo_Click" Text="ادامه" ValidationGroup="confirm" />
                                        </div>


                                    </div>
                                </div>
                            </asp:View>
                            <asp:View ID="View2" runat="server">
                                <div id="divPayment" runat="server">
                                    <Info:Info runat="server" ID="Info2" PublicId="20" />
                                    <div class="register">
                                        <div class="registerRow">
                                            <div class="registertitle">جنسیت</div>
                                            <div class="registercontent">
                                                <asp:Label runat="server" CssClass="txt" ID="lbljender"></asp:Label>
                                            </div>

                                        </div>
                                        <div class="registerRow">
                                            <div class="registertitle">نام:</div>
                                            <div class="registercontent">
                                                <asp:Label CssClass="txt" runat="server" ID="lblNam"></asp:Label>
                                            </div>
                                        </div>
                                        <div class="registerRow">
                                            <div class="registertitle">نام خانوادگی:</div>
                                            <div class="registercontent">
                                                <asp:Label runat="server" CssClass="txt" ID="lblFamily"></asp:Label>
                                            </div>
                                        </div>
                                        <div class="registerRow">
                                            <div class="registertitle">کد ملی:</div>
                                            <div class="registercontent">
                                                <asp:Label runat="server" CssClass="txt" ID="lblNationalCod"></asp:Label>
                                            </div>
                                        </div>
                                        <div class="registerRow">
                                            <div class="registertitle">تلفن همراه:</div>
                                            <div class="registercontent">
                                                <asp:Label runat="server" CssClass="txt" ID="lblmob"></asp:Label>
                                            </div>
                                        </div>
                                 
                                        <div class="registerRow">
                                            <div class="registertitle">ایمیل:</div>
                                            <div class="registercontent">
                                                <asp:Label runat="server" CssClass="txt" ID="lblEmail"></asp:Label>
                                            </div>
                                        </div>
                                        <div class="registerRow">
                                            <div class="registertitle">مبلغ کل:</div>
                                            <div class="registercontent">
                                                <asp:Label runat="server" CssClass="txt" ID="lblprice"></asp:Label>
                                                ریال   
                                            </div>
                                        </div>

                                        <div class="registerRow">
                                            <div class="registertitle">درگاه:</div>
                                            <div class="registercontent">
                                                <asp:DropDownList runat="server" CssClass="txt form-control" ID="drpPayment">
                                                </asp:DropDownList>
                                            </div>
                                        </div>

                                        <div>
                                            <asp:Button ID="btnBack" runat="server" Style="width: 150px;" CssClass="btn btn-primary" Text="بازگشت" OnClick="btnBack_Click" />
                                            <asp:Button ID="btnPayment" runat="server" Style="width: 150px;" CssClass="btn btn-success" Text="پرداخت هزینه" OnClick="btnPayment_Click" OnClientClick="this.disabled = true; this.value = 'پرداخت هزینه...';"
                                                UseSubmitBehavior="false" />
                                        </div>

                                    </div>
                                </div>
                            </asp:View>
                        </asp:MultiView>




                        </div>

            
            
                  
            </div>
        </div>
    </div>
                          </ContentTemplate>
                </asp:UpdatePanel>
</asp:Content>


