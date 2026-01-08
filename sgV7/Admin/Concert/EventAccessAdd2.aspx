<%@ Page Language="C#" AutoEventWireup="true" CodeFile="EventAccessAdd2.aspx.cs" Inherits="Admin_Concert_EventAccessAdd2" %>

<%@ Register Assembly="DevExpress.Web.ASPxTreeList.v15.2, Version=15.2.4.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web.ASPxTreeList" TagPrefix="dx" %>
<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.4.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dx" %>
<%@ Register Assembly="DevExpress.Web.ASPxTreeList.v15.2" Namespace="DevExpress.Web.ASPxTreeList" TagPrefix="dx" %>
<%@ Register Assembly="Heidarpour.WebControlUI" Namespace="Heidarpour.WebControlUI" TagPrefix="rhp" %>

<%@ Register Assembly="HRaz.MessageBox" Namespace="HRaz.MessageBox" TagPrefix="MSG" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <link href="~/Themes/Admin/Styles/Grid.css" rel="stylesheet" />
    <script src="../../Themes/Admin/Js/jquery.blockUI.js"></script>
    <script src="../../Themes/Admin/Js/jquery.min.js"></script>
    <script src="../../Themes/Admin/Js/Grid.js"></script>
    <link href='<%#ResolveUrl("../../Themes/Concert/css/"+CssName)%>' rel="stylesheet" />
    <link href="/Themes/Public/bootstrap/css/bootstrap.rtl.min.css" rel="stylesheet" />
    <script type="text/javascript">
        function SuccessSubmit() {
            window.top.window.RefreshPage();
        }

        function fail(Msg) {
            alert(Msg);
        }
    </script>
    <script type="text/javascript">
        $(document).ready(function () {
            $(window).load(function () { $.unblockUI(); });
        });
    </script>
    <script language="javascript" type="text/javascript">

        function SelectAllCheckboxes(chk) {

            $('[id$="CheckBoxListRowCaption"]').find("input:checkbox[Id*=CheckBoxListRowCaption]").each(function () {

                if (this != chk) {
                    this.checked = chk.checked;
                }
            });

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
            /*border: solid 1px !important;*/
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
    <style>
        .form-horizontal .form-group {
            margin-left: 0 !important;
            margin-right: -15px;
        }
    </style>
</head>
<body style="font-family: BYekan; padding: 10px;" class="form-horizontal">

    <form id="form1" runat="server">
        <asp:ScriptManager ID="ScriptManager1" runat="server">
        </asp:ScriptManager>
       
        <asp:UpdatePanel ID="update" runat="server">
            <Triggers>
                <asp:PostBackTrigger ControlID="btnSubmit" />
                <asp:PostBackTrigger ControlID="btnChangeOrder" />
                
            </Triggers>
            <ContentTemplate>
                <div class="form-group" style="text-align: center; display: none" id="divImage">

                    <asp:Image ID="Image1" runat="server" ImageUrl="~/Themes/Public/Paging/images/ajax-loader.gif" />

                </div>
                <div class="form-group">

                    <div class="col-sm-12" style="background-color: #80808021; padding: 6px; margin-right: 12px; font-size: 17px;">
                        <label class="control-label" for="email">
                            عنوان برنامه:
                            <asp:Label ID="lblEventName" runat="server" Text="Label"></asp:Label>
                        </label>

                    </div>
                </div>
                <div class="form-group">
                    <label class="control-label col-sm-2" for="pwd">تاریخ اعمال دسترسی : </label>
                    <div class="col-sm-10">
                        <rhp:DatePicker ID="StartDate" runat="server" DatePersian="" LabelText=""
                            lang="fa-IR" MaxLength="10" placeholder="آیکون را کلیک نمایید" ShowOthers="False"
                            ShowWeekNumbers="False" ToolTip="برای انتخاب روی آیکون کلیک نمایید"></rhp:DatePicker>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" Display="Dynamic" ForeColor="Red" ErrorMessage="*" ControlToValidate="StartDate" ValidationGroup="btnsubmit"></asp:RequiredFieldValidator>

                    </div>
                </div>
                <div class="form-group">
                    <label class="control-label col-sm-2" for="pwd">تاریخ انقضای دسترسی : </label>
                    <div class="col-sm-10">
                        <rhp:DatePicker ID="ExpireDate" runat="server" DatePersian="" LabelText=""
                            lang="fa-IR" MaxLength="10" placeholder="آیکون را کلیک نمایید" ShowOthers="False"
                            ShowWeekNumbers="False" ToolTip="برای انتخاب روی آیکون کلیک نمایید"></rhp:DatePicker>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" Display="Dynamic" ForeColor="Red" ErrorMessage="*" ControlToValidate="ExpireDate" ValidationGroup="btnsubmit"></asp:RequiredFieldValidator>

                    </div>
                </div>
                <%--<div class="form-group">
                     <asp:GridView ID="grdEventDayBlock" runat="server" PagerStyle-CssClass="FooterGrid" AllowPaging="true" CssClass="table-data"
                        PagerSettings-Visible="true" PageSize="10" Width="100%" HeaderStyle-CssClass="HeadGrid" AutoGenerateColumns="False"
                        DataKeyNames="edbId"  >
                        <Columns>
                            <asp:TemplateField ItemStyle-Width="6%">
                                <HeaderTemplate>
                                    <table cellpadding="0" cellspacing="0" style="width: 100%">
                                        <tr>
                                            <td>
                                                <asp:CheckBox ID="chbSelectAll" onclick="javascript:SelectAllCheckboxes(this);" runat="server" />
                                            </td>
                                            <td>
                                                <asp:ImageButton ID="imgBtnDelete" CommandName="DeleteAllRow" ImageUrl="~/Themes/Admintheme/Image/Grid/deletet.png" Visible='<%#(bool)Check(1) %>'
                                                    OnClientClick="javascript:return DeleteAll(this)" runat="server" ToolTip="حذف" data-toggle="tooltip" data-original-title="Default tooltip" />
                                            </td>
                                        </tr>
                                    </table>
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <asp:CheckBox ID="chbDelete" runat="server" />
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:BoundField DataField="EventDayName" HeaderText="سانس" />
                            <asp:BoundField DataField="BlockName" HeaderText="جایگاه" />
                            
                           
                        </Columns>
                        <EmptyDataTemplate>
                            تاکنون هیچ اطلاعاتی ثبت نشده است
                        </EmptyDataTemplate>
                        <HeaderStyle CssClass="HeadGrid" />
                        <PagerSettings Position="TopAndBottom" />
                    </asp:GridView>


                </div>--%>
                <div class="form-group">
                    <label class="control-label col-sm-2" for="pwd">عنوان سانس:</label>
                    <div class="col-sm-10">
                        <dx:ASPxComboBox ID="drpSans" RightToLeft="True" IncrementalFilteringMode="Contains" CssClass="combodevex" AutoPostBack="true" OnSelectedIndexChanged="drpSans_SelectedIndexChanged" runat="server" ValueType="System.String"></dx:ASPxComboBox>
                    </div>
                </div>
                <div class="form-group">
                    <label class="control-label col-sm-2" for="pwd">عنوان جایگاه:</label>
                    <div class="col-sm-10">
                        <dx:ASPxComboBox ID="drpBlock" RightToLeft="True" IncrementalFilteringMode="Contains" CssClass="combodevex" AutoPostBack="true" OnSelectedIndexChanged="drpBlock_SelectedIndexChanged" runat="server" ValueType="System.String"></dx:ASPxComboBox>
                    </div>
                </div>
                <div id="divForLessChair" runat="server" class="form-group">
                    <label class="control-label col-sm-2" for="pwd">همه صندلی ها</label>
                    <div class="col-sm-10">
                        <asp:CheckBox ID="chAllChair" Checked="true" AutoPostBack="true" OnCheckedChanged="chAllChair_CheckedChanged" runat="server" />
                    </div>
                </div>

                <div class="form-group">
                    <div class="col-sm-offset-1 col-sm-10">
                        <asp:Panel ID="pnlchair" Visible="false" runat="server">

                            <div style="width: 100%; float: right">
                                <div class="table-wrapper6">
                                    <div class="table-scroll6">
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
                                                            <div style="text-align: right; display: inline-block; position: relative; float: right; width: 30px">
                                                                <asp:Label ID="lblRightCaption" runat="server" Text='<%#Eval("RowCaption") %>' Style="position: absolute; bottom: 0px; right: 6px; color: #d9534f"></asp:Label>
                                                            </div>
                                                            <div style="display: inline-block; float: right; position: relative;">
                                                                <asp:Label ID="lblChairID" runat="server" Text='<%#Eval("ChairHallID") %>' Visible="false"></asp:Label>
                                                                <asp:DataList ID="dtinr" runat="server" RepeatColumns="0" RepeatDirection="Horizontal">
                                                                    <ItemTemplate>

                                                                        <asp:Label ID="lblNoExist" runat="server" Visible="false" Text='<%#Eval("NoExist").ToString() %>'></asp:Label>


                                                                        <asp:LinkButton ID="btnChair" runat="server" CommandArgument='<%#Eval("ChairHallID").ToString()+"~"+Eval("ChairID").ToString() %>'
                                                                            CommandName="Press" CssClass='<%# bool.Parse(Eval("NoExist").ToString())?"ChairNoExist":Eval("ColorNumber").ToString() %>'><%# bool.Parse(Eval("NoExist").ToString())?"":Eval("ChairInRadif") %></asp:LinkButton>

                                                                        <br />

                                                                    </ItemTemplate>
                                                                </asp:DataList>
                                                            </div>
                                                            <div style="display: inline-block; position: relative; text-align: left; float: right; width: 30px">
                                                                <asp:Label ID="lblLeftCaption" runat="server" Text='<%#Eval("RowCaption") %>' Style="position: absolute; bottom: 0px; left: 5px; color: #d9534f"></asp:Label>
                                                            </div>
                                                        </div>
                                                    </div>
                                                </div>

                                            </ItemTemplate>
                                        </asp:Repeater>
                                    </div>
                                </div>

                                <asp:Panel ID="pnlChairType" Style="border: 2px solid #337ab7; margin-top: 15px; padding: 10px; width: 100%; overflow: auto;" runat="server">
                                    <h5 style="margin-top: 0;"><b>راهنمای نوع قیمت ها :</b></h5>
                                    <asp:Table ID="tbcolor" runat="server">
                                        <asp:TableRow ID="TableRow1" runat="server">
                                            <asp:TableCell ID="TableCell1" runat="server"></asp:TableCell>
                                            <asp:TableCell ID="TableCell2" runat="server"></asp:TableCell>
                                        </asp:TableRow>

                                    </asp:Table>
                                </asp:Panel>
                            </div>
                            <br />

                            <div>
                                <div class="col-xs-12">
                                    <div class="table-wrapper2">
                                        <div class="table-scroll3">
                                            <div class="col-xs-12 head-decoration">
                                                <h4 class="title-ttt">انتخاب صندلی های مورد نظر</h4>
                                                <div class="col-xs-12" style="padding: 10px">
                                                    <div class="col-xs-2" style="height: 200px; overflow-y: auto;">
                                                        <p>
                                                            <asp:CheckBox ID="chbSelectAll" onclick="javascript:SelectAllCheckboxes(this);" runat="server" />
                                                            ردیف
                                                        </p>
                                                        <p>
                                                            <asp:CheckBoxList ID="CheckBoxListRowCaption" runat="server">
                                                            </asp:CheckBoxList>
                                                        </p>
                                                    </div>
                                                    <div class="col-xs-10">
                                                        <p class="text-center"></p>
                                                        <p>
                                                            ستون از 
                                               <asp:TextBox ID="TextBoxFrom" CssClass="selectChair" onkeypress="return IsNumber(event);" runat="server"></asp:TextBox>

                                                            تا
                                                <asp:TextBox ID="TextBoxEnd" CssClass="selectChair" onkeypress="return IsNumber(event);" runat="server"></asp:TextBox>

                                                        </p>
                                                        <div class="col-xs-12">
                                                            <asp:LinkButton ID="btnChangeOrder" runat="server" CssClass="btn btn-info" OnClick="btnChangeOrder_Click">انتخاب</asp:LinkButton>

                                                            <br />
                                                            <br />
                                                            <asp:Label ID="lblMessage" ForeColor="Green" runat="server" Text=""></asp:Label>

                                                        </div>
                                                    </div>


                                                </div>
                                                <br />

                                            </div>


                                        </div>

                                    </div>
                                </div>

                            </div>

                        </asp:Panel>
                        <div class="col-xs-10">
                            <br />
                            <asp:LinkButton CssClass="btn btn-success" ID="btnSubmit" ValidationGroup="btnsubmit" runat="server" OnClick="btnSubmit_Click">ثبت </asp:LinkButton>
                            <br />
                            <MSG:MessageBox ID="MessageBox" runat="server" CloseMessage="بستن" Message="خطا."
                                MessageType="Submit" Visible="False" />
                            <br />
                        </div>
                    </div>
                </div>

            </ContentTemplate>
        </asp:UpdatePanel>
        <cc1:UpdatePanelAnimationExtender ID="UpdatePanelAnimationExtender1"
            TargetControlID="update" runat="server">
            <Animations>
            <OnUpdating>
               <Parallel duration="0">
                    <ScriptAction Script="onUpdating();" />
                 
                </Parallel>
            </OnUpdating>
            <OnUpdated>
                <Parallel duration="0">
                    <ScriptAction Script="onUpdated();" />
               
                </Parallel>
            </OnUpdated>
            </Animations>
        </cc1:UpdatePanelAnimationExtender>











        <%-- <h4 style="color:red">توجه:</h4>
        <h5>کاربر گرامی در صورتی که صندلی فروخته و یا رزرو شده باشد ،امکان تغییر قیمت آن وجود ندارد</h5>
        <asp:UpdatePanel ID="UpdatePanel" runat="server" UpdateMode="Conditional">

            <ContentTemplate>
                <div dir="rtl" style="padding: 12px;">

                    <asp:Panel ID="pnlchair"  Visible="false" runat="server">
                        <h4> <asp:Label ID="lblCaption" runat="server" Text="Label"></asp:Label> </h4>
                        <div style="width: 100%; float: right">
                            <div class="table-wrapper6">
                                <div class="table-scroll6">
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
                                                        <div style="text-align: right; display: inline-block; position: relative; float: right; width: 30px">
                                                            <asp:Label ID="lblRightCaption" runat="server" Text='<%#Eval("RowCaption") %>' Style="position: absolute; bottom: 0px; right: 6px; color: #d9534f"></asp:Label>
                                                        </div>
                                                        <div style="display: inline-block; float: right; position: relative;">
                                                            <asp:Label ID="lblChairID" runat="server" Text='<%#Eval("ChairHallID") %>' Visible="false"></asp:Label>
                                                            <asp:DataList ID="dtinr" runat="server" RepeatColumns="0" RepeatDirection="Horizontal">
                                                                <ItemTemplate>

                                                                    <asp:Label ID="lblNoExist" runat="server" Visible="false" Text='<%#Eval("NoExist").ToString() %>'></asp:Label>
                                                                   
                                                                    <asp:LinkButton ID="btnChair" runat="server" CommandArgument='<%#Eval("ChairHallID").ToString()+"~"+Eval("ChairID").ToString() %>'
                                                                        CommandName="Press" CssClass='<%# bool.Parse(Eval("NoExist").ToString())?"ChairNoExist":Eval("ColorNumber").ToString() %>'><%# bool.Parse(Eval("NoExist").ToString())?"":Eval("ChairInRadif") %></asp:LinkButton>

                                                                    <br />

                                                                </ItemTemplate>
                                                            </asp:DataList>
                                                        </div>
                                                        <div style="display: inline-block; position: relative; text-align: left; float: right; width: 30px">
                                                            <asp:Label ID="lblLeftCaption" runat="server" Text='<%#Eval("RowCaption") %>' Style="position: absolute; bottom: 0px; left: 5px; color: #d9534f"></asp:Label>
                                                        </div>
                                                    </div>
                                                </div>
                                            </div>
                                            
                                        </ItemTemplate>
                                    </asp:Repeater>
                                </div>
                            </div>
                      
                        <asp:Panel ID="pnlChairType"  style="border: 2px solid #337ab7; margin-top: 15px; padding: 10px;width: 100%;overflow: auto;" runat="server">
                            <h5 style="margin-top:0;"><b>راهنمای نوع قیمت ها :</b></h5>
                            <asp:Table ID="tbcolor" runat="server">
                                <asp:TableRow ID="TableRow1" runat="server">
                                    <asp:TableCell ID="TableCell1" runat="server"></asp:TableCell>
                                    <asp:TableCell ID="TableCell2" runat="server"></asp:TableCell>
                                </asp:TableRow>

                            </asp:Table>
                        </asp:Panel>
                              </div>
                        <br />

                        <div>
                            <div class="col-xs-12">
                                <div class="table-wrapper2">
                                    <div class="table-scroll3">
                                        <div class="col-xs-12 head-decoration">
                                            <h4 class="title-ttt">اعمال تغییرات چیدمان</h4>
                                            <div class="col-xs-12" style="padding: 10px">
                                                <div class="col-xs-2">
                                                    <p>
                                                        <asp:CheckBox ID="chbSelectAll" onclick="javascript:SelectAllCheckboxes(this);" runat="server" />
                                                        ردیف
                                                    </p>
                                                    <p>
                                                        <asp:CheckBoxList ID="CheckBoxListRowCaption" runat="server">
                                                        </asp:CheckBoxList>
                                                    </p>
                                                </div>
                                                <div class="col-xs-6">
                                                    <p class="text-center"></p>
                                                    <p>
                                                        ستون از 
                                               <asp:TextBox ID="TextBoxFrom" CssClass="selectChair" onkeypress="return IsNumber(event);" runat="server"></asp:TextBox>

                                                        تا
                                                <asp:TextBox ID="TextBoxEnd" CssClass="selectChair" onkeypress="return IsNumber(event);" runat="server"></asp:TextBox>

                                                    </p>
                                                    <div class="col-xs-12">
                                                        <asp:LinkButton ID="btnChangeOrder" runat="server" CssClass="btn btn-info" OnClick="btnChangeOrder_Click">اعمال تغییرات</asp:LinkButton>
                                                        &nbsp;<asp:LinkButton ID="btnCancel" runat="server" CssClass="btn btn-danger" OnClick="btnCancel_Click">انصراف</asp:LinkButton>
                                                       <br />
                                                        <br />
                                                        <asp:Label ID="lblMessage" ForeColor="Green" runat="server" Text=""></asp:Label>
                                                        
                                                     
                                                    </div>
                                                </div>
                                                <div class="col-xs-4">
                                                    نوع صندلی :
                                                    <asp:DropDownList ID="drpPrice" Width="100px" CssClass="textboxx" runat="server">
                                                    </asp:DropDownList>
                                                </div>


                                            </div>
                                            <br />

                                        </div>


                                    </div>

                                </div>
                            </div>

                        </div>
                        <div class="col-xs-10">
                            <br />
                            <asp:LinkButton CssClass="btn btn-success" ID="btnSubmit" runat="server" OnClick="btnSubmit_Click">ثبت تغییرات</asp:LinkButton>
                            <br />
                            <MSG:MessageBox ID="MessageBox" runat="server" CloseMessage="بستن" Message="خطا."
                                MessageType="Submit" Visible="False" />
                            <br />
                        </div>
                    </asp:Panel>

                    <br />
                </div>
            </ContentTemplate>
            <Triggers>
                <asp:PostBackTrigger ControlID="btnSubmit" />
            </Triggers>
        </asp:UpdatePanel>--%>
    </form>
</body>
</html>
