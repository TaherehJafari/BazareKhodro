<%@ Page Title="" Language="C#" AutoEventWireup="true" CodeFile="SendEmailAdd.aspx.cs" Inherits="Admin_SendEmailAdd" %>

<%@ Register Assembly="DevExpress.Web.ASPxSpellChecker.v15.2" Namespace="DevExpress.Web.ASPxSpellChecker" TagPrefix="dx" %>

<%@ Register Src="~/Admin/Pager.ascx" TagPrefix="custom" TagName="Pager" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <%@ Register Assembly="DevExpress.Web.ASPxHtmlEditor.v15.2, Version=15.2.4.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
        Namespace="DevExpress.Web.ASPxHtmlEditor" TagPrefix="dx" %>
    <%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.4.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web" TagPrefix="dx" %>
    <%@ Register Assembly="DevExpress.Web.ASPxSpellChecker.v15.2, Version=15.2.4.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web.ASPxSpellChecker" TagPrefix="dx" %>
    

    <%@ Register Assembly="DevExpress.Web.ASPxTreeList.v15.2, Version=15.2.4.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
        Namespace="DevExpress.Web.ASPxTreeList" TagPrefix="dx" %>
    

    
    <%@ Register Assembly="DevExpress.Web.ASPxTreeList.v15.2" Namespace="DevExpress.Web.ASPxTreeList" TagPrefix="dx" %>
    <script src="../Themes/Admintheme/Js/jquery.min.js"></script>
    <script src="../Themes/Admintheme/Js/jquery.blockUI.js"></script>
     <link href="../Themes/Admintheme/Styles/send.css" rel="stylesheet" type="text/css" />
    <title></title>

    <script type="text/javascript">

        function SuccessSubmit() {
            window.top.window.RefreshPage();
        }

        function fail(Msg) {
            success(Msg);
        }


        function SelectAllCheckboxes(chk) {
            $('#<%=grdUser.ClientID %>').find("input:checkbox[Id*=chbDelete]").each(function () {

                if (this != chk) {
                    this.checked = chk.checked;
                }
            });
        }

        function SelectAllCheckboxesSmsInfo(chk) {
            $('#<%=grdSmsInfo.ClientID %>').find("input:checkbox[Id*=chbDelete]").each(function () {

                if (this != chk) {
                    this.checked = chk.checked;
                }
            });
        }
    </script>
    <style>
        fieldset {
            border: 1px solid #164A6B !important;
            padding: 5px !important;
        }

        legend {
            padding: 5px !important;
            width: auto !important;
        }

        .usersfl, .usersfl input, .usersfl label, .emailmatnr .DivFieldSection input, .emailmatnr .DivFieldSection label {
            float: right;
            margin-left: 5px !important;
        }

        {
            float: right;
            margin-left: 5px;
        }

        .Label {
            text-align: right;
            padding-right: 5px;
        }

        .emailmatn > fieldset {
            background: rgba(0,0,0,0.1);
            padding: 10px 20px !important;
        }

        .emailmatnr > fieldset, .userfield > fieldset {
            background: rgba(0,0,0,0.1);
        }

        .subbt {
            float: right;
        }

        .regemail Label {
            color: #fff;
        }
    </style>


