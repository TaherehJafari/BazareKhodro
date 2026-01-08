<%@ Page Language="C#" AutoEventWireup="true" CodeFile="FormBuilderInfoDetail_Client.aspx.cs" Inherits="FormBuilderInfoDetail_Client" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <link href="/Themes/Public/bootstrap/css/bootstrap.rtl.min.css" rel="stylesheet" />
    <link href="/Themes/Admin/Styles/Grid.css" rel="stylesheet" />
    <script src="/Themes/Admin/Js/jquery.min.js"></script>
    <script src="/Themes/Admin/Js/jquery.blockUI.js"></script>
    <link href="/Themes/ModuleCss/Form.css" rel="stylesheet" />
    <link href="/Themes/Public/Paging/datepicker/Js/css/jquery-ui-1.8.14.css" rel="stylesheet" type="text/css" />
    <title></title>

    <script type="text/javascript">
        function SuccessSubmit() {
            // بستن dialog در صفحه اصلی
            if (window.top && window.top.$) {
                window.top.$("#Add").dialog('close');
            }

            // اجرای تابع RefreshPage در صفحه اصلی (پدر)
            if (window.top && typeof window.top.RefreshPage === "function") {
                window.top.RefreshPage();
            } else {
                alert("تابع RefreshPage در صفحه اصلی پیدا نشد");
            }
        }


        
        function showmsg(Msg) {
            alert(Msg);
        }
    </script>
    <style>
        .form-control {
            min-width: 200px;
            width: auto;
        }
        img {
  width: 50%;
}
        @font-face {
    font-family: iransans;
    src: url(/Themes/Public/Fonts/iranian-sans-fontface/IRANSansWeb.eot?#iefix) format('embedded-opentype'), url(/Themes/Public/Fonts/iranian-sans-fontface/IRANSansWeb.woff) format('woff'), url(/Themes/Public/Fonts/iranian-sans-fontface/IRANSansWeb.ttf) format('truetype')
}
        #lblTitleForm{
font-family: 'iransans';
    font-size: 15px;
	}
        @media (max-width: 768px) {
            .checkbox-inline-wrapper label, .radio-inline-wrapper label, .radio-inline-wrapper label, .radio-wrapper label {
                min-width: 10% !important;
            }
        }
        .formlbl {
         background-color: #83c1dc;
    padding: 10px;
    border-radius: 6px;
    color: white;
	padding: 14px;}
    </style>
