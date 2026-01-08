<%@ Page Title="" Language="C#" AutoEventWireup="true" CodeFile="FormList.aspx.cs" Inherits="FormList" %>

<%@ Register Src="~/Admin/Pager.ascx" TagPrefix="custom" TagName="Pager" %>
<%@ Register Src="~/UserControl/FormBuilderQuestions.ascx" TagPrefix="custom" TagName="FormBuilderQuestions" %>
<%@ Register Src="~/Module/FBRender.ascx" TagPrefix="uc2" TagName="FBRender" %>
<%@ Register Src="~/Module/CheckLoginUser.ascx" TagPrefix="custom" TagName="CheckLoginUser" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <link href='<%= ResolveUrl("~/Themes/ModuleCss/Form.css")%>' rel="stylesheet" />
    <link href="../Themes/Public/bootstrap/bootstrap-jalali-datepicker-master/bootstrap-datepicker.css" rel="stylesheet" />
    <link href='<%= ResolveUrl("~/Themes/Admin/Module/jquery-ui-1.9.1.custom.min.css")%>' rel="stylesheet" />
    <script src="../Themes/Admintheme/Js/Grid.js" type="text/javascript"></script>
    <link href='<%= ResolveUrl("~/Themes/Public/Paging/ShoppingList.css")%>' rel="stylesheet" />
    <link href='<%= ResolveUrl("~/Themes/Admin/Module/jquery-ui-1.9.1.custom.css")%>' rel="stylesheet" />
    <%--<script src='<%=ResolveUrl("~/Themes/Admin/Js/jquery.js")%>' type="text/javascript"></script>--%>
    <%--<script src='<%=ResolveUrl("~/Themes/Admin/Module/jquery-ui-1.8.24.custom.min.js")%>' type="text/javascript"></script>--%>
    <script src='<%=ResolveUrl("~/Themes/Admin/Js/Grid.js")%>' type="text/javascript"></script>
    
    <style>
        row {
            margin-right: 0;
            margin-left: 0;
        }

        table {
            font-size: 15px;
        }

        .fa-2x {
            font-size: 1.5em;
            padding: 0 0px 0 6px;
            color: lightcoral;
        }

        row {
            margin-right: 0;
            margin-left: 0;
        }

        .pd-5 {
            padding: 5px 0;
        }

        .ui-dialog {
            width: 70% !important;
            right: 15%;
        }

        .detail-rp {
            background: #eee;
            padding: 15px;
            margin-bottom: 10px;
            border: 1px solid #e1e1e1;
        }

        .table-bordered > tbody > tr > td {
            border-bottom: 2px solid #0e4e9b;
        }

        @media(max-width:768px) {
            .ui-dialog {
                width: 100% !important;
                right: 0% !important;
            }
        }
    </style>

    <%--<link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/4.7.0/css/font-awesome.min.css">
    --%>
    <%--meta name="viewport" content="width=device-width, initial-scale=1">
<style>
    .buttonload {
        background-color: #4CAF50; /* Green background */
        border: none; /* Remove borders */
        color: white; /* White text */
        padding: 12px 24px; /* Some padding */
        font-size: 16px; /* Set a font-size */
    }

    /* Add a right margin to each icon */
    .fa {
        margin-left: -12px;
        margin-right: 8px;
    }
