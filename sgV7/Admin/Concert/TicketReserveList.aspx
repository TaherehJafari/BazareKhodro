<%@ Page Title="" Language="C#" AutoEventWireup="true" Async="true" CodeFile="TicketReserveList.aspx.cs" Inherits="Admin_Concert_TicketReserveList" %>

<%@ Register Assembly="Heidarpour.WebControlUI" Namespace="Heidarpour.WebControlUI" TagPrefix="rhp" %>
<%@ Register Src="~/Admin/Pager.ascx" TagPrefix="custom" TagName="Pager" %>
<asp:content id="Content1" contentplaceholderid="head" runat="server">
    <title>بلیت های در انتظار تائید</title>

    <script src="../Themes/Admintheme/Js/Grid.js" type="text/javascript"></script>
      <style>
        .selectt > select {
            width: 200px !important;
        }
    </style>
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
        }


    </script>
    <script type='text/javascript'>
        function openModal() {
            $('[id*=myModal]').modal('show');
        }  
</script>
    
<style type="text/css">
body
{
    margin: 0;
    padding: 0;
    height: 100%;
}
.modal
{
    display: none;
   /* position: absolute;
    top: 0px;
    left: 0px;
    background-color: black;
    z-index: 100;
    opacity: 0.8;
    filter: alpha(opacity=60);
    -moz-opacity: 0.8;
    min-height: 100%;*/
}
#divImage
{
    display: none;
    z-index: 1000;
    position: fixed;
    top: 0;
    left: 0;
    background-color: White;
    height: 550px;
    width: 600px;
    padding: 3px;
    border: solid 1px black;
}
</style>

<script type="text/javascript">
        function LoadDiv(url, src) {
           
            if (src.length > 0) {
                var img = new Image();
                var bcgDiv = document.getElementById("divBackground");
                var imgDiv = document.getElementById("divImage");
                var imgFull = document.getElementById("imgFull");
                var imgLoader = document.getElementById("imgLoader");
                imgLoader.style.display = "block";
                img.onload = function () {
                    imgFull.src = img.src;
                    imgFull.style.display = "block";
                    imgLoader.style.display = "none";
                };
                img.src = url;
                var width = document.body.clientWidth;
                if (document.body.clientHeight > document.body.scrollHeight) {
                    bcgDiv.style.height = document.body.clientHeight + "px";
                }
                else {
                    bcgDiv.style.height = document.body.scrollHeight + "px";
                }
                imgDiv.style.left = (width - 650) / 2 + "px";
                imgDiv.style.top = "20px";
                bcgDiv.style.width = "100%";

                bcgDiv.style.display = "block";
                imgDiv.style.display = "block";
            }
            return false;
        }
        function HideDiv() {
            var bcgDiv = document.getElementById("divBackground");
            var imgDiv = document.getElementById("divImage");
            var imgFull = document.getElementById("imgFull");
            if (bcgDiv != null) {
                bcgDiv.style.display = "none";
                imgDiv.style.display = "none";
                imgFull.style.display = "none";
            }
        }
</script>


