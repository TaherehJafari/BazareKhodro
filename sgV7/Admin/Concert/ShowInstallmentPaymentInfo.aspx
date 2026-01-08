<%@ Page Language="C#" Culture="en-US" UICulture="en-US" AutoEventWireup="true" CodeFile="ShowInstallmentPaymentInfo.aspx.cs" Inherits="Admin_Concert_ShowInstallmentPaymentInfo" %>

<%@ Register Assembly="TimePicker" Namespace="MKB.TimePicker" TagPrefix="cc1" %>
<%@ Register Assembly="Heidarpour.WebControlUI" Namespace="Heidarpour.WebControlUI" TagPrefix="rhp" %>
<%@ Register Assembly="HRaz.MessageBox" Namespace="HRaz.MessageBox" TagPrefix="MSG" %>
<%@ Register Assembly="DevExpress.Web.ASPxHtmlEditor.v15.2, Version=15.2.4.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web.ASPxHtmlEditor" TagPrefix="dx" %>
<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.4.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web" TagPrefix="dx" %>
<%@ Register Assembly="DevExpress.Web.ASPxSpellChecker.v15.2, Version=15.2.4.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web.ASPxSpellChecker" TagPrefix="dx" %>
<%@ Register Assembly="DevExpress.Web.ASPxSpellChecker.v15.2" Namespace="DevExpress.Web.ASPxSpellChecker" TagPrefix="dx" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<!DOCTYPE html>


<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
   
    <link href="../../Themes/Public/bootsnav-master/css/bootstrap.min.css" rel="stylesheet" />
    <script src="../../Themes/Admin/Js/jquery.min.js"></script>
   
    <script type="text/javascript">
        function SuccessSubmit(Msg) {
            alert(Msg);
            window.top.window.RefreshPage();
        }

        function fail(Msg) {
            alert(Msg);
        }
    </script>
    <style>
        th {text-align:center !important;
        }
    </style>

    
</head>
<body>
    <form id="form1" runat="server">
        <asp:ScriptManager ID="ScriptManager1" runat="server">
        </asp:ScriptManager>

        <asp:UpdatePanel ID="update" runat="server">
           
            <ContentTemplate>
                <div class="row form-control" style="direction:rtl;margin-left:0 !important;margin-right:0 !important;background-color: #e1e0e3;border-radius: 5px;margin-top:5px;">
                    <p>مشاهده اطلاعات چک های پرداختی </p>
                    <br />
                 <asp:GridView ID="grdInfo" runat="server"  AllowPaging="True"
                        PagerSettings-Visible="false" Width="100%"  AutoGenerateColumns="False"
                        DataKeyNames="Id" EmptyDataText="رکوردی برای نمایش وجود ندارد" HorizontalAlign="Center" CellPadding="4" ForeColor="#333333" GridLines="None">
                        <AlternatingRowStyle BackColor="White" ForeColor="#284775" />
                        <Columns>
                            <asp:BoundField DataField="RowNumber" HeaderText="ردیف" SortExpression="RowNumber" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center" >
                            <HeaderStyle HorizontalAlign="Center" />
                            <ItemStyle HorizontalAlign="Center" />
                            </asp:BoundField>
                            <asp:BoundField DataField="CheckNumber" HeaderText="شماره چک"  HeaderStyle-HorizontalAlign="Center">
                            <HeaderStyle HorizontalAlign="Center" />
                            </asp:BoundField>
                            <asp:BoundField DataField="CheckPrice" HeaderText="مبلغ چک" HeaderStyle-HorizontalAlign="Center" >
                            <HeaderStyle HorizontalAlign="Center" />
                            </asp:BoundField>
                            <asp:BoundField DataField="CheckBank" HeaderText="بانک صادر کننده"  HeaderStyle-HorizontalAlign="Center">
                             <HeaderStyle HorizontalAlign="Center" />
                            </asp:BoundField>
                             <asp:TemplateField  HeaderText="تاریخ چک " HeaderStyle-HorizontalAlign="Center">
                                <ItemTemplate>
                                    <asp:Label ID="lblDate" runat="server" Text='<%#GetDate(Eval("CheckDate").ToString())%>' ></asp:Label>
                                   
                                </ItemTemplate>
                              
                                 <HeaderStyle HorizontalAlign="Center" />
                              
                            </asp:TemplateField>
            
                        </Columns>
                        <EditRowStyle BackColor="#999999" />
                        <EmptyDataTemplate>
                            تاکنون هیچ اطلاعاتی ثبت نشده است
                        </EmptyDataTemplate>
                       
                        <FooterStyle BackColor="#5D7B9D" Font-Bold="True" ForeColor="White" />
                       
                        <HeaderStyle HorizontalAlign="Center" VerticalAlign="Middle" BackColor="#5D7B9D" Font-Bold="True" ForeColor="White" />
                        <PagerSettings Visible="False" />
                        <PagerStyle BackColor="#284775" ForeColor="White" HorizontalAlign="Center" />
                        <RowStyle HorizontalAlign="Center" VerticalAlign="Middle" BackColor="#F7F6F3" ForeColor="#333333" />
                       
                        <SelectedRowStyle BackColor="#E2DED6" Font-Bold="True" ForeColor="#333333" />
                        <SortedAscendingCellStyle BackColor="#E9E7E2" />
                        <SortedAscendingHeaderStyle BackColor="#506C8C" />
                        <SortedDescendingCellStyle BackColor="#FFFDF8" />
                        <SortedDescendingHeaderStyle BackColor="#6F8DAE" />
                       
                    </asp:GridView>
              
                </div>
            </ContentTemplate>
        </asp:UpdatePanel>
      

    </form>
</body>
</html>
