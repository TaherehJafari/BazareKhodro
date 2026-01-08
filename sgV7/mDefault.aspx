<%@ Page Language="C#" AutoEventWireup="true" CodeFile="mDefault.aspx.cs" Inherits="_mDefault" %>

<%@ Register Assembly="DevExpress.Web.ASPxTreeList.v15.2, Version=15.2.4.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web.ASPxTreeList" TagPrefix="dx" %>
<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.4.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dx" %>
<%@ Register Assembly="DevExpress.Web.ASPxTreeList.v15.2" Namespace="DevExpress.Web.ASPxTreeList" TagPrefix="dx" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <script type="text/javascript" language="javascript">
        function ButtonClickHandler(s, e) {
            if (e.buttonIndex == 0) {
                DropDownEdit.SetKeyValue(null);
                Alert($('.txtsearch').val());
                SynchronizeFocusedNode();
            }
        }
        function DropDownHandler(s, e) {
            SynchronizeFocusedNode();
        }
        function TreeListInitHandler(s, e) {
            SynchronizeFocusedNode();
        }
        function TreeListEndCallbackHandler(s, e) {
            DropDownEdit.SetKeyValue(TreeList.GetFocusedNodeKey())
            DropDownEdit.AdjustDropDownWindow();
            UpdateEditBox();
        }
        function TreeListNodeClickHandler(s, e) {
            DropDownEdit.SetKeyValue(e.nodeKey);
            DropDownEdit.SetText(TreeList.cpEmployeeNames[e.nodeKey]);
            DropDownEdit.HideDropDown();
        }
        function SynchronizeFocusedNode() {
            var keyValue = DropDownEdit.GetKeyValue();
            TreeList.SetFocusedNodeKey(keyValue);
            UpdateEditBox();
        }
        function UpdateEditBox() {
            var focusedEmployeeName = '';
            var nodeKey = TreeList.GetFocusedNodeKey();
            if (nodeKey != 'null' && nodeKey != '')
                focusedEmployeeName = TreeList.cpEmployeeNames[nodeKey];
            var employeeNameInEditBox = DropDownEdit.GetText();
            if (employeeNameInEditBox != focusedEmployeeName)
                DropDownEdit.SetText(focusedEmployeeName);
        }
    </script>
