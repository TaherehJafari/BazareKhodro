<%@ Page Language="C#" AutoEventWireup="true" CodeFile="AddNationAccess.aspx.cs" Inherits="Admin_Concert_AddNationAccess" %>

<%@ Register Assembly="DevExpress.Web.ASPxTreeList.v15.2, Version=15.2.4.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web.ASPxTreeList" TagPrefix="dx" %>
<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.4.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dx" %>
<%@ Register Assembly="DevExpress.Web.ASPxTreeList.v15.2" Namespace="DevExpress.Web.ASPxTreeList" TagPrefix="dx" %>
<%@ Register Assembly="TimePicker" Namespace="MKB.TimePicker" TagPrefix="cc1" %>
<%@ Register Assembly="Heidarpour.WebControlUI" Namespace="Heidarpour.WebControlUI" TagPrefix="rhp" %>
<%@ Register Src="~/Admin/Pager.ascx" TagPrefix="custom" TagName="Pager" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <%--<link href="../../Themes/Admin/Styles/Grid.css" rel="stylesheet" />--%>
    <script src="../../Themes/Admin/Js/jquery.blockUI.js"></script>
    <script src="../../Themes/Admin/Js/jquery.min.js"></script>
    <script src="../../Themes/Admin/Js/Grid.js"></script>
    <%--<link href="../../Themes/Public/bootstrap/css/bootstrap.min.css" rel="stylesheet" />--%>
    <link href="../../Themes/Public/bootstrap/css/bootstrap.rtl.min.css" rel="stylesheet" />
    <script type="text/javascript">
        function SuccessSubmit(Msg) {
            window.top.window.RefreshPage();
        }

        function fail(Msg) {
            alert(Msg);
        }

        function addCommas(x) {
            var retVal = x.toString().replace(/[^\d]/g, '');
            while (/(\d+)(\d{3})/.test(retVal)) {
                retVal = retVal.replace(/(\d+)(\d{3})/, '$1' + ',' + '$2');
            }
            return retVal;
        }




    </script>

    <style>
        td, th {
            vertical-align: inherit !important;
            text-align: center !important;
            padding: 3px !important;
        }

        body {
            font-family: 'b yekan';
            font-size: 13px;
        }
    </style>
    <script type="text/javascript">

        function OnNodesTreeViewNodeClick(s, e) {

            $.ajax({
                dataType: "json",
                type: "POST",
                url: "AddNationAccess.aspx/CheckChild",
                data: '{UserGroupId: ' + e.node.name + '}',
                contentType: "application/json; charset=utf-8",

                success: function (response) {
                    if (response.d) {

                        ddNodes.SetKeyValue(e.node.name);
                        ddNodes.SetText(e.node.GetText());
                        ddNodes.HideDropDown();
                        $(function () {
                            $.ajax({
                                type: "POST",
                                url: "AddNationAccess.aspx/GetUserGroup",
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
     

        $(function () {

           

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

    <link href="../../Themes/Public/bootstrap/css/bootstrap.rtl.min.css" rel="stylesheet" />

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


</head>
<body>
    <form id="form1" runat="server">
        
        
        <div style="direction: rtl; margin-right: 8px">
            <asp:ScriptManager ID="ScriptManager1" runat="server">
            </asp:ScriptManager>
            <asp:UpdatePanel ID="UpdatePanel" runat="server" UpdateMode="Conditional">
                <%-- <Triggers>
                    <asp:PostBackTrigger ControlID="btnSubmit" />
                    <asp:PostBackTrigger ControlID="DrpDays" />
                    <asp:PostBackTrigger ControlID="drpHallSportInfo" />
                    <asp:PostBackTrigger ControlID="drpHallSans" />
                    <asp:PostBackTrigger ControlID="ddNodes" />

                </Triggers>--%>
                <ContentTemplate>
    
                    <div style="margin-bottom: 10px;">

                        <asp:Label ID="lblHallName" runat="server" Text=""></asp:Label>
                    </div>
                    <div id="divImage" style="display: none; float: left;">

                        <asp:Image ID="img1" runat="server" ImageUrl="../../Themes/Concert/images/loading1.gif" />

                    </div>
                       <asp:Panel  runat="server" ID="pnlAdd" GroupingText="اضافه کردن کد ملی جدید">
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
                    <div id="divNationList" style="margin-bottom: 10px;display:none;border: 1px solid gray;padding: 10px;">
                        <label for="filter" style="width: 85px;font-size: 14px;">فیلتر کد ملی&nbsp;</label>
                        <input id="filter" type="text" class="filter form-control" style="width: auto;display: inline-block;">
                         <%--<dx:ASPxComboBox ID="drpCategory" Style="margin-bottom: 7px;" AutoPostBack="true" Width="240px" RightToLeft="True"  IncrementalFilteringMode="Contains" CssClass="combodevex" runat="server" ValueType="System.String" Caption="جستجوی کد ملی"></dx:ASPxComboBox>--%>
                      <div id="mdi" style="max-height: 200px;overflow: auto;background: #eee;border-radius: 5px;    margin-top: 10px;border: 1px solid #ccc;">
                          <asp:CheckBox ID="chkAll" Text="انتخاب همه" runat="server" />
                          <asp:CheckBoxList ID="chUserGroup" runat="server" RepeatColumns="1">
                        <asp:ListItem Text="" Value=""></asp:ListItem>
                       </asp:CheckBoxList>
                          </div>
                    </div>
                    <div style="margin-bottom: 10px;">
                        <asp:HiddenField ID="hfHasSans" runat="server" />
                        <asp:Button ID="btnSubmit" runat="server" ValidationGroup="btnsubmit" Text="ثبت اطلاعات" CssClass="btn btn-info" OnClick="btnSubmit_Click" />
                    </div>
                    </asp:Panel>
                 </ContentTemplate>

            </asp:UpdatePanel>
            <cc1:UpdatePanelAnimationExtender ID="UpdatePanelAnimationExtender1"
                TargetControlID="UpdatePanel" runat="server">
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
        </div>
    </form>
</body>
</html>
