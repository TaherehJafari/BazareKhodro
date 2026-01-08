<%@ Page Language="C#" AutoEventWireup="true" CodeFile="CustomizeProductInfo.aspx.cs" Inherits="Admin_CustomizeProductInfo" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <link href="../Themes/Admintheme/Styles/Grid.css" rel="stylesheet" />
    <script src="../Themes/Admintheme/Js/jquery.min.js"></script>
    <script src="../Themes/Admintheme/Module/jquery-1.9.1.min.js"></script>
    <script src="../Themes/Admintheme/Module/jquery-ui_1.9.1.js"></script>
    <link href="../Themes/Admintheme/Module/jquery-ui-1.9.1.custom.css" rel="stylesheet" type="text/css" />
    <script src="../Themes/Template/Js/InsertTemplateForm.js"></script>
    <style>
        .childDivProp {
            border-bottom-width: medium;
            border-bottom-style: ridge;
            margin-top: 10px;
            padding-bottom: 10px;
        }
    </style>
    <title></title>
    <script type="text/javascript">
        function CheckCheckBox() {
            $(".Price").each(function () {
                ShowPrice($(this).find("input").attr("id"));
            });
        }

        function visibleCount(Id) {
            if ($('#' + Id).is(':checked')) {
                if ($('#' + Id).parent().parent().parent().find(".Price").find("input").is(':checked')) {
                    $('#' + Id.replace("chbSelect", "txtPrice")).show();
                    $('#' + Id.replace("chbSelect", "txtcount")).show();
                    $('#' + Id.replace("chbSelect", "ddlPriceChange")).show();

                }
            }
            else {
                $('#' + Id.replace("chbSelect", "txtPrice")).val("");
                $('#' + Id.replace("chbSelect", "txtPrice")).hide();
                $('#' + Id.replace("chbSelect", "txtcount")).hide();
                $('#' + Id.replace("chbSelect", "txtcount")).val("");
                $('#' + Id.replace("chbSelect", "ddlPriceChange")).hide();
                $('#' + Id.replace("chbSelect", "ddlPriceChange")).val("");
            }
        }

        function ShowDrpPrice(Id) {
            if ($('#' + Id).is(':checked')) {
                $('#' + Id.replace("chbEffect", "txtPrice")).show();
                $('#' + Id.replace("chbEffect", "txtcount")).show();
                $('#' + this.id.replace("chbEffect", "ddlPriceChange")).show();
            }
            else {
                $('#' + Id.replace("chbEffect", "txtPrice")).hide();
                $('#' + Id.replace("chbEffect", "txtcount")).hide();
                $('#' + this.id.replace("chbEffect", "ddlPriceChange")).hide();
            }
        }

        function ShowPrice(Id) {
            if ($('#' + Id).is(':checked')) {
                $('#' + Id).parent().parent().parent().parent().parent().find("#Value").find("input").each(function () {
                    if ($(this).is(':checked')) {
                        $('#' + this.id.replace("chbSelect", "txtPrice")).show();
                        $('#' + this.id.replace("chbSelect", "txtcount")).show();
                        $('#' + this.id.replace("chbSelect", "ddlPriceChange")).show();
                    }
                });
            }
            else {
                $('#' + Id).parent().parent().parent().parent().find("#Value").find("input").each(function () {
                    if ($(this).is(':checked')) {
                        $('#' + this.id.replace("chbSelect", "txtPrice")).hide();
                        $('#' + this.id.replace("chbSelect", "txtcount")).hide();
                        $('#' + this.id.replace("chbSelect", "ddlPriceChange")).show();
                    }
                });
            }
        }
        function SuccessSubmit() {
            window.top.window.RefreshPage();
        }
    </script>
