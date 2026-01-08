<%@ Page Language="C#" AutoEventWireup="true" CodeFile="test-timer.aspx.cs" Inherits="test_timer" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <link href="Themes/Public/ProductOfTimer/css/style.css" rel="stylesheet" />
    <link href="Themes/Public/ProductOfTimer/css/slidorion.css" rel="stylesheet" />
    <style>
        #slider {
            background: url(../img/cool-bg.jpg) center center no-repeat !important;
        }

        .slide {
            background: transparent !important;
            color: #fff;
        }

            .slide .content {
                padding: 15px 20px;
                font-family: 'Yanone Kaffeesatz', sans-serif;
                font-weight: bold;
            }

                .slide .content h1 {
                    text-align: left;
                    font-size: 60px;
                }

            .slide .sub {
                text-align: right;
            }
    </style>
    <title></title>
    <script src="Themes/Public/ProductOfTimer/js/jquery.js"></script>
    <script src="Themes/Public/ProductOfTimer/js/jquery.easing.js"></script>
    <script src="Themes/Public/ProductOfTimer/js/jquery.slidorion.js"></script>

</head>
<body>
    <form id="form1" runat="server">
        <div runat="server" id="TimerDiv">

            <div id="slidorion" class="slidorion">
                <asp:Repeater ID="repListProduct" runat="server" OnItemDataBound="repListProduct_ItemDataBound">
                    <ItemTemplate>
                        <div runat="server" class="product" id="product" title='<%# Eval("Title").ToString()!=""?Eval("Title"):Eval("ProductOffTitle") %>'>
                            <div class="slider">
                                <div class="slide" style='<%#Eval("Image").ToString()==""?"display:none": "display:block" %>'>
                                    <asp:HyperLink runat="server" ID="hfImg">
                                        <asp:Image ID="Image1" CssClass="img-responsive" runat="server" ImageUrl='<%#"~/Upload/Image/Small/"+ Eval("Image") %>' />
                                    </asp:HyperLink>
                                </div>
                            </div>

                            <div class="accordion">
                                <div class="header"><%# Eval("Title") %> </div>
                                <div class="content">
                                    <div class="prodect-title"><%# Eval("ProductOffTitle") %> </div>
                                    <div class=" offprice center-block">
                                        <div class="off-percent firstoff" style='<%#Eval("SplitPrice").ToString()==""?"display:none": "display:inline-block"%>'>
                                            <span style='text-decoration: line-through' class="product_details"><%# Eval("SplitPrice") %> <%# Eval("PriceType") %> </span>
                                        </div>
                                        <div class="off-percent secondoff" style='<%#Eval("SplitPrice").ToString()==""?"display:none": "display:inline-block" %>'>
                                            <span class="product_details"><%# Eval("OffPrice").ToString()=="0" ? Eval("SplitPrice") : Eval("NewPrice") %> <%# Eval("PriceType") %> </span>
                                        </div>
                                    </div>
                                    <div class="Summery">
                                        <asp:HyperLink runat="server" ID="Url"> 
                                 <%# Eval("Summery") %>
                                        </asp:HyperLink>
                                    </div>
                                    <div class="Timer" style='<%#(!String.IsNullOrEmpty(Eval("ProductCount").ToString())&&Convert.ToInt32(Eval("ProductCount"))<=0)?"display:none": "display:block" %>'>
                                        <div runat="server" id="dvcountdown" class="countdown">
                                            <p class="days">00</p>
                                            <p class="timeRefDays"><%=Resources.Resource.days %> </p>
                                            <p class="seconds">00</p>
                                            <p class="timeRefMinutes">:</p>
                                            <p class="minutes">00</p>
                                            <p class="timeRefHours">:</p>
                                            <p class="hours">00</p>
                                        </div>
                                        <asp:Label runat="server" ID="lblBaseTime" Style="display: none;" Text='<%# Eval("secondDiff")  %>'></asp:Label>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </ItemTemplate>
                </asp:Repeater>
            </div>
        </div>
    </form>
    <script>
        $(function () {
            $('#slidorion').slidorion({
                interval: 5000,
                effect: 'slideRandom'
            });
        });
	</script>
    <script type="text/javascript">
        (function (e) {
            e.fn.countdown = function (t, n) {

                function i() {
                    //debugger;

                    r.second--;

                    seconds = r.second;
                    if (seconds <= 0) {
                        var a = document.getElementById(r.divid);
                        // alert(a);
                        $(a).css("display", "none");
                        n.call(this);
                        clearInterval(interval);
                    }
                    days = Math.floor(seconds / 86400);
                    seconds -= days * 60 * 60 * 24;
                    hours = Math.floor(seconds / 3600);
                    seconds -= hours * 60 * 60;
                    minutes = Math.floor(seconds / 60);
                    seconds -= minutes * 60;
                    days == 1 ? thisEl.find(".timeRefDays").text("روز   و  ") : thisEl.find(".timeRefDays").text("روز   و  ");
                    hours == 1 ? thisEl.find(".timeRefHours").text(":") : thisEl.find(".timeRefHours").text(":");
                    //minutes == 1 ? thisEl.find(".timeRefMinutes").text(":") : thisEl.find(".timeRefMinutes").text(":");
                    //seconds == 1 ? thisEl.find(".timeRefSeconds").text(":") : thisEl.find(".timeRefSeconds").text(":");
                    if (r["format"] == "on") {
                        days = String(days).length >= 2 ? days : "0" + days;
                        hours = String(hours).length >= 2 ? hours : "0" + hours;
                        minutes = String(minutes).length >= 2 ? minutes : "0" + minutes;
                        seconds = String(seconds).length >= 2 ? seconds : "0" + seconds
                    }
                    if (!isNaN(r.second)) {
                        thisEl.find(".days").text(days);
                        thisEl.find(".hours").text(hours);
                        thisEl.find(".minutes").text(minutes);
                        thisEl.find(".seconds").text(seconds)
                    }
                    //else
                    //{
                    //    alert("Invalid date. Example: 30 Tuesday 2013 15:50:00");
                    //    clearInterval(interval)
                    //}
                }
                var thisEl = e(this);
                var r = {
                    second: null,
                    format: null,
                    divid: null

                };
                t && e.extend(r, t);
                i();
                interval = setInterval(i, 1e3)
            }
        })(jQuery);


        $('.rpt .Timer div:nth-child(1)').each(myFunction);

        function myFunction() {
            // alert($(this).next().attr('id'));
            $(this).countdown({
                second: $(this).next().text(),// $(this).next().text(),// $(".BaseTime").text(), // Change this to your desired date to countdown to   "18 Jan 2016 00:00:00"
                //nowdate:$(this).next().next().text(),
                divid: $(this).parents(".product").attr('id'),
                format: "on"
            });
        }

    </script>
</body>
</html>
