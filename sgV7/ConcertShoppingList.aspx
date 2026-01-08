<%@ Page Title="" Language="C#" AutoEventWireup="true" CodeFile="ConcertShoppingList.aspx.cs" Inherits="ConcertShoppingList" %>

<%@ Register Src="~/Admin/Pager.ascx" TagPrefix="custom" TagName="Pager" %>
<%@ Register Assembly="Heidarpour.WebControlUI" Namespace="Heidarpour.WebControlUI" TagPrefix="rhp" %>

<%@ Register Assembly="DevExpress.Web.ASPxTreeList.v15.2, Version=15.2.4.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web.ASPxTreeList" TagPrefix="dx" %>
<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.4.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dx" %>
<%@ Register Assembly="DevExpress.Web.ASPxTreeList.v15.2" Namespace="DevExpress.Web.ASPxTreeList" TagPrefix="dx" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <link href='<%= ResolveUrl("~/Themes/Public/Paging/ShoppingList.css")%>' rel="stylesheet" />
    <link href='<%= ResolveUrl("~/Themes/Admin/Module/jquery-ui-1.9.1.custom.css")%>' rel="stylesheet" />
    <script src='<%=ResolveUrl("~/Themes/Admin/Js/jquery.js")%>' type="text/javascript"></script>
    <script src='<%=ResolveUrl("~/Themes/Admin/Module/jquery-ui-1.8.24.custom.min.js")%>' type="text/javascript"></script>
    <script src='<%=ResolveUrl("~/Themes/Admin/Js/Grid.js")%>' type="text/javascript"></script>
    <script type="text/javascript">
        function OpenFactor(Idb) {
            var Id = $("#" + Idb.toString().replace("btbOrderLine", "hdOrderLine")).val();
            $("#Add").empty();

            $("#Add").append('<iframe id="I1"   onload = "setIframeHeight( this.id )"  style="border: 1px dotted #000000; background-color: White;width:100%;min-height:300px;padding: 10px; name="I1" src=Factor.aspx?Id=' + Id + '></iframe>');
            $("#Add").dialog('open');
        }
        $(document).ready(function () {
            $("#Add").dialog({
                autoOpen: false
                ,
                modal: true
            });
        });
        function pageLoad(sender, args) {
            if (args.get_isPartialLoad()) {
                $("#Add").dialog({
                    autoOpen: false,

                    modal: true
                });
            }
        }
    </script>
    <script type="text/javascript">


        function SuccessSubmit() {
            window.top.window.RefreshPage();
        }

        function fail(Msg) {
            alert(Msg);
        }
    </script>
    <style>
        .ui-dialog {
            width: 70% !important;
            right: 15%;
        }

        @media(max-width:768px) {
            .ui-dialog {
                width: 100% !important;
                right: 0% !important;
            }
        }
    </style>
    <style>
        .undersearch td {
            padding: 0 !important;
            color: #333;
            border: 0;
        }


        .dxeEditArea.dxeEditAreaSys, .dxic, .dxeButtonEdit.combodevex, .undersearch, .dxic {
            outline: 0 none;
            border-radius: 4px;
            -o-border-radius: 4px;
            -ms-border-radius: 4px;
            -webkit-border-radius: 4px;
            -moz-border-radius: 4px;
            border: solid 0 !important;
        }

        .dx {
            float: right;
            width: 30px;
        }

        .dxeButtonEditButton, .dxeSpinIncButton, .dxeSpinDecButton, .dxeSpinLargeIncButton, .dxeSpinLargeDecButton {
            border-radius: 4px;
            -o-border-radius: 4px;
            -ms-border-radius: 4px;
            -webkit-border-radius: 4px;
            -moz-border-radius: 4px;
        }



        .dxeButtonLeft.dxeButtonEditButton.dxeButtonEditButtonHover, .dxeButtonLeft.dxeButtonEditButton.dxeButtonEditButtonHover, .dxeButtonEditButton {
            border: none !important;
        }

        .dxeListBoxItem {
            color: black !important;
        }

        .Search td {
            padding: 0 5px 0 0 !important;
        }

        th {
            text-align: center !important;
        }
        .btnback {
  float: left;
  width: auto;
  min-width: 100px;
  margin-left: 10px;
  margin-bottom: 6px;
  margin-top: 6px;
}
    </style>
</asp:Content>

<asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceHolder2" runat="Server">
    <div id="Add" style="overflow: none; display: none">
    </div>
    
    <div class="ShoppingList-pg container fullPage">
       
        <div class="col-md-12 col-sm-12 col-xs-12 noPad shopping-list">
             <div class="col-md-12 col-sm-12 col-xs-12 btnback">
        <asp:Button ID="btnback" CssClass="btn btn-primary" runat="server" Text="داشبورد" OnClick="btnback_Click" />
    </div>
            <asp:Panel ID="Panel1" runat="server">
                <asp:Panel ID="pnlSearch" runat="server" GroupingText="جستجوی فاکتور" Style="background-color: #eee; border: 1px solid #c9d1d3; border-radius: 5px; padding: 7px;">
                    <div class="search col-md-12 col-sm-12 col-xs-12 noPad">
                        <div class="col-md-4 col-sm-4 col-xs-4 noPad searchinput">
                            <span>کد پیگیری:</span>
                            <asp:TextBox ID="txtTrackingCode" Style="width: 200px" runat="server" CssClass="searchinnput"></asp:TextBox>
                        </div>

                        <div class=" col-md-4 col-sm-4 col-xs-4 searchinput">
                            <span style="display: inline-block">تاریخ خرید از:</span>
                            <rhp:DatePicker ID="StartDate" runat="server" DatePersian="" LabelText=""
                                lang="fa-IR" MaxLength="10" placeholder="آیکون را کلیک نمایید" ShowOthers="False"
                                ShowWeekNumbers="False" ToolTip="برای انتخاب روی آیکون کلیک نمایید"></rhp:DatePicker>
                        </div>

                        <div class=" col-md-4 col-sm-4 col-xs-4 searchinput">
                            <span style="display: inline-block">تاریخ خرید تا:</span>
                            <rhp:DatePicker ID="EndDate" runat="server" DatePersian="" LabelText=""
                                lang="fa-IR" MaxLength="10" placeholder="آیکون را کلیک نمایید" ShowOthers="False"
                                ShowWeekNumbers="False" ToolTip="برای انتخاب روی آیکون کلیک نمایید"></rhp:DatePicker>
                        </div>
                        <div class="col-md-12 col-sm-12 col-xs-12">
                            <asp:RadioButtonList ID="rbSelectType" Visible="false" name="rbSelectType" CssClass="myrbl" clientmode="static" runat="server" RepeatColumns="1">
                                <asp:ListItem Value="0" Selected="True">مشاهده فاکتورهای صادر شده برای برنامه ها</asp:ListItem>
                                <asp:ListItem Value="1">مشاهده فاکتورهای صادر شده برای سالن های ورزشی</asp:ListItem>
                            </asp:RadioButtonList>
                        </div>

                        <div class="col-md-12 col-sm-12 col-xs-12 serachbtn">
                            <asp:Button ID="btnSubmit" CssClass="btn btn-success" runat="server" Text="جست و جو" OnClick="btnSubmit_Click" />
                        </div>
                    </div>
                </asp:Panel>

                <div class="scroll-wrapper col-md-12 col-sm-12 col-xs-12 noPad">
                    <div id="divConcert" runat="server">
                        <asp:GridView ID="grdBuyTicket" CssClass="GridStyle table table-bordered" runat="server" AllowPaging="True"
                            PagerSettings-Visible="false" Width="100%" AutoGenerateColumns="False" OnRowDataBound="grdBuyTicket_RowDataBound"
                            DataKeyNames="OrderPaymentId" CellPadding="4" GridLines="None" OnPageIndexChanging="grdBuyTicket_PageIndexChanging" OnRowCommand="grdBuyTicket_RowCommand" HorizontalAlign="Center">

                            <Columns>
                                <asp:BoundField DataField="FactorId" HeaderText="کد پیگیری" />
                                <asp:BoundField HeaderText="عنوان برنامه" DataField="EventName" />
                                <asp:BoundField HeaderText="سانس" DataField="EventDayName" />
                                <asp:BoundField HeaderText="جایگاه" DataField="BlockName" />
                                <asp:BoundField HeaderText="تعداد بلیت" DataField="CountTicket" />
                                <asp:TemplateField HeaderText="صندلی های خریداری شده" HeaderStyle-HorizontalAlign="Center">
                                    <ItemTemplate>
                                        <asp:Label ID="lblListKharid" runat="server" Text='<%# Eval("TicketList").ToString() %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="تاریخ خرید" HeaderStyle-HorizontalAlign="Center">
                                    <ItemTemplate>
                                        <asp:Label ID="lblDate" runat="server" Text='<%# GetDate(DateTime.Parse(Eval("DateBuy").ToString()),Eval("ShamsiDateBuy").ToString()) %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:BoundField DataField="time" HeaderText="زمان خرید" />
                                <asp:TemplateField HeaderText="وضعیت" HeaderStyle-HorizontalAlign="Center">
                                    <ItemTemplate>
                                        <asp:HiddenField runat="server" ID="hfIsBuy" Value='<%#Eval("IsBuy").ToString() %>'></asp:HiddenField>
                                        <asp:HiddenField runat="server" ID="hfPaymentId" Value='<%#Eval("OrderPaymentId").ToString() %>'></asp:HiddenField>
                                        <asp:HiddenField runat="server" ID="hfFishNumber" Value='<%#Eval("FishNumber").ToString() %>'></asp:HiddenField>
                                        <asp:HiddenField runat="server" ID="hfPaymentByFishDate" Value='<%#Eval("PaymentByFishDate").ToString() %>'></asp:HiddenField>
                                        <asp:HiddenField runat="server" ID="hfPaymentType" Value='<%#Eval("PaymentType").ToString() %>'></asp:HiddenField>
                                        <asp:HiddenField runat="server" ID="hfPrice" Value='<%#Eval("Price").ToString()+" "+Eval("PriceType").ToString() %>'></asp:HiddenField>
                                        <asp:Label ID="Label1" class="btn" runat="server" Text='<%#bool.Parse(Eval("IsBuy").ToString())?"خریداری شده":"رزرو شده" %>' Style='<%#bool.Parse(Eval("IsBuy").ToString())?"": "background-color:yellow;" %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="ثبت فیش بانکی" HeaderStyle-HorizontalAlign="Center">
                                    <ItemTemplate>
                                        <asp:Label ID="lblFish" runat="server"></asp:Label>
                                        <asp:LinkButton ID="btnInsertFish" CommandName="InsertFish" CommandArgument='<%# Eval("OrderPaymentId").ToString() %>' CssClass="btn btn-success" runat="server">ثبت فیش</asp:LinkButton>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="دانلود بلیت" HeaderStyle-HorizontalAlign="Center">
                                    <ItemTemplate>
                                        <asp:HiddenField ID="hfFactorId" Value='<%#Eval("FactorId").ToString() %>' runat="server" />
                                        <asp:HiddenField ID="hfTrackingcode" Value='<%#Eval("TrackingCode").ToString() %>' runat="server" />
                                        <asp:Label class="btn" ID="Label2" runat="server" Visible='<%#bool.Parse(Eval("IsBuy").ToString())?false:true %>' Text='<%#bool.Parse(Eval("IsBuy").ToString())?"":"در انتظار تایید" %>' Style='<%#bool.Parse(Eval("IsBuy").ToString())?"": "background-color:#ff6000;" %>'></asp:Label>
                                        <asp:Repeater ID="RpPrint" runat="server">
                                            <ItemTemplate>
                                                <asp:HyperLink ID="btndown" CssClass="btn btn-primary" NavigateUrl='<%# "~/"+Eval("Value1").ToString()+"?i="+Eval("TicketId").ToString()+ "&g=" +Eval("TrackingCode").ToString() %>' runat="server"><%# Eval("Name").ToString() %></asp:HyperLink>
                                            </ItemTemplate>

                                        </asp:Repeater>
                                    </ItemTemplate>
                                </asp:TemplateField>

                            </Columns>
                            <EmptyDataTemplate>
                                تاکنون هیچ اطلاعاتی ثبت نشده است
                            </EmptyDataTemplate>
                            <FooterStyle />
                            <HeaderStyle CssClass="HeadGrid" HorizontalAlign="Center" />
                            <PagerSettings Position="TopAndBottom" />

                            <PagerStyle CssClass="FooterGrid"></PagerStyle>
                            <RowStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                            <SelectedRowStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                            <SortedAscendingCellStyle />
                            <SortedAscendingHeaderStyle />
                            <SortedDescendingCellStyle />
                            <SortedDescendingHeaderStyle />
                        </asp:GridView>

                        <div class="footer-data">
                            <asp:PlaceHolder ID="Pg" runat="server">
                                <custom:Pager ID="custPager" runat="server" OnPageChanged="custPager_PageChanged" />
                            </asp:PlaceHolder>
                        </div>
                    </div>
                    <div id="divHall" runat="server">
                        <asp:GridView ID="grdHallBuyTicket" CssClass="GridStyle table table-bordered" runat="server" AllowPaging="True"
                            PagerSettings-Visible="false" Width="100%" AutoGenerateColumns="False" OnRowDataBound="grdHallBuyTicket_RowDataBound"
                            DataKeyNames="OrderPaymentId" CellPadding="4" GridLines="None" OnPageIndexChanging="grdHallBuyTicket_PageIndexChanging" OnRowCommand="grdHallBuyTicket_RowCommand" HorizontalAlign="Center">
                            <AlternatingRowStyle />
                            <Columns>
                                <asp:BoundField DataField="FactorId" HeaderText="کد پیگیری" />
                                <asp:BoundField HeaderText="عنوان سالن" DataField="Name" />
                                <asp:TemplateField HeaderText="بازه زمانی" HeaderStyle-HorizontalAlign="Center">
                                    <ItemTemplate>
                                        <asp:Label ID="lblHallSportInfo" runat="server" Text='<%#" از "+ GetDate(DateTime.Parse(Eval("StartDate").ToString()),Eval("StartDateShamsi").ToString())+" تا "+ GetDate(DateTime.Parse(Eval("EndDate").ToString()),Eval("EndDateeShamsi").ToString()) %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="سانس" HeaderStyle-HorizontalAlign="Center">
                                    <ItemTemplate>
                                        <asp:Label ID="lblSans" runat="server" Text='<%# Eval("SansName").ToString() %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:BoundField HeaderText="تعداد بلیت" DataField="CountTicket" />
                                <asp:TemplateField HeaderText="سانس های رزرو شده" HeaderStyle-HorizontalAlign="Center">
                                    <ItemTemplate>
                                        <asp:Label ID="Label3" runat="server" Text='<%# Eval("TicketList").ToString() %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="تاریخ رزرو" HeaderStyle-HorizontalAlign="Center">
                                    <ItemTemplate>
                                        <asp:Label ID="Label4" runat="server" Text='<%# GetDate(DateTime.Parse(Eval("DateBuy").ToString()),Eval("ShamsiDateBuy").ToString()) %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:BoundField DataField="time" HeaderText="زمان رزرو" />
                                <asp:TemplateField HeaderText="وضعیت" HeaderStyle-HorizontalAlign="Center">
                                    <ItemTemplate>
                                        <asp:HiddenField runat="server" ID="hfIsBuyHall" Value='<%#Eval("IsBuy").ToString() %>'></asp:HiddenField>
                                        <asp:HiddenField runat="server" ID="hfPaymentIdHall" Value='<%#Eval("OrderPaymentId").ToString() %>'></asp:HiddenField>
                                        <asp:HiddenField runat="server" ID="hfFishNumberHall" Value='<%#Eval("FishNumber").ToString() %>'></asp:HiddenField>
                                        <asp:HiddenField runat="server" ID="hfPaymentByFishDateHall" Value='<%#Eval("PaymentByFishDate").ToString() %>'></asp:HiddenField>
                                        <asp:HiddenField runat="server" ID="hfPaymentTypeHall" Value='<%#Eval("PaymentType").ToString() %>'></asp:HiddenField>
                                        <asp:HiddenField runat="server" ID="hfPriceHall" Value='<%#Eval("Price").ToString()+" "+Eval("PriceType").ToString() %>'></asp:HiddenField>
                                        <asp:Label ID="Label5" class="btn" runat="server" Text='<%#bool.Parse(Eval("IsBuy").ToString())?"رزرو شده":"درحال رزرو" %>' Style='<%#bool.Parse(Eval("IsBuy").ToString())?"": "background-color:yellow;" %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="ثبت فیش بانکی" HeaderStyle-HorizontalAlign="Center">
                                    <ItemTemplate>
                                        <asp:Label ID="lblFishHall" runat="server"></asp:Label>
                                        <asp:LinkButton ID="btnInsertFishHall" CommandName="InsertFish" CommandArgument='<%# Eval("OrderPaymentId").ToString() %>' CssClass="btn btn-success" runat="server">ثبت فیش</asp:LinkButton>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="دانلود بلیت" HeaderStyle-HorizontalAlign="Center">
                                    <ItemTemplate>
                                        <asp:HiddenField ID="hfFactorIdHall" Value='<%#Eval("FactorId").ToString() %>' runat="server" />
                                        <asp:HiddenField ID="hfTrackingcodeHall" Value='<%#Eval("TrackingCode").ToString() %>' runat="server" />
                                        <asp:Label class="btn" ID="Label7" runat="server" Visible='<%#bool.Parse(Eval("IsBuy").ToString())?false:true %>' Text='<%#bool.Parse(Eval("IsBuy").ToString())?"":"در انتظار تایید" %>' Style='<%#bool.Parse(Eval("IsBuy").ToString())?"": "background-color:#ff6000;" %>'></asp:Label>
                                        <asp:Repeater ID="RpPrintHall" runat="server">
                                            <ItemTemplate>
                                                <asp:HyperLink ID="HyperLink1" CssClass="btn btn-primary" NavigateUrl='<%# "~/"+Eval("Value1").ToString()+"?i="+Eval("TicketId").ToString()+ "&g=" +Eval("TrackingCode").ToString() %>' runat="server"><%# Eval("Name").ToString() %></asp:HyperLink>
                                            </ItemTemplate>

                                        </asp:Repeater>
                                    </ItemTemplate>
                                </asp:TemplateField>

                            </Columns>
                            <EmptyDataTemplate>
                                تاکنون هیچ اطلاعاتی ثبت نشده است
                            </EmptyDataTemplate>
                            <FooterStyle />
                            <HeaderStyle CssClass="HeadGrid" HorizontalAlign="Center" />
                            <PagerSettings Position="TopAndBottom" />

                            <PagerStyle CssClass="FooterGrid"></PagerStyle>
                            <RowStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                            <SelectedRowStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                            <SortedAscendingCellStyle />
                            <SortedAscendingHeaderStyle />
                            <SortedDescendingCellStyle />
                            <SortedDescendingHeaderStyle />
                        </asp:GridView>

                        <div class="footer-data">
                            <asp:PlaceHolder ID="PgHall" runat="server">
                                <custom:Pager ID="custPagerHall" runat="server" OnPageChanged="custPager_PageChanged" />
                            </asp:PlaceHolder>
                        </div>
                    </div>
                </div>
            </asp:Panel>
        </div>
        <asp:PlaceHolder runat="server" ID="plcFish" Visible="false">
            <asp:HiddenField ID="hfOrderPaymentId" runat="server"></asp:HiddenField>
            <div class="col-md-12 col-sm-12 col-xs-12 noPad shopping-list">

                <b class="col-md-12 col-sm-12 col-xs-12 noPad alert alert-info text-center" style="padding: 10px;">مبلغ
                :
                    <asp:Label ID="lblPrice" runat="server"></asp:Label>

                </b>
                <div class="col-md-12 col-sm-12 col-xs-12 noPad" style="padding: 10px;">
                    تاریخ واریز :
                  <rhp:DatePicker ID="dtPayment" runat="server" DatePersian="" LabelText=""
                      lang="fa-IR" MaxLength="10" placeholder="آیکون را کلیک نمایید" ShowOthers="False"
                      ShowWeekNumbers="False" ToolTip="برای انتخاب روی آیکون کلیک نمایید"></rhp:DatePicker>
                </div>
                <div class="col-md-4 col-sm-6 col-xs-12 noPad">
                    اطلاعات فیش :
                    <asp:TextBox ID="txtFishNumber" TextMode="MultiLine" class="form-control" runat="server" Rows="5"></asp:TextBox>
                </div>
                <div class="col-md-12 col-sm-12 col-xs-12 noPad" style="padding: 10px;">
                    آپلود تصویر فیش پرداختی  :
                    <asp:FileUpload ID="fileUploadImage" runat="server"></asp:FileUpload>
                </div>
                <div class="col-md-12 col-sm-12 col-xs-12 noPad text-center">
                    <asp:LinkButton ID="btnInsert" CssClass="btn btn-success" OnClick="btnInsert_Click" runat="server">ثبت اطلاعات فیش پرداختی</asp:LinkButton>
                </div>
            </div>
        </asp:PlaceHolder>
    </div>
</asp:Content>


