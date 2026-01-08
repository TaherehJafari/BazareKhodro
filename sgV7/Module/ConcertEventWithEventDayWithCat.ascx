<%@ Control Language="C#" AutoEventWireup="true" CodeFile="ConcertEventWithEventDayWithCat.ascx.cs" Inherits="ConcertEventWithEventDayWithCat" %>

<link href='<%=ResolveUrl("../Themes/ModuleCss/ConcertEventWithEventDayWithCat.css")%>' rel="stylesheet" />

<h2 class="concert-cat">
    <asp:Label ID="ListTitle" runat="server" Text="لیست برنامه ها"></asp:Label></h2>
<asp:Repeater ID="RpEvents" runat="server" OnItemCreated="RpEvents_ItemCreated"  OnItemDataBound="RpEvents_ItemDataBound">
    <ItemTemplate>
        <div id="divEvent" runat="server"><%-- class="col-md-12 col-sm-12 col-xs-12 concertEventDay thumbnail"--%>
            <div class="col-md-3 col-sm-3 col-xs-12 pd-img">
                <asp:Image ID="Image2" ImageUrl='<%# Eval("Image").ToString()!=""?( (Eval("Image").ToString().ToLower().StartsWith("http")) ? Eval("Image") : ("~/Upload/Image/Large/"+Eval("Image").ToString())):"~/Themes/Admintheme/Image/concert-default.jpg"  %>' class="list-concert-img" runat="server" />
            </div>
            <div class=" col-md-9 col-sm-9 col-xs-12 br-b">
                <div class="col-md-9 col-sm-9 col-xs-9 br-l">
                    <h3 class="title-concert-Day"><%# Eval("EventName").ToString() %></h3>
                    <p><%# Eval("Name").ToString()+':'+Eval("Address").ToString() %></p>

                    <div class="col-md-12 col-sm-12 col-xs-12 noPad">
                        <span id="spanSoldOut" runat="server" visible="false" class="endBelit">بلیت تمام شده است . </span>
                    </div>
                </div>
                <div class="col-md-3 col-sm-3 col-xs-3">
                    <div class="text-center mt-20" runat="server" visible='<%#Eval("Discount").ToString().Length>0?true:false%>'>
                        <asp:Label ID="Label2" runat="server" class="sale-off"><%#"%"+ Eval("Discount")%></asp:Label>
                        <span class="sale-off">تخفیف </span>
                    </div>
                </div>
            </div>
            <div class="col-md-9 col-sm-9 col-xs-12 pull-left">
                <div class="col-md-9 col-sm-9 col-xs-9">
                    <asp:Label ID="lblEventId" runat="server" Visible="false" Text='<%# Eval("EventId").ToString() %>'></asp:Label>
                    <asp:Repeater ID="rptEventDayCat" runat="server" OnItemCreated="rptEventDay_ItemCreated">
                        <ItemTemplate>
                            <div class="div-cat">
                                <asp:Image ID="ImgTitle" CssClass="img-responsive-cat" runat="server"></asp:Image>
                                <asp:Label runat="server" Text='<%# ((System.Xml.XmlNode)Container.DataItem).Attributes["Title"].Value %>'></asp:Label>
                            </div>
                        </ItemTemplate>
                    </asp:Repeater>
                </div>
                <div class="col-md-3 col-sm-3 col-xs-3 br-r text-center">
                    <asp:HyperLink ID="hfLink" CssClass="btn btn-sm btn-info mt-20 btn-buy-ticket" runat="server">خرید بلیت</asp:HyperLink>
                </div>
            </div>
            <div id="divcomingsoon" runat="server" visible="false">
            <img src="../Themes/Concert/images/coming-soon.png" class="comingSoonDayCat" id="imgCommingsoon" runat="server"  />
                </div>
        </div>
    </ItemTemplate>
     <FooterTemplate>
           <asp:Label ID="lblErrorMsg" runat="server" CssClass="errMsg alert alert-danger" Text="برنامه ای برای نمایش وجود ندارد" Visible="false">  </asp:Label>
    </FooterTemplate>
</asp:Repeater>

