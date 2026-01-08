<%@ Page Language="C#" AutoEventWireup="true" CodeFile="DiscountAdd.aspx.cs" Inherits="Admin_DiscountAdd" %>

<!DOCTYPE html>
<%@ Register Assembly="DevExpress.Web.ASPxTreeList.v15.2, Version=15.2.4.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web.ASPxTreeList" TagPrefix="dx" %>
<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.4.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dx" %>

<%@ Register Assembly="DevExpress.Web.ASPxTreeList.v15.2" Namespace="DevExpress.Web.ASPxTreeList" TagPrefix="dx" %>
<%@ Register Assembly="DevExpress.Web.ASPxHtmlEditor.v15.2, Version=15.2.4.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web.ASPxHtmlEditor" TagPrefix="dx" %>
<%@ Register Assembly="DevExpress.Web.ASPxSpellChecker.v15.2" Namespace="DevExpress.Web.ASPxSpellChecker" TagPrefix="dx" %>
<%@ Register Assembly="Heidarpour.WebControlUI" Namespace="Heidarpour.WebControlUI" TagPrefix="rhp" %>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <link href="../Themes/Admintheme/Styles/Grid.css" rel="stylesheet" />
    <script src="../Themes/Admintheme/Js/jquery.min.js"></script>
    <script src="../Themes/Admintheme/Js/jquery.blockUI.js"></script>
    <title></title>

    <script type="text/javascript">
        function SuccessSubmit() {
            window.top.window.RefreshPage();
        }

        function fail(Msg) {
            alert(Msg);
        }
    </script>
