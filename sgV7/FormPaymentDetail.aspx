<%@ Page Language="C#" AutoEventWireup="true" CodeFile="FormPaymentDetail.aspx.cs" Inherits="FormPaymentDetail" %>

<head>
    <link href="Themes/Admin/Styles/Grid.css" rel="stylesheet" type="text/css" />
    <link href="../Themes/ModuleCss/Form.css" rel="stylesheet" />
    <link href="Themes/Public/bootstrap/css/bootstrap.rtl.min.css" rel="stylesheet" />
    <link href="Themes/Temp125/css/style.css" rel="stylesheet" />
    <style>
        body {
            background: #fff !important;
        }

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

        .label {
            color: #333;
            text-align: right;
        }

        .block td {
            display: block;
        }

        .FrmMsg {
            font-size: 18px;
        }

        .mb-25 {
            margin-bottom: 10px;
        }

        .rdBank tr td {
            padding: 0 10px;
        }

        .taeed .btn-success {
            background-color: #28b999;
            border-color: #50b8a1;
        }
		@font-face {
    font-family: iransans;
    src: url(/Themes/Public/Fonts/iranian-sans-fontface/IRANSansWeb.eot?#iefix) format('embedded-opentype'), url(/Themes/Public/Fonts/iranian-sans-fontface/IRANSansWeb.woff) format('woff'), url(/Themes/Public/Fonts/iranian-sans-fontface/IRANSansWeb.ttf) format('truetype')
}
.titleform{
font-family: 'iransans';
    font-size: 15px;
    text-align: center;
    background-color: antiquewhite;
    padding: 14px;
    border-radius: 5px;}
	.taeed .btn-success {
    background-color: #28b999;
    border-color: #50b8a1;
    font-family: 'iransans';
}
#lblTitleForm{
font-family: 'iransans';
    font-size: 15px;
	}
	.formlbl{
	    background-color: #83c1dc;
    padding: 10px;
    border-radius: 6px;
    color: white;
	padding: 14px;}
	.taeed .btn-success{width: 17%;}
	.rdBank tr td{padding-top:5px;}
    .alert-danger {
    color: #a94442;
    background-color: #f2dede;
    border-color: #ebccd1;
    font-family: 'iransans';
}
    </style>
</head>
<form runat="server">
    <%--<asp:ScriptManager ID="ScriptManager1" runat="server">
    </asp:ScriptManager>--%>
    <div class="alert alert-danger text-center col-md-12 col-sm-12 col-xs-12" runat="server" visible="false" id="ErrorBox">
        <asp:Label runat="server" ID="lblmsg" CssClass="FrmMsg"></asp:Label>
    </div>
    <asp:PlaceHolder ID="plcsave" runat="server">
        <div class="col-md-12 col-sm-12 col-xs-12">
            <h3 class="formlbl">
                <asp:Label ID="lblTitleForm" runat="server" Text="" ></asp:Label>
            </h3>
			<div class="titleform">کاربر گرامی ، سفارش شما قیمت گذاری شده است . لطفا نسبت به پرداخت آن اقدام نمایید .</div>
            <div class="col-md-12 col-sm-12 col-xs-12 mb-25 noPad">
                <img src="Themes/Public/img/tick-icon.png" style="display:none"/>
                <asp:Label ID="lblDescPayment" runat="server" Text=""></asp:Label>
            </div>
						  <div class="" style="height: 75px;
    margin: auto;
    background-color: #e0e0e0;
    width: 100%;
    margin-top: 10px;
    border-radius: 5px;">
			  <div class="col-md-6 col-sm-12 col-xs-12 mb-25 noPad" style="    padding-top: 5px;">
            <asp:RadioButtonList ID="rdbOrderFormPrice" runat="server" AutoPostBack="True" RepeatColumns="1"
                DataTextField="Description" DataValueField="Id" RepeatDirection="Horizontal" RepeatLayout="Table" CssClass="selectway mb-25" Style="background: #eee; border: 1px solid #ccc; padding: 10px; border-radius: 8px; border-collapse: inherit;">
            </asp:RadioButtonList>
