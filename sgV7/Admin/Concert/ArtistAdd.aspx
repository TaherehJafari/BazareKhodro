<%@ Page Language="C#" AutoEventWireup="true" CodeFile="ArtistAdd.aspx.cs" Inherits="Admin_Concert_ArtistAdd" %>
<%@ Register Src="~/Admin/Pager.ascx" TagPrefix="custom" TagName="Pager" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <link href="~/Themes/Admin/Styles/Grid.css" rel="stylesheet" />
    <script src="../../Themes/Admin/Js/jquery.min.js"></script>
    <script src="../../Themes/Admin/Js/jquery.blockUI.js"></script>
    <link href="../../Themes/Admin/Styles/FullStyle.css" rel="stylesheet" />
    <script src="../../Themes/Admin/Js/Grid.js"></script>

    <script type="text/javascript">
        function SuccessSubmit() {
            window.top.window.RefreshPage();
        }

        function fail(Msg) {
            //success(Msg);
            alert(Msg);
        }
        function SelectAllCheckboxes(chk) {
            $('#<%=grvExistArtist.ClientID %>').find("input:checkbox[Id*=chbDelete]").each(function () {
            
                 if (this != chk) {
                     this.checked = chk.checked;
                 }
             });
         }



        function DeleteAll(chk) {
           
            var isSelected = 0;
            alert($('.grvExistArtist').length)
            document.getElementsByClassName('grvExistArtist').find("input:checkbox[Id*=chbDelete]").each(function () {
                if (this.checked == true) {
                    isSelected = 1;
                }
            });
            if (isSelected == 0) {
                alert('هیچ سطری انتخاب نشده است ');
                return false;
            }
            else {
                if (confirm('آیا برای حذف مطمئن هستید؟') == true)
                    return true;
                else
                    return false;

            }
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
        <div style="direction: rtl">
            <asp:ScriptManager ID="ScriptManager1" runat="server">
            </asp:ScriptManager>
            <asp:UpdatePanel ID="UpdatePanel" runat="server" UpdateMode="Conditional">
                <ContentTemplate>
                    <div class="Clear">

                        <div class="divRight" style="direction: rtl; width: 100%">
                            <div id="divSelect" runat="server">
                                <asp:RadioButtonList ID="rdKind" AutoPostBack="true" Width="100%"
                                    RepeatColumns="10" RepeatDirection="Vertical" RepeatLayout="Table"
                                    runat="server" OnSelectedIndexChanged="rdKind_SelectedIndexChanged">
                                    <asp:ListItem Value="0" Selected="True">ثبت نوازنده جدید</asp:ListItem>
                                    <asp:ListItem Value="1">انتخاب نوازنده موجود</asp:ListItem>
                                </asp:RadioButtonList>
                                <hr />
                            </div>
                        </div>
                    </div>
                    <asp:HiddenField ID="hfImagename" runat="server" />
                    <div class="DivFieldsContainerSection">
                        <div class="Clear">
                            <div class="divRight" style="width: 600px">
                                <div id="divNew" runat="server">
                                    <div class="DivFieldSection">
                                        <div class="Label">نام :</div>
                                        <asp:TextBox runat="server" ID="txtName" Width="400px" Style="font-family: Tahoma; border: 1px solid #000000;" ToolTip="" />
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" Display="Dynamic" ForeColor="Red" ErrorMessage="*" ControlToValidate="txtName" ValidationGroup="btnsubmit"></asp:RequiredFieldValidator>
                                    </div>
                                    <br />
                                    <div class="DivFieldSection">
                                        <div class="Label">نام خانوادگی :</div>
                                        <asp:TextBox runat="server" ID="txtFamily" Width="400px" Style="font-family: Tahoma; border: 1px solid #000000;" ToolTip="" />
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" Display="Dynamic" ForeColor="Red" ErrorMessage="*" ControlToValidate="txtFamily" ValidationGroup="btnsubmit"></asp:RequiredFieldValidator>
                                    </div>
                                    <br />
                                    <div class="DivFieldSection">
                                        <div class="Label">آدرس وب سایت :</div>
                                        <asp:TextBox runat="server" ID="txtWebAddress" Width="400px" Style="font-family: Tahoma; border: 1px solid #000000;" ToolTip="" />

                                    </div>
                                    <br />
                                    <div class="DivFieldSection">
                                        <div class="Label">توضیحات :</div>
                                        <asp:TextBox runat="server" TextMode="MultiLine" ID="txtDescription" Width="400px" Style="font-family: Tahoma; border: 1px solid #000000;" ToolTip="" />

                                    </div>
                                    <br />
                                    <div class="DivFieldSection">
                                        <div class="Label">تصویر: </div>
                                        <asp:FileUpload ID="FileUpload" runat="server" />
                                        <asp:Image ID="ArtistImage" Visible="false" runat="server" Width="50px" />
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
                                    <div id="divRole" runat="server">
                                        <h3>تعیین نقش نوازنده</h3>
                                        <div class="DivFieldSection">
                                            <div class="Label">نقش انتخابی :</div>
                                            <asp:DropDownList ID="drpRoleArtist" runat="server"></asp:DropDownList>

                                        </div>

                                    </div>
                                </div>
                                <div id="divExist" runat="server">
                                    <asp:GridView ID="grvExistArtist" CssClass="grvExistArtist" runat="server" EmptyDataText="جایگاهی برای نمایش وجود ندارد" AutoGenerateColumns="False" CellPadding="4" ForeColor="#333333" GridLines="None" Width="100%" OnRowDataBound="OnRowDataBound">
                                        <AlternatingRowStyle BackColor="White" ForeColor="#284775" />
                                        <Columns>
                                            <asp:TemplateField ItemStyle-Width="6%">
                                                <HeaderTemplate>
                                                    <table cellpadding="0" cellspacing="0" style="width: 100%">
                                                        <tr>
                                                            <td>
                                                                <asp:CheckBox ID="chbSelectAll" onclick="javascript:SelectAllCheckboxes(this);" runat="server" />
                                                            </td>
                                                            <td>
                                                               
                                                            </td>
                                                        </tr>
                                                    </table>
                                                </HeaderTemplate>
                                                <ItemTemplate>
                                                    <asp:CheckBox ID="chbDelete" runat="server" />
                                                    <asp:Label ID="lblArtistId" runat="server" Visible="false" Text='<%# Eval("ArtistId").ToString() %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:BoundField DataField="Name" HeaderText="نام" SortExpression="Name">
                                                <ItemStyle HorizontalAlign="Center" />
                                            </asp:BoundField>
                                            <asp:BoundField DataField="Family" HeaderText="نام خانوادگی" SortExpression="Family">
                                                <ItemStyle HorizontalAlign="Center" />
                                            </asp:BoundField>

                                            <asp:TemplateField HeaderText="نقش">
                                                <ItemTemplate>
                                                    <asp:DropDownList ID="drpRole" Width="100px" CssClass="textboxx" runat="server">
                                                    </asp:DropDownList>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                        </Columns>
                                        <EmptyDataTemplate>اطلاعاتی موجود نیست</EmptyDataTemplate>
                                        <EditRowStyle BackColor="#999999" />
                                        <FooterStyle BackColor="#5D7B9D" Font-Bold="True" ForeColor="White" />
                                        <HeaderStyle BackColor="#5D7B9D" Font-Bold="True" ForeColor="White" />
                                        <PagerStyle BackColor="#284775" ForeColor="White" HorizontalAlign="Center" />
                                        <RowStyle BackColor="#F7F6F3" ForeColor="#333333" />
                                        <SelectedRowStyle BackColor="#E2DED6" Font-Bold="True" ForeColor="#333333" />
                                        <SortedAscendingCellStyle BackColor="#E9E7E2" />
                                        <SortedAscendingHeaderStyle BackColor="#506C8C" />
                                        <SortedDescendingCellStyle BackColor="#FFFDF8" />
                                        <SortedDescendingHeaderStyle BackColor="#6F8DAE" />
                                    </asp:GridView>
                                    <div class="footer-data">
                                        <asp:PlaceHolder ID="Pg" runat="server">
                                            <custom:pager id="custPager" runat="server" onpagechanged="custPager_PageChanged" />
                                        </asp:PlaceHolder>
                                    </div>
                                </div>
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
