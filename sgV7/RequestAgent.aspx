<%@ Page Language="C#" AutoEventWireup="true" CodeFile="RequestAgent.aspx.cs" Inherits="RequestAgent" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <link href='<%=ResolveUrl("Themes/Public/Paging/RequestAgent.css")%>' rel="stylesheet" />
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder2" runat="Server">
    <div class="container RequestAgent-pg fullPage">
        <div class="col-md-12 col-sm-12 col-xs-12 main-RequestAgent noPad">
            <%--<asp:ScriptManager ID="ScriptManager1" runat="server">
            </asp:ScriptManager>--%>
            <div id="register" class="col-md-12 col-sm-12 col-xs-12">
                <div class="register col-md-12 col-sm-12 col-xs-12">
                    <h3 class="title-RequestAgent titr-pg">فرم درخواست نمایندگی</h3>
                </div>
                <div class="col-md-6 col-md-offset-3 col-sm-12 col-xs-12">
                    <div class="form-group">
                        <div class="registerField">نام:</div>
                        <div class="registerValue">
                            <asp:TextBox ID="txtName" runat="server" Font-Names="Tahoma" Width="250px"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator4" runat="server"
                                ControlToValidate="txtName" Display="Dynamic" ErrorMessage="*"
                                ForeColor="Red" ValidationGroup="Save1"></asp:RequiredFieldValidator>
                        </div>
                    </div>

                    <div class="form-group">
                        <div class="registerField">نام خانوادگی:</div>
                        <div class="registerValue">
                            <asp:TextBox ID="txtFamily" runat="server" Font-Names="Tahoma" Width="250px"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator5" runat="server"
                                ControlToValidate="txtFamily" Display="Dynamic" ErrorMessage="*"
                                ForeColor="Red" ValidationGroup="Save1"></asp:RequiredFieldValidator>

                        </div>
                    </div>
                    <div class="form-group">
                        <div class="registerField">زمینه فعالیت:</div>
                        <div class="registerValue">
                            <asp:TextBox ID="txtActiveType" runat="server" Font-Names="Tahoma" Width="250px"></asp:TextBox>

                        </div>
                    </div>
                    <div class="form-group">
                        <div class="registerField">ایمیل:</div>
                        <div class="registerValue">
                            <asp:TextBox ID="txtEmail" runat="server" Width="250px"></asp:TextBox>

                        </div>
                    </div>
                    <div class="form-group">
                        <div class="registerField">تلفن:</div>
                        <div class="registerValue">
                            <asp:TextBox ID="txtTell" runat="server" Font-Names="Tahoma"
                                Width="250px"></asp:TextBox>
                        </div>
                    </div>

                    <div class="form-group">
                        <div class="registerField">فکس:</div>
                        <div class="registerValue">
                            <asp:TextBox ID="txtFax" runat="server" Width="250px"></asp:TextBox>

                        </div>
                    </div>
                    <div class="form-group">
                        <div class="registerField">آدرس:</div>
                        <div class="registerValue">
                            <asp:TextBox ID="txtAddress" runat="server" Width="250px" Height="80px" TextMode="MultiLine"></asp:TextBox>
                        </div>
                    </div>
                    <div class="form-group">
                        <div class="registerField">توضیحات:</div>
                        <div class="registerValue">
                            <asp:TextBox ID="txtDescription" runat="server" Width="250px" Height="80px" TextMode="MultiLine"></asp:TextBox>
                        </div>
                    </div>
                    <div class="form-group text-center">
                        <div class="registerField"></div>
                        <div class="registerValue">
                            <asp:Button ID="btnSubmit" runat="server" Text="تایید"
                                ValidationGroup="Save1" CssClass="btn btn-success" OnClick="btnSubmit_Click" />
                            <asp:Label ID="lblMassage" runat="server" Visible="false"></asp:Label>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>
</asp:Content>
