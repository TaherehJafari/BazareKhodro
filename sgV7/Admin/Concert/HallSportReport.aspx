<%@ Page Title="" Language="C#" EnableEventValidation="false" Culture="en-US" UICulture="en-US" AutoEventWireup="true" CodeFile="HallSportReport.aspx.cs" Inherits="Admin_Concert_HallSportReport" %>

<%@ Register Assembly="DevExpress.Web.ASPxTreeList.v15.2, Version=15.2.4.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web.ASPxTreeList" TagPrefix="dx" %>
<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.4.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dx" %>
<%@ Register Assembly="DevExpress.Web.ASPxTreeList.v15.2" Namespace="DevExpress.Web.ASPxTreeList" TagPrefix="dx" %>
<%@ Register Assembly="Heidarpour.WebControlUI" Namespace="Heidarpour.WebControlUI" TagPrefix="rhp" %>


<asp:content id="Content1" contentplaceholderid="head" runat="Server">
    <title></title>
    <link href="../../Themes/Public/bootstrap/css/bootstrap.rtl.min.css" rel="stylesheet" />
   <script src="../../Themes/Admin/Js/Grid.js"></script>
    <link href="../../Themes/Admin/Styles/FullStyle.css" rel="stylesheet" />
    <script>
        function SuccessSubmit(Msg) {
            window.top.window.RefreshPage();
        }

        function fail(Msg) {
            alert(Msg);
        }





    </script>
    
    <script src="../../Themes/Admin/Js/jquery.min.js"></script>
  <style>
      .undersearch td {
          padding: 0 !important;
          color: #333;
          border: 0;
      }


      .dxeEditArea.dxeEditAreaSys, .dxic, .dxeButtonEdit.combodevex, .undersearch, .dxic {
          outline: 0 none;
          border-radius: 4px;
          -o-border-radius: 4px;
          -ms-border-radius: 4px;
          -webkit-border-radius: 4px;
          -moz-border-radius: 4px;
          border: solid 0 !important;
      }

      .dx {
          float: right;
          width: 30px;
      }

      .dxeButtonEditButton, .dxeSpinIncButton, .dxeSpinDecButton, .dxeSpinLargeIncButton, .dxeSpinLargeDecButton {
          border-radius: 4px;
          -o-border-radius: 4px;
          -ms-border-radius: 4px;
          -webkit-border-radius: 4px;
          -moz-border-radius: 4px;
      }



      .dxeButtonLeft.dxeButtonEditButton.dxeButtonEditButtonHover, .dxeButtonLeft.dxeButtonEditButton.dxeButtonEditButtonHover, .dxeButtonEditButton {
          /*border: none !important;*/
      }

      .dxeListBoxItem {
          color: black !important;
      }

      .Search td {
          padding: 0 5px 0 0 !important;
      }

      legend {
          border-bottom: none !important;
      }
  </style>
     <style>
         .table-sport {
             width: 100%;
             border-spacing: 0px !important;
             border-collapse: inherit !important;
         }

             .table-sport td {
                 background-color: rgb(64, 172, 55);
                 color: #fff;
                 text-align: center;
                 cursor: pointer;
             }

         .HallSansReserve {
             background-color: rgb(255, 216, 0) !important;
             color: #000 !important;
             text-align: center !important;
             cursor: not-allowed !important;
         }

         .HallSansExpire {
             background-color: #ccc !important;
             color: #000 !important;
             text-align: center !important;
             cursor: not-allowed !important;
         }

         .HallSansDefault {
             background-color: rgb(64, 172, 55);
             color: #fff;
             text-align: center;
             cursor: pointer;
         }

         .HallSansBuy {
             background-color: rgb(255, 0, 0) !important;
             color: #000 !important;
             text-align: center !important;
             cursor: not-allowed !important;
         }
          .TemporaryHallSansBuy {
        background-color: rgb(239 180 162) !important;
        color: #000 !important;
        text-align: center !important;
        cursor: not-allowed !important;
    }
         .HallSansDeactive {
             background-color: #ccc !important;
             color: #000 !important;
             text-align: center !important;
             cursor: not-allowed !important;
         }

         .table-sport th {
             text-align: center;
         }

         .brl {
             border-left: 1px solid #ccc;
         }

         .first-column {
             font-size: 20px;
             padding: 0 20px;
         }

         .second-column {
             font-size: 20px;
             padding: 12px 20px 0;
         }

         .total-price {
             font-size: 20px;
             padding: 10px 20px 0;
             border-top: 1px solid #ccc;
         }

         .pdt-27 {
             padding-top: 27px;
         }

         .weekDays-selector input {
             display: none !important;
         }

             .weekDays-selector input[type=checkbox] + label {
                 display: inline-block;
                 border-radius: 6px;
                 background: #dddddd;
                 height: 40px;
                 padding: 3px;
                 margin-right: 3px;
                 line-height: 40px;
                 text-align: center;
                 cursor: pointer;
             }

             .weekDays-selector input[type=checkbox]:checked + label {
                 background: #2AD705;
                 color: #ffffff;
             }

         .HallSansDateGreen {
             padding: 2px 14px 2px 11px;
             background-color: #40ac37;
         }

         .HallSansDateYellow {
             padding: 2px 14px 2px 11px;
             background-color: rgb(255, 216, 0);
         }

         .HallSansDateRed {
             padding: 2px 14px 2px 11px;
             background-color: #ff0000;
         }
         .TemporaryHallSans {
             padding: 2px 14px 2px 11px;
             background-color: #efb4a2;
         }
     </style>
    <style>
        table {
            border: 1px solid black;
        }

            table th {
                border-bottom: 1px solid black;
            }


        th.rotate {
            height: 80px;
            white-space: nowrap;
            position: relative;
        }

            th.rotate > div.row > div.col1 {
                transform: rotate(90deg);
                position: relative;
                left: 0;
                right: 0;
                top: 24px;
                margin: auto;
            }
    </style>
    <script src="../../Themes/Public/scripts-main/shamsi.date.js"></script> 
    <script src="../../Themes/Public/scripts-main/jalali-moment.browser.js"></script>
    <script src="../../Themes/Concert/script/HallSansReport.js"></script>
   <script>

        function myFunction() {


            window.open('data:application/vnd.ms-excel,' + encodeURIComponent($('div[id$=divshowChair]').html()));
            e.preventDefault();
        }


   </script>
   
    <script type="text/javascript">
        var tableToExcel = (function () {
            var uri = 'data:application/vnd.ms-excel;base64,'
                , template = '<html xmlns:o="urn:schemas-microsoft-com:office:office" xmlns:x="urn:schemas-microsoft-com:office:excel" xmlns="http://www.w3.org/TR/REC-html40"><head><!--[if gte mso 9]><xml><x:ExcelWorkbook><x:ExcelWorksheets><x:ExcelWorksheet><x:Name>{worksheet}</x:Name><x:WorksheetOptions><x:DisplayGridlines/></x:WorksheetOptions></x:ExcelWorksheet></x:ExcelWorksheets></x:ExcelWorkbook></xml><![endif]--><meta http-equiv="content-type" content="text/plain; charset=UTF-8"/></head><body><table>{table}</table></body></html>'
                , base64 = function (s) { return window.btoa(unescape(encodeURIComponent(s))) }
                , format = function (s, c) { return s.replace(/{(\w+)}/g, function (m, p) { return c[p]; }) }
            return function (table, name) {
                if (!table.nodeType) table = document.getElementById(table)
                var ctx = { worksheet: name || 'Worksheet', table: table.innerHTML }
                window.location.href = uri + base64(format(template, ctx))
            }
        })()
