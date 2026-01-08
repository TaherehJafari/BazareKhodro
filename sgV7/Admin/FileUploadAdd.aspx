<%@ Page Language="C#" AutoEventWireup="true" CodeFile="FileUploadAdd.aspx.cs" Inherits="Admin_FileUpload" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <link href="../Themes/Admintheme/Styles/Grid.css" rel="stylesheet" />
    <script src="../Themes/Admintheme/Js/jquery.min.js"></script>
    <script src="../Themes/Admintheme/Js/jquery.blockUI.js"></script>
    <title></title>

    <script type="text/javascript">
        function SuccessSubmit() {
            window.top.window.RefreshPage();
        }

        function fail(Msg) {
            success(Msg);
        }
    </script>
</head>
<body>
    <form id="form1" runat="server">
        <asp:ScriptManager ID="ScriptManager1" runat="server">
        </asp:ScriptManager>
        <asp:UpdatePanel ID="UpdatePanel" runat="server" UpdateMode="Conditional">
            <ContentTemplate>
                <asp:HiddenField ID="hfImagename" runat="server" />
                <asp:HiddenField ID="hfDefaultImage" runat="server" />
                <div class="DivFieldsContainerSection">
                    <div class="Clear">
                        <div class="divRight" style="width: 600px">
                            <div class="DivFieldSection">
                                <div class="Label">نوع اطلاعات</div>
                                <asp:RadioButtonList ID="rbType" runat="server" OnSelectedIndexChanged="rbType_SelectedIndexChanged" AutoPostBack="True">
                                    <asp:ListItem Text="آپلود فایل" Value="1"></asp:ListItem>
                                    <asp:ListItem Text="آدرس فایل" Value="2"></asp:ListItem>
                                </asp:RadioButtonList>
                                <asp:RequiredFieldValidator runat="server" ForeColor="Red" ClientIDMode="Static" ID="RFV1" ValidationGroup="vgFileUpload" Display="Dynamic" ControlToValidate="rbType" ErrorMessage="*"></asp:RequiredFieldValidator>
                            </div>
                        </div>
                    </div>
                    <div class="Clear" runat="server" id="divFilm" visible="false">
                        <div class="divRight" style="width: 600px">
                            <div class="DivFieldSection">
                                <div class="Label">آپلود فایل</div>
                                <asp:FileUpload ID="ftpFilm" runat="server" />
                            </div>
                        </div>
                    </div>
                    <div class="Clear" runat="server" id="divGetAddress" visible="false">
                        <div class="divRight" style="width: 600px">
                            <div class="DivFieldSection">
                                <div class="Label">آدرس فایل</div>
                                <asp:TextBox ID="txtGetAddress" TextMode="MultiLine" Columns="50" runat="server"></asp:TextBox>
                            </div>
                        </div>
                    </div>
                    <div class="Clear">
                        <div class="divRight" style="width: 600px">
                            <div class="DivFieldSection">
                                <div class="Label">نام فایل</div>
                                <asp:TextBox runat="server" ID="txtTitle" Width="400px" Style="font-family: Tahoma; border: 1px solid #000000;" ToolTip="" />
                                <asp:RequiredFieldValidator runat="server" ForeColor="Red" ClientIDMode="Static" ID="vldRqTitle" Display="Dynamic" ValidationGroup="vgFileUpload" ControlToValidate="txtTitle" ErrorMessage="*"></asp:RequiredFieldValidator>
                            </div>
                        </div>
                    </div>
                    <div class="Clear">
                        <div class="divRight" style="width: 600px">
                            <div class="DivFieldSection">
                                <div class="Label">توضیحات فایل</div>
                                <asp:TextBox runat="server" ID="txtDescription" TextMode="MultiLine" Width="400px" Style="font-family: Tahoma; border: 1px solid #000000;" ToolTip="" />
                            </div>
                        </div>
                    </div>
                    <div id="Show" runat="server" class="Clear">
                        <div class="divRight" style="width: 600px">
                            <div class="DivFieldSection">
                                <div id="txtShow" runat="server" class="Label">دانلود فایل </div>
                                <asp:CheckBox ID="chbDownload" runat="server" />
                            </div>
                        </div>
                    </div>
                    <div id="Div1" runat="server" class="Clear">
                        <div class="divRight" style="width: 600px">
                            <div class="DivFieldSection">
                                <div id="Div2" runat="server" class="Label">فایل رایگان </div>
                                <asp:CheckBox ID="chbFree" runat="server" />
                            </div>
                        </div>
                    </div>
                    <div id="Div9" runat="server" class="Clear">
                        <div class="divRight" style="width: 600px">
                            <div class="DivFieldSection">
                                <div id="DivVideo" runat="server" class="Label">فایل از نوع ویدیو </div>
                                <asp:CheckBox ID="chbVideo" runat="server" />
                            </div>
                        </div>
                    </div>
                    <div id="Div4" runat="server" class="Clear">
                        <div class="divRight" style="width: 600px">
                            <div class="DivFieldSection">
                                <div id="DivDefault" runat="server" class="Label">نمایش بعنوان پیش فرض </div>
                                <asp:CheckBox ID="chbDefault" runat="server" />
                            </div>
                        </div>
                    </div>
                    <div id="Div5" runat="server" class="Clear">
                        <div class="divRight" style="width: 600px">
                            <div class="DivFieldSection">
                                <div id="Div6" runat="server" class="Label">تصویر پیش فرض </div>
                                <asp:FileUpload ID="flDefaultImage" runat="server" />
                            </div>
                        </div>
                    </div>
                    <asp:HiddenField ID="chbSelectValue" runat="server" />
                    <asp:Repeater ID="rpParent" runat="server" OnItemDataBound="rpParent_ItemDataBound">
                        <ItemTemplate>
                            <div class="Clear" id="Parent" style="background-color: #669966  !important; margin-top: 10px">
                                <div class="divRight" style="width: 600px">
                                    <div class="DivFieldSection">
                                        <div class="Label" style="font-size: 14pt; color: white"><%#Eval("Title")%></div>
                                    </div>
                                </div>
                            </div>
                            <div class="Clear" id="Chield" style="background-color: #EEF4F4 !important;">
                                <div class="divRight" style="width: 100%">
                                    <div class="DivFieldSection">
                                        <asp:Repeater ID="rpPChield" runat="server" OnItemDataBound="rpPChield_ItemDataBound">
                                            <ItemTemplate>
                                                <div class="Clear" style="border-bottom-width: medium; border-bottom-style: ridge; margin-top: 10px; padding-bottom: 10px" runat="server" id="dvMain" visible="false">
                                                    <div class="divRight" style="width: 600px">
                                                        <div class="DivFieldSection">
                                                            <asp:HiddenField ID="hfId" Value='<%#Eval("Id")%>' runat="server" />
                                                            <asp:HiddenField ID="hfType" Value='<%#Eval("Type")%>' runat="server" />
                                                            <asp:Label ID="Label1" runat="server" Style="color: #43778f; width: 120px; float: right; font-size: 12pt; font-weight: bold;"
                                                                Text='<%# Container.ItemIndex + 1 +")"+Eval("Title")%>'></asp:Label>
                                                        </div>
                                                    </div>
                                                    <div class="Clear" id="Value">
                                                        <asp:Repeater ID="rpValue" runat="server" OnItemDataBound="rpValue_ItemDataBound">
                                                            <ItemTemplate>
                                                                <asp:HiddenField ID="hfIdDetail" Value='<%#Eval("Id")%>' runat="server" />
                                                                <asp:CheckBox ID="chbSelect" Checked='<%#Eval("FileUploadId").ToString()==""?false:true%>' runat="server" />
                                                                <asp:Label ID="Label1" runat="server" Text='<%#Eval("ValueName")%>'></asp:Label>
                                                                <br />
                                                            </ItemTemplate>
                                                        </asp:Repeater>
                                                    </div>
                                                </div>
                                            </ItemTemplate>
                                        </asp:Repeater>
                                    </div>
                                </div>
                            </div>
                        </ItemTemplate>
                    </asp:Repeater>
                    <br />
                    <br />
                    <div id="Div3" class="DivFieldSection">
                        <asp:Button ID="btnSubmit" runat="server" Text="ثبت" CssClass="Submit" ValidationGroup="vgFileUpload" OnClick="btnSubmit_Click" />
                    </div>
            </ContentTemplate>
            <Triggers>
                <asp:PostBackTrigger ControlID="btnSubmit" />
            </Triggers>
        </asp:UpdatePanel>
    </form>
</body>
</html>
