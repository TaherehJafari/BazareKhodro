<%@ Page Title="" Language="C#" AutoEventWireup="true" CodeFile="Payment.aspx.cs" Inherits="Paymentpage" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <link href='<%= ResolveUrl("~/Themes/Public/Paging/payment.css")%>' rel="stylesheet" />

    <script type="text/javascript">

        function price(p) {

            var re = new RegExp("[^\\d]", "g");
            p = p.replace(re, "");
            if (p == '')
                p2 = ''
            else {
                p = parseInt(p);
                p = '' + p
                var p2 = ''
                p = p.substr(0, 14)
                var j = 0
                for (var i = p.length - 1; i >= 0; i--) {
                    j++
                    p2 = p.charAt(i) + p2 
                    if (j == 3 && i != 0) {
                        p2 = ',' + p2
                        j = 0
                    }
                }
            }
            return p2
        }

    </script>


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
</asp:Content>

<asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div class="Payment-pg mtb-20 container fullPage">
        <div class="paymentpage col-md-12 col-sm-12 col-xs-12 noPad">
            <%--<asp:ScriptManager runat="server" ID="ScriptManager"></asp:ScriptManager>--%>
            <asp:RadioButtonList ID="rblPayment" runat="server" AutoPostBack="True"
                DataTextField="Name" DataValueField="Value" RepeatDirection="Horizontal" RepeatLayout="Table" CssClass="paymentdt"
                OnSelectedIndexChanged="rblPayment_SelectedIndexChanged">
            </asp:RadioButtonList>
            <div class="paymentinner col-md-12 col-sm-12 col-xs-12 noPad">
                <asp:UpdatePanel ID="UpdatePanel1" UpdateMode="Conditional" runat="server">
                    <Triggers>
                        <asp:AsyncPostBackTrigger ControlID="rblPayment" EventName="SelectedIndexChanged" />
                    </Triggers>
                    <ContentTemplate>
                        <asp:UpdateProgress ID="updateProgress" runat="server">
                            <ProgressTemplate>
                                <div class="divWaiting2" id="divWaiting">
                                    <div class="loadmtn">
                                        <asp:Image ID="imgWait" Width="65px" Height="65px" runat="server"
                                            ImageAlign="Middle" ImageUrl="~/Themes/Public/Paging/images/ajax-loader.gif" />
                                    </div>
                                </div>
                            </ProgressTemplate>
                        </asp:UpdateProgress>
                        <asp:Label ID="lblError" runat="server" Text="" ForeColor="Red"></asp:Label>
                        <div class="alrigt peyerror col-md-12 col-sm-12 col-xs-12 noPad">
                            <asp:Label ID="lblDescPayment" runat="server" Text="" CssClass="Label"></asp:Label>
                        </div>
                        <div class="DivFieldsContainerSection alrigt">
                            <div id="Div4" class="alrigt firstselect">
                                <asp:DropDownList ID="drpPayment" runat="server" DataTextField="Text"
                                    DataValueField="Id" Font-Size="13px" Visible="false">
                                </asp:DropDownList>
                            </div>
                        </div>
                        <asp:PlaceHolder ID="plcPayment" Visible="false" runat="server">
                            <div class="alrigt">
                                <asp:Panel runat="server" ID="pnlnotOnline">
                                    <div class="alrigt">
                                        <asp:Label ID="lblTextNumber" runat="server" Text="" CssClass="Label"></asp:Label>
                                        <asp:TextBox ID="txtNumber" runat="server"></asp:TextBox>
                                    </div>
                                    <div class="alrigt">
                                        <asp:Label ID="lblDate" runat="server" Text="" CssClass="Label"></asp:Label>
                                        <asp:TextBox ID="txtDate" runat="server"></asp:TextBox>
                                    </div>
                                </asp:Panel>
                                <div class="Label">مبلغ:</div>
                                <asp:TextBox ID="txtPrice" onkeyup="this.value=price(this.value);" runat="server" CssClass="txtpay"></asp:TextBox>
                                <asp:Label ID="lblTypePrice" runat="server" CssClass="lblpricepay"></asp:Label>
                            </div>
                            <div class="btn-alrigt">
                                <asp:Button runat="server" ID="btnPaymnt" Text="ثبت" OnClick="btnPaymnt_Click" CssClass="btn btn-success" />
                            </div>
                        </asp:PlaceHolder>
                    </ContentTemplate>
                </asp:UpdatePanel>
            </div>
        </div>
    </div>
</asp:Content>