</head>
<body dir="rtl">
    <form id="form1" runat="server">
        <asp:ScriptManager ID="ScriptManager1" runat="server">
        </asp:ScriptManager>
        <div>
            <asp:HiddenField ID="chbSelectValue" runat="server" />
            <div class="divRight" style="width: 600px">
                <div class="DivFieldSection">
                    قیمت :
                    <asp:TextBox runat="server" ID="txtPrice" onkeyup="this.value=price(this.value);" Style="font-family: Tahoma; border: 1px solid #000000;" ToolTip="" />
                    <asp:RequiredFieldValidator runat="server" ForeColor="Red" ClientIDMode="Static" ID="RqvPrice" Display="Dynamic" ControlToValidate="txtPrice" ErrorMessage="*"
                        ValidationGroup="gpProducer"></asp:RequiredFieldValidator>
                    تعداد : 
                    <asp:TextBox runat="server" ID="txtCount" onkeyup="this.value=price(this.value);" Style="font-family: Tahoma; border: 1px solid #000000;" ToolTip="" />
                    <asp:RequiredFieldValidator runat="server" ForeColor="Red" ClientIDMode="Static" ID="RequiredFieldValidator1" Display="Dynamic" ControlToValidate="txtCount"
                        ErrorMessage="*" ValidationGroup="gpProducer"></asp:RequiredFieldValidator>
                </div>
                <div class="divRight" style="width: 600px">
                    <div class="DivFieldSection">
                        <div class="Label">سفارش فعال شود </div>
                    </div>
                    <asp:CheckBox ID="chbOrderIsActive" Checked="false" runat="server" OnClick="CheckOrderIsActive();" />(در صورت انتخاب این گزینه در صورت موجود نبودن کالا سفارش فعال میشود)
                </div>
                <div class="divRight OrderIsActive" style="width: 300px">
                    <div class="DivFieldSection">
                        <div class="Label">مدت زمان تحویل سفارش </div>
                    </div>
                    <asp:TextBox ID="txtprepareTime" runat="server" />روز
                                <asp:CompareValidator runat="server" Operator="DataTypeCheck" Type="Integer" Style="color: red" ID="CompareValidator2"
                                    ControlToValidate="txtprepareTime" ErrorMessage="فقط عدد وارد کنید" />
                    &nbsp;&nbsp;
                    <div class="DivFieldSection">
                        <div class="Label">حداقل تعداد سفارش </div>
                    </div>
                    <asp:TextBox ID="txtMinOrder" runat="server" />
                    <asp:CompareValidator runat="server" Operator="DataTypeCheck" Type="Integer" Style="color: red" ID="CompareValidator1"
                        ControlToValidate="txtMinOrder" ErrorMessage="فقط عدد وارد کنید" />
                </div>
            </div>
            <asp:UpdatePanel ID="UpdatePanel" runat="server" UpdateMode="Conditional">
                <Triggers>
                    <asp:AsyncPostBackTrigger ControlID="btnRefresh" EventName="Click" />
                </Triggers>
                <ContentTemplate>
                    <asp:HiddenField ID="hfProductDetailAddId" runat="server" />
                    <asp:Repeater ID="rpParent" runat="server" OnItemDataBound="rpParent_ItemDataBound">
                        <ItemTemplate>
                            <div class="Clear" id="Parent" style="background-color: #669966  !important; margin-top: 10px">
                                <div class="divRight" style="width: 600px">
                                    <div class="DivFieldSection">
                                        <div class="Label" style="font-size: 14pt; color: white; min-width: 150px!important; max-width: 500px!important;"><%#Eval("Title")%></div>
                                    </div>
                                </div>
                            </div>
                            <div class="Clear" id="Chield" style="background-color: #EEF4F4 !important;">
                                <div class="divRight" style="width: 100%">
                                    <div class="DivFieldSection">
                                        <asp:Repeater ID="rpPChield" OnItemCommand="rpPChield_ItemCommand" runat="server" OnItemDataBound="rpPChield_ItemDataBound">
                                            <ItemTemplate>
                                                <div class="Clear childDivProp" style='<%#Eval("DisplayVal")%>'
                                                    runat="server" id="dvMain" visible="false">
                                                    <div class="divRight" style="width: 600px">
                                                        <div class="DivFieldSection">
                                                            <asp:HiddenField ID="hfId" Value='<%#Eval("Id")%>' runat="server" />
                                                            <asp:HiddenField ID="hfTextType" Value='<%#Eval("TextType")%>' runat="server" />
                                                            <asp:HiddenField ID="hfType" Value='<%#Eval("Type")%>' runat="server" />
                                                            <asp:HiddenField ID="hfDependeci" Value='<%#Eval("Dependece")%>' runat="server" />
                                                            <asp:Label ID="Label1" runat="server" Style="color: #43778f; width: 120px; float: right; font-size: 12pt; font-weight: bold;"
                                                                Text='<%# Container.ItemIndex + 1 +")"+Eval("Title")%>'></asp:Label>
                                                            <asp:ImageButton ID="btnAdd" Visible='<%# Convert.ToInt16( Eval("Type")) == 3 || Convert.ToInt16( Eval("Type")) == 5 %>'
                                                                CommandName="Add" CommandArgument='<%#Eval("Id")%>' Width="20" Height="20" ImageUrl="~/Themes/Admin/Image/Grid/plus.png"
                                                                runat="server" />
                                                            <asp:CheckBox ID="chbImactPrice" Text="تاثیر در فیلتر خرید" CssClass="Price"
                                                                Checked='<%#Eval("ImpactBuy").ToString()==""?false:Eval("ImpactBuy")%>'
                                                                Style="color: #43778f; font-size: 12pt; font-weight: bold;" onclick="ShowPrice(this.id);"
                                                                Visible='<%# Convert.ToInt16( Eval("Type")) ==3 || Convert.ToInt16( Eval("Type")) ==5 %>' runat="server" />
                                                            <%-- جستجوی لیست کشویی --%>
                                                            <asp:TextBox ID="txtValue" CssClass="Pric" Text='<%#Eval("TextValue")%>' runat="server" Visible="false"></asp:TextBox>
                                                            <asp:RequiredFieldValidator runat="server" ID="rqtxtValue" ControlToValidate="txtValue"
                                                                ErrorMessage="*" Visible="false" Display="Dynamic" ForeColor="Red"></asp:RequiredFieldValidator>
                                                            <asp:RegularExpressionValidator ID="rqmob" runat="server" ControlToValidate="txtValue" Visible="false" Display="Dynamic"
                                                                ErrorMessage="تلفن همراه وارد شده صحیح نیست" ForeColor="Red" ValidationExpression="^\d{1,12}"> </asp:RegularExpressionValidator>
                                                            <asp:RegularExpressionValidator Visible="false" runat="server" ID="rqEmail" ForeColor="Red" Display="Dynamic"
                                                                ControlToValidate="txtValue" ErrorMessage="فرمت ایمیل صحیح نیست" ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*"></asp:RegularExpressionValidator>
                                                            <asp:RegularExpressionValidator ID="rqNumber" runat="server" ControlToValidate="txtValue" Display="Dynamic"
                                                                Visible="false" ErrorMessage="عدد وارد شود" ForeColor="Red" ValidationExpression="^\d{1,200}"> </asp:RegularExpressionValidator>
                                                            <asp:CheckBox ID="chbValue" Visible="false" Checked='<%#Eval("ChbValue").ToString()==""?false:Eval("ChbValue")%>' runat="server" />
                                                        </div>
                                                    </div>
                                                    <div class="Clear" id="Value">
                                                        <asp:Repeater ID="rpValue" runat="server" OnItemDataBound="rpValue_ItemDataBound">
                                                            <ItemTemplate>
                                                                <div>
                                                                    <asp:HiddenField ID="hfIdDetail" Value='<%#Eval("Id")%>' runat="server" />
                                                                    <asp:HiddenField ID="Dependence" Value='<%#Eval("Dependece")%>' runat="server" />
                                                                    <asp:Label ID="lblPDId" runat="server" Visible="false" Text='<%#Eval("PDId")%>'></asp:Label>
                                                                    <asp:CheckBox ID="chbSelect" onclick="visibleCount(this.id);" Checked='<%#((Eval("PDId").ToString()==""?false:true))%>' runat="server"
                                                                        OnCheckedChanged="chbSelect_CheckedChanged" />
                                                                    <asp:Label ID="Label1" runat="server" Text='<%#Eval("ValueName")%>'></asp:Label>
                                                                    <asp:DropDownList ID="ddlPriceChange" runat="server"
                                                                        DataSource='<%# Portal.EnumHelper.EnumToDataTableByResource(typeof(Portal.EnumHelper.EnumProductPriceChange)) %>'
                                                                        DataValueField="Id" DataTextField="Desc" SelectedValue='<%# Eval("ChangeType") %>'>
                                                                    </asp:DropDownList>
                                                                    <asp:TextBox ID="txtPrice" Style='<%#Eval("PDId").ToString()==""?"display:none": "display:Inline" %>' PlaceHolder='<%#  " قیمت  "+txtPrice.Text %>'
                                                                        CssClass="Pric prlable" Text='<%#Eval("Price")%>' onkeyup="this.value=price(this.value);" runat="server"></asp:TextBox>
                                                                    <asp:TextBox ID="txtcount" PlaceHolder="تعداد " Style='<%#Eval("PDId").ToString()==""?"display:none": "display:Inline"   %>' Text='<%#Eval("Count")%>'
                                                                        runat="server"></asp:TextBox>
                                                                    <asp:CompareValidator runat="server" Operator="DataTypeCheck" Type="Integer" Style="color: red" ID="CompareValidator2" ControlToValidate="txtcount"
                                                                        ErrorMessage="فقط عدد وارد کنید" />
                                                                    <br />
                                                                </div>
                                                            </ItemTemplate>
                                                        </asp:Repeater>
                                                    </div>
                                                </div>
                                            </ItemTemplate>
                                        </asp:Repeater>
                                    </div>
                                </div>
                            </div>
                        </ItemTemplate>
                    </asp:Repeater>
                    <asp:ImageButton ID="btnRefresh" OnClick="btnRefresh_Click" Style="display: none" runat="server" />
                </ContentTemplate>
            </asp:UpdatePanel>
            <asp:Button ID="btnSave" runat="server" Text="ذخیره" OnClick="btnSave_Click" ValidationGroup="gpProducer" />
        </div>
        <div id="AddProduct" style="overflow: none; display: none">
        </div>
    </form>
    <script type="text/javascript">
        $(document).ready(function () {
            $("#AddProduct").dialog({
                autoOpen: false,
                close: function (event, ui) {
                    RefreshPage();
                },
                width: 800,
                modal: true
            });

            if ($('#<%=chbOrderIsActive.ClientID %>').is(':checked'))
                $(".OrderIsActive").show();
            else
                $(".OrderIsActive").hide();
        });

        function ShowMsg(Msg) {
            alert(Msg);
        }

        function CheckOrderIsActive() {
            if ($('#<%=chbOrderIsActive.ClientID %>').is(':checked'))
                $(".OrderIsActive").show();
            else
                $(".OrderIsActive").hide();
        }

        function checkPrice(cont) {
            var qq = document.getElementById("#<%=txtPrice.ClientID %>").value;
            var productPrice = $("#<%=txtPrice.ClientID %>").text();
            var type = -1;
            var propPrice = 0;
            if (cont.id.indexOf("ddlPriceChange") >= 0) {
                type = $('#' + cont.id + ' :selected').val();
                propPrice = $('#' + cont.id)[0].nextElementSibling.val();
            }
            else if (cont.id.indexOf("txtPrice") >= 0) {
                propPrice = $('#' + cont.id).val();
                type = $('#' + cont.id)[0].previousElementSibling.val();
            }
        }

        function pageLoad(sender, args) {
            if (args.get_isPartialLoad()) {
                $("#AddProduct").dialog({
                    autoOpen: false,
                    close: function (event, ui) {
                        RefreshPage();
                    },
                    width: 800,
                    modal: true
                });
            }
        }

        function RefreshPage() {
            var button = document.getElementById("<%= btnRefresh.ClientID %>");
            __doPostBack(button.name, "OnClick");
        }

        function SuccessSubmit() {
            window.top.window.RefreshPage();
        }

        function fail(Msg) {
            alert(Msg);
        }

        function OpenValue(Id, PositionId, FieldId) {

            var p = $("#" + PositionId);
            var position = p.offset();

            $('#AddProduct').dialog({
                position: ['top', position.top]
            });

            $("#AddProduct").empty();
            $("#AddProduct").append('<iframe id="I1" onload="setIframeHeight( this.id )" style="border: 1px dotted #000000; background-color: White;width:750px;min-height:300px; name=" I1" src=DetailValuesAdd.aspx?Id=' + Id + '&FieldId=' + FieldId + '></iframe>');
            $("#AddProduct").dialog('open');
        }
    </script>
</body>
</html>
