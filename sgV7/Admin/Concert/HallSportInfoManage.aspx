<%@ Page Title="" Language="C#" EnableEventValidation="false" AutoEventWireup="true" CodeFile="HallSportInfoManage.aspx.cs" Inherits="Admin_Concert_HallSportInfoManage" %>

<%@ Register Assembly="DevExpress.Web.ASPxTreeList.v15.2, Version=15.2.4.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web.ASPxTreeList" TagPrefix="dx" %>
<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.4.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dx" %>
<%@ Register Assembly="DevExpress.Web.ASPxTreeList.v15.2" Namespace="DevExpress.Web.ASPxTreeList" TagPrefix="dx" %>

<%@ Register Src="~/Admin/Pager.ascx" TagPrefix="custom" TagName="Pager" %>

<asp:content id="Content1" contentplaceholderid="head" runat="Server">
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

        function RefreshPage() {
          
            var button = document.getElementById("<%= btnRefresh.ClientID %>");

            __doPostBack(button.name, "OnClick");
            $("#Add").dialog('close');
        }

       
        function CheckForType(HallId, PageIndex, Id, HallType, Name, StartDate, EndDate) {

            $.ajax({
                dataType: "json",
                type: "POST",
                url: "HallSportInfoManage.aspx/CheckHasType",
                data: '{Id: ' + Id + '}',
                contentType: "application/json; charset=utf-8",

                success: function (response) {
                    if (response.d) {
                        window.location.href = 'HallSansManage.aspx?HallId=' + HallId + '&PageIndex=' + PageIndex + '&Id=' + Id + '&HallType=' + HallType + '&Name=' + Name + '&StartDate=' + StartDate + '&EndDate=' + EndDate;
                                     
                    }
                    else {
                    alert('برای تعریف جلسه باید ابتدا شیوه های رزرو  را تعیین کنید');
                    return false;
                    }

                },
                error: function (err) {
                    alert('برای تعریف جلسه باید ابتدا شیوه های رزرو  را تعیین کنید')

                    return;
                }
            });

        }

    </script>
