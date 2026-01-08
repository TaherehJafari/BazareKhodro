<%@ Page Title="" Language="C#" AutoEventWireup="true" CodeFile="UserByGroups.aspx.cs" Inherits="Admin_Concert_UserByGroups" %>

<%@ Register Src="~/Admin/Pager.ascx" TagPrefix="custom" TagName="Pager" %>

<%@ Register Assembly="DevExpress.Web.ASPxTreeList.v15.2, Version=15.2.4.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web.ASPxTreeList" TagPrefix="dx" %>
<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.4.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dx" %>


<%@ Register Assembly="DevExpress.Web.ASPxTreeList.v15.2" Namespace="DevExpress.Web.ASPxTreeList" TagPrefix="dx" %>


<asp:content id="Content1" contentplaceholderid="head" runat="server">
    <style>
     

     .table-data .grid td:nth-child(3) input, .table-data .grid td:nth-child(4) input, .table-data .grid td:nth-child(5) input, .table-data .grid td:nth-child(6) input {

    position: inherit !important;
    top: 13px !important;

}

    </style>
    <script src="/Themes/Admintheme/Js/Grid.js" type="text/javascript"></script>
    <script type="text/javascript">

        function OpenUser(Id, Type,Title) {
         
            $("#Add").empty();
            $("#Add").append('<iframe id="I1"   onload = "setIframeHeight( this.id )"  style="border: 1px dotted #000000; background-color: White;width:840px;min-height:400px; name="I1" src=AddUserInGroup.aspx?Id=' + Id + '&IdParent=' + Type + '&Title=' + Title.replace(" ", "&#32;")+ '></iframe>');
            $("#Add").dialog('open');
        }

        function OpenCategories(Id, Type) {
            
            $("#Add").empty();
            $("#Add").append('<iframe id="I1"   onload = "setIframeHeight( this.id )"  style="border: 1px dotted #000000; background-color: White;width:840px;min-height:300px; name="I1" src=AddUserCategory.aspx?Id=' + Id + '&IdParent=' + Type + '></iframe>');
            $("#Add").dialog('open');
        }

        function ShowPanelSearch() {
            if (document.getElementById("<%=pnlSearch.ClientID%>").style.display == "none")
                document.getElementById("<%=pnlSearch.ClientID%>").style.display = "Inline";
            else
                document.getElementById("<%=pnlSearch.ClientID%>").style.display = "none";
        }

        function OnTreeViewNodeClick(s, e) {
            $('#<%=hfId.ClientID %>').val(s.focusedKey);
        }

        function RefreshPage() {

            var button = document.getElementById("<%= btnRefresh.ClientID %>");

            __doPostBack(button.name, "OnClick");

            $("#Add").dialog('close');
        }
 
      
        function selectedRowInGridViewGroup() {
            return confirm(' با حذف گروه ،کاربران آن گروه نیز حذف خواهند شد ،آیا برای حذف مطمئن هستید ؟');
        }

        function selectedRowInGridViewUser() {
            return confirm('آیا برای حذف مطمئن هستید ؟');
        }


    </script>
    <style>
        .grid {
            border-bottom: 1px gray !important;
            border-left: hidden !important;
        }

            .grid td {
                /*  border-left: hidden !important;
                border-right: hidden !important;*/
                border-color: #eee !important;
            }
        .Search td {
        color: black !important;
        
        }
    </style>
