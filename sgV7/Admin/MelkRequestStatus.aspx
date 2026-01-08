<%@ Page Language="C#" AutoEventWireup="true" CodeFile="MelkRequestStatus.aspx.cs" Inherits="Admin_MelkRequestStatus" %>

<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <link href="../Themes/Admin/Styles/Amlak.css" rel="stylesheet" />
    <script src="../Themes/Admin/Js/jquery.min.js"></script>
    <script src="../Themes/Admin/Js/jquery.blockUI.js"></script>

    <script type="text/javascript">
        function SuccessSubmit() {
            window.top.window.RefreshPage();
        }

        function fail(Msg) {
            success(Msg);
        }
    </script>
    <title></title>

</head>
<body>
    <form id="form1" runat="server">
        <div id="product_page">
        
                <div class="DivFieldsContainerStatus">
                    <div class="DivMelkStatus">
                        <asp:Label ID="Label1" runat="server" CssClass="field">نوع ملک :</asp:Label>
                        <asp:Label ID="lblmelkType" runat="server" CssClass="textbox"></asp:Label>

                    </div>
                    <div class="DivMelkStatus">
                        <asp:Label ID="Label2" runat="server" CssClass="field">واگذاری :</asp:Label>

                        <asp:Label ID="lblMelkAssin" runat="server" CssClass="textbox"></asp:Label>

                    </div>
                    <br />
                   
                    <div class="DivMelkStatus">
                        <asp:Label ID="Label3" runat="server" CssClass="field">حداقل قیمت : </asp:Label>
                        <asp:Label ID="lblLowprice" runat="server" CssClass="textbox"> </asp:Label>
                        </div>
                    <div class="DivMelkStatus">
                        <asp:Label ID="Label5" runat="server" CssClass="field">حداکثر قیمت :</asp:Label>
                        <asp:Label ID="lblHighprice" runat="server" CssClass="textbox"> </asp:Label>

                    </div>
                     
                    <div class="DivMelkStatus">
                        <asp:Label ID="Label6" runat="server" CssClass="field">حداقل قیمت رهن</asp:Label>
                          <asp:Label ID="lblLowPriceMortage" runat="server" CssClass="textbox"></asp:Label>

                    </div>
                     <div class="DivMelkStatus">
                        <asp:Label ID="Label7" runat="server" CssClass="field">حداکثر قیمت رهن  :</asp:Label>
                        <asp:Label ID="lblHighPriceMortage" runat="server" CssClass="textbox"> </asp:Label>

                    </div>
                     <div class="DivMelkStatus">
                        <asp:Label ID="Label9" runat="server" CssClass="field">حداقل قیمت اجاره :</asp:Label>
                        <asp:Label ID="lblLowPriceRent" runat="server" CssClass="textbox"> </asp:Label>

                    </div>
                     <div class="DivMelkStatus">
                        <asp:Label ID="Label11" runat="server" CssClass="field">حداکثر قیمت اجاره :</asp:Label>
                        <asp:Label ID="lblhighPriceRent" runat="server" CssClass="textbox"> </asp:Label>

                    </div>
                    <br />
                    <div class="DivMelkStatus">
                        <asp:Label ID="Label4" runat="server" CssClass="field">محدوده :</asp:Label>
                        <asp:Label ID="lblRange" runat="server" CssClass="textbox"></asp:Label>

                    </div>
                      <br />
                         <br />
                     <div class="DivMelkStatusTitle">
                         اطلاعات شخص
                    </div>
                    <div class="DivMelkStatus">
                        <asp:Label ID="Label8" runat="server" CssClass="field">نام و نام خانوادگی :</asp:Label>
                        <asp:Label ID="lblUserName" runat="server" CssClass="textbox"></asp:Label>

                    </div>
                      <br />
                       <div class="DivMelkStatus">
                        <asp:Label ID="Label14" runat="server" CssClass="field">نوع کاربر :</asp:Label>
                        <asp:Label ID="lblUserType" runat="server" CssClass="textbox"></asp:Label>

                       </div>
                      <br />
                       <div class="DivMelkStatus">
                        <asp:Label ID="Label12" runat="server" CssClass="field">موبایل :</asp:Label>
                        <asp:Label ID="lblMobile" runat="server" CssClass="textbox"></asp:Label>

                    </div>
               
                     <div class="DivMelkStatusRegion">
                    <asp:Panel ID="PnlEdit" GroupingText="ویرایش" runat="server">

                       
                            <div id="NameFieldSection" class="DivFieldSection">
                                <div class="field">وضعیت: </div>

                                <asp:DropDownList ID="drpStatus" runat="server" AutoPostBack="true">
                                    <asp:ListItem Value="0">رسیدگی نشده</asp:ListItem>
                                    <asp:ListItem Value="1">رسیدگی شده</asp:ListItem>
                                </asp:DropDownList>

                            </div>
                            <asp:Button ID="btnSubmit" runat="server" Text="ثبت" CssClass="Submit" OnClick="btnSubmit_Click" />

                       
                    </asp:Panel>
                          </div>
                </div>
            </div>
    </form>
</body>
</html>
