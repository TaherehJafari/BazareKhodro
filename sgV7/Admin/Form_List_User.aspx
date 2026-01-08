<%@ Page Title="" Language="C#" EnableEventValidation="false"
    AutoEventWireup="true" CodeFile="Form_List_User.aspx.cs" Inherits="Form_List_User" %>

<%@ Register Assembly="DevExpress.Web.ASPxTreeList.v15.2, Version=15.2.4.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web.ASPxTreeList" TagPrefix="dx" %>
<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.4.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dx" %>
<%@ Register Assembly="DevExpress.Web.ASPxTreeList.v15.2" Namespace="DevExpress.Web.ASPxTreeList" TagPrefix="dx" %>

<%@ Register Src="~/Admin/Pager.ascx" TagPrefix="custom" TagName="Pager" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <title>نحوه ارسال </title>
    <script src="../Themes/Admintheme/Js/Grid.js" type="text/javascript"></script>
    <link href="../Themes/Admintheme/Module/forminfo.css" rel="stylesheet" type="text/css" />
    <script type="text/javascript">
        function ShowPanelSearch() {
            if (document.getElementById("<%=pnlSearch.ClientID%>").style.display == "none")
                  document.getElementById("<%=pnlSearch.ClientID%>").style.display = "Inline";
              else
                  document.getElementById("<%=pnlSearch.ClientID%>").style.display = "none";
        }
        function getUrlVars() {
            var vars = [], hash;
            var hashes = window.location.href.slice(window.location.href.indexOf('?') + 1).split('&');
            for (var i = 0; i < hashes.length; i++) {
                hash = hashes[i].split('=');
                vars.push(hash[0]);
                vars[hash[0]] = hash[1];
            }
            return vars;
        }
        function OpenOrder(Id, Type, IdForm) {

            $("#Add").empty();
            $("#Add").append('<iframe id="I1"   onload = "setIframeHeight( this.id )"  style="border: 1px dotted #000000; background-color: White;width:750px;min-height:300px; name="I1" src=FormBuilderInfoDetail.aspx?Id=' + Id + '&Type=' + Type + '&IdParent=' + IdForm + ' ></iframe>');
            $("#Add").dialog('open');
        }
       
        function RefreshPage() {
            var button = document.getElementById("<%= btnRefresh.ClientID %>");

            __doPostBack(button.name, "OnClick");

            $("#Add").dialog('close');
        }

        function SelectAllCheckboxes(chk) {
            $('#<%=grdListInfo.ClientID %>').find("input:checkbox[Id*=chbDelete]").each(function () {

                if (this != chk) {
                    this.checked = chk.checked;
                }
            });
        }

        function DeleteAll(chk) {
            var isSelected = 0;
            $('#<%=grdListInfo.ClientID %>').find("input:checkbox[Id*=chbDelete]").each(function () {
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
        function OpenQuestion(Id, FBId) {
            $("#Add").empty();
            $("#Add").append('<iframe id="I1"   onload = "setIframeHeight( this.id )"  style="border: 1px dotted #000000; background-color: White;width:850px;min-height:300px; name="I1" src=FormBuilderQuestion.aspx?Id=' + Id + '&FBId=' + FBId + '></iframe>');
            $("#Add").dialog('open');
        }

        function OpenPrice(Id, InfoId, Type) {
            $("#Add").empty();
            $("#Add").append('<iframe id="I1"   onload = "setIframeHeight( this.id )"  style="border: 1px dotted #000000; background-color: White;width:850px;min-height:300px; name="I1" src=FormBuilderPrice.aspx?FormBuilderInfoId=' + InfoId + '&Id=' + Id + '&Type=' + Type + '></iframe>');
            $("#Add").dialog('open');
        }



    </script>
    <style>
        .Search td
        {
            color:black !important;
        }
        .txt-formbuild1 {
          color: white;
        }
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
            width: auto;
            min-width: 30px;
        }

        .dxeButtonEditButton, .dxeSpinIncButton, .dxeSpinDecButton, .dxeSpinLargeIncButton, .dxeSpinLargeDecButton {
            border-radius: 4px;
            -o-border-radius: 4px;
            -ms-border-radius: 4px;
            -webkit-border-radius: 4px;
            -moz-border-radius: 4px;
        }

        .dxtl.dxtl__B6 {
            width: 120px;
            text-align: center !important;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div id="Add" style="overflow: none; display: none">
    </div>
    <asp:Panel ID="Panel3" GroupingText="لیست اطلاعات ثبت شده فرم ها " Style="direction: rtl; font-family: Tahoma"
        runat="server">
        <asp:UpdatePanel ID="UpdatePanel" runat="server" UpdateMode="Conditional">
                <Triggers>
                    <asp:AsyncPostBackTrigger ControlID="btnRefresh" EventName="Click" />
                    <asp:AsyncPostBackTrigger ControlID="btnAdd" EventName="Click" />
                    <asp:AsyncPostBackTrigger ControlID="btnSubmit" EventName="Click" />
                </Triggers>
                <ContentTemplate>
        <asp:Panel ID="pnlSearch" GroupingText="جست و جو" Style="direction: rtl; display: none"
            runat="server">
            <table class="Search">

                <tr>
                    <td class="txt-formbuild"><span class="txt-formbuild1">فرم
                    </span>
                        <asp:DropDownList ID="drpForm" runat="server"></asp:DropDownList>
                    </td>
                </tr>

                <tr>

                    <td class="txt-formbuild">
                        <span class="txt-formbuild1">وضعیت پرداخت</span>
                        <asp:DropDownList ID="drpStatus" runat="server"></asp:DropDownList>

                    </td>
                </tr>
                <tr>

                    <td class="txt-formbuild">
                        <span class="txt-formbuild1">کاربر
                        </span>
                            <dx:ASPxComboBox ID="drpMobile" style="width: 182px;  display: inline-block; margin-top: 6px;" RightToLeft="True" IncrementalFilteringMode="Contains" CssClass="combodevex" 
                            runat="server" ValueType="System.String"></dx:ASPxComboBox>
                        <%--<asp:DropDownList ID="drpuser" runat="server"></asp:DropDownList>--%>

                    </td>
                </tr>
                 <tr style="display:none">

                    <td class="txt-formbuild">
                        <span class="txt-formbuild1">کاربر
                        </span>
                            <dx:ASPxComboBox ID="drpuser" style="width: 182px;  display: inline-block; margin-top: 6px;" RightToLeft="True" IncrementalFilteringMode="Contains" CssClass="combodevex" 
                            runat="server" ValueType="System.String"></dx:ASPxComboBox>
                        <%--<asp:DropDownList ID="drpuser" runat="server"></asp:DropDownList>--%>

                    </td>
                </tr>
                <tr>
                    <td class="txt-formbuild">
                        <span class="txt-formbuild1">مراحل انجام کار

                        </span>
                        <asp:DropDownList ID="drpTypeSend" runat="server"></asp:DropDownList>


                    </td>

                </tr>
                <tr>
                    <td colspan="4">
                        <asp:Button ID="btnSubmit" CssClass="Submit" runat="server" Text="جست و جو" OnClick="btnSubmit_Click" />
                    </td>
                </tr>
            </table>
        </asp:Panel>
        &nbsp;<asp:Panel ID="Panel1" GroupingText="" Style="direction: rtl" runat="server">
            <div class="DivFieldSection">
                <asp:ImageButton ID="btnAdd" OnClientClick="OpenAdd('','Form_TypeSendAdd.aspx');" ImageUrl="~/Themes/Admintheme/Image/add.png" runat="server" />

                <input id="btnSearch" type="button" onclick="ShowPanelSearch();" class="Add" value=" " />
                <asp:ImageButton ID="btnRefresh" CausesValidation="false" OnClick="btnRefresh_Click"
                    ImageUrl="~/Themes/Admintheme/Image/Refresh.png" runat="server" />
            </div>
        </asp:Panel>
        <asp:Panel ID="Panel2" GroupingText=" " Style="direction: rtl" runat="server" CssClass="table-data">
            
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

                    <asp:GridView ID="grdListInfo" runat="server" PagerStyle-CssClass="FooterGrid" AllowPaging="true" CssClass="table-data" PageSize="500"
                        PagerSettings-Visible="false" Width="100%" HeaderStyle-CssClass="HeadGrid" AutoGenerateColumns="false" OnRowCommand="grdFormBuilderInfo_RowCommand"
                        DataKeyNames="Id,FormType,FormId" OnPageIndexChanging="grdFormBuilderInfo_PageIndexChanging">
                        <Columns>
                            <asp:BoundField DataField="Title" HeaderText="نام فرم" />
                            <asp:BoundField DataField="date" HeaderText="تاریخ" />
                            <asp:BoundField DataField="username" HeaderText="کاربر" />
                            <asp:BoundField DataField="description" HeaderText="مشخصات" />
                            <asp:TemplateField HeaderText="وضعیت">
                                <ItemTemplate>
                                    <asp:Label ID="lblstatus" runat="server" style='<%# (Eval("IsDefaultStatus").ToString() == "True") ?"color:#da3f3f" :"color:#000" + ";"  %>'  Text=<%#Eval("TypeSend").ToString() %>></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField>
                                <ItemTemplate>
                                    <asp:ImageButton ID="ImageButton2" CommandName="FormPrice" runat="server" ImageUrl="~/Themes/Admintheme/Image/pic.png"
                                        Width="15px" Height="15px" ToolTip="قیمت فرم" Visible='<%# ((Eval("FormType").ToString()=="3")  ?true:false)%>' 
                                        AlternateText="قیمت فرم" CommandArgument='<%# Eval("Id")%>' data-toggle="tooltip" data-original-title="Default tooltip" />
                                    <asp:ImageButton ID="btnEdit" CommandName="EditRow" runat="server" ImageUrl="~/Themes/Admintheme/Image/Grid/edit.png" Visible='<%#(bool)Check(2) %>'
                                        Width="15px" Height="15px" ToolTip="ویرایش" AlternateText="ویرایش" CommandArgument='<%# Eval("Id")%>' data-toggle="tooltip" data-original-title="Default tooltip" />
                                    <asp:ImageButton ID="imgBtnDelete" OnClientClick="javascript:return selectedRowInGridView(this)"
                                        CommandName="DeleteRow" ImageUrl="~/Themes/Admintheme/Image/Grid/delete.png" Visible='<%#(bool)Check(1) %>'
                                        CommandArgument='<%# Eval("Id")%>' Width="15px" runat="server" ToolTip="حذف" AlternateText="حذف" data-toggle="tooltip" data-original-title="Default tooltip" />
                                    <asp:ImageButton ID="imgQuestioninfo"   Visible='<%#bool.Parse(Eval("IsQuestionForm").ToString()) ?true:false%>'
                                            CommandName="QuestionInfo" ImageUrl="~/Themes/Admintheme/Image/Grid/answers.png"
                                            CommandArgument='<%# Eval("Id")%>' Width="15px" runat="server" ToolTip="پرسش و پاسخ" AlternateText="پرسش و پاسخ" 
                                        data-toggle="tooltip" data-original-title="Default tooltip" />
                                    <%--        <asp:ImageButton ID="ImageButton1" PostBackUrl='<%# "~/Admin/FileUpload.aspx?Product="+Eval("Id")+"&Name="+Eval("Title").ToString()+"&Type=3&Query="+Request.QueryString.ToString().Replace("&",";").ToString() %>' runat="server" ImageUrl="~/Themes/Admintheme/Image/Grid/file.png"
                                                    Width="15px" Height="15px" ToolTip="فایل ضمینه" />--%>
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
                            <custom:Pager ID="custPager"  NewPageSize="1" runat="server" OnPageChanged="custPager_PageChanged" />
                        </asp:PlaceHolder>
                    </div>
               
        </asp:Panel>
                     </ContentTemplate>
            </asp:UpdatePanel>
    </asp:Panel>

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

</asp:Content>
