<%@ Page Language="C#" AutoEventWireup="true" CodeFile="AdvCategoryAdd.aspx.cs" Inherits="Admin_AdvCategoryAdd" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <link href="../Themes/Admintheme/Styles/Grid.css" rel="stylesheet" />
    <script src="../Themes/Admintheme/Js/jquery.min.js"></script>
    <script src="../Themes/Admintheme/Js/jquery.blockUI.js"></script>
    <script type="text/javascript">


        function SuccessSubmit() {
            window.top.window.RefreshPage();
        }

        function fail(Msg) {
            alert(Msg);
        }
    </script>

    <style>
        #wizHeader li .prevStep {
            background-color: #669966;
        }

            #wizHeader li .prevStep:after {
                border-left-color: #669966 !important;
            }

        #wizHeader li .currentStep {
            background-color: #50849C;
        }

            #wizHeader li .currentStep:after {
                border-left-color: #50849C !important;
            }

        #wizHeader li .nextStep {
            background-color: #C2C2C2;
        }

            #wizHeader li .nextStep:after {
                border-left-color: #C2C2C2 !important;
            }

        #wizHeader {
            list-style: none;
            overflow: hidden;
            font: 18px Helvetica, Arial, Sans-Serif;
            margin: 0px;
            padding: 0px;
        }

            #wizHeader li {
                float: left;
            }

                #wizHeader li a {
                    color: white;
                    text-decoration: none;
                    padding: 10px 0 10px 55px;
                    background: brown; /* fallback color */
                    background: hsla(34,85%,35%,1);
                    position: relative;
                    display: block;
                    float: left;
                }

                    #wizHeader li a:after {
                        content: " ";
                        display: block;
                        width: 0;
                        height: 0;
                        border-top: 50px solid transparent; /* Go big on the size, and let overflow hide */
                        border-bottom: 50px solid transparent;
                        border-left: 30px solid hsla(34,85%,35%,1);
                        position: absolute;
                        top: 50%;
                        margin-top: -50px;
                        left: 100%;
                        z-index: 2;
                    }

                    #wizHeader li a:before {
                        content: " ";
                        display: block;
                        width: 0;
                        height: 0;
                        border-top: 50px solid transparent;
                        border-bottom: 50px solid transparent;
                        border-left: 30px solid white;
                        position: absolute;
                        top: 50%;
                        margin-top: -50px;
                        margin-left: 1px;
                        left: 100%;
                        z-index: 1;
                    }

                #wizHeader li:first-child a {
                    padding-left: 10px;
                }

                #wizHeader li:last-child {
                    padding-right: 50px;
                }

                #wizHeader li a:hover {
                    background: #FE9400;
                }

                    #wizHeader li a:hover:after {
                        border-left-color: #FE9400 !important;
                    }

        .content {
            height: 150px;
            padding-top: 75px;
            text-align: center;
            background-color: #F9F9F9;
            font-size: 48px;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <asp:ScriptManager ID="ScriptManager1" runat="server">
        </asp:ScriptManager>
        <div>
            <asp:HiddenField ID="chbSelectValue" runat="server" />
            <asp:HiddenField ID="hfSpecialFieldAddId" runat="server" />
            <asp:Wizard ID="Wizard1" runat="server" ActiveStepIndex="0" OnFinishButtonClick="Wizard1_FinishButtonClick" OnNextButtonClick="Wizard1_NextButtonClick" OnPreviousButtonClick="Wizard1_PreviousButtonClick"
                Width="100%" DisplaySideBar="false" StartNextButtonStyle-CssClass="Submit" StartNextButtonText="مرحله ی بعد" StepNextButtonStyle-CssClass="Submit" StepNextButtonText="مرحله ی بعد"
                StepPreviousButtonStyle-CssClass="Submit" StepPreviousButtonText="مرحله ی قبلی" FinishCompleteButtonText="ثبت نهایی" FinishPreviousButtonStyle-CssClass="Submit" FinishCompleteButtonStyle-CssClass="Submit"
                FinishPreviousButtonText="مرحله ی قبلی" Font-Names="Verdana" Font-Size="1.0em">
                <HeaderTemplate>
                    <ul id="wizHeader">
                        <asp:Repeater ID="SideBarList" runat="server">
                            <ItemTemplate>
                                <li>
                                    <a class="<%# GetClassForWizardStep(Container.DataItem) %>" title="<%#Eval("Name")%>">
                                        <%# Eval("Name")%></a> </li>
                            </ItemTemplate>
                        </asp:Repeater>
                    </ul>
                </HeaderTemplate>
                <WizardSteps>
                    <asp:WizardStep ID="WizardStep1" runat="server" Title="اطلاعات اصلی">
                        <asp:UpdatePanel ID="UpdatePanel1" runat="server" UpdateMode="Conditional">
                            <ContentTemplate>
                                <asp:HiddenField ID="hfImagename" runat="server" />
                                <div class="DivFieldsContainerSection">

                                    <div class="Clear">
                                        <div class="divRight" style="width: 690px">
                                            <div class="DivFieldSection">
                                                <div class="Label">عنوان</div>
                                                <asp:TextBox runat="server" ID="txtTitle" Width="400px" Style="font-family: Tahoma; border: 1px solid #000000;" ToolTip="" />
                                                <asp:RequiredFieldValidator runat="server" ForeColor="Red" ClientIDMode="Static" ID="vldRqTitle" Display="Dynamic" ControlToValidate="txtTitle" ErrorMessage="*"></asp:RequiredFieldValidator>
                                            </div>
                                        </div>
                                    </div>
                                    <br />
                                    <div class="Clear">
                                        <div class="divRight" style="width: 690px">
                                            <div class="DivFieldSection">
                                                <div class="Label">کلمات کلیدی</div>
                                                <asp:TextBox runat="server" ID="txtKeyword" Width="400px" Style="font-family: Tahoma; border: 1px solid #000000;" ToolTip="" />
                                                <p>کلمات کلیدی با کاما از هم جداکنید مثال(شرکت،دانلود) </p>
                                                <%-- <asp:RequiredFieldValidator runat="server" ForeColor="Red"   ClientIDMode="Static" ID="RequiredFieldValidator1" Display="Dynamic" ControlToValidate="txtTitle" ErrorMessage="*"></asp:RequiredFieldValidator>--%>
                                            </div>
                                        </div>
                                    </div>
                                    <br />
                                    <div class="DivFieldSection" style="direction: rtl">
                                        سایز عکس 
                         عرض:
                                        <asp:Label ID="lblSizeImageW" runat="server" Style="direction: rtl" Text="600"></asp:Label>px
                        طول:<asp:Label ID="lblSizeImageH" runat="server" Style="direction: rtl" Text="600"></asp:Label>px باشد    
                         <asp:HiddenField ID="lblSizeImageSmall" Value="50*50" runat="server" />
                                        <asp:HiddenField runat="server" ID="hfColor" Value="#ffffff" />
                                    </div>
                                    <div class="Clear">
                                        <div class="divRight" style="width: 690px">
                                            <div class="DivFieldSection">
                                                <div class="Label">عکس: </div>
                                                <asp:FileUpload ID="FileUpload" runat="server" />
                                                <asp:Image ID="AdvertiseImage" Visible="false" Width="100" Height="100" runat="server" />
                                            </div>
                                        </div>
                                    </div>
                                    <%-- <br />
                                    <div class="Clear" style="visibility:hidden">
                                        <div class="divRight" style="width: 690px">
                                            <div class="DivFieldSection">
                                                <div class="Label">قابلیت مقایسه: </div>
                                                <asp:CheckBox ID="chCompare" Checked="false" runat="server" />
                                            </div>
                                        </div>
                                    </div>--%>
                                    <br />
                                    <div id="Show" class="Clear">
                                        <div class="divRight" style="width: 690px">
                                            <div class="DivFieldSection">
                                                <div id="Div8" runat="server" class="Label">تغییر نمایش عکس </div>
                                                <asp:CheckBox ID="ChekRsize" Checked="false" runat="server" />
                                                (  با فعال کردن این گزینه  عکس شما متناسب با سایز داده شده تغیر می کند  در صورتی که عکس شما با فرمت png باشد  و ضمینه عکس شفاف (Transparent) این گزینه را غیر فعال کنید)
                                            </div>
                                        </div>
                                    </div>
                                    <br />
                                    <div class="Clear">
                                        <div class="divRight" style="width: 690px">
                                            <div class="DivFieldSection">
                                                <div class="Label">توضیحات: </div>
                                                <asp:TextBox ID="txtDescription" TextMode="MultiLine" Rows="6" Width="400px" Style="font-family: Tahoma; border: 1px solid #000000;" runat="server"></asp:TextBox>

                                            </div>
                                        </div>
                                    </div>
                                    <br />
                                    <div id="Div3" class="DivFieldSection">

                                        <asp:Button ID="btnDeleteImage" runat="server" Text="حذف عکس" CssClass="Submit" Visible="false"
                                            OnClick="btnDeleteImage_Click1" />
                                    </div>
                            </ContentTemplate>
                            <Triggers>
                                <asp:PostBackTrigger ControlID="btnDeleteImage" />
                            </Triggers>
                        </asp:UpdatePanel>
                    </asp:WizardStep>
                    <asp:WizardStep ID="WizardStep2" runat="server" Title="تنظیمات صفحه">
                        <asp:UpdatePanel ID="UpdatePanel" runat="server" UpdateMode="Conditional">
                            <ContentTemplate>
                                <div>
                                    <asp:RadioButtonList Style="float: right;" runat="server" ID="rblType" OnSelectedIndexChanged="rblType_SelectedIndexChanged" AutoPostBack="true" RepeatDirection="Horizontal" Width="40%" CssClass="Advertiseoffdt">
                                        <asp:ListItem Text="نمایش زیردسته ها" Value="1" Selected="True"></asp:ListItem>
                                        <asp:ListItem Text="نمایش آگهی ها " Value="2"></asp:ListItem>
                                    </asp:RadioButtonList>
                                </div>
                                <asp:Panel runat="server" ID="pnlCategory">
                                    <div class="Clear">
                                        <div class="divRight" style="width: 690px">
                                            <div class="DivFieldSection">
                                                <div id="txtShow" runat="server" class="Label">نمایش زیرگروهها </div>
                                                <asp:CheckBox ID="ChbShowSubCategories" AutoPostBack="true" OnCheckedChanged="ChbShowSubCategories_CheckedChanged" runat="server" />(در صورت انتخاب این گزینه در صفحه لیست دسته بندیها زیر دسته های مربوطه نمایش داده می شود)
                                            </div>
                                        </div>
                                    </div>
                                    <br />
                                    <asp:PlaceHolder ID="PlcShowAdvertise" Visible="false" runat="server">
                                        <div class="Clear">
                                            <div class="divRight" style="width: 690px">
                                                <div class="DivFieldSection">
                                                    <div id="Div5" runat="server" class="Label">نمایش آگهی ها درزیر گروه </div>
                                                    <asp:CheckBox ID="ChbShowAdvertise" AutoPostBack="true" OnCheckedChanged="ChbShowAdvertise_CheckedChanged" runat="server" />(در صورت انتخاب این گزینه درهر زیر دسته آگهی ها مر بوط به زیر دسته رانمایش می دهد)
                                                </div>
                                            </div>
                                        </div>
                                        <div class="Clear" id="Advertise" runat="server">
                                            <div class="divRight" style="width: 690px">
                                                <div class="DivFieldSection">
                                                    <div id="Div7" runat="server" class="Label">تعداد آگهی نمایشی</div>
                                                    <asp:TextBox ID="txtAdvertise" Text="4" runat="server"></asp:TextBox>
                                                </div>
                                            </div>
                                        </div>
                                    </asp:PlaceHolder>
                                    <br />
                                    <div class="Clear">
                                        <div class="divRight" style="width: 690px">
                                            <div class="DivFieldSection">
                                                <div id="Div1" runat="server" class="Label">نمایش محبوبترین آگهی ها </div>
                                                <asp:CheckBox ID="chFavoritAdvertise" runat="server" OnClick="CheckChangeFavoritAdvertise();" />(در صورت انتخاب این گزینه در صفحه لیست دسته بندیها محبوبترین آگهی ها نمایش داده می شود)
                                            </div>
                                        </div>
                                        <div class="divRight" style="width: 690px" id="FavoritAdvertiseCnt">
                                            <div class="DivFieldSection">
                                                <div id="Div6" runat="server" class="Label">تعداد </div>
                                                <asp:TextBox ID="txtFavoritAdvertiseCnt" Width="50px" runat="server" />
                                                <asp:RegularExpressionValidator runat="server" Display="Dynamic" ForeColor="Red" ID="rq" ControlToValidate="txtFavoritAdvertiseCnt" ErrorMessage="عدد حداکثر 2 رقمی وارد شود" ValidationExpression="^\d{1,2}$"></asp:RegularExpressionValidator>

                                                <span>ترتیب نمایش در صفحه</span>
                                                <asp:TextBox ID="txtFavoritAdvertiseOrder" Width="50px" runat="server">
                                                </asp:TextBox>
                                                <asp:RegularExpressionValidator runat="server" Display="Dynamic" ForeColor="Red" ID="RegularExpressionValidator1" ControlToValidate="txtFavoritAdvertiseOrder" ErrorMessage="عدد حداکثر1 رقمی وارد شود" ValidationExpression="^\d{1}$"></asp:RegularExpressionValidator>
                                            </div>
                                        </div>
                                    </div>
                                    <br />
                                    <div class="Clear">
                                        <div class="divRight" style="width: 690px">
                                            <div class="DivFieldSection">
                                                <div id="Div4" runat="server" class="Label">نمایش جدیدترین آگهی ها </div>
                                                <asp:CheckBox ID="chNewer" runat="server" OnClick="CheckChangeNewer();" />(در صورت انتخاب این گزینه در صفحه لیست دسته بندیها جدیدترین آگهی ها نمایش داده می شود)
                                            </div>
                                        </div>
                                        <div class="divRight" style="width: 690px" id="NewerCnt">
                                            <div class="DivFieldSection">
                                                <div class="Label">تعداد </div>
                                                <asp:TextBox ID="txtNewerCnt" Width="50px" runat="server" />
                                                <asp:RegularExpressionValidator runat="server" Display="Dynamic" ForeColor="Red" ID="RegularExpressionValidator3"
                                                    ControlToValidate="txtNewerCnt" ErrorMessage="عدد حداکثر 2 رقمی وارد شود" ValidationExpression="^\d{1,2}$">
                                                </asp:RegularExpressionValidator>
                                                <span>ترتیب نمایش در صفحه</span>
                                                <asp:TextBox ID="txtNewerOrder" Width="50px" runat="server">
                                                </asp:TextBox>
                                                <asp:RegularExpressionValidator runat="server" Display="Dynamic" ForeColor="Red" ID="RegularExpressionValidator5"
                                                    ControlToValidate="txtNewerOrder" ErrorMessage="عدد حداکثر1 رقمی وارد شود" ValidationExpression="^\d{1}$">
                                                </asp:RegularExpressionValidator>
                                            </div>
                                        </div>
                                    </div>
                                    <br />
                                </asp:Panel>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </asp:WizardStep>
                    <asp:WizardStep ID="WizardStep3" runat="server" Title="مشخصات آگهی">
                        <asp:UpdatePanel ID="UpdatePanel2" runat="server" UpdateMode="Conditional">
                            <Triggers>
                                <asp:AsyncPostBackTrigger ControlID="btnRefresh" EventName="Click" />
                            </Triggers>
                            <ContentTemplate>
                                <asp:HiddenField ID="hfSpFeildAddId" runat="server" />
                                <asp:Label ID="lblPrice" runat="server" Text="" Style="display: none"></asp:Label>
                                <asp:Repeater ID="rpParent" runat="server" OnItemDataBound="rpParent_ItemDataBound">
                                    <ItemTemplate>
                                        <div class="Clear" id="Parent" style="background-color: #669966  !important; margin-top: 10px">
                                            <div class="divRight" style="width: 690px">
                                                <div class="DivFieldSection">
                                                    <div class="Label" style="font-size: 14pt; color: white; width: 45% !important"><%#Eval("Title")%></div>
                                                    <asp:HiddenField ID="hfFieldId" Value='<%#Eval("Id")%>' runat="server" />
                                                </div>
                                            </div>
                                        </div>
                                        <div class="Clear" id="Chield" style="background-color: #EEF4F4 !important;">
                                            <div class="divRight" style="width: 100%">
                                                <div class="DivFieldSection">
                                                    <asp:Repeater ID="rpPChield" OnItemCommand="rpPChield_ItemCommand" runat="server" OnItemDataBound="rpPChield_ItemDataBound">
                                                        <ItemTemplate>
                                                            <div class="Clear" style="border-bottom-width: medium; border-bottom-style: ridge; margin-top: 10px; padding-bottom: 10px" runat="server" id="dvMain" visible="false">
                                                                <div class="divRight" style="width: 690px">
                                                                    <div class="DivFieldSection">
                                                                        <asp:CheckBox ID="chbSelect" onclick="visibleCount(this.id);" Checked='<%#((Eval("RId").ToString()==""?false:true))%>' OnCheckedChanged="chbSelect_CheckedChanged"
                                                                            runat="server" AutoPostBack="true" />
                                                                        <asp:HiddenField ID="hfId" Value='<%#Eval("Id")%>' runat="server" />
                                                                        <asp:HiddenField ID="hfTextType" Value='<%#Eval("TextType")%>' runat="server" />
                                                                        <asp:HiddenField ID="hfType" Value='<%#Eval("Type")%>' runat="server" />
                                                                        <asp:HiddenField ID="hfDependeci" Value='<%#Eval("Dependece")%>' runat="server" />
                                                                        <asp:Label ID="Label1" runat="server" Style="color: #43778f; width: 120px; float: right; font-size: 12pt; font-weight: bold;"
                                                                            Text='<%# Eval("Title")%>'></asp:Label>
                                                                        <asp:HiddenField ID="Dependence" Value='<%#Eval("Dependece")%>' runat="server" />
                                                                        <div class="DivFieldSection">
                                                                            <div class="Label">استایل</div>
                                                                            <asp:TextBox ID="txtStyle" runat="server" TextMode="MultiLine" CssClass="txtStyle" Text='<%#Eval("CssStyle") %>' />
                                                                            <span>برای مثال :background-color: #ffff00; </span>
                                                                        </div>
                                                                        <div class="DivFieldSection">
                                                                            <div class="Label">کلاس</div>
                                                                            <asp:TextBox ID="txtCssClass" runat="server" TextMode="MultiLine" CssClass="txtStyle" Text='<%#Eval("CssClass") %>' />
                                                                            <span>برای مثال :col-md-8; </span>
                                                                        </div>
                                                                        <span>ترتیب نمایش در صفحه</span>
                                                                        <asp:TextBox ID="txtDisplayOrder" Width="50px" runat="server" Text='<%#Eval("DisplayOrder") %>'></asp:TextBox>
                                                                        <asp:CheckBox ID="chkRequired" Text="وارد کردن فیلد اجباری باشد" runat="server"
                                                                            Checked='<%#Eval("IsRequired").ToString() == "" ? false : Convert.ToBoolean(Eval("IsRequired")) %>' />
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
                                <asp:ImageButton ID="btnRefresh" OnClick="btnRefresh_Click" Style="display: none" runat="server" />
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </asp:WizardStep>
                </WizardSteps>
            </asp:Wizard>
        </div>
    </form>
    <script type="text/javascript">
        $(document).ready(function () {
            if ($('#<%=chNewer.ClientID %>').is(':checked'))
                $('#NewerCnt').show();
            else
                $('#NewerCnt').hide();

            if ($('#<%=chFavoritAdvertise.ClientID %>').is(':checked'))
                $('#FavoritAdvertiseCnt').show();
            else
                $('#FavoritAdvertiseCnt').hide();
        });

        function CheckChangeNewer() {
            if ($('#<%=chNewer.ClientID %>').is(':checked'))
                $('#NewerCnt').show();
            else
                $('#NewerCnt').hide();
        }

        function CheckChangeFavoritAdvertise() {
            if ($('#<%=chFavoritAdvertise.ClientID %>').is(':checked'))
                $('#FavoritAdvertiseCnt').show();
            else
                $('#FavoritAdvertiseCnt').hide();
        }
    </script>
</body>
</html>