</style>--%>
   <script type="text/javascript">
       function RefreshPage() {
           // اگر می‌خواهی فقط گرید را refresh کنی با __doPostBack:
           __doPostBack('<%= btnRefresh.ClientID %>', 'OnClick');

           // یا اگر ساده می‌خواهی کل صفحه reload بشه:
           // location.reload();
       }
   </script>

    <script type="text/javascript">


        function onUpdating() {
            var updateProgressDiv = document.getElementById('upCustomer');
            var gridView = document.getElementById('grdForm');
            var gridViewBounds = Sys.UI.DomElement.getBounds(gridView);
            var updateProgressDivBounds = Sys.UI.DomElement.getBounds(updateProgressDiv);
            var x = gridViewBounds.x + Math.round(gridViewBounds.width / 2) - Math.round(updateProgressDivBounds.width / 2);
            var y = gridViewBounds.y + Math.round(gridViewBounds.height / 2) - Math.round(updateProgressDivBounds.height / 2);
            Sys.UI.DomElement.setLocation(updateProgressDiv, x, y);
        }
    </script>
    <style>
        .form-build {
            margin-top: 20px;
            margin-bottom: 20px;
            background: #f7f7f7;
            padding: 0px 15px 15px 15px;
            border: 1px solid #e2e2e2;
            border-radius: 8px;
        }
        .btnback {
  float: left;
  width: auto;
  min-width: 100px;
  margin-left: 10px;
  margin-bottom: 6px;
  margin-top: 6px;
}
    </style>
</asp:Content>

<asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceHolder2" runat="Server">
    <div id="Add" style="overflow: none; display: none">
    </div>
    <%--<asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>--%>
       <asp:ImageButton ID="btnRefresh" style="display:none;" CausesValidation="false"  ImageUrl="~/Themes/Admintheme/Image/Refresh.png"
                    data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="به روز رسانی" ToolTip="به روز رسانی"
                    runat="server" />
    <asp:UpdatePanel ID="UpdatePanel" runat="server" UpdateMode="Conditional">
        <Triggers>
            <asp:AsyncPostBackTrigger ControlID="grdForm" EventName="RowCommand" />
        </Triggers>
        <ContentTemplate>
            <asp:PlaceHolder ID="PlaceHolderMain" runat="server">
                <div class="ShoppingList-pg container fullPage">
                    <div class="col-md-12 col-sm-12 col-xs-12 noPad shopping-list">
                        <div class="col-md-12 col-sm-12 col-xs-12 btnback">
                            <asp:Button ID="btnback" CssClass="btn btn-primary" runat="server" Text="داشبورد" OnClick="btnback_Click" />
                        </div>
                        <asp:Panel ID="Panel1" runat="server">
                            <div class="search col-md-12 col-sm-12 col-xs-12 noPad">
                                <div class="searchinput">
                                    <span>کد پیگیری:</span>
                                    <asp:TextBox ID="txtTrackingCode" Style="width: 200px" runat="server" CssClass="searchinnput"></asp:TextBox>
                                </div>
                                <div class="searchinput">
                                    <span>وضعیت پرداخت:</span>
                                    <asp:DropDownList ID="drpStatus" runat="server"></asp:DropDownList>
                                </div>
                                <asp:PlaceHolder ID="PlcStatus" runat="server" Visible="false">
                                    <div class="searchinput">
                                        <span>مراحل انجام کار</span>
                                        <asp:DropDownList ID="drpTypeSend" runat="server"></asp:DropDownList>
                                    </div>
                                </asp:PlaceHolder>
                                <div class="serachbtn">
                                    <asp:Button ID="btnSubmit" CssClass="btn btn-success" runat="server" Text="جست و جو" OnClick="btnSubmit_Click" />
                                </div>
                            </div>
                            <%--<asp:UpdateProgress ID="UpdateProgress1" DynamicLayout="true" runat="server" AssociatedUpdatePanelID="UpdatePanel">
                                             <ProgressTemplate>
                                                 <div id="dvProgress" runat="server">
                                                    <asp:Image ID="Image2" runat="server"  ImageUrl="../Themes/Admin/Image/ajax-loader.gif" />
                                                 </div>
                                                  
                                                </ProgressTemplate>
                                             </asp:UpdateProgress>--%>
                            <asp:UpdateProgress ID="upCustomer" AssociatedUpdatePanelID="UpdatePanel" runat="server">
                                <ProgressTemplate>
                                    <div id="imgdivLoading" align="center" valign="middle" runat="server">
                                        <asp:Image ID="imgLoading" runat="server" ImageUrl="../Themes/Admin/Image/ajax-loader.gif" Width="34px" />لطفا منتظر بمانید...

                                    </div>

                                </ProgressTemplate>

                            </asp:UpdateProgress>
                            <div class="scroll-wrapper col-md-12 col-sm-12 col-xs-12 noPad">
                                <asp:GridView ID="grdForm" CssClass="GridStyle table table-bordered " runat="server" AllowPaging="True"
                                    PagerSettings-Visible="false" Width="100%" AutoGenerateColumns="False" OnRowDataBound="grdForm_RowDataBound"
                                    DataKeyNames="Id,FormType,FBId" CellPadding="4" GridLines="None" OnRowCommand="grdForm_RowCommand" OnPageIndexChanging="grdForm_PageIndexChanging">
                                    <AlternatingRowStyle />
                                    <Columns>
                                        <asp:TemplateField>
                                            <ItemTemplate>
                                                <div class="row1-1 col-md-12 col-sm-12 col-xs-12 noPad" style="font-size: 14px; font-weight: bold">
                                                    <div class="shoppid col-md-3 col-sm-6 col-xs-12 pd-5">
                                                        <span>فرم :</span>
                                                        <asp:Label ID="lnlDate" runat="server" Text='<%#Eval("Title") %>'></asp:Label>
                                                    </div>
                                                    <div class="shoppip col-md-3 col-sm-6 col-xs-12 pd-5">
                                                        <%=Resources.Resource.TrackingCode %>
                                                        <%#Eval("TrackingCod") %>
                                                    </div>
                                                    <div class="shoppid col-md-3 col-sm-6 col-xs-12 pd-5" runat="server" visible='<%#Eval("Form_TypeTitle").ToString()==""?false:true %>'>
                                                        مراحل پیگیری سفارش :
                                        <asp:Label ID="Label1" runat="server" Text='<%#Eval("Form_TypeTitle") %>'></asp:Label>
                                                    </div>
                                                    <div class="shoppip col-md-3 col-sm-6 col-xs-12 pd-5">
                                                        <%=Resources.Resource.CreateDate %>
                                                        <%#Eval("CreateDate") %>
                                                    </div>
                                                </div>
                                                <asp:Repeater runat="server" ID="rpfield">
                                                    <ItemTemplate>
                                                        <div class="row1-1 col-md-12 col-sm-12 col-xs-12 detail-rp">
                                                            <div class="pd-5 col-md-6"><i class="far fa-credit-card fa-2x" aria-hidden="true"></i>روش پرداخت: <%# Eval("MethodPayment")%></div>
                                                            <div class="pd-5 col-md-6"><i class="fas fa-university fa-2x" aria-hidden="true"></i>نام بانک: <%# Eval("BankName")%></div>
                                                            <div class="pd-5 col-md-6"><i class="far fa-calendar fa-2x" aria-hidden="true"></i>تاریخ: <%# Eval("Date")%></div>
                                                            <div class="pd-5 col-md-6"><i class="fas fa-dollar-sign fa-2x" aria-hidden="true"></i>قیمت :<%# Eval("Price")%><%# Eval("PriceType")%></div>
                                                            <div class="pd-5 col-md-6"><i class="fas fa-calendar-alt fa-2x" aria-hidden="true"></i>وضعیت پرداخت: <%# Eval("paystatus")%></div>
                                                            <div class="pd-5 col-md-6"><i class="far fa-file fa-2x" aria-hidden="true"></i>توضیحات پرداخت :<%# Eval("DescriptionPayment")%></div>
                                                            <div class="pd-5 col-md-6"><i class="far fa-file fa-2x" aria-hidden="true"></i>توضیحات :<%# Eval("Description")%></div>
                                                        </div>
                                                    </ItemTemplate>
                                                </asp:Repeater>
                                                <asp:PlaceHolder ID="plcEmpty" runat="server" Visible="false">
                                                    <div class="col-md-12 col-sm-12 col-xs-12 detail-rp" runat="server">
                                                        <asp:Label ID="LblMessage" runat="server" Text=""></asp:Label>
                                                    </div>
                                                </asp:PlaceHolder>
                                                <asp:Repeater ID="repFileUpload" OnItemDataBound="repFileUpload_ItemDataBound" runat="server">
                                                    <HeaderTemplate>
                                                        <div></div>
                                                    </HeaderTemplate>
                                                    <ItemTemplate>
                                                        <div class="divRight file-block col-md-12 col-sm-12 col-xs-12 noPad">
                                                            <div runat="server" id="dvOtherFiles" visible='<%# !IsFilm(Eval("FileName").ToString()) %>'>
                                                                <asp:Button runat="server" CssClass="btn btn-success" ID="btndownload" OnClick="linkfileName_Click" CommandArgument='<%#Eval("FileName") %>' CommandName='<%#Eval("Title") %>' Text="<%$Resources:Resource, Download %>" />
                                                                <span class="divRightTitle">
                                                                    <%#Eval("Title")%>
                                                                </span>
                                                            </div>
                                                        </div>
                                                    </ItemTemplate>
                                                </asp:Repeater>
                                                <asp:Button ID="Button1" Style="margin-left: 5px" CommandName="EditRow" runat="server" class="btn btn-info pull-left " ToolTip="اطلاعات فرم" AlternateText="اطلاعات فرم" CommandArgument='<%# Eval("Id")%>' data-toggle="tooltip" data-original-title="Default tooltip" Text="اطلاعات فرم" />

                                                <%--<asp:Button ID="btnEdit" Style="margin-left: 5px" CommandName="FormRow" runat="server" class="btn btn-info pull-left " ToolTip="اطلاعات فرم" AlternateText="اطلاعات فرم" CommandArgument='<%# Eval("Id")%>' data-toggle="tooltip" data-original-title="Default tooltip" Text="اطلاعات فرم" />--%>
                                                <asp:Button ID="btnQuestion" Style="margin-left: 5px" CommandName="FormQuestion" runat="server" class="btn btn-info pull-left" ToolTip="پرسش و پاسخ" AlternateText="پرسش و پاسخ" CommandArgument='<%# Eval("Id")%>' data-toggle="tooltip" data-original-title="Default tooltip" Text="پرسش و پاسخ" />
                                                <asp:Button Style="margin-left: 5px" Visible="false" ID="btnPayment" CommandName="PaymentRow" CommandArgument='<%#Eval("Id")%>' runat="server" class="btn btn-info pull-left" ToolTip="پرداخت" AlternateText="پرداخت" data-toggle="tooltip" data-original-title="Default tooltip" Text="پرداخت" />
                                                
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                    </Columns>
                                    <EmptyDataTemplate>
                                        تاکنون هیچ اطلاعاتی ثبت نشده است
                                    </EmptyDataTemplate>
                                    <FooterStyle />
                                    <HeaderStyle CssClass="HeadGrid" BackColor="#1a68c4" />
                                    <PagerSettings Position="TopAndBottom" />

                                    <PagerStyle CssClass="FooterGrid"></PagerStyle>
                                    <RowStyle />
                                    <SelectedRowStyle />
                                    <SortedAscendingCellStyle />
                                    <SortedAscendingHeaderStyle />
                                    <SortedDescendingCellStyle />
                                    <SortedDescendingHeaderStyle />
                                </asp:GridView>

                            </div>
                            <div class="footer-data">
                                <asp:PlaceHolder ID="Pg" runat="server">
                                    <custom:Pager ID="custPager" runat="server" OnPageChanged="custPager_PageChanged" />
                                </asp:PlaceHolder>
                            </div>
                        </asp:Panel>
                    </div>
                </div>

                <div id="divAssign" style="display: none">

                    <asp:PlaceHolder ID="placeQuestion" runat="server"></asp:PlaceHolder>

                </div>
            </asp:PlaceHolder>
            <%--<div id="divShowInfo" style="display: none">
       
        <asp:PlaceHolder id="PlaceHolderInfo" runat="server"></asp:PlaceHolder>
  
    </div>--%>

            <asp:PlaceHolder ID="plcLoginUser" Visible="false" runat="server">
                <div class="Form-pg container fullPage">
                    <div class="form-build col-md-12 col-sm-12 col-xs-12">
                        <div class="main col-md-12 col-sm-12 col-xs-12">
                            <div class="formbtn col-md-12 col-sm-12 col-xs-12 noPad">
                                <custom:CheckLoginUser runat="server" ID="CheckLoginUser" />
                            </div>
                        </div>
                    </div>
                </div>

            </asp:PlaceHolder>



        </ContentTemplate>

    </asp:UpdatePanel>
   
