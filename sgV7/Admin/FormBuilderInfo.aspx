<%@ Page Title="" Language="C#" AutoEventWireup="true" CodeFile="FormBuilderInfo.aspx.cs" Inherits="Admin_FormBuilderInfo" %>
<%@ Register Src="~/Admin/Pager.ascx" TagPrefix="custom" TagName="Pager" %>
<%@ Register Src="~/Module/FBRender.ascx" TagPrefix="uc2" TagName="FBRender" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <title>لیست اطلاعات ثبت شده </title>
      
   <script src='<%# ResolveUrl("~/Themes/Public/scripts-main/jquery-1.11.1.js")%>' type="text/javascript"></script>
    
    


    <link href="../Themes/Admintheme/Module/admintheme.css" rel="stylesheet" type="text/css" />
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
        function OpenOrder(Id, Type) {

            $("#Add").empty();
            $("#Add").append('<iframe id="I1"   onload = "setIframeHeight( this.id )"  style="border: 1px dotted #000000; background-color: White;width:750px;min-height:300px; name="I1" src=FormBuilderInfoDetail.aspx?Id=' + Id + '&Type=' + Type + '&IdParent=' + getUrlVars()["Form"] + ' ></iframe>');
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


        function OpenPrice(Id, InfoId, Type) {
            $("#Add").empty();
            $("#Add").append('<iframe id="I1"   onload = "setIframeHeight( this.id )"  style="border: 1px dotted #000000; background-color: White;width:100%;min-height:300px; name="I1" src=FormBuilderPrice.aspx?FormBuilderInfoId=' + InfoId + '&Id=' + Id + '&Type=' + Type + '></iframe>');
            $("#Add").dialog('open');
        }

        function OpenQuestion(Id, FBId) {
            $("#Add").empty();
            $("#Add").append('<iframe id="I1"   onload = "setIframeHeight( this.id )"  style="border: 1px dotted #000000; background-color: White;width:100%;min-height:300px; name="I1" src=FormBuilderQuestion.aspx?Id=' +Id + '&FBId=' + FBId  + '></iframe>');
            $("#Add").dialog('open');
        }

        //function Questionfunc() {
        //    alert("start")
            
        //    var dlg = $('#QuestionDiv').dialog({
        //        modal: true,
        //        height: 300,
        //        width: 600,
        //        resizable: false,
        //        show: 'fold',
        //        hide: 'fold',
        //    });
        //    dlg.parent().appendTo(jQuery("form:first"));
        //    $("#QuestionDiv").dialog('open');
        //}
        //function CloseQuestionfunc() {
        //    $("#QuestionDiv").dialog('close');


        //}


    </script>
    <style>
        .dvFields {
            text-align: right;
            padding:0  15px;
            color: #fff;
        }
        .dvFields > div{
            padding: 10px 0;

        }
    </style>
    <%--    <style>
        table.Search, .Search tbody {
            width: 100%;
            float: right;
        }

            .Search tbody tr {
                width: 100%;
                float: right;
            }

                .Search tbody tr td .dvFields > div {
                    border-bottom: 0px !important;
                }
    </style>--%>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
   
    <div id="Add" style="overflow: none; display: none">
    </div>
    <asp:HiddenField ID="hfFormId" runat="server" Visible="false" />
    <asp:Panel ID="Panel3" GroupingText="لیست اطلاعات ثبت شده" Style="direction: rtl; font-family: Tahoma; float: right; width: 100%;"
        runat="server">
        <asp:Panel ID="pnlSearch" GroupingText="جست و جو" Style="direction: rtl; display: none"
            runat="server" CssClass="innerserchdiv">
            <table class="Search">
                <tr>
                    <td colspan="2"></td>
                </tr>
                <tr>
                    <td colspan="1" class="txt-formbuild">کد رهگیری
                    </td>
                    <td>
                        <asp:TextBox ID="txtTrackingCod" runat="server"></asp:TextBox>
                    </td>

                </tr>
                <tr>
                    <td colspan="2">
                        <div runat="server" id="dvFormInfo" class="row main">
                            <asp:UpdatePanel ID="updatePanelList" runat="server" UpdateMode="Conditional">
                                <ContentTemplate>
                                    <asp:UpdateProgress ID="updateProgress1" runat="server">
                                        <ProgressTemplate>
                                            <div class="divWaiting2" id="divWaiting">
                                                <div class="loadmtn">
                                                    <asp:Image ID="imgWait" Width="65px" Height="65px" runat="server" ImageAlign="Middle" ImageUrl="~/Themes/Admintheme/Image/ajax-loader.gif" />
                                                </div>
                                            </div>
                                        </ProgressTemplate>
                                    </asp:UpdateProgress>
                                    <asp:HiddenField ID="HiddenField1" runat="server" Visible="false" />
                                    <asp:HiddenField ID="hfLabelPlace" runat="server" Visible="false" />
                                    <asp:HiddenField ID="hfDescPlace" runat="server" Visible="false" />
                                    <asp:HiddenField ID="hfHavCaptcha" runat="server" Visible="false" />
                                    <div runat="server" id="dvForm" class="col-md-12 col-sm-12 col-xs-12 noPad">
                                        <h3>
                                            <asp:Label runat="server" ID="LblFormTitle" CssClass="FormTitle"></asp:Label>
                                        </h3>
                                        <p runat="server" id="lblFormDesc" class="FormDesc"></p>
                                        <div runat="server" id="Div1" class="dvFields col-md-12 col-sm-12 col-xs-12 noPad">
                                        </div>
                                        <div class="formbtn col-md-12 col-sm-12 col-xs-12 noPad">
                                        </div>
                                    </div>
                                </ContentTemplate>
                                <Triggers>
                                </Triggers>
                            </asp:UpdatePanel>
                            <div class="formbtn col-md-12 col-sm-12 col-xs-12 noPad">
                                <asp:Label runat="server" ID="lblmsg" CssClass="FrmMsg" ForeColor="red"></asp:Label>
                            </div>
                        </div>
                    </td>
                </tr>
                <tr>


                    <asp:PlaceHolder ID="PlcPrice" runat="server" Visible="false">
                        <td><span class="txt-formbuild1">وضعیت پرداخت</span></td>
                        <td>
                            <asp:DropDownList ID="drpStatus" runat="server"></asp:DropDownList></td>
                    </asp:PlaceHolder>

                </tr>
                <tr>

                    <td class="txt-formbuild">کاربر
                    </td>
                    <td>

                        <asp:DropDownList ID="drpuser" runat="server"></asp:DropDownList>

                    </td>
                </tr>
                <tr>
                    <td class="txt-formbuild">مراحل انجام کار

                    </td>
                    <td>
                        <asp:DropDownList ID="drpTypeSend" runat="server"></asp:DropDownList>


                    </td>

                </tr>

                <tr class="full-width">
                    <td style="margin: 0 auto; display: block;"></td>
                </tr>
            </table>
            <div runat="server" id="dvFields" class="dvFields col-md-12 col-sm-12 col-xs-12 noPad">
            </div>
            <asp:Button ID="btnSubmit" CssClass="Submit" runat="server" ValidationGroup="confirmFB" Text="جست و جو" OnClick="btnSubmit_Click" />

        </asp:Panel>

        <asp:Panel ID="Panel1" GroupingText="" Style="direction: rtl; width: 30%; float: left;" runat="server">
            <div class="DivFieldSection">
                <%-- <asp:ImageButton ID="btnAdd" OnClientClick="OpenOrder('0');" ImageUrl="~/Themes/Admintheme/Image/add.png" ToolTip="جدید" AlternateText="جدید" data-toggle="tooltip" data-original-title="Default tooltip"
                    runat="server" />--%>
                <%-- <asp:ImageButton ID="btnAdd" OnClientClick="OpenAdd('','OrderFormAdd.aspx');" ImageUrl="~/Themes/Admin/Image/add.png"  runat="server" />--%>
                <input id="btnSearch" type="button" onclick="ShowPanelSearch();" class="Add" value=" " title="جستجو" data-toggle="tooltip" data-original-title="Default tooltip" />
                <asp:ImageButton ID="btnRefresh" CausesValidation="false" OnClick="btnRefresh_Click"
                    ImageUrl="~/Themes/Admintheme/Image/Refresh.png" runat="server" ToolTip="به روز رسانی" AlternateText="به روز رسانی" data-toggle="tooltip" data-original-title="Default tooltip" />
                <asp:ImageButton ID="btnback" Style="float: left" ImageUrl="~/Themes/Admintheme/Image/back.png" runat="server" />
            </div>
        </asp:Panel>
        <asp:Panel ID="Panel2" GroupingText=" " Style="direction: rtl" runat="server">
            <asp:UpdatePanel ID="UpdatePanel" runat="server" UpdateMode="Conditional">
                <Triggers>
                    <asp:AsyncPostBackTrigger ControlID="btnRefresh" EventName="Click" />
                    <%--<asp:AsyncPostBackTrigger ControlID="btnAdd" EventName="Click" />--%>
                    <asp:AsyncPostBackTrigger ControlID="btnSubmit" EventName="Click" />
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
                    <div>
                        <asp:GridView ID="grdListInfo" runat="server" PagerStyle-CssClass="FooterGrid" AllowPaging="true" CssClass="table-data"
                            PagerSettings-Visible="false" Width="100%" HeaderStyle-CssClass="HeadGrid" AutoGenerateColumns="false" OnRowCommand="grdFormBuilderInfo_RowCommand"
                            DataKeyNames="Id" OnPageIndexChanging="grdFormBuilderInfo_PageIndexChanging">
                            <Columns>
                                 
                            <asp:BoundField DataField="UserName" HeaderText="کاربر" />
                            <asp:BoundField DataField="CreateDate" HeaderText="تاریخ ایجاد" />
                             <asp:BoundField DataField="TrackingCod" HeaderText="کد پیگیری" />
                                   <%--<asp:BoundField DataField="Title" HeaderText="وضعیت" />--%>
                                 <asp:TemplateField HeaderText="وضعیت">
                                <ItemTemplate>
                                    <asp:Label ID="lblstatus" runat="server" style='<%# (Eval("IsDefaultStatus").ToString() == "True") ?"color:#da3f3f" :"color:#000" + ";"  %>'  Text=<%#Eval("Title").ToString() %>></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                                <asp:TemplateField>
                                    <ItemTemplate>
                                        <asp:ImageButton ID="ImageButton2" CommandName="FormPrice" runat="server" ImageUrl="~/Themes/Admintheme/Image/pic.png"
                                            Width="15px" Height="15px" ToolTip="قیمت فرم" Visible='<%# (Request.QueryString["Type"].ToString()=="3")  ?true:false%>' AlternateText="قیمت فرم" CommandArgument='<%# Eval("Id")%>' data-toggle="tooltip" data-original-title="Default tooltip" />
                                        <asp:ImageButton ID="btnEdit" CommandName="EditRow" runat="server" ImageUrl="~/Themes/Admintheme/Image/Grid/edit.png"
                                            Width="15px" Height="15px" ToolTip="ویرایش" AlternateText="ویرایش" CommandArgument='<%# Eval("Id")%>' data-toggle="tooltip" data-original-title="Default tooltip" />
                                        <asp:ImageButton ID="imgBtnDelete" OnClientClick="javascript:return selectedRowInGridView(this)"
                                            CommandName="DeleteRow" ImageUrl="~/Themes/Admintheme/Image/Grid/delete.png"
                                            CommandArgument='<%# Eval("Id")%>' Width="15px" runat="server" ToolTip="حذف" AlternateText="حذف" data-toggle="tooltip" data-original-title="Default tooltip" />
                                          <asp:ImageButton ID="imgQuestioninfo"   Visible='<%#Eval("IsQuestionForm").ToString()=="1" ?true:false%>'
                                            CommandName="QuestionInfo" ImageUrl="~/Themes/Admintheme/Image/Grid/answers.png"
                                            CommandArgument='<%# Eval("Id")%>' Width="15px" runat="server" ToolTip="پرسش و پاسخ" AlternateText="پرسش و پاسخ" data-toggle="tooltip" data-original-title="Default tooltip" />
                                         
                                        <asp:ImageButton ID="ImageButton1" PostBackUrl='<%# "~/Admin/FileUpload.aspx?Product="+Eval("Id")+"&Name="+Request.QueryString["T"].ToString()+"&Type=3&Query="+Request.QueryString.ToString().Replace("&",";").ToString() %>' runat="server" ImageUrl="~/Themes/Admintheme/Image/Grid/file.png"
                                            Width="15px" Height="15px" ToolTip="فایل ضمینه" />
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
                    </div>
                    <div class="footer-data">
                        <asp:PlaceHolder ID="Pg" runat="server">
                            <custom:Pager ID="custPager" runat="server" OnPageChanged="custPager_PageChanged" />
                        </asp:PlaceHolder>
                    </div>

                    <div id="QuestionDiv" style="display: none">

                        <table style="background-color: white">
                            <tr>
                                <td>فرم پرسش و پاسخ 
                                </td>
                           
                            </tr>

                            <tr>
                                <td>
                                    <asp:PlaceHolder ID="plcinfo" runat="server"></asp:PlaceHolder>
                                </td>
                            </tr>

                        </table>
                        <asp:Button ID="BtnEditCategory" CssClass="Submit" runat="server" Text="ثبت" />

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
                modal: true

                //,close: function (event, ui) { RefreshPage(); }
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
