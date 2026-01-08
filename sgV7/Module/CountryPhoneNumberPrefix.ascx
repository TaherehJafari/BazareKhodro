<%@ Control Language="C#" AutoEventWireup="true" CodeFile="CountryPhoneNumberPrefix.ascx.cs" Inherits="Module_CountryPhoneNumberPrefix" %>

<%--<script src='<%= ResolveUrl("../Themes/Public/bootstrap/scripts/bootstrap.rtl.min.js")%>' type="text/javascript"></script>--%>
<%--<link href='<%=ResolveUrl("../Themes/Public/bootstrap/css/bootstrap.rtl.min.css")%>' rel="stylesheet" />--%>
<link href='<%=ResolveUrl("../Themes/Public/bootstrap/css/bootstrap-select.min.css")%>' rel="stylesheet" />
<link href='<%=ResolveUrl("../Themes/Public/bootstrap/css/bootstrap-select-country.min.css")%>' rel="stylesheet" />
<script src='<%= ResolveUrl("../Themes/Public/bootstrap/scripts/bootstrap-select.min.js")%>' type="text/javascript"></script>


<style>
    img[usemap] {
        height: auto;
        max-width: 100%;
        display: block;
    }

    .bootstrap-select:not([class*=col-]):not([class*=form-control]):not(.input-group-btn) {
        width: 60px;
        margin-right: 2px;
        height: 34px;
    }
    .bootstrap-select.btn-group .dropdown-toggle .caret {
        right: 6px;
    }
    .bootstrap-select.btn-group .dropdown-menu {
        direction: ltr;
    }

    .countrypicker .btn-default {
        background-color: #eee !important;
    }
    .bootstrap-select>.dropdown-toggle{
            padding-right: 22px;
            padding-left:12px;
    }
