<%@ Page Title="" Language="C#" EnableEventValidation="false"
    AutoEventWireup="true" CodeFile="ConfirmationForMembership.aspx.cs" Inherits="Admin_ConfirmationForMembership" %>

<%@ Register Src="~/Admin/Pager.ascx" TagPrefix="custom" TagName="Pager" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <title>تایید عضویت </title>
    <link href="../Themes/Admintheme/Module/forminfo.css" rel="stylesheet" type="text/css" />
    <script src="../Themes/Admintheme/Js/Grid.js" type="text/javascript"></script>
    <script type="text/javascript">
             

        function SelectAllCheckboxes(chk) {
            $('#<%=grdInfo.ClientID %>').find("input:checkbox[Id*=chbDelete]").each(function () {

                if (this != chk) {
                    this.checked = chk.checked;
                }
            });
        }

        function DeleteAll(chk) {
            var isSelected = 0;
            $('#<%=grdInfo.ClientID %>').find("input:checkbox[Id*=chbDelete]").each(function () {
                if (this.checked == true) {
                    isSelected = 1;
                }
            });
            if (isSelected == 0) {
                alert('هیچ سطری انتخاب نشده است ');
                return false;
            }
            else {
                if (confirm('آیا برای تایید مطمئن هستید؟') == true)
                    return true;
                else
                    return false;

            }
        }
        function OpenOrder(Id, Type, IdForm) {
           
            $("#Add").empty();
            $("#Add").append('<iframe id="I1"   onload = "setIframeHeight( this.id )"  style="border: 1px dotted #000000; background-color: White;width:750px;min-height:300px; name="I1" src=FormBuilderInfoDetail.aspx?Id=' + Id + '&Type=' + Type + '&IdParent=' + IdForm + ' ></iframe>');
            $("#Add").dialog('open');
        }

    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
     <div id="Add" style="overflow: none; display: none">
    </div>
    <asp:Panel ID="Panel3" GroupingText="اطلاعات بانک " Style="direction: rtl; font-family: Tahoma"
        runat="server">
        <asp:Panel ID="Panel2" GroupingText=" " Style="direction: rtl" runat="server">
            <asp:UpdatePanel ID="UpdatePanel" runat="server" UpdateMode="Conditional">
               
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
                    <asp:GridView ID="grdInfo" runat="server" PagerStyle-CssClass="FooterGrid" AllowPaging="true" CssClass="table-data"
                        PagerSettings-Visible="false" Width="100%" HeaderStyle-CssClass="HeadGrid" AutoGenerateColumns="False"
                        DataKeyNames="FBI_Idfk" OnPageIndexChanging="grdInfo_PageIndexChanging" OnRowCommand="grdInfo_RowCommand">
                        <Columns>
                            
                            <asp:BoundField DataField="RowNumber" HeaderText="ردیف" SortExpression="RowNumber" />
                            <asp:BoundField DataField="Name" HeaderText="نام" />
                            <asp:BoundField DataField="Mobile" HeaderText="موبایل" />
                            <asp:BoundField DataField="NationCode" HeaderText="کد ملی" />
                             <asp:BoundField DataField="Address" HeaderText="آدرس" />
                                                         
                            <asp:TemplateField>
                                <ItemTemplate>
                                      <asp:ImageButton ID="btnshow" CommandName="ShowInfo" runat="server" ImageUrl="~/Themes/Admintheme/Image/Grid/edit.png" 
                                        Width="15px" Height="15px" ToolTip="مشاهده اطلاعات فرم" AlternateText="مشاهده اطلاعات فرم" CommandArgument='<%# Eval("FormId").ToString()+"~"+Eval("FormBuilderInfoId").ToString()+"~"+Eval("FormType").ToString()%>' data-toggle="tooltip" data-original-title="Default tooltip" />
                                    <asp:ImageButton ID="imgBtnDelete" 
                                        CommandName="EditRow" ImageUrl="~/Themes/Admintheme/Image/Grid/editfile.png"
                                        ToolTip="تائید" AlternateText="تائید" data-toggle="tooltip" data-original-title="Default tooltip"
                                        CommandArgument='<%# Eval("FBI_Idfk")%>' Width="15px" runat="server" />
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
</asp:Content>
