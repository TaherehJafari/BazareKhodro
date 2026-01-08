<%@ Page Language="C#" AutoEventWireup="true" CodeFile="AddHallPayment.aspx.cs" Inherits="Admin_Concert_AddHallPayment" %>

<%@ Register Assembly="DevExpress.Web.ASPxTreeList.v15.2, Version=15.2.4.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web.ASPxTreeList" TagPrefix="dx" %>
<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.4.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dx" %>
<%@ Register Assembly="DevExpress.Web.ASPxTreeList.v15.2" Namespace="DevExpress.Web.ASPxTreeList" TagPrefix="dx" %>




<!DOCTYPE html>


<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">


    <%-- <link href="../../Themes/Admintheme/Styles/Grid.css" rel="stylesheet" />
    <script src="../../Themes/Admintheme/Js/jquery.min.js"></script>
    <script src="../../Themes/Admintheme/Module/jquery-1.9.1.min.js"></script>
    <script src="../../Themes/Admintheme/Module/jquery-ui_1.9.1.js"></script>
    <link href="../../Themes/Admintheme/Module/jquery-ui-1.9.1.custom.css" rel="stylesheet" type="text/css" />
    <script src="../../Themes/Template/Js/InsertTemplateForm.js"></script>
    <link href="../../Themes/Public/bootstrap/css/bootstrap.rtl.min.css" rel="stylesheet" />--%>
    <script src="../../Themes/Admin/Js/jquery.blockUI.js"></script>
    <script src="../../Themes/Admin/Js/jquery.min.js"></script>
    <script src="../../Themes/Admin/Js/Grid.js"></script>
    <%--<link href="../../Themes/Public/bootstrap/css/bootstrap.min.css" rel="stylesheet" />--%>
    <link href="../../Themes/Public/bootstrap/css/bootstrap.rtl.min.css" rel="stylesheet" />
    <title></title>
    <style>
        .content {
            height: 150px;
            padding-top: 75px;
            text-align: center;
            background-color: #F9F9F9;
            font-size: 48px;
        }

        .Label {
            float: right;
            font-family: 'B Yekan';
            font-size: 13px;
            direction: rtl;
            width: 158px !important;
        }
    </style>
    <script type="text/javascript">
        function SuccessSubmit(msg) {
            window.top.window.RefreshPage();
        }

        function fail(Msg) {
            alert(Msg);
        }



    </script>
    <script type="text/javascript">
        var IsForNation = 0;
        var isEdit =0;
        function OnNodesTreeViewNodeClick(s, e) {

            $.ajax({
                dataType: "json",
                type: "POST",
                url: "AddHallPayment.aspx/CheckChild",
                data: '{UserGroupId: ' + e.node.name + '}',
                contentType: "application/json; charset=utf-8",

                success: function (response) {
                    if (response.d) {
                       
                        ddNodes.SetKeyValue(e.node.name);
                        ddNodes.SetText(e.node.GetText());
                        ddNodes.HideDropDown();
                       
                      //  if ((IsForNation == 1) || ((isEdit == 1) && hfId.Value != "0")) {
                           
                            $(function () {
                                $.ajax({
                                    type: "POST",
                                    url: "AddHallPayment.aspx/GetUserGroup",
                                    data: '{UserGroupId: ' + e.node.name + '}',
                                    contentType: "application/json; charset=utf-8",
                                    dataType: "json",
                                    success: OnSuccess,
                                    failure: function (response) {
                                        alert(response.d);
                                    },
                                    error: function (response) {
                                        alert(response.d);
                                    }
                                });
                            });
                            function OnSuccess(r) {

                                $('#divNationList').show();
                                var fruits = r.d;
                                var repeatColumns = 1;
                                var cell = $("[id*=chUserGroup] td").eq(0).clone(true);
                                $("[id*=chUserGroup] tr").remove();
                                $.each(fruits, function (i) {
                                    var row;
                                    if (i % repeatColumns == 0) {
                                        row = $("<tr/>");
                                        $("[id*=chUserGroup] tbody").append(row);
                                    } else {
                                        row = $("[id*=chUserGroup] tr:last-child");
                                    }

                                    var checkbox = $("input[type=checkbox]", cell);

                                    //Set Unique Id to each CheckBox.
                                    checkbox[0].id = checkbox[0].id.replace("0", i);

                                    //Give common name to each CheckBox.
                                    checkbox[0].name = "UserInGroupId";

                                    //Set the CheckBox value.
                                    checkbox.val(this.Value);
                                    checkbox.attr('checked', false);

                                    var label = cell.find("label");
                                    if (label.length == 0) {
                                        label = $("<label/>");
                                    }

                                    //Set the 'for' attribute of Label.
                                    label.attr("for", checkbox[0].id);

                                    //Set the text in Label.
                                    label.html(this.Text);

                                    //Append the Label to the cell.
                                    cell.append(label);

                                    //Append the cell to the Table Row.
                                    row.append(cell);
                                    cell = $("[id*=chUserGroup] td").eq(0).clone(true);
                                });

                                $("[id*=chUserGroup] input[type=checkbox]").click(function () {
                                    var cell = $(this).parent();
                                    var hidden = cell.find("input[type=hidden]");
                                    var label = cell.find("label");
                                    if ($(this).is(":checked")) {
                                        //Add Hidden field if not present.
                                        if (hidden.length == 0) {
                                            hidden = $("<input type = 'hidden' />");
                                            cell.append(hidden);
                                        }
                                        hidden[0].name = "NationCode";

                                        //Set the Hidden Field value.
                                        hidden.val(label.text());

                                        cell.append(hidden);
                                    } else {
                                        cell.remove(hidden);
                                    }
                                });


                                const filterEl = document.querySelector('#filter');
                                const els = Array.from(document.querySelectorAll('#mdi>table>tbody>tr>td'));
                                const labels = els.map(el => el.textContent);
                                const handler = value => {
                                    const matching = labels.map((label, idx, arr) => label.toLowerCase().includes(value.toLowerCase()) ? idx : null).filter(el => el != null);

                                    els.forEach((el, idx) => {
                                        if (matching.includes(idx)) {
                                            els[idx].style.display = 'block';
                                        } else {
                                            els[idx].style.display = 'none';
                                        }
                                    });
                                };

                                filterEl.addEventListener('keyup', () => handler.call(null, filterEl.value));



                            };
                            $("[id*=chkAll]").removeAttr("checked");

                        //}

                    }
                    else {
                        alert('کاربر گرامی ، شما فقط قادر به زیر شاخه های گروه کاربری می باشید');
                    }

                },
                error: function (err) {
                    alert('دوباره تلاش کنید')

                    return;
                }
            });

        }

        function OnKeyDownCmb(s, e) {

            if (e.htmlEvent.keyCode == 46 || e.htmlEvent.keyCode == 8) {
                ddNodes.SetKeyValue(null);

            }
        }

        function GetRadioButtonListSelectedValue(radioButtonList) {

           
            //for (var i = 0; i < radioButtonList.rows.length; ++i) {

            //    if (radioButtonList.rows[i].cells[0].firstChild.checked) {

            //        if (radioButtonList.rows[i].cells[0].firstChild.value == "1") {
            //            ddNodes.SetKeyValue(null);
            //            ddNodes.SetText(null);
            //            $('#pnlUserGroup').show();
            //            $('#divNationList').hide();
            //            document.getElementById("hfTreeId").value = "1";
            //            IsForNation = 0;
            //        }
            //        else if (radioButtonList.rows[i].cells[0].firstChild.value == "2") {
                        //ddNodes.SetKeyValue(null);
                        //ddNodes.SetText(null);
            $('#pnlUserGroup').show();
            $('#divNationList').show();
                        IsForNation = 1;

                    //}
                    //else {
                    //    $('#pnlUserGroup').hide();
                    //    $('#divNationList').hide();
                    //    IsForNation = 0;

                    //}
              //  }

           // }

        }
        function OnCheckBoxListBind(Id)
        {
            //alert('hi')
            isEdit = 1;
            $(function () {
                $.ajax({
                    type: "POST",
                    url: "AddHallPayment.aspx/GetSelectUserGroup",//GetUserGroup
                    data: '{UserGroupId: ' + Id + '}',
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: OnSuccess,
                    failure: function (response) {
                        alert(response.d);
                    },
                    error: function (response) {
                        alert(response.d);
                    }
                });
            });
            function OnSuccess(r) {
          
                var fruits = r.d[0].UserGrouplst
                var SeletedItem = r.d[0].UserGroupIdlst
                var repeatColumns = 1;
                var cell = $("[id*=chUserGroup] td").eq(0).clone(true);
                $("[id*=chUserGroup] tr").remove();
                $.each(fruits, function (i) {
                    var row;
                    if (i % repeatColumns == 0) {
                        row = $("<tr/>");
                        $("[id*=chUserGroup] tbody").append(row);
                    } else {
                        row = $("[id*=chUserGroup] tr:last-child");
                    }

                    var checkbox = $("input[type=checkbox]", cell);

                    //Set Unique Id to each CheckBox.
                    checkbox[0].id = checkbox[0].id.replace("0", i);

                    //Give common name to each CheckBox.
                    checkbox[0].name = "UserInGroupId";

                    //Set the CheckBox value.
                    checkbox.val(this.Value);
                    for (var j = 0; j < SeletedItem.length; j++) {
                       
                        if (SeletedItem[j].toString() === this.Value.toString()) {
                             checkbox.attr('checked', true);
                            
                           break;
                        }
                        else
                            checkbox.attr('checked', false);
                    }
                   
                   

                    var label = cell.find("label");
                    if (label.length == 0) {
                        label = $("<label/>");
                    }

                    //Set the 'for' attribute of Label.
                    label.attr("for", checkbox[0].id);

                    //Set the text in Label.
                    label.html(this.Text);

                    //Append the Label to the cell.
                    cell.append(label);

                    //Append the cell to the Table Row.
                    row.append(cell);
                    cell = $("[id*=chUserGroup] td").eq(0).clone(true);
                });

                $("[id*=chUserGroup] input[type=checkbox]").click(function () {
                    var cell = $(this).parent();
                    var hidden = cell.find("input[type=hidden]");
                    var label = cell.find("label");
                    if ($(this).is(":checked")) {
                        //Add Hidden field if not present.
                        if (hidden.length == 0) {
                            hidden = $("<input type = 'hidden' />");
                            cell.append(hidden);
                        }
                        hidden[0].name = "NationCode";

                        //Set the Hidden Field value.
                        hidden.val(label.text());
                        cell.append(hidden);
                    } else {
                        cell.remove(hidden);
                    }
                });


                const filterEl = document.querySelector('#filter');
                const els = Array.from(document.querySelectorAll('#mdi>table>tbody>tr>td'));
                const labels = els.map(el => el.textContent);
                const handler = value => {
                    const matching = labels.map((label, idx, arr) => label.toLowerCase().includes(value.toLowerCase()) ? idx : null).filter(el => el != null);

                    els.forEach((el, idx) => {
                        if (matching.includes(idx)) {
                            els[idx].style.display = 'block';
                        } else {
                            els[idx].style.display = 'none';
                        }
                    });
                };

                filterEl.addEventListener('keyup', () => handler.call(null, filterEl.value));



            };


        }
       
        $(function () {
           
            $('#pnlUserGroup').show();
            $('#divNationList').show();
            IsForNation = 1;

            $("[id*=chkAll]").bind("click", function () {
                if ($(this).is(":checked")) {
                    $("[id*=chUserGroup] input").attr("checked", "checked");
                } else {
                    $("[id*=chUserGroup] input").removeAttr("checked");
                }
            });
            $("[id*=chUserGroup] input").bind("click", function () {
                if ($("[id*=chUserGroup] input:checked").length == $("[id*=chUserGroup] input").length) {
                    $("[id*=chkAll]").attr("checked", "checked");
                } else {
                    $("[id*=chkAll]").removeAttr("checked");
                }
            });
        });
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
    </style>

