<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Index.aspx.cs" Inherits="Index" %>
<%@ Register Src="~/Module/Image.ascx" TagName="Image" TagPrefix="Image" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
  <title></title>
 <%--   <script src='<%= ResolveUrl("Themes/Public/Paging/js/jquery.min.js")%>' type="text/javascript"></script>--%>

    <link  src='<%= ResolveUrl("~/Themes/Public/Language/css/styleLanguage.css")%>' rel="stylesheet" />

     <script src='<%= ResolveUrl("~/Themes/Public/Language/js/jquery-1.8.3.js")%>' type="text/javascript"></script>
     <script src='<%= ResolveUrl("~/Themes/Public/Language/js/jquery.easing.min.js")%>' type="text/javascript"></script>
     <script src='<%= ResolveUrl("~/Themes/Public/Language/js/Language.js")%>' type="text/javascript"></script>
</head>
<body>
    <form id="form1" runat="server">
             <div id="master">

                <div class="iAmTest">
                    <Image:Image runat="server" ID="Image1" PublicId="3" />


        </div>
</div>
     
        <div id="contactslideArb">
            <div class="callout-right">
                <div class="collLng" id="collLngArb" > <a href="#">  
                    <span id="Sadra">صدرا</span> 
                    <span id="SadraArb">العربیة</span> 
 </a></div>
                  
            </div>
        </div>

       <div id="contactslideEng">
            <div class="callout-right">
                <div class="collLng" id="collLngEng"> <a href="#">

                     <span id="Polymer">Polymer</span> 
                    <span id="PolymerEng">English</span>

                </a></div>
                  
            </div>
        </div>

           <div id="contactslideIran">
            <div class="callout-right">
                <div class="collLng" id="collLngIran"> <a href="#">
                     <span id="Spadana">اسپادانا</span> 
                    <span id="Spadanaprs">فارسی</span> 
          </a></div>
                  
            </div>
        </div>

    </form>
</body>
</html>
