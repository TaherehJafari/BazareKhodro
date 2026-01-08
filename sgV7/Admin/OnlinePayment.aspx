<%@ Page Language="C#" AutoEventWireup="true" CodeFile="OnlinePayment.aspx.cs" Inherits="Admin_OnlinePayment" %>
<%@ Register Src="~/Admin/Pager.ascx" TagPrefix="custom" TagName="Pager" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
<link href="../Themes/Admintheme/Styles/Grid.css" rel="stylesheet" />
       <script src="../Themes/Admintheme/Js/Grid.js" type="text/javascript"></script>
    <title></title>
       <script type="text/javascript" >

           function OpenOrder(Id) {

               $("#Add").empty();

               $("#Add").append('<iframe id="I1"   onload = "setIframeHeight( this.id )"  style="border: 1px dotted #000000; background-color: White;width:750px;min-height:300px; name="I1" src=PaymentOnlineInfo.aspx?Id=' + Id + '></iframe>');
               $("#Add").dialog('open');
           }

           function SuccessSubmit() {
               window.top.window.RefreshPage();
           }

           function fail(Msg) {

               success(Msg);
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
            $('#<%=grdOnlinePayment.ClientID %>').find("input:checkbox[Id*=chbDelete]").each(function () {

                if (this != chk) {
                    this.checked = chk.checked;
                }
            });
        }

        function DeleteAll(chk) {
            var isSelected = 0;
            $('#<%=grdOnlinePayment.ClientID %>').find("input:checkbox[Id*=chbDelete]").each(function () {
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

    </script>
  
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
           <div id="Add" style="overflow: none; display: none">
    </div>


     <asp:Panel ID="Panel3" GroupingText="ایجاد لینک" Style="direction: rtl;" CssClass="innerserchdiv"
            runat="server">
     
            <table class="Search">
                
                <tr>

                    <td>مبلغ 
                    </td>
                    <td>
                        <asp:TextBox ID="txtPrice" Style="width: 200px" runat="server"></asp:TextBox>
                    </td>
                            <td>توضیحات
                    </td>
                    <td>
                        <asp:TextBox ID="txtDescription"  Style="width: 500px" runat="server"></asp:TextBox>
                    </td>
                </tr>
                        <tr>
          

                    <td colspan="4">  
                        
                            <asp:HyperLink ID="hfLink" style="color:white" Target="_blank" runat="server"></asp:HyperLink>
                        <asp:Button ID="btnCreate" CssClass="Submit" runat="server" OnClick="btnCreate_Click" Text="ایجاد لینک"  />
                    </td>
                </tr>
                </table>
         </asp:Panel>


 <asp:Panel ID="pnlSearch" GroupingText="جست و جو" Style="direction: rtl;display:none" CssClass="innerserchdiv"
            runat="server">
            <table class="Search">

                <tr>

                    <td>وضعیت پرداخت
                    </td>
                    <td colspan="5" dir="rtl" align="right" class="selectt">

                        <asp:DropDownList ID="drpStatus" runat="server"></asp:DropDownList>
                    </td>
                </tr>



                <tr>

                    <td>نام 
                    </td>
                    <td>
                        <asp:TextBox ID="txtUserName" Style="width: 200px" runat="server"></asp:TextBox>
                    </td>
                            <td>کد پیگیری
                    </td>
                    <td>
                        <asp:TextBox ID="txtTrackingCode" Style="width: 200px" runat="server"></asp:TextBox>
                    </td>
                </tr>

                <tr>

                    <td>از تاریخ
                    </td>
                    <td>
                        <asp:TextBox ID="txtStartSendDate" Lang="fa" Style="width: 200px" runat="server"></asp:TextBox>
                    </td>
                             <td> تا تاریخ
                    </td>
                    <td>
                        <asp:TextBox ID="txtEndDate" Lang="fa" Style="width: 200px" runat="server"></asp:TextBox>
                    </td>

                </tr>
           


                <tr>
                    <td colspan="6">
                        <asp:Button ID="btnSubmit" CssClass="Submit" runat="server" Text="جست و جو" OnClick="btnSubmit_Click" />
                    </td>
                </tr>
            </table>
        </asp:Panel>
    <asp:Panel ID="Panel1" GroupingText="" Style="direction: rtl" runat="server">
            <div class="DivFieldSection">
               <%-- <asp:ImageButton ID="btnAdd" OnClientClick="OpenProduct('','');" ImageUrl="~/Themes/Admin/Image/add.png"
                    runat="server" />--%>
                <input id="btnSearch" type="button" onclick="ShowPanelSearch();" class="Add" value=" " 
                     title="جستجو" data-toggle="tooltip" data-original-title="Default tooltip"
                    />
                <asp:ImageButton ID="btnRefresh" CausesValidation="false" OnClick="btnRefresh_Click"
                    ImageUrl="~/Themes/Admintheme/Image/Refresh.png" runat="server"
                     ToolTip="به روز رسانی" AlternateText="به روز رسانی" data-toggle="tooltip" data-original-title="Default tooltip"
                     />
            </div>
        </asp:Panel>
        <%--    <asp:UpdatePanel ID="UpdatePanel" runat="server" UpdateMode="Conditional" >

        <contenttemplate>--%>

      <asp:Panel ID="Panel2" GroupingText=" " Style="direction: rtl" runat="server" CssClass="table-data">
            <asp:UpdatePanel ID="UpdatePanel" runat="server" UpdateMode="Conditional">
                <Triggers>
                    <asp:AsyncPostBackTrigger ControlID="btnRefresh" EventName="Click" />
                   <%-- <asp:AsyncPostBackTrigger ControlID="btnAdd" EventName="Click" />--%>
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
  
   
 <asp:GridView ID="grdOnlinePayment" runat="server" PagerStyle-CssClass="FooterGrid" AllowPaging="true"
                        PagerSettings-Visible="false" Width="100%" HeaderStyle-CssClass="HeadGrid" AutoGenerateColumns="False"
                        DataKeyNames="Id"   OnPageIndexChanging="grdOnlinePayment_PageIndexChanging" OnRowCommand="grdProduct_RowCommand">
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
                                                    ToolTip="حذف" data-toggle="tooltip" data-original-title="Default tooltip"  Visible='<%#(bool)Check(1) %>'
                                                    OnClientClick="javascript:return DeleteAll(this)" runat="server" />
                                            </td>
                                        </tr>
                                    </table>
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <asp:CheckBox ID="chbDelete" runat="server" />
                                </ItemTemplate>
                            </asp:TemplateField>
              
                            <asp:BoundField DataField="RowNumber" HeaderText="ردیف" SortExpression="RowNumber" />
                             <asp:BoundField DataField="Date" HeaderText="تاریخ ثبت" />

                            <asp:BoundField DataField="AllName" HeaderText="نام ونام خانوادگی" />
                            <asp:BoundField DataField="NationalCode" HeaderText="کد ملی" />
                            <asp:BoundField DataField="Mobile" HeaderText="موبایل" />


                            <asp:BoundField DataField="PaymentStatus" HeaderText="وضعیت پرداخت" />
           <asp:BoundField DataField="Price" HeaderText="قیمت" />
             
                           <asp:BoundField DataField="WhyDescription" HeaderText="پرداخت بابت" />
                             <asp:BoundField DataField="TrackingCode" HeaderText="کد پیگری" />
                                         <asp:TemplateField HeaderText="حذف">
                                <ItemTemplate>
                                                     <asp:ImageButton ID="imgBtnDelete" OnClientClick="javascript:return selectedRowInGridView(this)"
                                        CommandName="DeleteRow" ImageUrl="~/Themes/Admintheme/Image/Grid/delete.png" Visible='<%#(bool)Check(1) %>'
                                        data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="حذف" ToolTip="حذف"
                                        CommandArgument='<%# Eval("Id")%>' Width="15px" runat="server" />
                                              </ItemTemplate>

                            </asp:TemplateField>
                                   <asp:TemplateField HeaderText="مشخصات خرید">
                                <ItemTemplate>
                                    <asp:ImageButton ID="btbOrderLine" CommandName="Order" Visible='<%#(bool)Check(50) %>' CommandArgument='<%# Eval("Id")%>' runat="server" ImageUrl="~/Themes/Admintheme/Image/Grid/basket.png"
                                        Width="17px" Height="15px"
                                        data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="سفارشات" ToolTip="سفارشات" />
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

                       <table style="background-color: #aec5d1;float: left;font-size: large;width: 30%;">

                <tr>

                    <td>مبلغ کل
                    </td>
                    <td colspan="5" dir="rtl" align="right" class="selectt">

                        <asp:Label ID="lblSumPrice" runat="server" Text=""></asp:Label>
                        <asp:Label ID="lblTypePrice" runat="server" Text="Label"></asp:Label>
                    </td>
                </tr>
                       </table>
                    <custom:Pager ID="custPager" runat="server" OnPageChanged="custPager_PageChanged" />

             

                    </asp:PlaceHolder>
                         </div>


                </ContentTemplate>
            </asp:UpdatePanel>
        </asp:Panel>
    
            <asp:HiddenField ID="hfId" runat="server" />
            
<%--  </contenttemplate>
  </asp:UpdatePanel>--%>
        <script src="../Themes/Public/Paging/datepicker/Js/jquery.ui.core.js"></script>
    <script src="../Themes/Public/Paging/datepicker/Js/jquery.ui.datepicker-cc.js"></script>
    <script src="../Themes/Public/Paging/datepicker/Js/calendar.js"></script>
    <script src="../Themes/Public/Paging/datepicker/Js/jquery.ui.datepicker-cc-fa.js"></script>

    <script type="text/javascript">

        $.datepicker.setDefaults($.datepicker.regional['fa']);
        $(function () {
            // حالت پیشفرض
            $('#<%=txtStartSendDate.ClientID %>').datepicker({
                dateFormat: 'yy/mm/dd',
            });
        });



        $.datepicker.setDefaults($.datepicker.regional['fa']);
        $(function () {
            // حالت پیشفرض
            $('#<%=txtEndDate.ClientID %>').datepicker({
                dateFormat: 'yy/mm/dd',
            });
        });
        </script>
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
  <%--  id="Button2" type="button" onclick="window.top.window.Test();"    value="button" />--%>
</asp:Content>