</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <asp:Panel ID="pnlBody" Style="direction: rtl" runat="server" GroupingText="ثبت ایمیل" CssClass="regemail">
        

        <div class="Clear">
            <div class="divRight" style="width: 600px">
                <div class="DivFieldSection">
                    <div class="Label" style="color: #fff; float: right; margin: 6px; text-align: right; display: none;">شماره ارسال</div>
                    <asp:DropDownList ID="drpSms" Width="200px" runat="server" Style="float: right;"></asp:DropDownList>
                </div>

            </div>
        </div>
      
        <asp:UpdatePanel ID="UpdatePanel" runat="server" UpdateMode="Conditional">
            <Triggers>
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
                <asp:Panel ID="Panel2" runat="server">
                    <asp:Panel ID="Panel1" Height="475px" runat="server" Style="direction: rtl; width: 400px; float: right;" GroupingText="متن ایمیل">

                        <div class="DivFieldsContainerSection" style="height: 445px; border-radius: 2px; width:388px; float: none; margin: 0 auto;">
                            <div class="Clear">
                                <div class="divRight" style="width: 360px; margin: 0 auto !important; padding: 8px;">
                                    <div class="DivFieldSection">
                                        <asp:CheckBox runat="server" ID="chPreDefineText" Text="استفاده از الگوهای تعریف شده" AutoPostBack="true" OnCheckedChanged="chPreDefineText_CheckedChanged" />
                                    </div>
                                </div>
                            </div>

                             <div  style="height:400px;overflow-y:auto;padding-bottom:20px;">

                            <asp:Panel runat="server" ID="pnlTextGrid" Visible="false">

                                <asp:GridView ID="grdSmsInfo" runat="server" PagerStyle-CssClass="FooterGrid" AllowPaging="true" CssClass="table-data"
                                    PagerSettings-Visible="false" Width="100%" HeaderStyle-CssClass="HeadGrid" AutoGenerateColumns="False"
                                    DataKeyNames="Id" OnPageIndexChanging="grdSmsInfo_PageIndexChanging" OnRowDataBound="grdSmsInfo_RowDataBound">
                                    <Columns>

                                        <asp:TemplateField ItemStyle-Width="15%" ItemStyle-CssClass="showinindex">
                                            <HeaderTemplate>
                                                <table cellpadding="0" cellspacing="0" style="width: 100%">
                                                    <tr>
                                                        <td>
                                                            <asp:CheckBox ID="chbSelectAll" onclick="javascript:SelectAllCheckboxesSmsInfo(this);" runat="server" />
                                                        </td>
                                                    </tr>
                                                </table>
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <asp:CheckBox ID="chbDelete" CssClass="showinindex" runat="server" />
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:BoundField DataField="RowNumber" HeaderText="ردیف" SortExpression="RowNumber" />
                                        <asp:CheckBoxField DataField="IsShow" HeaderText="نمایش" />
                                        <asp:BoundField DataField="Title" HeaderText="عنوان" />
                                        <asp:TemplateField HeaderText="متن">
                                            <ItemTemplate>
                                                <asp:Label runat="server" ID="lblMainContent" Text='<%# Eval("MainContent")%>'></asp:Label>

                                                <asp:Literal ID="hfMainContent" Text='<%# Eval("MainContent")%>' runat="server" ></asp:Literal>


                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:BoundField DataField="CreatBy" HeaderText="کاربر" />
                                        <asp:BoundField DataField="CreatDate" HeaderText="تاریخ" />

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

                            </asp:Panel>
                                 </div>

                            <br />


                        </div>
                    </asp:Panel>
                    <div style="float: right; width: 117px;">
                        <div id="Div3" class="DivFieldSection" style="text-align: center !important;">
                            <asp:Button ID="btnshow" runat="server" Style="width: 80px; margin-top: 200px; float: none !important;" Text="ثبت>>" CssClass="Submit" OnClick="btnshow_Click" Visible="false" />
                        </div>
                    </div>
                    <asp:Panel ID="plctext" runat="server" GroupingText="متن ایمیل" Style="direction: rtl; float: right; width: 400px; text-align: center;">


                        <div class="Clear">
                            <div id="Div4" class="DivFieldSection" style="clear: both">
                                <div class="Label" style="color: #fff;width:auto !important;min-width:50px;">عنوان</div>
                                <asp:TextBox runat="server" Height="30px" ID="txtTitle" Style="font-family: Tahoma; border: 1px solid #000000;" ToolTip="" />
                                <asp:RequiredFieldValidator runat="server" ForeColor="Red" ValidationGroup="Save" ClientIDMode="Static" ID="vldRqTitle" Display="Dynamic" ControlToValidate="txtTitle" ErrorMessage="*"></asp:RequiredFieldValidator>


                            </div>
                        </div>
                        <div class="Clear">
                            <div id="Div4" class="DivFieldSection editor" style="clear: both">
                                <div class="Label" style="width: 360px; height: 400px; float: none !important; margin: 0 auto !important; color: #fff;">
                                    <%--<asp:TextBox ID="txtDescription" Rows="3" TextMode="MultiLine" Style="" CssClass="matnpm" runat="server"></asp:TextBox>--%>
                                     <dx:ASPxHtmlEditor ID="txtDescription" runat="server" RightToLeft="True" Width="500px">
                                          <SettingsImageUpload UploadImageFolder="~/upload/Menu/Large"  />
                                     </dx:ASPxHtmlEditor>
                                    <asp:RequiredFieldValidator runat="server" ForeColor="Red" ValidationGroup="Save" ClientIDMode="Static" ID="RequiredFieldValidator1" Display="Dynamic" ControlToValidate="txtDescription" ErrorMessage="متن  را وارد نمایید"></asp:RequiredFieldValidator>

                                </div>

                            </div>
                        </div>
                    </asp:Panel>
                </asp:Panel>


                <div style="margin-top:15px;float:right;width:100%;">
                    <div class="Clear">
                        <div class="divRight" style="width: 600px">
                            <div class="DivFieldSection">
                                <div class="Label" style="color: #fff;">نوع ارسال:</div>
                                <asp:RadioButtonList ID="rdSendType" RepeatColumns="2" RepeatLayout="Table" OnSelectedIndexChanged="rdSendType_SelectedIndexChanged"
                                    Width="500" runat="server" AutoPostBack="true">
                                    <asp:ListItem Text="تمامی کاربران" Selected="True" Value="1"></asp:ListItem>
                                    <asp:ListItem Text="انتخاب کاربر" Value="2"></asp:ListItem>
                                </asp:RadioButtonList>
                            </div>
                        </div>
                    </div>
                    <div class="Clear">
                        <div class="divRight" style="width: 600px">
                            <div class="DivFieldSection">
                                <div class="Label" style="color: #fff;">نوع کاربر:</div>
                                <asp:RadioButtonList ID="rdUser" RepeatColumns="2" RepeatLayout="Table" OnSelectedIndexChanged="rdUser_SelectedIndexChanged"
                                    Width="500" runat="server" AutoPostBack="true">
                                </asp:RadioButtonList>
                                <asp:RequiredFieldValidator runat="server" ID="rq" Display="Dynamic" ForeColor="Red" ValidationGroup="Save" ControlToValidate="rdUser" ErrorMessage="نوع کاربر انتخاب شود" InitialValue=""></asp:RequiredFieldValidator>

                            </div>
                        </div>
                    </div>
                    <br />


                </div>
                <br />
                <asp:Panel ID="pnlUser" runat="server" Visible="false" CssClass="userfield" GroupingText="کاربران">
                    <div>


                        <asp:Panel ID="plcUser" runat="server">

                            <asp:GridView ID="grdUser" runat="server" PagerStyle-CssClass="FooterGrid" AllowPaging="true" CssClass="table-data"
                                PagerSettings-Visible="false" Width="100%" HeaderStyle-CssClass="HeadGrid" AutoGenerateColumns="False"
                                OnPageIndexChanging="grdUser_PageIndexChanging">
                                <Columns>
                                    <asp:BoundField DataField="RowNumber" HeaderText="ردیف" SortExpression="RowNumber" />
                                    <asp:TemplateField ItemStyle-Width="15%" ItemStyle-CssClass="showinindex">
                                        <HeaderTemplate>
                                            <table cellpadding="0" cellspacing="0" style="width: 100%">
                                                <tr>
                                                    <td>
                                                        <asp:CheckBox ID="chbSelectAll" onclick="javascript:SelectAllCheckboxes(this);" runat="server" />
                                                    </td>
                                                </tr>
                                            </table>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <asp:CheckBox ID="chbDelete" CssClass="showinindex" Text="انتخاب کاربر" runat="server" />
                                            <asp:HiddenField ID="hfId" runat="server" Value='<%# Eval("Id") %>' />
                                            <asp:HiddenField ID="hfEmail" runat="server" Value='<%# Eval("Email") %>' />

                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:BoundField DataField="Name" HeaderText="نام" />
                                    <asp:BoundField DataField="Email" HeaderText="ایمیل" />
                                    <asp:BoundField DataField="createDate" HeaderText="تاریخ ثبت اطلاعات" />

                                </Columns>
                                <EmptyDataTemplate>
                                    تاکنون هیچ اطلاعاتی ثبت نشده است
                                </EmptyDataTemplate>
                                <HeaderStyle CssClass="HeadGrid" />
                                <PagerSettings Position="TopAndBottom" />
                            </asp:GridView>
                            <div class="footer-data">
                                <asp:PlaceHolder ID="PgUser" runat="server">
                                    <custom:Pager ID="custPagerUser" runat="server" OnPageChanged="custPagerUser_PageChanged" />
                                </asp:PlaceHolder>
                            </div>

                        </asp:Panel>
                    </div>

                </asp:Panel>

                <asp:Button ID="btnSubmit" runat="server" Text="ارسال" ValidationGroup="Save" CssClass="Submit" OnClick="btnSubmit_Click" />




            </ContentTemplate>
      
        </asp:UpdatePanel>

    </asp:Panel>
</asp:Content>

