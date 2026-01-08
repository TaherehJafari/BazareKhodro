<%@ Page Language="C#" AutoEventWireup="true" CodeFile="OrderFormListEdit.aspx.cs" Inherits="Admin_OrderFormListEdit" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <script src="../Themes/Public/Paging/datepicker/Js/jquery.ui.core.js"></script>
    <script src="../Themes/Public/Paging/datepicker/Js/jquery.ui.datepicker-cc.js"></script>
    <script src="../Themes/Public/Paging/datepicker/Js/calendar.js"></script>
    <script src="../Themes/Public/Paging/datepicker/Js/jquery.ui.datepicker-cc-fa.js"></script>

    <script src="../Themes/Admintheme/Js/jquery.min.js"></script>
    <script src="../Themes/Admintheme/Js/jquery.blockUI.js"></script>

    <script type="text/javascript">
   
        function SuccessSubmit() {
            window.top.window.RefreshPage();
        }
        
        function fail(Msg) {
            alert(Msg);
        }

        $.datepicker.setDefaults($.datepicker.regional['fa']);
            $(function () {
                // حالت پیشفرض
                $('#<%=txtDate.ClientID %>').datepicker({
            dateFormat: 'yy/mm/dd',
        });
    });

    </script>
    <style>
        .divFields {
  float: right;
  width: 100%;
  text-align: right;
  border-bottom: dashed 1px #eee;
  padding: 5px 0;
  direction:rtl;
  font-family:b yekan;
  font-size:13px;
}
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            
            <div runat="server" id="dvFields"></div>
            <br />
           <div class="divFields"> <span>شماره فاکتور :</span><asp:Label runat="server" ID="lblFactor"></asp:Label></div>
            <div class="divFields"><span>شناسه پرداخت :</span><asp:Label runat="server" ID="lblPaymnt"></asp:Label></div>
           <div class="divFields"> <span>تاریخ ثبت سفارش :</span><asp:Label runat="server" ID="txtDate" Lang="fa" Style="width: 200px"></asp:Label></div>
          <div class="divFields">  <span>وضعیت :</span><asp:DropDownList runat="server" ID="drpStatus"></asp:DropDownList></div>
            <div class="divFields"><span>توضیحات :</span>
            <asp:TextBox runat="server" ID="txtDescription" TextMode="MultiLine"></asp:TextBox></div>
            <div class="divFields"><span>هزینه انجام پروژه :</span>
            <asp:TextBox runat="server" ID="txtPrice"></asp:TextBox><asp:Label runat="server" ID="lblPriceDesc" ></asp:Label></div>
            <div class="divFields"><span>زمان تحویل :</span>
            <asp:TextBox runat="server" ID="txtprepareTime"></asp:TextBox>
            روز بعد از پرداخت  
                </div>
            <asp:Panel runat="server" ID="pnlPaymnt" Visible="false" GroupingText ="اطلاعات پرداخت">
                 
                  <span>هزینه انجام پروژه :</span>
                <asp:Label runat="server" ID="lblPaymntPrice"></asp:Label>  
                  <span>نوع حمل ونقل :</span>              
                <asp:Label runat="server" ID="lblTransfer"></asp:Label>
                  <span>کل مبلغ پرداختی :</span>              
                <asp:Label runat="server" ID="LblAllPrice"></asp:Label>
                  <span>تاریخ پرداخت :</span>              
                <asp:Label runat="server" ID="lblPayDate"></asp:Label>            
                 <%-- <span>پرداخت از :</span>   --%>           
                <asp:Label runat="server" ID="lblbank"></asp:Label>
                <%--  <span>کد رهگیری بانک :</span>              
                <asp:Label runat="server" ID="lblTrackingcod"></asp:Label>   --%>         
            </asp:Panel>
        <asp:Button runat="server" ID="btnConfirm" Text="ثبت" OnClick="btnConfirm_Click" />
        </div>
    </form>
</body>
</html>
