using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Module_FreeConsultationCodeGenerator : System.Web.UI.UserControl
{
    protected void Page_Load(object sender, EventArgs e)
    {

    }

    protected void btnCodeGenerator_Click(object sender, EventArgs e)
    {
        Uri uri = new Uri(Request.Url.AbsoluteUri);
        string url = uri.GetLeftPart(UriPartial.Authority).ToString();
        string strHtml = @"
<style>
    .top_site_input .input-lg{border-radius:6px 0 0 6px}@media (max-width: 768px){.top_site_input .input-lg{display:table-cell;width:64%!important;vertical-align:bottom}}
</style>
<div id='divSuccess' style='display:none' class='col-md-6 col-sm-6 col-xs-12 alert alert-success' ><img src='";
        strHtml += url;
        strHtml += @"/Themes/Admin/Image/tik-min.png' /> اطلاعات شما با موفقیت ثبت شد</div><div id ='divMobInf' class='col-md-6 col-sm-6 col-xs-12  noPad'><div style = 'padding: 5%;margin-bottom: 30px;width:100%;float:right' ><div style='width:80%;float:right;color: #000;font-size: 16px;'><h2 style = 'color: #399a46;font-weight: bold;animation: ease fadeIn 1.2s infinite;' > مشاوره رایگان</h2><div><p>جهت مشاوره رایگان شماره تلفن همراه خود را ثبت نمایید.</p></div><div class='top_site_input form-inline' style='display: table;'>
<input class='btn btn-success btn-lg' id='btnSave' value='ثبت' style='display: table-cell;margin-left: 0;border-radius: 0 4px 4px 0;' type='button' /><input class='form-control input-lg' name='mobile' id='mobile' maxlength='11' onkeypress='return isNumberKey(event)' placeholder='09xx xxx xxxx' dir='ltr' style='display: table-cell; max-width: 75%; border-radius: 6px 0 0 6px;width: auto;' /></div></div><div style = 'width:20%;float:right' ><img src='";

        strHtml += url;
        strHtml += @"/Themes/Admin/Image/mobile.png' alt='' class='img-responsive' style='max-height: 95px;' /></div></div>
</div><script type = 'text/javascript' > document.getElementById('btnSave').addEventListener('click', function() {var mobNo = document.getElementById('mobile').value; if(mobNo!='' && mobNo.match(/^09[0-9]{9}$/)){$.ajax({ type: 'POST',url: location.origin + '/WebMethods.aspx/SaveMobileInfo',data: '{" + "\"MobileNum\":\"' + mobNo + '\",\"URL\":\"' + window.location.href + '\"}', contentType: 'application/json;charset=utf-8',dataType: 'json',success: function(data) { if (data.d == '1') {  $('#divMobInf').fadeOut(); $('#divSuccess').fadeIn(); } else alert('ثبت اطلاعات با خطا مواجه شد. در صورتیکه شماره شما قبلا در سیستم ثبت شده باشد امکان ثبت مجدد وجود ندارد'); },error: function(error) { console.log(error); } });}else{alert('لطفا شماره موبایل خود را با فرمت صحیح وارد نمایید');}});</script>";

        txtCode.Text = strHtml;
    }
}