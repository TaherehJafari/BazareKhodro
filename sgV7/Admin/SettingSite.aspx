<%@ Page Title="" Language="C#" AutoEventWireup="true" CodeFile="SettingSite.aspx.cs" Inherits="Admin_SettingSite" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <link href="../Themes/Admintheme/Styles/style_admin.css" rel="stylesheet" type="text/css" />

    <style>
        .DivFieldSection > input {
            margin-right: 2px;
            float: right;
        }

        .innerpagesetting * {
            color: #333 !important;
            display: block;
            float: right;
            padding-left: 15px;
        }
    </style>


</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <asp:Panel ID="Panel3" GroupingText="" Style="direction: rtl; font-family: Tahoma" runat="server">
        
        <asp:Panel ID="pnlSearch" GroupingText="تنظیمات سایت" Style="direction: rtl"  runat="server">
            <div class="DivFieldsContainerSection sitesetting">
                <div class="Clear">
                    <div class="divRight" style="width: 600px">
                        <div class="DivFieldSection">
                            <div class="Label Label1">نمایش واحد پول به صورت</div>
                            <asp:RadioButtonList class="selectt" ID="rdPrice" RepeatColumns="2" RepeatDirection="Vertical" runat="server"></asp:RadioButtonList>
                        </div>
                    </div>
                </div>
                  <div class="Clear">
                    <div class="divRight" style="width: 600px">
                        <div class="DivFieldSection">
                            <div class="Label Label1">نمایش تاریخ به صورت</div>
                              <asp:RadioButtonList class="selectt" ID="rbDateFormat" RepeatColumns="2" RepeatDirection="Vertical" runat="server"></asp:RadioButtonList>
                        </div>
                    </div>
                </div>
                <div class="Clear">
                    <div class="divRight" style="width: 600px">
                        <div class="DivFieldSection">
                            <div class="Label Label1">نمایش شماره موبایل به صورت</div>
                              <asp:RadioButtonList class="selectt" ID="rbMobileFormat" RepeatColumns="2" RepeatDirection="Vertical" runat="server"></asp:RadioButtonList>
                        </div>
                    </div>
                </div>
                <div class="Clear">
                    <div class="divRight" style="width: 600px">
                        <div class="DivFieldSection">
                            <div class="Label Label1">افزودن لوگوی سایت به تصاویر</div>
                              <asp:RadioButtonList class="selectt" ID="rdbAddLogo" RepeatColumns="2" RepeatDirection="Vertical" runat="server"></asp:RadioButtonList>
                        </div>
                    </div>
                </div>
                <div class="Clear" id="divSenf" runat="server" visible="false">
                    <div class="divRight" style="width: 600px">
                        <div class="DivFieldSection">
                            <div class="Label Label1">فعال شدن تنظیمات صنف برای فروشگاه</div>
                              <asp:RadioButtonList class="selectt" ID="rbSenfSetting" RepeatColumns="2" RepeatDirection="Vertical" runat="server">
                              </asp:RadioButtonList>
                        </div>
                    </div>
                </div>
                <asp:PlaceHolder ID="PlcShop" runat="server" Visible="false">
                    <div class="Clear">
                        <div class="divRight" style="width: 600px">
                            <div class="DivFieldSection">
                                <asp:CheckBox ID="chbCategorySetting" CssClass="textt" Checked="false" runat="server" />
                                <div class="Label Label1">نمایش درخت دسته بندی محصولات در صفحه ی لیست دسته بندی</div>
                            </div>
                        </div>
                    </div>
                    <div class="Clear">
                        <div class="divRight" style="width: 800px">
                            <div class="DivFieldSection">
                                <asp:CheckBox ID="ChebCategorySetiingSearch" CssClass="textt" Checked="false" runat="server" />
                                <div class="Label Label1">( در صورتی که فیلتر جست جو تعریف شده باشد)نمایش کادر جست و جو دسته بندی محصولات در صفحه ی لیست دسته بندی</div>
                            </div>
                        </div>
                    </div>
                    <div class="Clear" style="float: right !important; width: 50% !important; clear: unset !important; margin-bottom: 5px;">
                        <div class="divRight">
                            <div class="DivFieldSection">
                                <asp:CheckBox ID="ChbActiveUser" CssClass="textt" Checked="true" runat="server" />
                                <div class="Label Label1">فعال شدن خودکار کاربران زمان ثبت نام</div>
                            </div>
                        </div>
                    </div>
                    <br />
                    <div class="Clear" style="float: right !important; width: 100% !important; clear: unset !important; margin-bottom: 5px;">
                        <div class="divRight" style="width: auto !important;">
                            <div class="DivFieldSection">
                                <asp:CheckBox ID="ChbPrivateShop" CssClass="textt" runat="server" AutoPostBack="true" OnCheckedChanged="chIsReagent_CheckedChanged" />
                                <div class="Label Label1">زمانی که بخواهید ثبت نام در سایت به صورت خصوصی باشد وزمان ثبت نام از کاربر کد بپرسد این  گزینه را فعال کنید</div>
                            </div>
                        </div>
                    </div>
                    <div class="Clear" style="float: right !important; width: 100% !important; clear: unset !important; margin-bottom: 5px;">
                        <div class="DivFieldSection">
                            <asp:CheckBox ID="chbProductDesigner" CssClass="textt" runat="server" />
                            <div class="Label Label1">تعریف طراح در سیستم (این سیستم زمانی استفاده می شود که هر محصولی طراحی داشته باشد و بعد از خرید محصول مبلغی به کاربر طراح محصول تعلق بگیرد)</div>
                        </div>
                    </div>
                    <div class="Clear" style="float: right !important; width: 100% !important; clear: unset !important; margin-bottom: 5px;">
                        <div class="divRight">
                            <div class="DivFieldSection">
                                <asp:CheckBox ID="chIsReagent" CssClass="textt" runat="server" AutoPostBack="true" OnCheckedChanged="chIsReagent_CheckedChanged" />
                                <div class="Label Label1">تعریف معرف در سیستم</div>
                            </div>
                        </div>
                    </div>
                    <div class="Clear" style="float: right !important; width: 50% !important; clear: unset !important; margin-bottom: 5px;">
                        <div class="divRight">
                            <div class="DivFieldSection">
                                <asp:CheckBox ID="chReagentIsRequired" CssClass="textt" runat="server" OnCheckedChanged="chIsReagent_CheckedChanged" />
                                <div class="Label Label1">معرف در سیستم اجباری باشد</div>
                            </div>
                        </div>
                    </div>
                </asp:PlaceHolder>
                <asp:Panel ID="Panel2" GroupingText="اطلاعات مدیر سایت" Direction="RightToLeft" ForeColor="Black" Style="width: 100%" runat="server" CssClass="pagesettings adminsetting">
                    <div class="Clear">
                        <div class="divRight" style="width: 600px">
                            <div class="DivFieldSection">
                                <div class="Label Label1">نام سایت</div>
                                <asp:TextBox runat="server" ID="txtSiteName" CssClass="textbox" ToolTip="" />
                                <asp:RequiredFieldValidator runat="server" ForeColor="Red" ClientIDMode="Static" ID="vldRqName" Display="Dynamic" ControlToValidate="txtSiteName" ErrorMessage="*"></asp:RequiredFieldValidator>
                            </div>
                        </div>
                    </div>
                    <div class="Clear">
                        <div class="divRight" style="width: 600px">
                            <div class="DivFieldSection">
                                <div class="Label Label1">نام مدیر سایت</div>
                                <asp:TextBox runat="server" ID="txtName" CssClass="textbox" ToolTip="" />
                            </div>
                        </div>
                    </div>
                    <div class="Clear">
                        <div class="divRight" style="width: 600px">
                            <div class="DivFieldSection">
                                <div class="Label Label1">نام خانوادگی مدیر سایت</div>
                                <asp:TextBox runat="server" ID="txtLastName" Width="400px" CssClass="textbox" ToolTip="" />
                            </div>
                        </div>
                    </div>
                    <div class="Clear">
                        <div class="divRight" style="width: 600px">
                            <div class="DivFieldSection">
                                <div class="Label Label1">تلفن</div>
                                <asp:TextBox runat="server" ID="txtTell" CssClass="textbox" ToolTip="" />

                            </div>
                        </div>
                    </div>

                    <div class="Clear">
                        <div class="divRight" style="width: 600px">
                            <div class="DivFieldSection">
                                <div class="Label Label1">کد پستی</div>
                                <asp:TextBox runat="server" ID="txtpostcode" CssClass="textbox" ToolTip="" />

                            </div>
                        </div>
                    </div>
                    <div class="Clear">
                        <div class="divRight" style="width: 600px">
                            <div class="DivFieldSection">
                                <div class="Label Label1">آدرس</div>
                                <asp:TextBox runat="server" ID="txtAddress" CssClass="textbox" ToolTip="" />

                            </div>
                        </div>
                    </div>
                     <div class="Clear">
                        <div class="divRight" style="width: 600px">
                            <div class="DivFieldSection">
                                <div class="Label Label1">شماره اقتصادی</div>
                                <asp:TextBox runat="server" ID="txtEconomicCode" CssClass="textbox" ToolTip="" />

                            </div>
                        </div>
                    </div>
                    <div class="Clear">
                        <div class="divRight" style="width: 600px">
                            <div class="DivFieldSection">
                                <div class="Label Label1">شماره ثبت/شماره ملی</div>
                                <asp:TextBox runat="server" ID="txtRegistrationNumber" CssClass="textbox" ToolTip="" />

                            </div>
                        </div>
                    </div>
                     <div class="Clear">
                        <div class="divRight" style="width: 600px">
                            <div class="DivFieldSection">
                                <div class="Label Label1">شناسنامه ملی</div>
                                <asp:TextBox runat="server" ID="txtNationalIDcard" CssClass="textbox" ToolTip="" />

                            </div>
                        </div>
                    </div>
                </asp:Panel>
                <asp:Panel ID="Panel4" GroupingText="تنظیمات سایت" Direction="RightToLeft" ForeColor="Black" Style="width: 100%" runat="server" CssClass="pagesettings adminsetting">
                    <div class="Clear">
                        <div class="divRight" style="width: 85%">
                            <div class="DivFieldSection">
                                <div class="Label Label1">کلمات کلیدی</div>
                                <asp:TextBox runat="server" ID="txtKeyword" CssClass="textbox" ToolTip="" />
                                <p>کلمات کلیدی با کاما از هم جداکنید مثال(شرکت،دانلود) </p>
                            </div>
                        </div>
                    </div>
                    <div class="Clear">
                        <div class="divRight" style="width: 85%">
                            <div class="DivFieldSection">
                                <div class="Label Label1">توضیحات متاتگ</div>
                                <asp:TextBox runat="server" ID="txtMetaDescription" CssClass="textbox" ToolTip="" />
                                <p>توضیحات متاتگ با کاما از هم جداکنید مثال(شرکت،دانلود) </p>
                            </div>
                        </div>
                    </div>
                    <div class="Clear">
                        <div class="divRight" style="width: 85%">
                            <div class="DivFieldSection">
                                <div class="Label Label1">آدرس صفحه بعد از ورود</div>
                                <asp:TextBox runat="server" ID="txtPagerRedirectUser" CssClass="textbox" ToolTip="" />
                                <div class="Clear">
                                    <asp:Label ID="lblDashbord" runat="server" Text=""></asp:Label>
                                </div>
                            </div>
                        </div>
                    </div>
                </asp:Panel>
            </div>
            <div class="Clear">
                <div class="divRight" style="width: 600px">
                    <div class="DivFieldSection" style="float: right; text-align: right;">
                        <div class="Label Label1" style="position: relative; top: 6px;">مقدار مالیات(تا دو رقم اعشار)</div>
                        <asp:TextBox runat="server" ID="txtGild" CssClass="textbox" ToolTip="" Width="80px" />
                        <span style="font-size: 23px; margin-right: 5px;"></span>
                    </div>
                </div>
            </div>
            <div class="Clear">
                <div class="divRight" style="width: 600px">
                    <div class="DivFieldSection" style="float: right; text-align: right;">
                        <div class="Label Label1" style="position: relative; top: 6px;">درصد قابل پرداخت توسط کاربر بعنوان پیش پرداخت سفارش درصورت عدم وجود کالا </div>
                        <asp:TextBox runat="server" ID="txtOrderPercent" CssClass="textbox" Text="50" ToolTip="" Width="80px" />
                        <span style="font-size: 23px; margin-right: 5px;"></span>
                    </div>
                </div>
            </div>
            <div class="Clear">
                <div class="divRight" style="width: 600px">
                    <div class="DivFieldSection" style="float: right; text-align: right;">
                        <div class="Label Label1" style="position: relative; top: 6px;">درصد پرداخت اقساطی در پرداخت به صورت اقساط </div>
                        <asp:TextBox runat="server" ID="txtInstallmentPaymentPercent" CssClass="textbox" Text="50" ToolTip="" Width="80px" />
                        <span style="font-size: 23px; margin-right: 5px;"></span>
                    </div>
                </div>
            </div>
             <div class="Clear">
                <div class="divRight" style="width: 600px">
                    <div class="DivFieldSection" style="float: right; text-align: right;">
                        <div class="Label Label1" style="position: relative; top: 6px;">تعداد اقساط </div>
                        <asp:TextBox runat="server" ID="txtInstallPaymentCount" CssClass="textbox" Text="1" ToolTip="" Width="80px" />
                        <span style="font-size: 23px; margin-right: 5px;"></span>
                    </div>
                </div>
            </div>
              <div class="Clear">
                <div class="divRight" style="width: 600px">
                    <div class="DivFieldSection" style="float: right; text-align: right;">
                        <div class="Label Label1" style="position: relative; top: 6px;">مدت زمان اعتبار بلیت های رزرو شده با فیش  </div>
                        <asp:TextBox runat="server" ID="txtReserveCredieByFish" CssClass="textbox" Text="48" ToolTip="" Width="80px" />&nbsp; ساعت 
                        <span style="font-size: 23px; margin-right: 5px;"></span>
                    </div>
                </div>
            </div>
             <div class="Clear">
                <div class="divRight" style="width: 600px">
                    <div class="DivFieldSection" style="float: right; text-align: right;">
                        <div class="Label Label1" style="position: relative; top: 6px;">کنسل شدن جلسات مشاوره با تعداد کمتر از  </div>
                        <asp:TextBox runat="server" ID="txtCountCancel" CssClass="textbox" ToolTip="" Width="80px" />
                        <span style="font-size: 23px; margin-right: 5px;"></span>
                    </div>
                </div>
            </div>
        </asp:Panel>
        <asp:Panel ID="Panel1" GroupingText="تنظیمات نحوه ی نمایش صفحات" Direction="RightToLeft" ForeColor="Black" Style="width: 100%" runat="server" CssClass="pagesettings">
            <asp:Repeater ID="RpPage" runat="server" OnItemDataBound="RpPage_ItemDataBound">
                <ItemTemplate>
                    <div class="gallerypage">صفحه ی <%#Eval("Name") %></div>
                    <asp:HiddenField ID="hfKey" Value='<%#Eval("Value1") %>' runat="server" />
                    <asp:RadioButtonList ID="rdSetting" RepeatDirection="Vertical" Width="100%" AutoPostBack="true" OnSelectedIndexChanged="rdSetting_SelectedIndexChanged" 
                        ForeColor="Black" RepeatColumns="5" RepeatLayout="Table" runat="server" CssClass="innerpagesetting"></asp:RadioButtonList>
                    <%--<asp:CheckBoxList ID="chkSetting" ForeColor="Black" RepeatColumns="5" RepeatLayout="Table" CssClass="innerpagesetting" RepeatDirection="Vertical"
                        Width="100%" runat="server"></asp:CheckBoxList>--%>
                    <asp:PlaceHolder ID="plcDetail" runat="server" Visible="false">
                        <asp:PlaceHolder ID="plcTicket" runat="server" Visible="false">
                            <div class="Clear">
                                <div class="divRight" style="width: 600px">
                                    <div class="DivFieldSection" style="float: right; text-align: right;">
                                        <span style="color: white">مرتب سازی بر اساس</span>
                                        <asp:DropDownList ID="drpSortBy" runat="server"></asp:DropDownList>
                                        <span style="font-size: 23px; margin-right: 5px;"></span>
                                        <asp:DropDownList ID="drpSortType" runat="server">
                                            <asp:ListItem Text="صعودی" Value="1"></asp:ListItem>
                                            <asp:ListItem Text="نزولی" Value="2"></asp:ListItem>
                                        </asp:DropDownList>
                                    </div>
                                </div>
                            </div>
                        </asp:PlaceHolder>
                        <div class="Clear">
                            <div class="divRight" style="width: 600px">
                                <div class="DivFieldSection" style="float: right; text-align: right;">
                                    <div class="Label Label1">
                                        <asp:Label ID="lblDetail" runat="server" Text="Label"></asp:Label>
                                    </div>
                                    <asp:TextBox runat="server" ID="txtDetail" CssClass="textbox" ToolTip="" Width="80px" />
                                    <span style="font-size: 23px; margin-right: 5px;"></span>
                                </div>
                            </div>
                        </div>
                    </asp:PlaceHolder>
                </ItemTemplate>
            </asp:Repeater>
        </asp:Panel>
        <div class="Clear">
            <div class="divRight" style="width: 600px">
                <asp:Button ID="btnSubmit" CssClass="Submit" runat="server" OnClick="btnSubmit_Click" Text="ثبت" />
            </div>
        </div>
        <asp:HiddenField ID="hfId" runat="server" />
    </asp:Panel>


    <script type="text/javascript">
        function Showalert(Msg) {
            alert(Msg);
        }
    </script>
</asp:Content>

