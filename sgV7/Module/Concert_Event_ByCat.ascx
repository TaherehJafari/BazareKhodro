<%@ Control Language="C#" AutoEventWireup="true" CodeFile="Concert_Event_ByCat.ascx.cs" Inherits="Module_Concert_Event_ByCat" %>

<link href='<%=ResolveUrl("../Themes/ModuleCss/Concert_Event_ByCat.css")%>' rel="stylesheet" />


<asp:Repeater ID="RpEventsCat" runat="server" OnItemDataBound="OnItemDataBound" OnItemCreated="RpEventsCat_ItemCreated">
    <ItemTemplate>
        <div class="col-md-12 col-sm-12 col-xs-12 noPad">
            <asp:HyperLink ID="Url" runat="server">
                <h2 class="concert-cat col-md-12 col-sm-12 col-xs-12">
                    <asp:Label ID="lblTitle" runat="server" Text='<%# Eval("Title").ToString() %>'></asp:Label>
                </h2>
            </asp:HyperLink>
            <div class="col-md-12 col-sm-12 col-xs-12 noPad">
                <asp:Repeater ID="RpEvents" runat="server" OnItemCreated="RpEvents_ItemCreated">
                    <ItemTemplate>
                        <asp:HyperLink ID="hfLink" runat="server">
                            <div class="thumbnail block-thumbnail">
                                <asp:Image ID="Image2" ImageUrl='<%# Eval("Image").ToString()!=""?( (Eval("Image").ToString().ToLower().StartsWith("http")) ? Eval("Image") : ("~/Upload/Image/Large/"+Eval("Image").ToString())):"~/Themes/Admintheme/Image/concert-default.jpg"  %>' class="list-concert-img" runat="server" />
                                <asp:Image ID="ImgSoldOut" Visible="false" ImageUrl="../Themes/Concert/images/sold-out.png" class="soldOut" runat="server" />
                                <div class="detail-list-concert">
                                    <h5 class="title-concert"><%#Eval("EventName").ToString()%> </h5>
                                    <%--  <div><%#GetEventDayTime(Eval("SansTime").ToString()) +" - "+Eval("HallName").ToString()%></div>--%>
                                    <div class="block-sans">
                                        <span class="block-sans1">
                                            <%#Eval("Name").ToString() %>
                                        </span>
                                        <div id="spnSans" runat="server" visible='<%#Eval("SansTime").ToString().Length>0?true:false%>'>
                                            <span class="block-sans2">
                                                <%#GetEventDayTime(Eval("SansTime").ToString())%>
                                            </span>
                                        </div>

                                    </div>
                                    <asp:Label ID="LblActive" Visible="false" runat="server" class="endTime"></asp:Label>
                                    <div class="div-off text-center" runat="server" visible='<%#Eval("Discount").ToString().Length>0?true:false%>'>
                                        <asp:Label ID="Label2" runat="server" class="sale-off"><%#"%"+ Eval("Discount")+ "تخفیف "%></asp:Label>
                                    </div>
                                    <asp:Label ID="LblComingSoon" runat="server" Visible="false" CssClass="comming-soon-Rate" Text="   به زودی...">
                                    </asp:Label>
                                </div>
                            </div>
                        </asp:HyperLink>
                    </ItemTemplate>
                </asp:Repeater>
            </div>
            <asp:HiddenField ID="hfCatId" Value='<%# Eval("EventCatID") %>' runat="server" />
        </div>

    </ItemTemplate>
     <FooterTemplate>
           <asp:Label ID="lblErrorMsg" runat="server" CssClass="errMsg alert alert-danger" Text="برنامه ای برای نمایش وجود ندارد" Visible="false">  </asp:Label>
    </FooterTemplate>
</asp:Repeater>

<script src='<%= ResolveUrl("../Themes/Concert/script/grids.js")%>' type="text/javascript"></script>
<script type="text/javascript">
    $(document).ready(function () { $(".detail-list-concert").equalHeight() });
</script>


