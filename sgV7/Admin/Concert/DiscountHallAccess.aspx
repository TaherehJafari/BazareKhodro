<%@ Page Title="" Language="C#" EnableEventValidation="false" AutoEventWireup="true" CodeFile="DiscountHallAccess.aspx.cs" Inherits="Admin_Concert_DiscountHallAccess" %>

<%@ Register Assembly="DevExpress.Web.ASPxTreeList.v15.2, Version=15.2.4.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web.ASPxTreeList" TagPrefix="dx" %>
<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.4.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dx" %>
<%@ Register Assembly="DevExpress.Web.ASPxTreeList.v15.2" Namespace="DevExpress.Web.ASPxTreeList" TagPrefix="dx" %>
<%@ Register Assembly="Heidarpour.WebControlUI" Namespace="Heidarpour.WebControlUI" TagPrefix="rhp" %>

<%@ Register Src="~/Admin/Pager.ascx" TagPrefix="custom" TagName="Pager" %>

<asp:content id="Content1" contentplaceholderid="head" runat="Server">
    <title></title>
   <script src="../../Themes/Admin/Js/Grid.js"></script>
    <link href="../../Themes/Admin/Styles/FullStyle.css" rel="stylesheet" />
    <script>
        function SuccessSubmit(Msg) {
            window.top.window.RefreshPage();
        }
        function ShowPanelSearch() {
            if (document.getElementById("<%=pnlSearch.ClientID%>").style.display == "none")
                 document.getElementById("<%=pnlSearch.ClientID%>").style.display = "Inline";
            else
                document.getElementById("<%=pnlSearch.ClientID%>").style.display = "none";

         }
        function fail(Msg) {
            alert(Msg);
        }

        function RefreshPage() {

            var button = document.getElementById("<%= btnRefresh.ClientID %>");

            __doPostBack(button.name, "OnClick");
            $("#Add").dialog('close');
        }


            function DeleteAll(chk) {
                var isSelected = 0;
                $('#<%=gvDiscountAccess.ClientID %>').find("input:checkbox[Id*=chbDelete]").each(function () {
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

    </style>
   
 <script src="../../Themes/Admin/Js/jquery.min.js"></script>
    <script type="text/javascript">
        $("[src*=plus]").live("click", function () {
            $(this).closest("tr").after("<tr><td></td><td colspan = '999'>" + $(this).next().html() + "</td></tr>")
            $(this).attr("src", "../../Themes/Admintheme/Image/Grid/minus.png");
        });
        $("[src*=minus]").live("click", function () {
            $(this).attr("src", "../../Themes/Admintheme/Image/Grid/plusa.png");
            $(this).closest("tr").next().remove();
        });
    </script>

</asp:content>
<asp:content id="Content2" contentplaceholderid="ContentPlaceHolder1" runat="Server">
  
    <div id="Add" style="overflow: none; display: none">
    </div>

    <asp:Panel ID="Panel3" GroupingText="" Style="direction: rtl; font-family: Tahoma"
        runat="server">
        <asp:UpdatePanel ID="UpdatePanel1" runat="server" UpdateMode="Conditional">
                <Triggers>
                    <asp:AsyncPostBackTrigger ControlID="btnRefresh" EventName="Click" />
                    <asp:AsyncPostBackTrigger ControlID="btnAdd" EventName="Click" />
                    <asp:AsyncPostBackTrigger ControlID="btnSubmit" EventName="Click" />
                    
                    
                </Triggers>
                <ContentTemplate>
          <asp:Panel ID="pnlSearch" GroupingText="جست و جو" Style="direction: rtl; display: none" CssClass="innerserchdiv"
                runat="server">
                <table class="Search search-wrapper" style="width:100%">
                    
                    <tr>
                        <td>سالن :
                        </td>
                        <td>
                         
                            <dx:ASPxComboBox ID="drpCategoryHall"  Style="margin-bottom: 7px;" Width="240px" RightToLeft="True" IncrementalFilteringMode="Contains" AutoPostBack="true" CssClass="combodevex" OnSelectedIndexChanged="drpCategoryHall_SelectedIndexChanged" runat="server" ValueType="System.String"></dx:ASPxComboBox>
                        </td>
                        <td>بازه زمانی :
                        </td>
                        <td>
                            
                            <dx:ASPxComboBox ID="drpHallSport"  RightToLeft="True" IncrementalFilteringMode="Contains" CssClass="combodevex" AutoPostBack="true" OnSelectedIndexChanged="drpHallSport_SelectedIndexChanged" runat="server" ValueType="System.String"></dx:ASPxComboBox>
                        </td>
                        <td>سانس :
                        <td>
                            
                             <dx:ASPxComboBox ID="drpHallSans"  RightToLeft="True" IncrementalFilteringMode="Contains" CssClass="combodevex" runat="server" ValueType="System.String"></dx:ASPxComboBox>
                        </td>
                    </tr>
                    <tr>
                        <td>روز :
                        </td>ّ
                        <td style="text-align:right">
                         <asp:DropDownList ID="DrpDays"  runat="server" AutoPostBack="True" >
                                        <asp:ListItem Value="-1">همه روزهای هفته</asp:ListItem>
                                        <asp:ListItem Value="0">شنبه</asp:ListItem>
                                        <asp:ListItem Value="1">یکشنبه</asp:ListItem>
                                        <asp:ListItem Value="2">دوشنبه</asp:ListItem>
                                        <asp:ListItem Value="3">سه شنبه</asp:ListItem>
                                        <asp:ListItem Value="4">چهارشنبه</asp:ListItem>
                                        <asp:ListItem Value="5">پنج شنبه</asp:ListItem>
                                        <asp:ListItem Value="6">جمعه</asp:ListItem>
                         </asp:DropDownList>
                        </td>
                        <td>تاریخ  :
                        </td>
                        <td style="text-align:right">
                             <rhp:DatePicker ID="SelectedDate" runat="server" DatePersian="" LabelText=""
                                        lang="fa-IR" MaxLength="10" placeholder="آیکون را کلیک نمایید" ShowOthers="False"
                                        ShowWeekNumbers="False" ToolTip="برای انتخاب روی آیکون کلیک نمایید"></rhp:DatePicker>
                        </td>
                       
                    </tr>
                  
                    <tr>
                        <td align="left">&nbsp;</td>
                        <td align="right">

                            <asp:Button ID="btnSubmit" CssClass="Submit" runat="server" Text="جست و جو" OnClick="btnSubmit_Click" />
                        </td>
                        <td></td>
                        <td>&nbsp;</td>
                    </tr>
                </table>

            </asp:Panel>
        <asp:Panel ID="Panel1" GroupingText="" Style="direction: rtl" runat="server">
                       
            <div class="DivFieldSection">
              
                
                <asp:ImageButton ID="btnAdd"  ImageUrl="~/Themes/Admintheme/Image/add.png"
                    data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="جدید" ToolTip="جدید"
                    runat="server" />
                         
                <input id="btnSearch" type="button" onclick="ShowPanelSearch();" class="Add" value=" "
                    data-toggle="tooltip" data-original-title="Default tooltip" title="جستجو" />
                <asp:ImageButton ID="btnRefresh" CausesValidation="false"   OnClick="btnRefresh_Click"
                    ImageUrl="~/Themes/Admintheme/Image/Refresh.png" runat="server"
                    data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="به روز رسانی" ToolTip="به روز رسانی" />

                 <asp:ImageButton ID="btnBack"  ImageUrl="~/Themes/Admintheme/Image/back.png" 
                    data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="بازگشت" ToolTip="بازگشت"
                    runat="server" />
             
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
                    <asp:GridView ID="gvDiscountAccess" runat="server" PagerStyle-CssClass="FooterGrid" AllowPaging="true"   PageSize="25"
                        PagerSettings-Visible="false" Width="100%" HeaderStyle-CssClass="HeadGrid" AutoGenerateColumns="False"
                        DataKeyNames="Id" OnPageIndexChanging="gvDiscountAccess_PageIndexChanging"   OnRowCommand="gvDiscountAccess_RowCommand"  >
                        <Columns>
                            <asp:BoundField ItemStyle-Width="150px" DataField="HallName" HeaderText="عنوان سالن" />
                             <asp:TemplateField HeaderStyle-CssClass="gridHeader" HeaderText="بازه ی زمانی" ItemStyle-CssClass="gridCell">
                                <ItemTemplate>
                                    <asp:HyperLink ID="hylStartDate" runat="server" Style="text-decoration: none;"><%#Function.ConvertToShamsi((DateTime)Eval("StartDate")) +" ــ "+Function.ConvertToShamsi((DateTime)Eval("EndDate"))%></asp:HyperLink>
                                </ItemTemplate>
                                <HeaderStyle CssClass="gridHeader" />
                                <ItemStyle CssClass="gridCell" />
                            </asp:TemplateField>
                            <asp:BoundField ItemStyle-Width="150px" DataField="SansName" HeaderText="عنوان سانس" />
                              <asp:BoundField ItemStyle-Width="150px" DataField="DayName" HeaderText="عنوان روز" />
                             <asp:TemplateField HeaderStyle-CssClass="gridHeader" HeaderText="تاریخ اعمال" ItemStyle-CssClass="gridCell">
                                <ItemTemplate>
                                    <asp:HyperLink ID="HyperLink1" runat="server" Style="text-decoration: none;"><%#Eval("Date").ToString().Length==0?"":Function.ConvertToShamsi((DateTime)Eval("Date"))%></asp:HyperLink>
                                </ItemTemplate>
                                <HeaderStyle CssClass="gridHeader" />
                                <ItemStyle CssClass="gridCell" />
                            </asp:TemplateField>
                            <asp:TemplateField>
                                <ItemTemplate>
                          <asp:ImageButton ID="ImageButton2" 
                                           CommandName="DeleteRow" ImageUrl="~/Themes/Admintheme/Image/Grid/delete.png" Visible='<%#(bool)Check(1) %>'
                                           data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="حذف" ToolTip="حذف"
                                            CommandArgument='<%# Eval("Id")%>' Width="15px" runat="server" />
                         </ItemTemplate>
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
</asp:content>

