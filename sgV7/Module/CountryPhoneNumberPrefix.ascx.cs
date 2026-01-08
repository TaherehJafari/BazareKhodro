using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Globalization;

public partial class Module_CountryPhoneNumberPrefix : System.Web.UI.UserControl
{
   
    protected void Page_Load(object sender, EventArgs e)
    {

        //if (LoadScriptTop)
        //{
        //    ltScriptTop.Visible = true;

         
        //    ltScriptTop.Text = "<link href='/Themes/Public/bootstrap/css/bootstrap-select.min.css' rel='stylesheet' />";
        //    ltScriptTop.Text += "<link href='/Themes/Public/bootstrap/css/bootstrap-select-country.min.css' rel='stylesheet' />";
        //    ltScriptTop.Text += " <script src='/Themes/Public/bootstrap/scripts/bootstrap-select.min.js'></script>";
        //    ltScriptTop.Text += @"<style>
        //                                img[usemap] {
        //                                            height:auto;
        //                                            max-width:100%;
        //                                            display:block;
        //                                        }

        //                                .bootstrap-select:not([class*=col-]):not([class*=form-control]):not(.input-group-btn)
        //                                {
        //                                    width: 60px;
        //                                    margin-right:2px;
        //                                    height:34px;
        //                                }

        //                                .bootstrap-select.btn-group.dropdown-menu {
        //                                    direction: ltr;
        //                                }

        //                                .countrypicker.btn-default {
        //                                    background-color: #eee !important;
        //                                }
        //                            </style>";
        //    ltScriptTop.Text += @"<script>
        //                            var cleave = null;
        //                            var CallingCode = '';

        //                            $(document).ready(function () {
        //                                alert($('#<%=txtCountryPhoneName.ClientID %>').length)
        //                            cleave = new Cleave($('#<%=txtCountryPhoneName.ClientID %>'), {
        //                                phone: true,
        //                                phoneRegionCode: 'US'
        //                            });


        //                            $('#select-country').change(function () {
        //                                var country = this.value;
        //                                var $option = $(this).find('option:selected');
        //                                var value = $option.val();
        //                                var text = $option.text();
        //                                var inputF = document.getElementById('<%=txtCountryPhoneName.ClientID %>')
        //                                 cleave.setPhoneRegionCode(country);
        //                                 inputF.value = value;
        //                                 inputF.focus();
        //                           });

        //                        $.get('https://api.ipdata.co?api-key=test', function (response) {
        //                            var CountrtyCode = '';
        //                            var iCountrtyCode = 0;

        //                            CountrtyCode = JSON.stringify(response.calling_code, null, 4);
        //                            CountrtyCode = '+' + CountrtyCode.replace(/['']+/g, '')
        //                        if (CountrtyCode.length > 1)
        //                                {
        //                                    $('#select-country').val(CountrtyCode);
        //                                    var inputF = document.getElementById('<%=txtCountryPhoneName.ClientID %>')
        //                                    inputF.value = CountrtyCode;
        //                                    inputF.focus();
        //                                }
        //                            }, 'jsonp');
        //                         });
        //                    </script>";
        //    LoadScriptTop = false;
        //}
        //if (LoadScriptDown)
        //{
        //    ltScriptDown.Visible = true;

        //    ltScriptDown.Text = " <script src='/Themes/Public/scripts-main/cleave.js'></script>";
        //    ltScriptDown.Text += "<script src='/Themes/Public/scripts-main/cleave-phone.i18n.js'></script>";
        //    LoadScriptTop = false;
        //}

    }
    
    public TextBox txtCountryPhoneName { get; set; }
    public HtmlElement htmltxtCountryPhoneName { get; set; }
    public bool LoadScriptTop { get; set; }
    public bool LoadScriptDown { get; set; }
}