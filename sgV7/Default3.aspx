<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Default3.aspx.cs" Inherits="Default3" %>
<%@ Register Assembly="Heidarpour.WebControlUI" Namespace="Heidarpour.WebControlUI" TagPrefix="rhp" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body style="background-color:yellow">
    <form id="form1" runat="server">
        <div>
            <asp:TextBox ID="TextBox1" runat="server"></asp:TextBox>
            <asp:Button ID="Button1" runat="server" Text="Button" OnClick="Button1_Click" />
               <rhp:DatePicker ID="ExpireDate"  CalendarType="Gregorian" lang="en-us" TabIndex="1" runat="server" DatePersian="" LabelText=""
                                      MaxLength="10" placeholder="آیکون را کلیک نمایید" ShowOthers="False"
                                        ShowWeekNumbers="False" ToolTip="برای انتخاب روی آیکون کلیک نمایید"></rhp:DatePicker>


            
        </div>
    </form>
</body>
</html>