</asp:content>
<asp:content id="Content2" contentplaceholderid="ContentPlaceHolder1" runat="server">
    <asp:Panel ID="Panel3"  Style="direction: rtl" runat="server">
        <asp:Panel ID="pnlSearch" GroupingText="جست و جو" Style="direction: rtl; display: none" CssClass="innerserchdiv" runat="server">
            <table class="Search">
                <tr>
                    <td style="color:white !important">کد ملی
                    </td>
                    <td>
                        <asp:TextBox ID="txtTitle" Style="width: 310px" runat="server"></asp:TextBox>
                    </td>
                </tr>
               <%-- <tr>
                    <td style="color:white !important">دسته بندی
                    </td>
                    <td class="undersearch" style="color:black !important; ">
                        <dx:ASPxComboBox ID="drpCategory"  Width="310px" RightToLeft="True" IncrementalFilteringMode="Contains" CssClass="combodevex" runat="server" ValueType="System.String"></dx:ASPxComboBox>
                    </td>
                </tr>--%>
                <tr>
                    <td colspan="4">
                        <asp:Button ID="btnSubmit" CssClass="Submit" runat="server" Text="جست و جو" OnClick="btnSubmit_Click" />
                    </td>
                </tr>
            </table>
        </asp:Panel>
        <div id="Add" style="overflow: none; display: none">
        </div>
        &nbsp;<asp:Panel ID="Panel1" GroupingText="" Style="direction: rtl" runat="server">
            <div class="DivFieldSection">
                <asp:ImageButton ID="btnAdd" PostBackUrl="~/Admin/concert/UserCategoryManage.aspx" ImageUrl="~/Themes/Admintheme/Image/listt.png"
                    data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="لیست گروه های کاربری" ToolTip="لیست گروه های کاربری"
                    runat="server" />
              
                <asp:ImageButton ID="btnRefresh" CausesValidation="false" OnClick="btnRefresh_Click" ImageUrl="~/Themes/Admintheme/Image/Refresh.png"
                    data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="به روز رسانی" ToolTip="به روز رسانی"
                    runat="server" />
                <input id="btnSearch" type="button" onclick="ShowPanelSearch();" class="Add" value=" "
                    data-toggle="tooltip" data-original-title="Default tooltip" title="جستجو" />
            </div>
        </asp:Panel>
        <asp:Panel ID="Panel2" GroupingText=" " Style="direction: rtl" runat="server">
            <asp:UpdatePanel ID="UpdatePanel" runat="server" UpdateMode="Conditional">
                <Triggers>
                    <asp:AsyncPostBackTrigger ControlID="btnRefresh" EventName="Click" />
                    <asp:AsyncPostBackTrigger ControlID="btnAdd" EventName="Click" />
                   <%-- <asp:AsyncPostBackTrigger ControlID="BtnEditCategory" EventName="Click" />--%>
                </Triggers>
                <ContentTemplate>
                    <asp:UpdateProgress ID="updateProgress" runat="server">
                        <%--OnLoad ="updateProgress_Load"--%>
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
                    <table class="titrt">
                        <tr>
                            <td class="first-td">ردیف</td>
                            <td class="second-td">کد ملی</td>
                            <td class="Third-td">وضعیت</td>
                           
                        </tr>
                    </table>
                    <asp:Repeater ID="rptCategories" runat="server" OnItemCommand="rptCategories_ItemCommand" OnItemDataBound="rptCategories_ItemDataBound">

                        <ItemTemplate>

                            <div class="item-table">
                                <asp:ImageButton ID="imgLoadProduct" CommandArgument='<%# Eval("UserGroupId")%>' CommandName="LoadProduct" 
                                    ImageUrl="~/Themes/Admintheme/Image/Grid/plus.png" runat="server" Width="15px" Height="15px" CssClass="pluss"
                                    data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="نمایش کاربران" ToolTip="نمایش کاربران" />
                            
                                <asp:ImageButton ID="imgUnloadProduct" CommandName="UnLoadProduct"
                                    runat="server" ImageUrl="~/Themes/Admintheme/Image/Grid/mines.png" Width="15px" Height="15px" Visible="false" CssClass="pluss"
                                    data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="عدم نمایش کاربران" ToolTip="عدم نمایش کاربران" />

                                <p class="titlegroups">
                                    <span class="group">گروه</span>
                                   <asp:Label runat="server" ID="categorynam" Text='<%#Eval("Title") %>' CssClass="grouptitle"></asp:Label>

                                </p>
                                <asp:HiddenField runat="server" Visible="false" ID="hfcategoryId" Value='<%#Eval("UserGroupId") %>' />
                                <p class="itemsss">
                                  
                                    <asp:ImageButton ID="btnAdd2"  OnClientClick=<%#"OpenUser(0," + Eval("UserGroupId").ToString() + ",'" + Eval("Title").ToString().Trim() + "')"  %>  ImageUrl="~/Themes/Admintheme/Image/Grid/plus.png"
                                        Width="18px" Height="18px" runat="server" Visible='<%#(bool)Check(3) %>'
                                        data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="کاربر جدید" ToolTip="کاربر جدید" />
                                           
                                <%--     <asp:ImageButton ID="ImageButton1" OnClientClick='<%#  "OpenUser(0,"+Eval("UserGroupId")+")"  %>' ImageUrl="~/Themes/Admintheme/Image/Grid/plus.png"
                                        Width="18px" Height="18px" runat="server" Visible='<%#(bool)Check(3) %>'
                                        data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="ویرایش گروهی" ToolTip="کاربر جدید" />--%>

                                    <input type="button" id="btnEditCategories" onclick='<%#  "OpenCategories("+Eval("UserGroupId")+",0,0)" %>' visible='<%#(bool)Check(2) %>'
                                        style="background-image: url(/Themes/Admintheme/Image/Grid/edit2.png); text-align: center; width: 18px; height: 18px; border: none !important; background-color: none !important;"
                                        data-toggle="tooltip" data-original-title="Default tooltip" title="ویرایش گروه" />

                                    <asp:ImageButton ID="btnDeletCategories" CommandName="DeleteUserGroup"  CommandArgument='<%# Eval("UserGroupId")%>' runat="server" ImageUrl="~/Themes/Admintheme/Image/Grid/deletet.png"
                                        Width="18px" Height="18px" OnClick="btnDeletCategories_Click" OnClientClick="javascript:return selectedRowInGridViewGroup(this)"  Visible='<%#(bool)Check(1) %>'
                                        data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="حذف گروه" ToolTip="حذف گروه" />


                                </p>

                            </div>
                            <div class="table-data">
                                <asp:GridView ID="grdUserInGroup" runat="server" PagerStyle-CssClass="FooterGrid" AllowPaging="true" CssClass="grid"
                                    PagerSettings-Visible="false" Width="100%" HeaderStyle-CssClass="HeadGrid" AutoGenerateColumns="False" ShowHeader="false"
                                    DataKeyNames="UserInGroupId,UserGroupId" OnRowCommand="grdUserInGroup_RowCommand" OnPageIndexChanging="grdUserInGroup_PageIndexChanging" PagerSettings-PageButtonCount="10" PageSize="500">

                                    <Columns>
                                        <asp:BoundField DataField="RowNumber" HeaderText="ردیف" SortExpression="RowNumber" />
                                        <asp:BoundField DataField="NationCode" HeaderText="کد ملی" />
                                        <asp:CheckBoxField DataField="IsActive" HeaderText="فعال" />
                                        <asp:TemplateField>
                                            <ItemTemplate>
                                                
                                                <%--<asp:ImageButton ID="imgEditGroup" CommandName="EditGroup" CommandArgument='<%# Eval("Id").ToString()+"-"+ Eval("UserGroupId").ToString()%>' runat="server" ImageUrl="~/Themes/Admintheme/Image/Grid/group.png"
                                                    Width="15px" Height="15px" ToolTip="ویرایش گروه" />--%>
                                                                                     
                                                <asp:ImageButton ID="btnEdit" CommandName="EditRow" runat="server" ImageUrl="~/Themes/Admintheme/Image/Grid/edit.png"
                                                    Width="15px" Height="15px" ToolTip="ویرایش کد ملی" Visible='<%#(bool)Check(105) %>' CommandArgument='<%# Eval("UserInGroupId").ToString()+"-"+ Eval("UserGroupId").ToString()%>' 
                                                    />
                                               
                                                <asp:ImageButton ID="imgBtnDelete" OnClientClick="javascript:return selectedRowInGridViewUser(this)"
                                                    CommandName="DeleteRow" ImageUrl="~/Themes/Admintheme/Image/Grid/delete.png"  Visible='<%#(bool)Check(106) %>'
                                                    ToolTip="حذف کاربر" CommandArgument='<%# Eval("UserInGroupId").ToString()+"-"+ Eval("UserGroupId").ToString()%>' Width="15px" runat="server" />
                                           
                                            </ItemTemplate>
                                            
                                        </asp:TemplateField>
                                    </Columns>
                                    <%-- <EmptyDataTemplate>
                            تاکنون هیچ اطلاعاتی ثبت نشده است
                        </EmptyDataTemplate>--%>
                                    <HeaderStyle CssClass="HeadGrid" />
                                    <PagerSettings Position="TopAndBottom" />
                                </asp:GridView>
                                <asp:HiddenField runat="server" ID="hfPageIndex" />
                                <div class="footer-data">
                                    <asp:PlaceHolder ID="Pg" runat="server">
                                        <custom:Pager ID="custPager" runat="server" NewPageSize="1" OnPageChanged="custPager_PageChanged" Visible="false" />
                                    </asp:PlaceHolder>
                                </div>
                            </div>
                        </ItemTemplate>
                    </asp:Repeater>
                    <asp:HiddenField ID="hfUserId" runat="server" />
                </ContentTemplate>
            </asp:UpdatePanel>
        </asp:Panel>

        <%--<div id="ChangeGroup" style="display: none">
            <table style="background-color: white">
                <tr>
                    <td>گروه کاربری
                    </td>
                    <td>
                        <dx:ASPxComboBox ID="drpCahngeCategory" RightToLeft="True" Height="20px" ValueType="System.Int32" Width="300px" IncrementalFilteringMode="Contains" runat="server"></dx:ASPxComboBox>

                    </td>
                </tr>
                <tr>
                    <td colspan="2"></td>
                </tr>

            </table>
            <asp:Button ID="BtnEditCategory" CssClass="Submit" runat="server" Text="ثبت" OnClick="BtnEditCategory_Click" />

        </div>--%>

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

