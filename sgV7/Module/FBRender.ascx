<%@ Control Language="C#" AutoEventWireup="true" CodeFile="FBRender.ascx.cs" Inherits="Module_FBRender" %>
<%@ Register Src="~/Module/CheckLoginUser.ascx" TagPrefix="uc1" TagName="CheckLoginUser" %>
<%@ Register Assembly="Heidarpour.WebControlUI" Namespace="Heidarpour.WebControlUI" TagPrefix="rhp" %>

<link href='<%= ResolveUrl("~/Themes/ModuleCss/Form.css")%>' rel="stylesheet" />
<link href="../Themes/Public/bootstrap/bootstrap-jalali-datepicker-master/bootstrap-datepicker.css" rel="stylesheet" />
<link href='<%= ResolveUrl("~/Themes/Admin/Module/jquery-ui-1.9.1.custom.min.css")%>' rel="stylesheet" />
<%--<script src='<%= ResolveUrl("~/Themes/Admin/Module/jquery-ui_1.9.1.js")%>'></script>--%>


<script type="text/javascript">
    function showmsg(msg) {
        alert(msg);
    } 
</script>
<style>
    .wid {
        width: 100% !important;
    }
</style>
<div runat="server" id="dvFormTimeInfo">
</div>
<asp:UpdatePanel ID="UpdatePanel2" runat="server" UpdateMode="Conditional">
    <Triggers>
        <asp:PostBackTrigger ControlID="Confirm" />
         <asp:PostBackTrigger ControlID="Button1" />
        <asp:AsyncPostBackTrigger ControlID="rdPrice" EventName="SelectedIndexChanged"  />
    </Triggers>
    <ContentTemplate>
        <div runat="server" id="dvFormInfo" class="main col-md-12 col-sm-12 col-xs-12">
            <%--<asp:Label runat="server" Text="qqqqqqqqqqqqq" ID="Label1" CssClass="FormTitle"></asp:Label>--%>
            <asp:HiddenField ID="hfShowOnlinePrice" runat="server" Visible="false" />
            <asp:HiddenField ID="hfFormId" runat="server" Visible="false" />
            <asp:HiddenField ID="hfLabelPlace" runat="server" Visible="false" />
            <asp:HiddenField ID="hfDescPlace" runat="server" Visible="false" />
            <asp:HiddenField ID="hfHavCaptcha" runat="server" Visible="false" />
            <div runat="server" id="dvForm" class="col-md-12 col-sm-12 col-xs-12 noPad">
                <h3>
                    <asp:Label runat="server" ID="LblFormTitle" CssClass="FormTitle"></asp:Label>
                </h3>
                <p runat="server" id="lblFormDesc" class="FormDesc"></p>
                <div runat="server" id="dvFields" class="dvFields col-md-12 col-sm-12 col-xs-12 noPad">
                </div>
                <asp:Panel ID="pnlPrice" Visible="false" runat="server" CssClass="col-md-12 col-sm-12 col-xs-12 wid">
                    <div class="formbtn col-md-12 col-sm-12 col-xs-12 ">
                        <p>
                            <asp:Literal ID="ltDescriptPayment" runat="server"></asp:Literal>
                        </p>
                    </div>
                    <div class="formbtn col-md-12 col-sm-12 col-xs-12 alert alert-info">
                        <asp:RadioButtonList ID="rdPrice" AutoPostBack="true"  runat="server">
                        </asp:RadioButtonList>
                    </div>
                    <asp:RadioButtonList CssClass="col-md-12 col-sm-12 col-xs-12  alert alert-success" Style="display: block;" ID="rdPayment" runat="server" DataTextField="Text" RepeatColumns="5" RepeatLayout="Table" RepeatDirection="Horizontal"
                        DataValueField="Id">
                    </asp:RadioButtonList>
                </asp:Panel>
                <div class="formbtn col-md-12 col-sm-12 col-xs-12 noPad">
                    <asp:Button CssClass="btn btn-success center-block" runat="server" ID="Confirm" Text="<%$Resources:Resource, Save %>" OnClick="Confirm_Click" />
                    <asp:Button CssClass="btn btn-success center-block" runat="server" ID="BtnBack" Text="بازگشت" OnClick="BtnBack_Click" Visible="false" />
                    
                </div>
            </div>
            <div class="formbtn col-md-12 col-sm-12 col-xs-12 noPad">
                <asp:PlaceHolder ID="plcLoginUser" Visible="false" runat="server">
                    <uc1:CheckLoginUser runat="server" ID="CheckLoginUser" />
                </asp:PlaceHolder>
                <asp:Label runat="server" ID="lblmsg" CssClass="FrmMsg" ForeColor="red"></asp:Label>
            </div>
        </div>
    </ContentTemplate>
</asp:UpdatePanel>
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
