<%@ Page Title="" Language="C#"  AutoEventWireup="true" CodeFile="BarcodeMange.aspx.cs" Inherits="Admin_BarcodeMange" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>

<%@ Register Src="~/Admin/Pager.ascx" TagPrefix="custom" TagName="Pager" %>
<%@ Register Assembly="Heidarpour.WebControlUI" Namespace="Heidarpour.WebControlUI" TagPrefix="rhp" %>
<%@ Register Assembly="DevExpress.Web.ASPxTreeList.v15.2, Version=15.2.4.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web.ASPxTreeList" TagPrefix="dx" %>
<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.4.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dx" %>
<%@ Register Assembly="DevExpress.Web.ASPxTreeList.v15.2" Namespace="DevExpress.Web.ASPxTreeList" TagPrefix="dx" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <title>مدیریت بارکد </title>
    <script src="../Themes/Admintheme/Js/Grid.js" type="text/javascript"></script>
    <link href="../Themes/Admin/Styles/FullStyle.css" rel="stylesheet" />
    <script type="text/javascript">
        function SuccessSubmit() {
            window.top.window.RefreshPage();
        }

        function fail(Msg) {
            //success(Msg);
            alert(Msg);
        }

        function ShowPanelSearch() {
            if (document.getElementById("<%=pnlSearch.ClientID%>").style.display == "none")
                document.getElementById("<%=pnlSearch.ClientID%>").style.display = "Inline";
            else
                document.getElementById("<%=pnlSearch.ClientID%>").style.display = "none";

        }
        function AddAssign() {
            
            $("#divAssign").dialog({
                modal: true,
                height: 300,
                width: 600,
                resizable: false,
                showclose: false,
                //show: 'fold',
                //hide: 'fold',
                close: function (event, ui) {
                               
                    var button = document.getElementById("<%= btnRefresh.ClientID %>");
                    __doPostBack(button.name, "OnClick");
                    

                    }
            }).parent().appendTo(jQuery("form:first")).dialog("open");

            

                }
        function CloseAssign() {

         //   alert('dddd')
           // location.reload();
                    //$("#divAssign").dialog('close');

                    //$dialog.dialog("option", "buttons", {
                    //    "Close": function () {
                    //        $dialog.dialog("close");

                    //    }
                    //});


        }
       
       
                function ShowInfo() {
                    $("#divShowInfo").dialog({
                        modal: true,
                        height: 300,
                        width: 600,
                        resizable: false,
                        showclose: false,
                        //show: 'fold',
                        //hide: 'fold',
                        close: function (event, ui) {

                        }
                    }).dialog("open");

                }
                function CloseShowInfo() {

                    $("#divShowInfo").dialog('close');


                }

                function RefreshPage() {
                    var button = document.getElementById("<%= btnRefresh.ClientID %>");

            __doPostBack(button.name, "OnClick");

            $("#Add").dialog('close');


        }

                //$('#myModal').on('hidden.bs.modal', function () {
                //    location.reload();
                //});
        function SelectAllCheckboxes(chk) {
            $('#<%=grdBarcodeInfo.ClientID %>').find("input:checkbox[Id*=chbDelete]").each(function () {

                if (this != chk) {
                    this.checked = chk.checked;
                }
            });
        }

        function DeleteAll(chk) {
            var isSelected = 0;
            $('#<%=grdBarcodeInfo.ClientID %>').find("input:checkbox[Id*=chbDelete]").each(function () {
                if (this.checked == true) {
                    isSelected = 1;
                }
            });
            if (isSelected == 0) {
                alert('هیچ سطری انتخاب نشده است ');
                return false;
            }
            else {
                if (confirm('آیا برای حذف مطمئن هستید؟') == true)
                    return true;
                else
                    return false;

            }
        }

        function SelectAllsCheckboxes(chk) {
            $('#<%=grdBarcodeInfo.ClientID %>').find("input:checkbox[Id*=chbSelected]").each(function () {

                if (this != chk) {
                    this.checked = chk.checked;
                }
            });
        }

        function SelectAlls(chk) {
            var isSelected = 0;
            $('#<%=grdBarcodeInfo.ClientID %>').find("input:checkbox[Id*=chbDelete]").each(function () {
                if (this.checked == true) {
                    isSelected = 1;
                }
            });
            if (isSelected == 0) {
                alert('هیچ بارکدی انتخاب نشده است ');

            }
            else
                AddAssign()
            return false;

        }

        function CheckSelectAlls() {
            var isSelected = 0;
            $('#<%=grdBarcodeInfo.ClientID %>').find("input:checkbox[Id*=chbDelete]").each(function () {
                if (this.checked == true) {
                    isSelected = 1;
                }
            });
            if (isSelected == 0) {
                $('#<%=hfstatus.ClientID %>').val('0');
              
                //$('#<%=hfstatus.ClientID %>')
                //document.getElementById('<% =hfstatus.ClientID %>') = 0;
                //alert('هیچ بارکدی برای انتصاب انتخاب نشده است ');

            }
            else
                $('#<%=hfstatus.ClientID %>').val('1');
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
        //function OnNodesTreeViewNodeClick(s, e) {
        //    ddNodes.SetKeyValue(e.node.name);
        //    //ddNodes.SetValue(null);
        //    ddNodes.SetText(e.node.GetText());
        //    ddNodes.HideDropDown();

        //}
        function OnNodesTreeViewNodeClick(s, e) {

            $.ajax({
                dataType: "json",
                type: "POST",
                url: "BarcodeMange.aspx/CheckType",
                data: '{Id: ' + e.node.name + '}',
                contentType: "application/json; charset=utf-8",

                success: function (response) {
                    if (response.d) {

                        ddNodes.SetKeyValue(e.node.name);
                        ddNodes.SetText(e.node.GetText());
                        ddNodes.HideDropDown();

                    }
                    else {
                        alert('کاربر گرامی ، شما  قادر به انتخاب این گزینه نمی باشید');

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

    </script>
   
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div id="Add" style="overflow: none; display: none">
    </div>
<asp:HiddenField id="hfstatus" runat="server"></asp:HiddenField>
    <asp:Panel ID="pnlSearch" GroupingText="جست و جو" Style="direction: rtl; display: none"
                    runat="server" CssClass="innerserchdiv">
                    <table class="Search">
                        <tr>
                            <td>کد گارانتی
                            </td>
                            <td>
                                <asp:TextBox ID="txtBarcode" Style="width: 200px" runat="server"></asp:TextBox>
                            </td>
                            <td>تاریخ ایجاد</td>
                            <td>
                                <rhp:DatePicker ID="CreateDate" runat="server" DatePersian="" LabelText=""
                                    lang="fa-IR" MaxLength="10" placeholder="آیکون را کلیک نمایید" ShowOthers="False"
                                    ShowWeekNumbers="False" ToolTip="برای انتخاب روی آیکون کلیک نمایید"></rhp:DatePicker>
                            </td>

                        </tr>

                        <tr>
                            <td>تاریخ انقضاء</td>
                            <td>
                                <rhp:DatePicker ID="ExpireDate" runat="server" DatePersian="" LabelText=""
                                    lang="fa-IR" MaxLength="10" placeholder="آیکون را کلیک نمایید" ShowOthers="False"
                                    ShowWeekNumbers="False" ToolTip="برای انتخاب روی آیکون کلیک نمایید"></rhp:DatePicker>
                            </td>
                            <td>تاریخ استفاده نماینده</td>
                            <td>
                                <rhp:DatePicker ID="UseAdminDate" runat="server" DatePersian="" LabelText=""
                                    lang="fa-IR" MaxLength="10" placeholder="آیکون را کلیک نمایید" ShowOthers="False"
                                    ShowWeekNumbers="False" ToolTip="برای انتخاب روی آیکون کلیک نمایید"></rhp:DatePicker>
                            </td>
                        </tr>
                        <tr>
                            <td>تاریخ فعال کردن کاربر</td>
                            <td>
                                <rhp:DatePicker ID="ActiveUserDate" runat="server" DatePersian="" LabelText=""
                                    lang="fa-IR" MaxLength="10" placeholder="آیکون را کلیک نمایید" ShowOthers="False"
                                    ShowWeekNumbers="False" ToolTip="برای انتخاب روی آیکون کلیک نمایید"></rhp:DatePicker>
                            </td>
                            <td>عنوان کالا</td>
                            <td>
                               
                                <dx:ASPxDropDownEdit ID="ddNodes" AutoPostBack="false" Style="margin-bottom: 7px; border: 1px solid black !important; background-color: #eee6; padding: 5px;" runat="server" ClientInstanceName="ddNodes" RightToLeft="True" incrementalfilteringmode="Contains" CssClass="combodevex" Width="200px">
                                    <ClientSideEvents KeyDown="OnKeyDownCmb" />
                                    <DropDownWindowTemplate>
                                        <dx:ASPxTreeView ID="tvNodes" style="overflow:auto" AutoPostBack="false" runat="server" ClientInstanceName="tvNodes" RightToLeft="True" KeyFieldName="Id" ParentFieldName="ParentId" 
                                            AllowSelectNode="False">
                                            <ClientSideEvents NodeClick="OnNodesTreeViewNodeClick" />
                                        </dx:ASPxTreeView>
                                    </DropDownWindowTemplate>
                                </dx:ASPxDropDownEdit>
                                  
                            </td>
                        </tr>
                        <tr>
                            <td>نماینده </td>
                            <td>
                                <dx:ASPxComboBox ID="drpAdmin" Style="margin-bottom: 7px; border: 1px solid black !important; background-color: #eee6; padding: 5px;" RightToLeft="True" IncrementalFilteringMode="Contains" CssClass="combodevex" runat="server" ValueType="System.String"></dx:ASPxComboBox>
                            </td>
                            <td>وضعیت پرینت</td>
                            <td>
                                <asp:DropDownList ID="drpPrintStatus" runat="server">
                                    <asp:ListItem Value="-1">انتخاب کنید</asp:ListItem>
                                    <asp:ListItem Value="0">نمایش بارکدهای پرینت نشده</asp:ListItem>
                                    <asp:ListItem Value="1">نمایش بارکدهای پرینت شده</asp:ListItem>
                                </asp:DropDownList>
                            </td>
                        </tr>
                        <tr>

                            <td>استفاده شده توسط  </td>
                            <td>
                                <asp:DropDownList ID="drpUseBy" runat="server">
                                    <asp:ListItem Value="-1">انتخاب کنید</asp:ListItem>
                                    <asp:ListItem Value="0">کاربر</asp:ListItem>
                                    <asp:ListItem Value="1">نماینده</asp:ListItem>
                                </asp:DropDownList></td>
                            <td>فعال 
                            <asp:DropDownList ID="drpActive" runat="server">
                                <asp:ListItem Value="-1">انتخاب کنید</asp:ListItem>
                                <asp:ListItem Value="1">فعال</asp:ListItem>
                                <asp:ListItem Value="0">غیر فعال</asp:ListItem>
                            </asp:DropDownList>
                                <%--<asp:CheckBox ID="chActive" runat="server" Checked="True" />--%>
                            </td>

                            <td></td>
                        </tr>
                        <tr>
                            <td colspan="4">
                                <asp:Button ID="btnSubmit" TabIndex="0" CssClass="Submit" runat="server" Text="جست و جو" OnClick="btnSubmit_Click" />
                            </td>
                        </tr>
                    </table>
                </asp:Panel>

    <asp:Panel ID="Panel3" GroupingText="مدیریت کد های گارانتی " Style="direction: rtl; font-family: Tahoma"
        runat="server">
        <asp:UpdatePanel ID="UpdatePanel" runat="server" UpdateMode="Conditional">
            <Triggers>
                <asp:AsyncPostBackTrigger ControlID="btnRefresh" EventName="Click" />
                <asp:AsyncPostBackTrigger ControlID="btnAdd" EventName="Click" />
                <asp:AsyncPostBackTrigger ControlID="btnSubmit" EventName="Click" />
                <asp:AsyncPostBackTrigger ControlID="imgAddAssign" EventName="Click" />
                
                
                
            </Triggers>
            <ContentTemplate>

              <%-- <div id="divAssign" style="display: none">--%>

                <asp:Panel ID="panelcopy" runat="server" BorderColor="black" BorderStyle="Solid"
                             BorderWidth="4px" Direction="RightToLeft" Style="padding: 5px;top:50px;
                              background-color: rgb(255,255,255)" Width="35%">
                    <div class="Clear" style="padding: 8px; margin-right: -45px;">
                        <div class="divRight" style="width: 600px">
                            <div class="DivFieldSection">

                                <div class="Label">نماینده :  </div>
                                <dx:ASPxComboBox ID="drpAdminSelect" Style="margin-bottom: 7px; border: 1px solid black !important; background-color: #eee6; padding: 5px;" RightToLeft="True" IncrementalFilteringMode="Contains" CssClass="combodevex" runat="server" ValueType="System.String"></dx:ASPxComboBox>

                            </div>
                        </div>
                        <br />
                        <asp:Button ID="btnAssign" CssClass="btn btn-success" runat="server" Text="انتصاب" OnClick="btnAssign_Click" />
                        <asp:Button ID="btnCancel" CssClass="btn btn-success" runat="server" Text="انصراف" OnClick="btnCancel_Click" />
                    </div>
                    </asp:Panel>
            <%--    </div>--%>
                <div id="divShowInfo" style="display: none">
                    <h2 class="label">مشخصات خریدار </h2>
                    <table>
                        <tr>
                            <td class="Label">نام و نام خانوادگی :</td>
                            <td>
                                <asp:Label ID="LblName" runat="server" Text=""></asp:Label></td>
                        </tr>
                        <tr>
                            <td class="Label">کد ملی :</td>
                            <td>
                                <asp:Label ID="lblNationalCode" runat="server" Text=""></asp:Label></td>
                        </tr>
                        <tr>
                            <td class="Label">موبایل :</td>
                            <td>
                                <asp:Label ID="lblMobile" runat="server" Text=""></asp:Label></td>
                        </tr>
                         <tr>
                            <td class="Label">وزن :</td>
                            <td>
                                <asp:Label ID="lblWeight" runat="server" Text=""></asp:Label></td>
                        </tr>
                        <tr>
                            <td class="Label">تاریخ تولد :</td>
                            <td>
                                <asp:Label ID="lblBrithDayDate" runat="server" Text='<%#Eval("BrithDayDate").ToString().Length==0?"": Function.ConvertToShamsi(DateTime.Parse(Eval("BrithDayDate").ToString())) %>'></asp:Label>
                            </td>
                        </tr>
                    </table>

                </div>

                

                &nbsp;<asp:Panel ID="Panel1" GroupingText="" Style="direction: rtl" runat="server">
                    <div class="DivFieldSection">
                        <asp:ImageButton ID="btnAdd" OnClientClick="OpenAdd('','AddBarcode.aspx');" ImageUrl="~/Themes/Admintheme/Image/add.png"
                            runat="server" ToolTip="جدید" AlternateText="جدید" data-toggle="tooltip" data-original-title="Default tooltip" />
                        <asp:ImageButton ID="imgAddAssign"  ImageUrl="~/Themes/Admintheme/Image/Grid/plus.png" OnClick="imgAddAssign_Click"    onclientclick="CheckSelectAlls();"
                            runat="server" ToolTip="انتساب به نماینده" AlternateText="انتساب به نماینده" data-toggle="tooltip" data-original-title="Default tooltip" />
                          <asp:Button ID="btnCopy" runat="server" Style="display: none;" Text="" />
                            <cc1:ModalPopupExtender ID="mpecopy" runat="server" BackgroundCssClass="modalback"
                                CacheDynamicResults="True" Drag="True" PopupControlID="panelcopy" TargetControlID="btnCopy">
                            </cc1:ModalPopupExtender>
                         
                        <input id="btnSearch" type="button" onclick="ShowPanelSearch();" class="Add" value=" " title="جستجو" data-toggle="tooltip" data-original-title="Default tooltip" />

                        <asp:ImageButton ID="btnRefresh"  CausesValidation="false" OnClick="btnRefresh_Click"
                            ImageUrl="~/Themes/Admintheme/Image/Refresh.png" runat="server" ToolTip="به روز رسانی" AlternateText="به روز رسانی" data-toggle="tooltip" data-original-title="Default tooltip" />
                    </div>
                </asp:Panel>
                <asp:Panel ID="Panel2" GroupingText=" " Style="direction: rtl" runat="server">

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
                    <asp:GridView ID="grdBarcodeInfo" runat="server" AllowPaging="false" CssClass="table-data"
                        Width="100%" AutoGenerateColumns="false"
                        DataKeyNames="Id" OnPageIndexChanging="grdBarcodeInfo_PageIndexChanging" OnRowCommand="grdBarcodeInfo_RowCommand">
                        <Columns>
                            <asp:TemplateField ItemStyle-Width="6%">
                                <HeaderTemplate>
                                    <table cellpadding="0" cellspacing="0" style="width: 100%">
                                        <tr>
                                            <td>
                                                <asp:CheckBox ID="chbSelectAll" onclick="javascript:SelectAllCheckboxes(this);" runat="server" />
                                            </td>
                                            <td>
                                                <asp:ImageButton ID="imgBtnDelete" CommandName="DeleteAllRow" ImageUrl="~/Themes/Admintheme/Image/Grid/deletet.png"
                                                    OnClientClick="javascript:return DeleteAll(this)" runat="server" ToolTip="حذف" data-toggle="tooltip" data-original-title="Default tooltip" />
                                            </td>
                                        </tr>
                                    </table>
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <asp:CheckBox ID="chbDelete" runat="server" />
                                </ItemTemplate>
                                <ItemStyle Width="6%" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="ترتیب نمایش" SortExpression="Number" ItemStyle-Width="10%">
                                <ItemTemplate>
                                    <asp:ImageButton ID="btnUp" Visible='<%#(bool)Check(10) %>'  CommandName="0" ImageUrl="~/Themes/Admintheme/Image/Grid/icon2.jpg" CommandArgument='<%# Eval("Id")%>' runat="server" />

                                    <asp:Label ID="lblNumber" runat="server" Text='<%#Eval("Number")%>'></asp:Label>
                                    <asp:ImageButton ID="btnDown" Visible='<%#(bool)Check(11) %>'  CommandName="1" ImageUrl="~/Themes/Admintheme/Image/Grid/icon1.jpg" CommandArgument='<%# Eval("Id")%>' runat="server" />


                                </ItemTemplate>
                               
                            </asp:TemplateField>
                            <asp:BoundField DataField="Code" HeaderText="بارکد" SortExpression="Code" />
                            <asp:TemplateField HeaderText="تاریخ ایجاد">
                                <ItemTemplate>
                                    <asp:Label ID="lblCreateDate" runat="server" Text='<%# Eval("CreateDate").ToString()%>'>
                                    </asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="تاریخ انقضاء">
                                <ItemTemplate>
                                    <asp:Label ID="lblExpireDate" runat="server" Text='<%# Eval("pExpireDate").ToString()%>'>
                                    </asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="تاریخ استفاده نماینده">
                                <ItemTemplate>
                                    <asp:Label ID="lblUseAdminDate" runat="server" Text='<%#Function.GetNullString(Eval("UseAdminDate").ToString()) != null? Eval("UseAdminDate").ToString():""%>'>
                                    </asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField ItemStyle-Width="8%" HeaderText="تاریخ فعال کردن کاربر">
                                <ItemTemplate>
                                    <asp:Label ID="lblActiveUserDate" runat="server" Text='<%#Function.GetNullString(Eval("UseUserDate").ToString()) != null? Eval("UseUserDate").ToString():""%>'>
                                    </asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:BoundField DataField="ProductName" HeaderText="عنوان کالا" />
                            <asp:BoundField DataField="AdminName" HeaderText="نماینده" />
                            <asp:TemplateField HeaderText="وضعیت">
                                <ItemTemplate>
                                    <asp:LinkButton ID="btnShowInList" Style="padding-top: 0px;" runat="server" CommandArgument='<%#Eval("Id").ToString()+"~"+Eval("ActiveStatus").ToString() %>'
                                        CommandName="ShowInList" CssClass='<%#FindCssClass(Eval("ActiveStatus")) %>' ToolTip='<%#Eval("IsActive")%>'></asp:LinkButton>

                                </ItemTemplate>

                            </asp:TemplateField>

                            <asp:TemplateField>
                                <ItemTemplate>
                                    <asp:ImageButton ID="btnShowInfo" CommandName="ShowInfo" runat="server" ImageUrl="~/Themes/Admintheme/Image/Grid/detail.png"
                                        Width="15px" Height="15px" ToolTip=" مشخصات خریدار " AlternateText="مشخصات خریدار" CommandArgument='<%# Eval("Id")%>' data-toggle="tooltip" data-original-title="Default tooltip" />
                                    <asp:ImageButton ID="btnEdit" CommandName="EditRow" runat="server" ImageUrl="~/Themes/Admintheme/Image/Grid/edit.png"
                                        Width="15px" Height="15px" ToolTip="ویرایش" AlternateText="ویرایش" CommandArgument='<%# Eval("Id")%>' data-toggle="tooltip" data-original-title="Default tooltip" />
                                    <asp:ImageButton ID="imgBtnDelete" OnClientClick="javascript:return selectedRowInGridView(this)"
                                        CommandName="DeleteRow" ImageUrl="~/Themes/Admintheme/Image/Grid/delete.png"
                                        ToolTip="حذف" AlternateText="حذف" data-toggle="tooltip" data-original-title="Default tooltip"
                                        CommandArgument='<%# Eval("Id")%>' Width="15px" runat="server" />
                                </ItemTemplate>
                                <ItemStyle></ItemStyle>
                            </asp:TemplateField>
                        </Columns>
                        <EmptyDataTemplate>
                            تاکنون هیچ اطلاعاتی ثبت نشده است
                        </EmptyDataTemplate>
                        <HeaderStyle CssClass="HeadGrid" />
                        <PagerSettings Position="TopAndBottom" />
                        <PagerStyle CssClass="FooterGrid" />
                        <RowStyle HorizontalAlign="Center" />
                    </asp:GridView>


                    <div class="footer-data">
                        <asp:PlaceHolder ID="Pg" runat="server">
                            <custom:Pager ID="custPager" runat="server" OnPageChanged="custPager_PageChanged" />
                        </asp:PlaceHolder>
                    </div>



                </asp:Panel>
            </ContentTemplate>
        </asp:UpdatePanel>
    </asp:Panel>
     




    <div align="left">
        <asp:ImageButton ID="imgbtnReportSellerXls" data-toggle="modal" data-target="#myModal" Width="40px" Height="40px" runat="server" ImageUrl="~/Themes/Admintheme/Image/excel.png" />
    </div>
    <div id="myModal" class="modal fade" style="z-index: 999999;" role="dialog">
        <div class="modal-dialog">

            <!-- Modal content-->
            <div class="modal-content">
                <div class="modal-header">
                    <button type="button" class="close" data-dismiss="modal">&times;</button>
                    <h4 class="modal-title">خروجی اکسل</h4>
                </div>
                <div class="modal-body">
                    <table>
                        <tr>
                            <td style="text-align: right">از رکورد:<asp:TextBox Style="width: 40%" Text="1" ID="txtFrom" runat="server"></asp:TextBox>
                            </td>
                        </tr>
                        <tr>
                            <td style="text-align: right">تا رکورد :<asp:DropDownList Width="40%" ID="drpEnd" runat="server">
                                <asp:ListItem>100</asp:ListItem>
                                <asp:ListItem>500</asp:ListItem>
                                <asp:ListItem>1000</asp:ListItem>
                                <asp:ListItem>2000</asp:ListItem>
                                <asp:ListItem>5000</asp:ListItem>
                            </asp:DropDownList>
                            </td>
                        </tr>
                    </table>



                </div>
                <div class="modal-footer">
                    <asp:LinkButton ID="btnExport" CssClass="btn btn-primary" runat="server" OnClick="btnExport_Click">خروجی اکسل</asp:LinkButton>


                </div>
            </div>

        </div>
    </div>
    <script type="text/javascript">
        $(document).ready(function () {

            $("#Add").dialog({
                autoOpen: false
            , width: 800,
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
        PatchJQuery();
        function PatchJQuery() {
            if (!window.jQuery || !window.jQuery.clean)
                return;

            var original = window.jQuery.clean;
            window.jQuery.clean = function (elems, context, fragment, scripts) {
                var execResult = original.call(jQuery, elems, context, fragment, scripts);
                if (scripts && scripts.length) {
                    for (var i = scripts.length - 1; i >= 0; i--) {
                        var script = scripts[i];
                        if (IsDXScript(script))
                            ArrayRemoveAt(scripts, i);
                    }
                }
                return execResult;
            };
        }

        // Utils
        function IsDXScript(script) {
            return script && script.id && script.id.indexOf("dx") == 0;
        }
        function ArrayRemoveAt(array, index) {
            if (index >= 0 && index < array.length) {
                for (var i = index; i < array.length - 1; i++)
                    array[i] = array[i + 1];
                array.pop();
            }
        }

    </script>



</asp:Content>

