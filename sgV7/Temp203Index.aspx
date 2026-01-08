<%@ Page Title="" Language="C#" MasterPageFile="~/Temp203Master.master" AutoEventWireup="true" CodeFile="Temp203Index.aspx.cs" Inherits="Temp203Index" %>



<%@ Register Src="~/Module/Info.ascx" TagPrefix="Info" TagName="Info" %>
<%@ Register Src="~/Module/Image.ascx" TagName="Image" TagPrefix="Image" %>
<%@ Register Src="~/Module/Box.ascx" TagName="Box" TagPrefix="Box" %>
<%@ Register Src="~/Module/SpecialNews.ascx" TagName="SpecialNews" TagPrefix="SpecialNews" %>
<%@ Register Src="~/Module/Menu.ascx" TagName="Menu" TagPrefix="Menu" %>

<%@ Register Src="~/Module/FBRender.ascx" TagName="FBRender" TagPrefix="FBRender" %>
<%@ Register Src="~/Module/ImageSmallTitl2.ascx" TagPrefix="Box" TagName="ImageSmallTitl2" %>
<%@ Register Src="~/Module/SliderwithText.ascx" TagPrefix="Box" TagName="SliderwithText" %>
      <%@ Register Src="~/Module/BannerFulWith.ascx" TagName="BannerFulWith" TagPrefix="BannerFulWith" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">

      <link href="Themes/slider/nivo-slider/css/nivo-slider.css" rel="stylesheet" />
   
	 <link href="Themes/slider/nivo-slider/default/default.css" rel="stylesheet" />
<script src='<%= ResolveUrl("Themes/slider/nivo-slider/scripts/jquery.nivo.slider.js")%>' type="text/javascript"></script>
    <script src='<%= ResolveUrl("Themes/Public/animate/js/wow.min.js")%>' type="text/javascript"></script>
	
    
     <!--second-c-end-->
 
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
         
   

          
              
    <div class="col-md-12 col-sm-12 col-xs-12 slider-home noPad">
        <div class="slider-wrapper theme-default">
        <div class="slider">
           <div class="large-device" oncontextmenu="return false;">
        <BannerFulWith:BannerFulWith runat="server" PublicId="1" />
    </div>
    <div class="small-device">
        <BannerFulWith:BannerFulWith runat="server" ID="BannerFulWith" PublicId="3"/>
    </div> 
        </div>
  </div>
  </div>



	
        <div class="allservices" >

     <div class="container services">
        <div class="">

            <div class="articles">
                <div class="row-fluid" >
               <div class="span2" style="height: 428px;"></div>    
           <div class="container">

               <Box:ImageSmallTitl2 runat="server" ID="ImageSmallTitl2" PublicId="4"/>

           
           </div>
                    </div>          
            </div>
        </div>
    </div>
            </div>
     <!--second-c-end-->

       


        <!--last-c-start-->
      

     <div class="">
        <div class="">

            <div class="col-lg-12 col-xs-12" style="    background-color: #0e1959;
    border-radius: 8px;
    padding: 25px;    margin-bottom: 5%;display: inline-block;">
              
       
                   
                    
                   
					

                       
                   
                         <Info:Info runat="server" ID="Info2" PublicId="13" />

                   
           
                  
             
         

        </div>

    </div>
            </div>
     <!--last-c-end-->


    </div>
	
   <script>(new WOW).init();</script>
    <script>
        $(window).load(function () {
            if ($('.sld img').length > 0) {
                $('.sld').nivoSlider();
            }
        });
    </script>
    <script type="text/javascript">

</script>
   
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceHolder3" runat="Server">
</asp:Content>


