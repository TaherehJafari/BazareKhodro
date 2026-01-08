<%@ Control Language="C#" AutoEventWireup="true" CodeFile="Concert_Pool.ascx.cs" Inherits="Module_Concert_Pool" %>
<%@ Register Src="~/Module/GallerySlid.ascx" TagPrefix="Image" TagName="GallerySlid" %>
<%@ Register Src="~/Module/GallerySlidPool.ascx" TagPrefix="Image" TagName="GallerySlidPool" %>


<script src='<%= ResolveUrl("Themes/slider/nivo-slider/scripts/jquery.nivo.slider.js")%>' type="text/javascript"></script>
<link href="/Themes/slider/nivo-slider/css/nivo-slider.css" rel="stylesheet" />
<link href="/Themes/slider/nivo-slider/default/default.css" rel="stylesheet" />


<link href='<%= ResolveUrl("~/Themes/ModuleCss/Concert_Pool.css")%>' rel="stylesheet" />
<%--<link href='<%=ResolveUrl("../Themes/Concert/css/Chair.css")%>' rel="stylesheet" />--%>
<link href='<%=ResolveUrl("../Themes/Public/Gallery/fancy/jquery.fancybox.css")%>' rel="stylesheet" />
<script src='<%= ResolveUrl("../Themes/Public/Gallery/fancy/jquery.fancybox.pack.js")%>' type="text/javascript"></script>
  <link href='<%=ResolveUrl("../Themes/Public/Gallery/skins/tn3/tn3.css")%>' rel="stylesheet" />
    <link href='<%=ResolveUrl("../Themes/Public/Paging/ListGallery.css")%>' rel="stylesheet" />
    <script type="text/javascript">
        $(document).ready(function () {
            $('.listgalleryTitle').css('margin-bottom', '0');
            $('.listgallery').css('float', 'none');
        });
    </script>

