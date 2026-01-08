<%@ Page Title="" Language="C#" AutoEventWireup="true" CodeFile="SiteMapSetting.aspx.cs" Inherits="Admin_SiteMapSetting" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <link href="../Themes/Public/bootstrap/css/bootstrap.min.css" rel="stylesheet" />
    <link href="../Themes/Public/bootstrap/css/bootstrap.rtl.min.css" rel="stylesheet" />
    <script type="text/javascript">
        function ErrMsg(msg)
        {
            alert(msg);
        }
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div style="float: right; width: 100%; color: #fff;">
        <asp:Repeater ID="rptSetting" runat="server" OnItemDataBound="rptSetting_ItemDataBound">
            <ItemTemplate>
                <asp:HiddenField runat="server" ID="hfValue" Value='<%#Eval("Value")%>'></asp:HiddenField>
                <asp:HiddenField runat="server" ID="hfId" Value='<%#Eval("Id")%>'></asp:HiddenField>
                <asp:HiddenField runat="server" ID="hfValue1" Value='<%#Eval("Value1")%>'></asp:HiddenField>
                <asp:HiddenField runat="server" ID="hfFrequency" Value='<%#Eval("Frequency")%>'></asp:HiddenField>
                <asp:HiddenField runat="server" ID="hfPriority" Value='<%#Eval("Periority")%>'></asp:HiddenField>

                <div style="float:right;text-align:right" class="col-sm-4 col-md-4">
                    <asp:CheckBox ID="chk" runat="server" Checked='<%# Convert.ToBoolean(Eval("IsChecked"))%>' />
                    <asp:Label runat="server" ID="lblTitle" Text='<%#Eval("Name")%>'></asp:Label>
                </div>
                <div class="col-sm-4 col-md-4">
                    فرکانس تغییر :
                    <asp:DropDownList ID="ddlFrequency" ForeColor="Black" runat="server" Width="100px">
                        <asp:ListItem Text="روزانه" Value="Daily"></asp:ListItem>
                        <asp:ListItem Text="هفتگی" Value="Weekly"></asp:ListItem>
                        <asp:ListItem Text="ماهانه" Value="Monthly"></asp:ListItem>
                        <asp:ListItem Text="سالانه" Value="Yearly"></asp:ListItem>
                    </asp:DropDownList>
                </div>
                <div class="col-sm-4 col-md-4">
                    اولویت : 
                    <asp:DropDownList ID="ddlpriority" ForeColor="Black" runat="server" Width="100px">
                        <asp:ListItem Text="0.1" Value="0.1"></asp:ListItem>
                        <asp:ListItem Text="0.2" Value="0.2"></asp:ListItem>
                        <asp:ListItem Text="0.3" Value="0.3"></asp:ListItem>
                        <asp:ListItem Text="0.4" Value="0.4"></asp:ListItem>
                        <asp:ListItem Text="0.5" Value="0.5"></asp:ListItem>
                        <asp:ListItem Text="0.6" Value="0.6"></asp:ListItem>
                        <asp:ListItem Text="0.7" Value="0.7"></asp:ListItem>
                        <asp:ListItem Text="0.8" Value="0.8"></asp:ListItem>
                        <asp:ListItem Text="0.9" Value="0.9"></asp:ListItem>
                        <asp:ListItem Text="1" Value="1"></asp:ListItem>
                    </asp:DropDownList>
                </div>
                <br />
            </ItemTemplate>
        </asp:Repeater>

        <asp:Button ID="btnSubmit" runat="server" Text="فعال سازی / غیر فعال سازی" CssClass="Submit" OnClick="btnSubmit_Click" />
    </div>
</asp:Content>

