<%@ Page Language="C#" AutoEventWireup="true" CodeFile="AddUserInGroup.aspx.cs" Inherits="Admin_Concert_AddUserInGroup" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <link href="../../Themes/Public/bootstrap/css/bootstrap.rtl.min.css"  rel="stylesheet"  />
    <link href="../../Themes/Admin/Styles/Grid.css" rel="stylesheet" />
    <script src="../../Themes/Admin/Js/jquery.blockUI.js"></script>
    <script src="../../Themes/Admin/Js/jquery.min.js"></script>
    <script src="../../Themes/Admin/Js/Grid.js"></script>
   
    <script type="text/javascript">
        function SuccessSubmit() {
            window.top.window.RefreshPage();
        }

        function fail(Msg) {
            alert(Msg);
        }

        function isNumber(evt) {
            evt = (evt) ? evt : window.event;
            var charCode = (evt.which) ? evt.which : evt.keyCode;
            if (charCode > 31 && (charCode < 48 || charCode > 57)) {
                return false;
            }
            return true;
        }
    </script>
</head>
<body>
    <form id="form1" runat="server">
        <div style="direction: rtl">
            <%--<asp:ScriptManager ID="ScriptManager1" runat="server">
            </asp:ScriptManager>
            <asp:UpdatePanel ID="UpdatePanel" runat="server" UpdateMode="Conditional">
                <ContentTemplate>
                    <asp:HiddenField ID="hfImagename" runat="server" />--%>
            <div class="form-control"  style="height: auto !important; background-color: #80808026;font-size: 17px;>
            <h4><asp:Label ID="lblTitle" runat="server" ></asp:Label></h4>
                </div>
        <br />
            <div class="DivFieldsContainerSection">
                <div class="Clear">
                    <div class="divRight">
                        <div class="DivFieldSection">
                            <div class="Label">کد ملی کاربران  :
                                  <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" Display="Dynamic" ForeColor="Red" ErrorMessage="*" ControlToValidate="txtNationCode" ValidationGroup="btnsubmit"></asp:RequiredFieldValidator>
                            </div>
                            <asp:TextBox ID="txtNationCode" runat="server" Height="257px" onkeypress="return IsNumber(event);" TextMode="MultiLine" Width="231px"></asp:TextBox>
                           
                        </div>
                    <div class="DivFieldSection" id="divchActive" runat="server" visible="false">  
                            <div class="Label">فعال بودن کاربر  :</div>
                        <asp:CheckBox ID="chActive" runat="server" />
                        
                           
                        </div>
                    
                    </div>
                </div>
                <br />
                <div id="Div3" class="DivFieldSection">
                    <asp:Button ID="btnSubmit" runat="server" ValidationGroup="btnsubmit" style="padding: 5px;margin-right: 146px;" Text="ذخیره اطلاعات " CssClass="btn btn-success" OnClick="btnSubmit_Click" />

                </div>

            </div>
            <%-- </ContentTemplate>
                <Triggers>
                    <asp:PostBackTrigger ControlID="btnSubmit" />
                </Triggers>
            </asp:UpdatePanel>--%>
        </div>
    </form>
</body>
</html>
