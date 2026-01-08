<%@ Page Language="C#" AutoEventWireup="true" CodeFile="SenfProducerAdd.aspx.cs" Inherits="Admin_SenfProducerAdd" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <link href="../Themes/Admintheme/Styles/Grid.css" rel="stylesheet" />
    <script src="../Themes/Admintheme/Js/jquery.min.js"></script>
    <script src="../Themes/Admintheme/Js/jquery.blockUI.js"></script>
    <script type="text/javascript">
        function uploadComplete(sender) {
            $("#imgOk").css('display', 'inline');
            $("#imgErr").css('display', 'none');
        }
        function uploadError(sender) {
            $("#imgErr").css('display', 'inline');
            $("#imgOk").css('display', 'none');
        }
        function SuccessSubmit() {
            try {
                window.top.window.RefreshPage();
            }
            catch (exp) {
                window.top.top.window.RefreshPage();
            }
        }
        function fail(Msg) {
            success(Msg);
        }
    </script>
</head>
<body>
    <form id="form1" runat="server" dir="rtl">
        <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
        <asp:HiddenField ID="hfImagename" runat="server" />
        <div>
            <div class="col-sm-6 col-md-4 form-group">
                <div class="Label">نام فروشگاه: </div>
                <asp:RequiredFieldValidator ID="RFV1" runat="server" ErrorMessage="*" ValidationGroup="vgFillInfo" ForeColor="Red"
                    ControlToValidate="txtTitle"></asp:RequiredFieldValidator>
                <asp:TextBox ID="txtTitle" CssClass="form-control" runat="server"></asp:TextBox>
            </div>
            <div class="col-sm-6 col-md-4 form-group">
                <div class="Label">نام مدیر فروشگاه:</div>
                <asp:RequiredFieldValidator ID="rfv2" runat="server" ErrorMessage="*" ValidationGroup="vgFillInfo" ForeColor="Red"
                    ControlToValidate="txtManager"></asp:RequiredFieldValidator>
                <asp:TextBox ID="txtManager" CssClass="form-control" runat="server"></asp:TextBox>
            </div>
            <div class="col-sm-6 col-md-4 form-group">
                <div class="Label">استان:</div>
                <asp:RequiredFieldValidator ID="rfv3" runat="server" InitialValue="-1" ErrorMessage="*" ValidationGroup="vgFillInfo"
                    ForeColor="Red" ControlToValidate="ddlProvience"></asp:RequiredFieldValidator>
                <asp:DropDownList ID="ddlProvience" CssClass="form-control" runat="server"
                    OnSelectedIndexChanged="drpProvience_SelectedIndexChanged" AutoPostBack="true">
                </asp:DropDownList>
            </div>
            <div class="col-sm-6 col-md-4 form-group">
                <div class="Label">شهر:</div>
                <asp:RequiredFieldValidator ID="rfv4" runat="server" InitialValue="-1" ErrorMessage="*" ValidationGroup="vgFillInfo"
                    ForeColor="Red" ControlToValidate="drpCity"></asp:RequiredFieldValidator>
                <asp:DropDownList ID="drpCity" CssClass="form-control" runat="server"></asp:DropDownList>
            </div>
            <div class="col-sm-6 col-md-4 form-group">
                <div class="Label">گروه:</div>
                <asp:RequiredFieldValidator ID="rfv5" runat="server" InitialValue="-1" ErrorMessage="*" ValidationGroup="vgFillInfo"
                    ForeColor="Red" ControlToValidate="drpCategory"></asp:RequiredFieldValidator>
                <asp:DropDownList ID="drpCategory" CssClass="form-control" runat="server"></asp:DropDownList>
            </div>
            <div class="col-sm-6 col-md-4 form-group">
                <div class="Label">آدرس: </div>
                <asp:TextBox ID="txtAddress" CssClass="form-control" runat="server"></asp:TextBox>
            </div>
            <div class="col-sm-6 col-md-4 form-group">
                <div class="Label">توضیحات: </div>
                <asp:TextBox ID="txtDescription" CssClass="form-control" TextMode="MultiLine" runat="server"></asp:TextBox>
            </div>
            <div class="col-sm-6 col-md-4 form-group">
                <div class="Label">لوگو:</div>
                <img id="imgOk" width="25" height="25" style="display: none" src="../Themes/Public/img/tick-icon.png"></img>
                <img id="imgErr" width="25" height="25" style="display: none" src="../Themes/Public/img/no.png"></img>
                <asp:Image ID="ImageLogo" runat="server" Width="55px" Height="55px" ImageUrl="~/Themes/Public/img/NoImageIcon-6.png" />
                <asp:FileUpload ID="FileUploadLogo" runat="server" />
            </div>
            <div class="col-sm-6 col-md-4 form-group">
                <div class="Label">سایت: </div>
                <asp:TextBox ID="txtWebsite" CssClass="form-control" runat="server"></asp:TextBox>
            </div>
            <div class="col-sm-6 col-md-4 form-group">
                <div class="Label">ایمیل: </div>
                <asp:TextBox ID="txtEmail" CssClass="form-control" runat="server"></asp:TextBox>
            </div>
            <div class="col-sm-6 col-md-4 form-group">
                <div class="Label">تلفن ثابت: </div>
                <asp:TextBox ID="txtPhone" CssClass="form-control" runat="server"></asp:TextBox>
            </div>
            <div class="col-sm-6 col-md-4 form-group">
                <div class="Label">موبایل: </div>
                <asp:TextBox ID="txtMobile" CssClass="form-control" runat="server"></asp:TextBox>
            </div>
            <div class="col-sm-6 col-md-4 form-group">
                <div class="Label">آدرس اینستاگرام: </div>
                <asp:TextBox ID="txtInstagram" CssClass="form-control" runat="server"></asp:TextBox>
            </div>
            <div class="col-sm-6 col-md-4 form-group">
                <div class="Label">شماره واتساپ: </div>
                <asp:TextBox ID="txtWhatsApp" CssClass="form-control" runat="server"></asp:TextBox>
            </div>
            <div class="col-sm-6 col-md-4 form-group">
                <div class="Label">شماره تلگرام: </div>
                <asp:TextBox ID="txtTelegram" CssClass="form-control" runat="server"></asp:TextBox>
            </div>
            <div class="col-sm-8 col-md-8 form-group">
                <asp:Panel ID="Panel1" runat="server">
                    <div class="Label">نحوه ارتباط با مشتری</div>
                    <asp:CheckBoxList ID="lstContactBy" RepeatDirection="Horizontal" runat="server">
                        <asp:ListItem Text="موبایل" Value="1"></asp:ListItem>
                        <asp:ListItem Text="ایمیل" Value="2"></asp:ListItem>
                        <asp:ListItem Text="اینستاگرام" Value="3"></asp:ListItem>
                        <asp:ListItem Text="تلفن ثابت" Value="4"></asp:ListItem>
                        <asp:ListItem Text="واتساپ" Value="5"></asp:ListItem>
                        <asp:ListItem Text="فرم ثبت سفارش" Value="6"></asp:ListItem>
                    </asp:CheckBoxList>
                </asp:Panel>
            </div>
            <div class="col-sm-8 col-md-8 form-group">
                <div class="Label">وضعیت: </div>
                <asp:RadioButtonList ID="rdbStatus" RepeatDirection="Horizontal" runat="server">
                    <asp:ListItem Text="رد درخواست" Value="0"></asp:ListItem>
                    <asp:ListItem Text="تایید شده" Value="1"></asp:ListItem>
                    <asp:ListItem Text="در حال بررسی" Value="2"></asp:ListItem>
                    <asp:ListItem Text="ویرایش شده" Value="3"></asp:ListItem>
                </asp:RadioButtonList>
            </div>
            <div>
                <asp:Button ID="btnOk" runat="server" Text="تایید" OnClick="btnOk_Click" />
                <asp:Button ID="btnCancel" runat="server" Text="لغو" OnClick="btnCancel_Click" />
            </div>
        </div>
        <%-- </ContentTemplate>
        </asp:UpdatePanel>--%>
    </form>
</body>
</html>
