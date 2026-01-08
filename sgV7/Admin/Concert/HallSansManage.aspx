<%@ Page Title="" Language="C#" AutoEventWireup="true" CodeFile="HallSansManage.aspx.cs" Inherits="Admin_Concert_HallSansManage" %>

<%@ Register Assembly="TimePicker" Namespace="MKB.TimePicker" TagPrefix="cc1" %>
<%@ Register Assembly="Heidarpour.WebControlUI" Namespace="Heidarpour.WebControlUI" TagPrefix="rhp" %>

<%@ Register Src="~/Admin/Pager.ascx" TagPrefix="custom" TagName="Pager" %>
<asp:content id="Content1" contentplaceholderid="head" runat="Server">
    <title></title>
    <script src="/Themes/Admin/Js/Grid.js"></script>


    <script type="text/javascript">



        function ShowPanelSearch() {
            if (document.getElementById("<%=pnlSearch.ClientID%>").style.display == "none")
                document.getElementById("<%=pnlSearch.ClientID%>").style.display = "Inline";
            else
                document.getElementById("<%=pnlSearch.ClientID%>").style.display = "none";

        }


        function ShowPopup() {
           
            $("#btnShowPopup").click();
        }



        function getParameterByName(name, url) {
            if (!url) {
                url = window.location.href;
            }
            name = name.replace(/[\[\]]/g, "\\$&");
            var regex = new RegExp("[?&]" + name + "(=([^&#]*)|&|#|$)"),
                results = regex.exec(url);
            if (!results) return null;
            if (!results[2]) return '';
            return decodeURIComponent(results[2].replace(/\+/g, " "));
        }

        function RefreshPage() {
            var button = document.getElementById("<%= btnRefresh.ClientID %>");

            __doPostBack(button.name, "OnClick");

            $("#Add").dialog('close');
        }

        function SelectAllCheckboxes(chk) {
            $('#<%=grdHallSans.ClientID %>').find("input:checkbox[Id*=chbDelete]").each(function () {

                if (this != chk) {
                    this.checked = chk.checked;
                }
            });
        }
        function SuccessSubmit() {
            
            window.top.window.RefreshPage();
        }
        function Successop(msg)
        {
            $('#myModal').modal('hide');
            $('body').removeClass('modal-open');
            $('.modal-backdrop').remove();
            alert(Msg);

        }

        function fail(Msg) {
            //success(Msg);
            alert(Msg);
        }
        function CheckSansTime(msg) {
            $('#myModal').modal('hide');
            $('body').removeClass('modal-open');
            $('.modal-backdrop').remove();
            alert(msg);
        }

        function DeleteAll(chk) {
            var isSelected = 0;
            $('#<%=grdHallSans.ClientID %>').find("input:checkbox[Id*=chbDelete]").each(function () {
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
    <style>
        .TimeSelecttor {
        box-sizing:inherit !important;
        height:24px;
        }
        

        .NoshowInList {
            padding-top: 0px;
            text-align: center;
            font-style: normal;
            font-weight: normal;
            color: White;
            text-decoration: none;
            padding-left: 0px;
            padding-right: 41px;
            padding-bottom: 4px;
            background-image: url('/Themes/Admin/Image/active.png');
            background-repeat: no-repeat;
            color: Black;
        }

        .showInList {
            padding-top: 0px;
            text-align: center;
            font-style: normal;
            font-weight: normal;
            color: White;
            text-decoration: none;
            padding-left: 0px;
            padding-right: 46px;
            padding-bottom: 0px;
            background-image: url('/Themes/Admin/Image/inactive.png');
            background-repeat: no-repeat;
            color: Black;
        }
        /*td ,th{

               vertical-align: inherit !important;
               text-align:center !important;
               padding:3px !important;
               
        }*/
    </style>

</asp:content>
<asp:content id="Content2" contentplaceholderid="ContentPlaceHolder1" runat="Server">
    <div id="Add" style="overflow: none; display: none">
    </div>
<asp:HiddenField id="hfStartDate" runat="server"></asp:HiddenField>
<asp:HiddenField id="hfEndDate" runat="server"></asp:HiddenField>

    <button type="button" style="display: none;" id="btnShowPopup" class="btn btn-primary btn-lg"
                data-toggle="modal" data-target="#myModal"></button>
        <button type="button" style="display: none;" id="btnClosePopup" class="btn btn-primary btn-lg"
                 data-dismiss ="#myModal">
               
            </button>    
    <asp:Panel ID="Panel3" GroupingText="" Style="direction: rtl; font-family: Tahoma"
        runat="server">
        <asp:Panel ID="Panel1" GroupingText="مدیریت جلسات سالن" Style="direction: rtl" runat="server">
            <asp:Panel ID="pnlSearch" GroupingText="جست و جو" Style="direction: rtl; display: none" CssClass="innerserchdiv"
                runat="server">
                <table class="Search">
                    <tr>
                        <td>عنوان
                        </td>
                        <td>
                            <asp:TextBox ID="txtTitle" Style="width: 200px" runat="server"></asp:TextBox>
                        </td>
                    </tr>
                    <tr>
                        <td colspan="4">
                            <asp:Button ID="btnSubmit" CssClass="Submit" runat="server" Text="جست و جو" OnClick="btnSubmit_Click" />
                        </td>
                    </tr>
                </table>
            </asp:Panel>
            &nbsp;
            <div class="DivFieldSection">
                
                   <%-- OpenAddBlockwithHallType--%>

                    <asp:ImageButton ID="btnAdd"   ImageUrl="~/Themes/Admintheme/Image/add.png" onclick="btnAdd_Click"
                    data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="جدید" ToolTip="جدید"
                    runat="server" />
                 <asp:ImageButton ID="btnEditHallSans"    ImageUrl="~/Themes/Admintheme/Image/RoundEdit.png" onclick="btnEditHallSans_Click"
                    data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="ویرایش اطلاعات  " ToolTip="ویرایش اطلاعات "
                    runat="server" />
              <%--  <input id="btnSearch" type="button" onclick="ShowPanelSearch();" class="Add" value=" "
                    data-toggle="tooltip" data-original-title="Default tooltip" title="جستجو" />--%>
                <asp:ImageButton ID="btnRefresh" CausesValidation="false" OnClick="btnRefresh_Click"
                    ImageUrl="~/Themes/Admintheme/Image/Refresh.png" runat="server"
                    data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="به روز رسانی" ToolTip="به روز رسانی" />
                  <asp:ImageButton ID="btnBack" ImageUrl="~/Themes/Admintheme/Image/back.png"  PostBackUrl="~/Admin/Concert/HallSportInfoManage.aspx"
                    data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="بازگشت" ToolTip="بازگشت"
                    runat="server" />

            </div>
        </asp:Panel>
        <asp:Panel ID="Panel2" GroupingText=" " Style="direction: rtl" runat="server" CssClass="table-data">
            <asp:UpdatePanel ID="UpdatePanel" runat="server" UpdateMode="Conditional">
                <Triggers>
                    <asp:AsyncPostBackTrigger ControlID="btnRefresh" EventName="Click" />
                    <asp:AsyncPostBackTrigger ControlID="btnAdd" EventName="Click" />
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
                    <asp:GridView ID="grdHallSans" runat="server" PagerStyle-CssClass="FooterGrid" AllowPaging="True"   PageSize="25"
                        PagerSettings-Visible="false" Width="100%" HeaderStyle-CssClass="HeadGrid" AutoGenerateColumns="False"
                        DataKeyNames="HallSansId" OnPageIndexChanging="grdHallSans_PageIndexChanging" OnRowCommand="grdHallSans_RowCommand" OnRowDataBound="grdHallSans_RowDataBound" >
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
                                                    data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="حذف" ToolTip="حذف"
                                                    OnClientClick="javascript:return DeleteAll(this)" runat="server" Visible='<%#(bool)Check(1) %>' />
                                            </td>
                                        </tr>
                                    </table>
                                </HeaderTemplate>
                                <ItemTemplate>
                                    
                                    <asp:CheckBox ID="chbDelete" runat="server" />
                                </ItemTemplate>
                                <ItemStyle Width="6%" />
                            </asp:TemplateField>
                          
                            <asp:BoundField DataField="RowNumber" HeaderText="ردیف" SortExpression="RowNumber" />
                            

                             <asp:TemplateField HeaderText="زمان شروع ">  
                                <ItemTemplate>  
                                    <asp:Label ID="lblStartSansTime" runat="server" Text='<%#Eval("FromTime") %>'></asp:Label>  
                                </ItemTemplate>  
                               
                             </asp:TemplateField>   
                              <asp:TemplateField HeaderText="زمان پایان ">  
                                <ItemTemplate>  
                                    <asp:Label ID="lblEndSansTime"  runat="server" Text='<%#Eval("ToTime") %>'></asp:Label>  
                                </ItemTemplate>  
                              
                            </asp:TemplateField>   
                             <asp:BoundField DataField="SansCaption" HeaderText="عنوان " SortExpression="SansCaption" />
                         <asp:TemplateField HeaderText="نمایش عنوان ">  
                         <ItemTemplate>  
                            <asp:LinkButton ID="btnShowCaption" style="padding-top:0px !important;"   runat="server" CommandArgument='<%#Eval("HallSansId").ToString()+"~"+Eval("ShowCaption").ToString() %>'
                                        CommandName="ShowCaption" CssClass='<%#FindCssClass(Eval("ShowCaption")) %>'  ></asp:LinkButton> 
                         </ItemTemplate>  
                   
                          </asp:TemplateField> 
                               <asp:TemplateField ItemStyle-Width="20%">
                                <ItemTemplate>
                                   
                                  
                                   <asp:ImageButton ID="btnEdit" CommandName="EditRow" runat="server" ImageUrl="~/Themes/Admintheme/Image/Grid/edit.png"
                                        data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="ویرایش" ToolTip="ویرایش"
                                        Width="15px" Height="15px" CommandArgument='<%#Eval("HallSansId").ToString()+"~"+Eval("FromTime").ToString()+"-"+Eval("ToTime").ToString()+"~"+Eval("StartDate").ToString()+"-"+Eval("EndDate").ToString()+"~"+Eval("SansCaption").ToString()+"~"+Eval("ShowCaption").ToString()%>' Visible='<%#(bool)Check(2) %>'  />

                                    <asp:ImageButton ID="ImageButton1" OnClientClick="javascript:return selectedRowInGridView(this)"
                                        CommandName="DeleteRow" ImageUrl="~/Themes/Admintheme/Image/Grid/delete.png" Visible='<%#(bool)Check(1) %>'
                                        data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="حذف" ToolTip="حذف"
                                        CommandArgument='<%# Eval("HallSansId")%>' Width="15px" runat="server" />
                                   
                               <%--<asp:ImageButton id="btnEditSans" ImageUrl="~/Themes/Admintheme/Image/Grid/edit2.png" data-toggle="modal" data-target="#myModal" runat="server"></asp:ImageButton>--%>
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
                    </asp:GridView>

                    <div class="footer-data">
                        <asp:PlaceHolder ID="Pg" runat="server">
                            <custom:Pager ID="custPager" runat="server" NewPageSize="1" OnPageChanged="custPager_PageChanged" />
                        </asp:PlaceHolder>
                    </div>
              
                    <div id="myModal" class="modal fade" style="z-index: 999999;" role="dialog">
        <div class="modal-dialog">

            <!-- Modal content-->
            <div class="modal-content">
                <div class="modal-header">
                    <button type="button" class="close" data-dismiss="modal">&times;</button>
                    <h4 class="modal-title"><asp:Label id="lblModalTitle" runat="server" Text=""></asp:Label></h4>
                </div>
                <div  class="modal-body" style=" direction: rtl;text-align: right;box-sizing:inherit !important">
                    <div class="col-md-12 col-sm-12 col-xs-12" style="margin-bottom:12px;">
                          <div class="col-md-4 col-sm-4 col-xs-4 " style="display:inline-block"> ساعت شروع :</div>
                          <div class="col-md-8 col-sm-8 col-xs-8 "  style="direction:ltr;display:inline-block;text-align:right">
                             <cc1:TimeSelector ID="TimeSelectorStart"   runat="server" CssClass="TimeSelecttor" Hour="12" AllowSecondEditing="True" AmPm="AM" Minute="00"></cc1:TimeSelector>
                             <asp:RequiredFieldValidator ID="rvstart" runat="server" Display="Dynamic" ForeColor="Red" ErrorMessage="*" ControlToValidate="TimeSelectorStart" ValidationGroup="btnsubmit"></asp:RequiredFieldValidator>
                           </div>
                    </div>
                    <div class="col-md-12 col-sm-12 col-xs-12" style="margin-bottom:12px;">
                    <div class="col-md-4 col-sm-4 col-xs-4 " style="display:inline-block">  ساعت پایان :</div>
                    <div class="col-md-8 col-sm-8 col-xs-8 " style="direction:ltr;display:inline-block;text-align:right">
                    <cc1:TimeSelector ID="TimeSelectorEnd"  runat="server" CssClass="TimeSelecttor" Hour="12" AllowSecondEditing="True" AmPm="AM" Minute="00"></cc1:TimeSelector>
                    <asp:RequiredFieldValidator ID="rvend" runat="server" Display="Dynamic" ForeColor="Red" ErrorMessage="*" ControlToValidate="TimeSelectorEnd" ValidationGroup="btnsubmit"></asp:RequiredFieldValidator>
                    </div>
                    </div>
                     <div class="col-md-12 col-sm-12 col-xs-12" style="margin-bottom:12px;">
                    <div class="col-md-4 col-sm-4 col-xs-4 " style="display:inline-block">  عنوان  :</div>
                    <div class="col-md-8 col-sm-8 col-xs-8 " style="direction:rtl;display:inline-block;text-align:right">
                    <asp:TextBox id="txtCaption" runat="server"></asp:TextBox>
                   
                    </div>
                    </div>
                     <div class="col-md-12 col-sm-12 col-xs-12" style="margin-bottom:12px;">
                    <div class="col-md-4 col-sm-4 col-xs-4 " style="display:inline-block">   نمایش عنوان :</div>
                    <div class="col-md-8 col-sm-8 col-xs-8 " style="direction:rtl;display:inline-block;text-align:right">
                   <asp:CheckBox id="chShowCaption" runat="server"></asp:CheckBox>
                    </div>
                    </div>
                </div>
                <div class="modal-footer">

                    <asp:LinkButton ID="btnEditSans" CssClass="btn btn-primary" runat="server"  OnClick="btnEditSans_Click" >ذخیره تغییرات</asp:LinkButton>
                    <asp:Label ID="lblmessage" style="color:red;" runat="server" Text=""></asp:Label>

                </div>
            </div>

        </div>
    </div>

                </ContentTemplate>
            </asp:UpdatePanel>
           
        </asp:Panel>
        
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
</asp:content>

