<%@ Page Language="C#" AutoEventWireup="true" CodeFile="SmsInfoAdd.aspx.cs" Inherits="Admin_SmsInfoAdd" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <link href="../Themes/Admintheme/Styles/Grid.css" rel="stylesheet" />
    <script src="../Themes/Admintheme/Js/jquery.min.js"></script>
    <script src="../Themes/Admintheme/Js/jquery.blockUI.js"></script>
    <title></title>

    <script type="text/javascript">
        $(document).ready(function () {
            $.blockUI({ message: null }); 


        });
        function disable() {
            $.unblockUI();
        }
        function SuccessSubmit() {
            window.top.window.RefreshPage();
        }

        function fail(Msg) {
            success(Msg);
        }
    </script>
    <script type="text/javascript">
        $(document).ready(function () {
            $(window).load(function () { $.unblockUI(); });
        });
    </script>

</head>
<body>
    <form id="form1" runat="server">
        <asp:ScriptManager ID="ScriptManager1" runat="server">
        </asp:ScriptManager>
        <asp:UpdatePanel ID="UpdatePanel" runat="server" UpdateMode="Conditional">
            <ContentTemplate>
                <div class="DivFieldsContainerSection">
                    <div class="Clear">
                        <div class="divRight" style="width: 600px">
                            <div class="DivFieldSection">
                                <div class="Label">موضوع: </div>
                                <asp:DropDownList ID="drpType" runat="server"
                                    Font-Names="Tahoma"
                                    Width="250px" AutoPostBack="true" OnSelectedIndexChanged="drpType_SelectedIndexChanged">
                                </asp:DropDownList>

                            </div>
                        </div>
                    </div>
                    <br />
                    <div class="Clear">
                        <div class="divRight" style="width: 600px">
                            <div class="DivFieldSection">
                                <div class="Label">عنوان</div>
                                <asp:TextBox runat="server" ID="txtTitle" Width="400px" Style="font-family: Tahoma; border: 1px solid #000000;" ToolTip="" />
                                <asp:RequiredFieldValidator runat="server" ForeColor="Red" ValidationGroup="Save" ClientIDMode="Static" ID="RequiredFieldValidator1" Display="Dynamic" ControlToValidate="txtTitle" ErrorMessage="عنوان  را وارد نمایید"></asp:RequiredFieldValidator>

                            </div>
                        </div>
                    </div>

                    <br />
                    <div class="Clear">
                        <div class="divRight" style="width: 600px">
                            <div class="DivFieldSection">
                                <div class="Label">متن پیامک ارسالی : </div>
                                <asp:TextBox runat="server" ID="txtContent" TextMode="MultiLine" Rows="7" Width="400px" Style="font-family: Tahoma; border: 1px solid #000000" ToolTip="" />
                                <asp:RequiredFieldValidator runat="server" ForeColor="Red" ValidationGroup="Save" ClientIDMode="Static" ID="RequiredFieldValidator2" Display="Dynamic" ControlToValidate="txtContent" ErrorMessage="متن  را وارد نمایید"></asp:RequiredFieldValidator>

                                <div>درصورتیکه مایلید از مقادیر داینامیک زیر استفاده نمایید.  </div>
                                <%--  <div>{0} به جای آدرس سایت</div> 
                                   <div>{1} به جای نام سایت(نام سایت در منوی تنظیمات سایت تعیین میشود)</div>   
                                   <div>{2} به جای نام کاربری</div>
                                   <div>{3} به جای رمز عبور</div>
                                   <div>{4} به جای کد رهگیری خرید</div>   --%>
                                <div runat="server" id="dvSmsReplaceVal"></div>
                                <div>مثال: کاربر گرامی به سایت {0} مراجعه نمائید </div>
                            </div>
                        </div>
                    </div>
                    <br />
                    
                    <div class="Clear">
                        <div class="divRight" style="width: 600px">
                            <div class="DivFieldSection">
                                <div class="Label">فعال</div>
                                <asp:CheckBox ID="ChbIsShow" Checked="true" runat="server" />
                            </div>
                        </div>
                    </div>
                    <br />

                    <br />
                    <div id="Div3" class="DivFieldSection">
                        <asp:Button ID="btnSubmit" runat="server" Text="ثبت" CssClass="Submit" ValidationGroup="Save" OnClick="btnSubmit_Click" />
                    </div>
            </ContentTemplate>
            <Triggers>
                <asp:AsyncPostBackTrigger EventName="click" ControlID="btnSubmit" />
            </Triggers>
        </asp:UpdatePanel>

    </form>
</body>
</html>
