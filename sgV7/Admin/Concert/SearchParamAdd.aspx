<%@ Page Language="C#" AutoEventWireup="true" CodeFile="SearchParamAdd.aspx.cs" Inherits="Admin_Concert_SearchParamAdd" %>

<%@ Register Assembly="DevExpress.Web.ASPxTreeList.v15.2, Version=15.2.4.0, Culture=neutral,PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web.ASPxTreeList" TagPrefix="dx" %>
<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.4.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dx" %>


<%@ Register Assembly="DevExpress.Web.ASPxTreeList.v15.2" Namespace="DevExpress.Web.ASPxTreeList" TagPrefix="dx" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">

    <link href="../../Themes/Admintheme/Styles/Grid.css" rel="stylesheet" />
    <script src="../../Themes/Admintheme/Js/jquery.min.js"></script>
    <script src="../../Themes/Admintheme/Js/jquery.blockUI.js"></script>


    <title></title>

    <script type="text/javascript">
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
        <asp:UpdatePanel ID="UpdatePanel" runat="server" UpdateMode="Conditional">
            <ContentTemplate>
               
                    <div style="direction:rtl">
                        
                            <div class="Label">عنوان پارامتر</div>
                            <asp:TextBox runat="server" ID="txtTitle" Width="400px" Style="font-family: Tahoma; border: 1px solid #000000;" ToolTip="" />
                            <asp:RequiredFieldValidator runat="server" ForeColor="Red" ClientIDMode="Static" ID="vldRqTitle" Display="Dynamic" ControlToValidate="txtTitle" ErrorMessage="*"></asp:RequiredFieldValidator>
                        
                    </div>
                    <br />
                    <asp:Panel ID="Panel4" GroupingText="انتخاب پنل جستجو" Style="direction: rtl; float: right; width: 69%;padding-top: 12px;" CssClass="selectm" runat="server">
                        <asp:CheckBoxList ID="chlSearchPanel" runat="server"   Width="450" RepeatColumns="3" RepeatLayout="Table" AutoPostBack="true">

                        </asp:CheckBoxList>
                        
                    </asp:Panel>
                     <asp:Panel ID="Panel1" GroupingText="کاربرد" Style="direction: rtl; float: right; width: 69%;padding-top: 12px;" CssClass="selectm" runat="server">
                        <asp:RadioButtonList ID="rbUsedFor" runat="server" RepeatDirection="Horizontal">
                                <asp:ListItem Value="0">سالن های وزرشی و اجتماعات</asp:ListItem>
                                <asp:ListItem Value="1">کنسرت ، تئاتر و استخر</asp:ListItem>

                            </asp:RadioButtonList>
                        
                    </asp:Panel>
                <div style="padding-top: 172px;"> 
                      <asp:Button ID="btnSubmit" runat="server" Text="ثبت" CssClass="Submit" OnClick="btnSubmit_Click" />
                </div>
                 
              
            </ContentTemplate>
            <Triggers>
                <asp:PostBackTrigger ControlID="btnSubmit" />
            </Triggers>
        </asp:UpdatePanel>
    </form>
</body>
</html>
