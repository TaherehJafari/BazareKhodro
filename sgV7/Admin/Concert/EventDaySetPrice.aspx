<%@ Page Language="C#" AutoEventWireup="true" CodeFile="EventDaySetPrice.aspx.cs" Inherits="Admin_Concert_EventDaySetPrice" %>

<%@ Register Assembly="HRaz.MessageBox" Namespace="HRaz.MessageBox" TagPrefix="MSG" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <link href="~/Themes/Admin/Styles/Grid.css" rel="stylesheet" />
    <script src="../../Themes/Admin/Js/jquery.blockUI.js"></script>
    <script src="../../Themes/Admin/Js/jquery.min.js"></script>
    <script src="../../Themes/Admin/Js/Grid.js"></script>
        <link href='<%#ResolveUrl("../../Themes/Concert/css/"+CssName)%>' rel="stylesheet" />
    <%--<link href="../../Themes/Admin/Styles/FullStyle.css" rel="stylesheet" />--%>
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

            $('#<%=CheckBoxListRowCaption.ClientID %>').find("input:checkbox[Id*=CheckBoxListRowCaption]").each(function () {

                if (this != chk) {
                    this.checked = chk.checked;
                }
            });
        }



    </script>
</head>
<body style="font-family:BYekan;padding: 10px;">
    <form id="form1" runat="server">
        <asp:ScriptManager ID="ScriptManager1" runat="server">
        </asp:ScriptManager>
        <h4 style="color:red">توجه:</h4>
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
                                                                    <%--<asp:Label ID="lblcolNumber" Style="text-align: center; display: block;" runat="server" Text='<%#Eval("Col").ToString() %>'
                                                        Visible='<%# ((bool.Parse(Eval("NoExist").ToString())?false:true)&&((((Container as DataListItem).NamingContainer as DataList).NamingContainer as RepeaterItem).ItemIndex==0)) %>'></asp:Label>--%>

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
                                                        
                                                        <%--<asp:LinkButton ID="btnClear" runat="server" CssClass="btn btn-danger" OnClick="btnClear_Click">پاک کردن</asp:LinkButton>--%>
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
        </asp:UpdatePanel>
    </form>
</body>
</html>
