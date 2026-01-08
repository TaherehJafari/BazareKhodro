<%@ Page Title="" Language="C#" AutoEventWireup="true" CodeFile="TicketInfoDownloadForHall.aspx.cs" Inherits="Admin_Concert_TicketInfoDownloadForHall" %>

<%@ Register Assembly="DevExpress.Web.ASPxTreeList.v15.2, Version=15.2.4.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web.ASPxTreeList" TagPrefix="dx" %>
<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.4.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dx" %>
<%@ Register Assembly="DevExpress.Web.ASPxTreeList.v15.2" Namespace="DevExpress.Web.ASPxTreeList" TagPrefix="dx" %>
<%@ Register Assembly="Heidarpour.WebControlUI" Namespace="Heidarpour.WebControlUI" TagPrefix="rhp" %>
<%@ Register Src="~/Admin/Pager.ascx" TagPrefix="custom" TagName="Pager" %>

<asp:content id="Content1" contentplaceholderid="head" runat="Server">
    <script src="../Themes/Admin/Js/Grid.js" type="text/javascript"></script>
    <link href="../../Themes/Concert/css/ChairAdmin.css" rel="stylesheet" />
    <script type="text/javascript">
        function ShowPanelSearch() {
            if (document.getElementById("<%=pnlSearch.ClientID%>").style.display == "none")
                document.getElementById("<%=pnlSearch.ClientID%>").style.display = "Inline";
            else
                document.getElementById("<%=pnlSearch.ClientID%>").style.display = "none";

        }



        function RefreshPage() {
            var button = document.getElementById("<%= btnRefresh.ClientID %>");

            __doPostBack(button.name, "OnClick");

            $("#Add").dialog('close');
        }

        function fail(Msg) {
            //success(Msg);
            alert(Msg);
        }


    </script>
     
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

        label, input, button, select, textarea {
            font-size: 13px !important;
            font-weight: normal;
            line-height: 20px;
            font-family: yekan !important;
            padding-right: 10px !important;
            padding-left: 10px !important;
            display: inline-flex !important;
        }

        .selectHall {
            display: inline-flex;
            background-color: #80808017;
            padding: 15px;
            border-radius: 11px;
            margin: -10px;
            width: 100%;
        }
    </style>
</asp:content>
<asp:content id="Content2" contentplaceholderid="ContentPlaceHolder1" runat="Server">
   

    <asp:Panel ID="Panel3" GroupingText="دانلود اطلاعات رزرو" Style="direction: rtl;" runat="server" BackColor="White">
        <asp:Panel ID="pnlSearch" GroupingText="جست و جو" Style="direction: rtl; display: none"
            runat="server" Direction="RightToLeft">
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
        &nbsp;<asp:Panel ID="Panel1" GroupingText="" Direction="RightToLeft" Style="direction: rtl" runat="server">
            <div class="DivFieldSection">


                <input id="btnSearch" type="button" onclick="ShowPanelSearch();" class="Add" value=" " />
                <asp:ImageButton ID="btnRefresh" CausesValidation="false" OnClick="btnRefresh_Click"
                    ImageUrl="~/Themes/Admin/Image/Refresh.png" runat="server" />
                <asp:Button runat="server" Text="دانلود نرم افزار بارکد" ID="btnDownLoadBarcodSoft" OnClick="btnDownLoadBarcodSoft_Click" />
                <asp:Button runat="server" Text="NET Framwork 4.5" ID="btnNetFramwork" OnClick="btnNetFramwork_Click" />
                <asp:Button runat="server" Text="SQLCE 4 براي ويندوز 32 بيتي " ID="btnSQLCE32" OnClick="btnSQLCE32_Click" />
                <asp:Button runat="server" Text="SQLCE 4 براي ويندوز 64 بيتي" ID="btnSQLCE64" OnClick="btnSQLCE64_Click" />
            </div>
      
                 <div  style="direction: rtl;border: 1px #8bdfdf solid;border-radius: 6px;width: 100%;padding: 12px;text-align:right !important;margin-bottom: 12px;">
                <asp:RadioButtonList id="rbSelectType" name="rbSelectType" CssClass="myrbl" clientmode="static" runat="server"  RepeatColumns="4" AutoPostBack="True" OnSelectedIndexChanged="rbSelectType_SelectedIndexChanged" >
                      <asp:ListItem Value="1"  Selected="True" >مشاهده اطلاعات رزرو  سالن های ورزشی</asp:ListItem>
                      <asp:ListItem Value="3" >مشاهده اطلاعات رزرو  سالن های اجتماعات</asp:ListItem>
                      <asp:ListItem Value="4" >مشاهده اطلاعات رزرو  مراکز مشاوره</asp:ListItem>
                      <asp:ListItem Value="5" >مشاهده اطلاعات رزرو  مکان های تفریحی</asp:ListItem>
            </asp:RadioButtonList>
            </div>
        </asp:Panel>

        <asp:Panel ID="Panel2" GroupingText=" " Style="direction: rtl" runat="server">


                    <asp:Label ID="lblmessage" runat="server" Visible="false"></asp:Label>
                    <div class="selectHall" style="display:inline-flex;">
                    انتخاب مرکز :<dx:ASPxComboBox ID="drpCategoryHall"  Style="margin-bottom: 7px;" Width="240px" RightToLeft="True" IncrementalFilteringMode="Contains" AutoPostBack="true" CssClass="combodevex" runat="server" ValueType="System.String"></dx:ASPxComboBox>
                    تاریخ :<rhp:DatePicker ID="StartDate"  ClientIDMode="Static" runat="server" DatePersian="" LabelText=""
                                    lang="fa-IR" MaxLength="10" placeholder="آیکون را کلیک نمایید" ShowOthers="False"
                                    ShowWeekNumbers="False" ToolTip="برای انتخاب روی آیکون کلیک نمایید"></rhp:DatePicker>
                 <asp:Button ID="btnshowSubmit" CssClass="Submit" runat="server"   Text="مشاهده" OnClick="btnshowSubmit_Click"   />
                 <asp:LinkButton ID="LinkDownload"  visible="false"   CssClass="Submit  btn-info" runat="server" OnClick="LinkDownload_Click" >دانلود</asp:LinkButton>
                </div>
                    <asp:PlaceHolder id="plcHallSans"  runat="server">
                  
                                        <asp:GridView ID="grdHall" runat="server" AutoGenerateColumns="False" 
                                            CssClass="grid" DataKeyNames="HallSansDateId" Width="100%">
                                            <Columns>

                                                   <asp:TemplateField HeaderText="دانلود">
                                                    <ItemTemplate>
                                                        <asp:CheckBox ID="ChbDownload" c runat="server" />     
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="تاریخ " >
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblEventDayDate" runat="server" Text='<%#Helper.GetFarsiDate(Eval("Date"),true) %>'></asp:Label>
                                                       
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="سانس ">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblEventDayName" runat="server" Text='<%# Eval("SansName")%>'></asp:Label>
                                                       
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                 
                                  
                                                

                                            </Columns>
                                            <EmptyDataTemplate>
                                                اطلاعاتی برای نمایش وجود ندارد
                                            </EmptyDataTemplate>
                                        </asp:GridView>
                                          
                    <div class="footer-data">
                        <asp:PlaceHolder ID="Pg" runat="server">
                            <custom:Pager ID="custPager" NewPageSize="1" runat="server" OnPageChanged="custPager_PageChanged" />
                        </asp:PlaceHolder>
                    </div>
                    </asp:PlaceHolder>
             

        </asp:Panel>
    </asp:Panel>
    
</asp:content>

