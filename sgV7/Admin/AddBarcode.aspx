<%@ Page Language="C#" AutoEventWireup="true" CodeFile="AddBarcode.aspx.cs" Inherits="Admin_AddBarcode" %>

<%@ Register Assembly="DevExpress.Web.ASPxTreeList.v15.2, Version=15.2.4.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web.ASPxTreeList" TagPrefix="dx" %>
<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.4.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dx" %>
<%@ Register Assembly="DevExpress.Web.ASPxTreeList.v15.2" Namespace="DevExpress.Web.ASPxTreeList" TagPrefix="dx" %>
<%@ Register Assembly="Heidarpour.WebControlUI" Namespace="Heidarpour.WebControlUI" TagPrefix="rhp" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <link href="../Themes/Admin/Styles/Grid.css" rel="stylesheet" />
    <script src="../Themes/Admin/Js/jquery.min.js"></script>
    <script src="../Themes/Admin/Js/jquery.blockUI.js"></script>
    <link href="/Themes/Public/bootstrap/css/bootstrap.rtl.min.css" rel="stylesheet" />

    <title></title>
    <script type="text/javascript">
        function SuccessSubmit() {
            window.top.window.RefreshPage();
        }

        function fail(Msg) {
            alert(Msg);
        }
    </script>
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



        /*.bg-odd:nth-last-of-type(2n) {
            background: #e6e6e6;
            border-bottom: 1px solid #ccc;
                padding-bottom: 15px;
        }*/
    </style>
    <script type="text/javascript">
        //function SetValueDropDown(Id, Title) {
        //    ddNodes.SetKeyValue(Id);
        //    //ddNodes.SetValue(null);
        //    ddNodes.SetText(Title);

        //}



        function OnNodesTreeViewNodeClick(s, e) {

            $.ajax({
                dataType: "json",
                type: "POST",
                url: "AddBarcode.aspx/CheckType",
                data: '{Id: ' + e.node.name + '}',
                contentType: "application/json; charset=utf-8",

                success: function (response) {
                    if (response.d) {

                        ddNodes.SetKeyValue(e.node.name);
                        ddNodes.SetText(e.node.GetText());
                        ddNodes.HideDropDown();
                        document.getElementById('btnSubmit').focus();

                    }
                    //else {
                    //    alert('کاربر گرامی ، شما فقط قادر به انتخاب این گزینه نمی باشید');

                    //}

                },
                error: function (err) {
                    alert('دوباره تلاش کنید')

                    return;
                }
            });

        }
        //function OnNodesTreeViewNodeClick(s, e) {
        //    ddNodes.SetKeyValue(e.node.name);
        //    //ddNodes.SetValue(null);
        //    ddNodes.SetText(e.node.GetText());
        //    ddNodes.HideDropDown();

        //}

        function OnKeyDownCmb(s, e) {

            if (e.htmlEvent.keyCode == 46 || e.htmlEvent.keyCode == 8) {
                ddNodes.SetKeyValue(null);

            }

        }

    </script>
    <script type="text/javascript">
        $(document).ready(function () {
            var Text = $(this).val();
            $(".Txt1").keypress(function (event) {
                alert('s')
                if (event.which == 13) {
                    //    
                    //    if (!Text.match(/^\d{5}$/) || $(this).val() == null) { // EDIT Text.match(Regular Express According to your Need!
                    //        alert("Invalid");
                    //    } else {
                    //alert("Valid");
                    // It will be Valid According to Regular Express .match object.
                    //For Example I wrote RegExp for 5 Digit it will Valid when User will write 5 Digits.
                    //event.preventDefault();
                    alert('dddd')
                    //$(".Txt2").focus();
                }
                // }
            });
            $(".Txt2").keypress(function (event) {
                //var Text = $(this).val();
                if (event.which == 13) {
                    //  alert('ffffff')
                    //if (!Text.match(/^\d{5}$/) || $(this).val() == null) { // EDIT Text.match(Regular Express According to your Need!
                    //    alert("Invalid");
                    //} else {
                    //    alert("Valid");
                    // It will be Valid According to Regular Express .match object.
                    //For Example I wrote RegExp for 5 Digit it will Valid when User will write 5 Digits.
                    //event.preventDefault();
                    //$(".Txt3").focus();
                    //}
                }
            });
             //$(".Txt3").keypress(function (event) {
             //    //var Text = $(this).val();
             //    if (event.which == 13) {
             //        //if (!Text.match(/^\d{5}$/) || $(this).val() == null) { // EDIT Text.match(Regular Express According to your Need!
             //        //    alert("Invalid");
             //        //} else {
             //        //    alert("Valid");
             //            // It will be Valid According to Regular Express .match object.
             //            //For Example I wrote RegExp for 5 Digit it will Valid when User will write 5 Digits.
             //            event.preventDefault();
             //            $(".Txt4").focus();
             //        }
             //    //}
             //});
             // AND So... on..

      //   });
    </script>
    <script>
         //function EnterToClick() {
         //    if (event.keyCode == 13) {

         //        var strId = event.srcElement.id;
         //        event.returnValue = false;
         //        event.cancel = true;
         //        document.getElementById('btnSubmit').click();
         //      //  alert(strId)
         //        //if (strId == 'mytextboxid') {
         //        //    document.getElementById('mybuttonid').click();
         //        //}
         //        //else if (strId == 'mytextboxid2') {
         //        //    document.getElementById('mybuttonid').click();
         //        //}
         //    }
         //}
    </script>
</head>
<body>
    <%--  onkeydown= "AnyInput_KeyDown(event,'btnSubmit');" --%>
    <form id="form1" runat="server">

        <asp:ScriptManager ID="ScriptManager1" runat="server">
        </asp:ScriptManager>
        <asp:UpdatePanel ID="UpdatePanel" runat="server" UpdateMode="Conditional">
            <ContentTemplate>
                <%--<asp:Panel DefaultButton="btnSubmit" runat="server">--%>
                    <div style="padding: 20px" class="DivFieldsContainerSection">
                        <div id="divType" style="margin-bottom: 12px" runat="server" class="Clear">
                            <div class="divRight" style="width: 600px">
                                <div class="DivFieldSection">
                                    <asp:RadioButtonList ID="rblSelect" runat="server" RepeatDirection="Horizontal" AutoPostBack="True" OnSelectedIndexChanged="rblSelect_SelectedIndexChanged">
                                        <asp:ListItem Selected="True" Value="0">ایجاد خودکار</asp:ListItem>
                                        <asp:ListItem Value="1">ایجاد دستی</asp:ListItem>
                                    </asp:RadioButtonList>
                                </div>
                            </div>

                        </div>

                        <div id="divTypeBarcode" style="margin-bottom: 12px" runat="server" class="Clear">
                            <div class="divRight" style="width: 600px">
                                <div class="DivFieldSection">
                                    <asp:RadioButtonList ID="rbltype" runat="server" RepeatDirection="Horizontal" AutoPostBack="True" OnSelectedIndexChanged="rblSelect_SelectedIndexChanged">
                                        <asp:ListItem Selected="True" Value="0">رقم</asp:ListItem>
                                        <asp:ListItem Value="1">حروف</asp:ListItem>
                                        <asp:ListItem Value="2">ترکیبی</asp:ListItem>
                                    </asp:RadioButtonList>
                                </div>
                            </div>

                        </div>

                        <div id="divdynamic" style="margin-bottom: 14px" runat="server" class="Clear">
                            <div class="divRight" style="width: 600px">
                                <div class="DivFieldSection">
                                    <div class="Label" style="width :14% !important">تعداد کد گارانتی</div>
                                    <asp:TextBox ID="txtCount" TabIndex="0"  runat="server"></asp:TextBox>
                                    <asp:RequiredFieldValidator runat="server" ForeColor="Red" ClientIDMode="Static" ID="vldRqBankId" Display="Dynamic" ValidationGroup="validate" ControlToValidate="txtCount" InitialValue=" " ErrorMessage="*"></asp:RequiredFieldValidator>
                                </div>
                            </div>

                        </div>

                        <div id="divStatic" style="margin-bottom: 12px" runat="server" class="Clear">
                            <div class="divRight" style="width: 600px">
                                <div class="DivFieldSection">
                                    <div class="Label" style="width :14% !important">کد گارانتی</div>
                                    <asp:TextBox ID="txtBarcode" TabIndex="0"  runat="server"></asp:TextBox>
                                    <asp:Button ID="btnGenerateBarcode" runat="server" Text="ساخت خودکارکدگارانتی" CssClass="btn btn-success" OnClick="btnGenerateBarcode_Click" />
                                    <asp:RequiredFieldValidator runat="server" ForeColor="Red" ClientIDMode="Static" ID="RequiredFieldValidator1" Display="Dynamic" ControlToValidate="txtBarcode" ValidationGroup="validate" InitialValue=" " ErrorMessage="*"></asp:RequiredFieldValidator>
                                </div>
                            </div>

                        </div>

                        <div runat="server" id="divOwner" style="margin-bottom: 12px" class="Clear">
                            <div class="divRight" style="width: 600px">
                                <div class="DivFieldSection">
                                    <div class="Label" style="width :13% !important">تاریخ انقضاء</div>
                                    <rhp:DatePicker ID="ExpireDate"  TabIndex="1" runat="server" DatePersian="" LabelText=""
                                        lang="fa-IR" MaxLength="10" placeholder="آیکون را کلیک نمایید" ShowOthers="False"
                                        ShowWeekNumbers="False" ToolTip="برای انتخاب روی آیکون کلیک نمایید"></rhp:DatePicker>
                                    <asp:RequiredFieldValidator runat="server" ForeColor="Red" ClientIDMode="Static" ID="RequiredFieldValidator2" Display="Dynamic" ControlToValidate="ExpireDate" ValidationGroup="validate" InitialValue=" " ErrorMessage="*"></asp:RequiredFieldValidator>
                                </div>
                            </div>

                        </div>

                        <div id="divProduct" runat="server" style="margin-bottom: 12px" class="Clear">
                            <div class="divRight" style="width: 100%">
                                <div class="DivFieldSection">
                                    <div style="width:49%;display: inline-block;">
                                    <div class="Label" style="width :23% !important">دسته بندی کالا</div>

                                    <dx:ASPxDropDownEdit ID="ddNodes" TabIndex="2"  OnButtonClick="ddNodes_ButtonClick" Style="margin-bottom: 7px; border: 1px solid black !important; background-color: #eee6; padding: 5px;" runat="server" ClientInstanceName="ddNodes" RightToLeft="True" IncrementalFilteringMode="Contains" CssClass="combodevex" Width="200px" PopupVerticalAlign="BottomSides">
                                        <ClientSideEvents KeyDown="OnKeyDownCmb" />
                                        <DropDownWindowTemplate>
                                                                                       
                                            <dx:ASPxTreeView ID="tvNodes" OnNodeClick="tvNodes_NodeClick" runat="server" ClientInstanceName="tvNodes" RightToLeft="True" KeyFieldName="Id" ParentFieldName="ParentId"
                                                AllowSelectNode="False">
                                            
                                                <ClientSideEvents NodeClick="OnNodesTreeViewNodeClick" />
                                            </dx:ASPxTreeView>
                                        </DropDownWindowTemplate>
                                    </dx:ASPxDropDownEdit>
                                   </div>
                                    <div id="divProductshow" runat="server" visible="false" style="width:49%;display: inline-block;">
                                        <div class="Label" style="width :16% !important"> عنوان کالا</div>
                                    <dx:ASPxComboBox ID="drpProduct" TabIndex="3" OnTextChanged="drpProduct_TextChanged" Style="margin-bottom: 7px; border: 1px solid black !important; background-color: #eee6; padding: 5px;" RightToLeft="True" IncrementalFilteringMode="Contains" CssClass="combodevex" runat="server" ValueType="System.String"></dx:ASPxComboBox>
                                    </div>
                                </div>
                            </div>

                        </div>

                        <div id="divAdmin" runat="server" style="margin-bottom: 12px" class="Clear">
                            <div class="divRight" style="width: 600px">
                                <div class="DivFieldSection">
                                    <div class="Label" style="width :13% !important">نماینده</div>
                                    <dx:ASPxComboBox ID="drpAdmin" TabIndex="4" Style="margin-bottom: 7px; border: 1px solid black !important; background-color: #eee6; padding: 5px;" RightToLeft="True" IncrementalFilteringMode="Contains" CssClass="combodevex" runat="server" ValueType="System.String"></dx:ASPxComboBox>

                                </div>
                            </div>

                        </div>

                        <div id="divActive" runat="server" style="margin-bottom: 12px" class="Clear">
                            <div class="divRight" style="width: 600px">
                                <div class="DivFieldSection">
                                    <div class="Label">فعال</div>
                                    <asp:CheckBox ID="chActive" TabIndex="5" Checked="true" runat="server" />

                                </div>
                            </div>

                        </div>

                        <div id="Div3" class="DivFieldSection">
                            <asp:Button ID="btnSubmit" TabIndex="6" ValidationGroup="validate" runat="server" Text="ثبت" CssClass="Submit" OnClick="btnSubmit_Click" />
                        </div>

                    </div>
               <%-- </asp:Panel>--%>
            </ContentTemplate>
            <Triggers>
                <asp:PostBackTrigger ControlID="btnSubmit" />
            </Triggers>
        </asp:UpdatePanel>

        <script>
          //$('#ExpireDate').keydown(function (ev) {
          //    var keycode = (ev.keyCode ? ev.keyCode : ev.which);
          //    if (keycode == '13') {
          //        //alert('preee enter')
          //        //var dp = $('#ExpireDate').data('datepicker');
          //       // alert(dp);

          //       // CalendarSetup('ExpireDate', 'ExpireDatehl', 'jalali', false, false, 6, null, null, null);




          //        //var dp = $('#date-picker').data('datepicker');
          //        //// 1: we manually restore the input date so it's not toggled on/off
          //        //dp.dates.pop(); // idempotent if no dates
          //        //dp.dates.push(dp.viewDate);
          //        //dp.setValue();
          //        //// 2: we move to the next input field & close the picker
          //        //$('input[id!="date-selected"]').first().focus();
          //        //dp.hide();
          //    }
          //});

          //function AnyInput_KeyDown(e, target) {
          //    if ((e.which && e.which == 13) || (e.keyCode && e.keyCode == 13)) {
          //        __doPostBack(target, '');
          //        return false;
          //    }
          //    return true;
          //}
        </script>

    </form>
</body>
</html>