</head>
<body>
    <form id="form1" runat="server">
        <script type="text/javascript">
            $(document).ready(function () {
                if ($('#<%=chPrerequisite.ClientID %>').is(':checked'))
                    $('#<%=Prerequisite.ClientID %>').show();
                else
                    $('#<%=Prerequisite.ClientID %>').hide();
            });
            function CheckPrerequisite() {

                if ($('#<%=chPrerequisite.ClientID %>').is(':checked'))
                    $('#<%=Prerequisite.ClientID %>').show();
                else
                    $('#<%=Prerequisite.ClientID %>').hide();

            }
        </script>

        <asp:ScriptManager ID="ScriptManager1" runat="server">
        </asp:ScriptManager>
        <asp:UpdatePanel ID="UpdatePanel" runat="server" UpdateMode="Conditional">
            <ContentTemplate>
                <asp:HiddenField ID="hfImagename" runat="server" />

                <div class="DivFieldsContainerSection">
                    <div class="Clear">
                        <div class="divRight" style="width: 800px">
                            <div class="DivFieldSection">
                                <div class="Label">کد تخفیف</div>
                                <asp:TextBox runat="server" ID="txtCod" class="txtcode" Width="400px" Style="font-family: Tahoma; border: 1px solid #000000;" ToolTip="" />
                                <asp:RequiredFieldValidator runat="server" ForeColor="Red" ValidationGroup="DiscountAdd" ClientIDMode="Static"
                                    ID="vldRqTitle" Display="Dynamic" ControlToValidate="txtCod" ErrorMessage="*"></asp:RequiredFieldValidator>
                                <%-- <asp:Button runat="server" ID="btnCreateCod" OnClientClick="CreateDynamicCod()" CausesValidation="false" />
                                --%>
                                <input type="button" title="تولید کد تخفیف" id="Button1" value="تولید کد تخفیف" onclick="CreateDynamicCod()" />

                            </div>
                        </div>
                    </div>
                    <br />
                    <div class="DivFieldSection">
                        <div class="Label">
                            نوع 
                        </div>
                        <asp:DropDownList ID="drpDiscountType" runat="server">
                        </asp:DropDownList>
                    </div>
                    <br />

                    <div class="divRight">
                        <div class="DivFieldSection">
                            <div class="Label">مقدار: </div>
                            <asp:TextBox ID="txtvalue" runat="server" onkeypress="return isNumber(event)"></asp:TextBox>
                            <asp:RequiredFieldValidator runat="server" ForeColor="Red" ValidationGroup="DiscountAdd" ClientIDMode="Static" ID="RequiredFieldValidator1" Display="Dynamic" ControlToValidate="txtvalue" ErrorMessage="*"></asp:RequiredFieldValidator>
                            <asp:RegularExpressionValidator ValidationGroup="DiscountAdd" ID="RegularExpressionValidator2" runat="server" ControlToValidate="txtvalue" Display="Dynamic"
                                ErrorMessage="لطفا عدد وارد نمایید" ForeColor="Red" ValidationExpression="^\d{1,100}"> </asp:RegularExpressionValidator>

                        </div>
                    </div>
                </div>

                <br />
                <div class="Clear">
                    <div class="divRight" style="width: 600px">
                        <div class="DivFieldSection">
                            <div class="Label">اعمال به: </div>
                            <asp:Panel ID="Panel2" runat="server" GroupingText=" " Style="direction: rtl">
                                <dx:ASPxTreeList ID="treeList" runat="server" AutoGenerateColumns="False" AutoGenerateServiceColumns="True" CssFilePath="~/App_Themes/Aqua/{0}/styles.css" CssPostfix="Aqua" DataCacheMode="Enabled" KeyFieldName="Id" ParentFieldName="IdParent" RightToLeft="True" SettingsPager-AlwaysShowPager="True" SettingsPager-NumericButtonCount="50" Theme="Aqua" Width="50%">
                                    <Images SpriteCssFilePath="App_Themes/Aqua/{0}/sprite.css">
                                        <LoadingPanel Url="App_Themes/Aqua/TreeList/Loading.gif">
                                        </LoadingPanel>
                                    </Images>
                                    <SettingsLoadingPanel ImagePosition="Top" />
                                    <Settings GridLines="Both" />
                                    <SettingsBehavior AllowFocusedNode="True" FocusNodeOnLoad="false" />
                                    <ClientSideEvents />
                                    <Columns>
                                        <dx:TreeListTextColumn Caption="Check " CellStyle-HorizontalAlign="Right" FieldName="Check" HeaderStyle-HorizontalAlign="Center" Visible="false" VisibleIndex="0">
                                            <HeaderStyle HorizontalAlign="Center" />
                                            <CellStyle HorizontalAlign="Right">
                                            </CellStyle>
                                        </dx:TreeListTextColumn>
                                        <dx:TreeListTextColumn Caption="عنوان " CellStyle-HorizontalAlign="Right" FieldName="Title" HeaderStyle-HorizontalAlign="Center" VisibleIndex="2">
                                            <HeaderStyle HorizontalAlign="Center" />
                                            <CellStyle HorizontalAlign="Right">
                                            </CellStyle>
                                        </dx:TreeListTextColumn>
                                    </Columns>
                                    <Styles CssFilePath="~/App_Themes/Aqua/{0}/styles.css" CssPostfix="Aqua">
                                        <Node Font-Size="9pt">
                                        </Node>
                                        <CustomizationWindowContent VerticalAlign="Top">
                                        </CustomizationWindowContent>
                                    </Styles>
                                    <ImagesEditors>
                                        <DropDownEditDropDown>
                                            <SpriteProperties HottrackedCssClass="dxEditors_edtDropDownHover_Aqua" PressedCssClass="dxEditors_edtDropDownPressed_Aqua" />
                                        </DropDownEditDropDown>
                                        <SpinEditIncrement>
                                            <SpriteProperties HottrackedCssClass="dxEditors_edtSpinEditIncrementImageHover_Aqua" PressedCssClass="dxEditors_edtSpinEditIncrementImagePressed_Aqua" />
                                        </SpinEditIncrement>
                                        <SpinEditDecrement>
                                            <SpriteProperties HottrackedCssClass="dxEditors_edtSpinEditDecrementImageHover_Aqua" PressedCssClass="dxEditors_edtSpinEditDecrementImagePressed_Aqua" />
                                        </SpinEditDecrement>
                                        <SpinEditLargeIncrement>
                                            <SpriteProperties HottrackedCssClass="dxEditors_edtSpinEditLargeIncImageHover_Aqua" PressedCssClass="dxEditors_edtSpinEditLargeIncImagePressed_Aqua" />
                                        </SpinEditLargeIncrement>
                                        <SpinEditLargeDecrement>
                                            <SpriteProperties HottrackedCssClass="dxEditors_edtSpinEditLargeDecImageHover_Aqua" PressedCssClass="dxEditors_edtSpinEditLargeDecImagePressed_Aqua" />
                                        </SpinEditLargeDecrement>
                                    </ImagesEditors>
                                    <SettingsPager AlwaysShowPager="True" NumericButtonCount="50">
                                    </SettingsPager>
                                    <SettingsCustomizationWindow Enabled="True" />
                                    <SettingsSelection Enabled="True" Recursive="true" />
                                </dx:ASPxTreeList>
                            </asp:Panel>
                        </div>
                    </div>
                </div>
                <br />
                <div class="divRight" style="width: 200px">
                    <div class="DivFieldSection">
                        <div class="Label">پیش نیاز تخفیف</div>
                        <asp:CheckBox ID="chPrerequisite" runat="server" OnClick="CheckPrerequisite();" />
                    </div>
                </div>
                </div>
             <div class="Clear" id="Prerequisite" runat="server">
                 <div class="divRight" style="width: 600px">
                     <div class="DivFieldSection">
                         <div class="Label">پیش نیاز: </div>
                         کل مبلغ خرید کاربر مساوی یا بیشتر از :
                         <%--<asp:RadioButtonList runat="server" ID="RbPrerequisite">
                             <asp:ListItem Text="مبلغ کالای تخفیف دار مساوی یا بیشتر از " Value="1"></asp:ListItem>
                             <asp:ListItem Text="کل مبلغ خرید کاربر مساوی یا بیشتر از " Value="2"></asp:ListItem>
                         </asp:RadioButtonList>--%>
                         <asp:TextBox runat="server" ID="txtPrerequisitePrice" onkeypress="return isNumber(event)"></asp:TextBox>
                     </div>
                 </div>
             </div>
                <br />
                <div class="Clear">
                    <div class="divRight" style="width: 600px">
                        <div class="DivFieldSection">
                            <div class="Label">تاریخ شروع: </div>
                            <rhp:DatePicker ID="txtStartDate" runat="server" DatePersian="" LabelText=""
                                lang="fa-IR" MaxLength="10" placeholder="آیکون را کلیک نمایید" ShowOthers="False"
                                ShowWeekNumbers="False" ToolTip="برای انتخاب روی آیکون کلیک نمایید"></rhp:DatePicker>
                            <asp:RequiredFieldValidator runat="server" ForeColor="Red" ValidationGroup="DiscountAdd" ClientIDMode="Static"
                                ID="RequiredFieldValidator2" Display="Dynamic" ControlToValidate="txtStartDate" ErrorMessage="*"></asp:RequiredFieldValidator>
                        </div>
                    </div>

                </div>
                <br />


                <div class="Clear">
                    <div class="divRight" style="width: 600px">
                        <div class="DivFieldSection">
                            <div class="Label">تاریخ انقضا: </div>
                            <rhp:DatePicker ID="txtEndDate" runat="server" DatePersian="" LabelText=""
                                lang="fa-IR" MaxLength="10" placeholder="آیکون را کلیک نمایید" ShowOthers="False"
                                ShowWeekNumbers="False" ToolTip="برای انتخاب روی آیکون کلیک نمایید"></rhp:DatePicker>
                            <asp:RequiredFieldValidator runat="server" ForeColor="Red" ValidationGroup="DiscountAdd" ClientIDMode="Static"
                                ID="RequiredFieldValidator3" Display="Dynamic" ControlToValidate="txtEndDate" ErrorMessage="*"></asp:RequiredFieldValidator>
                        </div>
                    </div>

                </div>
                <br />
                <div class="divRight">
                    <div class="DivFieldSection">
                        <div class="Label">حداکثر تعداد: </div>
                        <asp:TextBox ID="txtMaxCount" runat="server" onkeypress="return isNumber(event)"></asp:TextBox>
                        <asp:RegularExpressionValidator ValidationGroup="DiscountAdd" ID="RegularExpressionValidator1" runat="server" ControlToValidate="txtMaxCount" Display="Dynamic"
                            ErrorMessage="لطفا عدد وارد نمایید" ForeColor="Red" ValidationExpression="^\d{1,100}"> </asp:RegularExpressionValidator>

                    </div>
                </div>
                </div>
                  <br />
                <div class="Clear">
                    <div class="divRight" style="width: 200px">
                        <div class="DivFieldSection">
                            <div class="Label">هر مشترک فقط یک بار حق استفاده از کد تخفیف را داشته باشد</div>
                            <asp:CheckBox ID="chbForOneCustomer" runat="server" />
                        </div>
                    </div>
                    <div class="divRight" style="width: 200px">
                        <div class="DivFieldSection">
                            <div class="Label">فعال</div>
                            <asp:CheckBox ID="ChbIsShow" Checked="true" runat="server" />
                        </div>
                    </div>
                </div>

                <br />


                <div class="Clear">
                    <div class="divRight" style="width: 600px">
                        <div class="DivFieldSection">
                            <div class="Label">توضیحات مدیر</div>
                            <dx:ASPxHtmlEditor ID="txtDescription" Width="600px" RightToLeft="True" runat="server">
                                <SettingsHtmlEditing AllowFormElements="True" AllowHTML5MediaElements="true" AllowScripts="true" />
                                <settingsimageupload uploadimagefolder="~/Upload/BlogPosts" />
                            </dx:ASPxHtmlEditor>
                        </div>
                    </div>
                </div>

                <br />
                <div id="Div3" class="DivFieldSection">
                    <asp:Button ID="btnSubmit" runat="server" Text="ثبت" CssClass="Submit" OnClick="btnSubmit_Click" ValidationGroup="DiscountAdd" />
                </div>
            </ContentTemplate>
            <Triggers>
                <asp:PostBackTrigger ControlID="btnSubmit" />
            </Triggers>
        </asp:UpdatePanel>
    </form>
</body>

<script type="text/javascript">
    function CreateDynamicCod() {
        $.ajax({
            type: "POST",
            contentType: "application/json; charset=utf-8",
            url: "/WebService/Discount.asmx/CreateCode",
            data: "{}",
            dataType: "json",
            success: function (data) {
                var myArr = JSON.parse(data.d);
                $(".txtcode").val(myArr[0].code);
            },
            error: function (result) {
                alert("خطا در ایجاد کد");
            }
        });
    }
    function isNumber(e) {
        if (e.which != 8 && e.which != 0 && (e.which < 48 || e.which > 57)) {
            //display error message
            return false;
        }
    }
</script>
</html>


