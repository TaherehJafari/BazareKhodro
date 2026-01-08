<%@ Page Language="C#" AutoEventWireup="true" CodeFile="ShopCategoryAdd.aspx.cs" Inherits="Admin_Concert_ShopCategoryAdd" %>


<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>


    <link href="~/Themes/Admin/Styles/Grid.css" rel="stylesheet" />
    <script src="../Themes/Admintheme/Js/jquery.min.js"></script>
    <script src="../Themes/Admintheme/Js/jquery.blockUI.js"></script>
    <script type="text/javascript">


        function SuccessSubmit() {
            window.top.window.RefreshPage();
        }

        function fail(Msg) {
            alert(Msg);
        }
    </script>

</head>
<body>
    <form id="form1" runat="server">
        <asp:ScriptManager ID="ScriptManager1" runat="server">
        </asp:ScriptManager>
        <div style="direction: rtl; padding-right: 12px;">
            <h2>
                <asp:Label ID="lblTitle" runat="server" Text="ثبت دسته بندی جدید برای خدمات"></asp:Label></h2>
            <asp:UpdatePanel ID="UpdatePanel1" runat="server" UpdateMode="Conditional">
                <Triggers>
                    <asp:PostBackTrigger ControlID="btnsubmit" />
                </Triggers>
                <ContentTemplate>

                    <div class="DivFieldsContainerSection">

                        <div class="Clear">
                            <div class="divRight" style="width: 600px">
                                <div class="DivFieldSection">
                                    <div class="Label">عنوان</div>
                                    <asp:TextBox runat="server" ID="txtTitle" Width="400px" Style="font-family: Tahoma; border: 1px solid #000000;" ToolTip="" />
                                    <asp:RequiredFieldValidator runat="server" ForeColor="Red" ClientIDMode="Static" ID="vldRqTitle" Display="Dynamic" ControlToValidate="txtTitle" ErrorMessage="*" ValidationGroup="btnsubmit"></asp:RequiredFieldValidator>
                                </div>
                            </div>
                        </div>
                        <br />
                        <div class="Clear">
                            <div class="divRight" style="width: 600px">
                                <div class="DivFieldSection">
                                    <div class="Label">توضیحات: </div>
                                    <asp:TextBox ID="txtDescription" TextMode="MultiLine" Rows="6" Width="400px" Style="font-family: Tahoma; border: 1px solid #000000;" runat="server"></asp:TextBox>

                                </div>
                            </div>
                        </div>
                        <br />
                        <div class="Clear">
                            <div class="divRight" style="width: 600px">
                                <div class="DivFieldSection">
                                    <div class="Label">فعال/غیرفعال : </div>
                                    <asp:CheckBox ID="chActive" runat="server" />

                                </div>
                            </div>
                        </div>
                     
                        <br />
                        <asp:Button ID="btnsubmit" CssClass="Submit" runat="server" ValidationGroup="btnsubmit" Text="ثبت دسته بندی" OnClick="btnsubmit_Click"></asp:Button>
                </ContentTemplate>

            </asp:UpdatePanel>

        </div>
    </form>

</body>
</html>
