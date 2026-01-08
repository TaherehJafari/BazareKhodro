<%@ Page Title="" Language="C#" AutoEventWireup="true" CodeFile="AssignChairToUserGroupAccess.aspx.cs" Inherits="Admin_Concert_AssignChairToUserGroupAccess" %>

<%@ Register Assembly="DevExpress.Web.ASPxTreeList.v15.2, Version=15.2.4.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web.ASPxTreeList" TagPrefix="dx" %>
<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.4.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dx" %>
<%@ Register Assembly="DevExpress.Web.ASPxTreeList.v15.2" Namespace="DevExpress.Web.ASPxTreeList" TagPrefix="dx" %>
<%@ Register Src="~/Admin/Pager.ascx" TagPrefix="custom" TagName="Pager" %>

<%@ Register Assembly="HRaz.MessageBox" Namespace="HRaz.MessageBox" TagPrefix="MSG" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <title></title>
    <link href="~/Themes/Admin/Styles/Grid.css" rel="stylesheet" />
    <script src="../../Themes/Admin/Js/jquery.blockUI.js"></script>
    <script src="../../Themes/Admin/Js/jquery.min.js"></script>
    <script src="../../Themes/Admin/Js/Grid.js"></script>
    <link href='<%#ResolveUrl("../../Themes/Concert/css/"+CssName)%>' rel="stylesheet" />
    <link href="/Themes/Public/bootstrap/css/bootstrap.rtl.min.css" rel="stylesheet" />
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
            border - radius: 4px;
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
    <script language="javascript" type="text/javascript">

        function SelectAllCheckboxes(chk) {

            $('#<%=CheckBoxListRowCaption.ClientID %>').find("input:checkbox[Id*=CheckBoxListRowCaption]").each(function () {

                if (this != chk) {
                    this.checked = chk.checked;
                }
            });
        }
    </script>
    <script type="text/javascript">

        function OnNodesTreeViewNodeClick(s, e) {

            $.ajax({
                dataType: "json",
                type: "POST",
                url: "AssignChairToUserGroupAccess.aspx/CheckChild",
                data: '{UserGroupId: ' + e.node.name + '}',
                contentType: "application/json; charset=utf-8",

                success: function (response) {
                    if (response.d) {

                        ddNodes.SetKeyValue(e.node.name);
                        ddNodes.SetText(e.node.GetText());
                        ddNodes.SetEnabled(false);
                        ddNodes.HideDropDown();
                        $(function () {
                            $.ajax({
                                type: "POST",
                                url: "AssignChairToUserGroupAccess.aspx/GetUserGroup",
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

                                checkbox.val(this.Value + "~" + label.text());
                                
                                cell = $("[id*=chUserGroup] td").eq(0).clone(true);
                            });

                            //$("[id*=chUserGroup] input[type=checkbox]").click(function () {
                            //    var cell = $(this).parent();
                            //    var hidden = cell.find("input[type=hidden]");
                            //    var label = cell.find("label");
                            //    if ($(this).is(":checked")) {
                            //        //Add Hidden field if not present.
                            //        if (hidden.length == 0) {
                            //            hidden = $("<input type = 'hidden' />");
                            //            cell.append(hidden);
                            //        }
                            //        hidden[0].name = "NationCode";

                            //        //Set the Hidden Field value.
                            //        hidden.val(label.text());
                            //        cell.append(hidden);
                            //    } else {
                            //        cell.remove(hidden);
                            //    }
                            //});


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
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div class="DivFieldSection">

        <asp:ImageButton ID="btnBack" ImageUrl="~/Themes/Admintheme/Image/back.png"
            data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="بازگشت" ToolTip="بازگشت"
            runat="server" />
    </div>
    <div style="background-color: white; display: block; overflow: auto;">

        <div dir="rtl" style="padding: 12px;">
            <div id="divAssign" runat="server">

                <h4>
                    <asp:Label ID="lblCaptionAssigned" runat="server" Text=""></asp:Label>
                </h4>

                <asp:GridView ID="grdDetail" runat="server" PagerStyle-CssClass="FooterGrid" AllowPaging="true" PageSize="500"
                    PagerSettings-Visible="false" Width="100%" OnPageIndexChanging="grdDetail_PageIndexChanging" OnRowCommand="grdDetail_RowCommand" HeaderStyle-CssClass="HeadGrid" AutoGenerateColumns="False">
                    <Columns>
                        <asp:BoundField DataField="Radif" HeaderText="ردیف" SortExpression="Radif" />
                        <asp:BoundField DataField="ChairInRadif" HeaderText="صندلی" SortExpression="ChairInRadif" />
                        <asp:BoundField DataField="NationCode" HeaderText="کد ملی" SortExpression="NationCode" />
                        <asp:TemplateField ItemStyle-Width="20%">
                                <ItemTemplate>
                                      <asp:ImageButton ID="imgBtnDelete" OnClientClick="javascript:return selectedRowInGridView(this)"
                                        CommandName="DeleteRow" ImageUrl="~/Themes/Admintheme/Image/Grid/delete.png" 
                                        data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="حذف همه دسترسی ها" ToolTip="حذف همه دسترسی ها"
                                        CommandArgument='<%# Eval("ChairID").ToString()+"~"+Eval("IsLocal").ToString()%>' Width="15px" runat="server" />
                                </ItemTemplate>
                                <ItemStyle></ItemStyle>
                            </asp:TemplateField>
                    </Columns>
                    <EmptyDataTemplate>
                        تاکنون هیچ اطلاعاتی ثبت نشده است
                    </EmptyDataTemplate>
                    <HeaderStyle CssClass="HeadGrid" />
                    <PagerSettings Position="TopAndBottom" />
                </asp:GridView>
                <div class="footer-data">
                        <asp:PlaceHolder ID="Pg" runat="server">
                            <custom:Pager ID="custPager" runat="server" NewPageSize="1" OnPageChanged="custPager_PageChanged" />
                        </asp:PlaceHolder>
                        
                    </div>
            </div>
          
            <div id="divShowAddAccess" runat="server" style="margin-top:12px;">
                <asp:LinkButton ID="btnshowAddAssign" Style="float: left;margin-top:12px;" runat="server" CssClass="btn btn-warning" OnClick="btnshowAddAssign_Click">ایجاد/حذف دسترسی </asp:LinkButton>

            </div>
            <asp:Panel ID="pnlchair" Visible="False" runat="server">
                <hr />
                <h4>
                    <asp:Label ID="lblCaption" runat="server" Text="Label"></asp:Label>
                </h4>
                <div style="width: 100%; float: right">
                    <div class="table-wrapper6">
                        <div class="table-scroll6" style="justify-content: center; display: grid;">
                            <asp:Repeater ID="rpChair" runat="server" OnItemDataBound="OnItemDataBound">
                                <ItemTemplate>
                                    <div id="trStage" runat="server" visible='<%#Container.ItemIndex==0?true:false %>' style="text-align: center; background-color: #eae7e1; width: 100%; float: right">

                                        <asp:Label ID="Label1" Style="text-align: center" runat="server" BackColor="#EAE7E1" Font-Bold="True" Font-Size="Larger"
                                            ForeColor="Black" Text="سن"></asp:Label>

                                    </div>
                                    <div class="FitContent">

                                        <div class="divrow">
                                            <div class="divcol">
                                                <asp:Repeater ID="rpCol" runat="server">
                                                    <ItemTemplate>
                                                        <div id="lblcolNumber" class="ChAdmin">
                                                            <%#Eval("Col").ToString() %>
                                                        </div>
                                                    </ItemTemplate>
                                                </asp:Repeater>
                                            </div>

                                            <div class="divChair">
                                                <%-- <div style="text-align: right; display: inline-block; position: relative; float: right; width: 30px">
                                                    <asp:Label ID="lblRightCaption" runat="server" Text='<%#Eval("RowCaption") %>' Style="position: absolute; bottom: -19px; right: -17px; color: #d9534f"></asp:Label>
                                                </div>--%>
                                                <div style="display: inline-block; float: right; position: relative;">
                                                    <asp:Label ID="lblChairID" runat="server" Text='<%#Eval("ChairHallID") %>' Visible="false"></asp:Label>
                                                    <asp:DataList ID="dtinr" runat="server" RepeatColumns="0" RepeatDirection="Horizontal">
                                                        <ItemTemplate>

                                                            <asp:Label ID="lblNoExist" runat="server" Visible="false" Text='<%#Eval("NoExist").ToString() %>'></asp:Label>
                                                            <%--<asp:Label ID="lblcolNumber" Style="text-align: center; display: block;" runat="server" Text='<%#Eval("Col").ToString() %>'
                                                        Visible='<%# ((bool.Parse(Eval("NoExist").ToString())?false:true)&&((((Container as DataListItem).NamingContainer as DataList).NamingContainer as RepeaterItem).ItemIndex==0)) %>'></asp:Label>--%>

                                                            <asp:LinkButton ID="btnChair" runat="server" CommandArgument='<%#Eval("ChairHallID").ToString()+"~"+Eval("ChairID").ToString() %>'
                                                                CommandName="Press" CssClass='<%# GetColor(Eval("NoExist").ToString()) %>'>
                                                                <%# bool.Parse(Eval("NoExist").ToString())?"":Eval("ChairInRadif") %></asp:LinkButton>

                                                            <br />

                                                        </ItemTemplate>
                                                    </asp:DataList>
                                                </div>
                                                <div style="display: inline-block; position: relative; text-align: left; float: right; width: 30px">
                                                    <asp:Label ID="lblLeftCaption" runat="server" Text='<%#Eval("RowCaption") %>' Style="position: absolute; bottom: -19px; color: #d9534f"></asp:Label>
                                                </div>
                                            </div>
                                        </div>
                                    </div>

                                </ItemTemplate>
                            </asp:Repeater>
                        </div>
                    </div>


                </div>
                <br />
                <br />


                <div style="top: 15px; position: relative;">
                    <div class="col-xs-12">
                        <div class="table-wrapper2">
                            <div class="table-scroll3">
                                <div class="col-xs-12 head-decoration">
                                    <h4 class="title-ttt">اعمال دسترسی برای صندلی ها</h4>
                                    <div class="col-xs-12" style="padding: 10px">
                                        <div class="col-xs-3" style="text-align: right;">
                                            <p>
                                                <asp:CheckBox ID="chbSelectAll" onclick="javascript:SelectAllCheckboxes(this);" runat="server" />
                                                ردیف
                                            </p>
                                            <p>
                                                <asp:CheckBoxList ID="CheckBoxListRowCaption" runat="server">
                                                </asp:CheckBoxList>
                                            </p>
                                        </div>
                                        <div class="col-xs-5">
                                            <p class="text-center"></p>
                                            <p>
                                                ستون از 
                                               <asp:TextBox ID="TextBoxFrom" CssClass="selectChair" onkeypress="return IsNumber(event);" runat="server"></asp:TextBox>

                                                تا
                                                <asp:TextBox ID="TextBoxEnd" CssClass="selectChair" onkeypress="return IsNumber(event);" runat="server"></asp:TextBox>

                                            </p>

                                        </div>
                                        <div class="col-xs-4">
                                            <p>انتصاب دسترسی برای</p>
                                            <dx:ASPxDropDownEdit ID="ddNodes" Style="display: inline-block; margin-bottom: 7px; border: 1px solid black !important; background-color: #eee6; padding: 5px;" runat="server" ClientInstanceName="ddNodes" RightToLeft="True" incrementalfilteringmode="Contains" CssClass="combodevex" Width="200px" PopupVerticalAlign="BottomSides">
                                                <ClientSideEvents KeyDown="OnKeyDownCmb" />
                                                <DropDownWindowTemplate>
                                                    <div style="max-height: 400px; overflow: scroll;">
                                                        <dx:ASPxTreeView ID="tvNodes" runat="server" ClientInstanceName="tvNodes" RightToLeft="True" keyfieldname="UserGroupId" parentfieldname="IdParent"
                                                            AllowSelectNode="False">
                                                            <ClientSideEvents NodeClick="OnNodesTreeViewNodeClick" />
                                                        </dx:ASPxTreeView>
                                                    </div>
                                                </DropDownWindowTemplate>
                                            </dx:ASPxDropDownEdit>
                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" Display="Dynamic" ForeColor="Red" ErrorMessage="*" ControlToValidate="ddNodes" ValidationGroup="btnsubmit"></asp:RequiredFieldValidator>

                                            <div id="divNationList" style="margin-bottom: 10px; display: none; border: 1px solid gray; padding: 10px;">
                                                <label for="filter" style="width: 85px; font-size: 14px;">فیلتر کد ملی&nbsp;</label>
                                                <input id="filter" type="text" class="filter form-control" style="width: auto; display: inline-block;">
                                                <div id="mdi" style="max-height: 200px; overflow: auto; background: #eee; border-radius: 5px; margin-top: 10px; border: 1px solid #ccc;">
                                                    <asp:CheckBox ID="chkAll" Text="انتخاب همه" runat="server" />
                                                    <asp:CheckBoxList ID="chUserGroup" runat="server" RepeatColumns="1">
                                                        <asp:ListItem Text="" Value=""></asp:ListItem>
                                                    </asp:CheckBoxList>
                                                </div>
                                            </div>
                                            <div class="row">
                                                <asp:CheckBox ID="chClear" Text="حذف انتصاب" runat="server" />
                                            </div>
                                        </div>

                                    </div>
                                    <div class="col-xs-12">
                                        <asp:LinkButton ID="btnChangeOrder" Style="float: left" runat="server" CssClass="btn btn-info" OnClick="btnChangeOrder_Click">اعمال تغییرات</asp:LinkButton>
                                        <asp:LinkButton ID="btnRefresh" Style="float: left" runat="server" CssClass="btn btn-danger" OnClick="btnRefresh_Click">انصراف</asp:LinkButton>

                                        <br />
                                        <br />
                                        <asp:Label ID="lblMessage" Style="margin-top: 12px;" ForeColor="Green" runat="server" Text=""></asp:Label>


                                    </div>
                                    <br />

                                </div>


                            </div>

                        </div>
                    </div>

                </div>
                
            </asp:Panel>
            <div class="col-xs-12">
                    <br />
                    <asp:LinkButton CssClass="btn btn-success" ID="btnSubmit" Style="float: left;" Visible="false" runat="server" OnClick="btnSubmit_Click">ثبت نهایی تغییرات</asp:LinkButton>
                    <br />
                    <MSG:MessageBox ID="MessageBox" runat="server" CloseMessage="بستن" Message="خطا."
                        MessageType="Submit" Visible="False" />
                    <br />
                </div>
            <br />
        </div>
        <%--  </ContentTemplate>
            <Triggers>
                <asp:PostBackTrigger ControlID="btnSubmit" />
            </Triggers>
        </asp:UpdatePanel>--%>
    </div>
</asp:Content>