</script>

</asp:content>
<asp:content id="Content2" contentplaceholderid="ContentPlaceHolder1" runat="Server">
  
            
        <asp:Panel ID="Panel1" GroupingText="گزارش وضعیت سالن های ورزشی" Style="direction: rtl" runat="server">
            
          
            <asp:Panel ID="pnlSearch" class="col-lg-12" GroupingText="جست و جو" Style="direction: rtl;"  CssClass="innerserchdiv"
                runat="server">

                <table class="Search search-wrapper" style="width:100%">
                    
                    <tr>
                        <td>سالن :
                        </td>
                        <td>
                         
                            <dx:ASPxComboBox ID="drpCategoryHall" ClientIDMode="Static" ClientInstanceName="chkCategoryHall"  Style="margin-bottom: 7px;" Width="240px" RightToLeft="True" IncrementalFilteringMode="Contains" AutoPostBack="false" CssClass="combodevex" runat="server" ValueType="System.String">
                              <%--   <ClientSideEvents SelectedIndexChanged="OnChkSelClick" />--%>
                            </dx:ASPxComboBox>
                        </td>
                                             
                    </tr>
                     <tr>
                        <td>از تاریخ   : 
                        </td>
                        <td style="text-align: right;">
                              <rhp:DatePicker ID="StartDate"  ClientIDMode="Static" runat="server" DatePersian="" LabelText=""
                                    lang="fa-IR" MaxLength="10" placeholder="آیکون را کلیک نمایید" ShowOthers="False"
                                    ShowWeekNumbers="False" ToolTip="برای انتخاب روی آیکون کلیک نمایید"></rhp:DatePicker>      
                        </td>
                                             
                    </tr>
                     <tr>
                        <td>تا تاریخ
                        </td>
                        <td style="text-align: right;">
                             <rhp:DatePicker ID="EndDate" ClientIDMode="Static" runat="server" DatePersian="" LabelText=""
                                  lang="fa-IR" MaxLength="10" placeholder="آیکون را کلیک نمایید" ShowOthers="False"
                                  ShowWeekNumbers="False" ToolTip="برای انتخاب روی آیکون کلیک نمایید"></rhp:DatePicker>       
                        </td>
                                             
                    </tr>
                      <tr>
                        <td align="left">&nbsp;</td>
                        <td align="right">
                              <div id="divShowbtnSubmit" onclick="OnReportHall(0);" class="btn btn-primary btn-view">مشاهده</div>
                            <%--<asp:Button ID="btnSubmit" CssClass="Submit" runat="server"   Text="مشاهده" onClientClick="OnReportHall(0);"  />--%>
                        </td>
                        <td></td>
                        <td>&nbsp;</td>
                    </tr>
                </table>

            </asp:Panel>
            <br />
             <asp:Panel ID="pnlinfo" ClientIDMode="Static"   class="col-lg-12" Style="direction: rtl;background-color:white;display:none;"  CssClass="" runat="server">
                 <div class="col-lg-12" style="padding: 15px;background-color: #8080801c;border: 1px solid gray;border-radius: 5px;margin-top: 6px;margin-right: 6px;">
                       <div class="col-lg-6" style="text-align: right;">
                     نام اماکن / واحد سازمانی :<asp:Label id="lblHallName" ClientIDMode="Static" runat="server" Text=""></asp:Label>
                    </div>
                     <div class="col-lg-6" style="text-align: right;">
                         دوره سانس :<asp:Label id="lblSansTime" ClientIDMode="Static" runat="server" Text=""></asp:Label>
                     </div>

                 </div>
                   <div style="float:left">
                       <%--<input id="img_export" class="btn btn-info" style="margin-top:10px;" onclick="myFunction()" type="button" value="خروجی اکسل" />--%>

                       <input type="button" class="btn btn-info" onclick="tableToExcel('divshowChair', 'W3C Example Table')" value="خروجی اکسل">
                    </div>
               
                 <div class="col-lg-12" style="text-align: right;margin-bottom: 12px;margin-top: 12px;">
                     <div id="divShowAfterWeek" onclick="GetAfterWeek(this);" class="btn btn-primary btn-view">مشاهده هفته بعد</div>
                 </div>
              
                        <h2><span style="font-weight: bold;" id="dateinfoSpan"></span></h2>
                        <div id="divshowChair" ClientIDMode="Static" runat="server" class="showChair">
                            <div id="divEmpty" style="background-color: #eee;border-radius: 8px;padding: 8px;"></div>
                        </div>
                 <div id="divHelper" class="col-md-12 col-sm-12 col-xs-12 noPad">
                            <div class="col-md-2 col-sm-2 col-xs-2">
                                <strong>راهنمای تقویم: </strong>

                            </div>
                            <div class="col-md-10 col-sm-10 col-xs-10">
                                <ul style="list-style-type: none;" class="legend col-md-12 col-sm-12 col-xs-12 noPad">
                                     <li class="col-md-3 col-sm-3 col-xs-12 text-left noPad"><span class="TemporaryHallSans" style="margin-left: 5px;"></span>رزرو موقت اقساطی </li>
                                    <li class="col-md-2 col-sm-2 col-xs-12 text-left noPad"><span class="HallSansDateGreen" style="margin-left: 5px;"></span>قابل رزرو </li>
                                    <li class="col-md-3 col-sm-3 col-xs-12 text-left noPad"><span class="HallSansDateYellow" style="margin-left: 5px;"></span>درحال رزرو (تا ۱۵ دقیقه) </li>
                                    <li class="col-md-2 col-sm-2 col-xs-12 text-left noPad"><span class="HallSansDateRed" style="margin-left: 5px;"></span>رزرو شده </li>
                                    

                                </ul>

                            </div>

                        </div>
                 </asp:Panel>
         </asp:Panel>
        
           
   
  
</asp:content>

