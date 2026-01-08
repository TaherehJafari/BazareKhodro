<%@ Control Language="C#" AutoEventWireup="true" CodeFile="Concert_Event_EventDay.ascx.cs" Inherits="Module_Concert_Event_EventDay" %>

<link href='<%=ResolveUrl("../Themes/ModuleCss/Concert_Event_EventDay.css")%>' rel="stylesheet" />


<h2  class="concert-cat">
<asp:Label ID="ListTitle" runat="server" Text="لیست برنامه ها"></asp:Label></h2>
<asp:Repeater ID="RpEvents" runat="server" OnItemCreated="RpEvents_ItemCreated" OnItemDataBound="RpEvents_ItemDataBound">
    <ItemTemplate>
        <div id="divEvent" runat="server" > 
            <div class="thumbnail">
                <asp:Image ID="Image2" ImageUrl='<%# Eval("Image").ToString()!=""?( (Eval("Image").ToString().ToLower().StartsWith("http")) ? Eval("Image") : ("~/Upload/Image/Large/"+Eval("Image").ToString())):"~/Themes/Admintheme/Image/concert-default.jpg"  %>' class="list-concert-img" runat="server" />
                <asp:Image ID="ImgSoldOut" Visible="false" ImageUrl="../Themes/Concert/images/sold-out.png" class="soldOut" runat="server" />


                <div class="detail-list-concert">
                    <h4 class="title-concert"><%# Eval("EventName").ToString() %> </h4>
                    <div class="">
                        <span>سالن اجرا : </span>
                        <span><%# Eval("Name").ToString() %></span>

                    </div>
                    <asp:Repeater ID="rptEventDay" OnItemCreated="rptEventDay_ItemCreated" runat="server">
                        <ItemTemplate>
                            <div id="spnSans" runat="server">
                                <%--       Visible=<%#Eval("ShamsiDate").ToString().Length>0?true:false %>  NavigateUrl=<%#((Eval("IsActive").ToString().Length==0)||(!bool.Parse(Eval("IsActive").ToString()))||CheckForComingSoon(DateTime.Parse(Eval("SellStartDate").ToString()),Eval("SellStartTime").ToString())||((Eval("IsSoldOut").ToString().Length==0)||(bool.Parse(Eval("IsSoldOut").ToString())))||(bool.Parse(Eval("IsSoldOutEvent").ToString())))==true?"":"~/Concert/"+Eval("EventId").ToString()+"/"+Eval("EventDayId").ToString()   %> CssClass='<%#(((Eval("IsActive").ToString().Length==0)||(!bool.Parse(Eval("IsActive").ToString())))||CheckForComingSoon(DateTime.Parse(Eval("SellStartDate").ToString()),Eval("SellStartTime").ToString())||((Eval("IsSoldOut").ToString().Length==0)||bool.Parse(Eval("IsSoldOut").ToString()))||(bool.Parse(Eval("IsSoldOutEvent").ToString())))==true?"sans-off":"sans" %>' --%>
     <asp:HyperLink ID="hyplinkEventDay" runat="server">
                                    <asp:Label ID="lblEventDayName" runat="server"></asp:Label>
                                  <asp:Label ID="lblOff" runat="server" class="sale-off"></asp:Label>
    </asp:HyperLink>

                    <%--             <div class="div-off text-center" style="display: inline-block;">
                                   <asp:Label ID="lblOff" runat="server" class="sale-off" Style="float:left"></asp:Label>
                                </div>--%>

                                <p class="f-12">

                                    <asp:Label Visible="false" runat="server" ID="LblActive"></asp:Label>
                                </p>

                            </div>
                        </ItemTemplate>

                    </asp:Repeater>

       
                    <asp:Label ID="LblComingSoon" runat="server" Visible="false" CssClass="comming-soon-Rate" Text="   به زودی...">

                    </asp:Label>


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
    $(document).ready(function () { $(".thumbnail").responsiveEqualHeightGrid() });
</script>