<div class="EventPage-pg container fullPage">

    <div class="EventPage col-md-12 col-sm-12 col-xs-12">
     <%--   <div class="col-md-12 col-sm-12 col-xs-12 noPad mb-10 baner-concert">
            <div class="slider-wrapper theme-default">
                <div id="slider" class="nivoSlider">
                    <Image:Image runat="server" ID="ImageBanerConcert" PublicId="51" />
                 
                   
                </div>
            </div>
        </div>--%>


        <div class="col-md-12 col-sm-12 col-xs-12">
             <div id="div1" runat="server" class="col-md-6 col-sm-6 col-xs-12" style="padding: 0 0 0 7px;">
             <div class="col-md-12 col-sm-12 col-xs-12 galery-cinema">
                  <asp:Literal ID="literalHallMap" runat="server"> </asp:Literal>
               </div>
            </div>
            <div id="divCinemaGallery" runat="server" class="col-md-6 col-sm-6 col-xs-12" style="padding: 0 7px 0 0;">
                <div class="col-md-12 col-sm-12 col-xs-12 galery-cinema">
               <%-- <h4 class="darkRed">تصاویر</h4>--%>
                   <asp:PlaceHolder ID="plcGallery" runat="server"></asp:PlaceHolder>
               <%-- <asp:Repeater ID="rpImage" runat="server">
                    <ItemTemplate>
                        <div class="col-sm-3 col-xs-6 col-md-3 col-lg-3 pd-thumbcinema">
                            <a class="thumbnail fancybox" rel="ligthbox" href='<%#"/Upload/Image/Large/"+ Eval("Image").ToString() %>'>
                                <img class="img-responsive-cinema" alt="" src='<%#"/Upload/Image/Small/"+ Eval("Image").ToString() %>' />
                            </a>
                        </div>
                    </ItemTemplate>
                </asp:Repeater>--%>
                </div>
            </div>
                 <div id="divDes" runat="server" class="col-md-12 col-sm-12 col-xs-12 galery-cinema">
                        <h4 class="darkRed">توضیحات</h4>
                     <asp:Label ID="lblDes" runat="server" Text=""></asp:Label>
                     </div>
            
            <asp:Repeater ID="RpPlace" runat="server" OnItemDataBound="RpPlace_ItemDataBound">
                <ItemTemplate>
                    <div class="col-md-12 col-sm-12 col-xs-12 thumbnail">
                        <div class="accordion1">
                            <p style="max-width: 50%"><%#Eval("pName").ToString() %></p>
                            <p>
                                <i class="glyphicon glyphicon-map-marker"></i>
                                <span><%#Eval("Address").ToString() %>، تلفن : <%#Eval("Tell").ToString() %></span>
                            </p>
                        </div>
                        <asp:Label ID="lblPlaceId" Visible="false" runat="server" Text='<%#Eval("HallId").ToString() %>'></asp:Label>
                        <div class="panell">
                            <%--         <asp:Repeater ID="RpDate" runat="server" OnItemDataBound="RpDate_ItemDataBound">
                        <ItemTemplate>

                            <div class="panel-sans">
                                <asp:Label ID="lblPlaceId" Visible="false" runat="server" Text='<%#Eval("PlacedId").ToString() %>'></asp:Label>
                                <asp:Label ID="lblDate" Visible="false" runat="server" Text='<%#Eval("EventDayDate").ToString() %>'></asp:Label>
                                <h4><%#Helper.GetFarsiDate(Eval("EventDayDate"),false)  %>
                                </h4>--%>

                            <asp:Repeater ID="RpCategory"  Visible="false" runat="server">
                                <ItemTemplate>
                                    <asp:HiddenField ID="hfValueValue" Value='<%#Eval("Id")%>' runat="server"></asp:HiddenField>
                                    <div class="panel panel-default">
                                        <div class="panel-heading accordion" style="background-color: #e8e8e8; color: #6b6b6b;">
                                            <asp:Image ID="Image2" Style="display: inline-block" CssClass="img-responsive " Visible='<%# Eval("Image").ToString()==""?false:true %>' runat="server" ImageUrl='<%# (Eval("Image").ToString().ToLower().StartsWith("http")) ? Eval("Image") : ("~/Upload/Concert/Event/"+ Eval("Image")) %>' AlternateText='<%#Eval("Title")%> '></asp:Image>
                                            <%#Eval("Title").ToString() %>
                                        </div>
                                        <div class="panel-body">
                                            <asp:Repeater ID="RpSans"  OnItemDataBound="RpSans_ItemDataBound" runat="server">
                                                <ItemTemplate>
                                                    <div class="col-md-12 col-sm-12 col-xs-12 pool-block-sans">
                                                        <asp:Image ID="ImgSoldOut" Visible='<%#bool.Parse(Eval("IsSoldOut").ToString()) %>' ImageUrl="../Themes/Concert/images/sold-out-min.png" class="soldoutcinema" runat="server" />
                                                        <div class='<%#((bool.Parse(Eval("IsSoldOut").ToString()))||(!bool.Parse(Eval("IsActive").ToString())) || (Helper.CheckTime(DateTime.Parse( Eval("EventDayDate").ToString()), Eval("EventDayStartTime").ToString())==-1?true:false))?"pool-sans-deactive row":"pool-sans row" %>'>
                                                   
                                                            <div class="ticket-card ">
                                                                <div class="col-md-2 div-day">
                                                                    <span class="time"><%#GetDateInfo (Eval("EventDayDate").ToString(),true,false,false) %>  </span>
                                                                    <span class="time"><%#GetDateInfo( Eval("EventDayDate").ToString(),false,true,false) %>  </span>
                                                                    <span class="time"><%#GetDateInfo( Eval("EventDayDate").ToString(),false,false,true) %>  </span>
                                                                </div>
                                                                <div class="col-md-4 div-time">
                                                                    <span class="start-time">شروع <%#Eval("EventDayStartTime").ToString() %>  </span>
                                                                    <span class="end-time">پایان <%#Eval("EventDayEndTime").ToString() %>  </span>
                                                                </div>
                                                                <div class="col-md-4 noPad">
                                                                    <span class="sub">
                                                                        <span class="digits">
                                                                            <asp:Repeater ID="RpPrice" runat="server" OnItemCreated="RpPrice_ItemCreated">
                                                                                <ItemTemplate>
                                                                                    <div class="biv-br">
                                                                                        <div class="row">
                                                                                            <span runat="server" visible=' <%# ((System.Xml.XmlNode)Container.DataItem).Attributes["ChairTypeName"]!=null?true:false %>'>
                                                                                                <%# ((System.Xml.XmlNode)Container.DataItem).Attributes["ChairTypeName"]!=null?((System.Xml.XmlNode)Container.DataItem).Attributes["ChairTypeName"].Value:"قیمت" %>
                                                                                            </span>
                                                                                            <asp:Literal ID="Literal1"  Text='<%# ((System.Xml.XmlNode)Container.DataItem).Attributes["AmountType"].Value=="0"?"<span>":"<del>" %>'  runat="server"> </asp:Literal>
                                                                                            
                                                                                                <span><%# ((System.Xml.XmlNode)Container.DataItem).Attributes["chairPrice"].Value %></span>
                                                                                                <span><%# ((System.Xml.XmlNode)Container.DataItem).Attributes["PriceType"].Value %></span>
                                                                                          
                                                                                                 <asp:Literal ID="Literal2"  Text='<%# ((System.Xml.XmlNode)Container.DataItem).Attributes["AmountType"].Value=="0"?"</span>":"</del>" %>'  runat="server"> </asp:Literal>

                                                                                        </div>
                                                                                        <asp:PlaceHolder ID="plcDiscount" Visible="false" runat="server">
                                                                                            <div class="row">
                                                                                                <span class="discount">
                                                                                                    <asp:Label ID="LblType" runat="server" Text="" CssClass="percent"></asp:Label>
                                                                                                    <span>تخفیف</span>
                                                                                                </span>
                                                                                                <span class="payment">
                                                                                                    <asp:Label ID="LblDiscount" runat="server" Text=""></asp:Label>
                                                                                                    <span><%# ((System.Xml.XmlNode)Container.DataItem).Attributes["PriceType"].Value %></span>
                                                                                                </span>
                                                                                            </div>
                                                                                        </asp:PlaceHolder>
                                                                                    </div>
                                                                                </ItemTemplate>
                                                                            </asp:Repeater>
                                                                        </span></span>
                                                                </div>
                                                                <div class="col-md-2 pd-btn">
                                                                    <asp:LinkButton ID="LinkButton1" class="btn btn-success" PostBackUrl='<%# "~/Concert/" + Eval("EventId").ToString() + "/" + Eval("EventDayId").ToString() %>' Visible='<%#(bool.Parse(Eval("IsSoldOut").ToString())||!bool.Parse(Eval("IsActive").ToString()) || (Helper.CheckTime(DateTime.Parse( Eval("EventDayDate").ToString()), Eval("EventDayStartTime").ToString())==-1?true:false))?false:true %>' runat="server">خرید بلیت</asp:LinkButton>
                                                                </div>
                                                                <%--<asp:Button ID="Button1" class="btn-cinema" Visible='<%#(bool.Parse(Eval("IsSoldOut").ToString())||!bool.Parse(Eval("IsActive").ToString()) || (Helper.CheckTime(DateTime.Parse( Eval("EventDayDate").ToString()), Eval("EventDayStartTime").ToString())==-1?true:false))?false:true %>' runat="server" Text="خرید بلیت" />--%>
                                                            </div>
                                                        </div>
                                                    </div>
                                                </ItemTemplate>
                                            </asp:Repeater>
                                        </div>
                                    </div>
                                </ItemTemplate>
                            </asp:Repeater>
                                                                        
              
                                            </div>
                                        </div>
                                    </div>

                                </ItemTemplate>
                            </asp:Repeater>
                         
                        </div>
                    </div>
            
        </div>
        <%-- <uc1:CinemaSans runat="server" ID="CinemaSans"  />
            <Image:CinemaSanswithCategory runat="server" ID="CinemaSanswithCategory" />--%>
    <%--</div>--%>
    <script type="text/javascript">
        $(window).load(function () {
            if ($('#slider img').length > 0) {
                $('#slider').nivoSlider();
            }
        });
    </script>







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
<style>
    @media(max-width:425px){
        .EventPage{
            padding:0;
        }
        .galery-cinema iframe{
            height:300px;
        }
    }
</style>
