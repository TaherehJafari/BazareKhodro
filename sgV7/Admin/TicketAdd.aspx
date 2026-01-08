<%@ Page Language="C#" AutoEventWireup="true" CodeFile="TicketAdd.aspx.cs" Inherits="Admin_TicketAdd" %>
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">

<link href="../Themes/Admin/Styles/Grid.css" rel="stylesheet" />
<script src="../Themes/Admin/Js/jquery.min.js"></script>
<script src="../Themes/Admin/Js/jquery.blockUI.js"></script>
<link href="../Themes/Public/css/Ticket.css" rel="stylesheet" />
    <title></title>
        
    <script type="text/javascript" >
        function SuccessSubmit() {
            window.top.window.RefreshPage();
        }

        function fail(Msg) {
            success(Msg);
        }
    </script>
</head>
<body>
    <form id="form1" runat="server">
    <asp:ScriptManager ID="ScriptManager1" runat="server">
</asp:ScriptManager>
        <div id="divTicketAdd">
    <table style="width:100%;float:right;direction:rtl">
        <tr>

            <td>
<asp:Label ID="Label1" runat="server" Text="نام"></asp:Label>
            </td>
            <td>
<asp:TextBox ID="txtName" runat="server" Enabled="false"></asp:TextBox>
                 </td>

        </tr>

           <tr>
            <td>
<asp:Label ID="Label2" runat="server" Text="موضوع"></asp:Label>
            </td><td>
<asp:TextBox ID="txtsubject" runat="server"></asp:TextBox>
                 </td>
           </tr>

           <tr>

            <td>
<asp:Label ID="Label3" runat="server" Text="عنوان"></asp:Label>
            </td><td>
     <asp:DropDownList ID="drpTitle" runat="server"></asp:DropDownList>
                 </td></tr>

           <tr>

            <td>
<asp:Label ID="Label4" runat="server" Text="الویت"></asp:Label>
            </td><td>
                <asp:DropDownList ID="drpPriority" runat="server"></asp:DropDownList>
               
                 </td></tr>

           <tr>

            <td>
<asp:Label ID="Label5" runat="server" Text="پیام"></asp:Label>
            </td><td>
<asp:TextBox ID="txtContent" runat="server" TextMode="MultiLine"></asp:TextBox>
                 </td></tr>
         <tr><td>
                        <%--<asp:HiddenField ID="hfImagename" runat="server" /> 
             <asp:HiddenField ID="hfuploadId" runat="server" />--%>
          <div  class="Label">فایل: </div></td>
                    <td>
          <asp:FileUpload ID="FileUpload" runat="server" />
   
        </td> </tr>
                 
          <tr><td>
        <div  class="Label">نام فایل</div></td>
              <td>
        <asp:TextBox runat="server" ID="txtTitleFileUpload"  Width="400px" style="font-family:Tahoma; border:1px solid #000000;" ToolTip="" />
      </td> </tr>
      
        <tr><td></td>
            <td>
                <asp:Button runat="server" ID="btnsubmit" Font-Names="Tahoma" 
                Text="ثبت" onclick="btnSubmit_Click" CssClass="but1" />
            </td>
        </tr>
          
    </table>
</div>
 </form>
</body>
</html>