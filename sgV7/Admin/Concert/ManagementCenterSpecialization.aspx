<%@ Page Title="" Language="C#" EnableEventValidation="false" AutoEventWireup="true" CodeFile="ManagementCenterSpecialization.aspx.cs" Inherits="Admin_Concert_ManagementCenterSpecialization" %>
<%@ Register Assembly="DevExpress.Web.ASPxHtmlEditor.v15.2, Version=15.2.4.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web.ASPxHtmlEditor" TagPrefix="dx" %>
<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.4.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web" TagPrefix="dx" %>
<%@ Register Assembly="DevExpress.Web.ASPxSpellChecker.v15.2, Version=15.2.4.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web.ASPxSpellChecker" TagPrefix="dx" %>
<%@ Register Assembly="DevExpress.Web.ASPxSpellChecker.v15.2" Namespace="DevExpress.Web.ASPxSpellChecker" TagPrefix="dx" %>

<%@ Register Src="~/Admin/Pager.ascx" TagPrefix="custom" TagName="Pager" %>


<asp:content id="Content1" contentplaceholderid="head" runat="Server">
    <title></title>
    <%--<link href="../../Themes/Public/bootsnav-master/css/bootstrap.min.css" rel="stylesheet" />--%>
    <link href="../../Themes/Admin/Module/jquery-ui-1.9.1.custom.css" rel="stylesheet" type="text/css" />
    <script src="../../Themes/Template/Js/InsertTemplateForm.js"></script>
    <script src="../../Themes/Admin/Js/jquery.blockUI.js"></script>
    <script src="../../Themes/Admin/Js/jquery.min.js"></script>
    <script src="../../Themes/Admin/Js/Grid.js"></script>
    
    <script type="text/javascript">

        function ShowPanelSearch() {
            if (document.getElementById("<%=pnlSearch.ClientID%>").style.display == "none")
                document.getElementById("<%=pnlSearch.ClientID%>").style.display = "Inline";
            else
                document.getElementById("<%=pnlSearch.ClientID%>").style.display = "none";

        }
        function OpenAddSpecialty(Id = 0,HallId=0) {

            $("#Add").empty();

            $("#Add").append('<iframe id="I1"   onload = "setIframeHeight( this.id )"  style="border: 1px dotted #000000; background-color: White;width:750px;height:400px; name="I1" src=AddHallSpecialty.aspx?Id=' + Id + '&HallId=' + HallId + '></iframe>');
            $("#Add").dialog('open');
        }
        function OpenSearchFilter(Id, Name) {
            $("#Add").empty();

            $("#Add").append('<iframe id="I1"   onload = "setIframeHeight( this.id )"  style="border: 1px dotted #000000; background-color: White;width:750px;height:400px; name="I1" src=SearchFilter.aspx?Id=' + Id + '&Name=' + Name + '&Type=1' + '></iframe>');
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

      <%--  function openModal() {
           
            $('[id*=myModal]').modal('show');
        }    --%>

    </script>
   <%-- <style>
        .modal {
            width: 637px !important;
        }
    </style>--%>
</asp:content>
<asp:content id="Content2" contentplaceholderid="ContentPlaceHolder1" runat="Server">
    <div id="Add" style="overflow: none; display: none">
    </div>
        
                   
    <asp:Panel ID="pnlMain" GroupingText="مدیریت مشاورین" Style="direction: rtl; font-family: Tahoma"
        runat="server">
         <asp:HiddenField runat="server" id="hfId"></asp:HiddenField>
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
               
                <asp:ImageButton ID="btnAdd"  Enable='<%#(bool)Check(3) %>'  ImageUrl="~/Themes/Admintheme/Image/add.png"
                     data-original-title="Default tooltip" AlternateText="جدید" ToolTip="جدید"
                    runat="server" />

                
                <input id="btnSearch" type="button" onclick="ShowPanelSearch();" class="Add" value=" "
                    data-toggle="tooltip" data-original-title="Default tooltip" title="جستجو" />
                <asp:ImageButton ID="btnRefresh" CausesValidation="false" OnClick="btnRefresh_Click"
                    ImageUrl="~/Themes/Admintheme/Image/Refresh.png" runat="server"
                    data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="به روز رسانی" ToolTip="به روز رسانی" />
                 <asp:ImageButton ID="btnBack"  ImageUrl="~/Themes/Admintheme/Image/back.png" PostBackUrl="~/Admin/Concert/HallManage.aspx"
                    data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="بازگشت" ToolTip="بازگشت"
                    runat="server" />

            </div>
      
        <asp:Panel ID="Panel2" GroupingText=" " Style="direction: rtl" runat="server" CssClass="table-data">
              <asp:UpdatePanel ID="UpdatePanel" runat="server" UpdateMode="Conditional">
                <Triggers>
                    <asp:AsyncPostBackTrigger ControlID="btnRefresh" EventName="Click" />
                    <asp:AsyncPostBackTrigger ControlID="btnAdd" EventName="Click" />
                    <asp:AsyncPostBackTrigger ControlID="btnSubmit" EventName="Click" />
                    <%--<asp:AsyncPostBackTrigger ControlID="btnaddSpecialty" EventName="Click" />--%>
                  
                  
                    
                    
                </Triggers>
                <ContentTemplate>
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
             <asp:GridView ID="grdSpecialty" runat="server" PagerStyle-CssClass="FooterGrid" AllowPaging="true"
                        PagerSettings-Visible="false" Width="100%" HeaderStyle-CssClass="HeadGrid" AutoGenerateColumns="False"
                        DataKeyNames="Id" OnPageIndexChanging="grdSpecialty_PageIndexChanging" OnRowCommand="grdSpecialty_RowCommand" >
                        <Columns>
                            <asp:BoundField DataField="RowNumber" HeaderText="ردیف" SortExpression="RowNumber" />
                            
                            <asp:TemplateField HeaderStyle-CssClass="gridHeader" HeaderText="عنوان" ItemStyle-CssClass="gridCell">
                                <ItemTemplate>
                                  <asp:Label runat="server" Text='<%#Eval("Title").ToString() %>'></asp:Label>
                                </ItemTemplate>
                                <HeaderStyle CssClass="gridHeader" />
                                <ItemStyle CssClass="gridCell" />
                            </asp:TemplateField>
                                                    
                            <asp:TemplateField ItemStyle-Width="20%">
                                <ItemTemplate>
                                   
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
                    </asp:GridView>

          
                <div class="footer-data">
                        <asp:PlaceHolder ID="Pg" runat="server">
                            <custom:Pager ID="custPager" runat="server" OnPageChanged="custPager_PageChanged" />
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

