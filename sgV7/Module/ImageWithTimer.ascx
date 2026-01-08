<%@ Control Language="C#" AutoEventWireup="true" CodeFile="ImageWithTimer.ascx.cs" Inherits="Module_ImageWithTimer" %>


<link href='<%=ResolveUrl("~/Themes/Public/Timer/flipclock.css")%>' rel="stylesheet" />
<script src='<%= ResolveUrl("~/Themes/Public/Timer/flipclock.js")%>' type="text/javascript"></script>

<link href='<%=ResolveUrl("~/Themes/Public/scripts-main/date.js")%>' rel="stylesheet" />


<div id="myCarousel" class="carousel slide" data-ride="carousel">
    <div class="carousel-inner">
        <asp:Repeater ID="rpImage" runat="server"  OnItemCreated="rpImage_ItemCreated">
            <ItemTemplate>
                <div class="item link-black">
                    <asp:HyperLink ID="HyperLink1" runat="server" NavigateUrl='<%#Eval("Adress") %>'>
                        <asp:Image ID="Image2" runat="server" ToolTip=' <%#Eval("Title")%>' ImageUrl='<%# (Eval("Image").ToString().ToLower().StartsWith("http")) ? Eval("Image") : ("~/Upload/Image/Large/"+ Eval("Image")) %>' AlternateText='<%#Eval("Title") %>' class="img-responsive Image-timer" Style="width: 100%; "></asp:Image>
                        <div class="timer-baner" dir="ltr">
                            <asp:HiddenField ID="hdDate"  runat="server" />

                            <%--  <div class="simple-timer"></div>--%>
                            <div class="clock"></div>
                        </div>
                    </asp:HyperLink>
                </div>
            </ItemTemplate>
        </asp:Repeater>
    </div>

    <a class="left carousel-control" href="#myCarousel" data-slide="next">
        <span class="glyphicon glyphicon-chevron-right"></span>
        <span class="sr-only">بعدی</span>
    </a>
    <a class="right carousel-control" href="#myCarousel" data-slide="prev">
        <span class="glyphicon glyphicon-chevron-left"></span>
        <span class="sr-only">قبلی</span>
    </a>
</div>
<script type="text/javascript">
    $(".item:first").addClass("active");
</script>

<script type="text/javascript">
    $(document).ready(function () {
        var currentDate = new Date();

        $('.clock').each(function (index) {
         
            var val = $(this).parent().find("input").val();
            if (val > 0) {
                clock = $(this).FlipClock(val, {
                    clockFace: 'DailyCounter',
                    countdown: true,
                    showSeconds: true
                });
            }

     

    });
    })
</script>

<%--<script type="text/javascript">
    var clock;

    $(document).ready(function () {

        // Grab the current date
        var currentDate = new Date();

        // Set some date in the future. In this case, it's always Jan 1
        var futureDate = new Date(currentDate.getFullYear(), 10, 27, 1);
 
        // Calculate the difference in seconds between the future and current date
        var diff = futureDate.getTime() / 1000 - currentDate.getTime() / 1000;

        // Instantiate a coutdown FlipClock
        clock = $('.clock').FlipClock(diff, {
            clockFace: 'DailyCounter',
            countdown: true,
            showSeconds: true
        });
    });
	</script>--%>




