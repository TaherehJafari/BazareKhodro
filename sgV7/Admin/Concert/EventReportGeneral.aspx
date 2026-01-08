<%@ Page Title="" Language="C#" Culture="en-Us" AutoEventWireup="true" CodeFile="EventReportGeneral.aspx.cs" Inherits="Admin_Concert_EventReportGeneral" %>

<%@ Register Assembly="DevExpress.Web.ASPxTreeList.v15.2, Version=15.2.4.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web.ASPxTreeList" TagPrefix="dx" %>
<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.4.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dx" %>
<%@ Register Assembly="DevExpress.Web.ASPxTreeList.v15.2" Namespace="DevExpress.Web.ASPxTreeList" TagPrefix="dx" %>

<asp:content id="Content1" contentplaceholderid="head" runat="Server">

    <link href="/Themes/Public/bootstrap/css/bootstrap.rtl.min.css" rel="stylesheet" />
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



        /*.bg-odd:nth-last-of-type(2n) {
            background: #e6e6e6;
            border-bottom: 1px solid #ccc;
                padding-bottom: 15px;
        }*/
    </style>

</asp:content>
<asp:content id="Content2" contentplaceholderid="ContentPlaceHolder1" runat="Server">
    <asp:Panel ID="Panel3" GroupingText="" Style="direction: rtl;"
        runat="server">
        <asp:UpdatePanel ID="UpdatePanel1" runat="server" UpdateMode="Always">
            <Triggers>
                <%--<asp:PostBackTrigger ControlID="drpCategory" />--%>
                <asp:PostBackTrigger ControlID="BtnPdf" />
                <asp:PostBackTrigger ControlID="btnSubmit" />
                <asp:AsyncPostBackTrigger ControlID="drpCategory" EventName="SelectedIndexChanged" />
                <asp:AsyncPostBackTrigger ControlID="drpHall" EventName="SelectedIndexChanged" />
            </Triggers>
            <ContentTemplate>
                <asp:Panel ID="Panel1" GroupingText="گزارش کلی فروش" Style="direction: rtl" runat="server">

                    <asp:Panel ID="pnlSearch" GroupingText="جست و جو" Style="direction: rtl;" CssClass="innerserchdiv"
                        runat="server">
                        <table class="Search">
                            <tr>
                                <td>عنوان برنامه :</td>
                                <td>
                                    <dx:ASPxComboBox ID="drpCategory" Style="margin-bottom: 7px;" Width="240px" RightToLeft="True" IncrementalFilteringMode="Contains" AutoPostBack="true" CssClass="combodevex" OnSelectedIndexChanged="drpCategory_SelectedIndexChanged" runat="server" ValueType="System.String"></dx:ASPxComboBox>
                                </td>
                                 <td>سالن اجرا :</td>
                                <td>
                                    <dx:ASPxComboBox ID="drpHall" Style="margin-bottom: 7px;" Width="240px" RightToLeft="True" IncrementalFilteringMode="Contains" AutoPostBack="true" CssClass="combodevex"  runat="server" ValueType="System.String"></dx:ASPxComboBox>
                                </td>

                            </tr>

                            <tr>
                                <td>
                                    <asp:Button ID="btnSubmit" CssClass="Submit" runat="server" Text="جست و جو" OnClick="btnSubmit_Click" />
                                </td>
                            </tr>
                        </table>
                    </asp:Panel>
                    &nbsp;
          
             
                </asp:Panel>
                <div class="col-xs-12 text-center center-block" style="margin: 10px 0 10px 0;">
                    <asp:Button ID="BtnPdf" Visible="false" runat="server" CssClass="btn btn-primary" ValidationGroup="TicketStatus" OnClick="BtnPdf_Click" Text="دانلود گزارش" />

                </div>
                <div id="divtoPrint">

                    <asp:Panel ID="pnlShowReport" Visible="false" GroupingText=" " Style="direction: rtl" runat="server">


                        <div class="col-xs-12" style="background: #fff; padding: 15px; font-size: 15px;">
                            <div style="text-align: center; background: #fcda31; padding: 5px; border-left: 1px solid #c5a70f;" class="col-xs-6">
                                عنوان :<asp:Label ID="lblEventTilte" runat="server" Font-Bold="True" ForeColor="Black"></asp:Label>
                            </div>
                            <div style="text-align: center; background: #fcda31; padding: 5px;" class="col-xs-6">
                                 تعداد کل سانس ها : <asp:Label ID="lblCountSans" Font-Bold="True" ForeColor="Black" runat="server" Text=""></asp:Label>
                            </div>

                            <asp:Repeater ID="Repeater1" runat="server" OnItemDataBound="Repeater1_ItemDataBound">
                                <ItemTemplate>
                                    
                                    <div style="padding-bottom: 15px; border: 2px solid #868282; margin-bottom: 10px; margin-top: 10px;" class="col-xs-12 ">
                                      <asp:Label ID="lblEventId" Visible="false" runat="server" Text='<%# Eval("EventId").ToString() %>'></asp:Label>
                                     <asp:Label ID="lblEventDayId" Visible="false" runat="server" Text='<%# Eval("EventDayId").ToString() %>'></asp:Label>
                                        <h4 style="font-weight: bold; color: #541473; text-align: right;">گزارش فروش  <%# Eval("EventDayName").ToString()+" برای "+Eval("HallName").ToString() +" از " +Eval("SiteName").ToString()%></h4>
                                        <div class="col-xs-12" style="text-align: right; border: 1px solid #33abc6; padding: 0px; background: #fff; margin-bottom: 15px">
                                            <div style="font-weight: bold; background: #8cd7e8; color: #000; text-align: center; padding: 5px;">خرید کاربران</div>
                                           
                                            <div style="padding: 10px">
                                                <div class="col-xs-12" style="text-align: right; border: 1px solid #b1b1b1; padding: 3px; margin: 10px 0; border-radius: 8px;">
                                                    <div class="col-xs-12" style="padding: 0; background: #d6d6d6;">
                                                        <div class="col-xs-2">
                                                            خرید نقدی
                                                     <i class="glyphicon glyphicon-arrow-right"></i>
                                                        </div>

                                                        <div class="col-xs-2">
                                                            تعداد بلیت :<%#Eval("SumCountBuyUser") %></div>
                                                        <div class="col-xs-3">
                                                            مبلغ بلیت:<%#String.Format("{0:N0}", Eval("TicketPriceUser"))+" "+Eval("priceType").ToString() %></div>
                                                         <div class="col-xs-3">
                                                             تخفیف:<%#String.Format("{0:N0}", Eval("DiscountUser"))+" "+Eval("priceType").ToString() %></div>
                                                         <div class="col-xs-5" style="padding-right: 152px;">
                                                             مالیات:<%#String.Format("{0:N0}", Eval("TaxUser"))+" "+Eval("priceType").ToString() %></div>
                                                         <div class="col-xs-3">
                                                             قیمت کل:<%#String.Format("{0:N0}", Eval("TotalBuyUser"))+" "+Eval("priceType").ToString() %></div>
                                                        
                                                    </div>
                                                </div>
                                                <div class="col-xs-12" style="text-align: right; border: 1px solid #2ca452; padding: 0px; background: #fff;">
                                            <div style="font-weight: bold; background: #7fde9d; color: #000; text-align: center; padding: 5px;">خرید مدیران</div>
                                            <div style="padding: 10px">
                                                <asp:Label ID="Label1" Visible="false" runat="server" Text='<%# Eval("EventId").ToString() %>'></asp:Label>
                                                <asp:Label ID="Label2" Visible="false" runat="server" Text='<%# Eval("EventDayId").ToString() %>'></asp:Label>
                                                <asp:Repeater ID="rptAdmin" OnItemDataBound="rptAdmin_ItemDataBound" runat="server">
                                                    <ItemTemplate>
                                                        <div>
                                                            <div class="col-xs-12" style="text-align: right; border: 1px solid #b1b1b1; padding: 3px; margin-bottom: 10px; border-radius: 8px;">
                                                                <div style="font-weight: bold; color: red; padding: 1px;">
                                                                    <%#Eval("AdminName").ToString() %>
                                                                </div>


                                                                <br />
                                                                <div class="col-xs-12" style="padding: 7px; background: #d6d6d6; margin-bottom: 6px;">
                                                                    <div class="col-xs-2">
                                                                        خرید نقدی
                                                                    <i class="glyphicon glyphicon-arrow-right"></i>
                                                                    </div>

                                                                    <div class="col-xs-2">
                                                                        تعداد بلیت :<%#Eval("BuycashPaymentCount").ToString() %></div>
                                                                    <div class="col-xs-3">
                                                                        مبلغ بلیت :<%#String.Format("{0:N0}",Eval("BuycashPaymentTicketPrice"))+" "+Eval("priceType").ToString() %></div>
                                                                    <div class="col-xs-2">
                                                                        تخفیف  :<%#String.Format("{0:N0}",Int64.Parse(Eval("BuycashPaymentDiscount").ToString()))+Eval("priceType").ToString() %></div>
                                                                    <div class="col-xs-3">
                                                                        مالیات :<%#String.Format("{0:N0}",Int64.Parse(Eval("BuycashPaymentTax").ToString()))+" "+Eval("priceType").ToString() %></div>
                                                                    <div class="col-xs-12" style="padding-right: 150px;">
                                                                        مبلغ کل :  <%#String.Format("{0:N0}",Eval("BuycashPayment").ToString())+" "+Eval("priceType").ToString() %></div>
                                                                </div>
                                                                <div class="col-xs-12" style="padding: 0; background: #d6d6d6; margin-bottom: 6px;">
                                                                    <div class="col-xs-2">
                                                                        خرید اعتباری
                                                                    <i class="glyphicon glyphicon-arrow-right"></i>
                                                                    </div>
                                                                    <div class="col-xs-2">
                                                                        تعداد بلیت :<%#Eval("CreditShopingPaymentCount").ToString() %></div>
                                                                    <div class="col-xs-3">
                                                                       مبلغ بلیت :<%#String.Format("{0:N0}",Eval("CreditShopingPaymentTicketPrice"))+" "+Eval("priceType").ToString() %>
                                                                            </div>
                                                                    <div class="col-xs-2">
                                                                        تخفیف  :<%#String.Format("{0:N0}",Int64.Parse(Eval("CreditShopingPaymentDiscount").ToString()))+" "+Eval("priceType").ToString() %></div>
                                                                    <div class="col-xs-3">
                                                                 مالیات :<%#String.Format("{0:N0}",Int64.Parse(Eval("CreditShopingPaymentTax").ToString()))+" "+Eval("priceType").ToString() %>
                                                                       </div>
                                                                    <div class="col-xs-12" style="padding-right: 150px;">
                                                                        مبلغ کل :  <%#String.Format("{0:N0}",Eval("CreditShopingPayment"))+" "+Eval("priceType").ToString() %></div>
                                                                </div>
                                                                 <div id="divCreditCart" runat="server" visible=<%#Eval("CreditCartPaymentCount").ToString()=="0"?false:true %> class="col-xs-12" style="padding: 0; background: #d6d6d6; margin-bottom: 6px;">
                                                                    <div class="col-xs-2">
                                                                        خرید با کارت تخفیف
                                                                    <i class="glyphicon glyphicon-arrow-right"></i>
                                                                    </div>
                                                                    <div class="col-xs-2">
                                                                        تعداد بلیت :<%#Eval("CreditCartPaymentCount").ToString() %></div>
                                                                    <div class="col-xs-3">
                                                                    مبلغ بلیت :<%#String.Format("{0:N0}",Eval("CreditCartPaymentTicketPrice"))+" "+Eval("priceType").ToString() %>

                                                                    </div>
                                                                      <div class="col-xs-2">
                                                                     تخفیف  :<%#String.Format("{0:N0}",Int64.Parse(Eval("CreditCartPaymentDiscount").ToString()))+" "+Eval("priceType").ToString() %>

                                                                      </div>
                                                                      <div class="col-xs-3">
                                                                      مالیات :<%#String.Format("{0:N0}",Int64.Parse(Eval("CreditCartPaymentTax").ToString()))+" "+Eval("priceType").ToString() %>

                                                                      </div>
                                                                       <div class="col-xs-12" style="padding-right: 150px;">
                                                                      جمع کل  : <%#String.Format("{0:N0}",Eval("CreditCartPayment"))+" "+Eval("priceType").ToString() %></div>
                                                                
                                                                </div>
                                                                <div class="col-xs-12" style="padding: 0; background: #d6d6d6; margin-bottom: 6px;">
                                                                    <div class="col-xs-2">
                                                                         جمع کل
                                                                    <i class="glyphicon glyphicon-arrow-right"></i>
                                                                    </div>
                                                                    <div class="col-xs-2">
                                                                        تعداد بلیت :  <%#(Int32.Parse(Eval("BuycashPaymentCount").ToString())+Int32.Parse(Eval("CreditShopingPaymentCount").ToString())+Int32.Parse(Eval("CreditCartPaymentCount").ToString())).ToString()%>
                                                                    </div>
                                                                    <div class="col-xs-4">
                                                                        مبلغ بلیت :  <%#String.Format("{0:N0}",(Int64.Parse(Eval("BuycashPaymentTicketPrice").ToString())+Int64.Parse(Eval("CreditShopingPaymentTicketPrice").ToString())+Int64.Parse(Eval("CreditCartPaymentTicketPrice").ToString())))+" "+Eval("priceType").ToString() %>
                                                                    </div>
                                                                    <div class="col-xs-4">
                                                                        تخفیف  :  <%#String.Format("{0:N0}",Int64.Parse(Eval("BuycashPaymentDiscount").ToString())+Int64.Parse(Eval("CreditShopingPaymentDiscount").ToString())+Int64.Parse(Eval("CreditCartPaymentDiscount").ToString()))+" "+Eval("priceType").ToString() %>
                                                                    </div>
                                                                     <div class="col-xs-5" style="padding-right: 150px;">
                                                                        مالیات  :  <%#String.Format("{0:N0}",Int64.Parse(Eval("BuycashPaymentTax").ToString())+Int64.Parse(Eval("CreditShopingPaymentTax").ToString())+Int64.Parse(Eval("CreditCartPaymentTax").ToString()))+" "+Eval("priceType").ToString() %>
                                                                    </div>
                                                                    <div class="col-xs-4">
                                                                        مبلغ کل :  <%#String.Format("{0:N0}",((Int64.Parse(Eval("BuycashPayment").ToString())+Int64.Parse(Eval("CreditShopingPayment").ToString())+Int64.Parse(Eval("CreditCartPayment").ToString()))))+" "+Eval("priceType").ToString() %>
                                                                    </div>
                                                                </div>

                                                            </div>
                                                        </div>
                                                    </ItemTemplate>
                                                    <FooterTemplate>
                                                        <div class="col-xs-12" style="padding: 0; background: #eee; margin-bottom: 6px;">
                                                                    <div class="col-xs-2">
                                                                    جمع کل مدیران
                                                                    <i class="glyphicon glyphicon-arrow-right"></i>
                                                                    </div>
                                                                    <div class="col-xs-4">
                                                                        تعداد بلیت :  <%#CountTicket%>
                                                                    </div>
                                                                    <div class="col-xs-4">
                                                                        مبلغ بلیت :  <%#String.Format("{0:N0}",SumTicketPrice)+" "+PriceType%>
                                                                    </div>
                                                                    <div class="col-xs-4 col-xs-offset-2">
                                                                        تخفیف  :  <%#String.Format("{0:N0}",SumDiscount)+" "+PriceType%>
                                                                    </div>
                                                                    <div class="col-xs-4">
                                                                        مالیات  :  <%#String.Format("{0:N0}",SumTax)+" "+PriceType%>
                                                                    </div>
                                                                    <div class="col-xs-12" style="padding-right:155px">
                                                                        مبلغ کل :  <%#String.Format("{0:N0}",SumTotal)+" "+PriceType%> </div>
                                                                </div>
                                                     
                                                    </FooterTemplate>
                                                </asp:Repeater>
                                            </div>
                                           
                                        </div>
                                            </div>
                                        </div>
                                        

                                    </div>
                                </ItemTemplate>
                            </asp:Repeater>

                            <div class="col-xs-12" style="background: #d6d6d6; color: #fff; padding: 10px; text-align: right; line-height: 2em;">
                                <div class="col-xs-4">
                                    <span style="color: #151010;">تعداد کل صندلی ها :</span>
                                    <span style="color: #710909;">
                                        <asp:Label ID="lblCountAllChair" runat="server" Text=""></asp:Label></span>
                                </div>
                                <div class="col-xs-4">
                                    <span style="color: #151010;">تعداد صندلی های فروخته شده :</span>
                                    <span style="color: #710909;">
                                        <asp:Label ID="lblSellesChair" runat="server" Text=""></asp:Label></span>
                                </div>
                                <div class="col-xs-4">
                                    <span style="color: #151010;">تعداد صندلی های آزاد :</span>
                                    <span style="color: #710909;">
                                        <asp:Label ID="lblFreeChair" runat="server" Text=""></asp:Label></span>
                                </div>
                                <hr style="width: 100%; float: right; margin: 5px 0;" />
                                <div class="col-xs-4">
                                    <span style="color: #151010;">جمع کل :</span>
                                    <span style="color: #710909;">
                                        <asp:Label ID="lblTotal" runat="server" Text=""></asp:Label></span>
                                </div>
                               
                                <div class="col-xs-4">
                                    <span style="color: #151010;">  دریافت نقدی مدیران:</span>
                                    <span style="color: #710909;">
                                        <asp:Label ID="lblCashPayment" runat="server" Text=""></asp:Label></span>
                                </div>
                                <div class="col-xs-4">
                                    <span style="color: #151010;">دریافت اعتباری مدیران:</span>
                                    <span style="color: #710909;">
                                        <asp:Label ID="lblcreditPatmnet" runat="server" Text=""></asp:Label></span>
                                </div>
                                    <div class="col-xs-4">
                                    <span style="color: #151010;">خرید کاربران:</span>
                                    <span style="color: #710909;">
                                        <asp:Label ID="lblUserPayment" runat="server" Text=""></asp:Label></span>
                                </div> 
                                <div class="col-xs-4">
                                    <span style="color: #151010;">خرید با کارت تخفیف:</span>
                                    <span style="color: #710909;">
                                        <asp:Label ID="lblCreditCart" runat="server" Text=""></asp:Label></span>
                                </div> 


                            </div>
                        </div>
                    </asp:Panel>

                </div>

            </ContentTemplate>
        </asp:UpdatePanel>
    </asp:Panel>
</asp:content>

