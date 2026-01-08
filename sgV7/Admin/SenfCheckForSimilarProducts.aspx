<%@ Page Language="C#" AutoEventWireup="true" CodeFile="SenfCheckForSimilarProducts.aspx.cs" Inherits="Admin_SenfCheckForSimilarProducts" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <link href="../Themes/Public/bootstrap/css/bootstrap.min.css" rel="stylesheet" />
    <link href="../Themes/Public/bootstrap/css/bootstrap.rtl.min.css" rel="stylesheet" />
    <link href="../Themes/Admintheme/Styles/Grid.css" rel="stylesheet" type="text/css" />
    <script src="/Themes/Admintheme/Js/jquery.min.js"></script>
    <script src="../Themes/Admintheme/Js/jquery-1.11.1.min.js"></script>
    <script src="../Themes/Admintheme/Js/jquery1.11.1-ui.min.js"></script>
    <style>
        legend {
            color: #665f5f !important;
            font-size: 18px !important;
            margin-bottom: 12px !important;
            width: 35% !important;
        }
    </style>
    <script type="text/javascript">
        function OpenMenu(Id, PageName) {
            this.location.href = PageName + '?Id=' + Id;
        }
        function OpenMenuByAlert(Id, PageName) {
            alert("عملیات با موفقیت انجام شد");
            this.location.href = PageName + '?Id=' + Id;
        }
        function showProductPopup() {
            var input = $("#<%=txtSelecedProduct.ClientID %>");
            input.focus();
            var val = input.val();
            input.val('');
            input.val(val);
        }
        function LoadNewTree(searchString) {
            $("#<%= btnHidden.ClientID %>").click();
        }
        function SetHeight() {
            return "150px";
        }
        function SetWidth() {
            return "550px";
        }
    </script>
