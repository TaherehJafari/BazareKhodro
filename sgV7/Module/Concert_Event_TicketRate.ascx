<%@ Control Language="C#" AutoEventWireup="true" CodeFile="Concert_Event_TicketRate.ascx.cs" Inherits="Module_Concert_Event_TicketRate" %>

<link href='<%=ResolveUrl("../Themes/ModuleCss/Concert_Event_TicketRate.css")%>' rel="stylesheet" />

<h2  class="concert-cat">
<asp:Label ID="ListTitle" runat="server" Text="لیست برنامه ها"></asp:Label></h2>
<asp:Repeater ID="RpEvents" runat="server" OnItemCreated="RpEvents_ItemCreated"  OnItemDataBound="RpEvents_ItemDataBound">
    <ItemTemplate>
        <div id="divEvent" runat="server"> <%--class="col-md-6 col-sm-6 col-xs-12 concertEvent"--%>
            <div class="thumbnail col-md-12 col-sm-12 col-xs-12 noPad TicketRate">
                <div class="detail-list-concert col-md-6 col-sm-6 col-xs-6 text-right">
                    <h4 class="title-concert-Rate"><%# Eval("EventName").ToString() %> </h4>
                    <div class="detail-concert">
                        <div class="location-concertRate mb-10">
                            <%--<img src="../Themes/Concert/images/PDF/gps.png" class="icon-concert" />--%>
                            <div class="icon-concert-black1"></div>
                            <span>محل اجرا : </span>
                            <span><%# Eval("Name").ToString() %></span>
                        </div>
                        <div class="date-concertRate mb-10">
                            <%--<img src="../Themes/Concert/images/PDF/calendar.png" class="icon-concert" />--%>
                             <div class="icon-concert-black2"></div>
                            <span>تاریخ اجرا : </span>
                            <span><%#GetEventDayTime(Eval("SansTime").ToString())%></span>
                        </div>
                        <div class="time-concertRate mb-10">
                            <%--<img src="../Themes/Concert/images/PDF/time.png" class="icon-concert" />--%>
                             <div class="icon-concert-black3"></div>
                            <span>ساعات ا
                                
                                جرا : </span>
                            <span><%# Eval("AllTimesanse").ToString() %></span>
                        </div>
                        <div class="time-concertRate mb-10">
                            <%--<img src="../Themes/Concert/images/PDF/ticket.png" class="icon-concert" />--%>
                             <div class="icon-concert-black4"></div>
                            <span>نرخ بلیت : </span>
                            <span><%# GetPrice(Eval("Price").ToString())+" "+Eval("PriceType").ToString() %></span>
                        </div>
                        <asp:HiddenField ID="hfEventId" runat="server" Value='<%# Eval("EventId") %>' />
                   


                        <asp:Label ID="LblActive" Visible="false" runat="server" class="endTime"></asp:Label>
                                            
                    <div class="div-off text-center" runat="server" visible='<%#Eval("Discount").ToString().Length>0?true:false%>' >
                        <asp:Label ID="Label2" runat="server" class="sale-off"><%#"%"+ Eval("Discount")+ "تخفیف "%></asp:Label>
                    </div>
            </div>
                </div>
                <div class="col-md-6 col-sm-6 col-xs-6 pad-5">
                    <asp:Image ID="Image2" ImageUrl='<%# Eval("Image").ToString()!=""?( (Eval("Image").ToString().ToLower().StartsWith("http")) ? Eval("Image") : ("~/Upload/Image/Large/"+Eval("Image").ToString())):"~/Themes/Admintheme/Image/concert-default.jpg"  %>' class="img-TicketRate" runat="server" />
                    <asp:HyperLink ID="hfLink" Visible="false" CssClass="moreDetail" runat="server">
                        <span>جزییات بیشتر و خرید بلیت</span>
                    </asp:HyperLink>
                    <asp:Image ID="ImgSoldOut" Visible="false" ImageUrl="../Themes/Concert/images/sold-out.png" class="soldOut" runat="server" />
                    <asp:Image ID="ComingSoon" Visible="false" ImageUrl="../Themes/Concert/images/comming-soon-rate.png" class="comingSoonRate" runat="server" />

                </div>
            </div>
        </div>
    </ItemTemplate>
    <FooterTemplate>
           <asp:Label ID="lblErrorMsg" runat="server" CssClass="errMsg alert alert-danger" Text="برنامه ای برای نمایش وجود ندارد" Visible="false">  </asp:Label>
    </FooterTemplate>
</asp:Repeater>
<script src='<%= ResolveUrl("../Themes/Concert/script/grids.js")%>' type="text/javascript"></script>
<script type="text/javascript">
    $(document).ready(function () { $(".TicketRate").responsiveEqualHeightGrid() });
</script>




