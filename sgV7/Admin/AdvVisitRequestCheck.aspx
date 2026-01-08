<%@ Page Language="C#" AutoEventWireup="true" CodeFile="AdvVisitRequestCheck.aspx.cs" Inherits="Admin_AdvVisitRequestCheck" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <link href="/Themes/Admintheme/Styles/bootstrap-responsive.css" rel="stylesheet" type="text/css" />
    <link href="../Themes/Admintheme/Styles/bootstrap.css" rel="stylesheet" type="text/css" />
    <link href="../Themes/Public/font-awesome-4.7.0/css/font-awesome.min.css" rel="stylesheet" />
    <link href="../Themes/Admintheme/Module/jquery-ui-1.9.1.custom.css" rel="stylesheet"
        type="text/css" />
    <link href="../Themes/Admintheme/Styles/Grid.css" rel="stylesheet" type="text/css" />
    <script src="/Themes/Admintheme/Js/jquery.min.js"></script>
    <style>
        #matn #Title {
            display: none;
        }

        .rsss #Title {
            display: none;
        }

        .inner {
            overflow: hidden;
            display: none;
        }
    </style>
    <script type="text/javascript">
        $(document).ready(function () {
            $(window).load(function () { $.unblockUI(); });
        })
        function SuccessSubmit() {
            window.top.window.RefreshPage();
        }
        function fail(Msg) {
            success(Msg);
        }
    </script>
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <asp:ScriptManager ID="ScriptManager" runat="server" ScriptMode="Release">
            <CompositeScript>
                <Scripts>
                    <asp:ScriptReference Path="~/Themes/Admintheme/Module/jquery-1.8.2.min.js" />
                    <asp:ScriptReference Path="~/Themes/Admintheme/Module/jquery-ui-1.8.24.custom.min.js" />
                </Scripts>
            </CompositeScript>
        </asp:ScriptManager>
        <asp:HiddenField ID="hfId" runat="server" />
        <div class="col-xs-12" style="position: absolute; width: auto; left: 0; z-index: 999">
            <asp:HyperLink ID="hlOpenAdv" CssClass="btn btn-primary" Target="_blank"  runat="server">مشاهده آگهی</asp:HyperLink>
        </div>
        <asp:UpdatePanel ID="UpdatePanel" runat="server" UpdateMode="Conditional">
            <ContentTemplate>
                <div class="DivFieldsContainerSection col-xs-12">
                    <div class="col-xs-12 noPad" style="margin-bottom: 10px">
                        <asp:Label ID="Label1" runat="server" Text="عنوان آگهی :" Style="display: inline-block; color: lightseagreen;"></asp:Label>
                        <asp:Label ID="lblAdvTitle" runat="server" Text=" " Style="display: inline-block;"></asp:Label>
                    </div>
                    <div class="col-xs-12 noPad" style="margin-bottom: 10px">
                        <asp:Label ID="Label6" runat="server" Text="نام کاربری آگهی دهنده :" Style="display: inline-block; color: lightseagreen;"></asp:Label>
                        <asp:Label ID="lblAdvUserName" runat="server" Text=" " Style="display: inline-block;"></asp:Label>
                    </div>
                    <br />
                    اطلاعات متقاضی بازدید :
                    <div class="col-xs-12 noPad" style="margin-bottom: 10px">
                        <asp:Label ID="Label2" runat="server" Text="نام و نام خانوادگی :" Style="display: inline-block; color: lightseagreen;"></asp:Label>
                        <asp:Label ID="lblFullName" runat="server" Text=" " Style="display: inline-block;"></asp:Label>
                    </div>
                    <div class="col-xs-12 noPad" style="margin-bottom: 10px">
                        <asp:Label ID="Label4" runat="server" Text="نام کاربری :" Style="display: inline-block; color: lightseagreen;"></asp:Label>
                        <asp:Label ID="lblRUserName" runat="server" Text=" " Style="display: inline-block;"></asp:Label>
                    </div>
                    <div class="col-xs-12 noPad" style="margin-bottom: 10px">
                        <asp:Label ID="Label5" runat="server" Text="کدملی :" Style="display: inline-block; color: lightseagreen;"></asp:Label>
                        <asp:Label ID="lblNCode" runat="server" Text=" " Style="display: inline-block;"></asp:Label>
                    </div>
                    <div class="col-xs-12 noPad" style="margin-bottom: 10px">
                        <asp:Label ID="Label9" runat="server" Text="شماره همراه :" Style="display: inline-block; color: lightseagreen;"></asp:Label>
                        <asp:Label ID="lblMobile" runat="server" Text=" " Style="display: inline-block;"></asp:Label>
                    </div>
                    <div class="col-xs-12 noPad" style="margin-bottom: 10px">
                        <asp:Label ID="Label3" runat="server" Text="تلفن ثابت :" Style="display: inline-block; color: lightseagreen;"></asp:Label>
                        <asp:Label ID="lblPhoneNumber" runat="server" Text=" " Style="display: inline-block;"></asp:Label>
                    </div>
                    <div class="col-xs-12 noPad" style="margin-bottom: 10px">
                        <asp:Label ID="Label10" runat="server" Text="تاریخ پیشنهادی برای بازدید :" Style="display: inline-block; color: lightseagreen;"></asp:Label>
                        <asp:Label ID="lblVisitDate" runat="server" Text=" " Style="display: inline-block;"></asp:Label>
                    </div>
                    <div class="col-xs-12 noPad" style="margin-bottom: 10px">
                        <asp:Label ID="Label8" runat="server" Text="آدرس محل سکونت :" Style="display: inline-block; color: lightseagreen;"></asp:Label>
                        <asp:Label ID="lblAddress" runat="server" Text=" " Style="display: inline-block;"></asp:Label>
                    </div>
                    <div class="col-xs-12 noPad" style="margin-bottom: 10px">
                        <asp:Label ID="Label90" runat="server" Text="توضیحات :" Style="display: inline-block; color: lightseagreen;"></asp:Label>
                        <asp:Label ID="lblDescription" runat="server" Text=" " Style="display: inline-block;"></asp:Label>
                    </div>
                    <div class="col-xs-12 noPad" style="margin-bottom: 10px">
                        <asp:Label ID="Label7" runat="server" Text="توضیحات مدیر :" Style="display: inline-block; color: lightseagreen;"></asp:Label>
                        <asp:TextBox ID="txtResponse" runat="server" TextMode="MultiLine" CssClass="form-control"></asp:TextBox>
                    </div>
                    <div id="Div3" class="DivFieldSection col-xs-12 noPad text-center" style="margin-bottom: 10px">
                        <asp:Button ID="btnSubmit" runat="server" Text="ثبت" CssClass="btn btn-success" OnClick="btnSubmit_Click" />
                    </div>
                </div>
            </ContentTemplate>
            <Triggers>
                <asp:PostBackTrigger ControlID="btnSubmit" />
            </Triggers>
        </asp:UpdatePanel>
    </form>
</body>
</html>
