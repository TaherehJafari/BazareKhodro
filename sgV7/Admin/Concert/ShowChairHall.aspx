<%@ Page Language="C#" AutoEventWireup="true" CodeFile="ShowChairHall.aspx.cs" Inherits="Admin_Concert_ShowChairHall" %>

<%@ Register Assembly="HRaz.MessageBox" Namespace="HRaz.MessageBox" TagPrefix="MSG" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <script src="../../Themes/Admin/Js/jquery.min.js"></script>
    <link href="/Themes/Admin/Styles/Grid.css" rel="stylesheet" />
    <link href='<%#ResolveUrl("../../Themes/Concert/css/"+CssName)%>' rel="stylesheet" />
    <%--<link href="../../Themes/Concert/css/ChairAdmin.css" rel="stylesheet" />--%>
    <%-- <script src="../../Themes/Admin/Js/jquery.blockUI.js"></script>
   
    <script src="../../Themes/Admin/Js/Grid.js"></script>--%>
    <%--<link href="../../Themes/Admin/Styles/FullStyle.css" rel="stylesheet" />--%>
    <link href="/Themes/Admintheme/Styles/bootstrap.css" rel="stylesheet" type="text/css" />

    <link href="/Themes/Public/bootstrap/css/bootstrap.rtl.min.css" rel="stylesheet" />
    <script type="text/javascript">
        function SuccessSubmit() {

            window.top.window.RefreshPage();
        }

        function fail(Msg) {
            alert(Msg);
        }
    </script>
    <style>
        .colNumber {
            width: 19px;
            display: inline-block;
            font-size: 10px;
        }
    </style>
    <%--  <style type="text/css">
        .auto-style1 {
            height: 42px;
        }
    </style>--%>
