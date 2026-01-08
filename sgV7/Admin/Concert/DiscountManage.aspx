<%@ Page Title="" Language="C#" AutoEventWireup="true" CodeFile="DiscountManage.aspx.cs" Inherits="Admin_Concert_DiscountManage" %>

<%@ Register Assembly="DevExpress.Web.ASPxTreeList.v15.2, Version=15.2.4.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web.ASPxTreeList" TagPrefix="dx" %>
<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.4.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dx" %>
<%@ Register Assembly="DevExpress.Web.ASPxTreeList.v15.2" Namespace="DevExpress.Web.ASPxTreeList" TagPrefix="dx" %>
<%@ Register Src="~/Admin/Pager.ascx" TagPrefix="custom" TagName="Pager" %>
<%@ Register Assembly="Heidarpour.WebControlUI" Namespace="Heidarpour.WebControlUI" TagPrefix="rhp" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>


<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <title></title>
    <script src="/Themes/Admin/Js/Grid.js"></script>

    <script type="text/javascript">

        function ShowPanelSearch() {
            if (document.getElementById("<%=pnlSearch.ClientID%>").style.display == "none")
                document.getElementById("<%=pnlSearch.ClientID%>").style.display = "Inline";
            else
                document.getElementById("<%=pnlSearch.ClientID%>").style.display = "none";

        }

        function getParameterByName(name, url) {
            if (!url) {
                url = window.location.href;
            }
            name = name.replace(/[\[\]]/g, "\\$&");
            var regex = new RegExp("[?&]" + name + "(=([^&#]*)|&|#|$)"),
                results = regex.exec(url);
            if (!results) return null;
            if (!results[2]) return '';
            return decodeURIComponent(results[2].replace(/\+/g, " "));
        }

        function RefreshPage() {
            var button = document.getElementById("<%= btnRefresh.ClientID %>");

            __doPostBack(button.name, "OnClick");

            $("#Add").dialog('close');
        }

        function SelectAllCheckboxes(chk) {
            $('#<%=grdDiscount.ClientID %>').find("input:checkbox[Id*=chbDelete]").each(function () {

                if (this != chk) {
                    this.checked = chk.checked;
                }
            });
        }
        function SuccessSubmit() {
            window.top.window.RefreshPage();
        }

        function fail(Msg) {
            //success(Msg);
            alert(Msg);
        }



    </script>
    <script type="text/javascript">
        function pageLoad() {
            Sys.WebForms.PageRequestManager.getInstance().add_endRequest(endRequestHandler);

            function endRequestHandler() {
                $find('PanelPopUpBI').show();
            }
        }
    </script>
    <style>
        .undersearch td {
            padding: 0 !important;
            color: #333;
            border: 0;
        }


        .dxeEditArea.dxeEditAreaSys, .dxic, .dxeButtonEdit.combodevex, .undersearch, .dxic {
            outline: 0 none;
            border-radius: 4px;
            -o-border-radius: 4px;
            -ms-border-radius: 4px;
            -webkit-border-radius: 4px;
            -moz-border-radius: 4px;
            border: solid 0 !important;
        }

        .dx {
            float: right;
            width: 30px;
        }

        .dxeButtonEditButton, .dxeSpinIncButton, .dxeSpinDecButton, .dxeSpinLargeIncButton, .dxeSpinLargeDecButton {
            border-radius: 4px;
            -o-border-radius: 4px;
            -ms-border-radius: 4px;
            -webkit-border-radius: 4px;
            -moz-border-radius: 4px;
        }



        .dxeButtonLeft.dxeButtonEditButton.dxeButtonEditButtonHover, .dxeButtonLeft.dxeButtonEditButton.dxeButtonEditButtonHover, .dxeButtonEditButton {
            /*border: none !important;*/
        }

        .dxeListBoxItem {
            color: black !important;
        }

        .Search td {
            padding: 0 5px 0 0 !important;
        }



        /*.bg-odd:nth-last-of-type(2n) {
            background: #e6e6e6;
            border-bottom: 1px solid #ccc;
                padding-bottom: 15px;
        }*/
    </style>
    <style type="text/css">
        .WhiteBG {
            background-color: White;
        }

        .modalpopup {
            background-color: #ADADAD;
            filter: Alpha(Opacity=70);
            opacity: 0.70;
            -moz-opacity: 0.70;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div id="Add" style="overflow: none; display: none">
    </div>
    <asp:HiddenField ID="hfDiscountId" runat="server"></asp:HiddenField>

    <asp:Panel ID="Panel3" GroupingText="" Style="direction: rtl; font-family: Tahoma" runat="server">
        <asp:UpdatePanel ID="UpdatePanel" runat="server" UpdateMode="Conditional">
            <Triggers>
                <asp:AsyncPostBackTrigger ControlID="btnRefresh" EventName="Click" />
                <asp:AsyncPostBackTrigger ControlID="btnAdd" EventName="Click" />
                <asp:AsyncPostBackTrigger ControlID="btnSubmit" EventName="Click" />


            </Triggers>
            <ContentTemplate>

                <asp:Panel ID="Panel1" GroupingText="مدیریت تخفیف" Style="direction: rtl" runat="server">
                    <div style="direction: rtl; border: 1px #8bdfdf solid; border-radius: 12px; width: 50%; padding: 5px; text-align: right !important">
                        <asp:RadioButtonList ID="rbSelectType" name="rbSelectType" CssClass="myrbl" clientmode="static" runat="server" RepeatColumns="1" AutoPostBack="True" OnSelectedIndexChanged="rbSelectType_SelectedIndexChanged">
                            <asp:ListItem Value="0" Selected="True">مشاهده تخفیف های تعریف شده برای برنامه ها</asp:ListItem>
                            <asp:ListItem Value="1" style="display:none;">مشاهده تخفیف های تعریف شده برای سالن های ورزشی</asp:ListItem>
                            <asp:ListItem Value="3">مشاهده تخفیف های تعریف شده برای سالن های اجتماعات</asp:ListItem>
                            <asp:ListItem Value="5">مشاهده تخفیف های تعریف شده برای مکان های تفریحی</asp:ListItem>
                            <asp:ListItem Value="6">مشاهده تخفیف های تعریف شده برای باغ های بانوان</asp:ListItem>
                            <asp:ListItem Value="7">مشاهده تخفیف های تعریف شده برای میعاد های شبانه</asp:ListItem>
                            <asp:ListItem Value="8">مشاهده تخفیف های تعریف شده برای خانه خلاقیت</asp:ListItem>
                        </asp:RadioButtonList>
                    </div>
                    <br />
                    <asp:Panel ID="pnlSearch" GroupingText="جست و جو" Style="direction: rtl; display: none" CssClass="innerserchdiv"
                        runat="server">
                        <table class="Search search-wrapper" style="width: 100%">
                            <tr>
                                <td>کد تخفیف:
                                </td>
                                <td>
                                    <asp:TextBox ID="txtCode" Style="width: 200px" runat="server"></asp:TextBox>
                                </td>
                                <td>وضعیت فعال:
                                </td>
                                <td>
                                    <asp:RadioButtonList ID="rblActiveStatus" runat="server" RepeatDirection="Horizontal">
                                        <asp:ListItem Value="1">فعال</asp:ListItem>
                                        <asp:ListItem Value="0">غیرفعال</asp:ListItem>
                                    </asp:RadioButtonList>
                                </td>
                                <td></td>
                                <td></td>
                            </tr>
                            <tr>
                                <td>
                                    <asp:Label runat="server" ID="lblTitledrpEventHall"></asp:Label>
                                </td>
                                <td>
                                    <dx:ASPxComboBox ID="drpEvent" Style="margin-bottom: 7px;" Width="240px" RightToLeft="True" IncrementalFilteringMode="Contains" AutoPostBack="true" CssClass="combodevex" OnSelectedIndexChanged="drpEvent_SelectedIndexChanged" runat="server" ValueType="System.String"></dx:ASPxComboBox>

                                </td>
                                <td>
                                    <asp:Label runat="server" ID="lblTitleSansHallSport"></asp:Label>
                                </td>
                                <td>
                                    <dx:ASPxComboBox ID="drpSans" Style="margin-bottom: 7px; border: 1px solid black !important; background-color: #eee6; padding: 5px;" RightToLeft="True" IncrementalFilteringMode="Contains" OnSelectedIndexChanged="drpSans_SelectedIndexChanged" CssClass="combodevex" AutoPostBack="true" runat="server" ValueType="System.String"></dx:ASPxComboBox>

                                </td>
                                <td>
                                    <asp:Label runat="server" ID="lblTitleBlockHallSans"></asp:Label></td>
                                <td>
                                    <dx:ASPxComboBox ID="drpBlock" Style="margin-bottom: 7px; border: 1px solid black !important; background-color: #eee6; padding: 5px;" RightToLeft="True" IncrementalFilteringMode="Contains" CssClass="combodevex" AutoPostBack="true" runat="server" ValueType="System.String"></dx:ASPxComboBox>

                                </td>
                            </tr>
                            <tr>
                                <td>تاریخ اعتبار از:
                                </td>
                                <td>
                                    <rhp:DatePicker ID="StartDate" runat="server" DatePersian="" LabelText=""
                                        lang="fa-IR" MaxLength="10" placeholder="آیکون را کلیک نمایید" ShowOthers="False"
                                        ShowWeekNumbers="False" ToolTip="برای انتخاب روی آیکون کلیک نمایید"></rhp:DatePicker>
                                </td>
                                <td>تاریخ اعتبار تا:
                                </td>
                                <td>
                                    <rhp:DatePicker ID="EndDate" runat="server" DatePersian="" LabelText=""
                                        lang="fa-IR" MaxLength="10" placeholder="آیکون را کلیک نمایید" ShowOthers="False"
                                        ShowWeekNumbers="False" ToolTip="برای انتخاب روی آیکون کلیک نمایید"></rhp:DatePicker>
                                </td>
                                <td></td>
                                <td></td>
                            </tr>

                            <tr>
                                <td align="left">&nbsp;</td>
                                <td align="right">

                                    <asp:Button ID="btnSubmit" CssClass="Submit" runat="server" Text="جست و جو" OnClick="btnSubmit_Click" />
                                </td>
                                <td></td>
                                <td>&nbsp;</td>
                            </tr>
                        </table>

                    </asp:Panel>
                    &nbsp;
            <div class="DivFieldSection">

                <%-- OpenAddBlockwithHallType--%>

                <asp:ImageButton ID="btnAdd" ImageUrl="~/Themes/Admintheme/Image/add.png" OnClientClick="OpenAdd('','AddDiscount.aspx');"
                    data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="جدید" ToolTip="جدید"
                    runat="server" />

                <input id="btnSearch" type="button" onclick="ShowPanelSearch();" class="Add" value=" "
                    data-toggle="tooltip" data-original-title="Default tooltip" title="جستجو" />


                <asp:ImageButton ID="btnRefresh" CausesValidation="false" OnClick="btnRefresh_Click"
                    ImageUrl="~/Themes/Admintheme/Image/Refresh.png" runat="server"
                    data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="به روز رسانی" ToolTip="به روز رسانی" />


            </div>
                </asp:Panel>
                <asp:Panel ID="Panel2" GroupingText=" " Style="direction: rtl" runat="server" CssClass="table-data">

                    <asp:UpdateProgress ID="updateProgress" runat="server">
                        <ProgressTemplate>
                            <div>
                                <div class="raDiv">
                                </div>
                                <div class="raTransp">
                                </div>
                            </div>
                        </ProgressTemplate>
                    </asp:UpdateProgress>


                    <asp:GridView ID="grdDiscount" runat="server" PagerStyle-CssClass="FooterGrid" AllowPaging="true" OnRowDataBound="OnRowDataBound"
                        PagerSettings-Visible="false" Width="100%" HeaderStyle-CssClass="HeadGrid" AutoGenerateColumns="False" PageSize="25"
                        DataKeyNames="Id" OnPageIndexChanging="grdDiscount_PageIndexChanging" OnRowCommand="grdDiscount_RowCommand">
                        <Columns>
                            <asp:BoundField DataField="RowNumber" HeaderText="ردیف" SortExpression="RowNumber" />
                            <asp:BoundField DataField="Title" HeaderText="عنوان" />
                            <asp:BoundField DataField="Code" HeaderText="کد تخفیف" />
                             <asp:TemplateField HeaderText="نوع">
                                <ItemTemplate>
                                   
                                    <asp:Label ID="lblType" Text='<%#Eval("IsForUserGroup").ToString()=="True"?Eval("Name").ToString()+"(گروه کاربری)":Eval("Name").ToString() %>' runat="server"></asp:Label>

                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:BoundField DataField="AmountType" DataFormatString="{0:N0}" HeaderText="مقدار" />
                            <asp:TemplateField HeaderText="تعداد استفاده">
                                <ItemTemplate>
                                    <asp:Label ID="lblDiscountForHall" runat="server" Visible="false" Text='<%# Eval("DiscountForHall").ToString() %>'></asp:Label>
                                    <asp:Label ID="Label1" Text='<%#Eval("CountUsed").ToString() %>' runat="server"></asp:Label>

                                </ItemTemplate>
                            </asp:TemplateField>
                            <%--<asp:BoundField DataField="CountUsed" HeaderText="" />--%>
                            <asp:TemplateField HeaderText="تاریخ شروع اعتبار">
                                <ItemTemplate>
                                    <asp:Label ID="lblStartDate" Text='<%#Eval("StartDate").ToString().Length==0?"":Function.ConvertToShamsi(DateTime.Parse(Eval("StartDate").ToString())) %>' runat="server"></asp:Label>

                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="تاریخ پایان اعتبار">
                                <ItemTemplate>
                                    <asp:Label ID="lblEndDate" Text='<%#Eval("EndDate").ToString().Length==0?"":Function.ConvertToShamsi(DateTime.Parse(Eval("EndDate").ToString()))  %>' runat="server"></asp:Label>


                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:BoundField DataField="Validation" HeaderText="وضعیت " />

                            <asp:TemplateField>
                                <ItemTemplate>
                                    <asp:ImageButton ID="lnkDownload" Style='<%#(Boolean.Parse(Eval("DiscountForHall").ToString())|| Boolean.Parse(Eval("DiscountForConferenceHall").ToString()) || Boolean.Parse(Eval("DiscountForPlace").ToString()) || Boolean.Parse(Eval("DiscountForGarden").ToString()) || Boolean.Parse(Eval("DiscountForMead").ToString()) || Boolean.Parse(Eval("DiscountForCreativeHouse").ToString())  ) ?"display :inline-block": "display:none" %>'
                                        ImageUrl="~/Themes/Admintheme/Image/Grid/formsetting.png" Visible='<%#(bool)Check(113) %>' CommandName="SelectAccess" CommandArgument='<%#Eval("Id").ToString()+"~"+Eval("Title").ToString()+"~"+Eval("HallType").ToString() %>'
                                        data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="اعمال تخفیف به صورت آزاد روی سالن ها/اماکن " ToolTip="اعمال تخفیف به صورت آزاد روی سالن ها/اماکن"
                                        Width="15px" runat="server" />

                                    <asp:ImageButton ID="ImageButton1" Style='<%#(  Boolean.Parse(Eval("DiscountForHall").ToString()) || Boolean.Parse(Eval("DiscountForConferenceHall").ToString()) || Boolean.Parse(Eval("DiscountForPlace").ToString()) || Boolean.Parse(Eval("DiscountForGarden").ToString()) || Boolean.Parse(Eval("DiscountForMead").ToString()) || Boolean.Parse(Eval("DiscountForCreativeHouse").ToString()) || (Eval("HallType").ToString()=="0" && Eval("IsForUserGroup").ToString()=="True" )) ?"display :inline-block": "display:none" %>'
                                        ImageUrl="~/Themes/Admintheme/Image/Grid/UserGroup.png" Visible='<%#(bool)Check(104) %>' CommandName="Select" CommandArgument='<%#Eval("Id").ToString()+"~"+Eval("Title").ToString()+"~"+Eval("HallType").ToString()%>'
                                        data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="دسترسی گروه های کاربری " ToolTip="دسترسی گروه های کاربری"
                                        Width="15px" runat="server" />



                                    <asp:ImageButton ID="btnEdit" CommandName="EditRow" runat="server" ImageUrl="~/Themes/Admintheme/Image/Grid/edit.png"
                                        data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="ویرایش" ToolTip="ویرایش"
                                        Width="15px" Height="15px" CommandArgument='<%#Eval("Id")%>' Visible='<%#(bool)Check(2) %>' />

                                    <asp:ImageButton ID="imgBtnDelete" OnClientClick="javascript:return selectedRowInGridView(this)"
                                        CommandName="DeleteRow" ImageUrl="~/Themes/Admintheme/Image/Grid/delete.png" Visible='<%#(bool)Check(1) %>'
                                        data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="حذف" ToolTip="حذف"
                                        CommandArgument='<%# Eval("Id")%>' Width="15px" runat="server" />

                                    <asp:ImageButton ID="btnGetlistUseddiscount" CommandName="showUsedDiscount" Style='<%#(Eval("TypeDiscount").ToString()=="1") ?"display :inline-block": "display:none" %>' runat="server" ImageUrl="~/Themes/Admintheme/Image/Grid/detail.png"
                                        data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="استفاده کنندگان کد تخفیف" ToolTip="استفاده کنندگان کد تخفیف"
                                        Width="15px" Height="15px" CommandArgument='<%#Eval("Id")%>' Visible='<%#(bool)Check(2) %>' />


                                </ItemTemplate>
                                <ItemStyle></ItemStyle>
                            </asp:TemplateField>


                        </Columns>
                        <EmptyDataTemplate>
                            رکوردی یافت نشد
                        </EmptyDataTemplate>
                        <HeaderStyle CssClass="HeadGrid" />
                        <PagerSettings Position="TopAndBottom" />
                    </asp:GridView>


                    <div class="footer-data">
                        <asp:PlaceHolder ID="Pg" runat="server">
                            <custom:Pager ID="custPager" runat="server" NewPageSize="1" OnPageChanged="custPager_PageChanged" />
                        </asp:PlaceHolder>
                    </div>

                </asp:Panel>





                <asp:Panel ID="pnlUsedDiscoutCode" GroupingText=" " Style="direction: rtl" runat="server" Visible="false" CssClass="table-data">

                    <asp:UpdateProgress ID="updateProgress1" runat="server">
                        <ProgressTemplate>
                            <div>
                                <div class="raDiv">
                                </div>
                                <div class="raTransp">
                                </div>
                            </div>
                        </ProgressTemplate>
                    </asp:UpdateProgress>




                    <asp:GridView ID="grUsedDiscoutCode" runat="server" PagerStyle-CssClass="FooterGrid" AllowPaging="true"
                        PagerSettings-Visible="false" Width="100%" HeaderStyle-CssClass="HeadGrid" AutoGenerateColumns="False" PageSize="25"
                        DataKeyNames="TicketId">
                        <Columns>
                            <asp:BoundField DataField="RowNumber" HeaderText="ردیف" />
                            <asp:BoundField DataField="TicketId" HeaderText="کد فاکتور" />
                            <asp:BoundField DataField="CountTicket" HeaderText="تعداد بلیت" />
                            <asp:BoundField DataField="TypeBuyer" HeaderText="خرید کاربر/خرید مدیر" />
                            <asp:BoundField DataField="TypeBuy" HeaderText="وضعیت خرید" />
                            <asp:TemplateField HeaderText="تاریخ ثبت فاکتور">
                                <ItemTemplate>
                                    <asp:Label ID="lblDate" Text='<%#Eval("DatetTime").ToString().Length==0?"":Function.ConvertToShamsi(DateTime.Parse(Eval("DatetTime").ToString())) %>' runat="server"></asp:Label>

                                </ItemTemplate>
                            </asp:TemplateField>


                        </Columns>
                        <EmptyDataTemplate>
                            رکوردی یافت نشد
                        </EmptyDataTemplate>
                        <HeaderStyle CssClass="HeadGrid" />
                        <PagerSettings Position="TopAndBottom" />
                    </asp:GridView>


                    <div class="footer-data">
                        <asp:PlaceHolder ID="plcUsedDiscoutCode" runat="server">
                            <custom:Pager ID="pgUsedDiscoutCode" runat="server" NewPageSize="1" OnPageChanged="pgUsedDiscoutCode_PageChanged" />
                        </asp:PlaceHolder>
                    </div>

                </asp:Panel>

            </ContentTemplate>
        </asp:UpdatePanel>

    </asp:Panel>




    <script type="text/javascript">
        $(document).ready(function () {
            $("#Add").dialog({
                autoOpen: false,
                width: 800,
                modal: true


            });
        });

        function pageLoad(sender, args) {
            if (args.get_isPartialLoad()) {
                $("#Add").dialog({
                    autoOpen: false,
                    width: 800,
                    modal: true


                });
            }
        }
    </script>
</asp:Content>

