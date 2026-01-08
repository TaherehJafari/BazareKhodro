<%@ Control Language="C#" AutoEventWireup="true" CodeFile="ConcertEventRow.ascx.cs" Inherits="Module_ConcertEventRow" %>
<%@ Register Src="~/Module/ContentSharing.ascx" TagPrefix="uc1" TagName="ContentSharing" %>
<%@ Register Src="~/Module/Info.ascx" TagPrefix="uc1" TagName="Info" %>

<link href='<%=ResolveUrl("../Themes/ModuleCss/ConcertEventRow.css")%>' rel="stylesheet" />

<h2 class="concert-cat">
    <i class="far fa-calendar size-custom"></i>
    <asp:Label ID="ListTitle" runat="server" Text="لیست برنامه ها"></asp:Label>

</h2>
<asp:Repeater ID="RpEvents" runat="server" OnItemCreated="RpEvents_ItemCreated" OnItemDataBound="RpEvents_ItemDataBound">
    <ItemTemplate>
        <div id="divEvent" runat="server" >
            <div class="thumbnail col-md-12 col-sm-12 col-xs-12 noPad TicketRow">
                <div class="row pos-rel">
                    <div class="col-md-2 col-sm-2 col-xs-2 noPad">
                        <div class="date-concertRow">
                            <asp:Repeater ID="RpDate" runat="server">
                                <ItemTemplate>
                                    <span id="spanDayName" runat="server" class="blockSpan"><%#Eval("DayName").ToString() %></span>
                                    <span class="blockSpan f-5"><%#Eval("day").ToString() %></span>
                                    <span class="blockSpan "><%#Eval("Mounth").ToString() %></span>
                                     <span class="blockSpan "><%#Eval("Seprator").ToString() %></span>
                                    <span class="blockSpan"><%#Eval("DayName2").ToString() %></span>
                                      <span class="blockSpan  f-5"><%#Eval("Day2").ToString() %></span>
                                      <span class="blockSpan"><%#Eval("Mounth2").ToString() %></span>
                                   

                                </ItemTemplate>
                            </asp:Repeater>
                            <div class="text-center" runat="server" visible='<%#Eval("Discount").ToString().Length>0?true:false%>'>
                                <asp:Label ID="Label2" runat="server" class="sale-off"><%#"%"+ Eval("Discount")+ "تخفیف "%></asp:Label>
                            </div>
                        </div>
                    </div>
                    <div class="col-md-4 col-sm-4 col-xs-4 noPad">
                        <%--<img src="../Themes/Temp165/images/pic2.jpg" class="img-TicketRow" />--%>
                        <asp:Image ID="Image2" ImageUrl='<%# Eval("Image").ToString()!=""?((Eval("Image").ToString().ToLower().StartsWith("http")) ? Eval("Image") : ("~/Upload/Image/Large/"+Eval("Image").ToString())):"~/Themes/Admintheme/Image/concert-default.jpg"  %>' class="img-TicketRow" runat="server" />
                        
                    </div>
                    <div class="detail-list-concert-row col-md-6 col-sm-6 col-xs-6 text-right noPad">
                        <div class="col-md-9 col-sm-9 col-xs-9 text-right">
                            <h3 class="title-concert-Row"><%#Eval("EventName").ToString()%></h3>
                            <div class="detail-concert-Row">
                                <div class="location-concertRow">
                                    <span><%#Eval("Name").ToString()%></span>
                                </div>
                                <asp:PlaceHolder ID="PlcTime" runat="server" Visible="false">
                                    <div class="time-concertRow">
                                        <%--<i class="fa fa-clock-o fa-ix" aria-hidden="true"></i>--%>
                                        <i class="far fa-clock"></i>
                                        <span>ورود : </span>
                                        <span>
                                            <asp:Literal ID="ltenter" runat="server"></asp:Literal>
                                    </div>
                                    <div class="time-concertRow">
                                        <%--<i class="fa fa-clock-o fa-ix" aria-hidden="true"></i>--%>
                                        <i class="far fa-clock"></i>
                                        <span>نمایش : </span>
                                        <span><%#Eval("AllTimesanse").ToString()%></span>
                                    </div>
                                </asp:PlaceHolder>
                            </div>
                            <h4 class="city-concert-Row"><%#Eval("EventCategory").ToString()%>  <%#Eval("cityName").ToString()%></h4>
                            <asp:Label ID="lblDate" Visible="false" Text='<%#Eval("SansTime").ToString() %>' runat="server" class="endTime"></asp:Label>
                        </div>
                        <div class="col-md-3 col-sm-3 col-xs-3 noPad">
                            <asp:HyperLink ID="hfLink" CssClass="moreDetailRow" runat="server"><span style="padding:0 0 0 5px">خرید بلیت</span><i class="glyphicon glyphicon-chevron-right"></i></asp:HyperLink>
                        </div>
                        <asp:Image ID="Imgcomming" Visible="false" ImageUrl="../Themes/Concert/images/comming-soon-rate.png" class="comingSoonRate" runat="server" />
                        <asp:Image ID="ImgSoldOut" Visible="false" ImageUrl="../Themes/Concert/images/sold-out.png" class="soldOut" runat="server" />
                    </div>
                </div>


                <%-- <a">
                    <span></span>
                </a>--%>
            </div>
        </div>
    </ItemTemplate>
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
    $(document).ready(function () { $(".TicketRow .row").responsiveEqualHeightGrid() });
</script>
