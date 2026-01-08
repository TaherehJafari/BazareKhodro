<%@ Page Language="C#" AutoEventWireup="true" CodeFile="SenfProductAdd.aspx.cs" Inherits="Admin_SenfProductAdd" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <link href="../Themes/Public/bootstrap/css/bootstrap.min.css" rel="stylesheet" />
    <link href="../Themes/Public/bootstrap/css/bootstrap.rtl.min.css" rel="stylesheet" />
    <link href="../Themes/Admintheme/Styles/Grid.css" rel="stylesheet" />
    <script src="../Themes/Admintheme/Js/jquery.min.js"></script>
    <script src="../Themes/Admintheme/Js/jquery.blockUI.js"></script>
    <script type="text/javascript">
        function SuccessSubmit() {
            try {
                window.top.window.RefreshPage();
            }
            catch (exp) {
                window.top.top.window.RefreshPage();
            }
        }

        function fail(Msg) {
            success(Msg);
        }
        function LoadNewTree(searchString) {
            $("#<%= btnHidden.ClientID %>").click();
        }
        function showProductPopup() {
            var input = $("#<%=txtSelecedProduct.ClientID %>");
            input.focus();
            var val = input.val();
            input.val('');
            input.val(val);
        }
        function SetHeight() {
            return "150px";
        }
        function SetWidth() {
            return "750px";
        }
        function SetMarginRight() {
            return "50px";
        }
        function SetLeft() {
            return "auto !important";
        }
        function SetScroll() {
            return "scroll";
        }
        function price(p) {
            var re = new RegExp("[^\\d]", "g");
            p = p.replace(re, "");
            if (p == '')
                p2 = ''
            else {
                p = parseInt(p);
                p = '' + p
                var p2 = ''
                p = p.substr(0, 14)
                var j = 0
                for (var i = p.length - 1; i >= 0; i--) {
                    j++
                    p2 = p.charAt(i) + p2
                    if (j == 3 && i != 0) {
                        p2 = ',' + p2
                        j = 0
                    }
                }
            }
            return p2
        }
    </script>
</head>
<body>
    <form id="form1" runat="server" dir="rtl">
        <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
        <asp:Panel ID="Panel1" GroupingText="اطلاعات تامین کننده" Direction="RightToLeft" runat="server">
            <p>
                <div class="Label">
                    عنوان فروشگاه :
                </div>
                <asp:Label ID="lblProducerTitle" runat="server"></asp:Label>
            </p>
            <p>
                <div class="Label">
                    مدیریت فروشگاه :
                </div>
                <asp:Label ID="lblManager" runat="server"></asp:Label>
            </p>
        </asp:Panel>
        <div class="col-sm-6 col-md-8">
            <div class="Label">
                انتخاب محصول:
            </div>
            <asp:Button ID="btnHidden" Style="display: none" runat="server" OnClick="btnHidden_Click" />
            <asp:TextBox ID="txtSelecedProduct" AutoCompleteType="Disabled" runat="server" CssClass="form-control" onkeyup="LoadNewTree(this.value)" />
            <ajaxToolkit:PopupControlExtender ID="popProduct" runat="server" BehaviorID="ProdPopBehave"
                TargetControlID="txtSelecedProduct" PopupControlID="tvCatPro" Position="Bottom">
                <Animations>
                    <OnShow>
                        <Sequence>
                             <StyleAction Attribute="width" ValueScript="SetWidth();"/>  
                             <StyleAction Attribute="height" ValueScript="SetHeight();"/>   
                             <StyleAction Attribute="overflow" ValueScript="SetScroll();"/>   
                             <StyleAction Attribute="left" ValueScript="SetLeft();"/>   
                             <StyleAction Attribute="margin-right" ValueScript="SetMarginRight();"/>  
                             <HideAction Visible="true" />   
                             <FadeIn duration="0.2" fps="20"></FadeIn> 
                          </Sequence>
                      </OnShow>
                </Animations>
            </ajaxToolkit:PopupControlExtender>
            <asp:TreeView ID="tvCatPro" runat="server" ShowLines="true" OnSelectedNodeChanged="tvCatPro_SelectedNodeChanged"
                Width="500px" BackColor="#fcfcfc" PopulateNodesFromClient="true" OnTreeNodePopulate="PopulateNode" EnableClientScript="true">
            </asp:TreeView>
            <asp:Label ID="Label1" ForeColor="Red" Visible="false" runat="server">امکان انتخاب گروه کالاها وجود ندارد</asp:Label>
            <asp:HiddenField ID="hfPId" runat="server" />
        </div>
        <div class="col-sm-6 col-md-8">
            <div class="Label">
                توضیح اصلی :
            </div>
            <asp:TextBox ID="txtMainDesc" placeholder="نام کالا" CssClass="form-control" runat="server"></asp:TextBox>
        </div>
        <div class="col-md-8">
            <div class="Label">
                توضیح فرعی :
            </div>
            <asp:TextBox ID="txtSecondDesc" TextMode="MultiLine" placeholder="بعنوان مثال دارای گارانتی" CssClass="form-control" runat="server"></asp:TextBox>
        </div>
        <div class="col-md-12">
                <asp:Panel runat="server" GroupingText="قیمت گذاری رو محصول">
                    <div class="col-sm-4 col-md-4">
                        <asp:RadioButtonList ID="rdbPrice" AutoPostBack="true" OnSelectedIndexChanged="rdbPrice_SelectedIndexChanged" runat="server">
                            <asp:ListItem Text="درج قیمت به تومان" Value="0" Selected="True"></asp:ListItem>
                            <asp:ListItem Text="درج قیمت به صورت توضیحی" Value="1"></asp:ListItem>
                        </asp:RadioButtonList>
                    </div>
                    <div class="col-sm-8 col-md-8">
                        <asp:TextBox ID="txtPriceNum" runat="server" onkeyup="this.value=price(this.value);" CssClass="form-control" />
                        تومان
                        <asp:TextBox ID="txtPriceText" runat="server" placeholder="مثلا توافقی" TextMode="MultiLine" CssClass="form-control" />
                    </div>
                </asp:Panel>
        </div>
        <div class="col-sm-10 col-md-10">
            <div class="">
                <div class="">
                    لینک خرید محصول در سایت تامین کننده:
                </div>
                <asp:TextBox ID="txtLink" placeholder="اجباری نیست" CssClass="form-control" runat="server"></asp:TextBox>
            </div>
        </div>
        <div class="col-sm-10 col-md-10">
            <div class="">
                <div class="Label">وضعیت: </div>
                <asp:RadioButtonList ID="rdbStatus" RepeatDirection="Horizontal" runat="server">
                    <asp:ListItem Text="رد درخواست" Value="0"></asp:ListItem>
                    <asp:ListItem Text="تایید شده" Value="1"></asp:ListItem>
                    <asp:ListItem Text="در حال بررسی" Value="2"></asp:ListItem>
                </asp:RadioButtonList>
            </div>
        </div>
        <div class="col-sm-8 col-md-8 form-group">
            <asp:Label ID="lblError" runat="server" Text="" CssClass="errororder"></asp:Label>
        </div>
        <div>
            <asp:Button ID="btnOk" runat="server" Text="تایید" OnClick="btnOk_Click" />
            <asp:Button ID="btnCancel" runat="server" Text="لغو" OnClick="btnCancel_Click" />
        </div>
    </form>
</body>
</html>
