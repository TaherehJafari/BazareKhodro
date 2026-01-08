using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Module_GenerateShareLink : System.Web.UI.UserControl
{
    protected void Page_Load(object sender, EventArgs e)
    {

    }

    protected void btnCodeGenerator_Click(object sender, EventArgs e)
    {
        string strHeader = @"<script src='http://static.ak.fbcdn.net/connect.php/js/FB.Share' type='text/javascript'></script><script src='http://static.ak.connect.facebook.com/js/api_lib/v0.4/FeatureLoader.js.php' type = 'text/javascript' ></script>"; 
                             //<style type='text/css'> .fa-facebook:hover, .fa-twitter:hover, .fa-google-plus:hover, .fa-telegram:hover {text-decoration: none;background: #000;color: #fff;}

        string strHTML = string.Empty;
        string strScripts = @"<script>$(document).ready(function() { var URL = window.location.href; var hName = url_domain(URL); ";


        if (chkFacebook.Checked)
        {
            //strHeader += @".fa-facebook {font-size: 16px;width: 22px;height: 22px;background: #4867aa;text-align: center;color: #fff;border-radius: 5px;padding-top: 4px;vertical-align: middle;}";
            strHTML += "<a class='fab fa-facebook-f font-hover face' style='font-size: 16px;width: 22px;height: 22px;background: #4867aa;text-align: center;color: #fff;border-radius: 5px;padding-top: 4px;vertical-align: middle;' title='Share On Facebook' id='aFaceBook' onclick=\"popupwindowAtCenter('https://www.facebook.com/sharer.php?u=', 'Share On Facebook', 600, 600); return false; \" target ='_blank' data-track=''></a>&nbsp;";
            strScripts += "$('#aFaceBook').attr('href', 'https://www.facebook.com/sharer.php?u=' + encodeURIComponent(URL));";
        }

        if (chkGooglePlus.Checked)
        {
            //strHeader += @".fa-google-plus {font-size: 15px;width: 22px;height: 22px;background: #dd4e40;text-align: center;color: #fff;border-radius: 5px;padding-top: 3px;vertical-align: middle;}";
            strHTML += "<a class='fab fa-google-plus-g font-hover gogle' style='font-size: 15px;width: 22px;height: 22px;background: #dd4e40;text-align: center;color: #fff;border-radius: 5px;padding-top: 3px;vertical-align: middle;' id='aGooglePlus' title='Share On Google+' onclick=\"popupwindowAtCenter('https://plus.google.com/share?url=', 'Share On Google+', 600, 600); return false; \" target='_blank' data-track=''></a>&nbsp;";
            strScripts += "$('#aGooglePlus').attr('href', 'https://plus.google.com/share?url=' + encodeURIComponent(URL));";
        }

        if (chkTelegram.Checked)
        {
            //strHeader += @".fa-telegram {font-size: 16px;width: 22px;height: 22px;background: #2097d4;text-align: center;color: #fff;border-radius: 5px;padding-top: 3px;vertical-align: middle;}";
            strHTML += "<a class='fab fa-telegram-plane font-hover tlgram' style='font-size: 16px;width: 22px;height: 22px;background: #2097d4;text-align: center;color: #fff;border-radius: 5px;padding-top: 3px;vertical-align: middle;' id='aTelegram' title='Share On Telegram' onclick=\"popupwindowAtCenter('https://t.me/share/url?url=', 'Share On Telegram', 600, 600); return false; \" target='_blank' data-track=''></a>&nbsp;";
            strScripts += "$('#aTelegram').attr('href', 'https://t.me/share/url?url=' + encodeURIComponent(URL));";
        }

        if (chkTwitter.Checked)
        {
            //strHeader += @".fa-twitter {font-size: 16px;width: 22px;height: 22px;background: #55acee;text-align: center;color: #fff;border-radius: 5px;padding-top: 3px;vertical-align: middle;}";
            strHTML += "<a class='fab fa-twitter font-hover twit' style='font-size: 16px;width: 22px;height: 22px;background: #55acee;text-align: center;color: #fff;border-radius: 5px;padding-top: 3px;vertical-align: middle;' title='Share On Twitter' id='aTwitter' target='_blank' data-track=''></a>&nbsp;";
            strScripts += "$('#aTwitter').attr('href', 'https://twitter.com/intent/tweet?&via=' + hName + '&related=' + hName + '&text=' + encodeURIComponent(URL));";
        }
        

        strScripts += @" });function url_domain(data){var a = document.createElement('a');a.href = data;return a.hostname;}function popupwindowAtCenter(n, t, i, r){var u = screen.width / 2 - i / 2, f = screen.height / 2 - r / 2;var URL = window.location.href;return window.open(n + encodeURIComponent(URL), t, 'toolbar=no, location=no, directories=no, status=no, menubar=no, scrollbars=yes, resizable=yes, copyhistory=no, width=' + i + ', height=' + r + ', top=' + f + ', left=' + u)}</script> ";
        
        if (strHTML != string.Empty)
            txtCode.Text = strHeader + "<div class='col-lg-6 col-md-6 col-sm-6 col-xs-12 text-left'>" + strHTML + "</div>" + strScripts;
    }
}