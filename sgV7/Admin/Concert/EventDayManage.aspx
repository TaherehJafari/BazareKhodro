<%@ Page Title="" Language="C#" AutoEventWireup="true" CodeFile="EventDayManage.aspx.cs" Inherits="Admin_Concert_EventDayManage" %>

<%@ Register Src="~/Admin/Pager.ascx" TagPrefix="custom" TagName="Pager" %>
<asp:content id="Content1" contentplaceholderid="head" runat="Server">
    <title></title>
    <script src="../../Themes/Admin/Js/Grid.js"></script>
    <link href="../../Themes/Admin/Styles/FullStyle.css" rel="stylesheet" />
    <script type="text/javascript">

        function getUrlVars() {
            var vars = [], hash;
            var hashes = window.location.href.slice(window.location.href.indexOf('?') + 1).split('&');
            for (var i = 0; i < hashes.length; i++) {
                hash = hashes[i].split('=');
                vars.push(hash[0]);
                vars[hash[0]] = hash[1];
            }
            return vars;
        }

        function ShowPanelSearch() {
            if (document.getElementById("<%=pnlSearch.ClientID%>").style.display == "none")
                document.getElementById("<%=pnlSearch.ClientID%>").style.display = "Inline";
            else
                document.getElementById("<%=pnlSearch.ClientID%>").style.display = "none";

        }
        function OpenEventDayAdd() {

            $("#Add").empty();

            $("#Add").append('<iframe id="I1"  onload = "setIframeHeight( this.id )"  style="border: 1px dotted #000000; background-color: White;width:750px;min-height:300px; name="I1" src=AddEventDay.aspx?Param=' + getUrlVars()["EventId"] + '></iframe>');
            $("#Add").dialog('open');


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
            $('#<%=grdEventDay.ClientID %>').find("input:checkbox[Id*=chbDelete]").each(function () {

                if (this != chk) {
                    this.checked = chk.checked;
                }
            });
        }



        function DeleteAll(chk) {
            var isSelected = 0;
            $('#<%=grdEventDay.ClientID %>').find("input:checkbox[Id*=chbDelete]").each(function () {
                if (this.checked == true) {
                    isSelected = 1;
                }
            });
            if (isSelected == 0) {
                alert('هیچ سطری انتخاب نشده است ');
                return false;
            }
            else {
                if (confirm('آیا برای حذف مطمئن هستید؟') == true)
                    return true;
                else
                    return false;

            }
        }
        function CancelRowInGridViewGroup() {
            return confirm('  آیا برای کنسل کردن رزروهای حضور نیافته مطمئن هستید ؟');
        }

    </script>
      
    <script type="text/javascript">
        function SuccessSubmit() {
            window.top.window.RefreshPage();
        }

        function fail(Msg) {
            //success(Msg);
            alert(Msg);
        }
    </script>
</asp:content>

