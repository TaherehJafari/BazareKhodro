<%@ Page Title="" Language="C#" AutoEventWireup="true" CodeFile="EventManage.aspx.cs" Inherits="Admin_Concert_EventManage" %>

<%@ Register Assembly="DevExpress.Web.ASPxTreeList.v15.2, Version=15.2.4.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web.ASPxTreeList" TagPrefix="dx" %>
<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.4.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dx" %>

<%@ Register Assembly="DevExpress.Web.ASPxTreeList.v15.2" Namespace="DevExpress.Web.ASPxTreeList" TagPrefix="dx" %>
<%@ Register Assembly="DevExpress.Web.ASPxHtmlEditor.v15.2, Version=15.2.4.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web.ASPxHtmlEditor" TagPrefix="dx" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>

<%@ Register Assembly="HRaz.MessageBox" Namespace="HRaz.MessageBox" TagPrefix="MSG" %>

<%@ Register Src="~/Admin/Pager.ascx" TagPrefix="custom" TagName="Pager" %>

<asp:content id="Content1" contentplaceholderid="head" runat="Server">
    <title></title>
    <script src="../../Themes/Admin/Js/Grid.js"></script>
    <link href="../../Themes/Admin/Styles/FullStyle.css" rel="stylesheet" />
     <script src="../../Themes/Template/Js/InsertTemplateForm.js"></script>
 
    <style>
        label {
            color: black !important;
        }

        .ui-dialog {
            /*z-index:100002!important;*/
        }
    </style>
    <script type="text/javascript">

        function ShowPanelSearch() {
            if (document.getElementById("<%=pnlSearch.ClientID%>").style.display == "none")
                document.getElementById("<%=pnlSearch.ClientID%>").style.display = "Inline";
            else
                document.getElementById("<%=pnlSearch.ClientID%>").style.display = "none";

        }
        function OpenEventAdd(Id) {


            $("#Add").empty();

            $("#Add").append('<iframe id="I1"   onload = "setIframeHeight(this.id)"  style="border: 1px dotted #000000; background-color: White;width:750px;height:500px;" name="I1" src=AddEvent.aspx?Id=' + Id + '></iframe>');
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
            $('#<%=grdEvent.ClientID %>').find("input:checkbox[Id*=chbDelete]").each(function () {

                if (this != chk) {
                    this.checked = chk.checked;
                }
            });
        }



        function DeleteAll(chk) {
            var isSelected = 0;
            $('#<%=grdEvent.ClientID %>').find("input:checkbox[Id*=chbDelete]").each(function () {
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
        //function CheckForChairType(EventId, type, HallType, Name) {
        function CheckForChairType(EventId, type,HallType=0) {

            $.ajax({
                dataType: "json",
                type: "POST",
                url: "EventManage.aspx/CheckHasChairType",
                data: '{EventId: ' + EventId + ',type: ' + type + '}',
                contentType: "application/json; charset=utf-8",

                success: function (response) {
                    if (response.d) {

                        if ((type == 1) || (type == 3))
                            window.location.href = 'EventDayManage.aspx?EventId=' + EventId;
                        //window.location.href = 'EventDayManage.aspx?EventId=' + EventId + '&HallType=' + HallType + '&Name=' + Name;
                        else if (type == 2)
                            window.location.href = 'SellerManage.aspx?EventId=' + EventId + "&HallType=" + HallType;
                    }
                    else {

                        if (type == 1)

                            alert('برای تعریف سانس باید از قسمت تعریف انواع بلیت ،انواع بلیت های کنسرت را تعیین کنید');
                        else if (type == 2)
                            alert('برای تعیین نماینده گان فروش ، کنسرت باید به صورت کامل تعریف شده باشد');
                        else if (type == 3)
                            alert('برای تعریف سانس باید از قسمت تعریف انواع بلیت ،انواع بلیت ها و از قسمت برگزارکننده گان ، برگزارکننده کنسرت را تعیین کنید');
                        return false;
                    }

                },
                error: function (err) {
                    alert('برای تعریف سانس باید از قسمت تعریف انواع بلیت ،انواع بلیت ها و از قسمت برگزارکننده گان ، برگزارکننده کنسرت را تعیین کنید')

                    return;
                }
            });

        }

       
        function OpenSearchFilter(Id, Name) {


            $("#Add").empty();

            $("#Add").append('<iframe id="I1"   onload = "setIframeHeight( this.id )"  style="border: 1px dotted #000000; background-color: White;width:750px;height:400px; name="I1" src=SearchFilter.aspx?Id=' + Id + '&Name=' + Name + '&Type=0' + '></iframe>'); //Type=0 fro Event
            $("#Add").dialog('open');


        }
        function OpenMessageManage(Id, Name) {


            $("#Add").empty();

            $("#Add").append('<iframe id="I1"   onload = "setIframeHeight( this.id )"  style="border: 1px dotted #000000; background-color: White;width:750px;height:400px; name="I1" src=SearchFilter.aspx?Id=' + Id + '&Name=' + Name + '&Type=0' + '></iframe>'); //Type=0 fro Event
            $("#Add").dialog('open');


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
       <style>
           .undersearch td {
               padding: 0 !important;
               color: #333;
               border: 0;
           }




           .Search td {
               padding: 0 5px 0 0 !important;
           }
       </style>
    <script type="text/javascript">
        function SetValueDropDown(Id, Title) {
            ddNodes.SetKeyValue(Id);
            //ddNodes.SetValue(null);
            ddNodes.SetText(Title);

        }
        function OnNodesTreeViewNodeClick(s, e) {
            ddNodes.SetKeyValue(e.node.name);
            //ddNodes.SetValue(null);
            ddNodes.SetText(e.node.GetText());
            ddNodes.HideDropDown();

        }

        function OnKeyDownCmb(s, e) {

            if (e.htmlEvent.keyCode == 46 || e.htmlEvent.keyCode == 8) {
                ddNodes.SetKeyValue(null);

            }
        }

    </script>
    <script type="text/javascript">
        function openModal() {
            $('#myModal').modal('show');
        }
        function hideModal() {
            $('#myModal').modal('hide');
        }


    </script>

</asp:content>
<asp:content id="Content2" contentplaceholderid="ContentPlaceHolder1" runat="Server">
    <MSG:MessageBox ID="MessageBox" runat="server" CloseMessage="بستن" Message="خطا."
        MessageType="Submit" Visible="False" />
    <div id="Add" style="overflow: none; display: none">
    </div>
       <asp:UpdatePanel ID="UpdatePanel" runat="server" UpdateMode="Conditional">
                <Triggers>
                    <asp:AsyncPostBackTrigger ControlID="btnRefresh" EventName="Click" />
                    <asp:AsyncPostBackTrigger ControlID="btnAdd" EventName="Click" />
                    <asp:AsyncPostBackTrigger ControlID="btnSubmit" EventName="Click" />
                    
                    
                </Triggers>
                <ContentTemplate>
    
 

    <asp:Panel ID="Panel3" GroupingText="" Style="direction: rtl; font-family: Tahoma"  runat="server">
   
        

        <asp:Panel ID="Panel1" Style="direction: rtl" runat="server">
            <div dir="rtl" style="color: white; text-align: right">
                   
                <h6><%=Resources.Resource.ProgramManageMsg1 %> </h6>
                 <h6><%=Resources.Resource.ProgramManageMsg2 %> </h6>
               <div id="divBuyBelit" runat="server" >
                <h6><%=Resources.Resource.ProgramManageMsg3%>
                    <asp:LinkButton ID="btnCountTicket" Style="color: gold;" runat="server" data-toggle="modal" data-target="#myModal2" OnClick="btnCountTicket_Click">بی نهایت</asp:LinkButton>
                  </h6>
                   </div>
                <%--<asp:Button ID="btnAddMaxTicket" runat="server" Style="display: none;" Text="" />
              
                <cc1:ModalPopupExtender ID="mpeMaxTicket" runat="server" BackgroundCssClass="modalback"
                    CacheDynamicResults="True" Drag="True" PopupControlID="panelMaxTicket" TargetControlID="btnAddMaxTicket">
                </cc1:ModalPopupExtender>--%>

            </div>
         <%--   <asp:Panel ID="panelMaxTicket" runat="server" BorderColor="Khaki" BorderStyle="Solid"
                BorderWidth="2px" Direction="RightToLeft" Style="padding: 10px 10px 10px 10px; background-color: rgb(0,0,0)"
                Width="600px">--%>
            
                  
        <%--    </asp:Panel>--%>
            <asp:Panel ID="pnlSearch" GroupingText="جست و جو" Style="direction: rtl; display: none" CssClass="innerserchdiv"
                runat="server">
                <table class="Search">
                    <tr>
                        <td>عنوان
                        </td>
                        <td>
                            <asp:TextBox ID="txtTitle" Style="width: 200px" runat="server"></asp:TextBox>
                             <%--<dx:ASPxComboBox ID="drpCategory" Style="margin-bottom: 7px;" Width="240px" RightToLeft="True" IncrementalFilteringMode="Contains" AutoPostBack="true" CssClass="combodevex" OnSelectedIndexChanged="drpCategory_SelectedIndexChanged" runat="server" ValueType="System.String"></dx:ASPxComboBox>--%>
                        </td>

                           <td>مکان
                        </td>
                        <td>
                               <dx:ASPxDropDownEdit ID="ddNodes" Style="display: inline-block; margin-bottom: 7px; border: 1px solid black !important; background-color: #eee6; padding: 5px;   " runat="server" ClientInstanceName="ddNodes" RightToLeft="True" IncrementalFilteringMode="Contains" CssClass="combodevex" Width="200px" PopupVerticalAlign="BottomSides">
                                <ClientSideEvents KeyDown="OnKeyDownCmb" />
                                <DropDownWindowTemplate>
                                    <div style="max-height: 400px; overflow: scroll;">
                                    <dx:ASPxTreeView ID="tvNodes" runat="server" ClientInstanceName="tvNodes" RightToLeft="True" KeyFieldName="Id" ParentFieldName="ParentId"
                                        AllowSelectNode="False">
                                        <ClientSideEvents NodeClick="OnNodesTreeViewNodeClick" />
                                        
                                    </dx:ASPxTreeView>
                                        </div>
                                </DropDownWindowTemplate>
                            </dx:ASPxDropDownEdit>
                         
                            
                        </td>
                    </tr>
                    <tr>
                        <td colspan="8">
                            <asp:Button ID="btnSubmit" CssClass="Submit" runat="server" Text="جست و جو" OnClick="btnSubmit_Click" />
                        </td>
                    </tr>
                </table>
            </asp:Panel>
            &nbsp;
            <div class="DivFieldSection">
                <asp:ImageButton ID="btnBack" Visible="false" ImageUrl="~/Themes/Admintheme/Image/back.png" PostBackUrl="~/Admin/NewsCategory.aspx"
                    data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="بازگشت" ToolTip="بازگشت"
                    runat="server" />
                
                <asp:ImageButton ID="btnAdd" OnClientClick="OpenEventAdd('');" ImageUrl="~/Themes/Admintheme/Image/add.png"
                    data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="جدید" ToolTip="جدید"
                    runat="server" />
                           <asp:ImageButton ID="BtnAddParent"     OnClick="BtnAddParent_Click"  ImageUrl="~/Themes/Admintheme/Image/Grid/detail.png" data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="دسته بندی سانس ها" ToolTip="دسته بندی سانس ها"
         runat="server" />
                <input id="btnSearch" type="button" onclick="ShowPanelSearch();" class="Add" value=" "
                    data-toggle="tooltip" data-original-title="Default tooltip" title="جستجو" />
                <asp:ImageButton ID="btnRefresh" CausesValidation="false" OnClick="btnRefresh_Click"
                    ImageUrl="~/Themes/Admintheme/Image/Refresh.png" runat="server"
                    data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="به روز رسانی" ToolTip="به روز رسانی" />
            </div>
        </asp:Panel>
        <asp:Panel ID="Panel2" GroupingText=" " Style="direction: rtl" runat="server" CssClass="table-data">
               <asp:HiddenField id="hfEventId" runat="server"></asp:HiddenField>
           <%--   <button type="button" style="display: none;" id="btnShowPopup" class="btn btn-primary btn-lg"
                data-toggle="modal" data-target="#myModal">
                Launch demo modal
            </button>    --%>
         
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
                    <asp:GridView ID="grdEvent" runat="server" PagerStyle-CssClass="FooterGrid" AllowPaging="true"  PageSize="25"
                        PagerSettings-Visible="false" Width="100%" HeaderStyle-CssClass="HeadGrid" AutoGenerateColumns="False"
                        DataKeyNames="EventId" OnPageIndexChanging="grdEvent_PageIndexChanging" OnRowCommand="grdEvent_RowCommand" OnRowDataBound="grdEvent_RowDataBound">
                        <Columns>
                            <asp:BoundField DataField="RowNumber" HeaderText="ردیف" SortExpression="RowNumber" />
                                <asp:TemplateField HeaderText="ترتیب نمایش" SortExpression="Number" ItemStyle-Width="10%">
                                <ItemTemplate>
                                    <asp:ImageButton ID="btnUp" Visible='<%#(bool)Check(10) %>'  CommandName="0" ImageUrl="~/Themes/Admintheme/Image/Grid/icon2.jpg" CommandArgument='<%# Eval("EventId")%>' runat="server" />

                                    <asp:Label ID="lblNumber" runat="server" Text='<%#Eval("Number")%>'></asp:Label>
                                    <asp:ImageButton ID="btnDown" Visible='<%#(bool)Check(11) %>'  CommandName="1" ImageUrl="~/Themes/Admintheme/Image/Grid/icon1.jpg" CommandArgument='<%# Eval("EventId")%>' runat="server" />


                                </ItemTemplate>
                                <ItemStyle></ItemStyle>
                            </asp:TemplateField>
                            <asp:BoundField DataField="EventName" HeaderText="عنوان" />
                            <asp:BoundField DataField="HallName" HeaderText="مکان" />
                            <asp:TemplateField HeaderStyle-CssClass="gridHeader" HeaderText="زمان شروع بلیت فروشی" ItemStyle-CssClass="gridCell">
                                <ItemTemplate>
                                    <asp:HyperLink ID="linkSubject" runat="server" Style="text-decoration: none;"><%#GetConcertTime(Eval("SellStartDate").ToString(), Eval("SellStartTime").ToString())%></asp:HyperLink>
                                </ItemTemplate>
                                <HeaderStyle CssClass="gridHeader" />
                                <ItemStyle CssClass="gridCell" />
                            </asp:TemplateField>
                              <asp:TemplateField HeaderStyle-CssClass="gridHeader" HeaderText="زمان اتمام بلیت فروشی" ItemStyle-CssClass="gridCell">
                                <ItemTemplate>
                                    <asp:HyperLink ID="linkSubjectend" runat="server" Style="text-decoration: none;"><%#GetConcertTime(Eval("SellEndDate").ToString(), Eval("SelEndTime").ToString())%></asp:HyperLink>
                                </ItemTemplate>
                                <HeaderStyle CssClass="gridHeader" />
                                <ItemStyle CssClass="gridCell" />
                            </asp:TemplateField>
                            <asp:BoundField DataField="CatName" HeaderText="نوع" />
                           
                              <asp:TemplateField ItemStyle-Width="6%" HeaderText="وضعیت">
                                <ItemTemplate>
                                   <asp:LinkButton ID="btnShowInList"    runat="server" CommandArgument='<%#Eval("EventId").ToString()+"~"+Eval("ActiveStatus").ToString() %>'
                                        CommandName="ShowInList" CssClass='<%#FindCssClass(Eval("ActiveStatus")) %>'
                                        ></asp:LinkButton>
                                </ItemTemplate>
                              
                            </asp:TemplateField>
                              <asp:TemplateField ItemStyle-Width="6%" HeaderText="Soldout ">
                                <ItemTemplate>
                                   <asp:LinkButton ID="btnSouldout" runat="server" CommandArgument='<%#Eval("EventId").ToString()+"~"+Eval("IsSoldOut").ToString() %>' CommandName="Soldout" CssClass='<%#FindCssClass(Eval("IsSoldOut")) %>' ></asp:LinkButton>
                                </ItemTemplate>
                              
                            </asp:TemplateField>
                            <asp:TemplateField ItemStyle-Width="6%"   HeaderText="نمایش در صفحه اصلی">
                                <ItemTemplate>
                                   <asp:LinkButton ID="btnShowInMainPage"    runat="server" CommandArgument='<%#Eval("EventId").ToString()+"~"+Eval("ShowInMainPageStatus").ToString() %>'
                                        CommandName="ShowInMainPage" CssClass='<%#FindCssClass(Eval("ShowInMainPageStatus")) %>' 
                                        ></asp:LinkButton>
                                </ItemTemplate>
                              
                            </asp:TemplateField>
                           <asp:TemplateField ItemStyle-Width="6%"  HeaderText="وضعیت نمایش سانس">
                                <ItemTemplate>
                                   <asp:LinkButton ID="btnShowFinishSans"    runat="server" CommandArgument='<%#Eval("EventId").ToString()+"~"+Eval("ShowExpireEventDaySatus").ToString() %>'
                                        CommandName="ShowFinishSans" CssClass='<%#FindCssClass(Eval("ShowExpireEventDaySatus")) %>' 
                                        ></asp:LinkButton>
                                </ItemTemplate>
                              
                            </asp:TemplateField>

                            <asp:TemplateField ItemStyle-Width="20%">
                                <ItemTemplate>
                                       <%-- <asp:Label ID="lblEventId" runat="server" Text=<%# Eval("EventId").ToString() %> ></asp:Label>--%>
                                      <asp:ImageButton ID="imgbtnManager" PostBackUrl='<%# "~/Admin/Concert/AccessToManager.aspx?Id="+Eval("EventId")+"&HallType="+Eval("HallType")+"&Type=0"%>'
                                        ImageUrl="~/Themes/Admintheme/Image/Grid/formsetting.png" Visible='<%#(bool)Check(66) %>'
                                        data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="تهیه کننده" ToolTip="تهیه کننده"
                                        Width="15px" runat="server" />

                                     <asp:ImageButton ID="imgbtnChairType" PostBackUrl='<%# "~/Admin/Concert/ChairTypeManage.aspx?EventId="+Eval("EventId") %>'
                                        ImageUrl="~/Themes/Admintheme/Image/Grid/dt.png" Visible='<%#(bool)Check(63) %>'
                                        data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="انواع قیمت" ToolTip="انواع قیمت"
                                        Width="15px" runat="server" />

                                   <asp:ImageButton ID="imgbtnEventDay" OnClientClick=<%#" return CheckForChairType('" + Eval("EventId")+ "','" + "3"+"','0'"+ ");" %>
                                        ImageUrl="~/Themes/Admintheme/Image/Grid/detail.png" Visible='<%#(bool)Check(62) %>'
                                        data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="سانس ها" ToolTip="سانس ها"
                                        Width="15px" runat="server" />

                                  <%-- <asp:ImageButton ID="imgbtnArtist" PostBackUrl='<%# "~/Admin/Concert/ArtistManage.aspx?EventId="+Eval("EventId")+"&Name="+Eval("EventName") %>'
                                        ImageUrl="~/Themes/Admintheme/Image/Grid/user.png" Visible='<%#(bool)Check(71) %>'
                                        data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="نوازنده گان" ToolTip="نوازنده گان"
                                       Width="15px" runat="server" />--%>

                                  
                                    <asp:ImageButton ID="ImageButton1" OnClientClick=<%#" return CheckForChairType('" + Eval("EventId")+ "','" + "2"+ "','" +Eval("HallType").ToString()+ "');" %>
                                        ImageUrl="~/Themes/Admintheme/Image/Grid/pay.png" Visible='<%#(bool)Check(69) %>'
                                        data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="نماینده گان فروش" ToolTip="نماینده گان فروش"
                                        Width="15px" runat="server" />

                                      <asp:ImageButton ID="ImageButton4" PostBackUrl='<%# "~/Admin/Concert/EventAccessManage.aspx?EventId="+Eval("EventId")+"&EventName="+Eval("EventName").ToString()+"&ForLessChair="+Eval("HallIsLessChair").ToString() %>'
                                        ImageUrl="~/Themes/Admintheme/Image/Grid/UserGroup.png" Visible='<%#(bool)Check(104)  %>'    Enabled='<%#bool.Parse(Eval("ActiveStatus").ToString())?true:false %>' 
                                        data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="مدیریت دسترسی ها" ToolTip="مدیریت دسترسی ها"
                                        Width="15px" runat="server" />

                                      <asp:HyperLink ID="imgbtndownload"  Visible='<%#(bool)Check(130) %>'  target="_blank"  runat="server"> <img src="/Themes/Admin/Image/Grid/download.png" title="دانلود بلیت"  style="width:15px;height:15px" />
                                    </asp:HyperLink>

                                    
                                   <asp:ImageButton ID="btnAddImage" PostBackUrl='<%# "~/Admin/Image.aspx?EventId="+Eval("EventId")+"&Name="+Eval("EventName") %>' runat="server"  Visible='<%#(bool)Check(64) %>'
                                        ImageUrl="~/Themes/Admintheme/Image/Grid/picture.png"
                                        Width="15px" Height="15px" ToolTip="تصاویر " />
                                   
                                    <asp:ImageButton ID="btnAddViedo" PostBackUrl='<%# "~/Admin/Film.aspx?EventId="+Eval("EventId")+"&Name="+Eval("EventName") %>' runat="server"  Visible='<%#(bool)Check(126) && Eval("HowToDisplay").ToString()=="5" %>'
                                        ImageUrl="~/Themes/Admintheme/Image/Grid/uploadd.png"
                                        Width="15px" Height="15px" ToolTip="ویدئوها " />
                                    
                                    <asp:ImageButton ID="ImageButton2" PostBackUrl='<%# "~/Admin/Concert/AddPaymentForEvent.aspx?EventId="+Eval("EventId")+"&Name="+Eval("EventName") %>' runat="server" Visible='<%#(bool)Check(127) %>'  ImageUrl="~/Themes/Admintheme/Image/peyment.png"
                                        Width="15px" Height="15px" ToolTip="روش های پرداخت" />

                                      <asp:ImageButton id="imgbtnMessage" CommandName="SetMessage" CommandArgument='<%#Eval("EventId").ToString()+"~"+Eval("PaymentId").ToString()%>'  ImageUrl="~/Themes/Admintheme/Image/Grid/mail_reply_all.png"  AlternateText="مدیریت متن بعد از خرید " ToolTip="مدیریت متن بعد از خرید "  Visible='<%#(bool)Check(131) %>'  Width="15px" runat="server"></asp:ImageButton>


                                   <%--  <asp:ImageButton ID="imgbtnMessage"  
                                        ImageUrl="~/Themes/Admintheme/Image/Grid/mail_reply_all.png"   OnClientClick=<%# "OpenMessageManage('"+Eval("EventId").ToString()+"','"+Eval("EventName").ToString()+"')" %>
                                        data-toggle="tooltip" data-original-title="Default tooltip" 
                                        Width="15px" runat="server" />--%>



                                     <asp:ImageButton ID="imgbtnSearchFilter"  
                                        ImageUrl="~/Themes/Admintheme/Image/Grid/formfield.png" Visible='<%#(bool)Check(69) && (1==2) %>'  OnClientClick=<%# "OpenSearchFilter('"+Eval("EventId").ToString()+"','"+Eval("EventName").ToString()+"')" %>
                                        data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="فیلترهای جستجو" ToolTip="فیلترهای جستجو"
                                        Width="15px" runat="server" />

                                   <asp:ImageButton ID="btnEdit" CommandName="EditRow" runat="server" ImageUrl="~/Themes/Admintheme/Image/Grid/edit.png"
                                        data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="ویرایش" ToolTip="ویرایش"
                                        Width="15px" Height="15px" CommandArgument='<%#Eval("EventId")%>' Visible='<%#(bool)Check(2) %>' Enabled='<%#bool.Parse(Eval("ActiveStatus").ToString())?true:false %>' />

                                    <asp:ImageButton ID="imgBtnDelete" OnClientClick="javascript:return selectedRowInGridView(this)"
                                        CommandName="DeleteRow" ImageUrl="~/Themes/Admintheme/Image/Grid/delete.png" Visible='<%#(bool)Check(1) %>'
                                        data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="حذف" ToolTip="حذف"
                                        CommandArgument='<%# Eval("EventId")%>' Width="15px" runat="server" />
                                  
                                   
                                   
                                    
                               
                                </ItemTemplate>
                                <ItemStyle></ItemStyle>
                            </asp:TemplateField>
                              <asp:TemplateField ItemStyle-Width="20%">
                                <ItemTemplate>
                                       <asp:HyperLink ID="HyperLink1" CssClass="buyTicket"  Target="_blank" NavigateUrl='<%# "/Concert/"+Eval("EventId").ToString()+"?Admin=1" %>'  runat="server" style="    border: 1px solid #ee2f5a;border-radius: 50px;padding: 2px 15px 5px 15px;">
                                     رزرو غرفه
                                    </asp:HyperLink>
                                    </ItemTemplate>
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
                            <custom:Pager ID="custPager" runat="server" NewPageSize="1" OnPageChanged="custPager_PageChanged" />
                        </asp:PlaceHolder>
                        
                    </div>

                    
   
               
        </asp:Panel>
    </asp:Panel>
                    
                    <div id="myModal2" class="modal fade" style="z-index: 999999;" role="dialog">
              <div class="modal-dialog">

            <!-- Modal content-->
            <div class="modal-content">
                <div class="modal-header">
                    
                    <h5 class="modal-title"><asp:Label id="Label2" runat="server" Text="تعیین حداکثر تعداد بلیت قایل خرید"></asp:Label></h5>
                </div>
                <div  class="modal-body" style=" direction: rtl;text-align: right;box-sizing:inherit !important">
                <%--<asp:UpdatePanel ID="up2" runat="server">
                     <Triggers>
                        <asp:PostBackTrigger ControlID="btnsubmitMaxValue" />
                    </Triggers>
                    <ContentTemplate>--%>
                        <div dir="rtl" style="font-size: 8pt; text-align: right;">
                            درصورتی که می خواهید کاربر در هر بار خرید ، مجاز به خرید تعدادی بلیت باشد،تعداد مورد نظر را مشخص کنید
                        </div>
                        <div style="margin-top: 10px;">
                        </div>

                        <div style="text-align: left; padding-top: 5px; font-size: 8pt;">
                            <table border="0" cellpadding="0" cellspacing="5px" width="100%">
                                <tr>
                                    <td>
                                        <asp:Label ID="Label21" runat="server" Text="حداکثر تعداد بلیت قابل خرید  :"></asp:Label>
                                    </td>
                                    <td align="right" valign="middle">
                                        <asp:TextBox ID="tbvalue" runat="server" CssClass="textBoxStyle" ForeColor="Black"></asp:TextBox>
                                        <asp:LinkButton ID="btnsubmitMaxValue" runat="server" CssClass="btn btn-primary" OnClick="btnsubmitMaxValue_Click">ثبت</asp:LinkButton>&nbsp;
                                        <br />
                                         <asp:Label ID="lblMessage" runat="server" visible="false"  style="color:red;" Text="حداکثر تعداد بلیت باید بیشتر از 0 باشد ."></asp:Label>
                                    </td>
                                    <td align="right" valign="middle" colspan="3">&nbsp;
                                    </td>
                                </tr>

                            </table>
                            <br />
                            <button type="button" class="close" data-dismiss="modal">انصراف</button>
                            <%--<asp:LinkButton ID="btnCancel" runat="server" CssClass="btn alert-danger" OnClick="btnCancel_Click"
                                Style="margin-top: 4px;">انصراف</asp:LinkButton>--%>
                        </div>
                          <%--</ContentTemplate>
                            </asp:UpdatePanel>--%>
                    </div>
                </div>
                  </div>
                </div>
                     </ContentTemplate>
            </asp:UpdatePanel>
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
</asp:content>