</div>

            <asp:RadioButtonList CssClass="col-md-6 col-sm-12 col-xs-12 mb-25 rdBank noPad" style="display: block;text-align: center;border-radius: 5px;" ID="rdBank" runat="server" RepeatColumns="5" RepeatLayout="Table" RepeatDirection="Horizontal">
            </asp:RadioButtonList></div>

            <div class="form-group text-center taeed col-md-12 col-sm-12 col-xs-12" style="text-align: right;    margin-top: 22px;">
                <asp:Button ID="btnSubmit" runat="server" Text="پرداخت"
                    ValidationGroup="Save1" CssClass="but1 btn btn-success" OnClick="btnSubmit_Click" />


            </div>
        </div>
    </asp:PlaceHolder>
    <%--   <div class="OnlinePayment-pg container fullPage">
        <div class="col-md-12">
            <div id="register">
                <div class="col-md-6 col-md-offset-3 col-sm-8 col-sm-offset-2">--%>
    <%--  <asp:UpdatePanel ID="UpdatePanel1" UpdateMode="Conditional" runat="server">--%>
    <%--                 <ContentTemplate>
                            <div class="alert alert-info">
                                <asp:Label ID="txtDescriptionPayment" runat="server" Text=""></asp:Label>
                                  <asp:Label runat="server" ID="lblmsg" CssClass="FrmMsg" ForeColor="red"></asp:Label>
                            </div>

                                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator6" runat="server" ErrorMessage="*" ForeColor="Red" ControlToValidate="rblPayment"
                                SetFocusOnError="True" InitialValue=""> </asp:RequiredFieldValidator>
                            <asp:RadioButtonList ID="rblPayment" runat="server" AutoPostBack="True"
                                DataTextField="Name" DataValueField="Value" RepeatDirection="Horizontal" RepeatLayout="Table" Width="100%"
                                OnSelectedIndexChanged="rblPayment_SelectedIndexChanged" CssClass="selectway">
                            </asp:RadioButtonList>


                            <div class="alrigt col-md-12 thumbnail" style="padding: 15px ; background:#eee">
                                <asp:Label ID="lblDescPayment" runat="server" Text=""></asp:Label>
                            </div>

                            <div class="DivFieldsContainerSection alrigt form-group">
                                <div id="Div4" class="alrigt firstselect">
                                         <asp:RadioButtonList CssClass="col-md-4 col-md-offset-2 col-sm-12 col-xs-12  alert alert-success" style="display: block;" ID="rdBank" runat="server" DataTextField="Text" RepeatColumns="5" RepeatLayout="Table" RepeatDirection="Horizontal"
                        DataValueField="Id">
                    </asp:RadioButtonList>
                                   
                                </div>
                            </div>
                            <asp:PlaceHolder ID="plcPayment" Visible="false" runat="server">
                                <div class="alrigt form-group">
                                    <asp:Label ID="lblTextNumber" runat="server" Text="" CssClass="Label"></asp:Label>
                                    <asp:TextBox ID="txtNumber" runat="server" CssClass="form-control" Style="width: auto"></asp:TextBox>
                                </div>
                                <div class="alrigt form-group">
                                    <asp:Label ID="lblDate" runat="server" Text="" CssClass="Label"></asp:Label>
                                    <asp:TextBox ID="txtDate" runat="server" CssClass="form-control" Style="width: auto"></asp:TextBox>
                                </div>
                            </asp:PlaceHolder>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                    <div class="form-group alert alert-warning" runat="server" visible="false" id="Payment" >
           <%--             <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server"
                            ControlToValidate="txtPrice" Display="Dynamic" ErrorMessage="*"
                            ForeColor="Red" ValidationGroup="Save1"></asp:RequiredFieldValidator>--%>
    <%--      <label>مبلغ : </label>
                        (<asp:Label ID="lblPriceType" runat="server"></asp:Label>)
                        <asp:TextBox ID="txtPrice" onkeypress="return isNumber(event)" onkeyup="javascript:this.value=itpro(this.value);" runat="server" style="background: none;border: none;"></asp:TextBox>--%>


    <%--      </div>
            </div>
        </div>


        </asp:PlaceHolder>--%>
</form>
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