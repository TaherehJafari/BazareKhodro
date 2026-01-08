<%@ Control Language="C#" AutoEventWireup="true" CodeFile="ContentSharing.ascx.cs" Inherits="Module_ContentSharing" %>
<link href='<%=ResolveUrl("../Themes/ModuleCss/ContentSharing.css")%>' rel="stylesheet" />

<%--<script src="http://static.ak.fbcdn.net/connect.php/js/FB.Share" type="text/javascript"></script>
<script src="http://static.ak.connect.facebook.com/js/api_lib/v0.4/FeatureLoader.js.php" type="text/javascript"></script>--%>

<%--<a class="fab fa-facebook-f font-hover face" title="<%=Resources.Resource.ShareOnFacebook %>"  id="<%="aFaceBook"+ IdItem %>"  onclick="OpenPopup(1)" target="_blank" data-track=""></a>--%>

<%--onclick="ShareItem(this,<%=ShareInfo %>)"--%>
<%--<a class="fab fa-twitter font-hover twit" title="<%=Resources.Resource.ShareOnTwitter %>"  id="<%="aTwitter"+ IdItem %>"  onclick="OpenPopup(4)"    target="_blank" data-track=""></a>--%>

<a class="fab fa-google-plus-g font-hover gogle"   id="<%="aGooglePlus"+ IdItem %>"  title="<%=Resources.Resource.ShareOnGooglePlus %>"  onclick="OpenPopup(2,'<%=ShareInfo %>')"    target="_blank" data-track=""></a>

<a class="fab fa-telegram-plane font-hover tlgram"   id="<%="aTelegram"+ IdItem %>"  title="<%=Resources.Resource.ShareOnTelegram %>"  onclick="OpenPopup(3,'<%=ShareInfo %>')"  target="_blank" data-track=""></a>
<script>

 <%-- var URL = "";
    var hv = "<%=ShareInfo%>";
  
    if (hv.length > 0)
        URL = hv;
    else
        URL = window.location.href;

    var hName = url_domain();
   
    if (hv.length > 0)
        URL = hName + hv;--%>
    
    function OpenPopup(type, ShareId) {
        //alert(ShareId)
        var Url2 = url_domain() + ShareId;
        //alert(Url2)
        //var URL = "";
        //var hv = ShareId
        
        //if (hv.length > 0)
        //    URL = hv;
        //else
        //    URL = window.location.href;

        //var hName = url_domain();

        //if (hv.length > 0)
        //    URL = hName + hv;

        //alert(URL)
        switch (type) {
           <%-- case 1:
                popupwindowAtCenter("https://www.facebook.com/sharer.php?u=" + encodeURIComponent(URL), '<%=Resources.Resource.ShareOnFacebook %>', 600, 600);

                    break;--%>
                case 2:
                popupwindowAtCenter("https://plus.google.com/share?url=" + encodeURIComponent(Url2), '<%=Resources.Resource.ShareOnGooglePlus %>', 600, 600);

                    break;
                case 3:
               
                popupwindowAtCenter("https://t.me/share/url?url=" + encodeURIComponent(Url2), '<%=Resources.Resource.ShareOnTelegram %>', 600, 600);
                    break;
               <%-- case 4:
                popupwindowAtCenter("https://twitter.com/intent/tweet?&via=" + hName + "&related=" + hName + "&text=" + encodeURIComponent(URL), '<%=Resources.Resource.ShareOnTwitter %>', 600, 600);
                break;--%>
            }

            return false;
        }
    $(document).ready(function () {

 
   <%--     
       $("<%="#aTwitter"+IdItem%>").attr("href", "https://twitter.com/intent/tweet?&via=" + hName + "&related=" + hName + "&text=" + encodeURIComponent(URL));

       $("<%="#aGooglePlus"+IdItem%>").attr("href", "https://plus.google.com/share?url=" + encodeURIComponent(URL));

        $("<%="#aFaceBook"+IdItem%>").attr("href", "https://www.facebook.com/sharer.php?u=" + encodeURIComponent(URL));

        $("<%="#aTelegram"+IdItem%>").attr("href", "https://t.me/share/url?url=" + encodeURIComponent(URL));--%>

    });

    function url_domain() {
        //var a = document.createElement('a');
        //a.href = data;
        //return a.hostname;
        var protocol = location.protocol;
        var slashes = protocol.concat("//");
        var host = slashes.concat(window.location.hostname);
        return host;
    }

    function popupwindowAtCenter(n, t, i, r) {
        var u = screen.width / 2 - i / 2, f = screen.height / 2 - r / 2;
        var URL = window.location.href;
        return window.open(n , t, "toolbar=no, location=no, directories=no, status=no, menubar=no, scrollbars=yes, resizable=yes, copyhistory=no, width=" + i + ", height=" + r + ", top=" + f + ", left=" + u)
    }
   

</script>
