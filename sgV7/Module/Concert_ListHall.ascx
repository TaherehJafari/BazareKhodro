<%@ Control Language="C#" AutoEventWireup="true" CodeFile="Concert_ListHall.ascx.cs" Inherits="Module_Concert_ListHall" %>
<%@ Register Src="~/Module/Rating.ascx" TagPrefix="uc1" TagName="Rating" %>
<link href='<%=ResolveUrl("../Themes/ModuleCss/Concert_ListHall.css")%>' rel="stylesheet" />


<h2 class="concert-cat">
    <asp:Label ID="ListTitle" runat="server" Text="لیست سالن ها"></asp:Label></h2>
<asp:Repeater ID="RpHalls" OnItemCommand="RpHalls_ItemCommand" runat="server" OnItemCreated="RpHalls_ItemCreated" OnItemDataBound="RpHalls_ItemDataBound">
    <ItemTemplate>
        <asp:Label ID="lblHallId" runat="server" Visible="false" Text='<%# Eval("HallId") %>'></asp:Label>
        <asp:Label ID="lblActive" runat="server" Visible="false" Text='<%# Eval("isActive") %>'></asp:Label>

        <div id="divHall" runat="server">
            <div class=" thumbnail block-thumbnail col-md-12 col-sm-12 col-xs-12">
                <asp:HyperLink ID="hfLink" runat="server">
                    <%--<div class="ribbon"><span>۵% تخفیف</span></div>--%>
                    <asp:Image ID="Image2" ImageUrl='<%# Eval("Image").ToString()!=""?((Eval("Image").ToString().ToLower().StartsWith("http")) ? Eval("Image") : ("~/Upload/Image/Large/"+Eval("Image").ToString())):"~/Themes/Admintheme/Image/concert-default.jpg"  %>' class="list-concert-img" runat="server" />
                    <div class="detail-list-concert">
                        <h5 class="title-concert"><%#Eval("Name").ToString()%> </h5>
                        <div class="block-sans">
                            <p class="">
                                <%-- <del>450000 تومان</del>--%>
                                <span><%#Int64.Parse(Eval("Price").ToString()).ToString("#,0")%> <%#Eval("PriceType").ToString()%></span>
                            </p>
                        </div>
                        <div class="block-sans"><span><%#Eval("HallAddress").ToString()%> </span></div>
                    </div>
                    <%--<asp:Button ID="btnReserve" CommandName="Reseve" CommandArgument='<%# Eval("HallId").ToString() %>' class="btn btn-primary btn-view" runat="server" Text="مشاهده و رزرو" />--%>
                    <p class="btn btn-primary btn-view">مشاهده و رزرو</p>
                </asp:HyperLink>
                <div class="col-md-12">
                    <asp:PlaceHolder ID="plcRating" runat="server"></asp:PlaceHolder>
                </div>
            </div>
        </div>
    </ItemTemplate>
</asp:Repeater>


<script src='<%= ResolveUrl("../Themes/Concert/script/grids.js")%>' type="text/javascript"></script>
<script type="text/javascript">
    $(document).ready(function () { $(".thumbnail .detail-list-concert").responsiveEqualHeightGrid() });
</script>