</head>
<body dir="rtl">
    <form id="form1" runat="server">
        <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
        <asp:UpdatePanel ID="UpdatePanel1" runat="server" UpdateMode="Conditional">
            <Triggers>
                <asp:AsyncPostBackTrigger ControlID="btnHidden" EventName="Click" />
            </Triggers>
            <ContentTemplate>
                <div runat="server" id="divSearch" style="margin: 15px">
                    <div runat="server" id="divPassword" class="col-xs-12 form-inlinee form-group" style="padding: 0">
                        <asp:Panel runat="server" ID="pnl" GroupingText="آیا مایل به بررسی موارد تکراری میباشید؟">
                            <br />
                            <span class="w-90">انتخاب گروه محصولات</span>
                            <asp:Button ID="btnHidden" Style="display: none" runat="server" OnClick="btnHidden_Click" />
                            <asp:TextBox ID="txtSelecedProduct" AutoCompleteType="Disabled" runat="server" CssClass="form-control" onkeyup="LoadNewTree(this.value)" />
                            <ajaxToolkit:PopupControlExtender ID="popProduct" runat="server" BehaviorID="ProdPopBehave"
                                TargetControlID="txtSelecedProduct" PopupControlID="tvCatPro" Position="Bottom">
                                <Animations>
                                  <OnShow>
                                    <Sequence>
                                        <StyleAction Attribute="width" ValueScript="SetWidth();"/>  
                                        <StyleAction Attribute="height" ValueScript="SetHeight();"/>   
                                        <HideAction Visible="true" />   
                                        <FadeIn duration="0.2" fps="20"></FadeIn> 
                                    </Sequence>
                                 </OnShow>
                                </Animations>
                            </ajaxToolkit:PopupControlExtender>
                            <asp:TreeView ID="tvCatPro" runat="server" ShowLines="true" OnSelectedNodeChanged="tvCatPro_SelectedNodeChanged"
                                BackColor="White" PopulateNodesFromClient="true" CssClass="tree" OnTreeNodePopulate="PopulateNode" EnableClientScript="true">
                            </asp:TreeView>
                            <asp:Label ID="Label1" ForeColor="Red" Visible="false" runat="server">امکان انتخاب گروه کالاها وجود ندارد</asp:Label>
                            <asp:HiddenField ID="hfCatId" runat="server" />
                            <br />
                            <span class="w-90">درصد تشابه</span>
                            <asp:TextBox ID="txtPercentage" Width="300px" PlaceHolder="بصورت پیش فرض 70 در نظر گرفته میشود" runat="server"></asp:TextBox><br />
                            <br />
                            <span class="w-90">حذف کلمات</span>
                            <asp:TextBox ID="txtOmit" Width="300px" TextMode="MultiLine" CssClass="form-control" PlaceHolder="لیست کلماتی که از جستجو حذف شوند، کلمات بدون فاصله تایپ شوند و با - از هم جدا شوند" runat="server"></asp:TextBox><br />
                            <br />
                            <div id="searchattr" class="searchattr" data-popup="popup-2">
                                <a class="popup-close hidden-lg hidden-md hidden-sm" data-popup-close="popup-2" href="#">x</a>
                                <asp:PlaceHolder ID="plcSearch" Visible="false" runat="server">
                                    <div class="panel panel-primary">
                                        <div class="panel-heading"><%=Resources.Resource.Search %></div>
                                        <div class="panel-body">
                                            <asp:UpdatePanel ID="updatePanelList" runat="server" UpdateMode="Conditional">
                                                <ContentTemplate>
                                                    <asp:UpdateProgress ID="updateProgress1" runat="server">
                                                        <ProgressTemplate>
                                                            <div class="divWaiting2" id="divWaiting">
                                                                <div class="loadmtn">
                                                                    <asp:Image ID="Image1" Width="65px" Height="65px" runat="server" ImageAlign="Middle" ImageUrl="~/Themes/Admintheme/Image/ajax-loader.gif" />
                                                                </div>
                                                            </div>
                                                        </ProgressTemplate>
                                                    </asp:UpdateProgress>
                                                    <asp:Repeater ID="repProductDetail" runat="server" EnableViewState="true" OnItemDataBound="repProductDetail_ItemDataBound">
                                                        <HeaderTemplate>
                                                        </HeaderTemplate>
                                                        <ItemTemplate>
                                                            <div class="CategoryTypeLiteralDiv">
                                                                <div class="product_titlesearch">
                                                                    <asp:CheckBox EnableViewState="false" runat="server" ID="chb" Visible="false" />
                                                                    <asp:Label runat="server" ID="lblTitle" Text='<%#Eval("Title")%>'></asp:Label>
                                                                </div>
                                                                <div class="scroll" style="max-height: 210px; overflow-y: auto;">
                                                                    <asp:HiddenField runat="server" ID="hfAttribute" Value='<%#Eval("Id")%>' />
                                                                    <asp:HiddenField runat="server" ID="hfType" Value='<%#Eval("Type")%>' />
                                                                    <asp:HiddenField runat="server" ID="hfDependenceId" />
                                                                    <asp:CheckBoxList EnableViewState="false" ClientIDMode="AutoID" CssClass="CategoryTypeLiteralDiv_ch" runat="server" ID="chbl" Visible="false"></asp:CheckBoxList>
                                                                    <asp:DropDownList EnableViewState="false" ClientIDMode="AutoID" CssClass="CategoryTypeLiteralDiv_ch selectpicker form-control" runat="server" ID="drp" data-live-search="true" title="Nothing selected" Visible="false"></asp:DropDownList>
                                                                </div>
                                                                <div class="details">
                                                                </div>
                                                            </div>
                                                        </ItemTemplate>
                                                    </asp:Repeater>
                                                </ContentTemplate>
                                            </asp:UpdatePanel>
                                        </div>
                                    </div>
                                </asp:PlaceHolder>
                            </div>
                            <div style="text-align: center">
                                <asp:Button runat="server" Text="رفتن به صفحه ذخیره" ID="btnInsertAll" OnClick="btnInsertAll_Click" />
                                <asp:Button runat="server" Text="بررسی موارد تکراری" ID="btnCheckSimillar" OnClick="btnCheckSimillar_Click" /><br />
                            </div>
                        </asp:Panel>
                    </div>
                </div>
                <div style="margin: 15px" runat="server" id="divResualt" visible="false">
                    <asp:Repeater ID="rptSimillar" OnItemDataBound="rptSimillar_ItemDataBound" runat="server">
                        <ItemTemplate>
                            <div>
                                <asp:HiddenField ID="hfFetchId" Value='<%# Eval("FetchedId") %>' runat="server" />
                                <asp:CheckBox ID="chkFTitle" Text='' runat="server" /><a target="_blank" href='<%# Eval("SelectedURL") %>'><%# Eval("FetchedTitle") %></a><br />
                                <asp:Panel GroupingText="محصولات مشابه یافت شده" Direction="RightToLeft" ID="PanelSample" runat="server">
                                    <asp:GridView ID="grdSiProducts" runat="server" PagerStyle-CssClass="FooterGrid" AllowPaging="false"
                                        PagerSettings-Visible="false" Width="100%" HeaderStyle-CssClass="HeadGrid" AutoGenerateColumns="False"
                                        DataKeyNames="Id">
                                        <Columns>
                                            <asp:TemplateField ItemStyle-Width="25px">
                                                <ItemTemplate>
                                                    <asp:CheckBox ID="chbSelect" runat="server" />
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:BoundField DataField="Title" HeaderText="نام کالا" />
                                            <asp:TemplateField ItemStyle-Width="300px">
                                                <ItemTemplate>
                                                    <asp:HyperLink runat="server" data-toggle="tooltip" Style="text-decoration: none" data-original-title="Default tooltip" ID="hlProWeb"
                                                        Target="_blank" ToolTip="مشاهده کامل روی سایت تامین کننده" NavigateUrl='<%# Eval("FetchURL") %>'>
                                                <img alt="" width="15px" height="15px" src="../Themes/Public/img/webb.png"></img> مشاهده در سایت تامین کننده</asp:HyperLink>
                                                    &nbsp;
                                                <asp:HyperLink runat="server" data-toggle="tooltip" Style="text-decoration: none" data-original-title="Default tooltip" ID="hlLocalWeb"
                                                    Target="_blank" ToolTip="مشاهده روی سایت" NavigateUrl='<%# Request.Url.GetLeftPart(UriPartial.Authority) +"/Product/"+ Eval("Id") + "/"+ Eval("Title").ToString() %>'>
                                                <img alt="" width="15px" height="15px" src="../Themes/Public/img/webb.png"></img> مشاهده در سایت</asp:HyperLink>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                        </Columns>
                                        <RowStyle BorderWidth="0" BorderStyle="None" BorderColor="Transparent" />
                                        <EmptyDataTemplate>
                                            اطلاعات مشابهی یافت نشد
                                        </EmptyDataTemplate>
                                        <HeaderStyle CssClass="HeadGrid" />
                                        <PagerSettings Position="TopAndBottom" />
                                    </asp:GridView>
                                </asp:Panel>
                            </div>
                            <hr />
                        </ItemTemplate>
                    </asp:Repeater>
                    <asp:Panel GroupingText="قیمت گذاری کالا" Direction="RightToLeft" ID="pnlPrice" runat="server">
                        <div class="col-sm-12">
                            <div class="col-sm-6">
                                توضیح اصلی :<br />
                                بعنوان مثال میتوانید درجه و یا کیفیت کالا را به کادر زیر اضافه نمایید
                                <asp:TextBox ID="txtMainDesc" placeholder="به صورت پیش فرض نام کالا ذخیره میگردد" CssClass="form-control" runat="server"></asp:TextBox>
                            </div>
                            <div class="col-sm-6">
                                توضیح فرعی :
                            <asp:TextBox ID="txtSecondDesc" TextMode="MultiLine" placeholder="بعنوان مثال دارای گارانتی" CssClass="form-control" runat="server"></asp:TextBox>
                            </div>
                        </div>
                        <div class="col-lg-12">
                            <div class="col-sm-6 ">
                                <div class="col-sm-12 col-md-12">قیمت :</div>
                                <div class="col-sm-5 col-md-5">
                                    <asp:RadioButtonList ID="rdbPrice" AutoPostBack="true" runat="server">
                                        <asp:ListItem Text="درج قیمت به تومان" Value="0" Selected="True"></asp:ListItem>
                                        <asp:ListItem Text="توضیح متنی" Value="1"></asp:ListItem>
                                    </asp:RadioButtonList>
                                </div>
                                <div class="col-sm-6 col-md-6">
                                    <asp:TextBox ID="txtPrice" runat="server" onkeypress="return isNumber(event)" CssClass="form-control" />
                                </div>
                            </div>
                            <div class="col-sm-6 ">
                                لینک خرید اینترنتی محصول در سایت تامین کننده:
                            <asp:TextBox ID="txtLink" placeholder="به صورت پیش فرض آدرسی که اطلاعات از آن خوانده شده ذخیره میگردد" CssClass="form-control" runat="server"></asp:TextBox>
                            </div>
                        </div>
                    </asp:Panel>
                    <div style="text-align: center">
                        <asp:Button ID="btnSave" Text="ذخیره اطلاعات" runat="server" OnClick="btnSave_Click" />
                    </div>
                </div>
            </ContentTemplate>
        </asp:UpdatePanel>
    </form>
</body>
</html>