</head>
<body style="font-family: BYekan;">
    <form id="form1" runat="server">
        <div style="padding: 10px" class="font-13">
            <h4>
                <asp:Label ID="lblBlockName" runat="server" Text=""></asp:Label></h4>
            <asp:LinkButton ID="btnEdit" runat="server" CssClass="btn btn-success" OnClick="btnEdit_Click">ویرایش</asp:LinkButton>
            <div style="width: 100%; float: right">
                <div class="table-wrapper6">
                    <div class="table-scroll6">
                        <asp:Repeater ID="rpChair" runat="server">
                            <ItemTemplate>

                                <div id="trStage" runat="server" visible='<%#Container.ItemIndex==0?true:false %>' style="text-align: center; background-color: #eae7e1; width: 100%; float: right">

                                    <asp:Label ID="Label2" Style="text-align: center" runat="server" BackColor="#EAE7E1" Font-Bold="True" Font-Size="Larger"
                                        ForeColor="Black" Text="سن"></asp:Label>

                                </div>

                                <div class="FitContent">

                                    <div class="divrow">

                                        <div class="divcol">

                                            <asp:Repeater ID="rpCol" runat="server">
                                                <ItemTemplate>

                                                    <div id="lblcolNumber" class="colNumber">
                                                        <%#Eval("Col").ToString() %>
                                                    </div>
                                                </ItemTemplate>
                                            </asp:Repeater>
                                        </div>

                                        <div class="divChair">
                                            <div style="text-align: right; display: inline-block; position: relative; float: right; width: 30px">

                                                <asp:Label ID="Label1" runat="server" Text='<%#Eval("RowNumber") %>' Style="position: absolute; bottom: 0px; left: 34px; color: #1cc0ece6"></asp:Label>

                                                <asp:Label ID="lblRightCaption" runat="server" Text='<%#Eval("RowCaption") %>' Style="position: absolute; bottom: 0px; right: 6px; color: #d9534f"></asp:Label>


                                            </div>
                                            <div style="display: inline-block; float: right; position: relative;">
                                                <asp:Label ID="lblChairID" runat="server" Text='<%#Eval("ChairHallID") %>' Visible="false"></asp:Label>
                                                <asp:DataList ID="dtinr" runat="server" RepeatColumns="0" RepeatDirection="Horizontal">
                                                    <ItemTemplate>

                                                        <asp:Label ID="lblNoExist" runat="server" Visible="false" Text='<%#Eval("NoExist").ToString() %>'></asp:Label>
                                                        <%--<asp:Label ID="lblcolNumber" Style="text-align: center; display: block;" runat="server" Text='<%#Eval("Col").ToString() %>'
                                                        Visible='<%# ((bool.Parse(Eval("NoExist").ToString())?false:true)&&((((Container as DataListItem).NamingContainer as DataList).NamingContainer as RepeaterItem).ItemIndex==0)) %>'></asp:Label>--%>

                                                        <%-- <asp:LinkButton ID="btnChair"  ToolTip='<%# bool.Parse(Eval("NoExist").ToString())?" ":Eval("BlockNameChair").ToString() %>' runat="server" CommandArgument='<%#Eval("ChairHallID").ToString()+"~"+Eval("ChairID").ToString() %>'
                                                            CommandName="Press" CssClass='<%# bool.Parse(Eval("NoExist").ToString())?"ChairNoExist":"chairGreen" %>'>
                                                            <%# bool.Parse(Eval("NoExist").ToString())?"":(Eval("BlockNameChair").ToString()!=""?"<div>"+Eval("BlockNameChair").ToString()+"_":"")+Eval("ChairInRadif")+"</div>" %></asp:LinkButton>--%>

                                                        <asp:LinkButton ID="btnChair" runat="server" CommandArgument='<%#Eval("ChairHallID").ToString()+"~"+Eval("ChairID").ToString() %>'
                                                            CommandName="Press" CssClass='<%# bool.Parse(Eval("NoExist").ToString())?"ChairNoExist":"chairGreen" %>'><%# bool.Parse(Eval("NoExist").ToString())?"":Eval("ChairInRadif") %></asp:LinkButton>

                                                        <br />

                                                    </ItemTemplate>
                                                </asp:DataList>
                                            </div>
                                            <div style="display: inline-block; position: relative; text-align: left; float: right; width: 30px">
                                                <asp:Label ID="Label3" runat="server" Text='<%#Eval("RowNumber") %>' Style="position: absolute; bottom: 0px; right: 34px; color: #1cc0ece6"></asp:Label>

                                                <asp:Label ID="lblLeftCaption" runat="server" Text='<%#Eval("RowCaption") %>' Style="position: absolute; bottom: 0px; left: 5px; color: #d9534f"></asp:Label>
                                            </div>
                                        </div>
                                    </div>
                                </div>

                            </ItemTemplate>
                        </asp:Repeater>
                        <div class="FitContent" style="text-align: center; margin-top: 12px; margin-bottom: 12px;">
                            <span>عنوان ردیف :<asp:Label ID="Label4" runat="server" Style="background-color: #1cc0ece6; padding: 0px 10px 0px 10px;" Text=""></asp:Label></span>
                            <span>عنوان نمایشی در سالن :<asp:Label ID="Label5" runat="server" Style="background-color: #d9534f; padding: 0px 10px 0px 10px;" Text=""></asp:Label></span>

                        </div>
                    </div>
                </div>

            </div>
            <MSG:MessageBox ID="MessageBox" runat="server" CloseMessage="بستن" Message="خطا."
                MessageType="Submit" Visible="False" />
            <div id="divChangeOrder" runat="server" visible="false">
                <div class="col-xs-12">
                    <div class="col-xs-6">
                        <div class="table-wrapper2">
                            <div class="table-scroll3">
                                <div class="col-xs-12 head-decoration">
                                    <h4 class="title-ttt">اعمال تغییرات چیدمان</h4>
                                    <div class="col-xs-12" style="padding: 10px">
                                        <div class="col-xs-4" style="text-align: right; padding: 0;">
                                            <div>
                                                <asp:CheckBox ID="chbSelectAll" onclick="javascript:SelectAllCheckboxes(this);" runat="server" />
                                                <span>همه ردیف ها</span>
                                            </div>
                                            <div>
                                                <asp:CheckBoxList ID="CheckBoxListRowCaption" runat="server">
                                                </asp:CheckBoxList>
                                            </div>
                                        </div>
                                        <div class="col-xs-8">

                                            <p>
                                                ستون از 
                                                <asp:TextBox ID="TextBoxFrom" CssClass="selectChair" runat="server"></asp:TextBox>

                                                تا
                                                <asp:TextBox ID="TextBoxEnd" CssClass="selectChair" runat="server"></asp:TextBox>
                                            </p>
                                            <div class="col-xs-12">
                                                <asp:LinkButton ID="btnChangeOrder" runat="server" CssClass="btn btn-info" OnClick="btnChangeOrder_Click">اعمال </asp:LinkButton>
                                                &nbsp;<asp:LinkButton ID="btnCancel" runat="server" CssClass="btn btn-danger" OnClick="btnCancel_Click">انصراف</asp:LinkButton>
                                            </div>
                                        </div>

                                    </div>
                                </div>


                            </div>

                        </div>
                    </div>
                    <div class="col-xs-6">
                        <div class="table-wrapper2">
                            <div class="table-scroll3">
                                <div class="col-xs-12 head-decoration">
                                    <h4 class="title-ttt">تغییر عنوان صندلی ها</h4>
                                    <div class="col-xs-12" style="padding: 10px">
                                        <div class="col-xs-4" style="text-align: right; padding: 0;">
                                            <div>
                                                <asp:CheckBox ID="CheckBoxAllCaption" onclick="javascript:SelectAllCheckboxesCaption(this);" runat="server" />
                                                <span>همه ردیف ها</span>
                                            </div>
                                            <div>
                                                <asp:CheckBoxList ID="CheckBoxListCaption" runat="server">
                                                </asp:CheckBoxList>
                                            </div>
                                        </div>
                                        <div class="col-xs-8">

                                            <div>
                                                ستون از 
                                                <asp:TextBox ID="txtFrom" CssClass="selectChair" runat="server"></asp:TextBox>

                                                تا
                                                <asp:TextBox ID="txtEnd" CssClass="selectChair" runat="server"></asp:TextBox>
                                                <br />
                                                عنوان
                                               <asp:TextBox ID="TextBoxCaption" CssClass="selectChair" runat="server"></asp:TextBox>
                                            </div>




                                            <div>

                                                <asp:RadioButtonList ID="chAllowToRow" runat="server">
                                                    <asp:ListItem Selected="True" Value="0">اعمال افزایشی روی سطر</asp:ListItem>
                                                    <asp:ListItem Value="1">اعمال کاهشی روی سطر</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                            <%#Eval("Col").ToString() %>
                                            <div class="col-xs-12">
                                                <asp:LinkButton ID="btnChangeCaption" runat="server" CssClass="btn btn-info" OnClick="btnChangeCaption_Click">اعمال </asp:LinkButton>
                                                &nbsp;<asp:LinkButton ID="btnCancelCaption" runat="server" CssClass="btn btn-danger" OnClick="btnCancelCaption_Click">انصراف</asp:LinkButton>
                                            </div>
                                        </div>

                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
                <div class="col-xs-12">
                    <div class="col-xs-6">
                        <div class="table-wrapper2">
                            <div class="table-scroll3">
                                <div class="col-xs-12 head-decoration">
                                    <h4 class="title-ttt">تغییر عنوان ردیف ها</h4>
                                    <div class="col-xs-12" style="padding: 10px">

                                        <div class="col-xs-5" style="text-align: right;">
                                            <div>
                                                <asp:CheckBox ID="ChSelectAllForChangeRowCaption" onclick="javascript:SelectAllCheckboxesForChangeCaption(this);" runat="server" />
                                                <span>همه ردیف ها</span>
                                            </div>
                                            <div>
                                                <asp:CheckBoxList ID="CheckBoxListChangeRowCaption" runat="server">
                                                </asp:CheckBoxList>
                                            </div>
                                        </div>
                                        <div class="col-xs-7">

                                            <div>
                                                عنوان
                                                <asp:TextBox ID="txtNewRadif" CssClass="selectChair" runat="server"></asp:TextBox>
                                            </div>

                                            <div class="col-xs-12">
                                                <asp:LinkButton ID="LinkButton1" runat="server" CssClass="btn btn-info" OnClick="LinkButton1_Click">اعمال </asp:LinkButton>
                                                &nbsp;
                                            </div>
                                        </div>

                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>

                    <%--   <div class="col-xs-6">
                        <div class="table-wrapper2">
                            <div class="table-scroll3">
                                <div class="col-xs-12 head-decoration">
                                    <h4 class="title-ttt">تغییر چیدمان بلاک داخلی</h4>
                                    <div class="col-xs-12" style="padding: 10px">
                                        <div class="col-xs-4" style="text-align: right; padding: 0;">
                                            <div>
                                                <asp:CheckBox ID="CbRowBlockAll" onclick="javascript:SelectAllCheckboxesBlock(this);" runat="server" />
                                                <span>همه ردیف ها</span>
                                            </div>
                                            <div>
                                                <asp:CheckBoxList ID="CbRowBlock" runat="server">
                                                </asp:CheckBoxList>
                                            </div>
                                        </div>
                                        <div class="col-xs-8">

                                            <div>
                                                ستون از 
                                                <asp:TextBox ID="txtBlockFrom" CssClass="selectChair" runat="server"></asp:TextBox>

                                                تا
                                                <asp:TextBox ID="txtBlockTo" CssClass="selectChair" runat="server"></asp:TextBox>
                                                <br />
                                                عنوان
                                             
                                                <asp:TextBox ID="txtBlockName" CssClass="selectChair" runat="server"></asp:TextBox>
                                               <br />
                                            
                                            </div>
                                            <div>

                                            </div>
                                            <%#Eval("Col").ToString() %>
                                            <div class="col-xs-12">
                                                
                                    
                                                <asp:LinkButton ID="btnChangeBlock" runat="server" CssClass="btn btn-info" OnClick="btnChangeBlock_Click">اعمال </asp:LinkButton>
                                                &nbsp;<asp:LinkButton ID="LinkButton3" runat="server" CssClass="btn btn-danger" OnClick="btnCancelBlock_Click">انصراف</asp:LinkButton>
                                            </div>
                                        </div>
                                                    عنوان های بلاک تعیین شده در کنار نام صندلی فقط جهت نمایش مدیریت می باشد
                                                ودر سمت خرید با قرار گرفتن موس روی صندلی عنوان بلاک مشخص می شود
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>--%>
                </div>

                <div class="col-xs-12" style="text-align: center">
                    <asp:LinkButton ID="btnok" runat="server" CssClass="btn btn-success" OnClick="btnok_Click" Style="margin: 20px auto;">ثبت نهایی چیدمان بلوک</asp:LinkButton>
                </div>
            </div>
            <br />
            <div id="divChangeOrderstep" runat="server" visible="false" class="col-xs-8">

                <div class="col-xs-12 head-decoration">
                    <h4 class="title-ttt">افزودن ردیف به انتهای بلاک</h4>
                    <div class="col-xs-12" style="padding: 10px">

                        <div style="text-align: right;">
                            <span>تعداد ردیف :</span>
                            <asp:TextBox ID="tbRow" CssClass="selectChair" runat="server"></asp:TextBox>
                            <br />
                            <span>تعداد صندلی در ردیف :</span>
                            <asp:TextBox ID="txtColumna" CssClass="selectChair" runat="server"></asp:TextBox>
                            <br />
                            <span>شروع شماره گذاری ردیف :</span>
                            <asp:TextBox ID="tbRowCaption" runat="server" onkeypress="return AllowAlphabet(event);"
                                Text="1"></asp:TextBox>
                            <br />
                            <asp:Label ID="Label39" runat="server" Font-Bold="True" Font-Size="Smaller" ForeColor="#CC0000"
                                Text="عدد یا حروف انگلیسی"></asp:Label>
                            &nbsp&nbsp<asp:CheckBox ID="chRow" runat="server" Text="چیدمان صعودی" Checked="True" />
                            <br />
                            <span>شروع شماره گذاری ستون :</span>
                            <asp:TextBox ID="tbcolumna" runat="server" onkeypress="return AllowAlphabet(event);" Text="1"></asp:TextBox>
                            <br />
                            <asp:Label ID="Label1" runat="server" Font-Bold="True" Font-Size="Smaller" ForeColor="#CC0000"
                                Text="عدد یا حروف انگلیسی"></asp:Label>
                            &nbsp;&nbsp;
                        <asp:CheckBox ID="ChCol" runat="server" Text="چیدمان صعودی" Checked="True" />
                            <br />
                            <asp:LinkButton ID="btnAddRow" runat="server" CssClass="btn btn-info" OnClick="btnAddRow_Click">اعمال </asp:LinkButton>
                            <asp:LinkButton ID="btnCancelChange" runat="server" CssClass="btn btn-danger" OnClick="btnCancelChange_Click">انصراف </asp:LinkButton>
                        </div>


                    </div>
                </div>

                <div class="col-xs-12" style="text-align: center">
                    <asp:LinkButton ID="btnChangeOrderWithAdd" runat="server" CssClass="btn btn-success" OnClick="btnChangeOrderWithAdd_Click" Style="margin: 20px auto;">ثبت نهایی چیدمان بلوک</asp:LinkButton>
                </div>
            </div>
        </div>
    </form>
    <script type="text/javascript">

        function SelectAllCheckboxes(chk) {


            $('#<%=CheckBoxListRowCaption.ClientID %>').find("input:checkbox[Id*=CheckBoxListRowCaption]").each(function () {

                if (this != chk) {
                    this.checked = chk.checked;
                }
            });
        }
        function SelectAllCheckboxesCaption(chk) {

            $('#<%=CheckBoxListCaption.ClientID %>').find("input:checkbox[Id*=CheckBoxListCaption]").each(function () {

                if (this != chk) {
                    this.checked = chk.checked;
                }
            });

        }
       <%-- function SelectAllCheckboxesBlock(chk) {

            $('#<%=CbRowBlock.ClientID %>').find("input:checkbox[Id*=CbRowBlock]").each(function () {

                        if (this != chk) {
                            this.checked = chk.checked;
                        }
                    });

                }--%>

        function SelectAllCheckboxesForChangeCaption(chk) {

            $('#<%=CheckBoxListChangeRowCaption.ClientID %>').find("input:checkbox[Id*=CheckBoxListChangeRowCaption]").each(function () {

                if (this != chk) {
                    this.checked = chk.checked;
                }
            });
        }
    </script>
</body>
</html>