</asp:content>
<asp:content id="Content2" contentplaceholderid="ContentPlaceHolder1" runat="Server">
  
    <div id="Add" style="overflow: none; display: none">
    </div>

    <asp:Panel ID="Panel3" GroupingText="" Style="direction: rtl; font-family: Tahoma"
        runat="server">

        <asp:Panel ID="Panel1" GroupingText="مدیریت اطلاعات سالن" Style="direction: rtl" runat="server">
                       
            <div class="DivFieldSection">
              
                
                <asp:ImageButton ID="btnAdd"  ImageUrl="~/Themes/Admintheme/Image/add.png"
                    data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="جدید" ToolTip="جدید"
                    runat="server" />
               
                <asp:ImageButton ID="btnRefresh" CausesValidation="false"   OnClick="btnRefresh_Click"
                    ImageUrl="~/Themes/Admintheme/Image/Refresh.png" runat="server"
                    data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="به روز رسانی" ToolTip="به روز رسانی" />
                 <asp:ImageButton ID="btnBack"  ImageUrl="~/Themes/Admintheme/Image/back.png" PostBackUrl="~/Admin/Concert/HallManage.aspx"
                    data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="بازگشت" ToolTip="بازگشت"
                    runat="server" />
             
            </div>
        </asp:Panel>
        <asp:Panel ID="Panel2" GroupingText=" " Style="direction: rtl" runat="server" CssClass="table-data">
            <asp:UpdatePanel ID="UpdatePanel" runat="server" UpdateMode="Conditional">
                <Triggers>
                   
                    <asp:AsyncPostBackTrigger ControlID="btnAdd" EventName="Click" />
                   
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
                    </asp:UpdateProgress>
                    <asp:GridView ID="grdHallSport" runat="server" PagerStyle-CssClass="FooterGrid" AllowPaging="true" PageSize="25"
                        PagerSettings-Visible="false" Width="100%" HeaderStyle-CssClass="HeadGrid" AutoGenerateColumns="False"
                        DataKeyNames="Id" OnPageIndexChanging="grdHallSport_PageIndexChanging" OnRowCommand="grdHallSport_RowCommand" >
                        <Columns>

                            <asp:BoundField DataField="RowNumber" HeaderText="ردیف" SortExpression="RowNumber" />
                            <asp:TemplateField HeaderStyle-CssClass="gridHeader" HeaderText="تاریخ شروع قرارداد" ItemStyle-CssClass="gridCell">
                                <ItemTemplate>
                                    <asp:HyperLink ID="hylStartDate" runat="server" Style="text-decoration: none;"><%#Function.ConvertToShamsi((DateTime)Eval("StartDate"))%></asp:HyperLink>
                                </ItemTemplate>
                                <HeaderStyle CssClass="gridHeader" />
                                <ItemStyle CssClass="gridCell" />
                            </asp:TemplateField>
                              <asp:TemplateField HeaderStyle-CssClass="gridHeader" HeaderText="تاریخ اتمام قرارداد" ItemStyle-CssClass="gridCell">
                                <ItemTemplate>
                                    <asp:HyperLink ID="hylEndDate" runat="server" Style="text-decoration: none;"><%#Function.ConvertToShamsi((DateTime)Eval("EndDate"))%></asp:HyperLink>
                                </ItemTemplate>
                                <HeaderStyle CssClass="gridHeader" />
                                <ItemStyle CssClass="gridCell" />
                            </asp:TemplateField>
                                
                           
                            <asp:BoundField DataField="Time" HeaderText="مدت زمان (دقیقه)" />
                            <asp:BoundField DataField="Price"  DataFormatString="{0:N0}"  HeaderText="قیمت پیش فرض" />
                              <asp:BoundField DataField="DefaultCaption"    HeaderText="عنوان پیش فرض " />
                            
                            <asp:BoundField DataField="ManagerName" HeaderText="مدیریت سالن" />
                           
                             

                            <asp:TemplateField ItemStyle-Width="20%">
                                <ItemTemplate>
                                     <asp:ImageButton ID="imgbtnMethod" CommandName="ReserveMethod" runat="server" ImageUrl="~/Themes/Admintheme/Image/Grid/listicon.png"
                                        data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="مدیریت شیوه های رزرو " ToolTip="مدیریت شیوه های رزرو "
                                        Width="15px" Height="15px" CommandArgument='<%#Eval("Id").ToString()+"~"+Eval("CountRecord").ToString()+"~"+Function.ConvertToShamsi((DateTime)Eval("EndDate"))+"-"+Function.ConvertToShamsi((DateTime)Eval("StartDate"))%>' Visible='<%#(bool)Check(93) %>'  Enabled='<%#CheckDate(Eval("EndDate").ToString()) %>' />
                                   
                                   
                                   <asp:ImageButton ID="imgbtnSansTime" OnClientClick=<%#" return CheckForType('"+Request.QueryString["HallId"]+ "','" + Request.QueryString["PageIndex"]+ "','" + Eval("Id").ToString()+ "','" + Request.QueryString["HallType"]+ "','" + Request.QueryString["Name"]+ "','" + Function.ConvertToShamsi((DateTime)Eval("StartDate"))+ "','" + Function.ConvertToShamsi((DateTime)Eval("EndDate")) +"');"  %>
                                        ImageUrl="~/Themes/Admintheme/Image/Grid/formsetting.png" Visible='<%#(bool)Check(94) %>' Enabled='<%#CheckDate(Eval("EndDate").ToString()) %>'
                                        data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="مدیریت جلسه ها" ToolTip="مدیریت جلسه ها"
                                        Width="15px" runat="server" />
                                   <asp:ImageButton ID="btnEdit" CommandName="EditRow" runat="server" ImageUrl="~/Themes/Admintheme/Image/Grid/edit.png"
                                        data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="ویرایش" ToolTip="ویرایش"
                                        Width="15px" Height="15px" CommandArgument='<%#Eval("Id")%>' Visible='<%#(bool)Check(2) %>'  Enabled='<%#CheckDate(Eval("EndDate").ToString()) %>' />

                                    <asp:ImageButton ID="imgBtnDelete" OnClientClick="javascript:return selectedRowInGridView(this)"
                                        CommandName="DeleteRow" ImageUrl="~/Themes/Admintheme/Image/Grid/delete.png" Visible='<%#(bool)Check(1) %>'
                                        data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="حذف" ToolTip="حذف" Enabled='<%#CheckDate(Eval("EndDate").ToString()) %>'
                                        CommandArgument='<%# Eval("Id")%>' Width="15px" runat="server" />
                                  
                                    
                               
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
                            <custom:Pager ID="custPager" runat="server" NewPageSize="1" OnPageChanged="custPager_PageChanged" />
                        </asp:PlaceHolder>
                        
                    </div>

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
</asp:content>

