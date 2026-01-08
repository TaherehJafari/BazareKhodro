<%@ Control Language="C#" AutoEventWireup="true" CodeFile="Concert_Event_v3.ascx.cs" Inherits="Module_Concert_Event_v3" %>
<%@ Register Src="~/Module/CountdownTimer.ascx" TagPrefix="uc1" TagName="CountdownTimer" %>

<h2 class="concert-cat">
    <asp:Label ID="ListTitle" runat="server" Text="لیست برنامه ها"></asp:Label></h2>
<asp:Repeater ID="RpEvents" runat="server" OnItemCreated="RpEvents_ItemCreated" OnItemDataBound="RpEvents_ItemDataBound">
    <ItemTemplate>
        <div class="self-card-container">
            <div class="self-card">
                <div class="self-card-head">
                    <asp:Image ID="Image1" ImageUrl='<%# Eval("Image").ToString()!=""?((Eval("Image").ToString().ToLower().StartsWith("http")) ? Eval("Image") : ("~/Upload/Image/Large/"+Eval("Image").ToString())):"~/Themes/Admintheme/Image/concert-default.jpg"  %>' class="concerts-list__item--img" runat="server" />
                </div>

                <div class="self-card-body">
                    <h2><%#Eval("EventName").ToString()%></h2>

                    <div class="concert-info-container">
                        <p>
                            <span><i class="fa fa-map-marker"></i></span>

                            <%#Eval("Name").ToString() %>
                        </p>
                        <p>
                            <span><i class="fa fa-calendar"></i></span>

                            <%#GetEventDayTime2(Eval("SansTime").ToString())%>
                        </p>
                    </div>
                </div>
            </div>
            <asp:PlaceHolder ID="plcCounter" Visible="false" runat="server"></asp:PlaceHolder>
            <asp:HyperLink ID="hfLink" runat="server" class="event reserve-button">
        <span></span>
        <span></span>
        <span></span>
        <span></span>
         رزرو بلیت
       
            </asp:HyperLink>
        </div>
    </ItemTemplate>
    <FooterTemplate>
        <asp:Label ID="lblErrorMsg" runat="server" CssClass="errMsg alert alert-danger" Style="display: block; text-align: center;width: 100%;" Visible="false">  </asp:Label>
    </FooterTemplate>
</asp:Repeater>
