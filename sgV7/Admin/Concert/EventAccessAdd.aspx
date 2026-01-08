<%@ Page Language="C#" AutoEventWireup="true" CodeFile="EventAccessAdd.aspx.cs" Inherits="Admin_Concert_EventAccessAdd" %>

<%@ Register Assembly="DevExpress.Web.ASPxTreeList.v15.2, Version=15.2.4.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web.ASPxTreeList" TagPrefix="dx" %>
<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.4.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dx" %>
<%@ Register Assembly="DevExpress.Web.ASPxTreeList.v15.2" Namespace="DevExpress.Web.ASPxTreeList" TagPrefix="dx" %>
<%@ Register Assembly="Heidarpour.WebControlUI" Namespace="Heidarpour.WebControlUI" TagPrefix="rhp" %>

<%@ Register Assembly="HRaz.MessageBox" Namespace="HRaz.MessageBox" TagPrefix="MSG" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <link href="~/Themes/Admin/Styles/Grid.css" rel="stylesheet" />
    <script src="../../Themes/Admin/Js/jquery.blockUI.js"></script>
    <script src="../../Themes/Admin/Js/jquery.min.js"></script>
    <script src="../../Themes/Admin/Js/Grid.js"></script>
    <link href='<%#ResolveUrl("../../Themes/Concert/css/"+CssName)%>' rel="stylesheet" />
    <link href="/Themes/Public/bootstrap/css/bootstrap.rtl.min.css" rel="stylesheet" />
    <script type="text/javascript">
        function SuccessSubmit() {
            window.top.window.RefreshPage();
        }

        function fail(Msg) {
            alert(Msg);
        }
    </script>
    
    
    <style>
        .undersearch td {
            padding: 0 !important;
            color: #333;
            border: 0;
        }


        .dxeEditArea.dxeEditAreaSys, .dxic, .dxeButtonEdit.combodevex, .undersearch, .dxic {
            outline: 0 none;
            border-radius: 4px;
            -o-border-radius: 4px;
            -ms-border-radius: 4px;
            -webkit-border-radius: 4px;
            -moz-border-radius: 4px;
            /*border: solid 1px !important;*/
        }

        .dx {
            float: right;
            width: 30px;
        }

        .dxeButtonEditButton, .dxeSpinIncButton, .dxeSpinDecButton, .dxeSpinLargeIncButton, .dxeSpinLargeDecButton {
            border-radius: 4px;
            -o-border-radius: 4px;
            -ms-border-radius: 4px;
            -webkit-border-radius: 4px;
            -moz-border-radius: 4px;
        }



        .dxeButtonLeft.dxeButtonEditButton.dxeButtonEditButtonHover, .dxeButtonLeft.dxeButtonEditButton.dxeButtonEditButtonHover, .dxeButtonEditButton {
            border: none !important;
        }

        .dxeListBoxItem {
            color: black !important;
        }

        .Search td {
            padding: 0 5px 0 0 !important;
        }
    </style>
    
    <style>
        .form-horizontal .form-group {
            margin-left: 0 !important;
            margin-right: -15px;
        }
    </style>
</head>
<body style="font-family: BYekan; padding: 10px;" class="form-horizontal">

    <form id="form1" runat="server">
        <asp:ScriptManager ID="ScriptManager1" runat="server">
        </asp:ScriptManager>

        <asp:UpdatePanel ID="update" runat="server">
            <Triggers>
                <asp:PostBackTrigger ControlID="btnSubmit" />
             

            </Triggers>
            <ContentTemplate>
                <div class="form-group" style="text-align: center; display: none" id="divImage">

                    <asp:Image ID="Image1" runat="server" ImageUrl="~/Themes/Public/Paging/images/ajax-loader.gif" />

                </div>
                <div class="form-group">

                    <div class="col-sm-12" style="background-color: #80808021; padding: 6px; margin-right: 12px; font-size: 17px;">
                        <label class="control-label" for="email">
                            عنوان برنامه:
                            <asp:Label ID="lblEventName" runat="server" Text="Label"></asp:Label>
                        </label>

                    </div>
                </div>
                <div class="form-group">
                    <label class="control-label col-sm-2" for="pwd">تاریخ اعمال دسترسی : </label>
                    <div class="col-sm-10">
                        <rhp:DatePicker ID="StartDate" runat="server" DatePersian="" LabelText=""
                            lang="fa-IR" MaxLength="10" placeholder="آیکون را کلیک نمایید" ShowOthers="False"
                            ShowWeekNumbers="False" ToolTip="برای انتخاب روی آیکون کلیک نمایید"></rhp:DatePicker>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" Display="Dynamic" ForeColor="Red" ErrorMessage="*" ControlToValidate="StartDate" ValidationGroup="btnsubmit"></asp:RequiredFieldValidator>

                    </div>
                </div>
                <div class="form-group">
                    <label class="control-label col-sm-2" for="pwd">تاریخ انقضای دسترسی : </label>
                    <div class="col-sm-10">
                        <rhp:DatePicker ID="ExpireDate" runat="server" DatePersian="" LabelText=""
                            lang="fa-IR" MaxLength="10" placeholder="آیکون را کلیک نمایید" ShowOthers="False"
                            ShowWeekNumbers="False" ToolTip="برای انتخاب روی آیکون کلیک نمایید"></rhp:DatePicker>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" Display="Dynamic" ForeColor="Red" ErrorMessage="*" ControlToValidate="ExpireDate" ValidationGroup="btnsubmit"></asp:RequiredFieldValidator>

                    </div>
                </div>

                <div class="form-group">
                    <label class="control-label col-sm-2" for="pwd">عنوان سانس:</label>
                    <div class="col-sm-10">
                        <dx:ASPxComboBox ID="drpSans" RightToLeft="True" IncrementalFilteringMode="Contains" CssClass="combodevex " AutoPostBack="true" OnSelectedIndexChanged="drpSans_SelectedIndexChanged" runat="server" ValueType="System.String"></dx:ASPxComboBox>
                    </div>
                </div>
                <div class="form-group">
                    <label class="control-label col-sm-2" for="pwd">عنوان جایگاه:</label>
                    <div class="col-sm-10">
                        <dx:ASPxComboBox ID="drpBlock" RightToLeft="True" IncrementalFilteringMode="Contains" CssClass="combodevex" AutoPostBack="true" OnSelectedIndexChanged="drpBlock_SelectedIndexChanged" runat="server" ValueType="System.String"></dx:ASPxComboBox>
                    </div>
                </div>
                <div class="col-xs-10">
                    <br />
                    <asp:LinkButton CssClass="btn btn-success" ID="btnSubmit" ValidationGroup="btnsubmit" runat="server" OnClick="btnSubmit_Click">ثبت </asp:LinkButton>
                    <br />
                    <MSG:MessageBox ID="MessageBox" runat="server" CloseMessage="بستن" Message="خطا."
                        MessageType="Submit" Visible="False" />
                    <br />
                </div>



            </ContentTemplate>
        </asp:UpdatePanel>

    </form>
</body>
</html>
