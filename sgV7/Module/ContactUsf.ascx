<%@ Control Language="C#" AutoEventWireup="true" CodeFile="ContactUsf.ascx.cs" Inherits="Module_ContactUsf" %>

<script>
    function SuccessSubmit() {
        alert("ثبت با موفقیت انجام شد");
    }
</script>


<asp:Label ID="LblTitleModule" runat="server" Text="" ClientIDMode="Static" CssClass="LblTitleContactUs" >
    
</asp:Label>

<div class="menu_cont_Module">
    <div id="contactModule1">
        <div id="contactFrame">
            <div class="mdtitle">تماس با ما</div>
            <div class="contactModule col-md-6">
                <div class="txtContactModule">
                    <div>
                        <asp:TextBox ID="txtNameModule" runat="server" placeholder="نام" CssClass="co-txt"></asp:TextBox>
                    </div>
                    <div style="width: 10px; position: relative; float: left" class="star">
                        <asp:RequiredFieldValidator ID="vldRqLink0M" runat="server" ClientIDMode="Static" ControlToValidate="txtNameModule"
                            Display="Dynamic" ErrorMessage="*" ValidationGroup="SaveModule" ForeColor="Red">
                        </asp:RequiredFieldValidator>
                    </div>
                </div>
            </div>

            <div class="txtContactFamily col-md-6">
                <div>
                    <asp:TextBox ID="txtFamily" runat="server" placeholder="نام خانوادگی" CssClass="co-txt"></asp:TextBox>
                </div>
            </div>
            <div class="txtContactModule col-md-6">
                <div class="txtContactModule">
                    <div>
                        <asp:TextBox ID="txtEmailModule" runat="server" placeholder="ایمیل" CssClass="co-txt"></asp:TextBox>
                    </div>
                </div>
            </div>
            <div class="txtContactModule col-md-6">
                <div class="txtContactModule">
                    <div>
                        <asp:TextBox ID="txtTitleModule" runat="server" placeholder="عنوان" CssClass="co-txt"></asp:TextBox>
                    </div>
                    <div style="width: 10px; position: relative; float: left" class="star">
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator2M" runat="server" ClientIDMode="Static" ValidationGroup="SaveModule"
                            ControlToValidate="txtTitleModule" Display="Dynamic" ErrorMessage="*" ForeColor="Red">
                        </asp:RequiredFieldValidator>
                    </div>
                </div>
            </div>
            <div class="txtContactModule col-md-12">
                <div class="txtContactModule">
                    <div>
                        <asp:TextBox ID="txtContactModule" ClientIDMode="Static" runat="server" Rows="3" TextMode="MultiLine" class="txtContact co-txt" placeholder="متن" ></asp:TextBox>
                    </div>
                    <div style="width: 10px; position: relative; float: left" class="star">
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator3M" runat="server" ClientIDMode="Static" ValidationGroup="SaveModule"
                            ControlToValidate="txtContactModule" Display="Dynamic" ErrorMessage="*" ForeColor="Red"></asp:RequiredFieldValidator>
                    </div>
                </div>
            </div>
            <div class="txtContactModule col-md-12">
                <div class="txtContactModule">
                    <asp:Button ID="btnSendModule" ClientIDMode="Static" runat="server" Text="ارسال" class="btnSendModule" OnClick="btnSend_Click" ValidationGroup="SaveModule"
                        OnClientClick="this.disabled = true; this.value = 'ارسال...';" UseSubmitBehavior="false" />
                </div>
            </div>
        </div>
    </div>

</div>
