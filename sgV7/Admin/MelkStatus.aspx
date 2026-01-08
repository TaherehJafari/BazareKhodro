<%@ Page Language="C#" AutoEventWireup="true" CodeFile="MelkStatus.aspx.cs" Inherits="Admin_MelkStatus" %>

<%@ Register Assembly="DevExpress.Web.ASPxHtmlEditor.v15.2, Version=15.2.4.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web.ASPxHtmlEditor" TagPrefix="dx" %>
<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.4.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web" TagPrefix="dx" %>
<%@ Register Assembly="DevExpress.Web.ASPxSpellChecker.v15.2, Version=15.2.4.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web.ASPxSpellChecker" TagPrefix="dx" %>


<%@ Register Assembly="DevExpress.Web.ASPxSpellChecker.v15.2" Namespace="DevExpress.Web.ASPxSpellChecker" TagPrefix="dx" %>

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
            <%--   <div class="product_title_top">
           <div class="product_title_map">
             <a href="default.aspx">جزئیات ملک</a> 
               <img src="images/patharrow.png">
               <a href="product.aspx">   <asp:Label ID="lblTitle" runat="server"></asp:Label><%#Eval("Title")%></a>
           </div>
        </div>--%>
            <div>
                <%--<div class="pimg" style="background:none" id="divImg" runat="server">
                                <asp:Image  id="MainImg" runat="server" Width="180px" Height="220px"/>
                            </div>--%>
                <div class="DivFieldsContainerStatus">
                    <div class="DivMelkStatus">
                        <asp:Label ID="Label12" runat="server" CssClass="field">کد ملک :</asp:Label>
                        <asp:Label ID="lblCode" runat="server" CssClass="textbox"></asp:Label>

                    </div>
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
                        <asp:Label ID="Label3" runat="server" CssClass="field">قیمت : </asp:Label>
                        <asp:Label ID="lblpriceTitle" runat="server" CssClass="lblprice"> </asp:Label>
                        <asp:Label ID="lblPriceValue1" runat="server" CssClass="lblprice"></asp:Label>
                        <asp:Label ID="lblpriceTitle2" runat="server" CssClass="lblprice"> </asp:Label>
                        <asp:Label ID="lblPriceValue2" runat="server" CssClass="lblprice"></asp:Label>

                    </div>
                    <br />
                    <br />
                    <div class="DivMelkStatusRegion">
                        <asp:Label ID="Label4" runat="server" CssClass="field">محدوده :</asp:Label>
                        <asp:Label ID="lblRange" runat="server" CssClass="textbox"></asp:Label>

                    </div>
                    <br />
                    <div class="DivMelkStatusRegion">
                        <asp:Label ID="Label11" runat="server" CssClass="field">آدرس :</asp:Label>
                        <asp:Label ID="lblAddress" runat="server" CssClass="textbox"></asp:Label>

                    </div>
                    <br />
                    <div class="DivMelkStatus">
                        <asp:Label ID="Label5" runat="server" CssClass="field">مشخصات عرصه :</asp:Label>
                        <asp:Label ID="lblConfig" runat="server" CssClass="textbox"></asp:Label>

                    </div>
                    <div class="DivMelkStatus">
                        <asp:Label ID="lbl1" runat="server" CssClass="field">امتیازات :</asp:Label>
                        <asp:Label ID="lblFacility" runat="server" CssClass="textbox"></asp:Label>

                    </div>
                    <br />
                    <div class="DivMelkStatusRegion">
                        <asp:Label ID="Label7" runat="server" CssClass="field">مشخصات زیر بنا :</asp:Label>
                        <asp:Label ID="lblInfrastructure" runat="server" CssClass="textbox"></asp:Label>

                    </div>

                    <div class="DivMelkStatusRegion">
                        <asp:Label ID="Label6" runat="server" CssClass="field">وضعیت سند : </asp:Label>
                        <asp:Label ID="lblstatusdoc" runat="server" CssClass="textbox"></asp:Label>
                    </div>
                    <br />
                    <div class="DivMelkStatusRegion">
                        <asp:Label ID="Label8" runat="server" CssClass="field">تجهیزات : </asp:Label>
                        <asp:Label ID="lblAllFacility" runat="server" CssClass="textbox"></asp:Label>
                    </div>
                    <br />
                    <div class="DivMelkStatusRegion">
                        <asp:Label ID="Label9" runat="server" CssClass="field">توضیحات : </asp:Label>
                        <asp:Label ID="lblDesc" runat="server" CssClass="textbox"></asp:Label>
                    </div>
                    <br />
                    <div class="DivMelkStatusRegion">
                        <asp:Label ID="Label10" runat="server" CssClass="field">سایر امکانات : </asp:Label>
                        <asp:Label ID="lblotherFacility" runat="server" CssClass="textbox"></asp:Label>
                    </div>

                    <br />
                    <div class="DivMelkStatusRegion">
                        <asp:Panel ID="PnlEdit" GroupingText="ویرایش" runat="server">

                            <div id="NameFieldSection" class="DivFieldSection">
                                <div class="field">وضعیت: </div>

                                <asp:DropDownList ID="drpStatus" runat="server" AutoPostBack="true">
                                    <asp:ListItem Value="0">تایید نشده</asp:ListItem>
                                    <asp:ListItem Value="1">تایید شده</asp:ListItem>
                                </asp:DropDownList>

                            </div>
                            <div class="DivFieldSection">
                                </br>
                                <asp:CheckBox runat="server" Text="ویژه" ID="chIsSpecial" />
                            </div>
                            <asp:Button ID="btnSubmit" runat="server" Text="ثبت" CssClass="Submit" OnClick="btnSubmit_Click" />
                            
                        </asp:Panel>
                    </div>
                </div>
            </div>
    </form>
</body>
</html>
