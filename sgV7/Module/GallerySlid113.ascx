<%@ Control Language="C#" AutoEventWireup="true" CodeFile="GallerySlid113.ascx.cs" Inherits="Module_GallerySlid113" %>

<%--نمایش گالری تصاویر به صورت اسلایدی است --%>
<asp:PlaceHolder ID="PlcImage" runat="server">

	
    <div class="col-md-3 noPad left-ps">

        <asp:Label ID="lblDescription" runat="server" Text=""></asp:Label>

    </div>
    <div id="content" class="col-md-9 right-ps">
       <div class="icon-center">
            <img src="../Themes/Public/Gallery/skins/tn3/Untitled-1.png" class="tt" />
        </div>
        <div class="mygallery col-md-12">
            <asp:Repeater ID="RpImage" runat="server">
                <ItemTemplate>
                    <h4><%#Eval("Title")%></h4>
                    <div class="tn3 description"><%#Eval("Description")%></div>
                    <a runat="server" id="hhj" href='<%# (Eval("Image").ToString().ToLower().StartsWith("http")) ? Eval("Image") : ("~/Upload/Image/Large/"+ Eval("Image")) %>'>
                        <img runat="server" Class="img-responsive" id="hh" title='<%#Eval("Title")%>' src='<%# (Eval("Image").ToString().ToLower().StartsWith("http")) ? Eval("Image") : ("~/Upload/Image/large/"+ Eval("Image")) %>' />
                    </a>
                </ItemTemplate>
            </asp:Repeater>
        </div>
    </div>
	 <style>
        .tn3-image-in {
            width: 100% !important;
        }
        .tn3-full-image img{
            width:initial !important;
            display:block;
            margin:0 auto;
			float: initial;
			    height: 100% !important;
				z-index:1000;
				max-width:100%;
        }
        .tn3-full-image{
            width:100% !important;
            left:0 !important;
			background:#ddd;
			height:100% !important
        }
        .tn3-thumb img, .tn3-thumb {
            width: 100px !important;
			height:86px;
        }

       .tn3-thumbs {
            height: 90px;
            background-image: none;
             position:absolute;         
			 
			 padding:4px 15px;
        }

        .tn3-fullscreen, .tn3-next-page, .tn3-prev-page, .tn3-play, .tn3-controls-bg, .tn3-text-bg {
            display: none;
        }

        .tn3-gallery {
            height:auto;
            background:#ddd !important;
			
        }       
        .tn3-image{
            background:none!important;
        }
        .tt {
            /*position: absolute;
            z-index: 10000;
            top: 226px;
            right: 46%;*/
            display:none;
            cursor: pointer;
            position: relative;
            margin: 0 auto;
            vertical-align: middle;
            top: 50%;
        }

        .icon-center {
            position: absolute;
            left: 37.1%;
			width: 26%;
			height: 25%;
			z-index: 1;
			top: 34%;
			text-align: center;
        }

        .icon-center:hover .tt {
            display: block;
            
        }
        @media(max-width:768px) {
            .tn3-next,.tn3-prev{
                opacity:1 !important;
                display: block !important;
            }
			
            .icon-center,.tt{
                visibility:hidden !important;
            }
            .tn3-image{
                min-height:250px !important;
				height:auto !important;
            }
			.mygallery,.tn3-gallery{
				padding:0;
			}
			.tn3-full-image img{
				width:100% !important;
			}
			
			#content{
				padding:0;
			}
        }
		
    </style>
 
	<script type="text/javascript" src='<%=ResolveUrl("~/Themes/Public/Gallery/js/jquery.min.js")%>'></script>
     <script src='<%= ResolveUrl("~/Themes/Public/scripts-main/jquery.tn3lite.min.js")%>' type="text/javascript"></script>

	 
    <script type="text/javascript">
        $(document).ready(function () {
            $('.tn3-thumbs').hide();
            $('.tt').click(function () {
                $('.tn3-thumbs').toggle();
            });
            /*$('.tn3-thumb').click(function () {
                $('.tn3-thumbs').hide();
            });*/

        });
    </script>
	
  <script type="text/javascript">
      var windowWidth = $(window).width();
      if (windowWidth > 1024) {

          $(document).ready(function () {
              $('.tn3-gallery').css('float', 'none');
          });

          //Thumbnailer.config.shaderOpacity = 1;
          var tn1 = $('.mygallery').tn3({
              skinDir: "skins",
              imageClick: "fullscreen",
              image: {
                  maxZoom: 1.5,
                  crop: true,
                  clickEvent: "dblclick",
                  transitions: [{
                      type: "blinds"
                  }, {
                      type: "grid"
                  }, {
                      type: "grid",
                      duration: 360,
                      easing: "easeInQuad",
                      gridX: 1,
                      gridY: 8,
                      // flat, diagonal, circle, random
                      sort: "random",
                      sortReverse: false,
                      diagonalStart: "bl",
                      // fade, scale
                      method: "scale",
                      partDuration: 360,
                      partEasing: "easeOutSine",
                      partDirection: "left"
                  }]
              }
          });


      }
	</script> 
	 <script type="text/javascript">
	     $(window).resize(function () { location.reload(); });
	 </script> 
	 
	 
	<script type="text/javascript"> // RELOADS WEBPAGE WHEN MOBILE ORIENTATION CHANGES  
	    window.onorientationchange = function () {
	        var orientation = window.orientation;
	        switch (orientation) {
	            case 0:
	            case 90:
	            case -90: window.location.reload();
	                break;
	        }
	    };
	</script>
   
	
</asp:PlaceHolder>