</style>
<script>
    var cleave = null;
    var CallingCode = "";
    //function pageLoad() {
      
    //}
    $(document).ready(function () {
        cleave = new Cleave($('#<%=txtCountryPhoneName.ClientID %>'), {
            phone: true,
            phoneRegionCode: 'US'
        });


        $('#select-country').change(function () {
            var country = this.value;
            var $option = $(this).find('option:selected');
            var value = $option.val();
            var text = $option.text();
            var inputF = document.getElementById('<%=txtCountryPhoneName.ClientID %>')
            cleave.setPhoneRegionCode(country);
            inputF.value = value;
            inputF.focus();




        });

      $.get("https://api.ipdata.co?api-key=test", function (response) {
            var CountrtyCode = "";
            var iCountrtyCode = 0;

            CountrtyCode = JSON.stringify(response.calling_code, null, 4);
            CountrtyCode = "+" + CountrtyCode.replace(/['"]+/g, '')


            if (CountrtyCode.length > 1) {
                $("#select-country").val(CountrtyCode);
                var inputF = document.getElementById('<%=txtCountryPhoneName.ClientID %>')
                  inputF.value = CountrtyCode;
                  inputF.focus();
              }
          }, "jsonp");
      
    });
</script>
<%--<asp:Literal ID="ltScripttop" runat="server" Visible="false" ></asp:Literal>--%>

<div id="divCountrySelect">
    <select id="select-country" class="selectpicker countrypicker f16" data-flag="true" tabindex="-98">
        <option data-tokens="DZ Algeria" data-icon="inline-flag flag dz" class="option-with-flag" value="+213">Algeria(+213)</option>
         <option data-tokens="OM Oman" data-icon="inline-flag flag om" class="option-with-flag" value="+968">Oman(+968)</option>
        <option data-tokens="AD Andorra" data-icon="inline-flag flag ad" class="option-with-flag" value="+376">Andorra(+376)</option>
        <option data-tokens="AO Angola" data-icon="inline-flag flag ao" class="option-with-flag" value="+244">Angola(+244)</option>
        <option data-tokens="AI Anguilla" data-icon="inline-flag flag ai" class="option-with-flag" value="+1264">Anguilla(+1264)</option>
        <option data-tokens="AR Argentina" data-icon="inline-flag flag ar" class="option-with-flag" value="+54">Argentina(+54)</option>
        <option data-tokens="AM Armenia" data-icon="inline-flag flag am" class="option-with-flag" value="+374">Armenia(+374)</option>
        <option data-tokens="AW Aruba" data-icon="inline-flag flag aw" class="option-with-flag" value="+297">Aruba(+297)</option>
        <option data-tokens="AU Australia" data-icon="inline-flag flag au" class="option-with-flag" value="+61">Australia(+61)</option>
        <option data-tokens="AT Austria" data-icon="inline-flag flag at" class="option-with-flag" value="+43">Austria(+43)</option>
        <option data-tokens="AZ Azerbaijan" data-icon="inline-flag flag az" class="option-with-flag" value="+994">Azerbaijan(+994)</option>
        <option data-tokens="BS Bahamas" data-icon="inline-flag flag bs" class="option-with-flag" value="+1242">Bahamas(+1242)</option>
        <option data-tokens="BH Bahrain" data-icon="inline-flag flag bh" class="option-with-flag" value="+973">Bahrain(+973)</option>
        <option data-tokens="BD Bangladesh" data-icon="inline-flag flag bd" class="option-with-flag" value="+880">Bangladesh(+880)</option>
        <option data-tokens="BB Barbados" data-icon="inline-flag flag bb" class="option-with-flag" value="+1246">Barbados(+1246)</option>
        <option data-tokens="BY Belarus" data-icon="inline-flag flag by" class="option-with-flag" value="+375">Belarus(+375)</option>
        <option data-tokens="BE Belgium" data-icon="inline-flag flag be" class="option-with-flag" value="+32">Belgium(+32)</option>
        <option data-tokens="BZ Belize" data-icon="inline-flag flag bz" class="option-with-flag" value="+501">Belize(+501)</option>
        <option data-tokens="BJ Benin" data-icon="inline-flag flag bj" class="option-with-flag" value="+229">Benin(+229)</option>
        <option data-tokens="BM Bermuda" data-icon="inline-flag flag bm" class="option-with-flag" value="+1441">Bermuda(+1441)</option>
        <option data-tokens="BT Bhutan" data-icon="inline-flag flag bt" class="option-with-flag" value="+975">Bhutan(+975)</option>
        <option data-tokens="BO Bolivia" data-icon="inline-flag flag bo" class="option-with-flag" value="+591">Bolivia(+591)</option>
        <option data-tokens="BA Bosnia and Herzegovina" data-icon="inline-flag flag ba" class="option-with-flag" value="+387">Bosnia and Herzegovina(+387)</option>
        <option data-tokens="BW Botswana" data-icon="inline-flag flag bw" class="option-with-flag" value="+267">Botswana(+267)</option>
        <option data-tokens="BR Brazil" data-icon="inline-flag flag br" class="option-with-flag" value="+55">Brazil(+55)</option>
        <option data-tokens="IO British Indian Ocean Territory" data-icon="inline-flag flag io" class="option-with-flag" value="+1284">British Indian Ocean Territory(+1284)</option>
        <option data-tokens="BN Brunei Darussalam" data-icon="inline-flag flag bn" class="option-with-flag" value="+673">Brunei Darussalam(+673)</option>
        <option data-tokens="BG Bulgaria" data-icon="inline-flag flag bg" class="option-with-flag" value="+359">Bulgaria(+359)</option>
        <option data-tokens="BF Burkina Faso" data-icon="inline-flag flag bf" class="option-with-flag" value="+226">Burkina Faso(+226)</option>
        <option data-tokens="BI Burundi" data-icon="inline-flag flag bi" class="option-with-flag" value="+257">Burundi(+257)</option>
        <option data-tokens="KH Cambodia" data-icon="inline-flag flag kh" class="option-with-flag" value="+855">Cambodia(+855)</option>
        <option data-tokens="CM Cameroon" data-icon="inline-flag flag cm" class="option-with-flag" value="+237">Cameroon(+237)</option>
        <option data-tokens="CA Canada" data-icon="inline-flag flag ca" class="option-with-flag" value="+1">Canada(+1)</option>
        <option data-tokens="CV Cape Verde" data-icon="inline-flag flag cv" class="option-with-flag" value="+238">Cape Verde(+238)</option>
        <option data-tokens="KY Cayman Islands" data-icon="inline-flag flag ky" class="option-with-flag" value="+1345">Cayman Islands(+1345)</option>
        <option data-tokens="CF Central African Republic" data-icon="inline-flag flag cf" class="option-with-flag" value="+236">Central African Republic(+236)</option>
        <option data-tokens="CL Chile" data-icon="inline-flag flag cl" class="option-with-flag" value="+56">Chile(+56)</option>
        <option data-tokens="CN China" data-icon="inline-flag flag cn" class="option-with-flag" value="+86">China(+86)</option>
        <option data-tokens="CO Colombia" data-icon="inline-flag flag co" class="option-with-flag" value="+57">Colombia(+57)</option>
        <option data-tokens="KM Comoros" data-icon="inline-flag flag km" class="option-with-flag" value="+269">Comoros(+269)</option>
        <option data-tokens="CG Congo" data-icon="inline-flag flag cg" class="option-with-flag" value="+242">Congo(+242)</option>
        <option data-tokens="CD Congo, the Democratic Republic of the" data-icon="inline-flag flag cd" class="option-with-flag" value="+242">Congo, the Democratic Republic of the(+242)</option>
        <option data-tokens="CK Cook Islands" data-icon="inline-flag flag ck" class="option-with-flag" value="+682">Cook Islands(+682)</option>
        <option data-tokens="CR Costa Rica" data-icon="inline-flag flag cr" class="option-with-flag" value="+506">Costa Rica(+506)</option>
        <option data-tokens="HR Croatia" data-icon="inline-flag flag hr" class="option-with-flag" value="+385">Croatia(+385)</option>
        <option data-tokens="CU Cuba" data-icon="inline-flag flag cu" class="option-with-flag" value="+53">Cuba(+53)</option>
        <option data-tokens="CY Cyprus" data-icon="inline-flag flag cy" class="option-with-flag" value="+90392">Cyprus(+90392)</option>
        <option data-tokens="CZ Czech Republic" data-icon="inline-flag flag cz" class="option-with-flag" value="+42">Czech Republic(+42)</option>
        <option data-tokens="DK Denmark" data-icon="inline-flag flag dk" class="option-with-flag" value="+45">Denmark(+45)</option>
        <option data-tokens="DJ Djibouti" data-icon="inline-flag flag dj" class="option-with-flag" value="+253">Djibouti(+253)</option>
        <option data-tokens="DM Dominica" data-icon="inline-flag flag dm" class="option-with-flag" value="+1809">Dominica(+1809)</option>
        <option data-tokens="DO Dominican Republic" data-icon="inline-flag flag do" class="option-with-flag" value="+1809">Dominican Republic(+1809)</option>
        <option data-tokens="EC Ecuador" data-icon="inline-flag flag ec" class="option-with-flag" value="+593">Ecuador(+593)</option>
        <option data-tokens="EG Egypt" data-icon="inline-flag flag eg" class="option-with-flag" value="+20">Egypt(+20)</option>
        <option data-tokens="SV El Salvador" data-icon="inline-flag flag sv" class="option-with-flag" value="+503">El Salvador(+503)</option>
        <option data-tokens="GQ Equatorial Guinea" data-icon="inline-flag flag gq" class="option-with-flag" value="+240">Equatorial Guinea(+240)</option>
        <option data-tokens="ER Eritrea" data-icon="inline-flag flag er" class="option-with-flag" value="+291">Eritrea(+291)</option>
        <option data-tokens="EE Estonia" data-icon="inline-flag flag ee" class="option-with-flag" value="+372">Estonia(+372)</option>
        <option data-tokens="ET Ethiopia" data-icon="inline-flag flag et" class="option-with-flag" value="+251">Ethiopia(+251)</option>
        <option data-tokens="FK Falkland Islands (Malvinas)" data-icon="inline-flag flag fk" class="option-with-flag" value="+500">Falkland Islands (Malvinas)(+500)</option>
        <option data-tokens="FO Faroe Islands" data-icon="inline-flag flag fo" class="option-with-flag" value="+298">Faroe Islands(+298)</option>
        <option data-tokens="FJ Fiji" data-icon="inline-flag flag fj" class="option-with-flag" value="+679">Fiji(+679)</option>
        <option data-tokens="FI Finland" data-icon="inline-flag flag fi" class="option-with-flag" value="+358">Finland(+358)</option>
        <option data-tokens="FR France" data-icon="inline-flag flag fr" class="option-with-flag" value="+33">France(+33)</option>
        <option data-tokens="GF French Guiana" data-icon="inline-flag flag gf" class="option-with-flag" value="+594">French Guiana(+594)</option>
        <option data-tokens="PF French Polynesia" data-icon="inline-flag flag pf" class="option-with-flag" value="+689">French Polynesia(+689)</option>
        <option data-tokens="GA Gabon" data-icon="inline-flag flag ga" class="option-with-flag" value="+241">Gabon(+241)</option>
        <option data-tokens="GM Gambia" data-icon="inline-flag flag gm" class="option-with-flag" value="+220">Gambia(+220)</option>
        <option data-tokens="GE Georgia" data-icon="inline-flag flag ge" class="option-with-flag" value="+7880">Georgia (+7880)</option>
        <option data-tokens="DE Germany" data-icon="inline-flag flag de" class="option-with-flag" value="+49">Germany(+49)</option>
        <option data-tokens="GH Ghana" data-icon="inline-flag flag gh" class="option-with-flag" value="+233">Ghana(+233)</option>
        <option data-tokens="GI Gibraltar" data-icon="inline-flag flag gi" class="option-with-flag" value="+350">Gibraltar(+350)</option>
        <option data-tokens="GR Greece" data-icon="inline-flag flag gr" class="option-with-flag" value="+30">Greece(+30)</option>
        <option data-tokens="GL Greenland" data-icon="inline-flag flag gl" class="option-with-flag" value="+299">Greenland(+299)</option>
        <option data-tokens="GD Grenada" data-icon="inline-flag flag gd" class="option-with-flag" value="+1473">Grenada(+1473)</option>
        <option data-tokens="GP Guadeloupe" data-icon="inline-flag flag gp" class="option-with-flag" value="+590">Guadeloupe(+590)</option>
        <option data-tokens="GU Guam" data-icon="inline-flag flag gu" class="option-with-flag" value="+671">Guam(+671)</option>
        <option data-tokens="GT Guatemala" data-icon="inline-flag flag gt" class="option-with-flag" value="+502">Guatemala(+502)</option>
        <option data-tokens="GN Guinea" data-icon="inline-flag flag gn" class="option-with-flag" value="+224">Guinea(+224)</option>
        <option data-tokens="GW Guinea-Bissau" data-icon="inline-flag flag gw" class="option-with-flag" value="+245">Guinea-Bissau(+245)</option>
        <option data-tokens="GY Guyana" data-icon="inline-flag flag gy" class="option-with-flag" value="+592">Guyana(+592)</option>
        <option data-tokens="HT Haiti" data-icon="inline-flag flag ht" class="option-with-flag" value="+509">Haiti(+509)</option>
        <option data-tokens="VA Holy See (Vatican City State)" data-icon="inline-flag flag va" class="option-with-flag" value="+379">Holy See (Vatican City State)(+379)</option>
        <option data-tokens="HN Honduras" data-icon="inline-flag flag hn" class="option-with-flag" value="+504">Honduras(+504)</option>
        <option data-tokens="HK Hong Kong" data-icon="inline-flag flag hk" class="option-with-flag" value="+852">Hong Kong(+852)</option>
        <option data-tokens="HU Hungary" data-icon="inline-flag flag hu" class="option-with-flag" value="+36">Hungary(+36)</option>
        <option data-tokens="IS Iceland" data-icon="inline-flag flag is" class="option-with-flag" value="+354">Iceland(+354)</option>
        <option data-tokens="IN India" data-icon="inline-flag flag in" class="option-with-flag" value="+91">India(+91)</option>
        <option data-tokens="ID Indonesia" data-icon="inline-flag flag id" class="option-with-flag" value="+62">Indonesia(+62)</option>
        <option data-tokens="IR Iran, Islamic Republic of" data-icon="inline-flag flag ir" class="option-with-flag" value="+98">Iran(+98)</option>
        <option data-tokens="IQ Iraq" data-icon="inline-flag flag iq" class="option-with-flag" value="+964">Iraq(+964)</option>
        <option data-tokens="IE Ireland" data-icon="inline-flag flag ie" class="option-with-flag" value="+353">Ireland(+353)</option>
        <option data-tokens="IL Israel" data-icon="inline-flag flag il" class="option-with-flag" value="+972">Israel(+972)</option>
        <option data-tokens="IT Italy" data-icon="inline-flag flag it" class="option-with-flag" value="+39">Italy(+39)</option>
        <option data-tokens="JM Jamaica" data-icon="inline-flag flag jm" class="option-with-flag" value="+1876">Jamaica(+1876)</option>
        <option data-tokens="JP Japan" data-icon="inline-flag flag jp" class="option-with-flag" value="+81">Japan(+81)</option>
        <option data-tokens="JO Jordan" data-icon="inline-flag flag jo" class="option-with-flag" value="+962">Jordan(+962)</option>
        <option data-tokens="KZ Kazakhstan" data-icon="inline-flag flag kz" class="option-with-flag" value="+7">Kazakhstan(+7)</option>
        <option data-tokens="KE Kenya" data-icon="inline-flag flag ke" class="option-with-flag" value="+254">Kenya(+254)</option>
        <option data-tokens="KI Kiribati" data-icon="inline-flag flag ki" class="option-with-flag" value="+686">Kiribati(+686)</option>
        <option data-tokens="KP North Korea" data-icon="inline-flag flag kp" class="option-with-flag" value="+850">North Korea(+850)</option>
        <option data-tokens="KR South Korea" data-icon="inline-flag flag kr" class="option-with-flag" value="+82">South Korea(+82)</option>
        <option data-tokens="KW Kuwait" data-icon="inline-flag flag kw" class="option-with-flag" value="+965">Kuwait(+965)</option>
        <option data-tokens="KG Kyrgyzstan" data-icon="inline-flag flag kg" class="option-with-flag" value="+996">Kyrgyzstan(+996)</option>
        <option data-tokens="LA Lao People's Democratic Republic" data-icon="inline-flag flag la" class="option-with-flag" value="+856">Lao People's Democratic Republic(+856)</option>
        <option data-tokens="LV Latvia" data-icon="inline-flag flag lv" class="option-with-flag" value="+371">Latvia(+371)</option>
        <option data-tokens="LB Lebanon" data-icon="inline-flag flag lb" class="option-with-flag" value="+961">Lebanon(+961)</option>
        <option data-tokens="LS Lesotho" data-icon="inline-flag flag ls" class="option-with-flag" value="+266">Lesotho<(+266)</option>
        <option data-tokens="LR Liberia" data-icon="inline-flag flag lr" class="option-with-flag" value="+231">Liberia(+231)</option>
        <option data-tokens="LY Libyan Arab Jamahiriya" data-icon="inline-flag flag ly" class="option-with-flag" value="+218">Libyan Arab Jamahiriya(+218)</option>
        <option data-tokens="LI Liechtenstein" data-icon="inline-flag flag li" class="option-with-flag" value="+417">Liechtenstein(+417)</option>
        <option data-tokens="LT Lithuania" data-icon="inline-flag flag lt" class="option-with-flag" value="+370">Lithuania(+370)</option>
        <option data-tokens="LU Luxembourg" data-icon="inline-flag flag lu" class="option-with-flag" value="+352">Luxembourg(+352)</option>
        <option data-tokens="MO Macao" data-icon="inline-flag flag mo" class="option-with-flag" value="+853">Macao(+853)</option>
        <option data-tokens="MK Macedonia, the Former Yugoslav Republic of" data-icon="inline-flag flag mk" class="option-with-flag" value="+389">Macedonia, the Former Yugoslav Republic of(+389)</option>
        <option data-tokens="MG Madagascar" data-icon="inline-flag flag mg" class="option-with-flag" value="+261">Madagascar(+261)</option>
        <option data-tokens="MW Malawi" data-icon="inline-flag flag mw" class="option-with-flag" value="+265">Malawi(+265)</option>
        <option data-tokens="MY Malaysia" data-icon="inline-flag flag my" class="option-with-flag" value="+60">Malaysia(+60)</option>
        <option data-tokens="MV Maldives" data-icon="inline-flag flag mv" class="option-with-flag" value="+960">Maldives(+960)</option>
        <option data-tokens="ML Mali" data-icon="inline-flag flag ml" class="option-with-flag" value="+223">Mali(+223)</option>
        <option data-tokens="MT Malta" data-icon="inline-flag flag mt" class="option-with-flag" value="+356">Malta(+356)</option>
        <option data-tokens="MH Marshall Islands" data-icon="inline-flag flag mh" class="option-with-flag" value="+692">Marshall Islands(+692)</option>
        <option data-tokens="MQ Martinique" data-icon="inline-flag flag mq" class="option-with-flag" value="+596">Martinique(+596)</option>
        <option data-tokens="MR Mauritania" data-icon="inline-flag flag mr" class="option-with-flag" value="+222">Mauritania(+222)</option>
        <option data-tokens="YT Mayotte" data-icon="inline-flag flag yt" class="option-with-flag" value="+269">Mayotte(+269)</option>
        <option data-tokens="MX Mexico" data-icon="inline-flag flag mx" class="option-with-flag" value="+52">Mexico(+52)</option>
        <option data-tokens="FM Micronesia, Federated States of" data-icon="inline-flag flag fm" class="option-with-flag" value="+691">Micronesia, Federated States of(+691)</option>
        <option data-tokens="MD Moldova, Republic of" data-icon="inline-flag flag md" class="option-with-flag" value="+373">Moldova, Republic of(+373)</option>
        <option data-tokens="MC Monaco" data-icon="inline-flag flag mc" class="option-with-flag" value="+377">Monaco(+377)</option>
        <option data-tokens="MN Mongolia" data-icon="inline-flag flag mn" class="option-with-flag" value="+976">Mongolia(+976)</option>
        <option data-tokens="MS Montserrat" data-icon="inline-flag flag ms" class="option-with-flag" value="+1664">Montserrat(+1664)</option>
        <option data-tokens="MA Morocco" data-icon="inline-flag flag ma" class="option-with-flag" value="+212">Morocco(+212)</option>
        <option data-tokens="MZ Mozambique" data-icon="inline-flag flag mz" class="option-with-flag" value="+258">Mozambique(+258)</option>
        <option data-tokens="MM Myanmar" data-icon="inline-flag flag mm" class="option-with-flag" value="+95">Myanmar(+95)</option>
        <option data-tokens="NA Namibia" data-icon="inline-flag flag na" class="option-with-flag" value="+264">Namibia(+264)</option>
        <option data-tokens="NR Nauru" data-icon="inline-flag flag nr" class="option-with-flag" value="+674">Nauru(+674)</option>
        <option data-tokens="NP Nepal" data-icon="inline-flag flag np" class="option-with-flag" value="+977">Nepal(+977)</option>
        <option data-tokens="NL Netherlands" data-icon="inline-flag flag nl" class="option-with-flag" value="+31">Netherlands(+31)</option>
        <option data-tokens="NC New Caledonia" data-icon="inline-flag flag nc" class="option-with-flag" value="+687">New Caledonia(+687)</option>
        <option data-tokens="NZ New Zealand" data-icon="inline-flag flag nz" class="option-with-flag" value="+64">New Zealand(+64)</option>
        <option data-tokens="NI Nicaragua" data-icon="inline-flag flag ni" class="option-with-flag" value="+505">Nicaragua(+505)</option>
        <option data-tokens="NE Niger" data-icon="inline-flag flag ne" class="option-with-flag" value="+227">Niger(+227)</option>
        <option data-tokens="NG Nigeria" data-icon="inline-flag flag ng" class="option-with-flag" value="+234">Nigeria(+234)</option>
        <option data-tokens="NU Niue" data-icon="inline-flag flag nu" class="option-with-flag" value="+683">Niue(+683)</option>
        <option data-tokens="NF Norfolk Island" data-icon="inline-flag flag nf" class="option-with-flag" value="+672">Norfolk Island(+672)</option>
        <option data-tokens="MP Northern Mariana Islands" data-icon="inline-flag flag mp" class="option-with-flag" value="+670">Northern Mariana Islands (+670)</option>
        <option data-tokens="NO Norway" data-icon="inline-flag flag no" class="option-with-flag" value="+47">Norway(+47)</option>
       
        <option data-tokens="PW Palau" data-icon="inline-flag flag pw" class="option-with-flag" value="+680">Palau(+680)</option>
        <option data-tokens="PA Panama" data-icon="inline-flag flag pa" class="option-with-flag" value="+507">Panama (+507)<</option>
        <option data-tokens="PG Papua New Guinea" data-icon="inline-flag flag pg" class="option-with-flag" value="+675">Papua New Guinea(+675)</option>
        <option data-tokens="PY Paraguay" data-icon="inline-flag flag py" class="option-with-flag" value="+595">Paraguay(+595)</option>
        <option data-tokens="PE Peru" data-icon="inline-flag flag pe" class="option-with-flag" value="+51">Peru(+51)</option>
        <option data-tokens="PH Philippines" data-icon="inline-flag flag ph" class="option-with-flag" value="+63">Philippines(+63)</option>
        <option data-tokens="PL Poland" data-icon="inline-flag flag pl" class="option-with-flag" value="+48">Poland(+48)</option>
        <option data-tokens="PT Portugal" data-icon="inline-flag flag pt" class="option-with-flag" value="+351">Portugal(+351)</option>
        <option data-tokens="PR Puerto Rico" data-icon="inline-flag flag pr" class="option-with-flag" value="+1787">Puerto Rico(+1787)</option>
        <option data-tokens="QA Qatar" data-icon="inline-flag flag qa" class="option-with-flag" value="+974">Qatar(+974)</option>
        <option data-tokens="RE Reunion" data-icon="inline-flag flag re" class="option-with-flag" value="+262">Reunion(+262)</option>
        <option data-tokens="RO Romania" data-icon="inline-flag flag ro" class="option-with-flag" value="+40">Romania(+40)</option>
        <option data-tokens="RU Russian Federation" data-icon="inline-flag flag ru" class="option-with-flag" value="+7">Russian Federation(+7)</option>
        <option data-tokens="RW Rwanda" data-icon="inline-flag flag rw" class="option-with-flag" value="+250">Rwanda(+250)</option>
        <option data-tokens="SH Saint Helena" data-icon="inline-flag flag sh" class="option-with-flag" value="+378">Saint Helena(+378)</option>
        <option data-tokens="KN Saint Kitts and Nevis" data-icon="inline-flag flag kn" class="option-with-flag" value="+1869">Saint Kitts and Nevis(+1869)</option>
        <option data-tokens="SM San Marino" data-icon="inline-flag flag sm" class="option-with-flag" value="+378">San Marino(+378)</option>
        <option data-tokens="SA Saudi Arabia" data-icon="inline-flag flag sa" class="option-with-flag" value="+966">Saudi Arabia(+966)</option>
        <option data-tokens="SN Senegal" data-icon="inline-flag flag sn" class="option-with-flag" value="+221">Senegal(+221)</option>
        <option data-tokens="SC Seychelles" data-icon="inline-flag flag sc" class="option-with-flag" value="+248">Seychelles(+248)</option>
        <option data-tokens="SL Sierra Leone" data-icon="inline-flag flag sl" class="option-with-flag" value="+232">Sierra Leone(+232)</option>
        <option data-tokens="SG Singapore" data-icon="inline-flag flag sg" class="option-with-flag" value="+65">Singapore(+65)</option>
        <option data-tokens="SK Slovakia" data-icon="inline-flag flag sk" class="option-with-flag" value="+421">Slovakia(+421)</option>
        <option data-tokens="SI Slovenia" data-icon="inline-flag flag si" class="option-with-flag" value="+386">Slovenia(+386)</option>
        <option data-tokens="SB Solomon Islands" data-icon="inline-flag flag sb" class="option-with-flag" value="+677">Solomon Islands(+677)</option>
        <option data-tokens="SO Somalia" data-icon="inline-flag flag so" class="option-with-flag" value="+252">Somalia(+252)</option>
        <option data-tokens="ZA South Africa" data-icon="inline-flag flag za" class="option-with-flag" value="+27">South Africa(+27)</option>
        <option data-tokens="ES Spain" data-icon="inline-flag flag es" class="option-with-flag" value="+34">Spain(+34)</option>
        <option data-tokens="LK Sri Lanka" data-icon="inline-flag flag lk" class="option-with-flag" value="+94">Sri Lanka(+94)</option>
        <option data-tokens="SD Sudan" data-icon="inline-flag flag sd" class="option-with-flag" value="+249">Sudan(+249)</option>
        <option data-tokens="SR Suriname" data-icon="inline-flag flag sr" class="option-with-flag" value="+597">Suriname(+597)</option>
        <option data-tokens="SZ Swaziland" data-icon="inline-flag flag sz" class="option-with-flag" value="+268">Swaziland(+268)</option>
        <option data-tokens="SE Sweden" data-icon="inline-flag flag se" class="option-with-flag" value="+46">Sweden(+46)</option>
        <option data-tokens="CH Switzerland" data-icon="inline-flag flag ch" class="option-with-flag" value="+41">Switzerland(+41)</option>
        <option data-tokens="SY Syrian Arab Republic" data-icon="inline-flag flag sy" class="option-with-flag" value="+963">Syrian Arab Republic(+963)</option>
        <option data-tokens="TW Taiwan" data-icon="inline-flag flag tw" class="option-with-flag" value="+886">Taiwan(+886)</option>
        <option data-tokens="TJ Tajikistan" data-icon="inline-flag flag tj" class="option-with-flag" value="+7">Tajikistan(+7)</option>
        <option data-tokens="TH Thailand" data-icon="inline-flag flag th" class="option-with-flag" value="+66">Thailand(+66)</option>
        <option data-tokens="TG Togo" data-icon="inline-flag flag tg" class="option-with-flag" value="+228">Togo(+228)</option>
        <option data-tokens="TO Tonga" data-icon="inline-flag flag to" class="option-with-flag" value="+676">Tonga(+676)</option>
        <option data-tokens="TT Trinidad and Tobago" data-icon="inline-flag flag tt" class="option-with-flag" value="+1868">Trinidad and Tobago(+1868)</option>
        <option data-tokens="TN Tunisia" data-icon="inline-flag flag tn" class="option-with-flag" value="+216">Tunisia(+216)</option>
        <option data-tokens="TR Turkey" data-icon="inline-flag flag tr" class="option-with-flag" value="+90">Turkey(+90)</option>
        <option data-tokens="TM Turkmenistan" data-icon="inline-flag flag tm" class="option-with-flag" value="+7">Turkmenistan(+7)</option>
        <option data-tokens="TC Turks and Caicos Islands" data-icon="inline-flag flag tc" class="option-with-flag" value="+1649">Turks and Caicos Islands(+1649)</option>
        <option data-tokens="TV Tuvalu" data-icon="inline-flag flag tv" class="option-with-flag" value="+688">Tuvalu(+688)</option>
        <option data-tokens="UG Uganda" data-icon="inline-flag flag ug" class="option-with-flag" value="+256">Uganda(+256)</option>
        <option data-tokens="UA Ukraine" data-icon="inline-flag flag ua" class="option-with-flag" value="+380">Ukraine(+380)</option>
        <option data-tokens="AE United Arab Emirates" data-icon="inline-flag flag ae" class="option-with-flag" value="+971">United Arab Emirates (+971)</option>
        <option data-tokens="GB United Kingdom" data-icon="inline-flag flag gb" class="option-with-flag" value="+44">United Kingdom(+44)</option>
        <option data-tokens="US United States of America" data-icon="inline-flag flag us" class="option-with-flag" value="+1">United States of America(+1)</option>
        <option data-tokens="UY Uruguay" data-icon="inline-flag flag uy" class="option-with-flag" value="+598">Uruguay(+598)</option>
        <option data-tokens="UZ Uzbekistan" data-icon="inline-flag flag uz" class="option-with-flag" value="+7">Uzbekistan(+7)</option>
        <option data-tokens="VU Vanuatu" data-icon="inline-flag flag vu" class="option-with-flag" value="+678">Vanuatu(+678)</option>
        <option data-tokens="VE Venezuela" data-icon="inline-flag flag ve" class="option-with-flag" value="+58">Venezuela(+58)</option>
        <option data-tokens="VN Viet Nam" data-icon="inline-flag flag vn" class="option-with-flag" value="+84">Viet Nam(+84)</option>
        <option data-tokens="VG Virgin Islands, British" data-icon="inline-flag flag vg" class="option-with-flag" value="+1284">Virgin Islands, British(+1284)</option>
        <option data-tokens="VI Virgin Islands, U.S." data-icon="inline-flag flag vi" class="option-with-flag" value="+1340">Virgin Islands, U.S.(+1340)</option>
        <option data-tokens="WF Wallis and Futuna" data-icon="inline-flag flag wf" class="option-with-flag" value="+681">Wallis and Futuna(+681)</option>
        <option data-tokens="YE Yemen" data-icon="inline-flag flag ye" class="option-with-flag" value="+681">Yemen(+681)</option>
        <option data-tokens="ZM Zambia" data-icon="inline-flag flag zm" class="option-with-flag" value="+260">Zambia(+260)</option>
        <option data-tokens="ZW Zimbabwe" data-icon="inline-flag flag zw" class="option-with-flag" value="+263">Zimbabwe(+263)</option>
        <option data-tokens="RS Serbia" data-icon="inline-flag flag rs" class="option-with-flag" value="+381">Serbia(+381)</option>
        <option data-tokens="SS South Sudan" data-icon="inline-flag flag ss" class="option-with-flag" value="+249">South Sudan(+249)</option>
    </select>
</div>
<%--<asp:Literal ID="ltScripTop" runat="server" Visible="false" ></asp:Literal>--%>



<script src='<%= ResolveUrl("../Themes/Public/scripts-main/cleave.js")%>' type="text/javascript"></script>
<script src='<%= ResolveUrl("../Themes/Public/scripts-main/cleave-phone.i18n.js")%>' type="text/javascript"></script>
