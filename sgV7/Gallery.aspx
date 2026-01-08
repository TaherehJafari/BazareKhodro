<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Gallery.aspx.cs" Inherits="Gallery" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
     <link href='<%=ResolveUrl("Themes/Gallery/skins/tn3/tn3.css")%>' rel="stylesheet" /> 
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder2" Runat="Server">

    <asp:PlaceHolder ID="PlcImage" runat="server">
         <div class="menuouter">
    <div class="menuinner">
        <div class="menuinnercontent">
  <div class="menu_cont">
    <div id="content">
    <div class="mygallery" style="direction:rtl">
	<div class="tn3 album">
	  
	    <ol>
            <asp:Repeater ID="RpImage"  runat="server">

<ItemTemplate>

    		<li>
		    <h4><%#Eval("Title")%></h4>
		    <div class="tn3 description"><%#Eval("Description")%></div>
		    <a  runat="server" id="hhj"  href='<%#"~/Upload/Image/Large/"+ Eval("Image") %>'>
			<img runat="server" id="hh" title='<%#Eval("Title")%>' src='<%#"~/Upload/Image/Small/"+ Eval("Image") %>'/>
		    </a>
		</li>
</ItemTemplate>

</asp:Repeater>

	    </ol>
	</div>
    </div>
  </div>
</div>
        <script type="text/javascript" src='<%=ResolveUrl("Themes/Gallery/js/jquery.min.js")%>'></script>
    <script type="text/javascript" src='<%=ResolveUrl("Themes/Gallery/js/jquery.tn3lite.min.js")%>'></script>
	<script type="text/javascript">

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
	                    partDirection: "right"
	                }]
	            }
	        });
	    


	</script>


        </div></div>
             </div>

</asp:PlaceHolder>


      

</asp:Content>

