<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Permissions.aspx.cs" Inherits="Admin_Permissions" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <link href="../Themes/Admin/Styles/Grid.css" rel="stylesheet" />
    <script src="../Themes/Admin/Js/jquery.min.js"></script>
    <script src="../Themes/Admin/Js/jquery.blockUI.js"></script>
     <link href="../Themes/Admintheme/Styles/bootstrap.css" rel="stylesheet" type="text/css" />


    <script type="text/javascript">
        function SuccessSubmit() {
            window.top.window.RefreshPage();
        }

        function fail(Msg) {
            success(Msg);
        }
    </script>
    <script src="../Themes/Admintheme/Js/Grid.js" type="text/javascript"></script>
</head>
<body>
    <form id="form1" runat="server">
        <asp:ScriptManager ID="ScriptManager1" runat="server">
        </asp:ScriptManager>
         <asp:UpdatePanel ID="UpdatePanel" runat="server" UpdateMode="Conditional"  >
        <contenttemplate>
        <div dir="rtl">

            <asp:TreeView ID="tvPermission" runat="server" ShowCheckBoxes="All" OnTreeNodeCheckChanged="tvPermission_TreeNodeCheckChanged">
            </asp:TreeView>
            <br />
            <asp:LinkButton ID="btnInsPermission" CssClass="btn btn-primary" runat="server" OnClick="btnInsPermission_Click">ثبت دسترسی</asp:LinkButton>
            <script src="../Themes/Admin/Js/jquery.min.js"></script>
         <%--   <script type="text/javascript">
                $(function () {
                    $("[id*=tvPermission] input[type=checkbox]").bind("click", function () {
                        var table = $(this).closest("table");
                        if (table.next().length > 0 && table.next()[0].tagName == "DIV") {
                            //Is Parent CheckBox
                            var childDiv = table.next();
                            var isChecked = $(this).is(":checked");
                            $("input[type=checkbox]", childDiv).each(function () {
                                if (isChecked) {
                                    $(this).attr("checked", "checked");
                                } else {
                                    $(this).removeAttr("checked");
                                }
                            });
                        } else {
                            //Is Child CheckBox
                            var parentDIV = $(this).closest("DIV");
                            if ($("input[type=checkbox]", parentDIV).length == $("input[type=checkbox]:checked", parentDIV).length) {
                                $("input[type=checkbox]", parentDIV.prev()).attr("checked", "checked");
                            } else {
                                $("input[type=checkbox]", parentDIV.prev()).removeAttr("checked");
                            }
                        }
                    });
                })

            </script>--%>
        </div>
            </contenttemplate>
          <Triggers>
        <asp:PostBackTrigger ControlID = "btnInsPermission"/>
    </Triggers>
       </asp:UpdatePanel>
    </form>
</body>
</html>
