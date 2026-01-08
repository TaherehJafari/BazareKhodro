<%@ Page Language="C#" AutoEventWireup="true" CodeFile="OnlinePayment.aspx.cs" Inherits="OnlinePayment" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">

    <script src='<%= ResolveUrl("~/Themes/Public/shop/js/Custom.js")%>' type="text/javascript"></script>
    <%--  <link href='<%= ResolveUrl("~/Themes/Public/shop/css/Detail.css")%>' rel="stylesheet" />--%>
    <%-- <link href='<%=ResolveUrl("Themes/Public/Paging/css/CSS.css") %>' rel="stylesheet" />--%>
    <%-- <link href='<%= ResolveUrl("~/Themes/Public/shop/css/grd.css")%>' rel="stylesheet" />--%>
    <link href='<%= ResolveUrl("~/Themes/Admin/Module/jquery-ui-1.9.1.custom.css")%>' rel="stylesheet" />
    <script src='<%=ResolveUrl("~/Themes/Admin/Js/jquery.js")%>' type="text/javascript"></script>
    <script src='<%=ResolveUrl("~/Themes/Admin/Module/jquery-ui-1.8.24.custom.min.js")%>' type="text/javascript"></script>
    <script src='<%=ResolveUrl("~/Themes/Admin/Js/Grid.js")%>' type="text/javascript"></script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder2" runat="Server">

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
    </script>
    <style>
        .payment-block {
            min-height: 500px;
            margin-top: 20px;
            margin-bottom: 20px;
            background: #f7f7f7;
            padding: 15px;
            border: 1px solid #e2e2e2;
            border-radius: 8px;
        }

        .title-OnlinePayment {
            background: url(/Themes/Public/img/تیتر5.png);
            background-repeat: no-repeat;
            background-size: 100% 100%;
            height: 40px;
            text-align: center;
            margin: 0px 0 4px 0;
            padding-top: 6px;
            color: #3e3e3e;
            text-shadow: 3px 3px 2px #c0c0c0;
        }
    </style>
    <%--<asp:ScriptManager ID="ScriptManager1" runat="server">
    </asp:ScriptManager>--%>
    <div class="OnlinePayment-pg container fullPage">
        <div class="col-md-12 payment-block">
            <div id="register">
                <div class="col-md-12 noPad">
                    <h3 class="title-OnlinePayment titr-pg">پرداخت آنلاین</h3>
                </div>
                <div class="col-md-6 col-md-offset-3">
                    <div class="form-group">
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator4" runat="server"
                            ControlToValidate="txtName" Display="Dynamic" ErrorMessage="*"
                            ForeColor="Red" ValidationGroup="Save1"></asp:RequiredFieldValidator>
                        <label>نام:</label>
                        <asp:TextBox ID="txtName" runat="server" CssClass="form-control"></asp:TextBox>
                    </div>
                    <div class="form-group">
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator5" runat="server"
                            ControlToValidate="txtFamily" Display="Dynamic" ErrorMessage="*"
                            ForeColor="Red" ValidationGroup="Save1"></asp:RequiredFieldValidator>
                        <label>نام خانوادگی:</label>
                        <asp:TextBox ID="txtFamily" runat="server" CssClass="form-control"></asp:TextBox>
                    </div>
                    <div class="form-group">
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server"
                            ControlToValidate="txtNationalcode" Display="Dynamic" ErrorMessage="*"
                            Font-Names="Tahoma" ForeColor="Red" ValidationGroup="Save1"></asp:RequiredFieldValidator>
                        <label>کد ملی:</label>
                        <asp:TextBox ID="txtNationalcode" runat="server" onkeypress="return isNumber(event)" CssClass="form-control"></asp:TextBox>


                    </div>
                    <div class="form-group">
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator9" runat="server"
                            ControlToValidate="txtMobile" Display="Dynamic" ErrorMessage="*"
                            Font-Names="Tahoma" ForeColor="Red" ValidationGroup="Save1"></asp:RequiredFieldValidator>
                        <label>موبایل:</label>
                        <asp:TextBox ID="txtMobile" runat="server" CssClass="form-control"></asp:TextBox>
                    </div>
                    <div class="form-group" id="Div1" runat="server">
                        <label>پرداخت بابت:</label>
                        <asp:TextBox ID="txtWhyDescription" runat="server" CssClass="form-control" TextMode="MultiLine"></asp:TextBox>
                    </div>

                    <asp:UpdatePanel ID="UpdatePanel1" UpdateMode="Conditional" runat="server">
                        <ContentTemplate>
                            <asp:RadioButtonList ID="rblPayment" runat="server" AutoPostBack="True"
                                DataTextField="Name" DataValueField="Value" RepeatDirection="Horizontal" RepeatLayout="Table" Width="100%"
                                OnSelectedIndexChanged="rblPayment_SelectedIndexChanged" CssClass="selectway">
                            </asp:RadioButtonList>
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator6" runat="server" ErrorMessage="*" ForeColor="Red" ControlToValidate="rblPayment"
                                SetFocusOnError="True" InitialValue=""> </asp:RequiredFieldValidator>
                            <div class="alrigt">
                                <asp:Label ID="lblDescPayment" runat="server" Text=""></asp:Label>
                            </div>
                            <div class="DivFieldsContainerSection alrigt form-group">
                                <div id="Div4" class="alrigt firstselect">
                                    <asp:DropDownList ID="drpPayment" runat="server" DataTextField="Text"
                                        DataValueField="Id" Font-Size="13px" CssClass="form-control" Visible="false">
                                    </asp:DropDownList>
                                </div>
                            </div>
                            <asp:PlaceHolder ID="plcPayment" Visible="false" runat="server">
                                <div class="alrigt form-group">
                                    <asp:Label ID="lblTextNumber" runat="server" Text="" CssClass="Label"></asp:Label>
                                    <asp:TextBox ID="txtNumber" runat="server" CssClass="form-control"></asp:TextBox>
                                </div>
                                <div class="alrigt form-group">
                                    <asp:Label ID="lblDate" runat="server" Text="" CssClass="Label"></asp:Label>
                                    <asp:TextBox ID="txtDate" runat="server" CssClass="form-control"></asp:TextBox>
                                </div>

                            </asp:PlaceHolder>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                    <div class="form-group">
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server"
                            ControlToValidate="txtPrice" Display="Dynamic" ErrorMessage="*"
                            ForeColor="Red" ValidationGroup="Save1"></asp:RequiredFieldValidator>
                        <label>مبلغ : </label>
                        (<asp:Label ID="lblPriceType" runat="server"></asp:Label>)
                        <asp:TextBox ID="txtPrice" onkeypress="return isNumber(event)" onkeyup="javascript:this.value=itpro(this.value);" runat="server" CssClass="form-control"></asp:TextBox>
                    </div>
                    <div class="form-group text-center">
                        <asp:Button ID="btnSubmit" runat="server" Text="تایید"
                            ValidationGroup="Save1" CssClass="but1 btn btn-success" OnClick="btnSubmit_Click" />
                        <asp:Label ID="aa" runat="server"></asp:Label>
                        <asp:Label ID="lblError" runat="server" Visible="false"></asp:Label>
                    </div>
                </div>
            </div>
        </div>
    </div>
    <script type="text/javascript">
        function isNumber(evt) {
            evt = (evt) ? evt : window.event;
            var charCode = (evt.which) ? evt.which : evt.keyCode;
            if (charCode > 31 && (charCode < 48 || charCode > 57)) {
                return false;
            }

            return true;
        }

        function itpro(Number) {
            Number += '';
            Number = Number.replace(',', ''); Number = Number.replace(',', ''); Number = Number.replace(',', '');
            Number = Number.replace(',', ''); Number = Number.replace(',', ''); Number = Number.replace(',', '');
            x = Number.split('.');
            y = x[0];
            z = x.length > 1 ? '.' + x[1] : '';
            var rgx = /(\d+)(\d{3})/;
            while (rgx.test(y))
                y = y.replace(rgx, '$1' + ',' + '$2');
            return y + z;
        }

    </script>
</asp:Content>
