<%@ Control Language="C#" AutoEventWireup="true" CodeFile="ProductOffTimer1.ascx.cs" Inherits="Module_ProductOffTimer1" %>
<link href='<%=ResolveUrl("../Themes/Public/shop/css/easyui1.css")%>' rel="stylesheet" />
<script src='<%= ResolveUrl("../Themes/Public/shop/js/jquery.easyui1.min.js")%>' type="text/javascript"></script>

<style>.panel-body {
    padding: 8px !important;
}



/* Slideshow container */
.slideshow-container {
  max-width: 1000px;
  position: relative;
  margin: auto;
}

/* Next & previous buttons */
.prev1, .next1 {
  cursor: pointer;
  position: absolute;
  top: 50%;
  width: auto;
  padding: 16px;
  margin-top: -22px;
  color: white;
  font-weight: bold;
  font-size: 18px;
  transition: 0.6s ease;
  border-radius: 0 3px 3px 0;
  user-select: none;
  right: 93%;
}

.tab-image img{margin-top: 53px;}
.tabinner-right{
height:autopx !important;}
/* Position the "next button" to the right */
.next1 {
  right: 0;
  border-radius: 3px 0 0 3px;
}
.prodect-title{
 margin-top: 51px;
}
.off-percent .product_details{
top:0px !important;}
.tabinner-center{height: auto !important;}
/* On hover, add a black background color with a little bit see-through */
.prev1:hover, .next1:hover {
  background-color: rgba(0,0,0,0.8);
}

/* Caption text */
.text {
  color: #f2f2f2;
  font-size: 15px;
  padding: 8px 12px;
  position: absolute;
  bottom: 8px;
  width: 100%;
  text-align: center;
}

/* Number text (1/3 etc) */
.numbertext {
  color: #f2f2f2;
  font-size: 12px;
  padding: 8px 12px;
  position: absolute;
  top: 0;
}

/* The dots/bullets/indicators */
.dot {
  cursor: pointer;
  height: 15px;
  width: 15px;
  margin: 0 2px;
  background-color: #bbb;
  border-radius: 50%;
  display: inline-block;
  transition: background-color 0.6s ease;
}

.active, .dot:hover {

}

/* Fading animation */
.fade {
  -webkit-animation-name: fade;
  -webkit-animation-duration: 1.5s;
  animation-name: fade;
  animation-duration: 1.5s;
}

@-webkit-keyframes fade {
  from {opacity: .4} 
  to {opacity: 1}
}

@keyframes fade {
  from {opacity: .4} 
  to {opacity: 1}
}

/* On smaller screens, decrease text size */
@media only screen and (max-width: 300px) {
  .prev1, .next1,.text {font-size: 11px}
}
@media(max-width:992px){
.tabinner-center{height:auto!important}
.tabinner-right{height:auto!important}
}
@meida(max-width:1203px){
.panel{
height:387px!important}}
</style>
<div class="tabtimer col-md-12 col-lg-12 col-xs-12 col-sm-12  noPad" runat="server" id="TimerDiv">
    <div class="loadslider" style="width: 100%;"></div>
    <div id="tt" class="rpt slideshow-container col-md-12 noPad">
        <asp:Repeater ID="repListProduct" runat="server" OnItemDataBound="repListProduct_ItemDataBound">
            <ItemTemplate>
                <div runat="server" class="product " id="product" title='<%# Eval("Title").ToString()!=""?Eval("Title"):Eval("ProductOffTitle") %>'>
                    <div >
                        <div class="col-md-12 col-lg-12 col-xs-12 col-sm-12  noPad">
						<div class="tabinner-center col-md-5 col-lg-5 col-sm-5 col-xs-12">
                        <div style='<%#Eval("Image").ToString()==""?"display:none": "display:block" %>' class="tab-image">
                            <asp:HyperLink runat="server" ID="hfImg">
                                <asp:Image ID="Image1" CssClass="img-responsive" runat="server" ImageUrl='<%# (Eval("Image").ToString().ToLower().StartsWith("http")) ? Eval("Image") : ("~/Upload/Image/large/"+ Eval("Image")) %>' />
                            </asp:HyperLink>
                        </div>
                    </div>
                            <div class="tabinner-right col-md-7 col-lg-7 col-sm-7 col-xs-12">
                                <div class="prodect-title"><%# Eval("ProductOffTitle") %> </div>
                                <div class=" offprice center-block">
                                    <div class="off-percent firstoff" style='<%#Eval("SplitPrice").ToString()==""?"display:none": "display:inline-block"%>'>
                                        <span style='text-decoration: line-through' class="product_details"><%# Eval("SplitPrice") %> <%# Eval("PriceType") %> </span>
                                    </div>
                                    <div class="off-percent secondoff" style='<%#Eval("SplitPrice").ToString()==""?"display:none": "display:inline-block" %>'>
                                        <span class="product_details"><%# Eval("OffPrice").ToString()=="0" ? Eval("SplitPrice") : Eval("NewPrice") %> <%# Eval("PriceType") %> </span>
                                    </div>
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
                                <div style='<%#(!String.IsNullOrEmpty(Eval("ProductCount").ToString())&&Convert.ToInt32(Eval("ProductCount"))<=0)?"display:block": "display:none" %>'>
                                    <%=Resources.Resource.EndOfDiscount %>
                                </div>
								    <div class="tabinner-left col-md-12 col-xs-12">
                        <div class="tab-title2"><%# Eval("Title") %> </div>
                        <div class="Summery">
                            <asp:HyperLink runat="server" ID="Url"> 
                                 <%# Eval("Summery") %>
                            </asp:HyperLink>
                        </div>
                    </div>
                            </div>
                        
                        </div>
                    
                    <%--    <div class="categories_detailsAll">--%>
                    
                    </div>
                    <%--</a>--%>
                </div>

            </ItemTemplate>
        </asp:Repeater>
		
    </div>
	<a class="next1" onclick="plusSlides(1)">&#10095;</a>
	<a class="prev1" onclick="plusSlides(-1)">&#10094;</a>

</div>

<script type="text/javascript">
    $("#tt").tabs({

    });


    var index = 0;
    var t = $('#tt');
    var tabs = t.tabs('tabs');
    setInterval(function () {
        $("#tt").tabs('select', tabs[index].panel('options').title);
        index++;
        if (index >= tabs.length) {
            index = 0;
        }
    }, 5000);



    $('.tabtimer img').show();
    $(".loadslider").hide();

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
    $(".panel").addClass("mySlides");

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
    var slideIndex = 1;
    showSlides(slideIndex);

    function plusSlides(n) {
        showSlides(slideIndex += n);
    }

    function currentSlide(n) {
        showSlides(slideIndex = n);
    }

    function showSlides(n) {
        var i;
        var slides = document.getElementsByClassName("mySlides");
        var slides = document.getElementsByClassName("mySlides");
        var dots = document.getElementsByClassName("dot");
        if (n > slides.length) { slideIndex = 1 }
        if (n < 1) { slideIndex = slides.length }
        for (i = 0; i < slides.length; i++) {
            slides[i].style.display = "none";
        }
        for (i = 0; i < dots.length; i++) {
            dots[i].className = dots[i].className.replace(" active", "");
        }
        slides[slideIndex - 1].style.display = "block";
        dots[slideIndex - 1].className += " active";
    }

</script>
















