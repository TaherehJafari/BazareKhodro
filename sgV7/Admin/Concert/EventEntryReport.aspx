<%@ Page Title="" Language="C#" AutoEventWireup="true" CodeFile="EventEntryReport.aspx.cs" Inherits="Admin_Concert_EventEntryReport" %>

<%@ Register Src="~/Admin/Pager.ascx" TagPrefix="custom" TagName="Pager" %>
<%@ Register Assembly="Heidarpour.WebControlUI" Namespace="Heidarpour.WebControlUI" TagPrefix="rhp" %>

<%@ Register Assembly="DevExpress.Web.ASPxTreeList.v15.2, Version=15.2.4.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web.ASPxTreeList" TagPrefix="dx" %>
<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.4.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dx" %>
<%@ Register Assembly="DevExpress.Web.ASPxTreeList.v15.2" Namespace="DevExpress.Web.ASPxTreeList" TagPrefix="dx" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <script src="../../Themes/Admin/Js/Grid.js"></script>
    <script src="../../Themes/Public/scripts-main/jquery-3.2.1.min.js"></script>
    <link href="../../Themes/Admintheme/Styles/ReportCss.css" rel="stylesheet" />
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
            border: none !important;
        }

        .dxeListBoxItem {
            color: black !important;
        }

        .Search td {
            padding: 0 5px 0 0 !important;
        }
    </style>
    <style>
        /* استایل کلی برای گرید اصلی */
        .custom-grid {
            width: 100%;
            border-collapse: collapse;
            margin-bottom: 20px;
            font-family: Vazirmatn, Tahoma, sans-serif;
            font-size: 13px;
            direction: rtl;
        }

            .custom-grid th {
                background-color: #2980b9;
                color: white;
                padding: 10px;
                text-align: center;
                border: 1px solid #ddd;
            }

            .custom-grid td {
                padding: 10px;
                border: 1px solid #ddd;
                text-align: center;
                background-color: #fdfdfd;
            }

            .custom-grid tr:nth-child(even) {
                background-color: #f0f8ff;
            }

        .gridPager {
            text-align: center;
            padding: 10px;
        }

        /* استایل برای گرید داخلی صندلی‌ها */
        .grid {
            width: 100%;
            border-collapse: collapse;
            margin-top: 10px;
            font-size: 12px;
            direction: rtl;
        }

            .grid th {
                background-color: #3498db;
                color: #fff;
                padding: 8px;
                border: 1px solid #ccc;
            }

            .grid td {
                padding: 8px;
                border: 1px solid #ccc;
                text-align: center;
            }

        /* ردیف و صندلی به‌صورت یک سطر زیبا */
        .chair-row-full {
            background-color: #ecf0f1;
            /*padding: 10px 15px;*/
            margin: 5px 0;
            border-radius: 8px;
            font-weight: bold;
            color: #2c3e50;
            display: inline-block;
            width: 56px;
        }

        /* دکمه‌های ورود/عدم ورود */
        .entry-yes {
            background-color: #27ae60;
            color: white;
            border-radius: 50%;
            display: inline-block;
            width: 20px;
            height: 20px;
            text-align: center;
            font-size: 14px;
            line-height: 20px;
        }

        .entry-no {
            background-color: #c0392b;
            color: white;
            border-radius: 50%;
            display: inline-block;
            width: 20px;
            height: 20px;
            text-align: center;
            font-size: 14px;
            line-height: 20px;
        }
    </style>

    <script type="text/javascript">
        function SuccessSubmit() {
            window.top.window.RefreshPage();
        }

        function fail(Msg) {
            //success(Msg);
            alert(Msg);
        }




    </script>
    <script type="text/javascript">
        window.onload = function () {
            var el = document.getElementById('<%= txtSearchPlate.ClientID %>');
             if (el) {
                 el.focus();
                 setCaretToEnd(el); // برای اینکه مکان‌نما آخر متن باشه
             }
         };
       

