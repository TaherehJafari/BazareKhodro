<%@ Control Language="C#" AutoEventWireup="true" CodeFile="Cinema_Event_TopImage.ascx.cs" Inherits="Module_Cinema_Event_TopImage" %>

<%--<link href='<%=ResolveUrl("../Themes/Concert/css/Chair.css")%>' rel="stylesheet" />--%>
<link href='<%=ResolveUrl("../Themes/ModuleCss/Cinema_Event_TopImage.css")%>' rel="stylesheet" />

<h2 class="concert-cat"><span>لیست فیلم ها</span></h2>
<asp:Repeater ID="RpEvents" runat="server" OnItemCreated="RpEvents_ItemCreated">
    <ItemTemplate>
        <%--<div class="col-md-2 col-sm-2 col-xs-6 concertEvent">--%>
        <asp:HyperLink ID="hfLink" runat="server">
           
              
            <div  class="thumbnail col-md-12 col-sm-12 col-xs-12 noPad">
                <div class="col-md-12 col-sm-12 col-xs-12 pad-5">
                     
                    <asp:Image ID="Image2" ImageUrl='<%# Eval("Image").ToString()!=""?((Eval("Image").ToString().ToLower().StartsWith("http")) ? Eval("Image") : ("~/Upload/Image/Large/"+Eval("Image").ToString())):"~/Themes/Admintheme/Image/concert-default.jpg"  %>' class="img-TicketRate" runat="server" />
                    <asp:Image ID="ImgSoldOut" Visible="false" ImageUrl="../Themes/Concert/images/sold-out.png" class="soldOut" runat="server" />
                    <asp:Image ID="ComingSoon" Visible="false" ImageUrl="../Themes/Concert/images/comming-soon-rate.png" class="comingSoonRate" runat="server" />

                </div>
                <div class="detail-list-concert col-md-12 col-sm-12 col-xs-12">
                    
                    <div class="detail-concert">
                        <h4 class="title-cinema-Rate"><%# Eval("EventName").ToString() %> </h4>
                        <asp:HiddenField ID="hfEventId" runat="server" Value='<%# Eval("EventId") %>' />
                        <asp:Label ID="LblActive" Visible="false" runat="server" class="endTime"></asp:Label>

                    </div>
                    <div class="buy-ticket mb-10">
                        <span>خرید بلیت</span>
                    </div>
                </div>

            </div>
        </asp:HyperLink>
        <%--</div>--%>
    </ItemTemplate>
</asp:Repeater>
<script src='<%= ResolveUrl("../Themes/Concert/script/grids.js")%>' type="text/javascript"></script>
<script type="text/javascript">
    $(document).ready(function () { $(".thumbnail .detail-list-concert .detail-concert").responsiveEqualHeightGrid() });
</script>




