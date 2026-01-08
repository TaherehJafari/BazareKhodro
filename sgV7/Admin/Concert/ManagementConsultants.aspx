<%@ Page Title="" Language="C#" EnableEventValidation="false" AutoEventWireup="true" CodeFile="ManagementConsultants.aspx.cs" Inherits="Admin_Concert_ManagementConsultants" %>

<%@ Register Assembly="DevExpress.Web.ASPxTreeList.v15.2, Version=15.2.4.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web.ASPxTreeList" TagPrefix="dx" %>
<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.4.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dx" %>
<%@ Register Assembly="DevExpress.Web.ASPxTreeList.v15.2" Namespace="DevExpress.Web.ASPxTreeList" TagPrefix="dx" %>
<%@ Register Src="~/Admin/Pager.ascx" TagPrefix="custom" TagName="Pager" %>


<asp:content id="Content1" contentplaceholderid="head" runat="Server">
    <title></title>
    <link href="../../Themes/Admintheme/Styles/ReportCss.css" rel="stylesheet" />
    <script src="../../Themes/Admin/Js/Grid.js"></script>
    <script src="../../Themes/Admin/Js/jquery.min.js"></script>
    <script type="text/javascript">
        $("[src*=plus]").live("click", function () {
            $(this).closest("tr").after("<tr><td></td><td colspan = '999'>" + $(this).next().html() + "</td></tr>")
            $(this).attr("src", "../../Themes/Admintheme/Image/Grid/minus.png");
        });
        $("[src*=minus]").live("click", function () {
            $(this).attr("src", "../../Themes/Admintheme/Image/Grid/plusa.png");
            $(this).closest("tr").next().remove();
        });
    </script>
    <%--<script src="../Themes/Admintheme/Js/Grid.js" type="text/javascript"></script>--%>
    <script type="text/javascript">

        function ShowPanelSearch() {
            if (document.getElementById("<%=pnlSearch.ClientID%>").style.display == "none")
                document.getElementById("<%=pnlSearch.ClientID%>").style.display = "Inline";
            else
                document.getElementById("<%=pnlSearch.ClientID%>").style.display = "none";

        }
        function SuccessSubmit() {

            window.top.window.RefreshPage();

        }
        function RedirectPage(ConsultId, HallId) {
            // alert(ConsultId + ' ' + HallId)
            $("#Add").dialog('close');
            window.location.href = "Hallmanage.aspx?SpecialId=" + ConsultId + "&HallId=" + HallId;
        }
        function OpenAddConsulting(Id = 0, HallId = 0) {


            $("#Add").empty();

            $("#Add").append('<iframe id="I1"   onload = "setIframeHeight( this.id )"  style="border: 1px dotted #000000; background-color: White;width:750px;height:400px; name="I1" src=addConsulting.aspx?Id=' + Id + '&HallId=' + HallId + '></iframe>');
            $("#Add").dialog('open');


        }
        function OpenHallAdd(HallId = 0, HallSansId = 0, Type = -1, ConsultingId, HallSpecialtyId, PageIndex = 0, ConsultingName = '') {


            // alert(HallId + ' HallId' + Type + ' Type' + ConsultingId + '  ConsultingId' + ' HallSpecialtyId '+HallSpecialtyId+ PageIndex + '  PageIndex');
            $("#Add").empty();
            if (HallSansId != 0)
                PageIndex = -1;//ویرایش سالن
            $("#Add").append('<iframe id="I1"   onload = "setIframeHeight( this.id )"  style="border: 1px dotted #000000; background-color: White;width:750px;height:400px; name="I1" src=AddHall.aspx?HallId=' + HallId + '&HallSansId=' + HallSansId + '&Type=' + Type + '&PageIndex=' + PageIndex + '&ConsultingId=' + ConsultingId + '&HallSpecialtyId=' + HallSpecialtyId + '&ConsultingName=' + ConsultingName.replace(/\s/g, '+') + '></iframe>');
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






    </script>
    
</asp:content>
<asp:content id="Content2" contentplaceholderid="ContentPlaceHolder1" runat="Server">
    <div id="Add" style="overflow: none; display: none">
    </div>

    <asp:Panel ID="Panel3" GroupingText="" Style="direction: rtl; font-family: Tahoma"
        runat="server">
        <asp:Panel ID="pnlMain" GroupingText="مدیریت مشاورین" Style="direction: rtl" runat="server">
            <asp:Panel ID="pnlSearch" GroupingText="جست و جو" Style="direction: rtl; display: none" CssClass="innerserchdiv"
                runat="server">
                <table class="Search">
                    <tr>
                        <td>نام
                        </td>
                        <td>
                            <asp:TextBox ID="txtName" Style="width: 200px" runat="server"></asp:TextBox>
                        </td>
                       
                    </tr>
                     <tr>
                        <td>نام خانوادگی
                        </td>
                        <td>
                            <asp:TextBox ID="txtFamily" Style="width: 200px" runat="server"></asp:TextBox>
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
                <asp:ImageButton ID="btnAdd" Enable='<%#(bool)Check(3) %>'  ImageUrl="~/Themes/Admintheme/Image/add.png"
                    data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="جدید" ToolTip="جدید"
                    runat="server" />
                  <asp:ImageButton ID="imgbtAllInfoExort" ToolTip="خروجی اکسل" Width="30" Height="30px"  runat="server" ImageUrl="~/Themes/Admintheme/Image/excel.png" OnClick="imgbtAllInfoExort_Click" />
                <input id="btnSearch" type="button" onclick="ShowPanelSearch();" class="Add" value=" "
                    data-toggle="tooltip" data-original-title="Default tooltip" title="جستجو" />
                <asp:ImageButton ID="btnRefresh" CausesValidation="false" OnClick="btnRefresh_Click"
                    ImageUrl="~/Themes/Admintheme/Image/Refresh.png" runat="server"
                    data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="به روز رسانی" ToolTip="به روز رسانی" />
                  <asp:ImageButton ID="btnBack"  ImageUrl="~/Themes/Admintheme/Image/back.png" PostBackUrl="/Admin/Concert/HallManage.aspx"
                    data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="بازگشت" ToolTip="بازگشت"
                    runat="server" />
            </div>
        </asp:Panel>
        <asp:Panel ID="Panel2" GroupingText=" " Style="direction: rtl" runat="server" CssClass="table-data">
            <asp:UpdatePanel ID="UpdatePanel" runat="server" UpdateMode="Conditional">
                <Triggers>
                    <asp:AsyncPostBackTrigger ControlID="btnRefresh" EventName="Click" />
                    <asp:AsyncPostBackTrigger ControlID="btnAdd" EventName="Click" />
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
                    </asp:UpdateProgress>
                    <asp:HiddenField ID="hfId" runat="server" />
                     <asp:GridView ID="grdConsultant" runat="server" AutoGenerateColumns="False" CssClass="grid"
                        DataKeyNames="Id" PagerStyle-CssClass="gridPager" PageSize="25" Style="width: 100%;"
                        Width="100%" AllowPaging="True"  onPageIndexChanging= "grdConsultant_PageIndexChanging"  OnRowCommand="grdConsultant_RowCommand"   OnDataBound="grdConsultant_DataBound" BackColor="White" BorderColor="White" BorderStyle="Ridge" BorderWidth="2px" CellPadding="3" CellSpacing="1" GridLines="None">
                        
                        <Columns>
                            <asp:TemplateField>
                                <ItemTemplate>
                                    <asp:Label ID="lblConsultingId" runat="server" Text='<%# Eval("Id") %>' Visible="False"></asp:Label>
                                    <img alt="" style="cursor: pointer" src="../../Themes/Admintheme/Image/Grid/plusa.png" />
                                    <asp:Panel ID="pnlHallSportInfo" runat="server" Style="display: none">
                                        <asp:GridView ID="grdSpecial" runat="server" AutoGenerateColumns="False"  
                                            CssClass="grid" DataKeyNames="SpecialId" Width="100%">
                                            <Columns>

                                             <asp:TemplateField HeaderText="عنوان تخصص">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblStartDate" runat="server" Text='<%#Eval("Title").ToString()%>'></asp:Label>
                                                       
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                
                                               <asp:TemplateField HeaderText="عملیات" >
                                                    <ItemTemplate>
                                                        <asp:Button  id="btnCreateTime" CommandName="Schedule" visible='<%#bool.Parse(Eval("IsSeparateAdvice").ToString())?true:false %>'  CommandArgument='<%#Eval("SpecialId").ToString()+"~"+Eval("HallSansId").ToString()+"~"+Eval("ConsulttingTitle").ToString()+"~"+Eval("HallConsultingId").ToString() %>' runat="server" Text="تعریف زمانبندی حضور مشاور"></asp:Button>
                                       
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                

                                            </Columns>
                                            <EmptyDataTemplate>
                                                اطلاعاتی برای نمایش وجود ندارد
                                            </EmptyDataTemplate>
                                        </asp:GridView>
                                  </asp:Panel>
                                </ItemTemplate>
                                <HeaderStyle CssClass="gridHeader" />
                                <ItemStyle CssClass="gridCell" BorderColor="#CCCCCC" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderStyle-CssClass="gridHeader" HeaderText="نام" ItemStyle-CssClass="gridCell">
                                <ItemTemplate>
                                  <asp:Label runat="server" Text='<%#Eval("Name").ToString() %>'></asp:Label>
                                </ItemTemplate>
                                <HeaderStyle CssClass="gridHeader" />
                                <ItemStyle CssClass="gridCell" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderStyle-CssClass="gridHeader" HeaderText="نام خانوادگی" ItemStyle-CssClass="gridCell">
                                <ItemTemplate>
                                  <asp:Label runat="server" Text='<%#Eval("Family").ToString() %>'></asp:Label>
                                </ItemTemplate>
                                <HeaderStyle CssClass="gridHeader" />
                                <ItemStyle CssClass="gridCell" />
                            </asp:TemplateField>
                             <asp:TemplateField ItemStyle-Width="20%">
                                <ItemTemplate>
                                <asp:Button  id="Button1" CommandName="Schedule" visible='<%#bool.Parse(Eval("IsSeparateAdvice").ToString())?false:true %>'  
                                        runat="server" Text="تعریف زمانبندی حضور مشاور" CommandArgument='<%#"-1"+"~"+Eval("HallSansId").ToString()+"~"+Eval("Name").ToString()+" "+Eval("Family").ToString()+"~"+Eval("Id").ToString() %>'  ></asp:Button>
                                    </ItemTemplate>
                                 </asp:TemplateField>
                                       
                             <asp:TemplateField ItemStyle-Width="20%">
                                <ItemTemplate>
                          
                                   <asp:ImageButton ID="ImageButton5" CommandName="EditRow" runat="server" ImageUrl="~/Themes/Admintheme/Image/Grid/edit.png"
                                        data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="ویرایش" ToolTip="ویرایش"
                                        Width="15px" Height="15px" CommandArgument='<%#Eval("Id")%>' Visible='<%#(bool)Check(2) %>'  />

                                    <asp:ImageButton ID="ImageButton6" OnClientClick="javascript:return selectedRowInGridView(this)"
                                        CommandName="DeleteRow" ImageUrl="~/Themes/Admintheme/Image/Grid/delete.png" Visible='<%#(bool)Check(1) %>'
                                        data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="حذف" ToolTip="حذف"
                                        CommandArgument='<%# Eval("Id")%>' Width="15px" runat="server" />
                                   
                                    <asp:ImageButton ID="ImageButton3" 
                                        CommandName="showSchedule" ImageUrl="~/Themes/Admintheme/Image/Grid/detail.png" Visible="false"
                                        data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="مشاهده زمانبندی حضور مشاور" ToolTip="مشاهده زمانبندی حضور مشاور"
                                        CommandArgument='<%# Eval("Id")%>' Width="15px" runat="server" />
                                    
                               
                                </ItemTemplate>
                                <ItemStyle></ItemStyle>
                            </asp:TemplateField>

                        </Columns>
                        <EmptyDataTemplate>
                            اطلاعاتی برای نمایش وجود ندارد
                        </EmptyDataTemplate>
                        <FooterStyle BackColor="#C6C3C6" ForeColor="Black" />
                      
                      
                        <SelectedRowStyle BackColor="#9471DE" Font-Bold="True" ForeColor="White" />
                        <SortedAscendingCellStyle BackColor="#F1F1F1" />
                        <SortedAscendingHeaderStyle BackColor="#594B9C" />
                        <SortedDescendingCellStyle BackColor="#CAC9C9" />
                        <SortedDescendingHeaderStyle BackColor="#33276A" />
                    </asp:GridView>





                  <%--  <asp:GridView ID="grdConsultant2" runat="server" PagerStyle-CssClass="FooterGrid" AllowPaging="true"
                        PagerSettings-Visible="false" Width="100%" HeaderStyle-CssClass="HeadGrid" AutoGenerateColumns="False"
                        DataKeyNames="Id" OnPageIndexChanging="grdConsultant_PageIndexChanging" OnRowCommand="grdConsultant_RowCommand" >
                        <Columns>
                            <asp:BoundField DataField="RowNumber" HeaderText="ردیف" SortExpression="RowNumber" />
                            
                            <asp:TemplateField HeaderStyle-CssClass="gridHeader" HeaderText="نام" ItemStyle-CssClass="gridCell">
                                <ItemTemplate>
                                  <asp:Label runat="server" Text='<%#Eval("Name").ToString() %>'></asp:Label>
                                </ItemTemplate>
                                <HeaderStyle CssClass="gridHeader" />
                                <ItemStyle CssClass="gridCell" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderStyle-CssClass="gridHeader" HeaderText="نام خانوادگی" ItemStyle-CssClass="gridCell">
                                <ItemTemplate>
                                  <asp:Label runat="server" Text='<%#Eval("Family").ToString() %>'></asp:Label>
                                </ItemTemplate>
                                <HeaderStyle CssClass="gridHeader" />
                                <ItemStyle CssClass="gridCell" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderStyle-CssClass="gridHeader" HeaderText="تخصص" ItemStyle-CssClass="gridCell">
                                <ItemTemplate>
                                  <asp:Label runat="server" Text='<%#Eval("SpecialtyTitle").ToString() %>'></asp:Label>
                                </ItemTemplate>
                                <HeaderStyle CssClass="gridHeader" />
                                <ItemStyle CssClass="gridCell" />
                            </asp:TemplateField>
                                                    
                            <asp:TemplateField ItemStyle-Width="20%">
                                <ItemTemplate>

                                    <asp:ImageButton ID="ImageButton1" CommandName="Schedule" runat="server" ImageUrl="~/Themes/Admintheme/Image/Grid/detail.png"
                                        data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="تعریف زمانبندی حضور مشاور" ToolTip="تعریف زمانبندی حضور مشاور"
                                        Width="15px" Height="15px" CommandArgument='<%#Eval("Id").ToString()+"~"+Eval("HallSansId").ToString()+"~"+Eval("Name").ToString()+" "+Eval("Family").ToString() %>' Visible='<%#(bool)Check(2) %>'  />

                                    <asp:ImageButton ID="ImageButton2" CommandName="showSchedule" runat="server" ImageUrl="~/Themes/Admintheme/Image/Grid/data.png"
                                        data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="مشاهده زمانبندی حضور مشاور" ToolTip="مشاهده زمانبندی حضور مشاور"
                                        Width="15px" Height="15px" CommandArgument='<%#Eval("Id").ToString() %>' Visible='<%#(bool)Check(2) %>'  />

                                    
                                   <asp:ImageButton ID="btnEdit" CommandName="EditRow" runat="server" ImageUrl="~/Themes/Admintheme/Image/Grid/edit.png"
                                        data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="ویرایش" ToolTip="ویرایش"
                                        Width="15px" Height="15px" CommandArgument='<%#Eval("Id")%>' Visible='<%#(bool)Check(2) %>'  />

                                    <asp:ImageButton ID="imgBtnDelete" OnClientClick="javascript:return selectedRowInGridView(this)"
                                        CommandName="DeleteRow" ImageUrl="~/Themes/Admintheme/Image/Grid/delete.png" Visible='<%#(bool)Check(1) %>'
                                        data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="حذف" ToolTip="حذف"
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
                    </asp:GridView>--%>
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

