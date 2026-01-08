<%@ Page Language="C#" AutoEventWireup="true" CodeFile="TempOrderDelete.aspx.cs" Inherits="Admin_TempOrderDelete" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>  
     <script src="../Themes/Admintheme/Js/jquery.min.js"></script> 
    <script type="text/javascript">

     function SuccessSubmit() {
                window.top.window.RefreshPage();
            }
        </script>
</head>
<body>
    <form id="form1" runat="server">
    <div>
     <table class="Search" style="float:right; direction:rtl;">   
                <tr>
                    <td>
                         از تاریخ :
                    </td>
                    <td>
                        <asp:TextBox ID="txtStartDate" Lang="fa" Style="width: 200px" runat="server"></asp:TextBox>
                         <asp:RequiredFieldValidator runat="server" ID="RequiredFieldValidator1" ControlToValidate="txtStartDate" ForeColor="Red" Display="Dynamic" ErrorMessage="*"></asp:RequiredFieldValidator>
                  
                    </td>
                </tr>
                <tr>
                    <td>
                         تا تاریخ :
                    </td>
                    <td>
                        <asp:TextBox ID="txtEndDate" Lang="fa" Style="width: 200px" runat="server"></asp:TextBox>
                        <asp:RequiredFieldValidator runat="server" ID="rq" ControlToValidate="txtEndDate" ForeColor="Red" Display="Dynamic" ErrorMessage="*"></asp:RequiredFieldValidator>
                    </td>
                </tr>
                <tr>
                    <td colspan="4">
                        <asp:Button ID="btnDelete" CssClass="Submit" runat="server" Text="حذف" OnClick="btnDelete_Click" />
                    </td>
                </tr>
     </table>
    </div>
    </form>
       
        <link href="../Themes/Admintheme/Module/jquery-ui-1.9.1.custom.css" rel="stylesheet"  type="text/css" />
        <link href="../Themes/Admintheme/Styles/Grid.css" rel="stylesheet" type="text/css" />
       
        <script src="../Themes/Public/Paging/datepicker/Js/jquery.ui.core.js"></script>
        <script src="../Themes/Public/Paging/datepicker/Js/jquery.ui.datepicker-cc.js"></script>
        <script src="../Themes/Public/Paging/datepicker/Js/calendar.js"></script>
        <script src="../Themes/Public/Paging/datepicker/Js/jquery.ui.datepicker-cc-fa.js"></script>

        <script type="text/javascript">
            $.datepicker.setDefaults($.datepicker.regional['fa']);
            $(function () {
                // حالت پیشفرض
                $('#<%=txtStartDate.ClientID %>').datepicker({
                    dateFormat: 'yy/mm/dd',
                });
            });
            $.datepicker.setDefaults($.datepicker.regional['fa']);
            $(function () {
                $('#<%=txtEndDate.ClientID %>').datepicker({
                    dateFormat: 'yy/mm/dd',
                });
            });

            function SuccessSubmit() {
                window.top.window.RefreshPage();
            }
        </script>


</body>
</html>
