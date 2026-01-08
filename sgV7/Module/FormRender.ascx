<%@ Control Language="C#" AutoEventWireup="true" CodeFile="FormRender.ascx.cs" Inherits="Module_FormRender" %>


<asp:ScriptManager ID="ScriptManager1" runat="server" />
<asp:UpdatePanel ID="updatePanelList" runat="server" UpdateMode="Conditional">

    <ContentTemplate>
        <asp:UpdateProgress ID="updateProgress" runat="server">
            <ProgressTemplate>
                <div class="divWaiting2" id="divWaiting">
                    <div class="loadmtn">
                        <asp:Image ID="imgWait" Width="65px" Height="65px" runat="server"
                            ImageAlign="Middle" ImageUrl="~/Themes/Public/shop/Images/ajax-loader.gif" />

                    </div>
                </div>
            </ProgressTemplate>
        </asp:UpdateProgress>
        <asp:HiddenField ID="hfFormId" runat="server" Visible="false" />

        <div class="Clear dvForm" id="dvForm" runat="server">
            <p class="formtiitle">
                <asp:Label runat="server" ID="lbltitle"></asp:Label>
            </p>

            <asp:Label ID="dvDescription" runat="server" Text=""></asp:Label>

            <asp:Repeater ID="rpParent" runat="server" OnItemDataBound="rpParent_ItemDataBound">
                <ItemTemplate>

                    <div class="Clear" id="Parent">
                        <div class="divRight">
                            <div class="DivFieldSection">
                                <div class="Label" style="font-size: 14pt; color: white">
                                    <p class="formtitlet">
                                        <span>
                                            <%#Eval("Title")%>
                                        </span>
                                    </p>
                                </div>
                            </div>
                        </div>
                    </div>

                    <div class="Clear" id="Chield">
                        <div class="divRight" style="width: 100%">

                            <div class="DivFieldSection">
                                <asp:Repeater ID="rpPChield" runat="server" OnItemDataBound="rpPChield_ItemDataBound">
                                    <ItemTemplate>

                                        <div class="Clear formitem" style="border-bottom-width: medium; padding: 5px 0; float: right; direction: rtl;" runat="server" id="dvMain" visible="false">
                                            <div class="divRight">
                                                <div class="DivFieldSection formrow">
                                                    <asp:HiddenField ID="hfId" Value='<%#Eval("Id")%>' runat="server" />
                                                    <asp:HiddenField ID="hfType" Value='<%#Eval("Type")%>' runat="server" />
                                                    <asp:CheckBox ID="chbValue" Visible='<%# Eval("Type").ToString()=="2"%>' Checked='<%#Eval("ChbValue").ToString()==""?false:Eval("ChbValue")%>' runat="server" CssClass="chekbx" />
                                                    <asp:Label ID="Label1" runat="server" Style="margin-left: 5px; float: right; font-size: 13px; margin-top: 0px;"
                                                        Text='<%# Eval("Title")%>'></asp:Label>

                                                    <asp:TextBox ID="txtValue" Visible="false" runat="server" CssClass="formtxt"></asp:TextBox>

                                                    <div class="fileup">
                                                        <asp:FileUpload runat="server" ID="flpForm" Visible='<%# Eval("Type").ToString()=="4"%>' ClientIDMode="Static" />
                                                    </div>

                                                    <asp:HiddenField runat="server" ID="hfDrpDependence" Value='<%#Eval("Dependency")%>' />
                                                    <div class="selection">

                                                        <asp:DropDownList runat="server" ID="drpValue" CssClass="formdrop" Visible="false"></asp:DropDownList>

                                                    </div>
                                                    <asp:RequiredFieldValidator ValidationGroup="confirmForm" runat="server" ID="rqDropDown"
                                                        ErrorMessage="*" Display="Dynamic" ForeColor="Red" ControlToValidate="drpValue" InitialValue=""></asp:RequiredFieldValidator>


                                                    <%--Text='<%#Eval("TextValue")%>'--%>
                                                    <asp:RequiredFieldValidator runat="server" ID="rqtxtValue" ControlToValidate="txtValue" ValidationGroup="confirmForm"
                                                        ErrorMessage="*" Display="Dynamic" ForeColor="Red"></asp:RequiredFieldValidator>

                                                    <asp:RegularExpressionValidator ValidationGroup="confirmForm" ID="rqmob" runat="server" ControlToValidate="txtValue" CssClass="formerror"
                                                        ErrorMessage="تلفن همراه وارد شده صحیح نیست" ValidationExpression="^\d{11}"> </asp:RegularExpressionValidator>

                                                    <asp:RegularExpressionValidator ValidationGroup="confirmForm" runat="server" ID="rqEmail" ForeColor="Red" Display="Dynamic"
                                                        ControlToValidate="txtValue" ErrorMessage="فرمت ایمیل صحیح نیست" ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*"></asp:RegularExpressionValidator>

                                                    <asp:RegularExpressionValidator ValidationGroup="confirmForm" ID="rqNumber" runat="server" ControlToValidate="txtValue" CssClass="formerror"
                                                        ErrorMessage="عدد وارد شود" ValidationExpression="^\d{1,200}"> </asp:RegularExpressionValidator>


                                                </div>
                                            </div>
                                            <%--<div class="Clear" id="Value" runat="server">
                                            --%>
                                            <%-- <asp:RequiredFieldValidator runat="server" ID="rqDropDown" ControlToValidate='<%#"drpValue_"+Eval("Id")%>' InitialValue="" ID1='<%#"drpValue_"+Eval("Id")%>' Dependency='<%#Eval("Dependency")%>'
                                         ErrorMessage="*" Visible='<%#Eval("RequiredField").ToString()==""?false:Eval("RequiredField")%>' Display="Dynamic" ForeColor="Red"></asp:RequiredFieldValidator>--%>

                                            <%-- <div class="Clear" id="Value">
                                    <asp:Repeater ID="rpValue" runat="server" OnItemDataBound="rpValue_ItemDataBound">
                                        <ItemTemplate>
                                            <asp:HiddenField ID="hfIdDetail" Value='<%#Eval("Id")%>' runat="server" />

                                            <asp:CheckBox ID="chbSelect" onclick="visibleCount(this.id);" Checked='<%#Eval("PDId").ToString()==""?false:true%>' runat="server" />
                                            <asp:Label ID="Label1" runat="server" Text='<%#Eval("ValueName")%>'></asp:Label>
                                            <asp:TextBox ID="txtPrice" Style='<%#Eval("PDId").ToString()==""?"display:none": "display:Inline"   %>' PlaceHolder='<%#  " قیمت به "+lblPrice.Text %>' CssClass="Pric prlable" Text='<%#Eval("Price")%>' onkeyup="this.value=price(this.value);" runat="server"></asp:TextBox>

                                            <asp:TextBox ID="txtcount" PlaceHolder="تعداد " Style='<%#Eval("PDId").ToString()==""?"display:none": "display:Inline"   %>' Text='<%#Eval("Count")%>' runat="server"></asp:TextBox>
                                            <asp:CompareValidator runat="server" Operator="DataTypeCheck" Type="Integer" Style="color: red" ID="CompareValidator2"
                                                ControlToValidate="txtcount" ErrorMessage="فقط عدد وارد کنید" />
                                            <br />

                                        </ItemTemplate>
                                    </asp:Repeater>
                                </div>--%>
                                        </div>


                                    </ItemTemplate>
                                </asp:Repeater>
                            </div>
                        </div>
                    </div>


                </ItemTemplate>
            </asp:Repeater>

            <div class="formbtn" style="float: right; width: 100%;">
                <p class="btnfdiv">
                    <asp:Button runat="server" ID="Confirm" ValidationGroup="confirmForm" Text="ثبت" OnClick="Confirm_Click" CssClass="sendbtn" />
                </p>
                <%--<asp:ImageButton ID="btnRefresh" OnClick="btnRefresh_Click" Style="display: none" runat="server" />--%>
            </div>
        </div>
    </ContentTemplate>
    <Triggers>
        <asp:PostBackTrigger ControlID="Confirm" />
    </Triggers>
</asp:UpdatePanel>
<asp:Label runat="server" ID="lblmsg" CssClass="FrmMsg" ForeColor="red" Style="float: right; direction: rtl;"></asp:Label>
<script src="../Themes/Admintheme/Module/jquery-1.9.1.min.js"></script>
<script type="text/javascript">
    $(document).ready(function () {
        // function scrollToForm() {
        if ($('.FrmMsg').text() != '') {
            var fooOffset = $('.dvForm').offset(),
            destination = fooOffset.top;
            $(document).scrollTop(destination);
        }
        //}
    });
    //function Confirmmsg(Msg) {
    //    alert(Msg);
    //}
</script>

