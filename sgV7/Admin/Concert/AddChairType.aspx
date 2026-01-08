<%@ Page Language="C#" AutoEventWireup="true" CodeFile="AddChairType.aspx.cs" Inherits="Admin_Concert_AddChairType" %>


<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>

    <link href="../../Themes/Admin/Styles/FullStyle.css" rel="stylesheet" />
    <link href="../../Themes/Admin/Styles/Grid.css" rel="stylesheet" />
    <link href="/Themes/Public/bootstrap/css/bootstrap.rtl.min.css" rel="stylesheet" />
    <script src="../../Themes/Admin/Js/jquery.blockUI.js"></script>
    <script src="../../Themes/Admin/Js/jquery.min.js"></script>
    <script src="../../Themes/Admin/Js/Grid.js"></script>
    <link href="../../Themes/Admin/Styles/FullStyle.css" rel="stylesheet" />
    <style>
        .drpColor{
                width: 188px;
                margin-bottom:10px;
        }
        .drpColor option{
            font-size:15px!important;
        }
        .textboxx{
            margin-bottom:10px;
        }
    </style>
   
    <script type="text/javascript">
        function SuccessSubmit() {

            window.top.window.RefreshPage();
        }

        function fail(Msg) {
            success(Msg);
        }
    </script>
    <script>
                 $(function () {
                     $(".imageconverter").each(function () {
                         $(this).html('<img src="' + $(this).text() + '">');
                     });
                 });
             </script>

</head>
<body>
      <link href='<%=ResolveUrl("../../Themes/Concert/css/"+CssName)%>' rel="stylesheet" />
    <form id="form1" runat="server">
        <div style="direction: rtl;padding:0 15px">
            <asp:ScriptManager ID="ScriptManager1" runat="server">
            </asp:ScriptManager>
            <asp:UpdatePanel ID="UpdatePanel" runat="server" UpdateMode="Conditional">
                <ContentTemplate>
                    <h2>ثبت انواع نرخ</h2>
                    <table>

                        <tr>
                            <td class="auto-style1">
                                <asp:Label ID="Label3" runat="server" Text=" نوع نرخ : "></asp:Label>
                            </td>
                            <td class="auto-style2">
                                <asp:TextBox ID="tbTyp" runat="server" CssClass="textboxx" Lang="fa-IR" placeholder="معمولی/ویژه"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="tbTyp" ErrorMessage="*" ForeColor="#CC0066" ValidationGroup="chairType"></asp:RequiredFieldValidator>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="Label1" runat="server" Text="  عنوان نمایشی نوع نرخ : "></asp:Label>
                            </td>
                            <td>
                                <asp:TextBox ID="tbCaption" runat="server" placeholder="عنوان نمایشی"
                                    CssClass="textboxx"></asp:TextBox>
                                                         </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="Label4" runat="server" Text="  نرخ  : "></asp:Label>
                            </td>
                            <td>
                                <asp:TextBox ID="tbPrice" runat="server" onkeypress="return IsNumber(event);" 
                                    CssClass="textboxx"></asp:TextBox>
                                 <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ControlToValidate="tbPrice" ErrorMessage="*" ForeColor="#CC0066" ValidationGroup="chairType"></asp:RequiredFieldValidator>
                            </td>
                        </tr>
                        <tr>
                            <td>رنگ مورد نظر :
                            </td>
                            <td>&nbsp;<asp:DropDownList ID="drpColor" class="drpColor"   runat="server" OnSelectedIndexChanged="drpColor_SelectedIndexChanged">
                                
                           
                            </asp:DropDownList>
                              
                               
                            </td>
                        </tr>
                        <tr>
                            <td>قابل خرید توسط مشتری :
                            </td>
                            <td>

                                <asp:CheckBox ID="chIsForSell" runat="server" />
                                <br />

                            </td>
                        </tr>
                       
                        <tr>
                            <td>&nbsp;
                            </td>
                            <td class="style3" align="right">
                                <br />
                                <asp:LinkButton ID="btnInsertType" runat="server" CssClass="btn btn-primary" OnClick="btnInsertType_Click" ValidationGroup="chairType">ثبت نرخ</asp:LinkButton>
                                &nbsp;
                                        <asp:Button ID="Button2" runat="server" Style="display: none;" Text="" />
                                &nbsp;
                                        <asp:Label ID="lbltyp" runat="server" Visible="False"></asp:Label>
                                <br />
                            </td>
                            <td align="left">&nbsp;
                            </td>
                        </tr>


                    </table>
                </ContentTemplate>

            </asp:UpdatePanel>
        </div>
    </form>
</body>
</html>