</asp:content>
<asp:content id="Content2" contentplaceholderid="ContentPlaceHolder1" runat="server">
    <div id="Add" style="overflow: none; display: none">
    </div>
    <asp:Panel ID="Panel3" GroupingText="مدیریت بلیت های رزرو شده " Style="direction: rtl; font-family: Tahoma"
        runat="server">
           <asp:UpdatePanel ID="UpdatePanel" runat="server" UpdateMode="Conditional" >
                   <Triggers>
                    <asp:AsyncPostBackTrigger ControlID="btnRefresh" EventName="Click" />
                    <asp:AsyncPostBackTrigger ControlID="btnSubmit" EventName="Click" />
                     
                    <%--<asp:AsyncPostBackTrigger  ControlID="btnSubmitPayment" EventName="Click" />--%>
                      <asp:PostBackTrigger ControlID="btnSubmitPayment" />

                    
                    
                </Triggers>
                <ContentTemplate>
        <asp:Panel ID="pnlSearch" GroupingText="جست و جو" Style="direction: rtl; display: none" CssClass="innerserchdiv"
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
                    <td>نام کاربر
                    </td>
                    <td>
                        <asp:TextBox ID="txtUserName" Style="width: 200px;margin-right: -33px" runat="server"></asp:TextBox>
                    </td>
                </tr>
                <tr>
                    <td>تاریخ فیش واریزی
                    </td>
                    <td>
                         <rhp:DatePicker ID="DateOrder" runat="server" DatePersian="" LabelText=""
                                    lang="fa-IR" MaxLength="10" placeholder="آیکون را کلیک نمایید" ShowOthers="False"
                                    ShowWeekNumbers="False" ToolTip="برای انتخاب روی آیکون کلیک نمایید"></rhp:DatePicker>
                    </td>
                </tr>
                <tr>
                    <td>کد پیگیری
                    </td>
                    <td>
                        <asp:TextBox ID="txtTrackingCode" Style="width: 200px;margin-right: -26px;" runat="server"></asp:TextBox>
                    </td>
                </tr>
                <tr>
                    <td colspan="6">
                        <asp:Button ID="btnSubmit" CssClass="Submit" runat="server" Text="جست و جو" OnClick="btnSubmit_Click" />
                    </td>
                </tr>
            </table>
        </asp:Panel>
        &nbsp;<asp:Panel ID="Panel1" GroupingText="" Style="direction: rtl" runat="server">
            <div class="DivFieldSection">
                <input id="btnSearch" type="button" onclick="ShowPanelSearch();" class="Add" value=" "
                    data-toggle="tooltip" data-original-title="Default tooltip" title="جستجو" />
                <asp:ImageButton ID="btnRefresh" CausesValidation="false" OnClick="btnRefresh_Click"
                    data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="به روز رسانی" ToolTip="به روز رسانی"
                    ImageUrl="~/Themes/Admintheme/Image/Refresh.png" runat="server" />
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
                    <asp:HiddenField id="hfTicketId" runat="server"></asp:HiddenField>
                      <asp:HiddenField id="hfOrderPayment" runat="server"></asp:HiddenField>
                  
                    <asp:GridView ID="grdProductOrder" runat="server" PagerStyle-CssClass="FooterGrid" AllowPaging="True"
                        PagerSettings-Visible="false" Width="100%" HeaderStyle-CssClass="HeadGrid" AutoGenerateColumns="False" OnRowDataBound="grdProductOrder_RowDataBound"
                        DataKeyNames="Id" OnPageIndexChanging="grdProductOrder_PageIndexChanging" OnRowCommand="grdProductOrder_RowCommand">
                        <Columns>
                            
                            <asp:TemplateField HeaderText="ردیف">
                                <ItemTemplate>
                                    <%# Container.DataItemIndex + 1 %>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:BoundField DataField="TrackingCode" HeaderText="کد پیگیری" />
                            <asp:BoundField DataField="Payment" HeaderText="وضعیت پرداخت" />
                            <asp:TemplateField HeaderText="قیمت کل">
                                <ItemTemplate>
                                    <%# SplitMoney(Eval("Price").ToString())+"   " +Eval("PriceType").ToString()%>
                                </ItemTemplate>
                            </asp:TemplateField>
                             <asp:TemplateField HeaderText="نام خریدار">
                                <ItemTemplate>
                                    <%# Eval("Name").ToString()+" "+Eval("LastName").ToString()%>
                                </ItemTemplate>
                            </asp:TemplateField>
                             <asp:TemplateField HeaderText="موبایل">
                                <ItemTemplate>
                                    <%# Eval("Mobile")%>
                                </ItemTemplate>
                            </asp:TemplateField>
                             <asp:TemplateField HeaderText="نام جایگاه">
                                <ItemTemplate>
                                    <%# Eval("BlockName")%>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="لیست صندلی ها">
                                <ItemTemplate>
                                    <%# Eval("ChairList")%>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="تاریخ فیش واریزی">
                                <ItemTemplate>
                              
                                    <%# Eval("PaymentType").ToString()=="4" ?Eval("SendDate").ToString().Length>0?GetConcertTime(Eval("SendDate").ToString()):" پرداخت نشده  ":GetConcertTime(Eval("CreatDate").ToString())  %>
                                </ItemTemplate>
                            </asp:TemplateField>
                             <asp:TemplateField HeaderStyle-CssClass="gridHeader" HeaderText="تاریخ ثبت" ItemStyle-CssClass="gridCell">
                                <ItemTemplate>
                                    <asp:HyperLink ID="linkSubjectend" runat="server" Style="text-decoration: none;"><%#GetConcertTime(Eval("CreatDate").ToString())%></asp:HyperLink>
                                </ItemTemplate>
                                <HeaderStyle CssClass="gridHeader" />
                                <ItemStyle CssClass="gridCell" />
                            </asp:TemplateField>
                           
                           
                            <asp:TemplateField HeaderText="فاکتور خرید">
                                <ItemTemplate>
                                      <asp:HiddenField ID="hfFactorId" Value='<%#Eval("TrackingCode").ToString() %>' runat="server" />
                                      <asp:HiddenField ID="hfOrder" Value='<%#Eval("Id").ToString() %>' runat="server" />
                                        <asp:HiddenField ID="hfTrackingCode" Value='<%#Eval("factorTrackingCode").ToString()  %>' runat="server" />
                                  <asp:Repeater ID="RpPrint" runat="server">
                                            <ItemTemplate>
                                                <asp:HyperLink ID="btndown" style="margin-bottom:5px;font-size: 11px;" CssClass="btn btn-success" NavigateUrl='<%# "~/"+Eval("Value1").ToString()+"?i="+Eval("TicketId").ToString()+ "&g=" +Eval("TrackingCode").ToString()%>' runat="server">مشاهده فاکتور</asp:HyperLink>
                                                                                                                                                  
                                            </ItemTemplate>

                                        </asp:Repeater>
                                </ItemTemplate>
                                
                             
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="تصویر فاکتور پرداختی">
                               <ItemTemplate>
                                <asp:ImageButton ID="ImageButton1"  AlternateText="تصویر فاکتور" runat="server"    ImageUrl='<%#(Eval("FishImage").ToString()!="")?"\\Upload\\Image\\" + Eval("FishImage").ToString():"/Themes/Public/img/NoImage.png"   %> '
                                    Width="100px" Height="100px" Style="cursor: pointer" OnClientClick='<%# String.Format("javascript:return LoadDiv(this.src,\"{0}\")", Eval("FishImage").ToString()) %>'         />
                            </ItemTemplate>
                                 </asp:TemplateField>
                          <asp:TemplateField HeaderText="تعیین وضعیت پرداخت">
                                <ItemTemplate>
                                     <asp:ImageButton ID="imgbtnPayment" Enable=<%# Eval("PaymentType").ToString()=="4"?Eval("SendDate").ToString().Length>0?true:false: true %>  CommandName="Order" CommandArgument=<%# Eval("Id").ToString() %> Width="15px"  runat="server" ImageUrl="~/Themes/Admintheme/Image/Grid/edit.png" />
                                </ItemTemplate>
                            </asp:TemplateField>
                           
                        </Columns>
                        <EmptyDataTemplate>
                            تاکنون هیچ اطلاعاتی ثبت نشده است
                        </EmptyDataTemplate>
                        <HeaderStyle CssClass="HeadGrid" />
                        <PagerSettings Position="TopAndBottom" />
                        <PagerStyle CssClass="FooterGrid" />
                    </asp:GridView>
            
                    <div id="divBackground" class="modal">
                    </div>
                    <div id="divImage">
                    <table style="height: 100%; width: 100%">
                        <tr>
                            <td valign="middle" align="center">
                                <img id="imgLoader" alt="" src="/Themes/Admin/Image/ajax-loader.gif" />
                                <img id="imgFull" alt="بدون نصویر" src="" style="display: none; height: 500px; width: 590px" />
                            </td>
                        </tr>
                        <tr>
                            <td align="center" valign="bottom">
                                <input id="btnClose" type="button" value="close" onclick="HideDiv()" />
                            </td>
                        </tr>
                    </table>
                    </div>

                    <div class="footer-data">
                        <asp:PlaceHolder ID="Pg" runat="server">
                            <custom:Pager ID="custPager" runat="server" OnPageChanged="custPager_PageChanged" />
                        </asp:PlaceHolder>
                    </div>
            
        </asp:Panel>


        <div id="myModal" class="modal fade" style="z-index: 999999;" role="dialog">
        <div class="modal-dialog">

            <!-- Modal content-->
            <div class="modal-content">
                <div class="modal-header">
                    <button type="button" class="close" data-dismiss="modal">&times;</button>
                    <h4 class="modal-title">تعیین وضعیت فاکتور</h4>
                </div>
                <div class="modal-body">
                    <table>
                        <tr>
                            <td style="text-align: right">
                               وضعیت پرداخت :  <asp:DropDownList ID="drpStatusPayment" runat="server"></asp:DropDownList>
                            </td>
                        </tr>
                        <tr>
                            <td style="text-align: right">
                               
                            </td>
                        </tr>
                    </table>



                </div>
                <div class="modal-footer">
                    <asp:LinkButton ID="btnSubmitPayment" CssClass="btn btn-primary"  OnClick="btnSubmitPayment_Click" runat="server" >ثبت وضعیت فاکتور</asp:LinkButton>


                </div>
            </div>

        </div>
    </div>
        </ContentTemplate>
            
            </asp:UpdatePanel>

    </asp:Panel>
    <script src="../Themes/Public/Paging/datepicker/Js/jquery.ui.core.js"></script>
    <script src="../Themes/Public/Paging/datepicker/Js/jquery.ui.datepicker-cc.js"></script>
    <script src="../Themes/Public/Paging/datepicker/Js/calendar.js"></script>
    <script src="../Themes/Public/Paging/datepicker/Js/jquery.ui.datepicker-cc-fa.js"></script>

    <script type="text/javascript">
       <%-- $.datepicker.setDefaults($.datepicker.regional['fa']);
        $(function () {
            // حالت پیشفرض
            $('#<%=txtSendDate.ClientID %>').datepicker({
                dateFormat: 'yy/mm/dd',
            });
        });--%>
        $(document).ready(function () {
            $("#Add").dialog({
                autoOpen: false
                , width: 800,
                close: function (event, ui) {
                    RefreshPage();

                },
                modal: true
            });
        });
        function pageLoad(sender, args) {
            if (args.get_isPartialLoad()) {
                $("#Add").dialog({
                    autoOpen: false,
                    close: function (event, ui) {
                        RefreshPage();
                    },
                    width: 800,
                    modal: true
                });
            }
        }
    </script>
</asp:content>
