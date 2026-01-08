<%@ Control Language="C#" AutoEventWireup="true" CodeFile="CinemaSanswithCategory.ascx.cs" Inherits="Module_CinemaSanswithCategory" %>
<link href='<%= ResolveUrl("~/Themes/ModuleCss/CinemaSans.css")%>' rel="stylesheet" />
<link href='<%=ResolveUrl("../Themes/Concert/css/Chair.css")%>' rel="stylesheet" />
<link href='<%=ResolveUrl("../Themes/Public/Gallery/fancy/jquery.fancybox.css")%>' rel="stylesheet" />
<script src='<%= ResolveUrl("../Themes/Public/Gallery/fancy/jquery.fancybox.pack.js")%>' type="text/javascript"></script>


<div class="col-md-12 col-sm-12 col-xs-12">
    <div id="divCinemaGallery" runat="server" class="col-md-12 col-sm-12 col-xs-12 galery-cinema">
        <h4 class="darkRed">تصاویر</h4>
        <asp:Repeater ID="rpImage" runat="server">
            <ItemTemplate>
                <div class="col-sm-3 col-xs-6 col-md-3 col-lg-3 pd-thumbcinema">
                    <a class="thumbnail fancybox" rel="ligthbox" href='<%#"/Upload/Image/Large/"+ Eval("Image").ToString() %>' >
                        <img class="img-responsive-cinema" alt="" src=<%#"/Upload/Image/Small/"+ Eval("Image").ToString() %> />
                    </a>
                </div>
            </ItemTemplate>
        </asp:Repeater>
      
    </div>

    <asp:Repeater ID="RpPlace" runat="server" OnItemDataBound="RpPlace_ItemDataBound">
        <ItemTemplate>
            <div class="col-md-12 col-sm-12 col-xs-12 noPad">
                <div class="accordion">
                    <p style="max-width:50%"><%#Eval("pName").ToString() %></p>
                    <p>
                        <i class="glyphicon glyphicon-map-marker"></i>
                        <span><%#Eval("Address").ToString() %>، تلفن : <%#Eval("Tell").ToString() %></span>
                    </p>
                </div>
                <asp:Label ID="lblPlaceId" Visible="false" runat="server" Text='<%#Eval("HallId").ToString() %>'></asp:Label>
                <div class="panell">
                    <asp:Repeater ID="RpDate" runat="server" OnItemDataBound="RpDate_ItemDataBound">
                        <ItemTemplate>

                            <div class="panel-sans">
                                <asp:Label ID="lblPlaceId" Visible="false" runat="server" Text='<%#Eval("PlacedId").ToString() %>'></asp:Label>
                                <asp:Label ID="lblDate" Visible="false" runat="server" Text='<%#Eval("EventDayDate").ToString() %>'></asp:Label>
                                <h4><%#Helper.GetFarsiDate(Eval("EventDayDate"),false)  %>
                                </h4>


                                <asp:Repeater ID="RpSans" runat="server">
                                    <ItemTemplate>

                                        <div class="col-md-3 col-sm-4 col-xs-12 cinema-block-sans">
                                            <asp:Image ID="ImgSoldOut" Visible='<%#bool.Parse(Eval("IsSoldOut").ToString()) %>' ImageUrl="../Themes/Concert/images/sold-out-min.png" class="soldoutcinema" runat="server" />

                                            <div class='<%#((bool.Parse(Eval("IsSoldOut").ToString()))||(!bool.Parse(Eval("IsActive").ToString())) || (Helper.CheckTime(DateTime.Parse( Eval("EventDayDate").ToString()), Eval("EventDayStartTime").ToString())==-1?true:false))?"block-sans-deactive":"block-sans" %>'>
                                                <div class="ticket-card ">
                                                    <span class="time"><%#Eval("EventDayStartTime").ToString() %>  </span>
                                                    <span class="sub"><%#Eval("HallName").ToString() %></span>
                                                    <span class="sub"><span class="digits"><%#Eval("Price").ToString() %></span> </span>
                                                    <asp:LinkButton ID="LinkButton1" class="btn-cinema" PostBackUrl='<%# "~/Concert/" + Eval("EventId").ToString() + "/" + Eval("EventDayId").ToString() %>' Visible='<%#(bool.Parse(Eval("IsSoldOut").ToString())||!bool.Parse(Eval("IsActive").ToString()) || (Helper.CheckTime(DateTime.Parse( Eval("EventDayDate").ToString()), Eval("EventDayStartTime").ToString())==-1?true:false))?false:true %>' runat="server">خرید بلیت</asp:LinkButton>
                                                    <%--<asp:Button ID="Button1" class="btn-cinema" Visible='<%#(bool.Parse(Eval("IsSoldOut").ToString())||!bool.Parse(Eval("IsActive").ToString()) || (Helper.CheckTime(DateTime.Parse( Eval("EventDayDate").ToString()), Eval("EventDayStartTime").ToString())==-1?true:false))?false:true %>' runat="server" Text="خرید بلیت" />--%>
                                                </div>
                                            </div>
                                        </div>

                                    </ItemTemplate>
                                </asp:Repeater>
                            </div>


                        </ItemTemplate>
                    </asp:Repeater>
                </div>
            </div>
        </ItemTemplate>
    </asp:Repeater>
</div>


<script>

    var acc = document.getElementsByClassName("accordion");
    var i;

    for (i = 0; i < acc.length; i++) {
        acc[i].classList.toggle("active");
        var panel = acc[i].nextElementSibling;
        if (panel.style.maxHeight) {
            panel.style.maxHeight = null;
        } else {
            panel.style.maxHeight = panel.scrollHeight + "px";
        }
        acc[i].addEventListener("click", function () {
            this.classList.toggle("active");
            var panel = this.nextElementSibling;
            if (panel.style.maxHeight) {
                panel.style.maxHeight = null;
            } else {
                panel.style.maxHeight = panel.scrollHeight + "px";
            }
        });
    }

</script>
<script type="text/javascript">
    $(document).ready(function () {
        $(".fancybox").fancybox({
            openEffect: "none",
            closeEffect: "none"
        });
    });
</script>
