<%@ Page Language="C#" AutoEventWireup="true" CodeFile="SearchParamValuesAdd.aspx.cs" Inherits="Admin_Concert_SearchParamValuesAdd" %>
<%@ Register Assembly="DevExpress.Web.ASPxTreeList.v15.2, Version=15.2.4.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web.ASPxTreeList" TagPrefix="dx" %>
<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.4.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dx" %>


<%@ Register Assembly="DevExpress.Web.ASPxTreeList.v15.2" Namespace="DevExpress.Web.ASPxTreeList" TagPrefix="dx" %>
<%@ Register Src="~/Admin/Pager.ascx" TagPrefix="custom" TagName="Pager" %>
<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <link href="../../Themes/Admintheme/Styles/Grid.css" rel="stylesheet" type="text/css" />
    <script src="../../Themes/Admintheme/Js/jquery.min.js" type="text/javascript"></script>
    <script src="../../Themes/Admintheme/Js/jquery.blockUI.js" type="text/javascript"></script>
    <script src="../../Themes/Admintheme/Js/Grid.js" type="text/javascript"></script>
     <script type="text/javascript">
        function SuccessSubmit() {
            window.top.window.RefreshPage();
        }

        function fail(Msg) {
            alert(Msg)
        }
    </script>
</head>
<body>
    <form id="form1" runat="server">
        <asp:ScriptManager ID="ScriptManager1" runat="server">
        </asp:ScriptManager>
        <asp:UpdatePanel ID="UpdatePanel1" runat="server" UpdateMode="Conditional">
            <ContentTemplate>

                <asp:HiddenField ID="hfId" runat="server"></asp:HiddenField>
                <asp:HiddenField ID="hfImagename" runat="server" />
                <asp:HiddenField ID="hfFileUploadImage" runat="server" />

                <div class="Clear" dir="rtl">
                    <div class="divRight" style="width: 600px">
                      
                        <div class="DivFieldSection">
                            <asp:Label Text="" ID="DetailValue" class="Label" runat="server" >مقدار خصوصیت</asp:Label>
                            <asp:TextBox runat="server" ID="txtValues" Width="150px" Style="font-family: Tahoma; border: 1px solid #000000;" ToolTip="" />
                            <asp:RequiredFieldValidator runat="server" ForeColor="Red" ClientIDMode="Static" ID="RequiredFieldValidator1" Display="Dynamic" ValidationGroup="a" ControlToValidate="txtValues" ErrorMessage="*"></asp:RequiredFieldValidator>
                        </div>
                        <div class="Clear">
                        <div class="divRight" style="width: 600px">
                            <div class="DivFieldSection">
                                <div class="Label">نمایش</div>
                                <asp:CheckBox ID="chbIsShow" Checked="true" runat="server" />
                            </div>
                        </div>
                    </div>
                     
                        <div class="Clear">
                        <div class="divRight" style="width: 600px">
                            <div class="DivFieldSection">
                                <div class="Label">نوع</div>
                                <asp:DropDownList ID="drpType" Width="135px" runat="server" OnSelectedIndexChanged="drpType_SelectedIndexChanged" AutoPostBack="true"></asp:DropDownList>
                            </div>
                        </div>
                        <div class="divRight" style="width: 600px" runat="server" id="dvTextType" visible="false">
                            <div class="DivFieldSection">
                                <div class="Label">نوع متن</div>
                                <asp:DropDownList ID="DrpTextType" Width="135px" runat="server">
                                    <asp:ListItem Text="عددی" Value="1"></asp:ListItem>
                                    <asp:ListItem Text="رشته ای" Value="2"></asp:ListItem>
                                    <asp:ListItem Text="رشته ای چند خطی" Value="5"></asp:ListItem>
                                    <asp:ListItem Text="موبایل" Value="3"></asp:ListItem>
                                    <asp:ListItem Text="ایمیل" Value="4"></asp:ListItem>
                                </asp:DropDownList>
                            </div>
                        </div>
                       
                        <fieldset>
                           <legend>عکس خصوصیت</legend>
                            <div class="divRight">
                                <div class="Label">عکس: </div>
                                <asp:FileUpload ID="FileUpload" runat="server" />
                                <div class="DivFieldSection">
                                    <asp:Image ID="SearchParamImage" Visible="false" Width="50" Height="50" runat="server" />
                                     <asp:Button ID="btnDelete" runat="server" Text="حذف عکس" CssClass="Submit" OnClick="btnDelete_Click" />
                                </div>
                                <asp:Label ID="lblSizeImageSmall" runat="server" Style="direction: rtl"></asp:Label>
                                <asp:HiddenField runat="server" ID="hfColor" Value="#ffffff" />
                            </div>

                           
                        </fieldset>
                    </div>

                        <asp:Button ID="btnAddValue" runat="server" Text="ثبت" CssClass="Submit" OnClick="btnAddValue_Click" ValidationGroup="a" />
                    </div>
                </div>
              
                

                
            </ContentTemplate>
            <Triggers>
                <asp:PostBackTrigger ControlID="btnAddValue" />

            </Triggers>
        </asp:UpdatePanel>
    </form>
</body>
</html>