</script>
    <script>
        $(document).ready(function () {
            var typingTimer;
            var doneTypingInterval = 500; // 0.5 ثانیه
            var lastFocusedId = null;

            function triggerFilter() {
                lastFocusedId = document.activeElement.id; // ذخیره ID کنترل فعلی
                __doPostBack('<%= btnFilter.UniqueID %>', '');
          }

          function setupFilterEvents() {
              var txtIds = ['<%= txtSearchPlate.ClientID %>', '<%= txtMobile.ClientID %>', '<%= txtFactorId.ClientID %>', '<%= txtCodeMeli.ClientID %>'];
              txtIds.forEach(function (id) {
                  $("#" + id).off("keyup.filterKeyup keydown.filterKeydown focus.filterFocus");

                  $("#" + id).on("focus.filterFocus", function () {
                      lastFocusedId = this.id; // ذخیره آخرین کنترل فوکوس شده
                  });

                  $("#" + id).on("keyup.filterKeyup", function () {
                      clearTimeout(typingTimer);
                      typingTimer = setTimeout(triggerFilter, doneTypingInterval);
                  });
                  $("#" + id).on("keydown.filterKeydown", function () {
                      clearTimeout(typingTimer);
                  });
              });
          }

          // بار اول وصل می‌کنیم
          setupFilterEvents();

          // بعد از هر Partial PostBack دوباره Event ها وصل می‌شوند و فوکوس باز می‌گردد
          Sys.WebForms.PageRequestManager.getInstance().add_endRequest(function () {
              setupFilterEvents();

              // بازگرداندن فوکوس و مکان‌نما
              if (lastFocusedId) {
                  var el = document.getElementById(lastFocusedId);
                  if (el) {
                      el.focus();
                      var len = el.value.length;
                      if (el.setSelectionRange) {
                          el.setSelectionRange(len, len);
                      } else if (el.createTextRange) {
                          var t = el.createTextRange();
                          t.collapse(true);
                          t.moveEnd('character', len);
                          t.moveStart('character', len);
                          t.select();
                      }
                  }
              }
          });
      });


    </script>




    <style>
        .mycheckbox input[type='checkbox'] {
            height: 12px;
            width: 12px;
            margin-bottom: 13px;
        }
    </style>

    <style>
        .NoshowInList {
            padding-top: 0px;
            text-align: center;
            font-style: normal;
            font-weight: normal;
            color: White;
            text-decoration: none;
            padding-left: 0px;
            padding-right: 41px;
            padding-top: 4px;
            padding-bottom: 4px;
            background-image: url('/Themes/Admin/Image/active.png');
            background-repeat: no-repeat;
            color: Black;
        }

        .showInList {
            padding-top: 0px;
            text-align: center;
            font-style: normal;
            font-weight: normal;
            color: White;
            text-decoration: none;
            padding-left: 0px;
            padding-right: 46px;
            padding-top: 3px;
            padding-bottom: 0px;
            background-image: url('/Themes/Admin/Image/inactive.png');
            background-repeat: no-repeat;
            color: Black;
        }

        .auto-style1 {
            height: 24px;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div id="Add" style="overflow: none; display: none">
    </div>
    <asp:Panel ID="Panel3" GroupingText="" Style="direction: rtl;"
        runat="server">
        <asp:UpdatePanel ID="UpdatePanel" runat="server" UpdateMode="Conditional">
            <Triggers>
                <asp:PostBackTrigger ControlID="imgbtnReportXls" />
                <asp:PostBackTrigger ControlID="imgbtnExport" />
                <%--<asp:AsyncPostBackTrigger ControlID="txtSearchPlate" EventName="TextChanged" />--%>
                <%--<asp:AsyncPostBackTrigger ControlID="btnSubmit" EventName="Click" />--%>
                <%--<asp:PostBackTrigger ControlID="drpCategory" />--%>
            </Triggers>
            <ContentTemplate>
                <asp:Panel ID="Panel1" GroupingText="" Style="direction: rtl" runat="server">
                    <asp:Panel ID="pnlSearch" GroupingText="جست و جو" Style="direction: rtl;" CssClass="innerserchdiv" runat="server">
                        <table class="Search search-wrapper">
                            
                            <tr>
                                 <td>پلاک خودرو
                                </td>
                                <td>
                                    <asp:TextBox ID="txtSearchPlate" runat="server" CssClass="form-control" placeholder="شماره پلاک را وارد کنید"></asp:TextBox>
                                </td>
                                <td>موبایل
                                </td>
                                <td>
                                    <asp:TextBox ID="txtMobile" Style="width: 200px" placeholder="شماره موبایل را وارد کنید" runat="server"></asp:TextBox>
                                </td>
                                <td></td>
                                <td></td>
                            </tr>
                            <tr>
                                <td class="auto-style1">کد ملی
                                </td>
                                <td class="auto-style1">
                                    <asp:TextBox ID="txtCodeMeli" placeholder="کد ملی را وارد کنید" Style="width: 200px" runat="server"></asp:TextBox>
                                </td>
                                <td class="auto-style1">شماره فاکتور
                                </td>
                                <td class="auto-style1">
                                    <asp:TextBox ID="txtFactorId"  placeholder="شماره فاکتور را وارد کنید" Style="width: 200px" runat="server"></asp:TextBox>
                                </td>
                                <td></td>
                                <td></td>
                            </tr>
                          
                           
                            <tr>
                                <td align="left">&nbsp;</td>
                                <td align="right" style="margin-top: 12px;">
                                    <asp:Button ID="btnFilter" runat="server" OnClick="btnFilter_Click" Style="display: none" />
                                    
                                </td>
                                <td></td>
                                <td>&nbsp;</td>
                                <td></td>
                                <td></td>
                            </tr>
                        </table>
                    </asp:Panel>

                </asp:Panel>
                <div class="DivFieldSection">
                    <asp:ImageButton ID="imgbtnExport" Width="32px" Height="32px" runat="server" ImageUrl="~/Themes/Admintheme/Image/excel.png" OnClick="imgbtnExport_Click" />
                </div>
                <asp:Panel ID="Panel2" GroupingText=" " Style="direction: rtl" runat="server" CssClass="table-data">

                    <asp:UpdateProgress ID="updateProgress" runat="server">
                        <ProgressTemplate>
                            <div>
                                <div class="raDiv">
                                </div>
                                <div class="raTransp">
                                </div>
                            </div>
                        </ProgressTemplate>
                    </asp:UpdateProgress>

                    <span style="color: #1e56ab; font-weight: bold; padding: 7px; float: right; font-size: 16px;">گزارش وضعیت ورود افراد </span>
                    <asp:Panel ID="pnlReport" Direction="RightToLeft" runat="server" GroupingText="">
                        <br />


                        <asp:GridView ID="grdEvent" runat="server" AutoGenerateColumns="False" CssClass="custom-grid"
                            DataKeyNames="FactorId" PagerStyle-CssClass="gridPager" PageSize="500" Style="width: 100%;"
                            Width="100%" AllowPaging="True" OnRowDataBound="grdEvent_RowDataBound" OnRowCommand="grdEvent_RowCommand" OnDataBound="grdEvent_DataBound" BackColor="White" BorderColor="White" BorderStyle="Ridge" BorderWidth="2px" CellPadding="3" CellSpacing="1" GridLines="None">

                            <Columns>
                                
                                <asp:BoundField HeaderText="شماره فاکتور" DataField="FactorId" />
                                <asp:BoundField HeaderText="نام" DataField="Name" />
                                <asp:BoundField HeaderText=" نام خانوادگی" DataField="LastName" />
                                <asp:BoundField HeaderText="موبایل" DataField="Mobile" />
                                <asp:BoundField HeaderText="کد ملی" DataField="NationalCode" />
                                <asp:BoundField HeaderText="نام خودرو" DataField="NameOfCar" />
                                <asp:BoundField HeaderText="شماره پلاک" DataField="NumberOfCar" />
                               
                                <asp:TemplateField HeaderText="وضعیت ورود">
                                    <ItemTemplate>

                                        <asp:LinkButton ID="btnEntryFactor" runat="server" CommandArgument='<%#Eval("FactorId").ToString()+"~"+Eval("Enter").ToString() %>' CommandName="Entry" CssClass='<%#FindCssClass(Eval("Enter")) %>'></asp:LinkButton>
                                    </ItemTemplate>
                                </asp:TemplateField>

                            </Columns>
                            <EmptyDataTemplate>
                                اطلاعاتی برای نمایش وجود ندارد
                            </EmptyDataTemplate>
                            <FooterStyle BackColor="#C6C3C6" ForeColor="Black" />
                            <HeaderStyle BackColor="#4A3C8C" Font-Bold="True" ForeColor="#E7E7FF" />
                            <PagerStyle CssClass="gridPager" BackColor="#C6C3C6" ForeColor="Black" HorizontalAlign="Right" />
                            <RowStyle BackColor="#DEDFDE" ForeColor="Black" />
                            <SelectedRowStyle BackColor="#9471DE" Font-Bold="True" ForeColor="White" />
                            <SortedAscendingCellStyle BackColor="#F1F1F1" />
                            <SortedAscendingHeaderStyle BackColor="#594B9C" />
                            <SortedDescendingCellStyle BackColor="#CAC9C9" />
                            <SortedDescendingHeaderStyle BackColor="#33276A" />
                        </asp:GridView>
                        <div class="footer-data">
                            <asp:PlaceHolder ID="Pg" runat="server">
                                <custom:Pager ID="custPager" runat="server" NewPageSize="1" OnPageChanged="custPager_PageChanged" />
                            </asp:PlaceHolder>
                        </div>


                    </asp:Panel>



                    <br />
                    <div style="text-align: left" runat="server" visible="false">

                        <asp:ImageButton ID="imgbtnReportXls" Width="40px" Height="40px" runat="server" ImageUrl="~/Themes/Admintheme/Image/excel.png" OnClick="ExportExcel" />
                    </div>

                </asp:Panel>
            </ContentTemplate>
        </asp:UpdatePanel>

    </asp:Panel>
    <script type="text/javascript">
        function PrintPanel() {
            var panel = document.getElementById("<%=pnlReport.ClientID %>");
            var printWindow = window.open('', '', 'height=400,width=800');
            printWindow.document.write('<html><head><title>چاپ گزارش</title>');
            printWindow.document.write('</head><body style=Direction:rtl>');
            printWindow.document.write(panel.innerHTML);
            printWindow.document.write('</body></html>');
            printWindow.document.close();
            setTimeout(function () {
                printWindow.print();
            }, 500);
            return false;
        }
    </script>
    <script type="text/javascript">
        $(document).ready(function () {
            $("#Add").dialog({
                autoOpen: false,
                width: 800,
                modal: true


            });
        });

        function pageLoad(sender, args) {
            if (args.get_isPartialLoad()) {
                $("#Add").dialog({
                    autoOpen: false,
                    width: 800,
                    modal: true


                });
            }
        }
        $(document).ready(function () {
            var typingTimer;
            var doneTypingInterval = 500; // 0.5 ثانیه تا بعد از تایپ، PostBack اتفاق بیفته

            function triggerFilter() {
                __doPostBack('<%= btnFilter.UniqueID %>', '');
            }

            function setupFilterEvents(txtId) {
                $("#" + txtId).on("keyup", function () {
                    clearTimeout(typingTimer);
                    typingTimer = setTimeout(triggerFilter, doneTypingInterval);
                });

                $("#" + txtId).on("keydown", function () {
                    clearTimeout(typingTimer);
                });
            }

            setupFilterEvents('<%= txtSearchPlate.ClientID %>');
            setupFilterEvents('<%= txtMobile.ClientID %>');
    setupFilterEvents('<%= txtFactorId.ClientID %>');
            setupFilterEvents('<%= txtCodeMeli.ClientID %>');
        });

    </script>
    
</asp:Content>

