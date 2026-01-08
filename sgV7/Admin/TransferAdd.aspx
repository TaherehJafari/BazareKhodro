<%@ Page Language="C#" AutoEventWireup="true" CodeFile="TransferAdd.aspx.cs" Inherits="Admin_TransferAdd" %>


<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <link href="../Themes/Admintheme/Styles/Grid.css" rel="stylesheet" />
    <script src="../Themes/Admintheme/Js/jquery.min.js"></script>
    <script src="../Themes/Admintheme/Js/jquery.blockUI.js"></script>
    <title></title>

    
</head>
<body>
    <form id="form1" runat="server">
       
        <script type="text/javascript">

            $(document).ready(function () {
                if ($('#<%=chPriceIsDefine.ClientID %>').is(':checked')) {
                $('#<%=dvPrice.ClientID %>').show();
                $('#<%=dvPriceDesc.ClientID %>').hide();
            }
            else {
                $('#<%=dvPrice.ClientID %>').hide();
                $('#<%=dvPriceDesc.ClientID %>').show();
            }
        });
            function CheckPrice() {

            if ($('#<%=chPriceIsDefine.ClientID %>').is(':checked')) {
                       $('#<%=dvPrice.ClientID %>').show();
                       $('#<%=dvPriceDesc.ClientID %>').hide();
                   }
                   else {
                       $('#<%=dvPrice.ClientID %>').hide();
                       $('#<%=dvPriceDesc.ClientID %>').show();
                   }
               }

               function SuccessSubmit() {
                   window.top.window.RefreshPage();
               }

               function fail(Msg) {
                   success(Msg);
               }
    </script>
        <asp:ScriptManager ID="ScriptManager1" runat="server">
        </asp:ScriptManager>
        <asp:UpdatePanel ID="UpdatePanel" runat="server" UpdateMode="Conditional">
            <ContentTemplate>
                <asp:HiddenField ID="hfImagename" runat="server" />

                <div class="DivFieldsContainerSection">
                    <div class="Clear">
                        <div class="divRight" style="width: 600px">
                            <div class="DivFieldSection">
                                <div class="Label">عنوان</div>
                                <asp:TextBox runat="server" ID="txtTitle" Width="400px" Style="font-family: Tahoma; border: 1px solid #000000;" ToolTip="" />
                                <asp:RequiredFieldValidator runat="server" ForeColor="Red" ClientIDMode="Static" ID="vldRqTitle" Display="Dynamic" ControlToValidate="txtTitle" ErrorMessage="*"></asp:RequiredFieldValidator>
                            </div>
                        </div>
                    </div>
                    <br />
                    <div class="DivFieldSection">

                        <div class="divRight" style="width: 600px">
                            <div class="DivFieldSection">
                                <div class="Label">توضیحات: </div> 
                                <asp:TextBox runat="server" ID="txtDescription" Width="400px"  Style="font-family: Tahoma; border: 1px solid #000000;" TextMode="MultiLine"></asp:TextBox>
                                
                            </div>
                        </div>
                    </div>
                   
                    <br>
                    <br>
                    <br></br>
                    <br />
                    <div class="Clear">
                        <div class="divRight" style="width: 200px">
                            <div class="DivFieldSection">
                                <div class="Label">
                                    قیمت مشخص</div>
                                <asp:CheckBox ID="chPriceIsDefine" runat="server" Checked="true" OnClick="CheckPrice();" />
                            </div>
                        </div>
                        <br />
                        <div id="dvPrice" runat="server" class="divRight" style="width: 600px">
                            <div class="DivFieldSection">
                                <div class="Label">
                                    قیمت</div>
                                <asp:TextBox ID="txtPrice" runat="server" Style="font-family: Tahoma; border: 1px solid #000000;" Text="0" ToolTip="" Width="400px" />
                                <%--<asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ClientIDMode="Static" ControlToValidate="txtPrice" Display="Dynamic" ErrorMessage="*" ForeColor="Red"></asp:RequiredFieldValidator>
                               --%>
                                <%--<asp:RegularExpressionValidator ID="RegularExpressionValidator1" runat="server" ControlToValidate="txtPrice" Display="Dynamic" ErrorMessage="لطفا عدد وارد نمایید" ForeColor="Red" ValidationExpression="^\d{1,100}"> </asp:RegularExpressionValidator>
                           --%> </div>
                        </div>
                        <div id="dvPriceDesc" runat="server" class="divRight" style="width: 600px">
                            <div class="DivFieldSection">
                                <div class="Label">
                                    متن قیمت</div>
                                <asp:TextBox ID="txtPriceDesc" runat="server" Style="font-family: Tahoma; border: 1px solid #000000;" ToolTip="" Width="400px" />
                                <%-- <asp:RequiredFieldValidator ID="rq" runat="server" ClientIDMode="Static" ControlToValidate="txtPriceDESC" Display="Dynamic" ErrorMessage="*" ForeColor="Red"></asp:RequiredFieldValidator>
                          --%>
                            </div>
                        </div>
                    </div>
                    <br />
                    <div class="Clear">
                        <div class="divRight" style="width: 200px">
                            <div class="DivFieldSection">
                                <div class="Label">
                                    نمایش</div>
                                <asp:CheckBox ID="ChbIsShow" runat="server" Checked="true" />
                            </div>
                        </div>
                    </div>
                    <br />
                    <br />
                    <div class="Clear">
                        <div class="divRight" style="width: 600px">
                            <div class="DivFieldSection">
                                <div class="Label">
                                    عکس:
                                </div>
                                <asp:FileUpload ID="FileUpload" runat="server" />
                                <asp:Image ID="ProductImage" runat="server" Visible="false" />
                            </div>
                        </div>
                        <div class="DivFieldSection" style="direction: rtl">
                            سایز عکس عرض:
                            <asp:Label ID="lblSizeImageW" runat="server" Style="direction: rtl" Text="300"></asp:Label>
                            px طول:
                            <asp:Label ID="lblSizeImageH" runat="server" Style="direction: rtl" Text="160"></asp:Label>
                            px باشد
                            <asp:HiddenField ID="lblSizeImageSmall" runat="server" Value="50*50" />
                        </div>
                    </div>
                    <br />
                    
                    <div id="Div3" class="DivFieldSection">
                        <asp:Button ID="btnSubmit" runat="server" CssClass="Submit" OnClick="btnSubmit_Click" Text="ثبت" />
                    </div>
                    <br>
                    
                    </br>
                    </br>
                    </br>
                    </br>
                    </br>
                    </br>
                                      
                                       
                                                
            </ContentTemplate>
            <Triggers>
                <asp:PostBackTrigger ControlID="btnSubmit" />
                
            </Triggers>
        </asp:UpdatePanel>

    </form>
</body>
</html>
