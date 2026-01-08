<%@ Page Language="C#" AutoEventWireup="true" CodeFile="AddBlock.aspx.cs" Inherits="Admin_Concert_AddBlock" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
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
                                    <div class="Label">عنوان جایگاه :</div>
                                    <asp:TextBox runat="server" ID="txtName" Width="400px" Style="font-family: Tahoma; border: 1px solid #000000;" ToolTip="" />
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" Display="Dynamic" ForeColor="Red" ErrorMessage="*" ControlToValidate="txtName" ValidationGroup="btnsubmit"></asp:RequiredFieldValidator>
                                </div>
                                <br />
                                <div class="DivFieldSection">
                                    <div class="Label">جهت چیدمان صندلی  :</div>
                                    <asp:DropDownList ID="drpDirection" runat="server"></asp:DropDownList>
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" Display="Dynamic" ForeColor="Red" ErrorMessage="*" ControlToValidate="drpDirection" ValidationGroup="btnsubmit"></asp:RequiredFieldValidator>
                                    <br />
                                    <asp:Label ID="lblNotification" runat="server" Font-Size="10pt" ForeColor="#CC0066" Text="در صورت تعیین چیدمان صندلی های سالن ،جهت چیدمان صندلی ها قابل ویرایش نمی باشد" Visible="False"></asp:Label>
                                </div>
                                <br />
                                <div class="DivFieldSection">
                                    <div class="Label">موقعیت جایگاه  :</div>
                                    <asp:DropDownList ID="drpPosition" runat="server"></asp:DropDownList>
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator4" runat="server" Display="Dynamic" ForeColor="Red" ErrorMessage="*" ControlToValidate="drpPosition" ValidationGroup="btnsubmit"></asp:RequiredFieldValidator>
                                    <br />
                                  
                                </div>
                                <br />
                                <div class="DivFieldSection">
                                    <div class="Label">ترتیب قرارگیری جایگاه :</div>
                                    <asp:TextBox runat="server" ID="txtOrder" Width="400px" onkeypress="return IsNumber(event);" Style="font-family: Tahoma; border: 1px solid #000000;" ToolTip="" />
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" Display="Dynamic" ForeColor="Red" ErrorMessage="*" ControlToValidate="txtOrder" ValidationGroup="btnsubmit"></asp:RequiredFieldValidator>
                                </div>

                                <br />
                              
                                <div class="DivFieldSection">
                                    <div class="Label">توضیحات :</div>
                                    <asp:TextBox ID="txtDescription" Width="400px" Style="font-family: Tahoma; border: 1px solid #000000;" TextMode="MultiLine" runat="server"></asp:TextBox>

                                </div>
                                  <div class="DivFieldSection">
                                    <div class="Label">تصویر جایگاه :</div>
                                    <asp:FileUpload ID="FileUpload" runat="server" />
                                    <asp:Image ID="BlockImage" Visible="false"  runat="server" />
                                </div>
                                <div class="DivFieldSection" style="direction: rtl" runat="server" id="SizeImage">
                                    سایز عکس 
                                   عرض: <asp:Label ID="lblSizeImageW" runat="server" Style="direction: rtl"></asp:Label>px
                                    طول:<asp:Label ID="lblSizeImageH" runat="server" Style="direction: rtl"></asp:Label>px باشد    
                                    <asp:Label ID="lblSizeImageSmall" runat="server" Style="direction: rtl"></asp:Label>
                                    <asp:HiddenField runat="server" ID="hfColor" Value="#ffffff" />
                                </div>
                                <br />
                                 <div class="DivFieldSection">
                                        <div class="Label">فعال :</div>
                                       <asp:CheckBox ID="chActive" runat="server" Checked="True"></asp:CheckBox>
                                        
                                    </div>
                                 <br />
                                <%-- <div class="DivFieldSection" id="divChairCount" runat="server" visible="false">
                                        <div class="Label">ظرفیت جایگاه :</div>
                                     <asp:TextBox ID="txtChairCount" onkeypress="return IsNumber(event);" runat="server"></asp:TextBox>
                                        
                                    </div>--%>

                            </div>
                        </div>


                        <br />
                        <div id="Div3" class="DivFieldSection">
                            <asp:Button ID="btnSubmit" runat="server" ValidationGroup="btnsubmit" Text="ثبت" CssClass="Submit" OnClick="btnSubmit_Click" />
                             <asp:Button ID="btnDeleteImage" runat="server" Text="حذف عکس" CssClass="Submit" Visible="false"
                            OnClick="btnDeleteImage_Click1" />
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
