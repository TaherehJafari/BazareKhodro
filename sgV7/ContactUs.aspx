<%@ Page Title="" Language="C#" AutoEventWireup="true"  CodeFile="ContactUs.aspx.cs" Inherits="ContactUs" %>

<%@ Register Src="~/Module/Info.ascx" TagName="Info" TagPrefix="Info" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <link href="../Themes/Editor/css/Editor.css" rel="stylesheet" />
    <script type="text/javascript">
        function SuccessSubmit(Msg) {
            alert(Msg);
        }
    </script>
   <link href='<%=ResolveUrl("Themes/Public/Paging/ContactUs.css")%>' rel="stylesheet" />
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder2" runat="Server">
    <div id="ContactUs" class="ContactUs-pg container fullPage">
        <div id="LoadPageIframe" class="ContactUs col-md-12 col-sm-12 col-xs-12 noPad">
            <div class="col-md-12 col-sm-12 col-xs-12 noPad cnt-display">
                <h3 class="title-ContactUs titr-pg"><%=Resources.Resource.ContactUs %></h3>
            </div>
            <asp:Label ID="LblTitle" runat="server" Text="" ClientIDMode="Static" CssClass="col-md-12 col-sm-12 col-xs-12" ClientID="LblTitle">
                <Info:Info runat="server" ID="Info2" PublicId="10" />
            </asp:Label>
            <div id="contact" class="col-md-12 col-sm-12 col-xs-12">
                <div id="contactFrame" class="form-horizontal">
                    <div class="form-group">
                        <div class="col-sm-6 col-md-offset-3">
                            <asp:TextBox ID="txtName" runat="server" CssClass="form-control" placeholder="<%$Resources:Resource, Name %>" ></asp:TextBox>
                            <asp:RequiredFieldValidator ID="vldRqLink0" runat="server" ValidationGroup="SaveContactUs"  ClientIDMode="Static" ControlToValidate="txtName"
                                Display="Dynamic" ErrorMessage="*" ForeColor="Red" style="position: absolute;top: 7px;">
                            </asp:RequiredFieldValidator>
                        </div>
                    </div>
                    <div class="form-group">
                        <div class="col-sm-6 col-md-offset-3">
                            <asp:TextBox ID="txtFamily" runat="server" CssClass="form-control" placeholder="<%$Resources:Resource, LastName %>" ></asp:TextBox>
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator4" ValidationGroup="SaveContactUs"  runat="server" ClientIDMode="Static"
                                ControlToValidate="txtFamily" Display="Dynamic" ErrorMessage="*" ForeColor="Red" style="position: absolute;top: 7px;"></asp:RequiredFieldValidator>
                        </div>
                    </div>
                    <%--   <div class="form-group">
                     <div class="col-sm-6 col-md-offset-3">
                            <div runat="server" id="dvSection">
                                <asp:DropDownList ID="drpTitle" runat="server" CssClass="form-control"></asp:DropDownList>
                            </div>
                        </div>
                    </div>--%>
                    <div class="form-group">
                        <div class="col-sm-6 col-md-offset-3">
                            <asp:TextBox ID="txtEmail" runat="server" CssClass="form-control" placeholder="<%$Resources:Resource, Email %>" ></asp:TextBox>
                        </div>
                    </div>
                    <div class="form-group">
                        <div class="col-sm-6 col-md-offset-3">
                            <asp:TextBox ID="txtMobile" runat="server" CssClass="form-control" placeholder="<%$Resources:Resource, Mobile %>" ></asp:TextBox>
                        </div>
                    </div>

                    <div class="form-group">
                        <div class="col-sm-6 col-md-offset-3">
                            <asp:FileUpload ID="FileUpload" runat="server" CssClass="form-control" />
                        </div>
                    </div>
                    <div class="form-group">
                        <div class="col-sm-6 col-md-offset-3">
                            <asp:TextBox ID="txtTitle" runat="server" CssClass="form-control" placeholder="<%$Resources:Resource, Subject %>" ></asp:TextBox>
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator1" ValidationGroup="SaveContactUs"  runat="server" ClientIDMode="Static"
                                ControlToValidate="txtTitle" Display="Dynamic" ErrorMessage="*" ForeColor="Red" style="position: absolute;top: 7px;"></asp:RequiredFieldValidator>
                        </div>
                    </div>
                    <div class="form-group">
                        <div class="col-sm-6 col-md-offset-3">
                            <asp:TextBox ID="txtContact" ClientIDMode="Static" runat="server" Rows="3" TextMode="MultiLine" CssClass="form-control" class="txtContact" placeholder="<%$Resources:Resource, Text %>"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator2" ValidationGroup="SaveContactUs"  runat="server" ClientIDMode="Static"
                                ControlToValidate="txtContact" Display="Dynamic" ErrorMessage="*" ForeColor="Red" style="position: absolute;top: 7px;"></asp:RequiredFieldValidator>
                        </div>
                    </div>
                    <div class="form-group">
                        <div class="col-sm-6 col-md-offset-3">
                            <asp:Button ID="btnSend" CssClass="btn btn-primary center-block" ClientIDMode="Static" runat="server"  ValidationGroup="SaveContactUs" Text="<%$Resources:Resource, Save %>" class="btnSendModule" OnClick="btnSend_Click" 
                            />
                        </div>
                    </div>
                </div>
            </div>
         
        </div>
    </div>
</asp:Content>