</head>
<body>
    <form id="form1" runat="server">
        <asp:ScriptManager ID="ScriptManager1" runat="server">
        </asp:ScriptManager>
        <asp:Panel ID="Panel3" GroupingText="" Style="direction: rtl;" runat="server">
            <asp:HiddenField ID="hfTreeId" runat="server" />
             <asp:HiddenField ID="hfId"  value="0" runat="server" />


            <asp:UpdatePanel ID="UpdatePanel" runat="server" UpdateMode="Conditional">
                <Triggers>
                    <asp:AsyncPostBackTrigger ControlID="btnSave" EventName="Click" />

                </Triggers>
                <ContentTemplate>
                    <div class="form-control" style="height: auto;">
                        <div class="row">
                            <div class="col-md-5">
                            </div>
                            <div class="col-md-5">
                            </div>

                        </div>
                      <%--  <div class="row">
                            <div class="col-md-7" style="display: inline-block;">


                                <asp:RadioButtonList ID="RadioButtonList" runat="server" onclick="GetRadioButtonListSelectedValue(this);">

                              

                                    <asp:ListItem Text="فعال بودن پرداخت اقساطی برای گروه های کاربری" Value="1"></asp:ListItem>

                                    <asp:ListItem Text="فعال بودن پرداخت اقساطی برای کاربران عضو در گروه های کاربری" Value="2"></asp:ListItem>

                                </asp:RadioButtonList>
                            </div>

                        </div>--%>


                        <asp:Panel ID="pnlUserGroup" GroupingText="" runat="server" Style="margin-top: 14px; padding: 15px; background-color: #80808026;">
                            <div class="row">
                                <div class="col-md-3" style="display: inline-block; vertical-align: top;">
                                    <p>گروه کاربری  :</p>
                                </div>
                                <div class="col-md-7" style="display: inline-block">
                                    <dx:ASPxDropDownEdit ID="ddNodes" Style="display: inline-block; margin-bottom: 7px; border: 1px solid black !important; background-color: #eee6; padding: 5px;" runat="server" ClientInstanceName="ddNodes" RightToLeft="True" IncrementalFilteringMode="Contains" CssClass="combodevex" Width="200px" PopupVerticalAlign="BottomSides">
                                        <ClientSideEvents KeyDown="OnKeyDownCmb" />
                                        <DropDownWindowTemplate>
                                            <div style="max-height: 400px; overflow: scroll;">
                                                <dx:ASPxTreeView ID="tvNodes" runat="server" ClientInstanceName="tvNodes" RightToLeft="True" KeyFieldName="UserGroupId" ParentFieldName="IdParent"
                                                    AllowSelectNode="False">
                                                    <ClientSideEvents NodeClick="OnNodesTreeViewNodeClick" />
                                                </dx:ASPxTreeView>
                                            </div>
                                        </DropDownWindowTemplate>
                                    </dx:ASPxDropDownEdit>

                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" Display="Dynamic" ForeColor="Red" ErrorMessage="*" ControlToValidate="ddNodes" ValidationGroup="btnsubmit"></asp:RequiredFieldValidator>
                                </div>

                            </div>
                            <div id="divNationList" runat="server" class="row" style="margin-bottom: 10px; display: none; padding: 10px; border: 1px solid white; background-color: gainsboro;">
                                <label for="filter" style="width: 85px; font-size: 14px;">فیلتر کد ملی</label>
                                <input id="filter" type="text" class="filter form-control" style="width: auto; display: inline-block;">
                                <div id="mdi" style="max-height: 200px; overflow: auto; background: #eee; border-radius: 5px; margin-top: 10px; border: 1px solid #ccc; padding: 12px;">
                                    <asp:CheckBox ID="chkAll" Text="انتخاب همه" runat="server" />
                                    <asp:CheckBoxList ID="chUserGroup" runat="server" RepeatColumns="1">
                                        <asp:ListItem Text="" Value=""></asp:ListItem>
                                    </asp:CheckBoxList>
                                </div>
                            </div>


                        </asp:Panel>



                        <div class="row" style="margin-top: 45px; margin-right: 0px;">
                            <asp:LinkButton ID="btnSave" CssClass="btn btn-info" runat="server" OnClick="btnSave_Click">ثبت اطلاعات</asp:LinkButton>
                        </div>
                    </div>
                </ContentTemplate>
            </asp:UpdatePanel>


        </asp:Panel>
    </form>
</body>
</html>