</head>
<body>
    <form id="form1" runat="server">
        <dx:ASPxDropDownEdit ID="DropDownEdit" runat="server" ClientInstanceName="DropDownEdit"
            Width="170px" AllowUserInput="False" EnableAnimation="False">
            <DropDownWindowStyle>
                <Border BorderWidth="0px" />
            </DropDownWindowStyle>
            <DropDownWindowTemplate>
                <asp:TextBox ID="txtsearch" CssClass="txtsearch" runat="server"></asp:TextBox>
                <dx:ASPxTreeList ID="TreeList" runat="server" AutoGenerateColumns="False" ClientInstanceName="TreeList"
                    OnCustomJSProperties="TreeList_CustomJSProperties" OnDataBound="TreeList_DataBound"
                    DataSourceID="dataSource" KeyFieldName="EmployeeID" ParentFieldName="ReportsTo">
                    <Border BorderStyle="Solid" />
                    <SettingsBehavior AllowFocusedNode="true" />
                    <SettingsEditing ConfirmDelete="true" />
                    <SettingsPager Mode="ShowAllNodes">
                    </SettingsPager>
                    <Columns>
                        <dx:TreeListTextColumn FieldName="FirstName" VisibleIndex="0">
                        </dx:TreeListTextColumn>
                        <dx:TreeListTextColumn FieldName="LastName" VisibleIndex="1">
                        </dx:TreeListTextColumn>
                        <dx:TreeListDateTimeColumn FieldName="HireDate" VisibleIndex="2">
                        </dx:TreeListDateTimeColumn>
                        <dx:TreeListTextColumn FieldName="ReportsTo" VisibleIndex="3" Visible="false">
                        </dx:TreeListTextColumn>
                    </Columns>
                    <ClientSideEvents Init="TreeListInitHandler" EndCallback="TreeListEndCallbackHandler"
                        NodeClick="TreeListNodeClickHandler" />
                </dx:ASPxTreeList>
            </DropDownWindowTemplate>
            <Buttons>
                <dx:EditButton Text="X"></dx:EditButton>
            </Buttons>

            <ClientSideEvents DropDown="DropDownHandler" ButtonClick="ButtonClickHandler" />
        </dx:ASPxDropDownEdit>
        <asp:AccessDataSource ID="dataSource" runat="server" DataFile="~/App_Data/nwind.mdb"
            SelectCommand="SELECT [EmployeeID], [LastName], [FirstName], [HireDate], [ReportsTo] FROM [Employees]"></asp:AccessDataSource>
    </form>
    <div class="table-cont">
        <div class="container">
            <h2 class="ordibehesht-font text-white d-flex table-title">
                <img src="/Themes/Temp226/assets/product-images/icons/size-icon.png" alt="" width="40" />
                <span style="margin-right: 1rem;">مشخصات فنی محصول </span></h2>
            <div class="row tablee">
                <div class="col-lg-7 col-md-7 col-sm-12 col-12 table-side">
                    <div class="yekan-font table-div">
                        <div class="row p-rel">
                            <div class="col-lg-9 col-md-9 col-sm-12 col-12 table-content" style="float: left;">
                                <div class="table-top">
                                    <p>ابعاد فرش(Carpet Size) <span>300x200</span></p>
                                </div>
                                <div class="table">
                                    <div class="d-flex table-head">
                                        <div>
                                            <p>ارتفاع</p>
                                            <p>Size H</p>
                                        </div>
                                        <div>
                                            <p>طول</p>
                                            <p>Size L</p>
                                        </div>
                                        <div>
                                            <p>عرض</p>
                                            <p>Size D</p>
                                        </div>
                                        <div>
                                            <p>تعداد ریل</p>
                                            <p>Capacity</p>
                                        </div>
                                    </div>
                                    <div class="d-flex table-body">
                                        <div dir="ltr">
                                            <p>340 cm</p>
                                            <p>340 cm</p>
                                            <p>340 cm</p>
                                        </div>
                                        <div dir="ltr">
                                            <p>620 cm</p>
                                            <p>620 cm</p>
                                            <p>620 cm</p>
                                        </div>
                                        <div dir="ltr">
                                            <p>85 cm</p>
                                            <p>115 cm</p>
                                            <p>145 cm</p>
                                        </div>
                                        <div dir="ltr">
                                            <p>10</p>
                                            <p>15</p>
                                            <p>20 </p>
                                        </div>
                                    </div>
                                </div>
                            </div>
                            <div class="col-lg-3 col-md-3 col-sm-3 col-3 side-cont">
                                <div class="table-side-head">
                                    <p>ریلی 3 دهنه</p>
                                </div>
                            </div>


                        </div>
                        <div class="row p-rel">
                            <div class="col-lg-9 col-md-9 col-sm-12 col-12 table-content" style="float: left">
                                <div class="table-top">
                                    <p>ابعاد فرش(Carpet Size) <span>300x400</span></p>
                                </div>
                                <div class="table">
                                    <div class="d-flex table-head">
                                        <div>
                                            <p>ارتفاع</p>
                                            <p>Size H</p>
                                        </div>
                                        <div>
                                            <p>طول</p>
                                            <p>Size L</p>
                                        </div>
                                        <div>
                                            <p>عرض</p>
                                            <p>Size D</p>
                                        </div>
                                        <div>
                                            <p>تعداد ریل</p>
                                            <p>Capacity</p>
                                        </div>
                                    </div>
                                    <div class="d-flex table-body">
                                        <div dir="ltr">
                                            <p>440 cm</p>
                                            <p>440 cm</p>
                                            <p>440 cm</p>
                                        </div>
                                        <div dir="ltr">
                                            <p>920 cm</p>
                                            <p>920 cm</p>
                                            <p>920 cm</p>
                                        </div>
                                        <div dir="ltr">
                                            <p>85 cm</p>
                                            <p>115 cm</p>
                                            <p>145 cm</p>
                                        </div>
                                        <div dir="ltr">
                                            <p>10 </p>
                                            <p>15 </p>
                                            <p>20 </p>
                                        </div>
                                    </div>
                                </div>
                            </div>
                            <div class="col-lg-3 col-md-3 col-sm-12 col-12 side-cont">
                                <div class="table-side-head">
                                    <p>ریلی 3 دهنه</p>
                                </div>
                            </div>


                        </div>
                        <div class="row p-rel">
                            <div class="col-lg-9 col-md-9 col-sm-12 col-12 table-content" style="float: left">
                                <div class="table-top">
                                    <p>ابعاد فرش(Carpet Size) <span>350x250</span></p>
                                </div>
                                <div class="table">
                                    <div class="d-flex table-head">
                                        <div>
                                            <p>ارتفاع</p>
                                            <p>Size H</p>
                                        </div>
                                        <div>
                                            <p>طول</p>
                                            <p>Size L</p>
                                        </div>
                                        <div>
                                            <p>عرض</p>
                                            <p>Size D</p>
                                        </div>
                                        <div>
                                            <p>تعداد ریل</p>
                                            <p>Capacity</p>
                                        </div>
                                    </div>
                                    <div class="d-flex table-body">
                                        <div dir="ltr">
                                            <p>390 cm</p>
                                            <p>390 cm</p>
                                            <p>390 cm</p>
                                        </div>
                                        <div dir="ltr">
                                            <p>770 cm</p>
                                            <p>770 cm</p>
                                            <p>770 cm</p>
                                        </div>
                                        <div dir="ltr">
                                            <p>85 cm</p>
                                            <p>115 cm</p>
                                            <p>145 cm</p>
                                        </div>
                                        <div dir="ltr">
                                            <p>10 </p>
                                            <p>15 </p>
                                            <p>20 </p>
                                        </div>
                                    </div>
                                </div>
                            </div>
                            <div class="col-lg-3 col-md-3 col-sm-3 col-3 side-cont">
                                <div class="table-side-head">
                                    <p>ریلی 3 دهنه</p>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
                <div class="col-lg-5 col-md-5 col-sm-12 col-12 big-pattern"></div>
            </div>
        </div>
    </div>
    <br />
    <div class="container">
        <div class="row tablee first">
            <div class="col-lg-5 col-md-5 col-sm-12 col-12 video-top" style="padding: 0;">
                <h2 class="ordibehesht-font d-flex video-heading">
                    <img src="/Themes/Temp226/assets/product-images/icons/video-icon.png" alt="" width="50" />
                    فیلم محصول</h2>
                <br />
                <div class="video-cont">
                    <video src="/Themes/Temp226/assets/videos/video.mp4" controls="controls"></video>
                </div>
                <br />
                <br />
                <span class="red-border product">
                    <!-- Red Border -->
                </span>
            </div>
            <div class="col-lg-7 col-md-7 col-sm-12 col-12 moshavere">
                <div class="moshavere-width">
                    <div>
                        <img src="/Themes/Temp226/assets/product-images/icons/Layer4.png" alt="" width="50" />
                        <h2 class="ordibehesht-font video-heading">مشاوره و معرفی محصول</h2>
                    </div>
                    <div class="d-flex">
                        <div>
                            <p class="yekan-font desc-video">
                                لطفا شماره تماس خودرا وارد نمایید تا مشاورین ما در
                                    سریعترین زمان ممکن با شما تماس بگیرند
                            </p>
                            <div id="divSuccess" style="display: none" class="alert alert-success">
                                <img src="/Themes/Admin/Image/tik-min.png" style="width: 17%" alt="" />
                                اطلاعات شما با موفقیت ثبت شد
                            </div>
                            <div id="divMobInf">

                                <input class="yekan-font number-input" maxlength="11" onkeypress="return IsNumber(event)" placeholder="09xx xxx xxxx" dir="ltr" id="keywordSearch1" data-aspx-selectedformelement="true" />
                                <input class="yekan-font number-submit-input2" type="button" onclick="onClick(this)" value="ثبت" data-aspx-selectedformelement="true" />


                            </div>
                        </div>
                        <div>
                            <img src="/Themes/Temp226/assets/images/Layer-2.png" alt="" width="180" class="phone-contact-img" />
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>
    <br />
    <div class="container p-rel polygon-all">
        <div class="right-rect"></div>
        <div class="polygons-padding">
            <div style="text-align: center;">
                <div class="polygon">
                    <div>
                        <img src="/Themes/Temp226/assets/product-images/icons/PLAN.png" alt="" height="50" />
                    </div>
                    <h3 class="ordibehesht-font">بازدید دوره ای</h3>
                    <p class="yekan-font">درطی بازدید های دوره ای، وضعیت تجهیزات، به طور دائم به وسیله بازرسی های فنی کارکنان نصب و فنی،&nbsp;به منظور کاهش احتمال وقوع خرابی های ناگهانی، تحت نظارت قرار می گیرد</p>
                    <div class="polygon-link-cont">
                        <a href="#" class="polygon-link yekan-font">ادامه</a>
                    </div>
                </div>
                <div class="polygon">
                    <div>
                        <img src="/Themes/Temp226/assets/product-images/icons/C-S.png" alt="" height="50" />
                    </div>
                    <h3 class="ordibehesht-font">گارانتی و خدمات پس از فروش</h3>
                    <p class="yekan-font">&nbsp;هدف: تضمین کیفیت و ایجاد رضایت خاطر در مشتریان و همچنین ارائه خدمات پس از فروش محصول در جهت کسب رضایت مشتری و اطمینان از تولیدات ارائه شده&nbsp;می باشد</p>
                    <div class="polygon-link-cont">
                        <a href="#" class="polygon-link yekan-font">ادامه</a>
                    </div>
                </div>
                <div class="polygon">
                    <div>
                        <img src="/Themes/Temp226/assets/product-images/icons/lighting.png" alt="" height="50" />
                    </div>
                    <h3 class="ordibehesht-font">نورپردازی تخصصی فرش</h3>
                    <p class="yekan-font">نورپردازی با رنگ ها، طیف ها، گستره ها و لنزه های متنوع نیاز به دانش و درک تخصصی دارد. محموعه نوین تکنیک در این زمینه راهگشای شما خواهد بود</p>
                    <div class="polygon-link-cont">
                        <a href="#" class="polygon-link yekan-font">ادامه</a>
                    </div>
                </div>
            </div>
            <div class="double-polygons">
                <div class="polygon">
                    <div>
                        <img src="/Themes/Temp226/assets/product-images/icons/design.png" alt="" height="50" />
                    </div>
                    <h3 class="ordibehesht-font">طراحی تخصصی</h3>
                    <p class="yekan-font">خریدار می&nbsp;تواند قبل از نصب رگال های فرش، با در نظر گرفتن آیتم هایی مانند فضا، امکانات و سایر عوامل دخیل در جانمایی رگال ها، در فضای دو بعدی نمایشگاه خود را مشاهده نمایند</p>
                    <div class="polygon-link-cont">
                        <a href="#" class="polygon-link yekan-font">ادامه</a>
                    </div>
                </div>
                <div class="polygon">
                    <div>
                        <img src="/Themes/Temp226/assets/product-images/icons/taahod-kari.png" alt="" height="50" />
                    </div>
                    <h3 class="ordibehesht-font">ارتقاء محصولات</h3>
                    <p class="yekan-font">مجموعه نوین تکنیک در هر زمان با توجه به نیاز شما به محصولات و با در نظر گرفتن تخفیف ویژه، تجهیزات خریداری شده قبلی شما را ارتقاء خواهد داد</p>
                    <div class="polygon-link-cont">
                        <a href="#" class="polygon-link yekan-font">ادامه</a>
                    </div>
                </div>
            </div>
        </div>
        <div class="left-rect"></div>
    </div>

</body>
</html>
