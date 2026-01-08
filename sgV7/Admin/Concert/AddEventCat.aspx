<%@ Page Language="C#" AutoEventWireup="true" CodeFile="AddEventCat.aspx.cs" Inherits="Admin_Concert_AddEventCat" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <link href="~/Themes/Admin/Styles/Grid.css" rel="stylesheet" />
    <script src="~/Themes/Admin/Js/jquery.min.js"></script>
    <script src="~/Themes/Admin/Js/jquery.blockUI.js"></script>

    <script src="../../Themes/Admin/Js/Grid.js"></script>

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
        <div style="direction: rtl">
            <asp:ScriptManager ID="ScriptManager1" runat="server">
            </asp:ScriptManager>
            <asp:UpdatePanel ID="UpdatePanel" runat="server" UpdateMode="Conditional">
                <ContentTemplate>
                     <asp:HiddenField ID="hfImagename" runat="server" />
                    <div class="DivFieldsContainerSection">
                        <div class="Clear">
                            <div class="divRight" style="width: 600px">
                                <div class="DivFieldSection">
                                    <div class="Label">عنوان :</div>
                                    <asp:TextBox runat="server" ID="txtName" Width="400px" Style="font-family: Tahoma; border: 1px solid #000000;" ToolTip=""/>
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" Display="Dynamic" ForeColor="Red" ErrorMessage="*" ControlToValidate="txtName" ValidationGroup="btnsubmit"></asp:RequiredFieldValidator>
                                </div>
                                <br />
                                 <div class="DivFieldSection">
                                    <div class="Label">حالت نمایش :</div>
                                     <asp:RadioButtonList ID="rbViewMode" runat="server"></asp:RadioButtonList>
                                   
                                </div>
                                <br />
                                <div class="DivFieldSection">
                                    <div class="Label">تصویر: </div>
                                    <asp:FileUpload ID="FileUpload" runat="server" />
                                    <asp:Image ID="EventCatImage" Visible="false" runat="server" Width="50px" />
                                </div>
                                <br />
                                <div class="DivFieldSection" style="direction: rtl" runat="server" id="SizeImage">
                                    سایز عکس 
                         عرض:
                                    <asp:Label ID="lblSizeImageW" runat="server" Style="direction: rtl"></asp:Label>px
                        طول:<asp:Label ID="lblSizeImageH" runat="server" Style="direction: rtl"></asp:Label>px باشد    
                               <asp:Label ID="lblSizeImageSmall" runat="server" Style="direction: rtl"></asp:Label>
                                    <asp:HiddenField runat="server" ID="hfColor" Value="#ffffff" />
                                </div>
                            </div>
                        </div>


                        <br />
                        <div id="Div3" class="DivFieldSection">
                            <asp:Button ID="btnSubmit" runat="server" ValidationGroup="btnsubmit" Text="ثبت" CssClass="Submit" OnClick="btnSubmit_Click" />
                            <asp:Button ID="btnDeleteImage" runat="server" Text="حذف عکس" CssClass="Submit" Visible="false" 
                  onclick="btnDeleteImage_Click1" />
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
