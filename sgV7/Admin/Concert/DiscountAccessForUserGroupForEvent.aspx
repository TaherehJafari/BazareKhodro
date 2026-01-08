<%@ Page Title="" Language="C#" EnableEventValidation="false" AutoEventWireup="true" CodeFile="DiscountAccessForUserGroupForEvent.aspx.cs" Inherits="Admin_Concert_DiscountAccessForUserGroupForEvent" %>

<%@ Register Assembly="DevExpress.Web.ASPxTreeList.v15.2, Version=15.2.4.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web.ASPxTreeList" TagPrefix="dx" %>
<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.4.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dx" %>
<%@ Register Assembly="DevExpress.Web.ASPxTreeList.v15.2" Namespace="DevExpress.Web.ASPxTreeList" TagPrefix="dx" %>

<%@ Register Src="~/Admin/Pager.ascx" TagPrefix="custom" TagName="Pager" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <title></title>
    <script src="../../Themes/Admin/Js/Grid.js"></script>
    <link href="../../Themes/Admin/Styles/FullStyle.css" rel="stylesheet" />
    <script>
        function SuccessSubmit(Msg) {
            window.top.window.RefreshPage();
        }

        function fail(Msg) {
            alert(Msg);
        }

        function SelectAllCheckboxes(chk) {
            $('#<%=grdUserAccess.ClientID %>').find("input:checkbox[Id*=chbDelete]").each(function () {

                if (this != chk) {
                    this.checked = chk.checked;
                }
            });
        }
        function DeleteAll(chk) {
            var isSelected = 0;
            $('#<%=grdUserAccess.ClientID %>').find("input:checkbox[Id*=chbDelete]").each(function () {
                if (this.checked == true) {
                    isSelected = 1;
                }
            });
            if (isSelected == 0) {
                alert('هیچ سطری انتخاب نشده است ');
                return false;
            }
            else {
                if (confirm('آیا برای حذف دسترسی مطمئن هستید؟') == true)
                    return true;
                else
                    return false;

            }
        }
        function SelectAll(chk) {
            var isSelected = 0;
            $('#<%=grdUserAccess.ClientID %>').find("input:checkbox[Id*=chbDelete]").each(function () {
                if (this.checked == true) {
                    isSelected = 1;
                }
            });
            if (isSelected == 0) {
                alert('هیچ سطری انتخاب نشده است ');
                return false;
            }
            else {
                if (confirm('آیا برای اعمال دسترسی مطمئن هستید؟') == true)
                    return true;
                else
                    return false;

            }
        }

        function OpenEditHallPayment(HallAccessId, Id, UserGroupId, ForAll, Name) {


            $("#Add").empty();
            $("#Add").append('<iframe id="I1"   onload = "setIframeHeight( this.id )"  style="border: 1px dotted #000000; background-color: White;width:750px;height:400px; name="I1" src=AddHallPayment.aspx?Id=' + Id + '&HallAccessId=' + HallAccessId + '&OldUserGroupId=' + UserGroupId + '&ForAll=' + ForAll + '&Name=' + Name.replace(/\s/g, '+') + '></iframe>');
            $("#Add").dialog('open');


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
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <div id="Add" style="overflow: none; display: none">
    </div>

    <asp:Panel ID="Panel3" GroupingText="" Style="direction: rtl; font-family: Tahoma"
        runat="server">

        <asp:Panel ID="Panel1" GroupingText="مدیریت دسترسی کد های تخفیف برای گروه های کاربری" Style="direction: rtl" runat="server">
            <asp:UpdatePanel ID="UpdatePanel" runat="server" UpdateMode="Conditional">
                <Triggers>
                    <asp:AsyncPostBackTrigger ControlID="btnSubmit" EventName="Click" />
                </Triggers>
                <ContentTemplate>

                    <asp:Panel ID="pnlSearch" GroupingText="جست و جو" Style="direction: rtl;" CssClass="innerserchdiv"
                        runat="server">
                        <table class="Search search-wrapper" style="width: 100%">

                            <tr>
                                <td>برنامه  :
                                </td>
                                <td>

                                    <dx:ASPxComboBox ID="drpCategoryEvent" Style="margin-bottom: 7px;" Width="240px" RightToLeft="True" IncrementalFilteringMode="Contains" AutoPostBack="true" CssClass="combodevex" OnSelectedIndexChanged="drpCategoryEvent_SelectedIndexChanged" runat="server" ValueType="System.String"></dx:ASPxComboBox>
                                </td>
                                <td>سانس </td>
                                <td>
                                    <dx:ASPxComboBox ID="drpSans" RightToLeft="True" IncrementalFilteringMode="Contains" CssClass="combodevex" AutoPostBack="true" OnSelectedIndexChanged="drpSans_SelectedIndexChanged" runat="server" ValueType="System.String"></dx:ASPxComboBox>
                                </td>
                                  <td>جایگاه</td>
                                <td>
                                    <dx:ASPxComboBox ID="drpBlock" RightToLeft="True" IncrementalFilteringMode="Contains" CssClass="combodevex" runat="server" ValueType="System.String"></dx:ASPxComboBox>

                                </td>
                                  <td>شماره موبایل</td>
                                <td>
                                    <asp:TextBox ID="txtMobile" Width="130px" runat="server"></asp:TextBox>

                                </td>
                            </tr>
                            <tr>
                                <td align="left">&nbsp;</td>
                                <td align="right">

                                    <asp:Button ID="btnSubmit" CssClass="Submit" runat="server" Text="مشاهده" OnClick="btnSubmit_Click" />
                                </td>
                                <td></td>
                                <td>&nbsp;</td>
                            </tr>
                        </table>

                    </asp:Panel>
                    <div class="DivFieldSection">

                        <asp:ImageButton ID="btnBack" ImageUrl="~/Themes/Admintheme/Image/back.png"
                            data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="بازگشت" ToolTip="بازگشت"
                            runat="server" />

                    </div>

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

                        <asp:GridView ID="grdUserAccess" runat="server" PagerStyle-CssClass="FooterGrid" AllowPaging="true" PageSize="500"
                            PagerSettings-Visible="false" Width="100%" HeaderStyle-CssClass="HeadGrid" AutoGenerateColumns="False"
                            DataKeyNames="Id" OnPageIndexChanging="grdUserAccess_PageIndexChanging" OnRowCommand="grdUserAccess_RowCommand">
                            <Columns>
                                <asp:TemplateField ItemStyle-Width="6%">
                                    <HeaderTemplate>
                                        <table cellpadding="0" cellspacing="0" style="width: 100%">
                                            <tr>
                                                <td>
                                                    <asp:CheckBox ID="chbSelectAll" onclick="javascript:SelectAllCheckboxes(this);" runat="server" />
                                                </td>
                                                <td>
                                                    <asp:ImageButton ID="imgBtnDelete" CommandName="SelectAllRow" ImageUrl="~/Themes/Admintheme/Image/Grid/listicon.png"
                                                        OnClientClick="javascript:return SelectAll(this)" runat="server" Visible='<%#(bool)Check(1) %>' />
                                                </td>
                                                 <td>
                                                <asp:ImageButton ID="imgdel" CommandName="DeleteAllRow" ImageUrl="~/Themes/Admintheme/Image/Grid/deletet.png"
                                                    OnClientClick="javascript:return DeleteAll(this)" runat="server" Visible='<%#(bool)Check(1) %>' />
                                            </td>
                                            </tr>
                                        </table>
                                    </HeaderTemplate>
                                    <ItemTemplate>
                                        <asp:CheckBox ID="chbDelete" runat="server" />
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:BoundField DataField="RowNumber" HeaderText="ردیف" SortExpression="RowNumber" />

                                <asp:TemplateField ItemStyle-Width="20%" HeaderStyle-CssClass="gridHeader" HeaderText="سانس " ItemStyle-CssClass="gridCell">
                                    <ItemTemplate>
                                        <asp:Label ID="lblEventDay" runat="server" Style="text-decoration: none;"><%#Eval("EventDayName").ToString() %></asp:Label>
                                    </ItemTemplate>
                                    <HeaderStyle CssClass="gridHeader" />
                                    <ItemStyle CssClass="gridCell" />
                                </asp:TemplateField>
                                <asp:TemplateField ItemStyle-Width="12%" HeaderStyle-CssClass="gridHeader" HeaderText="جایگاه" ItemStyle-CssClass="gridCell">
                                    <ItemTemplate>
                                        <asp:Label ID="lblBlock" runat="server" Style="text-decoration: none;"><%#Eval("BlockName").ToString() %></asp:Label>
                                    </ItemTemplate>
                                    <HeaderStyle CssClass="gridHeader" />
                                    <ItemStyle CssClass="gridCell" />
                                </asp:TemplateField>
                                <asp:TemplateField ItemStyle-Width="17%" HeaderStyle-CssClass="gridHeader" HeaderText="صندلی" ItemStyle-CssClass="gridCell">
                                    <ItemTemplate>
                                        <asp:Label ID="lblchair" runat="server" Style="text-decoration: none;"><%#"ردیف :"+Eval("Radif")+"_"+"صندلی :"+Eval("ChairInRadif") %></asp:Label>
                                    </ItemTemplate>
                                    <HeaderStyle CssClass="gridHeader" />
                                    <ItemStyle CssClass="gridCell" />
                                </asp:TemplateField>
                                <asp:TemplateField ItemStyle-Width="12%" HeaderStyle-CssClass="gridHeader" HeaderText="گروه کاربری" ItemStyle-CssClass="gridCell">
                                    <ItemTemplate>
                                        <asp:Label ID="lblUserGroupTitle" runat="server" Style="text-decoration: none;"><%#Eval("UserGroupTitle").ToString() %></asp:Label>
                                    </ItemTemplate>
                                    <HeaderStyle CssClass="gridHeader" />
                                    <ItemStyle CssClass="gridCell" />
                                </asp:TemplateField>
                                <asp:TemplateField ItemStyle-Width="12%" HeaderStyle-CssClass="gridHeader" HeaderText="کد ملی (موبایل)" ItemStyle-CssClass="gridCell">
                                    <ItemTemplate>
                                        <asp:Label ID="lblNationCode" runat="server" Style="text-decoration: none;"><%#Eval("NationCode").ToString() %></asp:Label>
                                    </ItemTemplate>
                                    <HeaderStyle CssClass="gridHeader" />
                                    <ItemStyle CssClass="gridCell" />
                                </asp:TemplateField>
                                <asp:TemplateField HeaderStyle-CssClass="gridHeader" HeaderText="تاریخ شروع دسترسی " ItemStyle-CssClass="gridCell">
                                    <ItemTemplate>
                                        <asp:HyperLink ID="hyExpireStartDate" runat="server" Style="text-decoration: none;"><%#Function.ConvertToShamsi((DateTime)Eval("StartDate"))%></asp:HyperLink>
                                    </ItemTemplate>
                                    <HeaderStyle CssClass="gridHeader" />
                                    <ItemStyle CssClass="gridCell" />
                                </asp:TemplateField>
                                <asp:TemplateField HeaderStyle-CssClass="gridHeader" HeaderText="تاریخ انقضای دسترسی " ItemStyle-CssClass="gridCell">
                                    <ItemTemplate>
                                        <asp:HyperLink ID="HyperLink4" runat="server" Style="text-decoration: none;"><%#Function.ConvertToShamsi((DateTime)Eval("ExpireDate"))%></asp:HyperLink>
                                    </ItemTemplate>
                                    <HeaderStyle CssClass="gridHeader" />
                                    <ItemStyle CssClass="gridCell" />
                                </asp:TemplateField>
                                <asp:TemplateField HeaderStyle-CssClass="gridHeader" HeaderText="وضعیت اعمال شدن" ItemStyle-CssClass="gridCell">
                                    <ItemTemplate>
                                        <asp:ImageButton ID="ImageButton6"
                                            ImageUrl='<%#Eval("HasAccess").ToString()=="1"?"~/Themes/Admin/Image/checked.png":"~/Themes/Admin/Image/uncheck.png" %>' CommandName="DiscountAccess" CommandArgument='<%#Eval("EventAccessId").ToString()%>'
                                            data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="اعمال شدن تخفیف" ToolTip="اعمال شدن تخفیف"
                                            Width="15px" runat="server" />
                                    </ItemTemplate>
                                    <HeaderStyle CssClass="gridHeader" />
                                    <ItemStyle CssClass="gridCell" />
                                </asp:TemplateField>
                                <%--<asp:TemplateField ItemStyle-Width="20%">
                                    <ItemTemplate>
                                        <asp:ImageButton ID="ImageButton6" Visible='<%#(bool)Check(113) %>'
                                            ImageUrl="~/Themes/Admintheme/Image/Grid/Reduce_Cost_Low_Price-32.png" CommandName="DiscountAccess" CommandArgument='<%#Eval("EventAccessId").ToString()%>'
                                            data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="دسترسی تخفیف" ToolTip="دسترسی تخفیف"
                                            Width="15px" runat="server" />

                                    </ItemTemplate>
                                    <ItemStyle></ItemStyle>
                                </asp:TemplateField>--%>
                            </Columns>
                            <EmptyDataTemplate>
                                تاکنون هیچ اطلاعاتی ثبت نشده است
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

                </ContentTemplate>
            </asp:UpdatePanel>
        </asp:Panel>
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

