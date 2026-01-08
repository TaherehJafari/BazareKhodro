<%@ Control Language="C#" AutoEventWireup="true" CodeFile="ConcertEventWithEventDay.ascx.cs" Inherits="Module_ConcertEventWithEventDay" %>

<link href='<%=ResolveUrl("../Themes/ModuleCss/ConcertEventWithEventDay.css")%>' rel="stylesheet" />

<h2  class="concert-cat">
<asp:Label ID="ListTitle" runat="server" Text="لیست برنامه ها"></asp:Label></h2>
<asp:Repeater ID="RpEvents" runat="server"  OnItemCreated="RpEvents_ItemCreated"  OnItemDataBound="RpEvents_ItemDataBound" >
    <ItemTemplate>
        <div id="divEvent" runat="server"> 
            <div class="col-md-2 col-sm-3 col-xs-12">
                <asp:Image ID="Image2" ImageUrl='<%# Eval("Image").ToString()!=""?( (Eval("Image").ToString().ToLower().StartsWith("http")) ? Eval("Image") : ("~/Upload/Image/Large/"+Eval("Image").ToString())):"~/Themes/Admintheme/Image/concert-default.jpg"  %>' class="list-concert-img" runat="server" />
            </div>
            <div class=" col-md-4 col-sm-9 col-xs-12">
                <h3 class="title-concert-Day"><%# Eval("EventName").ToString() %></h3>
                <p>سالن اجرا : <%# Eval("Name").ToString() %></p>
           
                <div class="col-md-12 col-sm-12 col-xs-12 noPad">
                    <span id="spanSoldOut" runat="server" visible="false" class="endBelit">بلیت تمام شده است . </span>
                </div>
            </div>
            <div class=" col-md-4 col-sm-6 col-xs-12 mt-10 pdr-5">
                <asp:Repeater ID="rptEventDay" runat="server" OnItemCreated="rptEventDay_ItemCreated">
                    <ItemTemplate>
                        <div id="spnSans" runat="server">
                            <div class="TimeReserv" id="divTimeReserve" runat="server">
                                <asp:HyperLink ID="hyplinkEventDay" runat="server">

                                    <asp:Label ID="lblEventDayName" runat="server"></asp:Label>
                                     <asp:Label ID="lblOff" runat="server" class="sale-off"></asp:Label>
                                </asp:HyperLink>                                                                 
                                <br />
                                <asp:Label Visible="false" runat="server" CssClass="endTimeDay" ID="LblActive"></asp:Label>
                            </div>
                        </div>
                    </ItemTemplate>
                </asp:Repeater>
            </div>
            <div id="divcomingsoon" runat="server" visible="false" class=" col-md-2 col-sm-3 col-xs-12 comingSoonDay">
                <img src="../Themes/Concert/images/coming-soon.png" class="img-responsive" />
            </div>
        </div>
    </ItemTemplate>
    <FooterTemplate>
           <asp:Label ID="lblErrorMsg" runat="server" style="display: inherit;" CssClass="errMsg alert alert-danger" Text="برنامه ای برای نمایش وجود ندارد" Visible="false">  </asp:Label>
    </FooterTemplate>
</asp:Repeater>