</head>
<body>
    <form id="form1" runat="server">

        <asp:ScriptManager ID="ScriptManager1" runat="server" EnablePartialRendering="false">
            <CompositeScript>
                <Scripts>

                    <asp:ScriptReference Path="/Themes/Public/Paging/datepicker/Js/jquery.ui.core.js" />
                    <asp:ScriptReference Path="/Themes/Public/Paging/datepicker/Js/jquery.ui.datepicker-cc.js" />
                    <asp:ScriptReference Path="/Themes/Public/Paging/datepicker/Js/calendar.js" />
                    <asp:ScriptReference Path="/Themes/Public/Paging/datepicker/Js/jquery.ui.datepicker-cc-fa.js" />
                    <asp:ScriptReference Path="/Themes/Public/scripts-main/fb.js" />


                </Scripts>
            </CompositeScript>
        </asp:ScriptManager>
        <script type="text/javascript">

            function showmsg(msg) { alert(msg); }

        </script>

      

        <div runat="server" id="dvFormTimeInfo">
        </div>

        <div runat="server" id="dvFormInfo" class="main col-md-12">


            <asp:UpdatePanel ID="updatePanelList" runat="server" UpdateMode="Conditional">
                <ContentTemplate>
                    <asp:UpdateProgress ID="updateProgress" runat="server">
                        <ProgressTemplate>
                            <div class="divWaiting2" id="divWaiting">
                                <div class="loadmtn">
                                    <asp:Image ID="imgWait" Width="65px" Height="65px" runat="server" ImageAlign="Middle" ImageUrl="~/Themes/Admintheme/Image/ajax-loader.gif" />
                                </div>
                            </div>
                        </ProgressTemplate>
                    </asp:UpdateProgress>

                    <asp:HiddenField ID="hfFormId" runat="server" Visible="false" />
                    <asp:HiddenField ID="hfLabelPlace" runat="server" Visible="false" />
                    <asp:HiddenField ID="hfDescPlace" runat="server" Visible="false" />
                    <asp:HiddenField ID="hfHavCaptcha" runat="server" Visible="false" />

                    <div runat="server" id="dvForm" class="col-md-12 col-sm-12 col-xs-12 noPad">
                        <h3 class="formlbl">
                            <asp:Label runat="server" ID="LblFormTitle" CssClass="FormTitle"></asp:Label>
                        </h3>
                        <p runat="server" id="lblFormDesc" class="FormDesc"></p>
                        <div runat="server" id="dvFields" class="dvFields col-md-12 col-sm-12 col-xs-12 noPad">
                        </div>
                      <%--  <asp:Panel ID="Panel1" Direction="RightToLeft" runat="server" Width="100%" Style="clear: both" GroupingText="مراحل انجام کار">
                            <div>
                                انجام کار:<asp:DropDownList ID="drpTypeSend" runat="server"></asp:DropDownList>
                            </div>

                        </asp:Panel>--%>
                        <div class="formbtn col-md-12 col-sm-12 col-xs-12 noPad">
                            <asp:Button CssClass="btn btn-success center-block" runat="server" ID="Confirm" Text="<%$Resources:Resource, Save %>" OnClick="Confirm_Click" ValidationGroup="confirmFB" />
                            <%--<asp:ImageButton ID="btnRefresh" OnClick="btnRefresh_Click" ValidationGroup="confirmFB" Style="display: none" runat="server" />--%>
                        </div>
                    </div>

                    <asp:Panel ID="pnlPayment" Direction="RightToLeft" runat="server" Width="100%" Style="clear: both" GroupingText="روش پرداخت">
                        <div>**توجه**</div>
                        <div>کاربر گرامی شما تنها یکبار قادر به تائید  پرداخت های هر سفارش هستید.</div>
                        <div>در صورتیکه پرداختی را تائید نمائید دیگر قادر به تغییر وضعیت پرداختهای دیگر این سفارش نخواهید بود.</div>
                        <asp:GridView ID="grdOrderPayment" DataKeyNames="Id" runat="server" PagerStyle-CssClass="FooterGrid" AllowPaging="true" OnRowDataBound="grdOrderPayment_RowDataBound" OnRowCommand="grdOrderPayment_RowCommand"
                            PagerSettings-Visible="false" Width="100%" HeaderStyle-CssClass="HeadGrid" AutoGenerateColumns="False">
                            <Columns>
                                <asp:BoundField DataField="MethodPayment" HeaderText="روش پرداخت" />
                                <asp:BoundField DataField="DescriptionPayment" HeaderText="توضیحات" />

                                <asp:BoundField DataField="BankName" HeaderText="نام بانک" />
                                <asp:BoundField DataField="Date" HeaderText="تاریخ" />
                                <asp:BoundField DataField="Price" HeaderText="قیمت" />
                                <asp:TemplateField>
                                    <ItemTemplate>
                                        <asp:DropDownList ID="drpStatus" runat="server">
                                        </asp:DropDownList>
                                        <asp:TextBox ID="txtDescription" Text='<%# Eval("Description")%>' TextMode="MultiLine" Rows="2" runat="server"></asp:TextBox>
                                    </ItemTemplate>
                                    <ItemStyle></ItemStyle>
                                </asp:TemplateField>

                                <asp:TemplateField>
                                    <ItemTemplate>
                                        <asp:ImageButton ID="btnEdit" CommandName="EditRow" runat="server" ImageUrl="~/Themes/Admintheme/Image/Grid/submit.png"
                                            Width="46px" Height="19px" ToolTip="ثبت" CommandArgument='<%# Eval("Id")%>' />

                                    </ItemTemplate>
                                    <ItemStyle></ItemStyle>
                                </asp:TemplateField>
                            </Columns>
                            <EmptyDataTemplate>
                                تاکنون هیچ اطلاعاتی ثبت نشده است
                            </EmptyDataTemplate>
                            <HeaderStyle CssClass="HeadGrid" />
                            <PagerSettings Position="TopAndBottom" />
                        </asp:GridView>

                    </asp:Panel>
                </ContentTemplate>
                <Triggers>
                    <asp:PostBackTrigger ControlID="Confirm" />
                </Triggers>
            </asp:UpdatePanel>
            <div class="formbtn col-md-12 col-sm-12 col-xs-12 noPad">
                <asp:Label runat="server" ID="lblmsg" CssClass="FrmMsg" ForeColor="red"></asp:Label>
            </div>
        </div>




    </form>
</body>
</html>
