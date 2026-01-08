<%@ Control Language="C#" AutoEventWireup="true" CodeFile="ConcertEventShareItem.ascx.cs" Inherits="Module_ConcertEventShareItem" %>
<%@ Register Src="~/Module/ContentSharing.ascx" TagPrefix="uc1" TagName="ContentSharing" %>
<%@ Register Src="~/Module/Info.ascx" TagPrefix="uc1" TagName="Info" %>

<link href='<%=ResolveUrl("../Themes/ModuleCss/ConcertEventShareItem.css")%>' rel="stylesheet" />

<h2 class="concert-cat">
    <i class="far fa-calendar size-custom"></i>
    <asp:Label ID="ListTitle" runat="server" Text="لیست برنامه ها"></asp:Label>

</h2>
<asp:Repeater ID="RpEvents" runat="server" OnItemCreated="RpEvents_ItemCreated" OnItemDataBound="RpEvents_ItemDataBound">
    <ItemTemplate>
        <div id="divEvent" runat="server">
            <div class="thumbnail col-md-12 col-sm-12 col-xs-12 noPad TicketShare">
                <div class="row pos-rel">
                    <div class="col-md-5 col-sm-5 col-xs-5 noPad">
                        <%--<img src="../Themes/Temp165/images/pic2.jpg" class="img-TicketShare" />--%>
                        <asp:Image ID="Image2" ImageUrl='<%# Eval("Image").ToString()!=""?((Eval("Image").ToString().ToLower().StartsWith("http")) ? Eval("Image") : ("~/Upload/Image/Large/"+Eval("Image").ToString())):"~/Themes/Admintheme/Image/concert-default.jpg"  %>' class="img-TicketShare" runat="server" />
                        <asp:Image ID="Imgcomming" Visible="false" ImageUrl="../Themes/Concert/images/comming-soon-rate.png" class="comingSoonRate" runat="server" />
                        <asp:Image ID="ImgSoldOut" Visible="false" ImageUrl="../Themes/Concert/images/sold-out.png" class="soldOut" runat="server" />
                        <%--  <img src="../Themes/Concert/images/sold-out.png" class="soldOut" />--%>
                        <%--<img src="../Themes/Concert/images/comming-soon-rate.png" class="comingSoonRate" />--%>
                    </div>
                    <div class="detail-list-concert-share col-md-7 col-sm-7 col-xs-7 text-right">
                        <h3 class="title-concert-Share"><%#Eval("EventName").ToString()%></h3>
                        <h4 class="city-concert-Share"><%#Eval("EventCategory").ToString()%> </h4><%-- <%#Eval("cityName").ToString()%>--%>
                        <div class="detail-concert-Share">
                            <div class="location-concertShare">
                                <%--<i class="fa fa-map-marker fa-ix" aria-hidden="true"></i>--%>
                                <i class="fas fa-map-marker-alt"></i>
                                <span><%#Eval("cityName").ToString()%> - </span>
                                <span><%#Eval("Name").ToString()%></span>
                            </div>
                            <asp:PlaceHolder ID="PlcTime" runat="server">
                                <div class="time-concertShare">
                                    <%--<i class="fa fa-clock-o fa-ix" aria-hidden="true"></i>--%>
                                    <i class="far fa-clock"></i>
                                    <span>ورود : </span>
                                    <span>
                                        <asp:Literal ID="ltenter" runat="server"></asp:Literal>
                                </div>
                                <div class="time-concertShare">
                                    <%--<i class="fa fa-clock-o fa-ix" aria-hidden="true"></i>--%>
                                    <i class="far fa-clock"></i>
                                    <span>نمایش : </span>
                                    <span><%#Eval("AllTimesanse").ToString()%></span>
                                </div>
                            </asp:PlaceHolder>
                            <div class="shareTicket">
                              
                                <%--                            <asp:Label ID="LblActive" class="endTime-share" Visible="false" runat="server"></asp:Label>--%>
                                <%--    <span >زمان رزرو بلیت به پایان رسیده است</span>--%>
                                <a class="gray-link" href='<%#Eval("MoreInfo").ToString()%>' target="_blank" runat="server">
                                    <%--<i class="fa fa-ellipsis-v" aria-hidden="true"></i>--%>
                                    <i class="fas fa-ellipsis-v"></i>
                                    <span>بیشتر</span>
                                </a>
                                <div class="gray-link popup" runat="server" onclick="myFunction(this)">
                                    <%--<i class="fa fa-share-alt" aria-hidden="true"></i>--%>
                                    <i class="fas fa-share-alt"></i>
                                    <span>اشتراک</span>
                                    <span class="popuptext" id="myPopup">
                                         <asp:Label ID="lblHowToDisplay" Visible="false" Text='<%#Eval("HowToDisplay").ToString() %>' runat="server" ></asp:Label>
                                        <asp:Label ID="lblEventId" Visible="false" Text='<%#Eval("EventId").ToString() %>' runat="server" ></asp:Label>
                                       <%--  <asp:PlaceHolder ID="plcShareItem" runat="server">
                                              </asp:PlaceHolder>--%>
                                        <uc1:ContentSharing runat="server" IdItem='<%# Container.ItemIndex + 1 %>' ShareInfo='<%# Eval("HowToDisplay").ToString()=="1"?"/Concert/"+Eval("EventId").ToString():"/Event/"+Eval("EventId").ToString() %>' ID="ContentSharing" />
                                            
                                    </span>
                                </div>
                            </div>
                        </div>
                        <asp:Label ID="lblDate" Visible="false" Text='<%#Eval("SansTime").ToString() %>' runat="server" class="endTime"></asp:Label>
                        <div class="date-concertShare">
                            <%--<span class="blockSpan">5</span>
                        <span class="blockSpan">اردیبهشت</span>--%>
                            <asp:Repeater ID="RpDate" runat="server">
                                <ItemTemplate>
                                    <span id="spanDayName" runat="server" class="blockSpan"><%#Eval("DayName").ToString() %></span>
                                    <span class="blockSpan"><%#Eval("day").ToString() %></span>
                                    <span class="blockSpan"><%#Eval("Mounth").ToString() %></span>
                                    <span class="blockSpan"><%#Eval("endMounth").ToString() %></span>

                                </ItemTemplate>
                            </asp:Repeater>
                            <div class="text-center" runat="server" visible='<%#Eval("Discount").ToString().Length>0?true:false%>'>
                                <asp:Label ID="Label2" runat="server" class="sale-off"><%#"%"+ Eval("Discount")+ "تخفیف "%></asp:Label>
                            </div>
                        </div>


                    </div>
                </div>
            
            <asp:HyperLink ID="hfLink" CssClass="col-md-12 col-sm-12 col-xs-12 moreDetailShare" runat="server">خرید بلیت</asp:HyperLink>
            <%-- <a">
                    <span></span>
                </a>--%>
        </div>
        </div>
    </ItemTemplate>
     <FooterTemplate>
           <asp:Label ID="lblErrorMsg" runat="server" CssClass="errMsg alert alert-danger" Text="برنامه ای برای نمایش وجود ندارد" Visible="false">  </asp:Label>
    </FooterTemplate>
</asp:Repeater>

<script>
    // When the user clicks on div, open the popup
    function myFunction(elm) {


        var popup = $(elm).find("#myPopup");
        popup.toggleClass("show");
    }
</script>


<script src='<%= ResolveUrl("../Themes/Concert/script/grids.js")%>' type="text/javascript"></script>
<script type="text/javascript">
    $(document).ready(function () { $(".TicketShare .row").responsiveEqualHeightGrid() });
</script>
