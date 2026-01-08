<%@ Control Language="C#" AutoEventWireup="true" CodeFile="CountdownTimer.ascx.cs" Inherits="Module_CountdownTimer" %>
<%--<style>
    @font-face {
    font-family: Montserrat;
    src: url(/Themes/Public/Fonts/droid/Montserrat-Regular.ttf ) format('truetype')
}
.countdown{
        font-family: Montserrat;
        text-align: center;
        font-size: 12px;
        font-weight: bold;
    }
.timer-txt{
    font-family: Montserrat;
    font-size:13px;
    padding:0 10px 0 5px;
}
</style>--%>


<asp:Literal ID="ltScript" runat="server" Visible="false" ></asp:Literal>

<%--<div class="countdown"  id=<%="demo"+IdPrefix %>  data-sdate='<%=StartDate.ToString("MMM dd, yyyy HH:mm:ss", System.Globalization.CultureInfo.InvariantCulture) %>'></div>--%>
<div class="countdown"  id=<%="demo"+IdPrefix %>  data-sdate='<%=StartDate %>'></div>


<%--<script>
   
    $(document).ready(function () {
       
        $('div.countdown').each(function (i, d) {
            var startdate = $(d).data('sdate');
            var countDownDate;
            var item;

            countDownDate = new Date(startdate).getTime();
            item = d.id;
            var x = setInterval(function () {

                // Get today's date and time
                var now = new Date().getTime();

                // Find the distance between now and the count down date
                var distance = countDownDate - now;

                // Time calculations for days, hours, minutes and seconds
                var days = Math.floor(distance / (1000 * 60 * 60 * 24));
                var hours = Math.floor((distance % (1000 * 60 * 60 * 24)) / (1000 * 60 * 60));
                var minutes = Math.floor((distance % (1000 * 60 * 60)) / (1000 * 60));
                var seconds = Math.floor((distance % (1000 * 60)) / 1000);

                // Output the result in an element with id="demo"
                document.getElementById(item).innerHTML = days + "<span class='timer-txt'>Days</span>" + hours + "<span class='timer-txt'>Hr</span>"
                    + minutes + "<span class='timer-txt'>Min</span>" + seconds + "<span class='timer-txt'>Sec</span>";



                // If the count down is over, write some text 
                if (distance < 0) {
                    clearInterval(x);
                    document.getElementById("demo").innerHTML = "EXPIRED";
                }
            }, 1000);
           
        });
    });

  
    

</script>--%>



