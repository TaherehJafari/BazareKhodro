<%@ Page Title="" Language="C#" EnableEventValidation="false" AutoEventWireup="true" CodeFile="HallManage.aspx.cs" Inherits="Admin_Concert_HallManage" %>

<%@ Register Assembly="DevExpress.Web.ASPxTreeList.v15.2, Version=15.2.4.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web.ASPxTreeList" TagPrefix="dx" %>
<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.4.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dx" %>
<%@ Register Assembly="DevExpress.Web.ASPxTreeList.v15.2" Namespace="DevExpress.Web.ASPxTreeList" TagPrefix="dx" %>


<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <title></title>
    <script src="../../Themes/Admin/Js/Grid.js"></script>

    <%--<script src="../Themes/Admintheme/Js/Grid.js" type="text/javascript"></script>--%>
    <script type="text/javascript">

        function SuccessSubmit(Msg) {
            alert(Msg);
        }


        function ShowPanelSearch() {
            if (document.getElementById("<%=pnlSearch.ClientID%>").style.display == "none")
                document.getElementById("<%=pnlSearch.ClientID%>").style.display = "Inline";
            else
                document.getElementById("<%=pnlSearch.ClientID%>").style.display = "none";

        }

        function OpenExcel(HallId, HallName) {

            $('#hfCenterId').val(HallId + "~" + HallName);
            $("#<%=btnExport.ClientID %>")[0].click();

        }

       <%-- $(document).ready(function () {




            $(".imgbtnHallExort").click(function () {
              $("#<%=btnExport.ClientID %>")[0].click();
              });
          });--%>


        function OpenHallAdd(Id = 0, Type = -1, PageIndex = 0) {
            //  alert('ddd');
            $("#Add").empty();

            $("#Add").append('<iframe id="I1"   onload = "setIframeHeight( this.id )"  style="border: 1px dotted #000000; background-color: White;width:750px;height:400px; name="I1" src=AddHall.aspx?Id=' + Id + '&Type=' + Type + '&PageIndex=' + PageIndex + '></iframe>');
            $("#Add").dialog('open');


        }
        function OpenSearchFilter(Id, Name) {


            $("#Add").empty();

            $("#Add").append('<iframe id="I1"   onload = "setIframeHeight( this.id )"  style="border: 1px dotted #000000; background-color: White;width:750px;height:400px; name="I1" src=SearchFilter.aspx?Id=' + Id + '&Name=' + Name + '&Type=1' + '></iframe>');
            $("#Add").dialog('open');


        }

        function selectedRowInTree() {

            if ($('#<%= hfId.ClientID %>').val() != "")
                return confirm('آیا برای حذف مطمئن هستید؟');
            else
                alert("رکورد مورد نظر را برای حذف انتخاب کنید");

        }
        //function getParameterByName(name, url) {
        //    if (!url) {
        //        url = window.location.href;
        //    }
        //    name = name.replace(/[\[\]]/g, "\\$&");
        //    var regex = new RegExp("[?&]" + name + "(=([^&#]*)|&|#|$)"),
        //        results = regex.exec(url);
        //    if (!results) return null;
        //    if (!results[2]) return '';
        //    return decodeURIComponent(results[2].replace(/\+/g, " "));
        //}


        function OnTreeViewNodeClick(s, e) {


            $('#<%=hfId.ClientID %>').val(s.focusedKey);
        }
        function RefreshPage() {
            var button = document.getElementById("<%= btnRefresh.ClientID %>");

            __doPostBack(button.name, "OnClick");

            $("#Add").dialog('close');
        }

        function OpenAddSpecialty(Id = 0) {


            $("#Add").empty();

            $("#Add").append('<iframe id="I1"   onload = "setIframeHeight( this.id )"  style="border: 1px dotted #000000; background-color: White;width:750px;height:400px; name="I1" src=AddHallSpecialty.aspx?Id=' + Id + '></iframe>');
            $("#Add").dialog('open');
        }


      <%--  function SelectAllCheckboxes(chk) {
            $('#<%=grdHall.ClientID %>').find("input:checkbox[Id*=chbDelete]").each(function () {

                if (this != chk) {
                    this.checked = chk.checked;
                }
            });
        }--%>



      <%--  function DeleteAll(chk) {
            var isSelected = 0;
            $('#<%=grdHall.ClientID %>').find("input:checkbox[Id*=chbDelete]").each(function () {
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
        }--%>
        function CheckForBlock(HallId, PageIndex, Name) {

            $.ajax({
                dataType: "json",
                type: "POST",
                url: "HallManage.aspx/CheckHasBlock",
                data: '{HallId: ' + HallId + ',PageIndex: ' + PageIndex + '}',
                contentType: "application/json; charset=utf-8",

                success: function (response) {
                    if (response.d)

                        window.location.href = 'HallMapManage.aspx?HallId=' + HallId + '&PageIndex=' + PageIndex + '&Name=' + Name;
                    else {

                        alert('برای تعریف نقشه سالن ابتدا از قسمت تعریف غرفه ،غرفه های سالن را تعریف کنید')
                        window.location.href = 'HallManage.aspx?PageIndex=' + PageIndex;
                        //location.reload(); 
                    }

                },
                error: function (err) {
                    alert('برای تعریف نقشه سالن ابتدا از قسمت تعریف غرفه ،غرفه های سالن را تعریف کنید')


                }
            });

        }
        function CheckForSetManager(HallId, Type, HallType, PageIndex, Name) {

            $.ajax({
                dataType: "json",
                type: "POST",
                url: "HallManage.aspx/CheckHasManager",
                data: '{HallId: ' + HallId + '}',
                contentType: "application/json; charset=utf-8",

                success: function (response) {
                    if (response.d) {

                        if (Type == 1)
                            window.location.href = "/Admin/Concert/HallSportInfoManage.aspx?HallId=" + HallId + "&PageIndex=" + PageIndex + "&HallType=" + HallType + "&Name=" + Name;
                        else if (Type == 2)
                            window.location.href = "/Admin/Concert/SellerManageForHall.aspx?HallId=" + HallId + "&HallType=" + HallType;
                        else if (Type == 3)
                            window.location.href = "/Admin/Concert/ChairTypeManage.aspx?HallId=" + HallId;
                        else if (Type == 4)
                            window.location.href = "/Admin/Concert/SellerManageForHallConsulting.aspx?HallId=" + HallId + "&HallType=" + HallType;
                        // return false;
                    }
                    else {

                        alert('برای اعمال هر گونه تنظیمات بر روی سالن ، ابتدا تهیه کننده سالن را مشخص کنید');
                        return false;
                    }

                },
                error: function (err) {
                    alert('خطایی رخ داده است .');


                    return;
                }
            });

        }


    </script>
    <style>
        .dxpLite_Aqua .dxp-summary {
            color: white !important;
            white-space: nowrap;
            padding: 3px 4px 2px;
        }

        .dxpLite_Aqua .dxp-num {
            color: white;
            text-decoration: underline;
            padding: 3px 5px 2px;
        }
    </style>

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div id="Add" style="overflow: none; display: none">
    </div>
    <asp:UpdatePanel ID="UpdatePanel" runat="server" UpdateMode="Conditional">
        <Triggers>
            <asp:AsyncPostBackTrigger ControlID="btnRefresh" EventName="Click" />
            <asp:AsyncPostBackTrigger ControlID="btnAdd" EventName="Click" />
            <asp:AsyncPostBackTrigger ControlID="btnSubmit" EventName="Click" />
            <%--<asp:AsyncPostBackTrigger ControlID="imgBtnDelete" EventName="Click" />--%>
            <asp:AsyncPostBackTrigger ControlID="btnSpecial" EventName="Click" />
            <asp:PostBackTrigger ControlID="imgbtAllInfoExort" />


        </Triggers>
        <ContentTemplate>
            <asp:Panel ID="Panel3" GroupingText="" Style="direction: rtl; font-family: Tahoma"
                runat="server">
                <asp:Panel ID="Panel1" GroupingText="مدیریت بازارها" Style="direction: rtl" runat="server">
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
                                <td>نوع 
                                </td>
                                <td>
                                    <asp:RadioButtonList ID="rblselectTypeHall" runat="server" RepeatDirection="Horizontal">
                                        <asp:ListItem Value="-1" Selected="True">همه</asp:ListItem>
                                        <asp:ListItem Value="0">کنسرت  و تئاتر</asp:ListItem>
                                        <asp:ListItem Value="1">ورزشی</asp:ListItem>
                                        <asp:ListItem Value="2">استخر</asp:ListItem>
                                        <asp:ListItem Value="3">سالن اجتماعات</asp:ListItem>
                                        <asp:ListItem Value="4">مشاوره</asp:ListItem>
                                        <asp:ListItem Value="5">مکان های گردشگری</asp:ListItem>
                                        <asp:ListItem Value="6">باغ های بانوان</asp:ListItem>
                                        <asp:ListItem Value="7">میعاد شبانه</asp:ListItem>
                                        <asp:ListItem Value="8">خانه خلاقیت</asp:ListItem>
                                    </asp:RadioButtonList>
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
                <asp:HiddenField ID="hfCenterId" runat="server" ClientIDMode="Static"></asp:HiddenField>

                <asp:ImageButton ID="btnExport" ToolTip="خروجی اکسل" Style="visibility: hidden" Width="30" Height="30px" runat="server" ImageUrl="~/Themes/Admintheme/Image/excel.png" OnClick="btnExport_Click" />

                <asp:ImageButton ID="btnAdd" Enable='<%#(bool)Check(3) %>' OnClientClick="OpenHallAdd('');" ImageUrl="~/Themes/Admintheme/Image/add.png"
                    data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="جدید" ToolTip="جدید"
                    runat="server" />

                <asp:ImageButton ID="imgBtnDelete" OnClick="imgBtnDelete_Click" OnClientClick="javascript:return selectedRowInTree(this)" CommandName="DeleteRow" ImageUrl="~/Themes/Admintheme/Image/Delete.png"
                    data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="حذف" ToolTip="حذف"
                    runat="server" />

                <asp:ImageButton ID="btnSpecial" style="display:none;" ImageUrl="~/Themes/Admintheme/Image/Grid/detail.png"
                    data-toggle="tooltip" data-original-title="Default tooltip" Width="30" Height="30" AlternateText="تخصص مشاورین" ToolTip="تخصص مشاورین"
                    runat="server" />

                <asp:ImageButton ID="imgbtAllInfoExort" ToolTip="خروجی اکسل" Width="30" Height="30px" runat="server" ImageUrl="~/Themes/Admintheme/Image/excel.png" OnClick="imgbtAllInfoExort_Click" />

                <input id="btnSearch" type="button" onclick="ShowPanelSearch();" class="Add" value=" "
                    data-toggle="tooltip" data-original-title="Default tooltip" title="جستجو" />
                <asp:ImageButton ID="btnRefresh" CausesValidation="false" OnClick="btnRefresh_Click"
                    ImageUrl="~/Themes/Admintheme/Image/Refresh.png" runat="server"
                    data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="به روز رسانی" ToolTip="به روز رسانی" />

                <asp:ImageButton ID="btnBack" Visible="false" ImageUrl="~/Themes/Admintheme/Image/back.png"
                    AlternateText="بازگشت" ToolTip="بازگشت"
                    runat="server" OnClick="btnBack_Click" />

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
                    <asp:HiddenField ID="hfId" runat="server" />
                    <dx:ASPxTreeList ID="treeList" runat="server" AutoGenerateColumns="False" Width="100%" OnPageIndexChanged="treeList_PageIndexChanged"
                        KeyFieldName="HallId" ParentFieldName="IdParent" AutoGenerateServiceColumns="True"
                        RightToLeft="True" DataCacheMode="Enabled" SettingsPager-PageSize="50"
                        CssFilePath="~/App_Themes/Aqua/{0}/styles.css" CssPostfix="Aqua"
                        Theme="Aqua" SettingsPager-AlwaysShowPager="True"
                        SettingsPager-NumericButtonCount="10">
                        <Images SpriteCssFilePath="App_Themes/Aqua/{0}/sprite.css">
                            <LoadingPanel Url="App_Themes/Aqua/TreeList/Loading.gif">
                            </LoadingPanel>
                        </Images>
                        <SettingsLoadingPanel ImagePosition="Top" />
                        <Settings GridLines="Both" />
                        <SettingsBehavior AllowFocusedNode="True" FocusNodeOnLoad="false" />
                        <ClientSideEvents FocusedNodeChanged="OnTreeViewNodeClick" />
                        <Columns>

                            <dx:TreeListTextColumn Caption="عنوان " FieldName="Name" VisibleIndex="1"
                                HeaderStyle-HorizontalAlign="Center" CellStyle-HorizontalAlign="Right">
                                <HeaderStyle HorizontalAlign="Center" />
                                <CellStyle HorizontalAlign="Right">
                                </CellStyle>
                            </dx:TreeListTextColumn>

                           <%-- <dx:TreeListDataColumn VisibleIndex="2" Caption="نوع سالن ">
                                <DataCellTemplate>
                                    <asp:Label ID="Label1" runat="server" Text='<%#ShowHallType(Eval("HallType").ToString(),bool.Parse(Eval("HallIsLessChair").ToString())) %>'></asp:Label>


                                </DataCellTemplate>
                            </dx:TreeListDataColumn>--%>
                            <dx:TreeListDataColumn VisibleIndex="3" FieldName="Add" Caption=" ">
                                <DataCellTemplate>
                                    <%-- <asp:UpdatePanel ID="aa" UpdateMode="Always" runat="server">
                                        <ContentTemplate>--%>
                                    <asp:ImageButton ID="btnAddsub" Visible='<%# ((bool)Check(1) && Eval("HallType").ToString()!="4")  %>' Style='<%#Eval("Type").ToString()=="2"?"visibility:hidden": "visibility:visible" %>' CommandName="EditRow" OnClick='<%# "OpenHallAdd("+Eval("HallId").ToString()+","+Eval("Type").ToString()+","+treeList.PageIndex.ToString()+")" %>' runat="server" ImageUrl="~/Themes/Admintheme/Image/Grid/plus.png"
                                        Width="15px" Height="15px"
                                        data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="افزودن" ToolTip="افزودن" />
                                    <%--  </ContentTemplate>
                                        <Triggers>
                                              <asp:AsyncPostBackTrigger ControlID="btnAddsub" EventName="Click" />
                                          
                                        </Triggers>
                                    </asp:UpdatePanel>--%>
                                </DataCellTemplate>
                            </dx:TreeListDataColumn>


                            <dx:TreeListDataColumn VisibleIndex="6">
                                <DataCellTemplate>

                                    <asp:ImageButton ID="imgbtnHallExort" OnClientClick=<%#" OpenExcel('"+Eval("HallId").ToString()+"','"+Eval("Name").ToString()+"');" %> CssClass="imgbtnHallExort" CommandArgument='<%#Eval("HallId").ToString() %>' Style='<%#((Eval("Type").ToString()=="1") && (Eval("HallType").ToString()=="4"))?"display :inline-block": "display:none" %>'
                                        ImageUrl="~/Themes/Admintheme/Image/excel.png" Visible="false"
                                        data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="خروجی اکسل جدول زمانبندی ها" ToolTip="خروجی اکسل جدول زمانبندی ها"
                                        Width="15px" runat="server" />

                                    <asp:ImageButton ID="imgbtnManager" PostBackUrl='<%# "~/Admin/Concert/AccessToManager.aspx?Id="+Eval("HallId").ToString()+"&Type=1"+"&HallType="+Eval("HallType").ToString() %>' Style='<%#(((Eval("Type").ToString()=="2") && ((Eval("HallType").ToString()=="1")  || (Eval("HallType").ToString()=="3")|| (Eval("HallType").ToString()=="5") || (Eval("HallType").ToString()=="6")|| (Eval("HallType").ToString()=="7")|| (Eval("HallType").ToString()=="8") )) ||((Eval("Type").ToString()=="1") && (Eval("HallType").ToString()=="4")))?"display :inline-block": "display:none" %>'
                                        ImageUrl="~/Themes/Admintheme/Image/Grid/user.png" Visible='<%#(bool)Check(66) %>'
                                        data-toggle="tooltip" data-original-title="Default tooltip" AlternateText='<%#((Eval("Type").ToString()=="1") && (Eval("HallType").ToString()=="4")  )?"مدیر مراکز": "تهیه کننده" %>' ToolTip='<%#((Eval("Type").ToString()=="1") && (Eval("HallType").ToString()=="4")  )?"مدیر مراکز": "تهیه کننده" %>'
                                        Width="15px" runat="server" />
                                    <asp:ImageButton ID="imgbtnChairType" Style='<%#((Eval("Type").ToString()=="2") && ((Eval("HallType").ToString()=="1")|| (Eval("HallType").ToString()=="3")|| (Eval("HallType").ToString()=="4")|| (Eval("HallType").ToString()=="5") || (Eval("HallType").ToString()=="6") || (Eval("HallType").ToString()=="7") || (Eval("HallType").ToString()=="8")) )?"display :inline-block": "display:none" %>'
                                        ImageUrl="~/Themes/Admintheme/Image/Grid/dt.png" Visible='<%#(bool)Check(63) %>' OnClientClick=<%#" return CheckForSetManager('" + Eval("HallId")+ "','" + "3"+"','"+Eval("HallType").ToString()+ "');" %>
                                        data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="انواع قیمت ها" ToolTip="انواع قیمت ها"
                                        Width="15px" runat="server" />
                                    <asp:ImageButton ID="imgbtnHallSportSetting" Visible='<%#(bool)Check(92) %>' Style='<%#((Eval("Type").ToString()=="2") && ((Eval("HallType").ToString()=="1")|| (Eval("HallType").ToString()=="3")||(Eval("HallType").ToString()=="4") ||(Eval("HallType").ToString()=="5") ||(Eval("HallType").ToString()=="6") || (Eval("HallType").ToString()=="7") || (Eval("HallType").ToString()=="8")  ) )?"display :inline-block": "display:none" %>' runat="server" ImageUrl="~/Themes/Admintheme/Image/Grid/formsetting.png"
                                        Width="15px" Height="15px" OnClientClick=<%#" return CheckForSetManager('" + Eval("HallId")+ "','" + "1"+ "','" +Eval("HallType").ToString()+ "','" + treeList.PageIndex.ToString()+"','"+Eval("Name").ToString()+ "');" %>
                                        data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="مدیریت اطلاعات سالن" ToolTip="مدیریت اطلاعات سالن" />

                                    <asp:ImageButton ID="ImageButton3" Style='<%#(((Eval("Type").ToString()=="2") && ((Eval("HallType").ToString()=="1") || (Eval("HallType").ToString()=="3") || (Eval("HallType").ToString()=="5") || (Eval("HallType").ToString()=="6") || (Eval("HallType").ToString()=="7") || (Eval("HallType").ToString()=="8") )) ||((Eval("Type").ToString()=="1") && (Eval("HallType").ToString()=="4")) )?"display :inline-block": "display:none" %>' OnClientClick=<%#" return CheckForSetManager('" + Eval("HallId")+ "','" + (((Eval("Type").ToString()=="1") && (Eval("HallType").ToString()=="4"))?"4":"2")+ "','"+ Eval("HallType").ToString()+ "');" %>
                                        ImageUrl="~/Themes/Admintheme/Image/Grid/pay.png" Visible='<%#(bool)Check(69) %>'
                                        data-toggle="tooltip" data-original-title="Default tooltip" AlternateText='<%#((Eval("Type").ToString()=="1") && (Eval("HallType").ToString()=="4")  )?"نمایندگان مراکز": "نمایند گان رزرو" %>' ToolTip='<%#((Eval("Type").ToString()=="1") && (Eval("HallType").ToString()=="4")  )?"نمایندگان مراکز": "نمایند گان رزرو" %>'
                                        Width="15px" runat="server" />

                                    <asp:ImageButton ID="ImageButton4" Style='<%#((Eval("Type").ToString()=="2") && ((Eval("HallType").ToString()=="1")|| (Eval("HallType").ToString()=="3")|| (Eval("HallType").ToString()=="4")|| (Eval("HallType").ToString()=="5") || (Eval("HallType").ToString()=="6")|| (Eval("HallType").ToString()=="7") || (Eval("HallType").ToString()=="8") ))?"display :inline-block": "display:none" %>' PostBackUrl='<%# "~/Admin/Concert/UserGroupAcessManage.aspx?HallId="+Eval("HallId")+"&Name="+Eval("Name").ToString() %>'
                                        ImageUrl="~/Themes/Admintheme/Image/Grid/UserGroup.png" Visible='<%#(bool)Check(104)  %>' Enabled='<%#(Eval("Expire").ToString()=="1")?false:true%>'
                                        data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="مدیریت دسترسی ها" ToolTip="مدیریت دسترسی ها"
                                        Width="15px" runat="server" />

                                    <asp:ImageButton ID="ImageButton5" Style='<%#((Eval("Type").ToString()=="2") && (Eval("HallType").ToString()=="1")|| (Eval("HallType").ToString()=="3") )?"display :inline-block": "display:none" %>'
                                        ImageUrl="~/Themes/Admintheme/Image/Grid/formfield.png" Visible='<%#(bool)Check(104) && (1==2) %>' OnClientClick=<%# "OpenSearchFilter('"+Eval("HallId").ToString()+"','"+Eval("Name").ToString()+"')" %>
                                        data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="فیلترهای جستجو" ToolTip="فیلترهای جستجو"
                                        Width="15px" runat="server" />

                                    <asp:ImageButton ID="imgbtnBlock" Visible='<%#(bool)Check(60) %>' Style='<%#((Eval("Type").ToString()=="2") && ((Eval("HallType").ToString()=="0")||(Eval("HallType").ToString()=="2")))?"display :inline-block": "display:none" %>' PostBackUrl='<%# "~/Admin/Concert/BlockManage.aspx?HallId="+Eval("HallId")+"&typ="+(bool.Parse(Eval("HallIsLessChair").ToString())==true?"1":"0")+"&PageIndex="+treeList.PageIndex.ToString()+"&Name="+Eval("Name").ToString() %>' runat="server" ImageUrl="~/Themes/Admintheme/Image/Grid/group.png"
                                        Width="15px" Height="15px"
                                        data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="غرفه ها" ToolTip="غرفه ها" />



                                    <asp:ImageButton ID="imgbtnHallImage" OnClientClick=<%# "CheckForBlock('" + Eval("HallId")+ "','"+treeList.PageIndex+ "','" + Eval("Name")+ "')" %>
                                        ImageUrl="~/Themes/Admin/Image/salon-plan.jpg" Visible='<%#(bool)Check(99) %>' Style='<%#((Eval("Type").ToString()=="2") && ((Eval("HallType").ToString()=="0")||(Eval("HallType").ToString()=="2")))?"display :inline-block": "display:none" %>'
                                        data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="نقشه غرفه" ToolTip="نقشه غرفه"
                                        Width="15px" runat="server" />
                                    <asp:ImageButton ID="ImageButton1" Visible='<%#(bool)Check(100) %>' PostBackUrl='<%# "~/Admin/Concert/ShowHallMapImage.aspx?Id=" + Eval("HallId").ToString()+"&PageIndex="+treeList.PageIndex %>'
                                        ImageUrl="~/Themes/AdminTheme/Image/Grid/formsetting.png" Style='<%#((Eval("Type").ToString()=="2") && ((Eval("HallType").ToString()=="0")||(Eval("HallType").ToString()=="2")))?"display :inline-block": "display:none" %>'
                                        data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="مشاهده نقشه غرفه" ToolTip="مشاهده نقشه غرفه"
                                        Width="15px" runat="server" />


                                    <asp:ImageButton ID="ImageButton2" Visible='<%#(bool)Check(101) %>' PostBackUrl='<%# "~/Admin/Image.aspx?HallImage="+Eval("HallId")+"&PageIndex="+treeList.PageIndex+"&Name="+Eval("Name") %>' runat="server"
                                        ImageUrl="~/Themes/Admintheme/Image/Grid/picture.png" Style='<%#Eval("Type").ToString()=="2"?"display :inline-block": "display:none" %>'
                                        Width="15px" Height="15px" ToolTip="تصاویر غرفه" />


                                    <asp:ImageButton ID="ImageButton6" Style='<%#((Eval("Type").ToString()=="1") && (Eval("HallType").ToString()=="4") )?"display :inline-block": "display:none" %>' PostBackUrl='<%# "~/Admin/Concert/ManagementConsultants.aspx?HallId="+Eval("HallId")+"&Name="+Eval("Name").ToString() %>'
                                        ImageUrl="~/Themes/Admintheme/Image/users.png" Visible='<%#(bool)Check(116)  %>'
                                        data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="مدیریت مشاورین" ToolTip="مدیریت مشاورین"
                                        Width="15px" runat="server" />


                                    <asp:ImageButton ID="ImgbtnEdit" OnClientClick='<%#  "OpenHallAdd("+Eval("HallId").ToString()+","+Eval("Type").ToString()+","+"PageIndex=-1"+")" %>'
                                        ImageUrl="~/Themes/Admintheme/Image/Grid/edit.png" Visible='<%#(bool)Check(2) %>'
                                        data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="ویرایش" ToolTip="ویرایش"
                                        Width="15px" runat="server" />


                                </DataCellTemplate>
                            </dx:TreeListDataColumn>
                            <dx:TreeListDataColumn VisibleIndex="7">
                                <DataCellTemplate>
                                    <asp:HyperLink ID="HyperLink1" CssClass="buyTicket" Target="_blank" NavigateUrl='<%# (Eval("HallType").ToString()=="5")?"/ReservePlace/"+Eval("HallId").ToString()+"?Admin=1":(Eval("HallType").ToString()=="6")?"/ReserveGarden/"+Eval("HallId").ToString()+"?Admin=1":(Eval("HallType").ToString()=="3")?"/ReserveConferenceHall/"+Eval("HallId").ToString()+"?Admin=1":(Eval("HallType").ToString()=="7")?"/ReserveMead/"+Eval("HallId").ToString()+"?Admin=1":(Eval("HallType").ToString()=="8")?"/ReserveCreativeHouse/"+Eval("HallId").ToString()+"?Admin=1" :"/HallReserve/"+Eval("HallId").ToString()+"?Admin=1" %>' Style='<%#((Eval("Type").ToString()=="2") && ((Eval("HallType").ToString()=="1")||(Eval("HallType").ToString()=="3")||(Eval("HallType").ToString()=="4")||(Eval("HallType").ToString()=="5") ||(Eval("HallType").ToString()=="6") ||(Eval("HallType").ToString()=="7")||(Eval("HallType").ToString()=="8")) /*&& (Eval("Expire").ToString()=="0")*/)?"display :inline-block ; border: 1px solid #ee2f5a;border-radius: 50px;padding: 2px 15px 3px 15px;": "display:none" %>' runat="server">
                                     <%#(Eval("HallType").ToString()=="4")?"مشاهده زمانبندی حضور":"رزرو " %>
                                    </asp:HyperLink>

                                </DataCellTemplate>
                            </dx:TreeListDataColumn>


                            <dx:TreeListTextColumn Caption="  " FieldName="Image" VisibleIndex="8" Visible="false"
                                HeaderStyle-HorizontalAlign="Center" CellStyle-HorizontalAlign="Right">
                                <HeaderStyle HorizontalAlign="Center" />
                                <CellStyle HorizontalAlign="Right">
                                </CellStyle>
                            </dx:TreeListTextColumn>



                            <%-- دکمه های موجود در درخت --%>
                        </Columns>
                        <Styles CssFilePath="~/App_Themes/Aqua/{0}/styles.css" CssPostfix="Aqua">
                            <Node Font-Size="9pt">
                            </Node>
                            <CustomizationWindowContent VerticalAlign="Top">
                            </CustomizationWindowContent>
                        </Styles>
                        <ImagesEditors>
                            <DropDownEditDropDown>
                                <SpriteProperties HottrackedCssClass="dxEditors_edtDropDownHover_Aqua" PressedCssClass="dxEditors_edtDropDownPressed_Aqua" />
                            </DropDownEditDropDown>
                            <SpinEditIncrement>
                                <SpriteProperties HottrackedCssClass="dxEditors_edtSpinEditIncrementImageHover_Aqua"
                                    PressedCssClass="dxEditors_edtSpinEditIncrementImagePressed_Aqua" />
                            </SpinEditIncrement>
                            <SpinEditDecrement>
                                <SpriteProperties HottrackedCssClass="dxEditors_edtSpinEditDecrementImageHover_Aqua"
                                    PressedCssClass="dxEditors_edtSpinEditDecrementImagePressed_Aqua" />
                            </SpinEditDecrement>
                            <SpinEditLargeIncrement>
                                <SpriteProperties HottrackedCssClass="dxEditors_edtSpinEditLargeIncImageHover_Aqua"
                                    PressedCssClass="dxEditors_edtSpinEditLargeIncImagePressed_Aqua" />
                            </SpinEditLargeIncrement>
                            <SpinEditLargeDecrement>
                                <SpriteProperties HottrackedCssClass="dxEditors_edtSpinEditLargeDecImageHover_Aqua"
                                    PressedCssClass="dxEditors_edtSpinEditLargeDecImagePressed_Aqua" />
                            </SpinEditLargeDecrement>
                        </ImagesEditors>
                        <SettingsPager AlwaysShowPager="True" NumericButtonCount="10" Mode="ShowPager">
                        </SettingsPager>
                        <SettingsCustomizationWindow Enabled="True" />

                    </dx:ASPxTreeList>





                </asp:Panel>
            </asp:Panel>
        </ContentTemplate>
    </asp:UpdatePanel>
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

