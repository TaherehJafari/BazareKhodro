<%@ Page Language="C#" AutoEventWireup="true" CodeFile="SenfInsertFetchedRows.aspx.cs" Inherits="Admin_SenfInsertFetchedRows" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <link href="../Themes/Public/bootstrap/css/bootstrap.min.css" rel="stylesheet" />
    <link href="../Themes/Public/bootstrap/css/bootstrap.rtl.min.css" rel="stylesheet" />
    <script src="../Themes/Admintheme/Js/Grid.js" type="text/javascript"></script>
    <script src="../Themes/Admintheme/Js/jquery-1.11.1.min.js"></script>
    <script src="../Themes/Admintheme/Js/jquery1.11.1-ui.min.js"></script>
    <link href="../Themes/Admintheme/Module/jquery-ui-1.9.1.custom.css" rel="stylesheet" />
    <%--
    <script src="https://code..com/jquery-1.11.1.min.js"></script>
    <script src="https://code..com/ui/1.11.1/jquery-ui.min.js"></script>
    <link rel="stylesheet" href="https://code..com/ui/1.11.1/themes/smoothness/jquery-ui.css" />--%>
    <script type="text/javascript">
        function LoadNewCategoryTree(searchString) {
            $("#<%= btnLoadCatHidden.ClientID %>").click();
        }
        function showThePopup() {
            var input = $("#<%=txtSelecedCategory.ClientID %>");
            input.focus();
            var val = input.val();
            input.val('');
            input.val(val);
        }
        $(document).click(function () {
            var popup = $('#<%=rpParent.ClientID %>').find(".txtSP");
            try {
                popup.hidePopup();
            } catch (ex) { }
        });
        $('#<%=rpParent.ClientID %>').find(".pnlV").click(function (e) {
            e.stopPropagation(); // This is the preferred method.
            return false;        // This should not be used unless you do not want
        });
        function RadioFillHidden(rdb) {
            var str = '#' + rdb.id + ' input:checked';
            $(rdb.nextElementSibling).val($(str).val());
        }
        function SuccessSubmit() {
            try {
                window.top.window.RefreshPage();
            }
            catch (exp) {
                window.top.top.window.RefreshPage();
            }
        }

        function fail(Msg) {
            alert(Msg);
        }
        function CheckAllEx(chk)
        {
            var parentDiv = chk.parentNode;
            var ln = chk.parentNode.querySelectorAll('input[type="checkbox"]').length;
            for (var i = 1; i <= ln; i++)
            {
                var chkDetail = chk.parentNode.querySelectorAll('input[type="checkbox"]')[i];
                if (chkDetail.checked != chk.childNodes[0].checked)
                    chkDetail.checked = chk.childNodes[0].checked;
            }
        }

        function CheckForDependency(cntGroupCode) {
            var divControl = cntGroupCode.nextElementSibling;
            if (divControl.querySelectorAll("[id$=hfPevValue]")[0].value != cntGroupCode.value) {
                divControl.querySelectorAll("[id$=hfPevValue]")[0].value = cntGroupCode.value;
                $.ajax({
                    type: "POST",
                    contentType: "application/json; charset=utf-8",
                    url: "SenfInsertFetchedRows.aspx/GetDependenceId",
                    data: '{"productDetailId":"' + cntGroupCode.value + '"}',
                    dataType: "json",
                    success: function (data) {
                        divControl.querySelectorAll("[id$=hfDependenceId]")[0].value = data.d;
                    },
                    error: function (result) {
                        alert('بارگزاری لیست با خطا مواجه شد');
                    }
                });
            }
        }

        function ShowDependence(cntValue) {
            var indxAttr = cntValue.getAttribute("txtIndx");
            var productDetailId = cntValue.parentNode.parentNode.parentNode.querySelectorAll("[id$=hfDependenceId]")[indxAttr].value;
            var chkTitle = cntValue.parentNode.parentNode.parentNode.querySelectorAll("[id$=chkTitle]")[indxAttr].nextElementSibling.innerHTML;
            var chkValue = cntValue.previousElementSibling.innerText;
            var hfDepInfo = cntValue.nextElementSibling;
            if (productDetailId != '' && cntValue.value != '') {
                $.ajax({
                    type: "POST",
                    contentType: "application/json; charset=utf-8",
                    url: "SenfInsertFetchedRows.aspx/GetDependenceList",
                    data: '{"productDetailId":"' + productDetailId + '","DependeceId":"' + cntValue.value + '","DynamicTitle":"' + chkTitle + '","DynamicValue":"' + chkValue + '"}',
                    dataType: "json",
                    success: function (data) {
                        $("#DivDepInfo").empty();
                        $("#DivDepInfo").append('<div>');
                        for (var i = 0; i < data.d.length; i++) {
                            var str1 = '<input type="checkbox" ' +  + ' alt="' + data.d[i].ValueName + '" onclick="SetHfDependence(this, ' +
                                cntValue.id + ',' + cntValue.parentNode.parentNode.id + ');" id="' + data.d[i].Id + '"';
                            if (hfDepInfo.value.includes('-' + data.d[i].Id + '-'))
                                str1 += ' checked="checked" ';
                            else if (data.d[i].Checked == true) {
                                str1 += ' checked="checked" ';
                                if (hfDepInfo.value == '')
                                    hfDepInfo.value = "-";
                                hfDepInfo.value += (data.d[i].Id + '-');
                            }
                            str1 += ' />' + data.d[i].ValueName + '<br/>';
                            $("#DivDepInfo").append(str1);
                        }
                        $("#DivDepInfo").append('</div>');
                        $("#DivDepInfo").dialog('open');
                    },
                    error: function (result) {
                        alert('بارگزاری لیست با خطا مواجه شد');
                    }
                });
            }
        }

        function SetHfDependence(chk, SenderId, SenderParentId) {
            var hfDepInfo = SenderId.nextElementSibling;
            if (hfDepInfo.value.includes('-' + chk.id + '-')) {
                if (!chk.checked)
                    hfDepInfo.value = hfDepInfo.value.replace(('-' + chk.id), '');
            }
            else if (chk.checked) {
                if (hfDepInfo.value == '')
                    hfDepInfo.value = "-";
                hfDepInfo.value = hfDepInfo.value + chk.id + '-';
            }
        }
    </script>
    <style>
        .ui-widget-overlay {
            position: static !important;
        }

        #Panel3 legend {
            color: #665f5f;
            font-size: 20px
        }

        #Panel2 legend {
            color: #665f5f;
            font-size: 20px
        }

        #Panel1 legend {
            color: #665f5f;
            font-size: 20px
        }

        #pnlExtera legend {
            color: #665f5f;
            font-size: 20px
        }

        #pnlDynamic legend {
            color: #665f5f;
            font-size: 20px
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <asp:ScriptManager runat="server" ID="ScriptManager1"></asp:ScriptManager>
        <div class="ui-dialog ui-widget ui-widget-content ui-corner-all ui-draggable ui-resizable" id="DivDepInfo" style="overflow: none; display: none; width: 1024px !important;">
        </div>
        <asp:UpdatePanel ID="UpdatePanel1" runat="server">
            <Triggers>
                <asp:AsyncPostBackTrigger ControlID="btnLoadCatHidden" EventName="Click" />
                <asp:AsyncPostBackTrigger ControlID="rptSetExtera" />
                <asp:AsyncPostBackTrigger ControlID="rptSetDynamic" />
            </Triggers>
            <ContentTemplate>
                <div>
                    <asp:Label ID="lblCntDesc" runat="server" Text=""></asp:Label><br />
                    <asp:Button ID="btnLoadCatHidden" onfocus="this.value = this.value;" Style="display: none" runat="server" OnClick="btnLoadCatHidden_Click" />
                    لطفا نام گروه مورد نظر را انتخاب نمایید:
                    <asp:TextBox ID="txtSelecedCategory" AutoCompleteType="Disabled" runat="server" CssClass="form-control" onkeyup="LoadNewCategoryTree(this.value)" />
                    <ajaxToolkit:PopupControlExtender ID="popupTree" runat="server" BehaviorID="catPopBehave"
                        TargetControlID="txtSelecedCategory" PopupControlID="tvCategory" Position="Bottom">
                    </ajaxToolkit:PopupControlExtender>
                    <asp:TreeView ID="tvCategory" runat="server" ShowLines="true" OnSelectedNodeChanged="tvCategory_SelectedNodeChanged"
                        BackColor="#fcfcfc" CssClass="tree" PopulateNodesFromClient="true" OnTreeNodePopulate="PopulateCategoryNode" EnableClientScript="true">
                    </asp:TreeView>
                    <asp:Label ID="lblCatError" ForeColor="Red" Visible="false" runat="server">امکان انتخاب گروه های اصلی دارای زیرمجموعه وجود ندارد</asp:Label>
                    <asp:TextBox ID="hfCatId" Style="display: none" runat="server"></asp:TextBox>
                    <div class="col-md-4 col-lg-4 col-sm-4">
                        <asp:Panel GroupingText="اطلاعات واکشی شده" Direction="RightToLeft" ID="PanelSample" runat="server">
                            <asp:Panel GroupingText="نمونه اطلاعات فیلدهای ثابت" Direction="RightToLeft" ID="Panel3" runat="server">
                                عنوان :
                                <asp:Label ID="lblTitle" runat="server" Text="---"></asp:Label>
                                <br />
                                مبلغ : 
                                <asp:Label ID="lblPrice" runat="server" Text="---"></asp:Label>
                                <br />
                                موجود بودن کالا : 
                                <asp:Label ID="lblHasProduct" runat="server" Text="---"></asp:Label>
                                <br />
                                تصویر : 
                                <asp:Image ID="Image1" ImageUrl="~/Themes/Public/img/no-image-icon-13.png" runat="server" Width="100" Height="100" /><br />
                            </asp:Panel>
                            <asp:Panel GroupingText="فیلدهای اضافه شده توسط کاربر" Direction="RightToLeft" ID="pnlExtera" runat="server">
                                <asp:Repeater ID="rptExt" runat="server" OnItemDataBound="rptExt_ItemDataBound">
                                    <ItemTemplate>
                                        <asp:Label ID="lblT" Style="color: #43778f; float: right; font-weight: bold; font-size: 14px;" runat="server"
                                            Text='<%# Eval("Title") + " (کد : E" + Eval("ExtFieldId") + ")"%>'></asp:Label>
                                        :
                                        <br />
                                        <asp:Label ID="lblValue" runat="server" Text='<%# Eval("ConcatedEValues").ToString().Replace(":0", "") %>' Visible="false"></asp:Label>
                                        <asp:HiddenField ID="hfFieldType" Value='<%# Eval("FieldDataType")%>' runat="server" />
                                        <asp:Panel runat="server" ID="pnlValues" CssClass="form-control" Visible="false" Style="overflow-y: auto; min-height: 60px; max-height: 150px">
                                            <%# Eval("ConcatedEValues").ToString().Replace("\n", "<br/>").Replace(":0", "") %>
                                        </asp:Panel>
                                        <br />
                                    </ItemTemplate>
                                </asp:Repeater>
                            </asp:Panel>
                            <asp:Panel GroupingText="فیلدهای پویا" Direction="RightToLeft" ID="pnlDynamic" runat="server">
                                <asp:Repeater ID="rptDyFields" runat="server">
                                    <ItemTemplate>
                                        <div class="DivFieldSection">
                                            <asp:Label ID="Label1" runat="server" Style="color: #43778f; width: 120px; float: right; font-weight: bold; font-size: 14px;"
                                                Text='<%# (Eval("GroupedDyTitle").ToString() != string.Empty && Eval("GroupedDyTitle").ToString().Length > 20) ? Eval("GroupedDyTitle").ToString().Remove(20, Eval("GroupedDyTitle").ToString().Length - 20) : (Eval("GroupedDyTitle").ToString() == string.Empty ? "ویزگی های بدون عنوان" : Eval("GroupedDyTitle")) %>'></asp:Label>
                                            <asp:Panel runat="server" ID="pnlValues" CssClass="form-control" Style="overflow-y: auto; min-height: 60px; max-height: 150px">
                                                <%# Eval("ConcatedDValues").ToString().Replace("\n", "<br/>").Replace(":0", "") %>
                                            </asp:Panel>
                                            <br />
                                        </div>
                                    </ItemTemplate>
                                </asp:Repeater>
                            </asp:Panel>
                        </asp:Panel>
                    </div>
                    <div class="col-md-4 col-lg-4 col-sm-4">
                        <asp:Panel GroupingText="فیلدهای گروه" Direction="RightToLeft" ID="PanelFields" runat="server">
                            <asp:Repeater ID="rpParent" runat="server" OnItemDataBound="rpParent_ItemDataBound">
                                <ItemTemplate>
                                    <div class="Clear" id="Chield">
                                        <div class="divRight" style="width: 100%">
                                            <div class="DivFieldSection">
                                                <asp:Repeater ID="rpChild" runat="server" OnItemDataBound="rpChild_ItemDataBound">
                                                    <ItemTemplate>
                                                        <div class="Clear" style="margin-top: 10px; padding-bottom: 10px" runat="server" id="dvMain" visible="false">
                                                            <div class="divRight">
                                                                <div class="DivFieldSection">
                                                                    <asp:HiddenField ID="hfId" Value='<%#Eval("Id")%>' runat="server" />
                                                                    <asp:HiddenField ID="hfTextType" Value='<%#Eval("TextType")%>' runat="server" />
                                                                    <asp:HiddenField ID="hfType" Value='<%#Eval("Type")%>' runat="server" />
                                                                    <asp:HiddenField ID="hfDependeci" Value='<%#Eval("Dependece")%>' runat="server" />
                                                                    <asp:Label ID="Label1" runat="server" Style="color: #43778f; float: right; font-weight: bold; font-size: 14px;"
                                                                        Text='<%# Eval("Title") + " ("+Eval("Id")+")"%>'></asp:Label><br />
                                                                    <asp:Panel Visible="false" runat="server" ID="pnlInfo" CssClass="form-control" Style="overflow-y: auto; min-height: 60px; max-height: 150px">
                                                                    </asp:Panel>
                                                                </div>
                                                            </div>
                                                        </div>
                                                    </ItemTemplate>
                                                </asp:Repeater>
                                            </div>
                                        </div>
                                    </div>
                                </ItemTemplate>
                            </asp:Repeater>
                        </asp:Panel>
                        <asp:HiddenField ID="chbSelectValue" runat="server" />
                    </div>
                    <div class="col-md-4 col-lg-4 col-sm-4">
                        <asp:Panel GroupingText="مقداردهی" Direction="RightToLeft" ID="PanelHas" runat="server">
                            عنوان کالا
                            <asp:TextBox ID="txtTitle" CssClass="form-control" placeholder="" runat="server"></asp:TextBox><br />
                            تگ کالا
                            <asp:TextBox ID="txtTag" CssClass="form-control" placeholder="" runat="server"></asp:TextBox><br />
                            مختصری در مورد کالا
                            <asp:TextBox ID="txtSummeryCode" CssClass="form-control" placeholder="" runat="server"></asp:TextBox><br />
                            توضیحات کالا
                            <asp:TextBox ID="txtDescription" CssClass="form-control" placeholder="" runat="server"></asp:TextBox><br />
                            <asp:Panel GroupingText="فیلدهای اضافه شده توسط کاربر" Direction="RightToLeft" ID="Panel1" runat="server">
                                <asp:Repeater ID="rptSetExtera" runat="server" OnItemDataBound="rptSetExtera_ItemDataBound">
                                    <ItemTemplate>
                                        <asp:CheckBox ID="chkHasExt" runat="server" Text='<%# Eval("Title") + " (نوع فیلد : " + Eval("Name") + ")" %>' /><br />
                                        <asp:HiddenField ID="hfFieldType" Value='<%# Eval("FieldDataType")%>' runat="server" />
                                        <asp:HiddenField ID="hfExtFieldId" Value='<%# Eval("ExtFieldId")%>' runat="server" />
                                        ذخیره در زیرگروه :
                                        <asp:RadioButtonList ID="rdbDetailParents" AutoPostBack="true" OnSelectedIndexChanged="rdbDetailParents_SelectedIndexChanged" onchange="RadioFillHidden(this);" DataValueField="Id" 
                                            DataTextField="Title" runat="server"></asp:RadioButtonList>
                                        <asp:HiddenField ID="hfrdb" runat="server" EnableViewState="true" />
                                        <asp:TextBox runat="server" CssClass="form-control" placeholder="کد گروه مورد نظر را وارد نمایید"
                                            onblur="CheckForDependency(this);" ID="txtEGroupId"></asp:TextBox>
                                        <div id="divDependency">
                                            <asp:HiddenField runat="server" ID="hfPevValue" />
                                            <asp:HiddenField runat="server" ID="hfDependenceId" />
                                        </div>
                                        <asp:Panel runat="server" ID="pnlValuesEx" CssClass="form-control" Visible="false" Style="overflow-y: auto; min-height: 90px; max-height: 150px">
                                            <asp:HiddenField ID="hfExConcated" runat="server" Value='<%# Eval("ConcatedEValues")%>' />
                                        </asp:Panel>
                                        <br />
                                    </ItemTemplate>
                                </asp:Repeater>
                            </asp:Panel>
                            <asp:Panel GroupingText="فیلدهای پویا" Direction="RightToLeft" ID="Panel2" runat="server">
                                <asp:Repeater ID="rptSetDynamic" runat="server" OnItemCreated="rptSetDynamic_ItemCreated" OnItemDataBound="rptSetDynamic_ItemDataBound">
                                    <ItemTemplate>
                                        <asp:CheckBox ID="chkTitle" runat="server" Style="font-weight: bold"
                                            Text='<%# (Eval("GroupedDyTitle").ToString() != string.Empty && Eval("GroupedDyTitle").ToString().Length > 20) ? Eval("GroupedDyTitle").ToString().Remove(20, Eval("GroupedDyTitle").ToString().Length - 20) : (Eval("GroupedDyTitle").ToString() == string.Empty ? "ویزگی های بدون عنوان" : Eval("GroupedDyTitle")) %>'></asp:CheckBox>
                                        <br />
                                        ذخیره در زیرگروه :
                                        <asp:RadioButtonList ID="rdbDetailParentsD" onchange="RadioFillHidden(this);" DataValueField="Id" AutoPostBack="true"
                                            DataTextField="Title" runat="server" OnSelectedIndexChanged="rdbDetailParentsD_SelectedIndexChanged" >
                                        </asp:RadioButtonList>
                                        <asp:HiddenField ID="hfrdbD" runat="server" EnableViewState="true" />
                                        <asp:TextBox runat="server" CssClass="form-control" onblur="CheckForDependency(this);"
                                            placeholder="کدگروه مورد نظر را وارد نمایید" ID="txtDGroupId"></asp:TextBox>
                                        <div id="divDependency">
                                            <asp:HiddenField runat="server" ID="hfPevValue" />
                                            <asp:HiddenField runat="server" ID="hfDependenceId" />
                                        </div>
                                        نوع فیلد
                                        <asp:DropDownList ID="drpDataType" OnSelectedIndexChanged="drpDataType_SelectedIndexChanged" DataTextField="Name"
                                            DataValueField="Value" runat="server" AutoPostBack="true" CssClass="form-control">
                                        </asp:DropDownList>
                                        <asp:HiddenField ID="hfConcated" runat="server" Value='<%# Eval("ConcatedDValues")%>' />
                                        <asp:Panel runat="server" ID="pnlValuesDyMulti" EnableViewState="true" CssClass="form-control"
                                            Visible="false" Style="overflow-y: scroll; min-height: 90px; max-height: 150px">
                                        </asp:Panel>
                                        <asp:Panel runat="server" ID="pnlValuesDyOne" EnableViewState="true" CssClass="form-control"
                                            Visible="false" Style="overflow-y: scroll; min-height: 90px; max-height: 150px">
                                        </asp:Panel>
                                        <asp:TextBox runat="server" CssClass="form-control" placeholder="درصورت عدم وجود گروه متناظر عنوان را وارد نمایید" ID="txtNewTitle"></asp:TextBox>
                                        <hr style="border-top: 1px dashed #4f4d95" />
                                    </ItemTemplate>
                                </asp:Repeater>
                            </asp:Panel>
                        </asp:Panel>
                    </div>
                </div>
                <div class="col-md-12 col-lg-12 col-sm-12">
                    <asp:CheckBox runat="server" ID="chkSetPrice" onchange="showPnl()" Text="قیمت گذاری کالا" />
                    <asp:Panel GroupingText="قیمت گذاری کالا" Direction="RightToLeft" Style="display: none" ID="pnlPrice" runat="server">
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
                </div>
            </ContentTemplate>
        </asp:UpdatePanel>
        <div style="text-align: center">
            <asp:Button ID="btnSave" Text="ذخیره اطلاعات" runat="server" OnClick="btnSave_Click" />
        </div>
    </form>
    <script type="text/javascript">
        function showPnl() {
            if ($("#<%=chkSetPrice.ClientID %>")[0].checked)
                $("#<%=pnlPrice.ClientID %>").css("display", "inline");
            else
                $("#<%=pnlPrice.ClientID %>").css("display", "none");
        }
        $(document).ready(function () {
            $("#DivDepInfo").dialog({
                autoOpen: false,
                width: 300,
                modal: true
            });
        });

        function pageLoad(sender, args) {
            if (args.get_isPartialLoad()) {
                $("#DivDepInfo").dialog({
                    autoOpen: false,
                    width: 300,
                    modal: true
                });
            }
        }

        function RefreshPage() {

            $("#DivDepInfo").dialog('close');
        }
    </script>
</body>
</html>