<asp:content id="Content2" contentplaceholderid="ContentPlaceHolder1" runat="Server">
    <div id="Add" style="overflow: none; display: none">
    </div>
 



    <asp:Panel ID="Panel3" GroupingText="" Style="direction: rtl; font-family: Tahoma"
        runat="server">
        <asp:UpdatePanel ID="UpdatePanel" runat="server" UpdateMode="Conditional">
                <Triggers>
                    <asp:AsyncPostBackTrigger ControlID="btnRefresh" EventName="Click" />
                    <asp:AsyncPostBackTrigger ControlID="btnAdd2" EventName="Click" />
                    <asp:AsyncPostBackTrigger ControlID="btnSubmit" EventName="Click" />
                </Triggers>
                <ContentTemplate>
        <asp:Panel ID="Panel1" GroupingText="مدیریت سانس ها" Style="direction: rtl" runat="server">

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
              <%--  <asp:ImageButton ID="btnAdd"  OnClientClick="OpenEventDayAdd('');" ImageUrl="~/Themes/Admintheme/Image/add.png"
                    data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="جدید" ToolTip="جدید"
                    runat="server" />--%>
               <asp:ImageButton ID="BtnAddParent"     OnClick="BtnAddParent_Click"  ImageUrl="~/Themes/Admintheme/Image/Grid/detail.png" data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="دسته بندی سانس ها" ToolTip="دسته بندی سانس ها"
         runat="server" />
                
                
                <asp:ImageButton ID="btnAdd2"   ImageUrl="~/Themes/Admintheme/Image/add.png" data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="جدید" ToolTip="جدید"
                    runat="server" />



                <asp:ImageButton ID="btncopy" ImageUrl="~/Themes/Admintheme/Image/Down1.png"
                    data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="کپی سانس" ToolTip="کپی سانس"
                    runat="server" OnClick="btncopy_Click" />

                <input id="btnSearch" type="button" onclick="ShowPanelSearch();" class="Add" value=" "
                    data-toggle="tooltip" data-original-title="Default tooltip" title="جستجو" />
                <asp:ImageButton ID="btnRefresh" CausesValidation="false" OnClick="btnRefresh_Click"
                    ImageUrl="~/Themes/Admintheme/Image/Refresh.png" runat="server"
                    data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="به روز رسانی" ToolTip="به روز رسانی" />
                  <asp:ImageButton ID="btnBack"  ImageUrl="~/Themes/Admintheme/Image/back.png" PostBackUrl="~/Admin/Concert/EventManage.aspx"
                    data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="بازگشت" ToolTip="بازگشت"
                    runat="server" />
                  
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
                    <asp:GridView ID="grdEventDay" runat="server" PagerStyle-CssClass="FooterGrid" AllowPaging="true"
                        PagerSettings-Visible="false" Width="100%" HeaderStyle-CssClass="HeadGrid" AutoGenerateColumns="False"
                        DataKeyNames="EventDayId" OnPageIndexChanging="grdEventDay_PageIndexChanging" OnRowCommand="grdEventDay_RowCommand" OnRowDataBound="grdEventDay_RowDataBound">
                        <Columns>
                            <asp:TemplateField ItemStyle-Width="6%">
                                <HeaderTemplate>
                                    <table cellpadding="0" cellspacing="0" style="width: 100%">
                                        <tr>
                                            <td>
                                                <asp:CheckBox ID="chbSelectAll" onclick="javascript:SelectAllCheckboxes(this);" runat="server" />
                                            </td>
                                            <td>
                                                <asp:ImageButton ID="imgBtnDelete" CommandName="DeleteAllRow" ImageUrl="~/Themes/Admintheme/Image/Grid/deletet.png"
                                                    data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="حذف" ToolTip="حذف"
                                                    OnClientClick="javascript:return DeleteAll(this)" runat="server" Visible='<%#(bool)Check(1) %>' />
                                            </td>
                                        </tr>
                                    </table>
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <asp:CheckBox ID="chbDelete" runat="server" />
                                </ItemTemplate>
                            </asp:TemplateField>
                           <%-- <asp:BoundField DataField="RowNumber" HeaderText="ردیف" SortExpression="RowNumber" />--%>
                             <asp:TemplateField HeaderText="ترتیب نمایش" SortExpression="Number" ItemStyle-Width="10%">
                                <ItemTemplate>
                                    <asp:ImageButton ID="btnUp" Visible='<%#(bool)Check(10) %>'  CommandName="0" ImageUrl="~/Themes/Admintheme/Image/Grid/icon2.jpg" CommandArgument='<%# Eval("EventDayId")%>' runat="server" />

                                    <asp:Label ID="lblNumber" runat="server" Text='<%#Eval("Number")%>'></asp:Label>
                                    <asp:ImageButton ID="btnDown" Visible='<%#(bool)Check(11) %>'  CommandName="1" ImageUrl="~/Themes/Admintheme/Image/Grid/icon1.jpg" CommandArgument='<%# Eval("EventDayId")%>' runat="server" />


                                </ItemTemplate>
                                <ItemStyle></ItemStyle>
                            </asp:TemplateField>
                            <asp:BoundField DataField="EventDayName" HeaderText="عنوان" />
                              <asp:BoundField DataField="HallName" HeaderText="مکان" />
                            <asp:TemplateField HeaderStyle-CssClass="gridHeader" HeaderText="زمان شروع اجرا" ItemStyle-CssClass="gridCell">
                                <ItemTemplate>
                                    <asp:HyperLink ID="linkSubject" runat="server" Style="text-decoration: none;"><%#GetConcertSans(Eval("EventDayDate").ToString(), Eval("EventDayStartTime").ToString())%></asp:HyperLink>
                                </ItemTemplate>
                                <HeaderStyle CssClass="gridHeader" />
                                <ItemStyle CssClass="gridCell" />
                            </asp:TemplateField>
                          <%--  <asp:BoundField DataField="IsActive" HeaderText="وضعیت" /> --%>
                             <asp:BoundField DataField="IsManagmentActive" HeaderText="فعال برای مدیریت" />
                            <asp:BoundField DataField="OneChairRestrictions" HeaderText="محدودیت تک صندلی" />
                            <asp:TemplateField  HeaderText="وضعیت ">
                                <ItemTemplate>
                                    <asp:LinkButton ID="btnShowInList" runat="server" CommandArgument='<%#Eval("EventDayId").ToString()+"~"+Eval("ActiveStatus").ToString() %>'
                                        CommandName="ShowInList" CssClass='<%#FindCssClass(Eval("ActiveStatus")) %>'
                                        Style="margin-top: 4px;"></asp:LinkButton>
                                </ItemTemplate>
                              
                            </asp:TemplateField>
                             <asp:TemplateField  HeaderText="نمایش سانس ">
                                <ItemTemplate>
                                    <asp:LinkButton ID="btnDisplay" runat="server" CommandArgument='<%#Eval("EventDayId").ToString()+"~"+Eval("Display").ToString() %>'
                                        CommandName="ShowDisplay" CssClass='<%#FindCssClass(Eval("Display")) %>'
                                        Style="margin-top: 4px;"></asp:LinkButton>
                                </ItemTemplate>
                              
                            </asp:TemplateField>
                            <asp:TemplateField>
                                <ItemTemplate>
                                    <asp:ImageButton ID="imgbtnBlock" 
                                        CommandName="BlockManage" ImageUrl="~/Themes/Admintheme/Image/Grid/group.png" Visible='<%#(bool)Check(60) %>'
                                        data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="غرفه  ها" ToolTip="غرفه ها"
                                        CommandArgument='<%# Eval("EventDayId").ToString()%>' Width="15px" runat="server" />
                                      <asp:ImageButton ID="imgbtnAddChair" 
                                        CommandName="AddChair" ImageUrl="~/Themes/Admintheme/Image/Grid/plus.png" Visible='<%#(bool)Check(74) %>'
                                        data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="افزودن صندلی" ToolTip="افزودن غرفه"
                                        CommandArgument='<%# Eval("EventDayId").ToString()+"~"+Eval("EventDayName").ToString() %>' Width="15px" runat="server" />
                                   <asp:ImageButton ID="btnEdit" CommandName="EditRow" runat="server" ImageUrl="~/Themes/Admintheme/Image/Grid/edit.png"
                                        data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="ویرایش" ToolTip="ویرایش"
                                        Width="15px" Height="15px" CommandArgument='<%#Eval("EventDayId").ToString()%>' Visible='<%#(bool)Check(2) %>' />
                                       
                                     <asp:ImageButton ID="imgBtnDelete" OnClientClick="javascript:return selectedRowInGridView(this)"
                                        CommandName="DeleteRow" ImageUrl="~/Themes/Admintheme/Image/Grid/delete.png" Visible='<%#(bool)Check(1) %>'
                                        data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="حذف" ToolTip="حذف"
                                        CommandArgument='<%# Eval("EventDayId")%>' Width="15px" runat="server" />
                                         <asp:ImageButton ID="ImageCancel" OnClientClick="javascript:return CancelRowInGridViewGroup(this)"
                                        CommandName="CancelRow" ImageUrl="~/Themes/Admintheme/Image/Grid/delete1.png" Visible='<%#(bool)Check(158) %>'
                                        data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="کنسل کردن رزروهای حضور نیافته" ToolTip="کنسل کردن رزروهای حضور نیافته"
                                        CommandArgument='<%# Eval("EventDayId")%>' Width="15px" runat="server" />
                                      <asp:ImageButton ID="btnshowFreeChair" CommandName="ShowFreeChair" ImageUrl="~/Themes/Admintheme/Image/Grid/listicon.png" Visible='<%#(bool)Check(157) %>'
                                        data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="مشاهده غرفه های رزرو نشده" ToolTip="مشاهده غرفه های رزرو نشده"
                                        CommandArgument='<%# Eval("EventDayId")%>' Width="15px" runat="server" />
                                     <asp:ImageButton ID="btnAlarm" CommandName="alarm" CommandArgument=<%# Eval("EventDayId").ToString() %> runat="server" 
                                        ImageUrl="~/Themes/Admintheme/Image/Grid/mail_reply_all.png" Visible='<%#(bool)Check(5) %>'
                                        data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="پیام نمایشی برای سانس ها" ToolTip="پیام نمایشی برای سانس ها"
                                        Width="15px" Height="15px" />
                                    <asp:HyperLink ID="HyperLink1" CssClass="buyTicket"  Target="_blank" NavigateUrl='<%# "/Concert/"+Eval("EventId").ToString()+"/"+Eval("EventDayId").ToString()+"?Admin=1" %>'  runat="server">
                                        <img src="/Themes/Admintheme/Image/Grid/basket.png" title="رزرو غرفه" style="width:15px;height:15px" />
                                    </asp:HyperLink>
                                <%--    <asp:ImageButton ID="imgbtnEventDay" PostBackUrl='<%# "/Concert/"+Eval("EventId").ToString()+"/"+Eval("EventDayId").ToString()+"?Admin=1" %>' 
                                        ImageUrl="~/Themes/Admintheme/Image/Grid/basket.png"   CommandName="CopySans"
                                        data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="خرید بلیت " ToolTip="خرید بلیت"
                                        Width="15px" runat="server" />--%>
                                </ItemTemplate>
                                <ItemStyle></ItemStyle>
                            </asp:TemplateField>


                        </Columns>
                        <EmptyDataTemplate>
                            تاکنون هیچ اطلاعاتی ثبت نشده است
                        </EmptyDataTemplate>
                        <HeaderStyle CssClass="HeadGrid" />
                        <PagerSettings Position="TopAndBottom" />
                    </asp:GridView>

                    <div class="footer-data">
                        <asp:PlaceHolder ID="Pg" runat="server">
                            <custom:Pager ID="custPager" runat="server" OnPageChanged="custPager_PageChanged" />
                        </asp:PlaceHolder>
                    </div>

              
        </asp:Panel>
            <div class="modal fade" id="myModal" role="dialog">
        <div class="modal-dialog">
            <!-- Modal content-->
            <div class="modal-content">
                <div class="modal-header">
                    <button type="button" class="close" data-dismiss="modal">
                        &times;</button>
                    <h5 class="modal-title">متن نمایشی برای وضعیت های مختلف سانس</h5>
                </div>
                <div class="modal-body">
                    <div class="col-lg-12 col-sm-12 col-md-12 col-xs-12" style="text-align: right;">
                        <div class="form-group">
                            <asp:HiddenField id="hfedId" runat="server"></asp:HiddenField>
                            <asp:Label ID="lblCaption" runat="server" Text="متن مورد نظر  "></asp:Label>
                            <asp:TextBox ID="txtAlarm" runat="server" Rows="3" Columns="50" style="width: 100% !important;" TextMode="MultiLine"></asp:TextBox>
                        </div>
                      
                    </div>
                </div>
                <div class="modal-footer">
                    <asp:Button ID="btnSave" runat="server" Text="ذخیره" CssClass="btn btn-info"  onclick="btnSave_Click"/>
                    <button id="btnModalClose" type="button" class="btn btn-info" data-dismiss="modal">
                        بستن</button>
                </div>
            </div>
        </div>
                </div>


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
        function openModal() {
            $('[id*=myModal]').modal('show');
        }
        function closeModal() {
            $("#btnModalClose").click();
            RefreshPage();
        }
    </script>
     <script type="text/javascript">
         $(document).ready(function () {
             $("#Add2").dialog({
                 autoOpen: false,
                 width: 800,
                 modal: true


             });
         });

         function pageLoad(sender, args) {
             if (args.get_isPartialLoad()) {
                 $("#Add2").dialog({
                     autoOpen: false,
                     width: 800,
                     modal: true


                 });
             }
         }
    </script>
</asp:content>

