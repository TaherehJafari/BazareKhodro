<%@ Page Language="C#" AutoEventWireup="true" CodeFile="ProductOffCustomAdd.aspx.cs" Inherits="Admin_ProductOffCustomAdd" %>
<%@ Register Src="~/Admin/Pager.ascx" TagPrefix="custom" TagName="Pager" %>
<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <script src="../Themes/Admintheme/Js/Grid.js" type="text/javascript"></script>
    <script src="../Themes/Admintheme/Js/jquery.min.js"></script>  
<script src="../Themes/Admintheme/Js/jquery.blockUI.js"></script>
    <style>
        body {
        text-align:right;
        direction:rtl;
        font-size:13px !important;
        }

        
.Add {
  background-color: transparent;
  background-image: url("../Themes/Admintheme/Image/Search.png");
  background-repeat: no-repeat;
  border-width: 0;
  cursor: pointer;
  height: 32px;
  margin: 0;
  padding: 0;
  width: 32px !important;
  position:relative;
  top:-10px;
}
    </style>
     <script type="text/javascript">

         function SuccessSubmit() {
             parent.location.reload();
         }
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
          
         function SelectAllCheckboxes(chk) {
             $('#<%=grdProduct.ClientID %>').find("input:checkbox[Id*=chbDelete]").each(function () {

                if (this != chk) {
                    this.checked = chk.checked;
                }
            });
        }
         </script>
</head>
<body>
    <form id="form1" runat="server">
    <div>
      <asp:ScriptManager ID="ScriptManager1" runat="server">
      </asp:ScriptManager>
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

            <asp:RadioButtonList runat="server"  ID="rblType" OnSelectedIndexChanged="rblType_SelectedIndexChanged" AutoPostBack="true"  RepeatDirection="Horizontal" >
                <asp:ListItem Text="کل گروه" Value="1" Selected="True" ></asp:ListItem>
                <asp:ListItem Text="انتخاب سفارشی محصولات گروه" Value="2" ></asp:ListItem>
            </asp:RadioButtonList>
     <asp:Panel ID="PnlProduct" GroupingText="محصولات" Style="direction: rtl; font-family: Tahoma" Visible="false" 
        runat="server">
        <asp:Panel ID="pnlSearch" GroupingText="جست و جو" Style="direction: rtl; display: none" CssClass="innerserchdiv"
            runat="server">
            <table class="Search">
                <tr>
                    <td>
                        عنوان
                    </td>
                    <td>
                     <asp:TextBox ID="txtTitle" Style="width: 220px" runat="server"></asp:TextBox>
                    </td>
                </tr>
                <tr>
                    <td colspan="2">
                        <asp:Button ID="btnSubmit" CssClass="Submit" runat="server" Text="جست و جو" OnClick="btnSubmit_Click" />
                    </td>
                </tr>
            </table>
        </asp:Panel>
        <asp:Panel ID="Panel1" GroupingText="" Style="direction: rtl" runat="server">
            <div class="DivFieldSection">
              
                <input id="btnSearch" type="button" onclick="ShowPanelSearch();" class="Add" value=" " 
                    data-toggle="tooltip" data-original-title="Default tooltip" title="جستجو" 
                    />
                <asp:ImageButton ID="btnRefresh" CausesValidation="false" OnClick="btnRefresh_Click"
                    ImageUrl="~/Themes/Admintheme/Image/Refresh.png" runat="server"
                    data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="به روز رسانی" ToolTip="به روز رسانی"
                     />
            </div>
        </asp:Panel>
        <asp:Panel ID="Panel2" GroupingText=" " Style="direction: rtl" runat="server" CssClass="table-data">
           
                    <asp:GridView ID="grdProduct" runat="server" PagerStyle-CssClass="FooterGrid" AllowPaging="true"
                        PagerSettings-Visible="false" Width="100%" HeaderStyle-CssClass="HeadGrid" AutoGenerateColumns="False"
                        DataKeyNames="Id,CategoryId" OnPageIndexChanging="grdProduct_PageIndexChanging" >
                        <Columns>
                            <asp:TemplateField ItemStyle-Width="6%">
                                <HeaderTemplate>
                                    <table cellpadding="0" cellspacing="0" style="width: 100%">
                                        <tr>
                                            <td>
                                                <asp:CheckBox ID="chbSelectAll" onclick="javascript:SelectAllCheckboxes(this);" runat="server" />
                                            </td>
                                           <%-- <td>
                                                <asp:ImageButton ID="imgBtnDelete" CommandName="DeleteAllRow" ImageUrl="~/Themes/Admintheme/Image/Grid/deletet.png"
                                                    data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="حذف" ToolTip="حذف"
                                                    OnClientClick="javascript:return DeleteAll(this)" runat="server" />
                                            </td>--%>
                                        </tr>
                                    </table>
                                </HeaderTemplate>
                                <ItemTemplate>
                                   <%-- <input type="checkbox" name="chbDelete" id="chbDelete"  value = '<%# Eval("Id") %>' />--%>
                                    <asp:CheckBox ID="chbDelete" runat="server" Checked='<%# Eval("IsCheck").ToString()=="1" %>' />
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:BoundField DataField="RowNumber" HeaderText="ردیف" SortExpression="RowNumber" />
                            <asp:BoundField DataField="Title" HeaderText="عنوان" />
                            <asp:BoundField DataField="Price" HeaderText="قیمت" />
                            <asp:BoundField DataField="CreatBy" HeaderText="کاربر" />
                            <asp:BoundField DataField="CreatDate" HeaderText="تاریخ" />
                        </Columns>
                        <EmptyDataTemplate>
                            تاکنون هیچ اطلاعاتی ثبت نشده است
                        </EmptyDataTemplate>
                        <HeaderStyle CssClass="HeadGrid" />
                        <PagerSettings Position="TopAndBottom" />
                    </asp:GridView>
                    
                   <asp:HiddenField runat="server" id="hfPageIndex" />

                    <div class="footer-data">
                    <asp:PlaceHolder ID="Pg" runat="server">
                    <custom:Pager ID="custPager" runat="server" OnPageChanged="custPager_PageChanged" />
                    </asp:PlaceHolder>
                    </div>

                  
        </asp:Panel>

        </asp:Panel>

                      <div>
                        <asp:Button ID="BtnConfirm" CssClass="Submit" runat="server" Text="ثبت" OnClick="BtnConfirm_Click"/>
                        <asp:Label runat="server" ID="lblMsg" ForeColor="Red" ></asp:Label>
                    </div>
                </ContentTemplate>
            </asp:UpdatePanel>
    </div>
    </form>
</body>
</html>
