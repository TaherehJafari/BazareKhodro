<%@ Page Title="" Language="C#" EnableEventValidation="false"
    AutoEventWireup="true" CodeFile="Product.aspx.cs" Inherits="Admin_ProductAdd" %>

<%@ Register Src="~/Admin/Pager.ascx" TagPrefix="custom" TagName="Pager" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <title>محصولات</title>
    <script src="../Themes/Admintheme/Js/Grid.js" type="text/javascript"></script>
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
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div id="Add" style="overflow: none; display: none">
    </div>
    <asp:Panel ID="Panel3" GroupingText="ترتیب نمایش محصولات" Style="direction: rtl; font-family: Tahoma"
        runat="server">
        <asp:Panel ID="pnlSearch" GroupingText="جست و جو" Style="direction: rtl" CssClass="innerserchdiv"
            runat="server">
            <table class="Search">
                <tr>
                    <td>عنوان
                    </td>
                    <td>
                        <asp:TextBox ID="txtTitle" Style="width: 220px" runat="server"></asp:TextBox>
                    </td>
                </tr>
                <tr>
                    <td>دسته بندی
                    </td>
                    <td>
                        <asp:DropDownList ID="drpCategory" runat="server"
                            Font-Names="Tahoma"
                            Style="width: 200px">
                        </asp:DropDownList>
                    </td>
                </tr>
                <tr>
                    <td colspan="4">
                        <asp:Button ID="btnSubmit" CssClass="Submit" runat="server" Text="جست و جو" OnClick="btnSubmit_Click" />
                    </td>
                </tr>
            </table>
        </asp:Panel>
        &nbsp;<asp:Panel ID="Panel1" GroupingText="" Style="direction: rtl" runat="server">
            <div class="DivFieldSection">
                <a href="Products.aspx" style="float: left; margin-right: 4px;" data-toggle="tooltip" data-original-title="Default tooltip" alternatetext="بازگشت به لیست محصولات" tooltip="بازگشت به لیست محصولات" title="بازگشت به لیست محصولات">

                    <img src="../Themes/Admintheme/Image/back.png" />

                </a>
                <input id="btnSearch" type="button" onclick="ShowPanelSearch();" class="Add" value=" "
                    data-toggle="tooltip" data-original-title="Default tooltip" title="جستجو" />
                <asp:ImageButton ID="btnRefresh" CausesValidation="false" OnClick="btnRefresh_Click"
                    ImageUrl="~/Themes/Admintheme/Image/Refresh.png" runat="server"
                    data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="به روز رسانی" ToolTip="به روز رسانی" />

            </div>
        </asp:Panel>
        <asp:Panel ID="Panel2" GroupingText=" " Style="direction: rtl" runat="server" CssClass="table-data">
            <asp:UpdatePanel ID="UpdatePanel" runat="server" UpdateMode="Conditional">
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
                    </asp:UpdateProgress>
                    <asp:GridView ID="grdProduct" runat="server" PagerStyle-CssClass="FooterGrid" AllowPaging="true"
                        PagerSettings-Visible="false" Width="100%" HeaderStyle-CssClass="HeadGrid" AutoGenerateColumns="False"
                        DataKeyNames="Id,CategoryId" OnPageIndexChanging="grdProduct_PageIndexChanging" OnRowCommand="grdProduct_RowCommand">
                        <Columns>

                            <asp:BoundField DataField="RowNumber" HeaderText="ردیف" SortExpression="RowNumber" />
                            <asp:TemplateField HeaderText="ترتیب نمایش" SortExpression="Number">
                                <ItemTemplate>
                                    <asp:ImageButton ID="btnUp" CommandName="0" ImageUrl="~/Themes/Admintheme/Image/Grid/icon2.jpg" CommandArgument='<%# Eval("Id")%>' runat="server" />

                                    <asp:Label ID="lblNumber" runat="server" Text='<%#Eval("Number")%>'></asp:Label>
                                    <asp:ImageButton ID="btnDown" CommandName="1" ImageUrl="~/Themes/Admintheme/Image/Grid/icon1.jpg" CommandArgument='<%# Eval("Id")%>' runat="server" />


                                </ItemTemplate>
                                <ItemStyle></ItemStyle>
                            </asp:TemplateField>

                            <%--  <asp:CheckBoxField DataField="IsActive" HeaderText="فعال" />--%>
                            <asp:BoundField DataField="Title" HeaderText="عنوان" />
                            <%--<asp:BoundField DataField="ProductCount" HeaderText="تعداد" />--%>
                            <asp:BoundField DataField="Price" HeaderText="قیمت" />
                            <asp:BoundField DataField="VisitProduct" HeaderText="تعداد بازدید" />

                            <asp:BoundField DataField="CreatBy" HeaderText="کاربر" />
                            <asp:BoundField DataField="CreatDate" HeaderText="تاریخ" />



                            <%--      <asp:TemplateField HeaderText="تصاویر">
          <ItemTemplate>
     <asp:ImageButton ID="btnAddImage"   PostBackUrl='<%# "~/Admin/Image.aspx?Product="+Eval("Id")+"&Name="+Eval("Title") %>'    runat="server"   ImageUrl="~/Themes/Admin/Image/Grid/plus.png"
                                Width="15px" Height="15px"      />

          </ItemTemplate>

      </asp:TemplateField>

                              <asp:TemplateField HeaderText="فایل ضمیمه">
          <ItemTemplate>
     <asp:ImageButton ID="btnAddFile" PostBackUrl='<%# "~/Admin/FileUpload.aspx?Product="+Eval("Id")+"&Name="+Eval("Title") %>'    runat="server"   ImageUrl="~/Themes/Admin/Image/Grid/plus.png"
                                Width="15px" Height="15px"      />

          </ItemTemplate>

      </asp:TemplateField>
                              <asp:TemplateField HeaderText="محصولات مرتبط">
                                <ItemTemplate>
                                      <asp:ImageButton ID="btnRel" CommandName="RelRow" runat="server" ImageUrl="~/Themes/Admin/Image/Grid/edit.png"
                                        Width="15px" Height="15px" ToolTip="محصولات مرتبط" CommandArgument='<%# Eval("Id")%>' />

                                    </ItemTemplate>
                                  </asp:TemplateField>

                            <asp:TemplateField>
                                <ItemTemplate>
                                                        <asp:ImageButton ID="ImageButton1" CommandName="Comment" runat="server" ImageUrl="~/Themes/Admin/Image/Grid/user_blue_edit.png"
                                        Width="15px" Height="15px" ToolTip="نظرات"  Visible='<%# Eval("ComentId").ToString()=="1"?false:true   %>'  CommandArgument='<%# Eval("Id")%>' />

                                    <asp:ImageButton ID="btnEdit" CommandName="EditRow" runat="server" ImageUrl="~/Themes/Admin/Image/Grid/edit.png"
                                        Width="15px" Height="15px" ToolTip="ویرایش" CommandArgument='<%# Eval("Id")%>' />

                                      <asp:ImageButton ID="imgBtnDelete" OnClientClick="javascript:return selectedRowInGridView(this)"
                                        CommandName="DeleteRow" ImageUrl="~/Themes/Admin/Image/Grid/delete.png"
                                        CommandArgument='<%# Eval("Id")%>' Width="15px" runat="server" />

                                   
                                    
        
                                </ItemTemplate>
                                <ItemStyle></ItemStyle>
                            </asp:TemplateField>

                            --%>
                        </Columns>
                        <EmptyDataTemplate>
                            تاکنون هیچ اطلاعاتی ثبت نشده است
                        </EmptyDataTemplate>
                        <HeaderStyle CssClass="HeadGrid" />
                        <PagerSettings Position="TopAndBottom" />
                    </asp:GridView>

                    <asp:HiddenField runat="server" ID="hfPageIndex" />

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
                autoOpen: false
                , width: 900,
                modal: true
            });
        });
        function pageLoad(sender, args) {
            if (args.get_isPartialLoad()) {
                $("#Add").dialog({
                    autoOpen: false,
                    width: 900,
                    modal: true
                });
            }
        }
    </script>
</asp:Content>
