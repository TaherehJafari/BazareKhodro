<%@ Control Language="C#" AutoEventWireup="true" CodeFile="SliderwithText.ascx.cs" Inherits="Module_SliderwithText" %>

<%--اسلایدر همراه با متن 
نوشته شده توسط شیران--%>
<style>
  .slideshow-container {
position: relative;
padding-bottom: 26px;
padding-top: 29px;
margin-top:36px;
margin-bottom:10px;
border-top: 1px solid #e8e8df;
border-bottom: 1px solid #e8e8df;
}
    .content {
        max-width: 544px;
    }
.prev,
.next {
  cursor: pointer;
  position: absolute;
  top: 0;
  top: 50%;
  width: auto;
  margin-top: -22px;
  padding: 16px;
  color: white;
  font-weight: bold;
  font-size: 18px;
  transition: 0.6s ease;
  border-radius: 0 3px 3px 0;
}

.next {
  right: 0;
  border-radius: 3px 0 0 3px;
}

.prev:hover,
.next:hover {
  background-color: rgba(0, 0, 0, 0.8);
}

.dot {
 cursor: pointer;
height: 5px;
width: 22px;
margin: 0 2px;
background-color: #bbb;

display: inline-block;
transition: background-color 0.6s ease;
}

.active,
.dot:hover {
  background-color: #717171;
}
    #pause {
   font-size: 17px;
border: solid 1px #8c8c7d;
border-radius: 31px;}
</style>
<div class="slideshow-container container" >
   
            <asp:Repeater ID="rpImage"  runat="server">
                <ItemTemplate>
                 <div class="mySlides">
                      <div class="col-lg-6">
                   <h2 style="text-align: left;"><%# Eval("Title") %></h2>

            </div> 
                     <div class="content">
                   <div class="content-overlay"></div>
                        <a href='<%# Eval("Adress") %>'>
                            <img src='<%#"../Upload/Image/Large/"+ Eval("Image")  %>' class="content-image">
                        </a>
                    </div>
                      </div>
                </ItemTemplate>
            </asp:Repeater>
      
    
 <%-- <div> <a class="prev" onclick="plusSlides(-1)" style="background-color: black;left: -11px;">&#10094;</a>
  <a class="next" onclick="plusSlides(1)"  style="background-color: black;">&#10095;</a>
    </div>--%>

    <div style="text-align: left;padding-left: 44px;" class="container">
        
  <span class="dot" onclick="currentSlide(1)"></span>
  <span class="dot" onclick="currentSlide(2)"></span>
  <span class="dot" onclick="currentSlide(3)"></span>
         <a  type="button" id="pause">&#x23F8;</a>

</div>
</div>

  
     
 

  

 
<%--<script type="text/javascript">
    /* Slideshow JavaScript */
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
        var dots = document.getElementsByClassName("dot");
        if (n > slides.length) { slideIndex = 1 }
        if (n < 1) { slideIndex = slides.length };
        for (i = 0; i < slides.length; i++) {
            slides[i].style.display = "none";
        }
        for (i = 0; i < dots.length; i++) {
            dots[i].classList.remove("active");
        }
        slides[slideIndex - 1].style.display = "block";
        dots[slideIndex - 1].classList.add("active");
    }

/* Slideshow JavaScript */
   </script>--%>
<script type="text/javascript">
    var slideIndex = 0;
    var slides = document.getElementsByClassName("mySlides");
    var interval;
    var pauseButton = document.getElementById("pause");

    showSlides();
    playSlideshow();

    function showSlides() {
        var i;
        for (i = 0; i < slides.length; i++) {
            slides[i].style.display = "none";
        }
        slideIndex++;
        if (slideIndex > slides.length) {
            slideIndex = 1;
        }
        slides[slideIndex - 1].style.display = "block";
    }
    // Manual control 
    function currentSlide(no) {
        var i;
        for (i = 0; i < slides.length; i++) {
            slides[i].style.display = "none";
        }
        slideIndex = no;
        slides[no - 1].style.display = "block";
    }

    function plusSlides(n) {
        var newslideIndex = slideIndex + n;
        if (newslideIndex < 4 && newslideIndex > 0) {
            currentSlide(newslideIndex);
        }
    }
    // Pause

    var playing = true;

    function pauseSlideshow() {
        var pauseButton = document.getElementById("pause");
        pauseButton.innerHTML = "&#9656;";
        playing = false;
        clearInterval(interval);
    }

    function playSlideshow() {
        pauseButton.innerHTML = "&#x23F8;";
        playing = true;
        interval = setInterval(showSlides, 5000);
    }

    pauseButton.onclick = function () {
        if (playing) {
            pauseSlideshow();
        } else {
            playSlideshow();
        }
    };</script>


