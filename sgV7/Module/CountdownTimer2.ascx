<%@ Control Language="C#" AutoEventWireup="true" CodeFile="CountdownTimer2.ascx.cs" Inherits="Module_CountdownTimer2" %>

<style>
    @font-face {
    font-family: Montserrat;
    src: url(/Themes/Public/Fonts/droid/Montserrat-Regular.ttf ) format('truetype')
}
.countdown{
        font-family: Montserrat;
        text-align: center;
        font-size: 24px;
        font-weight: bold;
    }
.timer-txt{
    font-family: Montserrat;
    font-size:13px;
    padding:0 10px 0 5px;
}
</style>



<div class="countdown" id="demo"></div>
 <asp:HiddenField ID="hfServerValue"  ClientIDMode="Static" runat="server" />

<script>
    // Set the date we're counting down to
   // alert($("#hfServerValue").val());
    var countDownDate = new Date($("#hfServerValue").val()).getTime();
  

// Update the count down every 1 second
var x = setInterval(function() {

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
    document.getElementById("demo").innerHTML = days + "<span class='timer-txt'>Days</span>" + hours + "<span class='timer-txt'>Hr</span>"
        + minutes + "<span class='timer-txt'>Min</span>" + seconds + "<span class='timer-txt'>Sec</span>";
    
  // If the count down is over, write some text 
  if (distance < 0) {
    clearInterval(x);
    document.getElementById("demo").innerHTML = "EXPIRED";
  }
}, 1000);
</script>

