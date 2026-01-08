<%@ Page Language="C#" AutoEventWireup="true" CodeFile="AssignBlockToUserGroup.aspx.cs" Inherits="Admin_Concert_AssignBlockToUserGroup" %>

<%@ Register Assembly="DevExpress.Web.ASPxTreeList.v15.2, Version=15.2.4.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web.ASPxTreeList" TagPrefix="dx" %>
<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.4.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web" TagPrefix="dx" %>
<%@ Register Assembly="DevExpress.Web.ASPxTreeList.v15.2" Namespace="DevExpress.Web.ASPxTreeList" TagPrefix="dx" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <link href="../../Themes/Public/bootsnav-master/css/bootstrap.min.css" rel="stylesheet" />
    <link href="../../Themes/Admin/Styles/Grid.css" rel="stylesheet" />
    <script src="../../Themes/Admin/Js/jquery.blockUI.js"></script>
    <script src="../../Themes/Admin/Js/jquery.min.js"></script>
    <script src="../../Themes/Admin/Js/Grid.js"></script>
    <script src="../../Themes/Public/bootsnav-master/js/bootstrap.min.js"></script>
    <script type="text/javascript">
        function SuccessSubmit() {
            window.top.window.RefreshPage();
        }

        function fail(Msg) {
            alert(Msg);
        }
        function OnChkSelClick(s, e) {
            if (s.GetChecked())
                chkSelOpt.SelectAll();
            else
                chkSelOpt.UnselectAll();

        }

    </script>
      
    <style>
        legend {
            margin-bottom: 0px !important;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div style="direction: rtl">
            <asp:ScriptManager ID="ScriptManager1" runat="server">
            </asp:ScriptManager>
            <asp:UpdatePanel ID="UpdatePanel" runat="server" UpdateMode="Conditional">
                <ContentTemplate>
                    <asp:HiddenField ID="hfImagename" runat="server" />
                    <div class="">
                        <div class="" style="display: inline-block;">
                            <div class="divRight" style="width: 600px">
                                <div class="row form-group">
                                    <label class="control-label col-sm-2" for="pwd">انتخاب سالن :</label>
                                    <div class="col-sm-10">
                                        <dx:ASPxComboBox ID="drpCategory" Style="margin-bottom: 7px;" Width="240px" RightToLeft="True" IncrementalFilteringMode="Contains" AutoPostBack="true" CssClass="combodevex" OnSelectedIndexChanged="drpCategory_SelectedIndexChanged" runat="server" ValueType="System.String"></dx:ASPxComboBox>

                                    </div>
                                </div>
                              
                                <div class="row" id="divHallBlock" visible="false"   runat="server" style="padding: 15px;" >
                                    <div  class="control-label">انتخاب جایگاه :</div>
                                    <div>
                                       
                                        <dx:ASPxCheckBox ID="chkSel" runat="server" ClientInstanceName="chkSelAll" Text="همه جایگاه ها" Font-Bold="true">
                                            <ClientSideEvents CheckedChanged="OnChkSelClick" />
                                        </dx:ASPxCheckBox>
                                        <dx:ASPxCheckBoxList ID="chBlock" ClientInstanceName="chkSelOpt" name="chBlock" runat="server" ValueType="System.String"></dx:ASPxCheckBoxList>
                                    </div>
                                </div>

                                <%--<div class="form-group">
                                    <label class="control-label col-sm-2" for="pwd">عنوان جایگاه:</label>
                                    <div class="col-sm-10">
                                        <dx:ASPxComboBox ID="drpBlock" Style="margin-bottom: 7px;" Width="240px" RightToLeft="True" IncrementalFilteringMode="Contains" CssClass="combodevex" AutoPostBack="true" runat="server" ValueType="System.String"></dx:ASPxComboBox>
                                    </div>
                                </div>--%>
                            </div>
                        </div>
                        <br />
                       <div id="Div3" class="DivFieldSection">
                            <asp:Button ID="btnSubmit" runat="server" ValidationGroup="btnsubmit" Text="ثبت" CssClass="Submit" OnClick="btnSubmit_Click" />

                        </div>

                    </div>
                     
                </ContentTemplate>
                <Triggers>
                    <asp:PostBackTrigger ControlID="btnSubmit" />
                </Triggers>
            </asp:UpdatePanel>
        </div>
    </form>
</body>
</html>
