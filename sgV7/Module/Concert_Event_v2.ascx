<%@ Control Language="C#" AutoEventWireup="true" CodeFile="Concert_Event_v2.ascx.cs" Inherits="Module_Concert_Event_v2" %>
<%@ Register Src="~/Module/CountdownTimer.ascx" TagPrefix="uc1" TagName="CountdownTimer" %>




<h2 class="concert-cat">
    <asp:Label ID="ListTitle" runat="server" Text=""></asp:Label></h2>
<ul class="d-flex flex-wrap justify-content-center">
    <asp:Repeater ID="RpEvents" runat="server" OnItemCreated="RpEvents_ItemCreated" OnItemDataBound="RpEvents_ItemDataBound">
        <ItemTemplate>
            <li class="concerts-list__item <%#(bool.Parse(Eval("IsSoldOut").ToString())||(!bool.Parse(Eval("IsActive").ToString())&&(commingsoonCaption==null || commingsoonCaption.Length==0)))?AlertCaption:commingsoonCaption!=null && commingsoonCaption.Length>0?commingsoonCaption:"" %>  text-white" href="#">
                <div class="concerts-list__item--ticket">
                    <asp:Image ID="Image1" ImageUrl='<%# Eval("Image").ToString()!=""?((Eval("Image").ToString().ToLower().StartsWith("http")) ? Eval("Image") : ("~/Upload/Image/Large/"+Eval("Image").ToString())):"~/Themes/Admintheme/Image/concert-default.jpg"  %>' class="concerts-list__item--img" runat="server" />
                  
                    <div class="concerts-list__item--overlay">
                        <h2 class="concerts-list__item--title"><%#Eval("EventName").ToString()%></h2>
                        <p class="concerts-list__item--info d-flex justify-content-start align-items-center">
                            <img src="/Themes/Temp228/assets/images/ticket-location.svg" alt="" class="me-1" width="14px" height="14px">
                            <%#Eval("Name").ToString() %>
                        </p>
                        <p class="concerts-list__item--info d-flex justify-content-start align-items-center">
                            <img src="/Themes/Temp228/assets/images/ticket-calendar.svg" alt="" class="me-1" width="14px" height="14px">
                            <%#GetEventDayTime2(Eval("SansTime").ToString())%>
                        </p>
                    </div>
                </div>
                <asp:PlaceHolder ID="plcCounter" Visible="false" runat="server"></asp:PlaceHolder>
                <asp:HyperLink ID="hfLink" runat="server" class="concerts-list__item--buy btn d-block mt-3 pe-2">
             
                    <div class="d-flex justify-content-center align-items-center">
                        <img src="/Themes/Temp228/assets/images/Bag.svg" alt="" class="d-inline-block" width="18.3px" height="20px">
                        <p class="d-inline-block mx-2"> خرید بلیت</p>
                        <img src="/Themes/Temp228/assets/images/Arrow-Left 2.svg" alt="" class="d-inline-block" width="18.3px" height="20px">
                    </div>
                 </asp:HyperLink>
            </li>
            
           

            

        </ItemTemplate>
        <FooterTemplate>
            <asp:Label ID="lblErrorMsg" runat="server" CssClass="errMsg alert alert-danger" Style="display: block; text-align: center" Visible="false">  </asp:Label>
        </FooterTemplate>
    </asp:Repeater>
</ul>
<script src='<%= ResolveUrl("../Themes/Concert/script/grids.js")%>' type="text/javascript"></script>
<script type="text/javascript">
    $(document).ready(function () { $(".thumbnail .detail-list-concert").equalHeight() });
</script>

