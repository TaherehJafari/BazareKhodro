<%@ Page Title="" Language="C#" Culture="en-US" UICulture="en-US" AutoEventWireup="true" CodeFile="EventDayAdd.aspx.cs" Inherits="Admin_Concert_EventDayAdd" %>

<%@ Register Assembly="TimePicker" Namespace="MKB.TimePicker" TagPrefix="cc1" %>
<%@ Register Assembly="Heidarpour.WebControlUI" Namespace="Heidarpour.WebControlUI" TagPrefix="rhp" %>
<%@ Register Assembly="HRaz.MessageBox" Namespace="HRaz.MessageBox" TagPrefix="MSG" %>
<%@ Register Assembly="DevExpress.Web.ASPxHtmlEditor.v15.2, Version=15.2.4.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web.ASPxHtmlEditor" TagPrefix="dx" %>
<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.4.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web" TagPrefix="dx" %>
<%@ Register Assembly="DevExpress.Web.ASPxSpellChecker.v15.2, Version=15.2.4.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web.ASPxSpellChecker" TagPrefix="dx" %>
<%@ Register Assembly="DevExpress.Web.ASPxSpellChecker.v15.2" Namespace="DevExpress.Web.ASPxSpellChecker" TagPrefix="dx" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>

<asp:content id="Content1" contentplaceholderid="head" runat="Server">
    <script src="../../Themes/Admin/Js/Grid.js"></script>
    <link href="../../Themes/Admin/Styles/Grid.css" rel="stylesheet" />
    <link href="../../Themes/Admin/Styles/FullStyle.css" rel="stylesheet" />
     
    <style type="text/css">
        span.valerror[style*="inline"] {
            display: block !Important;
            background-color: Yellow;
            border: 1px solid #cccccc;
            font-size: .9em;
        }
        label {color:black !important;
        }
    </style>
    <script type="text/javascript">
        function SelectAllCheckboxes(chk) {
            // alert($('.grd').length);
            $('.grd').find("input:checkbox[Id*=chbSelect]").each(function () {

                if (this != chk) {
                    this.checked = chk.checked;
                }
            });
        }

        function DeleteAll(chk) {
            var isSelected = 0;
            $('.grd').find("input:checkbox[Id*=chbSelect]").each(function () {
                if (this.checked == true) {
                    isSelected = 1;
                }
            });
            if (isSelected == 0) {
                alert('هیچ سطری انتخاب نشده است ');
                return false;
            }

        }

        function SelectAllCheckboxes2(chk) {
            // alert($('.grd').length);
            $('.grdblock').find("input:checkbox[Id*=chbDelete]").each(function () {

                if (this != chk) {
                    this.checked = chk.checked;
                }
            });
        }
        function DeleteAll2(chk) {
            var isSelected = 0;
            $('.grdblock').find("input:checkbox[Id*=chbDelete]").each(function () {
                if (this.checked == true) {
                    isSelected = 1;
                }
            });
            if (isSelected == 0) {
                alert('هیچ سطری انتخاب نشده است ');
                return false;
            }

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
    </script>

    <script type="text/javascript">

        function OnNodesTreeViewNodeClick(s, e) {

            $.ajax({
                dataType: "json",
                type: "POST",
                url: "EventDayAdd.aspx/CheckType",
                data: '{HallId: ' + e.node.name + '}',
                contentType: "application/json; charset=utf-8",

                success: function (response) {
                    if (response.d) {

                        ddNodes.SetKeyValue(e.node.name);
                        ddNodes.SetText(e.node.GetText());
                        ddNodes.HideDropDown();

                    }
                    else {
                        alert('کاربر گرامی ، شما فقط قادر به انتخاب سالن می باشید');
                    }

                },
                error: function (err) {
                    alert('دوباره تلاش کنید')

                    return;
                }
            });

        }
         <%-- function GetDropDownData() {
              // Get the DropDownList.
              
              var ddlTestDropDownListXML = $('#dd');
              var txtdate1 = document.getElementById('<%=dd.ClientID%>');    
              alert(txtdate1)
              // Provide Some Table name to pass to the WebMethod as a paramter.
              var tableName = "someTableName";

              $.ajax({
                  type: "POST",
                  url: "EventDayAdd.aspx/GetDropDownItems",
                  data: '{tableName: "' + tableName + '"}',
                  contentType: "application/json; charset=utf-8",
                  dataType: "json",
                  success: function (response) {
                      alert(response.d);
                     
                      // Now find the Table from response and loop through each item (row).
                      $(response.d).find(tableName).each(function () {
                          // Get the OptionValue and OptionText Column values.
                          var OptionValue = $(this).find('Value').text();
                          var OptionText = $(this).find('Name').text();

                          // Create an Option for DropDownList.
                          var option = $("<option>" + OptionText + "</option>");
                          option.attr("value", OptionValue);

                          ddlTestDropDownListXML.append(option);
                      });
                  },
                  failure: function (response) {
                      alert(response.d);
                  }
              });
          }--%>
        function OnKeyDownCmb(s, e) {

            if (e.htmlEvent.keyCode == 46 || e.htmlEvent.keyCode == 8) {
                ddNodes.SetKeyValue(null);

            }
        }

    </script>
    <script type="text/javascript">

        function onUpdating() {
            // get the divImage

            var panelProg = $('#divImage');
            var foo = document.getElementById('divImage');

            if (foo.style.display == '' || foo.style.display == 'none') {
                foo.style.display = 'block';
            }
            else {
                foo.style.display = 'none';
            }

            var x = document.getElementById('lblText');
            lbl.innerHTML = '';

        }

        function onUpdated() {
            // get the divImage
            var panelProg = $('divImage');
            // set it to invisible
            panelProg.style.display = 'none';
        }


    </script>
</asp:content>
<asp:content id="Content2" contentplaceholderid="ContentPlaceHolder1" runat="Server">
    <div id="Add" style="overflow: none; display: none">
    </div>
    <div style="text-align: left;">
        <asp:ImageButton ID="btnBack" ImageUrl="~/Themes/Admintheme/Image/back.png"
            data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="بازگشت" ToolTip="بازگشت"
            runat="server" />
    </div>
    <asp:UpdatePanel ID="update" runat="server">
        <%--<Triggers>
                   <asp:AsyncPostBackTrigger ControlID="chCheckboxExpire" />
                 </Triggers>--%>
        <%--  <Triggers>
             <asp:AsyncPostBackTrigger ControlID="ddNodes" EventName="SelectedIndexChanged" />
                
            </Triggers>--%>
        <ContentTemplate>
            <asp:Panel ID="Panel1" GroupingText="" Style="direction: rtl; background-color: white; padding: 10px;" runat="server">
                  <asp:Label ID="lblText" runat="server" Text=""></asp:Label>
                            <div id="divImage" style="display: none">

                                <asp:Image ID="img1" runat="server" ImageUrl="../../Themes/Concert/images/loading1.gif" />
                               
                            </div>
                <table style="width:97%">
                    <tr>
                        <td colspan="2">
                            <h4 style="width: 100%; text-align: right; color: red; padding: 5px;">
                                <asp:Label ID="lblEventName" runat="server" Text=" اطلاعات سانس جدید"></asp:Label></h4>
                        </td>
                    </tr>
                    <tr>
                        <td>عنوان سانس  :
                        </td>
                        <td align="right">
                            <asp:TextBox ID="tbEventDayName" Style="min-height: 30px !important" runat="server"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="RfvEventDayName" runat="server" Display="Dynamic" ForeColor="Red" ValidationGroup="validationGroup1" ControlToValidate="tbEventDayName" Text="*" ErrorMessage="*"></asp:RequiredFieldValidator>
                        </td>

                    </tr>
                    <asp:PlaceHolder ID="Plccategory" runat="server">
                               <tr>
                        <td>دسته بندی   :
                        </td>
                        <td align="right">
                            <asp:DropDownList ID="drpCategory" Width="150px"  runat="server"></asp:DropDownList>
                                                 </td>

                    </tr>
                        </asp:PlaceHolder>
                    <tr>
                        <td>سالن اجرا  :
                        </td>
                        <td align="right">
                            <%--<dx:ASPxComboBox ID="drpHall" Style="margin-bottom: 7px;" Width="240px" RightToLeft="True" IncrementalFilteringMode="Contains" OnSelectedIndexChanged="drpHall_SelectedIndexChanged" AutoPostBack="true" CssClass="combodevex"  runat="server" ValueType="System.String"></dx:ASPxComboBox>--%>
                            <div style="display:inline-block">
                            <dx:ASPxDropDownEdit ID="ddNodes" AutoPostBack="true" Style="display: inline-block; margin-bottom: 7px; border: 1px solid black !important; background-color: #eee6; padding: 5px;" runat="server" ClientInstanceName="ddNodes" RightToLeft="True" IncrementalFilteringMode="Contains" CssClass="combodevex" Width="200px" PopupVerticalAlign="BottomSides">
                                <ClientSideEvents KeyDown="OnKeyDownCmb" />
                                <DropDownWindowTemplate>
                                    <dx:ASPxTreeView ID="tvNodes" runat="server" ClientInstanceName="tvNodes" RightToLeft="True" ToolTip="Type" KeyFieldName="Id" ParentFieldName="ParentId" OnNodeClick="tvNodes_NodeClick"
                                        AllowSelectNode="False">
                                        <ClientSideEvents NodeClick="OnNodesTreeViewNodeClick" />
                                    </dx:ASPxTreeView>
                                </DropDownWindowTemplate>
                            </dx:ASPxDropDownEdit>
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" Display="Dynamic" ForeColor="Red" ValidationGroup="validationGroup1" ControlToValidate="ddNodes" Text="*" ErrorMessage="*"></asp:RequiredFieldValidator>
                                </div>
                            <%--<div class="col-md-6" style="display: table-cell;vertical-align: top;">--%>
                         <%--   <asp:Panel ID="Panel2" runat="server">
                                <div class="col-md-2 form-control ">--%>
                            <div style="display:inline-block;color:black !important">
                                   <dx:ASPxComboBox ID="drpHallCategory" Style="margin-bottom: 7px;" AutoPostBack="true" Width="240px" RightToLeft="True" OnSelectedIndexChanged="drpCategory_SelectedIndexChanged" IncrementalFilteringMode="Contains" CssClass="combodevex" runat="server" ValueType="System.String" Caption="جستجوی سالن"></dx:ASPxComboBox>
                                </div>

                               <%-- </div>
                            </asp:Panel>--%>
                      <%--  </div>--%>
               

                        </td>

                    </tr>
                    <tr>
                        <td colspan="2" >
                              <%--       <div>--%>
                          
                       <%-- </div>--%>
                        </td>
                        
                    </tr>
                    <tr>
                        <td>شروع سانس : </td>
                        <td>
                            <table style="width: 100%">
                                <tr>
                                    <td style="width: 40%" align="right">
                                        <rhp:DatePicker ID="StartDate" runat="server" DatePersian="" LabelText=""
                                            lang="fa-IR" MaxLength="10" placeholder="آیکون را کلیک نمایید" ShowOthers="False"
                                            ShowWeekNumbers="False" ToolTip="برای انتخاب روی آیکون کلیک نمایید"></rhp:DatePicker>
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ControlToValidate="StartDate" Display="Dynamic" ErrorMessage="*" ForeColor="Red" ValidationGroup="validationGroup1"></asp:RequiredFieldValidator>

                                    </td>
                                    <td style="width:60%;text-align:right;padding-left:311px" dir="ltr">
                                        <cc1:TimeSelector ID="TimeSelectorStart" runat="server" Hour="12" AllowSecondEditing="true"
                                            AmPm="AM" Minute="00" Second="00">
                                        </cc1:TimeSelector>
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator4" runat="server" ControlToValidate="TimeSelectorStart" Display="Dynamic" ErrorMessage="*" ForeColor="Red" ValidationGroup="validationGroup1"></asp:RequiredFieldValidator>

                                    </td>
                                </tr>
                            </table>




                        </td>
                    </tr>

                    <tr>
                        <td>اتمام سانس  :</td>
                        <td>
                            <table style="width:100%">
                                <tr>
                                    <td style="width: 40%" align="right">
                                        <rhp:DatePicker ID="EndDate" runat="server" DatePersian="" LabelText=""
                                            lang="fa-IR" MaxLength="10" placeholder="آیکون را کلیک نمایید" ShowOthers="False"
                                            ShowWeekNumbers="False" ToolTip="برای انتخاب روی آیکون کلیک نمایید"></rhp:DatePicker>
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ControlToValidate="EndDate" Display="Dynamic" ErrorMessage="*" ForeColor="Red" ValidationGroup="validationGroup1"></asp:RequiredFieldValidator>


                                    </td>
                                    <td style="width:60%;text-align:right;padding-left:311px;" dir="ltr">
                                        <cc1:TimeSelector ID="TimeSelectorEnd" runat="server" Hour="12" AllowSecondEditing="true"
                                            AmPm="AM" Minute="00" Second="00">
                                        </cc1:TimeSelector>
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator6" runat="server" ControlToValidate="TimeSelectorEnd" Display="Dynamic" ErrorMessage="*" ForeColor="Red" ValidationGroup="validationGroup1"></asp:RequiredFieldValidator>
                                    </td>
                                </tr>
                            </table>



                        </td>
                    </tr>
                    
                    <tr>
                        <td style="direction:rtl" > فعال بودن زمان اتمام بلیت فروشی سایت <asp:CheckBox id="CheckboxExpire"  AutoPostBack="true" runat="server" OnCheckedChanged="chCheckboxExpire_CheckedChanged"></asp:CheckBox>  </td>
                        <td>
                            <table id="tblExpire" runat="server" visible="false" style="width:100%">
                                <tr>
                                   
                                    <td colspan="2" style="width:60%;text-align:right;" dir="ltr">
                                        <cc1:TimeSelector ID="TimeSelectorExpire"  runat="server" Hour="12" AllowSecondEditing="true"
                                            AmPm="AM" Minute="00" Second="00">
                                        </cc1:TimeSelector>
                                        <span style="color:darkblue">[درصورت تعیین کردن زمان برای اتمام بلیت فروشی سایت ،فروش بلیت از طریق سایت در زمان ذکر شده به پایان می رسد]</span>
                                    </td>
                                </tr>
                            </table>



                        </td>
                    </tr>

                    <tr>
                        <td>فعال بودن محدودیت تک صندلی :
                        </td>
                        <td dir="rtl" style="text-align: right;">
                            <asp:CheckBox ID="chOneChairEnable" runat="server" Checked="True" ></asp:CheckBox>

                        </td>
                    </tr>
                    <tr>
                        <td>فعال بودن :
                        </td>
                        <td style="text-align: right;">
                            <asp:CheckBox ID="chIsEnable" runat="server"></asp:CheckBox>

                        </td>
                    </tr>
                     <tr>
                        <td>نمایش سانس :
                        </td>
                        <td style="text-align: right;">
                            <asp:CheckBox ID="chDisplay" runat="server"></asp:CheckBox>

                        </td>
                    </tr>
                    <tr>
                        <td>فعال برای مدیریت :
                        </td>
                        <td style="text-align: right;">
                            <asp:CheckBox ID="chIsActiveForAdmin" runat="server"></asp:CheckBox>

                        </td>
                    </tr>
                    <tr>
                        <td>نمایش تخفیف :
                        </td>
                        <td style="text-align: right;">
                            <asp:CheckBox ID="chShowDiscount" runat="server"></asp:CheckBox>

                        </td>
                    </tr>
                    <tr id="trAcountDiscont" runat="server" >
                        <td>پرداخت مبلغ با اعتبار کد تخفیف :
                        </td>
                        <td style="text-align: right;">
                            <asp:CheckBox ID="chReducedAmountWithDiscount" runat="server"></asp:CheckBox>
                            <span style="color:darkblue">
                           [ &nbsp;در صورت انتخاب ، وارد کردن کد تخفیف برای خرید بلیت اجباری بوده و مبلغ قابل پرداخت باید درصدی&nbsp; از اعتبار کد تخفیف باشد.]</span></td>
                    </tr>

                    <tr>
                        <td>توضیحات :
                        </td>
                        <td style="text-align:right;" >
                            <asp:TextBox ID="tbDescription" runat="server" Rows="3" Columns="50" style="width: 50% !important;" TextMode="MultiLine"></asp:TextBox>


                        </td>
                    </tr>
                     <tr>
                        <td>متن آلارم سانس :
                        </td>
                        <td style="text-align:right;" >
                            <asp:TextBox ID="txtAlarm" runat="server" Rows="3" Columns="50" style="width: 50% !important;" TextMode="MultiLine"></asp:TextBox>


                        </td>
                    </tr>
                </table>

                <div id="divBlock" runat="server">
                    <div style="width: 100%; text-align: right; color: red; border-bottom: 1px solid; margin-bottom: 10px;">
                        <h4>تعیین جایگاه ها</h4>
                    </div>

                    <table style="width: 100%">
                        <tr>
                            <td style="width: 40%; vertical-align: top; text-align: center; border: 1px solid #ccc;">
                                <h5 style="background: #ecc85c; margin: 0; padding: 5px;">جایگاه های موجود</h5>
                                <div>
                                    <div style="display: inline-block;">موقعیت جایگاه :</div>
                                    <div style="display: inline-block;">
                                        <asp:DropDownList ID="drpPosition" Width="80px" runat="server" AutoPostBack="True" OnSelectedIndexChanged="drpPosition_SelectedIndexChanged"></asp:DropDownList>

                                    </div>
                                </div>
                                <asp:GridView ID="grvBlock" CssClass="grd" runat="server" EmptyDataText="جایگاهی برای نمایش وجود ندارد" AutoGenerateColumns="False" CellPadding="4" ForeColor="#333333" GridLines="None" Width="100%" OnRowCommand="grvBlock_RowCommand">
                                    <AlternatingRowStyle BackColor="White" ForeColor="#284775" />
                                    <Columns>
                                        <asp:TemplateField ItemStyle-Width="6%">
                                            <HeaderTemplate>
                                                <table cellpadding="0" cellspacing="0" style="width: 100%">
                                                    <tr>
                                                        <td>
                                                            <asp:CheckBox ID="chbSelectAll" onclick="javascript:SelectAllCheckboxes(this);" runat="server" />
                                                        </td>
                                                        <td>
                                                            <asp:ImageButton ID="imgBtnDelete" CommandName="SelectAllRow" Style="width: 25px; margin-right: 2px; cursor: pointer"
                                                                ImageUrl="../../Themes/Admintheme/Image/icon1.png"
                                                                data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="انتخاب" ToolTip="انتخاب"
                                                                OnClientClick="javascript:return DeleteAll(this)" runat="server" />
                                                        </td>
                                                    </tr>
                                                </table>
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <asp:CheckBox ID="chbSelect" runat="server" />
                                                <asp:Label ID="lblBlockId" runat="server" Visible="false" Text='<%# Eval("BlockID").ToString() %>'></asp:Label>
                                                <asp:Label ID="lblBlockName" runat="server" Visible="false" Text='<%# Eval("BlockName").ToString() %>'></asp:Label>
                                                <asp:Label ID="lblDirection" runat="server" Visible="false" Text='<%# Eval("Direction").ToString() %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:BoundField DataField="RowNumber" HeaderText="ردیف" SortExpression="RowNumber">
                                            <ItemStyle HorizontalAlign="Center" />
                                        </asp:BoundField>
                                        <asp:BoundField DataField="BlockName" HeaderText="عنوان جایگاه" SortExpression="BlockName">
                                            <ItemStyle HorizontalAlign="Center" />
                                        </asp:BoundField>

                                    </Columns>
                                    <EditRowStyle BackColor="#999999" />
                                    <FooterStyle BackColor="#5D7B9D" Font-Bold="True" ForeColor="White" />
                                    <HeaderStyle BackColor="#5D7B9D" Font-Bold="True" ForeColor="White" />
                                    <PagerStyle BackColor="#284775" ForeColor="White" HorizontalAlign="Center" />
                                    <RowStyle BackColor="#F7F6F3" ForeColor="#333333" />
                                    <SelectedRowStyle BackColor="#E2DED6" Font-Bold="True" ForeColor="#333333" />
                                    <SortedAscendingCellStyle BackColor="#E9E7E2" />
                                    <SortedAscendingHeaderStyle BackColor="#506C8C" />
                                    <SortedDescendingCellStyle BackColor="#FFFDF8" />
                                    <SortedDescendingHeaderStyle BackColor="#6F8DAE" />
                                </asp:GridView>
                            </td>
                            <td style="width: 60%; vertical-align: top; text-align: center; border: 1px solid #ccc;">
                                <h5 style="background: #66d689; margin: 0; padding: 5px;">جایگاه های انتخابی</h5>
                                <asp:GridView ID="grvSelectBlock" CssClass="grdblock" runat="server" EmptyDataText="جایگاهی برای نمایش وجود ندارد" AutoGenerateColumns="False" CellPadding="4" ForeColor="#333333" GridLines="None" Width="100%" OnRowCommand="grvSelectBlock_RowCommand" OnRowDataBound="OnRowDataBound">
                                    <AlternatingRowStyle BackColor="White" ForeColor="#284775" />
                                    <Columns>
                                        <asp:TemplateField ItemStyle-Width="6%">
                                            <HeaderTemplate>
                                                <table cellpadding="0" cellspacing="0" style="width: 100%">
                                                    <tr>
                                                        <td>
                                                            <asp:CheckBox ID="chbSelectAll" onclick="javascript:SelectAllCheckboxes2(this);" runat="server" />
                                                        </td>
                                                        <td>
                                                            <asp:ImageButton ID="imgBtnDelete" CommandName="DeleteAllRow" ImageUrl="~/Themes/Admintheme/Image/Grid/deletet.png"
                                                                data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="حذف" ToolTip="حذف"
                                                                OnClientClick="javascript:return DeleteAll2(this)" runat="server" Visible='<%#(bool)Check(1) %>' />
                                                        </td>
                                                    </tr>
                                                </table>
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <asp:CheckBox ID="chbDelete" runat="server" />
                                                <asp:Label ID="lblBlockId" runat="server" Visible="false" Text='<%# Eval("BlockID").ToString() %>'></asp:Label>
                                                <asp:Label ID="lbledbId" runat="server" Visible="false" Text='<%# Eval("edbId") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:BoundField DataField="BlockName" HeaderText="عنوان جایگاه" SortExpression="BlockName">
                                            <ItemStyle HorizontalAlign="Center" />
                                        </asp:BoundField>
                                        <asp:BoundField DataField="PositionName" HeaderText="موقعیت جایگاه" SortExpression="PositionName">
                                            <ItemStyle HorizontalAlign="Center" />
                                        </asp:BoundField>
                                        <asp:BoundField DataField="Direction" ItemStyle-Width="25%" HeaderText="جهت چیدمان صندلی ها" SortExpression="Direction">
                                            <ItemStyle HorizontalAlign="Center" />
                                        </asp:BoundField>
                                        <asp:TemplateField>
                                            <HeaderTemplate>
                                                <table cellpadding="0" cellspacing="0" style="width: 100%">
                                                    <tr>

                                                        <td>فیمت پیش فرض
                                                        </td>
                                                    </tr>
                                                </table>
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <asp:Label ID="lblChairTypeId" Visible="false" runat="server" Text='<%# Eval("ChairTypeId").ToString() %>'></asp:Label>
                                                <asp:DropDownList ID="ddlChairType" Width="100px" CssClass="textboxx" runat="server">
                                                </asp:DropDownList>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="وضعیت جایگاه">
                                            <ItemTemplate>
                                                <asp:Label ID="lblBlockEnable" Visible="false" runat="server" Text='<%# Eval("Enable").ToString() %>'></asp:Label>
                                                <asp:DropDownList ID="ddlEnableStatus" Width="100px" CssClass="textboxx" runat="server">
                                                </asp:DropDownList>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                    </Columns>
                                    <EmptyDataTemplate>هیچ جایگاهی انتخاب نشده است</EmptyDataTemplate>
                                    <EditRowStyle BackColor="#999999" />
                                    <FooterStyle BackColor="#5D7B9D" Font-Bold="True" ForeColor="White" />
                                    <HeaderStyle BackColor="#5D7B9D" Font-Bold="True" ForeColor="White" />
                                    <PagerStyle BackColor="#284775" ForeColor="White" HorizontalAlign="Center" />
                                    <RowStyle BackColor="#F7F6F3" ForeColor="#333333" />
                                    <SelectedRowStyle BackColor="#E2DED6" Font-Bold="True" ForeColor="#333333" />
                                    <SortedAscendingCellStyle BackColor="#E9E7E2" />
                                    <SortedAscendingHeaderStyle BackColor="#506C8C" />
                                    <SortedDescendingCellStyle BackColor="#FFFDF8" />
                                    <SortedDescendingHeaderStyle BackColor="#6F8DAE" />
                                </asp:GridView>
                            </td>
                        </tr>
                    </table>
                </div>

                <div>
                    <br />
                    <asp:LinkButton ID="btnInsert" runat="server" ValidationGroup="validationGroup1" CssClass="btn b3" OnClick="btnInsert_Click"> ثبت اطلاعات سانس</asp:LinkButton>
                    <br />
                    <MSG:MessageBox ID="MessageBox" runat="server" CloseMessage="بستن" Message="خطا."
                        MessageType="Submit" Visible="False" />
                </div>
                <br />
                <br />
            </asp:Panel>
        </ContentTemplate>
    </asp:UpdatePanel>
     <cc1:UpdatePanelAnimationExtender ID="UpdatePanelAnimationExtender1"
            TargetControlID="update" runat="server">
            <Animations>
            <OnUpdating>
               <Parallel duration="0">
                    <ScriptAction Script="onUpdating();" />
                   <%-- <EnableAction AnimationTarget="btnInvoke" Enabled="false" />--%>                   
                </Parallel>
            </OnUpdating>
            <OnUpdated>
                <Parallel duration="0">
                    <ScriptAction Script="onUpdated();" />
                    <%--<EnableAction AnimationTarget="btnInvoke" Enabled="true" />--%>
                </Parallel>
            </OnUpdated>
            </Animations>
        </cc1:UpdatePanelAnimationExtender>
</asp:content>

