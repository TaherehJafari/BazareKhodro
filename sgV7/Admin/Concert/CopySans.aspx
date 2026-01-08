<%@ Page Title="" Language="C#"  AutoEventWireup="true"   CodeFile="CopySans.aspx.cs" Inherits="Admin_Concert_CopySans" %>

<%@ Register Src="~/Admin/Pager.ascx" TagPrefix="custom" TagName="Pager" %>
<%@ Register Assembly="TimePicker" Namespace="MKB.TimePicker" TagPrefix="cc1" %>
<%@ Register Assembly="Heidarpour.WebControlUI" Namespace="Heidarpour.WebControlUI" TagPrefix="rhp" %>
<%@ Register Assembly="HRaz.MessageBox" Namespace="HRaz.MessageBox" TagPrefix="MSG" %>
<%@ Register Assembly="DevExpress.Web.ASPxHtmlEditor.v15.2, Version=15.2.4.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web.ASPxHtmlEditor" TagPrefix="dx" %>
<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.4.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web" TagPrefix="dx" %>
<%@ Register Assembly="DevExpress.Web.ASPxSpellChecker.v15.2, Version=15.2.4.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web.ASPxSpellChecker" TagPrefix="dx" %>

<%@ Register Assembly="DevExpress.Web.ASPxSpellChecker.v15.2" Namespace="DevExpress.Web.ASPxSpellChecker" TagPrefix="dx" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <script src="../../Themes/Template/Js/InsertTemplateForm.js"></script>
    <script type="text/javascript">
        function ShowPanelSearch() {
            if (document.getElementById("<%=pnlSearch.ClientID%>").style.display == "none")
                document.getElementById("<%=pnlSearch.ClientID%>").style.display = "Inline";
            else
                document.getElementById("<%=pnlSearch.ClientID%>").style.display = "none";

        }
        function RefreshPage() {
            var button = document.getElementById("<%= btnRefresh.ClientID %>");

            __doPostBack(button.name, "OnClick");

            $("#Add").dialog('close');
        }
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <asp:Panel ID="Panel3" GroupingText="" Style="direction: rtl; font-family: Tahoma"
        runat="server">
        <asp:Panel ID="Panel1" GroupingText="کپی اطلاعات  سانس ها" Style="direction: rtl" runat="server">
            <asp:Panel ID="pnlSearch" GroupingText="جست و جو" Style="direction: rtl; display: none" CssClass="innerserchdiv"
                runat="server">
                <table class="Search">
                    <tr>
                        <td>عنوان
                        </td>
                        <td>
                            <asp:TextBox ID="txtTitle" Style="width: 200px" runat="server"></asp:TextBox>
                        </td>
                    </tr>
                    <tr>
                        <td colspan="4">
                            <asp:Button ID="btnSubmit" CssClass="Submit" runat="server" Text="جست و جو" OnClick="btnSubmit_Click" />
                        </td>
                    </tr>
                </table>
            </asp:Panel>
            &nbsp;
            <div class="DivFieldSection">
                <input id="btnSearch" type="button" onclick="ShowPanelSearch();" class="Add" value=" "
                    data-toggle="tooltip" data-original-title="Default tooltip" title="جستجو" />
                <asp:ImageButton ID="btnRefresh" CausesValidation="false" OnClick="btnRefresh_Click"
                    ImageUrl="~/Themes/Admintheme/Image/Refresh.png" runat="server"
                    data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="به روز رسانی" ToolTip="به روز رسانی" />
                <asp:ImageButton ID="btnBack" ImageUrl="~/Themes/Admintheme/Image/back.png"
                    data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="بازگشت" ToolTip="بازگشت"
                    runat="server" OnClick="btnBack_Click" />


            </div>
        </asp:Panel>
        <asp:Panel ID="Panel2" GroupingText=" " Style="direction: rtl" runat="server" CssClass="table-data">
           <%-- <asp:UpdatePanel ID="UpdatePanel" runat="server" >
                <Triggers>
                    <asp:AsyncPostBackTrigger ControlID="btnRefresh" EventName="Click" />
                    <asp:AsyncPostBackTrigger ControlID="btnSubmit" EventName="Click" />
                </Triggers>
                <ContentTemplate>
                    <asp:UpdateProgress ID="updateProgress" runat="server">
                        <ProgressTemplate>
                            <div>
                                <div class="raDiv">
                                </div>
                                <div class="raTransp">
                                </div>
                            </div>
                        </ProgressTemplate>
                    </asp:UpdateProgress>--%>

                    <asp:Panel ID="pnlStep1" GroupingText="لیست بازار ها" runat="server">

                        <asp:GridView ID="grdEvent" runat="server" PagerStyle-CssClass="FooterGrid" AllowPaging="True"
                            PagerSettings-Visible="false" Width="100%" HeaderStyle-CssClass="HeadGrid" AutoGenerateColumns="False"
                            DataKeyNames="EventId" OnPageIndexChanging="grdEvent_PageIndexChanging" OnRowCommand="grdEvent_RowCommand">
                            <Columns>

                                <asp:BoundField DataField="RowNumber" HeaderText="ردیف" SortExpression="RowNumber" />
                                <asp:TemplateField HeaderText="عنوان">
                                    <ItemTemplate>
                                        <asp:LinkButton ID="btnCopy" CommandName="Copy" CommandArgument='<%# Eval("EventId").ToString()+"~"+Eval("EventName").ToString() %>' runat="server"><%# Eval("EventName").ToString() %></asp:LinkButton>
                                   
                                        </ItemTemplate>
                                </asp:TemplateField>

                                <asp:BoundField DataField="CatName" HeaderText="نوع " />
                                <asp:BoundField DataField="HallName" HeaderText="مکان" />
                                <asp:TemplateField HeaderStyle-CssClass="gridHeader" HeaderText="زمان شروع بلیت فروشی" ItemStyle-CssClass="gridCell">
                                    <ItemTemplate>
                                        <asp:Label ID="lblEventTime" runat="server" Text='<%#GetConcertTime(Eval("SellStartDate").ToString(), Eval("SellStartTime").ToString())%>'></asp:Label>

                                    </ItemTemplate>
                                    <HeaderStyle CssClass="gridHeader" />
                                    <ItemStyle CssClass="gridCell" />
                                </asp:TemplateField>


                            </Columns>
                            <EmptyDataTemplate>
                                تاکنون هیچ اطلاعاتی ثبت نشده است
                            </EmptyDataTemplate>
                            <HeaderStyle CssClass="HeadGrid" />
                            <PagerSettings Position="TopAndBottom" />
                            <PagerStyle CssClass="FooterGrid" />
                        </asp:GridView>
                        <div class="footer-data">
                            <asp:PlaceHolder ID="Pg" runat="server">
                                <custom:Pager ID="custPager" runat="server" OnPageChanged="custPager_PageChanged" />
                            </asp:PlaceHolder>
                        </div>
                        <asp:HiddenField ID="hfEventId" runat="server" />
                    </asp:Panel>
                    <br />
                    <asp:Panel ID="pnlShowEventDay" Visible="false" runat="server">
                        <div dir="ltr" style="text-align: left">
                            <asp:LinkButton ID="btnEventList" CssClass="btn btn-success" runat="server" OnClick="btnEventList_Click">لیست بازار ها</asp:LinkButton>
                            <br />
                        </div>
                        <asp:GridView ID="grdEventDay" runat="server" PagerStyle-CssClass="FooterGrid" AllowPaging="true"
                            PagerSettings-Visible="false" Width="100%" HeaderStyle-CssClass="HeadGrid" AutoGenerateColumns="False"
                            DataKeyNames="EventDayId" OnPageIndexChanging="grdEventDay_PageIndexChanging" OnRowCommand="grdEventDay_RowCommand">
                            <Columns>

                                <%--<asp:BoundField DataField="RowNumber" HeaderText="ردیف" SortExpression="RowNumber" />--%>
                                <asp:BoundField DataField="EventDayName" HeaderText="عنوان" />
                                <asp:TemplateField HeaderStyle-CssClass="gridHeader" HeaderText="زمان شروع اجرا" ItemStyle-CssClass="gridCell">
                                    <ItemTemplate>
                                        <asp:HyperLink ID="linkSubject" runat="server" Style="text-decoration: none;"><%#GetConcertTime(Eval("EventDayDate").ToString(), Eval("EventDayStartTime").ToString())%></asp:HyperLink>
                                    </ItemTemplate>
                                    <HeaderStyle CssClass="gridHeader" />
                                    <ItemStyle CssClass="gridCell" />
                                </asp:TemplateField>
                                <asp:TemplateField HeaderStyle-CssClass="gridHeader" HeaderText="مکان" ItemStyle-CssClass="gridCell">
                                    <ItemTemplate>
                                        <asp:HyperLink ID="hyphall" runat="server" Style="text-decoration: none;"><%#Eval("HallName").ToString()%></asp:HyperLink>
                                    </ItemTemplate>
                                    <HeaderStyle CssClass="gridHeader" />
                                    <ItemStyle CssClass="gridCell" />
                                </asp:TemplateField>
                                <asp:TemplateField HeaderStyle-CssClass="gridHeader" HeaderText="کپی اطلاعات سانس"
                                    ItemStyle-CssClass="gridCell">
                                    <ItemTemplate>
                                        <asp:LinkButton ID="btnCopy0" runat="server" CommandArgument='<%#Eval("EventDayID")%>'
                                            CommandName="CopyPress" CssClass="btn btn-info" Style="text-decoration: none;">کپی اطلاعات سانس</asp:LinkButton>
                                    </ItemTemplate>
                                    <HeaderStyle CssClass="gridHeader" />
                                    <ItemStyle CssClass="gridCell" />
                                </asp:TemplateField>


                            </Columns>
                            <EmptyDataTemplate>
                                تاکنون هیچ اطلاعاتی ثبت نشده است
                            </EmptyDataTemplate>
                            <HeaderStyle CssClass="HeadGrid" />
                            <PagerSettings Position="TopAndBottom" />
                        </asp:GridView>
                        <div class="footer-data">
                            <asp:PlaceHolder ID="Pg2" runat="server">
                                <custom:Pager ID="custPager2" runat="server" OnPageChanged="custPager2_PageChanged" />
                            </asp:PlaceHolder>
                        </div>
                    </asp:Panel>
                    <br />
                    <asp:HiddenField ID="hfedId" runat="server" />
                    <asp:Panel ID="pnlShowCopy" GroupingText="اطلاعات سانس جدید" Style="direction: rtl; background-color: white; " Visible="false" runat="server">

                        <table>

                            <tr>
                                <td>عنوان سانس  :
                                </td>
                                <td style="text-align: right;">
                                    <asp:TextBox ID="tbEventDayName" Style="min-height: 30px !important" runat="server"></asp:TextBox>
                                    <asp:RequiredFieldValidator ID="RfvEventDayName" runat="server" Display="Dynamic" ForeColor="Red" ValidationGroup="validationGroup1" ControlToValidate="tbEventDayName" Text="*" ErrorMessage="*"></asp:RequiredFieldValidator>
                                </td>

                            </tr>
                            <td>دسته بندی   :
                            </td>
                            <td align="right">
                                <asp:DropDownList ID="drpCategory" Width="150px" runat="server"></asp:DropDownList>
                            </td>

                            </tr>
                            <tr>
                                <td>تاریخ شروع اجرا : </td>
                                <td style="text-align: right;">
                                    <rhp:DatePicker ID="StartDate" runat="server" DatePersian="" LabelText=""
                                        lang="fa-IR" MaxLength="10" placeholder="آیکون را کلیک نمایید" ShowOthers="False"
                                        ShowWeekNumbers="False" ToolTip="برای انتخاب روی آیکون کلیک نمایید"></rhp:DatePicker>
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ControlToValidate="StartDate" Display="Dynamic" ErrorMessage="*" ForeColor="Red" ValidationGroup="validationGroup1"></asp:RequiredFieldValidator>
                                </td>
                            </tr>

                            <tr>
                                <td>زمان شروع  :</td>
                                <td>
                                    <table>
                                        <tr>
                                            <td dir="ltr">
                                                <cc1:TimeSelector ID="TimeSelectorStart"  runat="server" Hour="12" AllowSecondEditing="true"
                                                    AmPm="AM" Minute="00" Second="00">
                                                </cc1:TimeSelector>
                                                <asp:RequiredFieldValidator ID="RequiredFieldValidator4" runat="server" ControlToValidate="TimeSelectorStart" Display="Dynamic" ErrorMessage="*" ForeColor="Red" ValidationGroup="validationGroup1"></asp:RequiredFieldValidator>
                                            </td>
                                            <td></td>
                                        </tr>
                                    </table>



                                </td>
                            </tr>
                            <tr>
                                <td>تاریخ اتمام اجرا : </td>
                                <td style="text-align: right;">
                                    <rhp:DatePicker ID="EndDate" runat="server" DatePersian="" LabelText=""
                                        lang="fa-IR" MaxLength="10" placeholder="آیکون را کلیک نمایید" ShowOthers="False"
                                        ShowWeekNumbers="False" ToolTip="برای انتخاب روی آیکون کلیک نمایید"></rhp:DatePicker>
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="EndDate" Display="Dynamic" ErrorMessage="*" ForeColor="Red" ValidationGroup="validationGroup1"></asp:RequiredFieldValidator>
                                </td>
                            </tr>
                            <tr>
                                <td style="padding-bottom:12px;">زمان پایان :
                                </td>
                                <td style="padding-bottom:6px;">
                                    <table>
                                        <tr>
                                            <td dir="ltr">
                                                <cc1:TimeSelector ID="TimeSelectorEnd" runat="server" Hour="12" AllowSecondEditing="true"
                                                    AmPm="AM" Minute="00" Second="00">
                                                </cc1:TimeSelector>
                                                <asp:RequiredFieldValidator ID="RequiredFieldValidator6" runat="server" ControlToValidate="TimeSelectorEnd" Display="Dynamic" ErrorMessage="*" ForeColor="Red" ValidationGroup="validationGroup1"></asp:RequiredFieldValidator>
                                            </td>
                                            <td></td>
                                        </tr>
                                    </table>
                                </td>
                            </tr>
                            <tr>
                                <td style="padding-bottom:6px;">فعال بودن زمان اتمام بلیت فروشی سایت <asp:CheckBox id="CheckboxExpire"  AutoPostBack="true" runat="server" OnCheckedChanged="chCheckboxExpire_CheckedChanged"></asp:CheckBox>  </td>
                                <td style="text-align: right;padding-bottom:12px;">
                                 <table id="tblExpire" runat="server" visible="false" style="width:100%">
                                <tr>
                                   
                                    <td colspan="2" style="width:60%;text-align:right;" dir="ltr">
                                        <cc1:TimeSelector ID="TimeSelectorExpire"  runat="server" Hour="12" AllowSecondEditing="true"
                                            AmPm="AM" Minute="00" Second="00">
                                        </cc1:TimeSelector>
                                        <span style="color:darkblue;display:inline-block;">[درصورت تعیین کردن زمان برای اتمام بلیت فروشی سایت ،فروش بلیت از طریق سایت در زمان ذکر شده به پایان می رسد]</span>
                                    </td>
                                </tr>
                            </table>
                                </td>
                            </tr>
                            <tr>
                                <td>فعال بودن محدودیت تک صندلی :
                                </td>
                                <td dir="rtl" style="text-align: right;">
                                    <asp:CheckBox ID="chOneChairEnable" runat="server" Checked="True" ></asp:CheckBox>

                                </td>
                            </tr>
                            <tr>
                                <td>فعال بودن :
                                </td>
                                <td style="text-align: right;">
                                    <asp:CheckBox ID="chIsEnable" runat="server"></asp:CheckBox>

                                </td>
                            </tr>
                              <tr>
                                <td>نمایش سانس :
                                </td>
                                <td style="text-align: right;">
                                    <asp:CheckBox ID="chDisplay" runat="server"></asp:CheckBox>

                                </td>
                            </tr>
                            <tr>
                                <td>فعال برای مدیریت :
                                </td>
                                <td style="text-align: right;">
                                    <asp:CheckBox ID="chIsActiveForAdmin" runat="server"></asp:CheckBox>

                                </td>
                            </tr>
                            <tr>
                                <td>نمایش تخفیف :
                                </td>
                                <td style="text-align: right;">
                                    <asp:CheckBox ID="chShowDiscount" runat="server"></asp:CheckBox>

                                </td>
                            </tr>
                            <tr id="trdis" runat="server" >
                                <td>پرداخت مبلغ با اعتبار کد تخفیف :
                                </td>
                                <td style="text-align: right;">
                                    <asp:CheckBox ID="chReducedAmountWithDiscount" runat="server"></asp:CheckBox>
                                      <span style="color:darkblue">
                           [ &nbsp;در صورت انتخاب ، وارد کردن کد تخفیف برای خرید بلیت اجباری بوده و مبلغ قابل پرداخت باید درصدی&nbsp; از اعتبار کد تخفیف باشد.]</span>
                                </td>
                            </tr>

                            <tr>
                                <td>توضیحات :
                                </td>
                                <td style="text-align: right;">
                                    <asp:TextBox ID="tbDescription" runat="server" Rows="3" Columns="40" TextMode="MultiLine"></asp:TextBox>

                                </td>
                            </tr>
                        </table>

                        <div style="text-align: right">
                            <br />
                            <br />
                            <asp:LinkButton ID="btnInsert" runat="server" ValidationGroup="validationGroup1" CssClass="btn btn-success" OnClick="btnInsert_Click"> ثبت اطلاعات سانس</asp:LinkButton>

                        </div>
                        <br />
                        <br />
                    </asp:Panel>
                    <br />
                    <MSG:MessageBox ID="MessageBox" runat="server" CloseMessage="بستن" Message="خطا."
                        MessageType="Submit" Visible="False" />
               <%-- </ContentTemplate>
            </asp:UpdatePanel>--%>
        </asp:Panel>
    </asp:Panel>
</asp:Content>