<script>
    $(document).ready(function () {
        console.log("jquery is readyبببببببببببببب");
    });
</script>


    <script type="text/javascript">
        function OpenForm(Id, IdParent) {
            $("#Add").empty();
            $("#Add").append('<iframe id="I1"   onload = "setIframeHeight( this.id )"  style="border: 1px dotted #000000; background-color: White;width:100%;min-height:600px;padding: 10px; name="I1" src=FormBuilderInfoDetail.aspx?Id=' + Id + '&IdParent=' + IdParent + '></iframe>');
            $("#Add").dialog('open');
        }
        function OpenOrder2(Id, Type, IdForm) {

            $("#Add").empty();
            $("#Add").append('<iframe id="I1"   onload = "setIframeHeight( this.id )"  style="border: 1px dotted #000000; background-color: White;width:750px;min-height:300px; name="I1" src=FormBuilderInfoDetail_Client.aspx?Id=' + Id + '&Type=' + Type + '&IdParent=' + IdForm + ' ></iframe>');
            $("#Add").dialog('open');
        }
        //function OpenFormQuestion(Id, FBId) {

        //    $("#Add").empty();
        //    $("#Add").append('<iframe id="I1"   onload = "setIframeHeight( this.id )"  style="border: 1px dotted #000000; background-color: White;width:100%;min-height:600px;padding: 10px; name="I1" src=~/UserControl/FormBuilderQuestions.ascx?Id=' + Id + '&FBId=' + FBId + '></iframe>');
        //    $("#Add").dialog('open');
        //}
        function OpenPaymentForm(FormId, FormBuilderinfoId, PaymentId) {
            $("#Add").empty();
            $("#Add").append('<iframe id="I1"   onload = "setIframeHeight( this.id )"  style="border: 1px dotted #000000; background-color: White;width:100%;min-height:400px;padding: 10px; name="I1" src=FormPaymentDetail.aspx?FormId=' + FormId + '&FormBuilderinfoId=' + FormBuilderinfoId + '&PaymentId=' + PaymentId + '></iframe>');
            $("#Add").dialog('open');
        }
        $(document).ready(function () {
            $("#Add").dialog({
                autoOpen: false,
                modal: true
            });
        });
        function pageLoad(sender, args) {
            if (args.get_isPartialLoad()) {
                $("#Add").dialog({
                    autoOpen: false,
                    modal: true
                });
            }
        }
        function AddAssign() {

            $("#divAssign").dialog({
                modal: true,
                autoOpen: false,
                resizable: false,
                showclose: true,
                close: function (event, ui) {

                    $.ajax({
                        dataType: "json",
                        type: "POST",
                        url: "FormList.aspx/RemoveSession",
                        data: '',
                        contentType: "application/json; charset=utf-8",

                        success: function (response) {
                            //  location.reload();

                            $("#divAssign").dialog('close');

                        },
                        error: function (err) {


                            return;
                        }
                    });

                }

            }).dialog('open').parent().appendTo(jQuery("form:first"));
        }



        function ShowFormInfo() {

            $("#divShowInfo").dialog({
                modal: true,
                autoOpen: false,
                resizable: false,
                showclose: true,
                close: function (event, ui) {


                }
            }).dialog('open');



        }


        function CloseAssign() {
            $("#divAssign").dialog('close');

        }
    </script>
</asp:Content>





