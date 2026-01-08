<%@ Control Language="C#" AutoEventWireup="true" CodeFile="Concert_Event_TicketRate_TopImage.ascx.cs" Inherits="Module_Concert_Event_TicketRate_TopImage" %>

<link href='<%=ResolveUrl("../Themes/ModuleCss/Concert_Event_TicketRate_TopImage.css")%>' rel="stylesheet" />

<h2  class="concert-cat">
<asp:Label ID="ListTitle" runat="server" Text="لیست برنامه ها"></asp:Label></h2>
<asp:Repeater ID="RpEvents" runat="server" OnItemCreated="RpEvents_ItemCreated" OnItemDataBound="RpEvents_ItemDataBound">
    <ItemTemplate>
        <%--<div class="col-md-2 col-sm-2 col-xs-6 concertEvent">--%>
        <asp:HyperLink ID="hfLink" runat="server">
            <div class="thumbnail col-md-12 col-sm-12 col-xs-12 noPad">
                <div class="col-md-12 col-sm-12 col-xs-12 pad-5">
                    <asp:Image ID="Image2" ImageUrl='<%# Eval("Image").ToString()!=""?( (Eval("Image").ToString().ToLower().StartsWith("http")) ? Eval("Image") : ("~/Upload/Image/Large/"+Eval("Image").ToString())):"~/Themes/Admintheme/Image/concert-default.jpg"  %>' class="img-TicketRate" runat="server" />
                    <asp:Image ID="ImgSoldOut" Visible="false" ImageUrl="../Themes/Concert/images/sold-out.png" class="soldOut" runat="server" />
                    <asp:Image ID="ComingSoon" Visible="false" ImageUrl="../Themes/Concert/images/comming-soon-rate.png" class="comingSoonRate" runat="server" />

                </div>
                <div class="detail-list-concert col-md-12 col-sm-12 col-xs-12 text-right">

                    <div class="detail-concert concert-h" style="padding: 0">
                        <h4 class="title-concert-Rate"><%# Eval("EventName").ToString() %> </h4>
                        <div class="location-concertRate mb-10">
                            <%-- <img src="../Themes/Concert/images/PDF/wgps.png" class="icon-concert" />--%>
                            <div class="icon-concert1"></div>
                            <span>محل اجرا : </span>
                            <span><%# Eval("Name").ToString() %></span>
                        </div>
                        <div class="date-concertRate mb-10">
                            <%--<img src="../Themes/Concert/images/PDF/wcalendar.png" class="icon-concert" />--%>
                            <div class="icon-concert2"></div>
                            <span>تاریخ اجرا : </span>
                            <span><%#GetEventDayTime(Eval("SansTime").ToString())%></span>
                        </div>
                        <div class="time-concertRate mb-10">
                            <%--<img src="../Themes/Concert/images/PDF/wtime.png" class="icon-concert" />--%>
                            <div class="icon-concert3"></div>
                            <span>ساعات ا
                                
                                جرا : </span>
                            <span><%# Eval("AllTimesanse").ToString() %></span>
                        </div>
                        <div class="time-concertRate mb-10">
                            <%--<img src="../Themes/Concert/images/PDF/wticket.png" class="icon-concert" />--%>
                            <div class="icon-concert4"></div>
                            <span>نرخ بلیت : </span>
                            <span><%# GetPrice(Eval("Price").ToString())+" "+Eval("PriceType").ToString() %></span>
                        </div>
                        <asp:HiddenField ID="hfEventId" runat="server" Value='<%# Eval("EventId") %>' />
                        <asp:Label ID="LblActive" Visible="false" runat="server" class="endTime"></asp:Label>
                        <div class="div-off text-center" runat="server" visible='<%#Eval("Discount").ToString().Length>0?true:false%>' >
                        <asp:Label ID="Label2" runat="server" class="sale-off"><%#"%"+ Eval("Discount")+ "تخفیف "%></asp:Label>
                    </div>
                    </div>
                    <div class="buy-ticket mb-10">
                        <span>خرید بلیت</span>
                    </div>
                </div>

            </div>
        </asp:HyperLink>
        <%--</div>--%>
    </ItemTemplate>
    <FooterTemplate>
           <asp:Label ID="lblErrorMsg" runat="server" CssClass="errMsg alert alert-danger" Text="برنامه ای برای نمایش وجود ندارد" Visible="false">  </asp:Label>
    </FooterTemplate>
</asp:Repeater>
<script src='<%= ResolveUrl("../Themes/Concert/script/grids.js")%>' type="text/javascript"></script>
<script type="text/javascript">
    $(document).ready(function () { $(".thumbnail .detail-list-concert .concert-h").responsiveEqualHeightGrid() });
</script>




