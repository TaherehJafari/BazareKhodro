<%@ Page Title="" Language="C#" EnableEventValidation="false"
    AutoEventWireup="true" CodeFile="ProductModification.aspx.cs" Inherits="Admin_ProductModification" %>

<%@ Register Assembly="DevExpress.Web.ASPxTreeList.v15.2, Version=15.2.4.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web.ASPxTreeList" TagPrefix="dx" %>
<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.4.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dx" %>
<%@ Register Assembly="DevExpress.Web.ASPxTreeList.v15.2" Namespace="DevExpress.Web.ASPxTreeList" TagPrefix="dx" %>
<%@ Register Src="~/Admin/Pager.ascx" TagPrefix="custom" TagName="Pager" %>
<asp:content id="Content1" contentplaceholderid="head" runat="server">
    <title>اصلاح دسته جمعی تعداد و قیمت محصولات</title>
    <script src="../Themes/Admin/Js/Grid.js" type="text/javascript"></script>
    <link href="../../Themes/Admin/Styles/FullStyle.css" rel="stylesheet" />
    <script type="text/javascript">
        function ResponseComment() {
            var dlg = $('#DivResponse').dialog({
                modal: true,
                height: 300,
                width: 600,
                resizable: false,
            });
            dlg.parent().appendTo(jQuery("form:first"));
            $("#DivResponse").dialog('open');
        }
        function CloseChange() {
            $("#DivResponse").dialog('close');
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
        function OnNodesTreeViewNodeClick(s, e) {
            ddNodes.SetKeyValue(e.node.name);
            ddNodes.SetText(e.node.GetText());
            ddNodes.HideDropDown();
        }

        function OnKeyDownCmb(s, e) {
            if (e.htmlEvent.keyCode == 46 || e.htmlEvent.keyCode == 8) {
                ddNodes.SetKeyValue(null);
            }
        }
    </script>
    <script type="text/javascript">
        function fail(Msg) {
            alert(Msg);
        }
    </script>
</asp:content>
<asp:content id="Content2" contentplaceholderid="ContentPlaceHolder1" runat="server">  
    <asp:Panel ID="Panel3" GroupingText="اصلاح دسته جمعی تعداد و قیمت محصولات" Style="direction: rtl; font-family: Tahoma"  runat="server">
        <%-- <asp:UpdatePanel ID="UpdatePanel1" runat="server" UpdateMode="Conditional">
            <Triggers>
                <asp:PostBackTrigger ControlID="btnSubmitSearch" />
            </Triggers>
            <ContentTemplate>--%>
        <asp:Panel ID="Panel1" GroupingText="" Style="direction: rtl" runat="server">
            <asp:Panel ID="pnlSearch"  Style="direction: rtl;"  CssClass="innerserchdiv" runat="server">
                <div style="padding: 12px;color: white;font-family:'Yekan';text-align: right;">
                    <span style="font-weight: bold; color: #fcda31;font-size:16px;" >1-دریافت فایل اکسل</span>
                    <br />
             <span>
                 کاربر گرامی : برای اصلاح دسته جمعی محصولات ابتدا دسته بندی مورد نظر را انتخاب کرده و سپس روی دکمه دریافت فایل اکسل محصولات کلیک کنید.
             </span>
                    <br />
                      <span >
                پس از دریافت فایل اکسل ،تغییرات مورد نظر را بر روی فایل اعمال کرده و فایل تغییر یافته را در قسمت  بارگذاری فایل ،آپلود کنید.
                </span>
                    <br />
                    </div>
                 <br />
                <table class="Search" style="margin-bottom:12px;">

                    <tr>
                        <td>دسته بندی محصولات
                        </td>
                        <td>
                             <dx:ASPxDropDownEdit ID="ddNodes" Style="display: inline-block; border: 1px solid black !important; background-color: #eee6; padding: 5px;   " runat="server" ClientInstanceName="ddNodes" RightToLeft="True" IncrementalFilteringMode="Contains" CssClass="combodevex" Width="200px" PopupVerticalAlign="BottomSides">
                                <ClientSideEvents KeyDown="OnKeyDownCmb" />
                                <DropDownWindowTemplate>
                                    <div style="max-height: 400px; overflow: scroll;">
                                    <dx:ASPxTreeView ID="tvNodes" runat="server" ClientInstanceName="tvNodes" RightToLeft="True" KeyFieldName="Id" ParentFieldName="ParentId"
                                        AllowSelectNode="False">
                                        <ClientSideEvents NodeClick="OnNodesTreeViewNodeClick" />
                                    </dx:ASPxTreeView>
                                        </div>
                                </DropDownWindowTemplate>
                            </dx:ASPxDropDownEdit>
                        </td>
                        <td>
                             <asp:Button ID="btnSubmitSearch" CssClass="Submit" runat="server" Text="دریافت فایل اکسل محصولات" OnClick="btnSubmitSearch_Click" />
                        </td>
                    </tr>
                 </table>
                <hr />
                 <div style="padding: 12px;color: white;font-family:'Yekan';text-align: right;">
                      <span style="font-weight: bold; color: #fcda31;font-size:16px;" >2-بارگذاری فایل اکسل</span>
                     <br />
                  <span>
                 فایل اکسل تغییر یافته را در قسمت زیر بارگذاری کنید.(دقت کنید فرمت ذخیره سازی فایل xls , xlsxیا همان Excel WorkBook  باشد)
                </span>
                     <br />
                     <br />
                     <asp:FileUpload ID="FileUpload1" cssclass="Submit" runat="server" />
                <asp:Button Text="بارگذاری فایل اکسل و ذخیره تغییرات" OnClick="Upload" cssclass="Submit" runat="server" />
                 </div>
            </asp:Panel>
        </asp:Panel>
          <%--  </ContentTemplate>
        </asp:UpdatePanel>--%>
    </asp:Panel>
</asp:content>
