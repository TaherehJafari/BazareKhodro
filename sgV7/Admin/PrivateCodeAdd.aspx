<%@ Page Language="C#" AutoEventWireup="true" CodeFile="PrivateCodeAdd.aspx.cs" Inherits="Admin_PrivateCodeAdd" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">


<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <link href="../Themes/Admintheme/Styles/Grid.css" rel="stylesheet" type="text/css" />

    <script src="../Themes/Admintheme/Js/jquery.min.js"></script>
    <title></title>

    <script type="text/javascript">
        function SuccessSubmit() {
            window.top.window.RefreshPage();
        }
        function ShowAlert(Msg) {
            alert(Msg);
            window.top.window.RefreshPage();

        }
        function fail(Msg) {
            alert(Msg);
        }
    </script>
</head>
<body>
    <form id="form1" runat="server">
        <%--<asp:ScriptManager ID="ScriptManager1" runat="server">
        </asp:ScriptManager>
        <asp:UpdatePanel ID="UpdatePanel" runat="server" UpdateMode="Conditional">
            <ContentTemplate>--%>
                <asp:HiddenField ID="hfImagename" runat="server" />
                <div class="DivFieldsContainerSection">

                    <div class="Clear">
                        <div class="divRight" style="width: 600px">
                            <div class="DivFieldSection">
                                <div class="Label">اضافه کردن کد به صورت</div>
                                <asp:RadioButtonList ID="RdType" runat="server" RepeatDirection="Horizontal" RepeatLayout="Table" AutoPostBack="true" OnSelectedIndexChanged="RdType_SelectedIndexChanged">
                                    <asp:ListItem Value="1" Selected="True" Text="دستی"></asp:ListItem>
                                    <asp:ListItem Value="2" Text="داینامیک"></asp:ListItem>
                                    <asp:ListItem Value="3" Text="فایل اکسل"></asp:ListItem>

                                </asp:RadioButtonList>
                            </div>
                        </div>
                    </div>


                    <asp:PlaceHolder ID="plcDynamic" Visible="false" runat="server">
                        <div class="Clear">
                            <div class="divRight" style="width: 600px">
                                <div class="DivFieldSection">
                                    <div class="Label"></div>
                                    <asp:RadioButtonList ID="rbType" RepeatDirection="Horizontal" RepeatLayout="Table" runat="server">
                                        <asp:ListItem Value="1" Text="به صورت اعداد" Selected="True" ></asp:ListItem>
                                        <asp:ListItem Value="2" Text="به صورت اعداد و حروف"></asp:ListItem>
                                    </asp:RadioButtonList>

                                </div>
                            </div>
                        </div>

                        <br />
                        <div class="Clear">
                            <div class="divRight" style="width: 600px">
                                <div class="DivFieldSection">
                                    <div class="Label">تعداد</div>
                                    <asp:TextBox runat="server" ID="txtCount" Style="font-family: Tahoma; border: 1px solid #000000;" ToolTip="" />

                                </div>
                            </div>
                        </div>
                        <br />
                        <div class="Clear">
                            <div class="divRight" style="width: 600px">
                                <div class="DivFieldSection">
                                    <div class="Label">تعداد ارقام</div>
                                    <asp:TextBox runat="server" ID="txtCountChar" Text="6" Style="font-family: Tahoma; border: 1px solid #000000;" ToolTip="" />

                                </div>
                            </div>
                        </div>
                        <br />

                        <div id="Div3" class="DivFieldSection">
                            <asp:Button ID="btninsert" runat="server" Text="نمایش" CssClass="Submit" OnClick="btninsert_Click" />

                        </div>

                    </asp:PlaceHolder>

                    <asp:PlaceHolder ID="plcUploadFile" runat="server" Visible="false" >

                        <div class="Clear">
                            <div class="divRight" style="width: 600px">
                                <div class="DivFieldSection">
                                    </br>
                                    <div class="Label">                                        
                                        فایل را وارد کنید
                                    </div>
                                    <asp:FileUpload runat="server" ID="flpData" />
                                     <asp:Button ID="btnExcelToData" runat="server" Text="نمایش" CssClass="Submit" OnClick="btnExcelToData_Click" />
                                    </br>
                                    <asp:Label runat="server" ID="lb_errorUpload" ForeColor="Red" Visible="false"/>
                                   
                                </div>
                            </div>
                        </div>
                        
                        <br />
                        <%-- <div id="Div3" class="DivFieldSection">
                           
                         </div>--%>
                    </asp:PlaceHolder>
                    <asp:PlaceHolder ID="plcStatic" runat="server">

                        <div class="Clear">
                            <div class="divRight" style="width: 600px">
                                <div class="DivFieldSection">
                                    </br>
                                    <div >
                                        
                                        کد(هر کد  بوسیله کلید Enterدر یک خط وارد شود)
                                    </div>
                                    <asp:TextBox runat="server" ID="txtCode" TextMode="MultiLine" Width="400px" Style="font-family: Tahoma; border: 1px solid #000000;" ToolTip="" />

                                </div>
                            </div>
                        </div>


                        <br />
                    </asp:PlaceHolder>


                    <div id="Div3" class="DivFieldSection">
                        <asp:Button ID="btnSubmit" runat="server" Text="ثبت" CssClass="Submit" OnClick="btnSubmit_Click" />
                    </div>
           <%-- </ContentTemplate>
            <Triggers>
                <asp:PostBackTrigger ControlID="btnSubmit" />
                <asp:PostBackTrigger ControlID="btnExcelToData"  />
            </Triggers>
        </asp:UpdatePanel>--%>
    </form>
</body>
</html>
