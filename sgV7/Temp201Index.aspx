
<%@ Page Title="" Language="C#" MasterPageFile="~/Temp201Master.master" AutoEventWireup="true" CodeFile="Temp201Index.aspx.cs" Inherits="Temp201Index" %>
<%@ Register Src="~/Module/Image.ascx" TagPrefix="uc1" TagName="Image" %>
<%@ Register Src="~/Module/Box.ascx" TagPrefix="Box" TagName="Box" %>
<%@ Register Src="~/Module/Info.ascx" TagPrefix="Info" TagName="Info" %>
<%@ Register Src="~/Module/SliderwithText.ascx" TagPrefix="Box" TagName="SliderwithText" %>
<%@ Register Src="~/Module/NewsTitle.ascx" TagPrefix="Box" TagName="NewsTitle" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <link href="Themes/slider/nivo-slider/css/nivo-slider.css" rel="stylesheet" />
    <script src='Themes/slider/nivo-slider/scripts/jquery.nivo.slider.js' type="text/javascript"></script>
    <link href="Themes/slider/nivo-slider/default/default.css" rel="stylesheet" />
    <link href="Themes/Temp201/css/effect.css" rel="stylesheet" />
    <link href="Themes/Temp200/css/lightslider.min.css" rel="stylesheet" />
    <script src='<%= ResolveUrl("Themes/Temp200/scripts/lightslider.js")%>' type="text/javascript"></script>

  <style>
   
      .block-img-product {
      padding-top: 57px !important;
      }
      .product-link {
    background-color: white !important;
    box-shadow:unset!important;
      }
      .sortby1 {
      }
.boxmatn{
padding: 8px !important;
padding-right: 8px !important;
}
      @media screen and (max-width: 320px) {
    .nivo-caption{
        font-size:15px !important;
    }
    a{color:black !important;}
   
}
img.content-image:hover, .imgWrap:hover img {

    display: inline-block;

    opacity: 0.4;
}
  </style>
 
       <style>
.nivo-caption{
width: 100%;
font-size: 20px;
padding:10px;
text-align:center;
margin: auto;
}

           .details {
           display: none!important;} 
.wrapper{ font-family: 'W_yekan';}
.panel-primary>.panel-heading {
 background-color: #36c9bf!important;
 border-color:#36c9bf!important;
}
		  .Menutree ul.nav li.current > a .lbl  {
 background-color: #36c9bf!important;
}</style>
 
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div>
        <div class=" col-md-10 col-md-offset-1 col-sm-12 col-xs-12 slider-home noPad">
        <div class="slider-wrapper theme-default">
            <div id="slider" class="nivoSlider sld" style="box-shadow: none;">
                <uc1:Image runat="server" ID="Image" PublicId="1" />
              
            </div>

        </div>
    </div>
    </div>
<%-- <div class="container">
            <Info:Info runat="server" ID="Info1" PublicId="13" />
        </div>--%>
 
     <div class="container" style="display:none">
        <div class="row">
            <asp:Repeater ID="rpImage" runat="server">
                <ItemTemplate>
                      <div class="col-md-3 col-sm-12 col-xs-12" style="text-align:center">
                                     <a class="text-img"><h4>  <%#Eval("Title")%></h4>
                            </a>
                          <div class="imgWrap">
                          
         
                          
                        <asp:HyperLink ID="HyperLink1" runat="server" NavigateUrl='<%#Eval("Adress") %>'>
                            <asp:Image   class="content-image" ID="Image1" runat="server" ToolTip=' <%#Eval("Title")%>' ImageUrl='<%#"~/Upload/Image/Large/"+ Eval("Image") %>' AlternateText='<%#Eval("Title") %>' ></asp:Image>
                         
                        </asp:HyperLink>
						      
                    </div>
                          </div>
                </ItemTemplate>
            </asp:Repeater>
      </div>
    </div>
  
  
            <Info:Info runat="server" ID="Info2" PublicId="8" />
      
      <div class="" style="margin-bottom:20px;text-align:left">
            <Info:Info runat="server" ID="Info1" PublicId="34" />
        </div>
		
      
			 <script>
                 $(window).load(function () {

                     $('.sld').nivoSlider();

                 });


    </script>
   
</asp:Content>