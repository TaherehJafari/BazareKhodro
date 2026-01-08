<%@ Page Title="" Language="C#" EnableEventValidation="false"
    AutoEventWireup="true" CodeFile="SendEmail.aspx.cs" Inherits="Admin_SendAdd" %>
<%@ Register Src="~/Admin/Pager.ascx" TagPrefix="custom" TagName="Pager" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
<title>ارسال ایمیل</title>
    <script src="../Themes/Admintheme/Js/Grid.js" type="text/javascript"></script>

    <script src="../Themes/Public/Paging/js/jquery-1.2.3.min.js"></script>
   
    <script type="text/javascript">

       function calldetail(Id) {
           //$(document).ready(function () {
           $('#TB_window').hide();
           var jq = $("#" + Id);
           var position = jq.offset();
           var data = $("#grdSend");
           $("#TB_window").addClass("loadingDetail");
           $("#TB_window").css('background-color', 'Black');
           $("#LoadImage").show();
           $("#TB_window").css({ "top": position.top, "left": position.left, "position": "absolute" });
           var Id = jq.parent().find('input').val();
           $("#GridView1").empty();
           $('#TB_window').show(1000);
           $.ajax({
               type:"POST",
               contentType: "application/json; charset=utf-8",
               url: "SendEmail.aspx/BindDatatable",
               data: '{"Id":"' + parseInt(Id) + '"}',
               dataType: "json",
               success: function (data) {
                   $("#GridView1").append("<tr valign='middle' align='center' style='color:#ffffff;background-color:#297395;font-weight:bold;'><th scope='col'>نام</th></tr>");
                   for (var i = 0; i < data.d.length; i++) {
                       $("#GridView1").append("<tr valign='middle' align='center' style='color:#003399;background-color:White;border-color:Black;border-width:1px;border-style:solid;font-family:Tahoma;font-size:8pt;' ><td valign='middle' align='center' >" + data.d[i].User + "</td></tr>");
                   }
                   $("#TB_window").css('background-color', '#eceff0');
                   $("#LoadImage").hide();
                   $("#TB_window").removeClass("loadingDetail");

                   //                        99CCCC
               },
               error: function (result) {
                   alert("Error");
               }
           });
           // });
       }


       function hideDetail() {
           $(document).ready(function () {

               $('#TB_window').hide(2000);
           });

       }
        function OpenAddEmail(Id, Page) {
            window.location.href = "SendEmailAdd.aspx?Id=" + Id;
 

        }


        function RefreshPage() {
            var button = document.getElementById("<%= btnRefresh.ClientID %>");

            __doPostBack(button.name, "OnClick");

            $("#Add").dialog('close');
        }

        function SelectAllCheckboxes(chk) {
            $('#<%=grdSend.ClientID %>').find("input:checkbox[Id*=chbDelete]").each(function () {

                if (this != chk) {
                    this.checked = chk.checked;
               }
            });
        }

        function DeleteAll(chk) {
            var isSelected = 0;
            $('#<%=grdSend.ClientID %>').find("input:checkbox[Id*=chbDelete]").each(function () {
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
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <div id="TB_window" style=" width: 430px; display: none;">
<div id="TB_title">
<div id="TB_ajaxWindowTitle"></div>
<div id="TB_closeAjaxWindow"><a id="TB_closeWindowButton"href="javascript:void(0)" onclick="hideDetail()" class="close-a">close</a> </div></div>
<div style="width:400px;height:145px;margin:0 auto;" id="TB_ajaxContent">
<p>

    <img alt="" id="LoadImage"  style="display:none;padding-top:50px;padding-left:80px" src="images/loadingAnimation.gif" />

<table id="GridView1"   cellspacing="0" cellpadding="4" border="1" style="background-color:White;border-color:#3366CC;border-width:1px;border-style:None;width:100%;border-collapse:collapse;direction:rtl" id="Table1" rules="all">
	</table>
</p>
</div>
</div>



    <div id="Add" style="overflow: none; display: none">
    </div>
    <asp:Panel ID="Panel3" GroupingText="ارسال ایمیل" Style="direction: rtl; font-family: Tahoma"
        runat="server">
        &nbsp;<asp:Panel ID="Panel1" GroupingText="" Style="direction: rtl" runat="server">
            <div class="DivFieldSection">
                <asp:ImageButton ID="btnAdd" OnClientClick="OpenAddEmail('','SendEmailAdd.aspx');" ImageUrl="~/Themes/Admintheme/Image/add.png"
                    data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="جدید" ToolTip="جدید"
                    runat="server" />
                <asp:ImageButton ID="btnRefresh" CausesValidation="false" OnClick="btnRefresh_Click"
                    data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="به روز رسانی" ToolTip="به روز رسانی"
                    ImageUrl="~/Themes/Admintheme/Image/Refresh.png" runat="server" />
            </div>
        </asp:Panel>
        <asp:Panel ID="Panel2" GroupingText=" " Style="direction: rtl" runat="server"  CssClass="table-data">
            <asp:UpdatePanel ID="UpdatePanel" runat="server" UpdateMode="Conditional">
                <Triggers>
                    <asp:AsyncPostBackTrigger ControlID="btnRefresh" EventName="Click" />
                    <asp:AsyncPostBackTrigger ControlID="btnAdd" EventName="Click" />
                </Triggers>
                <ContentTemplate>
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
                    <asp:GridView ID="grdSend" runat="server" PagerStyle-CssClass="FooterGrid" AllowPaging="true"
                        PagerSettings-Visible="false" Width="100%" HeaderStyle-CssClass="HeadGrid" AutoGenerateColumns="False"
                        DataKeyNames="Id" OnPageIndexChanging="grdSend_PageIndexChanging" OnRowCommand="grdSend_RowCommand">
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
                                                     data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="حذف" ToolTip="حذف" Visible='<%#(bool)Check(1) %>'
                                                    OnClientClick="javascript:return DeleteAll(this)" runat="server" />
                                            </td>
                                        </tr>
                                    </table>
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <asp:CheckBox ID="chbDelete" runat="server" />
                                </ItemTemplate>
                            </asp:TemplateField>
                            
                            <asp:BoundField DataField="RowNumber" HeaderText="ردیف" SortExpression="RowNumber" />
                            <asp:BoundField DataField="Title" HeaderText="عنوان" />

                            <asp:BoundField DataField="UserName" HeaderText="ایمیل" />
                            <asp:BoundField DataField="CreatDate" HeaderText="تاریخ ارسال" />
                            <asp:BoundField DataField="CreatBy" HeaderText="کاربر" />

                            
                          <asp:TemplateField HeaderText="لیست کاربران">
                                <ItemTemplate>
                                   <%--   <asp:TextBox ID="hdID" Text='<%# Eval("Id")%>' runat="server"></asp:TextBox>--%>
                                <asp:HiddenField ID="hdID" runat="server" Value='<%# Eval("Id")%>'/> 
                                    <input id="btnDetail1" type="button" class="detail userss" runat="server"  onclick="calldetail(this.id);"  value="" 
                                        data-toggle="tooltip" data-original-title="Default tooltip" title="لیست کاربران"  Visible='<%#(bool)Check(49) %>'
                                        />
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField>
                                <ItemTemplate>
                                    <asp:ImageButton ID="btnEdit" CommandName="EditRow" runat="server" ImageUrl="~/Themes/Admintheme/Image/Grid/edit.png"
                                        data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="ویرایش" ToolTip="ویرایش" Visible='<%#(bool)Check(2) %>'
                                        Width="15px" Height="15px" CommandArgument='<%# Eval("Id")%>' />
                                    <asp:ImageButton ID="imgBtnDelete" OnClientClick="javascript:return selectedRowInGridView(this)"
                                        CommandName="DeleteRow" ImageUrl="~/Themes/Admintheme/Image/Grid/delete.png"
                                        data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="حذف" ToolTip="حذف" Visible='<%#(bool)Check(1) %>'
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
                    </asp:GridView>

                    <div class="footer-data">
                    <asp:PlaceHolder ID="Pg" runat="server">
                    <custom:Pager ID="custPager" runat="server" OnPageChanged="custPager_PageChanged" />
                    </asp:PlaceHolder>
                    </div>
                </ContentTemplate>
            </asp:UpdatePanel>
        </asp:Panel>
    </asp:Panel>
<script type="text/javascript">
$(document).ready(function () {
$("#Add").dialog({
autoOpen: false
, width: 800,
height:500,
modal: true
});
});
function pageLoad(sender, args) {
if (args.get_isPartialLoad()) {
$("#Add").dialog({
autoOpen: false,
width: 800,
    height:500,
modal: true
});
}
}
</script>
</asp:Content>