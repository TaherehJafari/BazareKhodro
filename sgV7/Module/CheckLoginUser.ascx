<%@ Control Language="C#" AutoEventWireup="true" CodeFile="CheckLoginUser.ascx.cs" Inherits="Module_CheckLoginUser" %>

<%@ Register Src="~/Module/Login.ascx" TagName="login" TagPrefix="NN" %>
<%@ Register Src="~/Module/Registration.ascx" TagPrefix="NN" TagName="Registration" %>
<%@ Register Src="~/Module/Info.ascx" TagPrefix="uc1" TagName="Info" %>


<%@ Register Src="Registration.ascx" TagName="registration" TagPrefix="uc1" %>


<link href='<%= ResolveUrl("/Themes/Public/shop/css/domtab-detail.css")%>' rel="stylesheet" />
<link href='<%=ResolveUrl("/Themes/Public/Paging/login.css")%>' rel="stylesheet" />
<style>
    .registerField{
        min-width: 12%;
    }
    .registerValue1{
        width:77%;
       display: inline-block;
    }
    .registerValue1 > input{
        width:100%;
    }
    .form-build, .main {
        padding: 5px;
    }

    @media (max-width: 767px) {
        .mt-30 {
            top: 50%;
        }

        .seprate-L {
            border-left: 0px solid;
            border-bottom: 2px solid #ccc;
            margin-bottom: 5px;
        }

        .logModal .modal-dialog {
            width: auto !important;
        }
    }

    @media (min-width: 768px) {
        .logModal .modal-dialog {
            width: 600px !important;
        }
    }
</style>
<script type="text/javascript">
   <%-- $(document).ready(function () {



        $('#gridSystemModal').on('hidden.bs.modal', function (e) {
            document.getElementById('<%=btnHidden.ClientID %>').click();
                $('#<%=btnHidden.ClientID %>').click();
        });


    });--%>

    function LoadEditModal() {
    }

    function CloseRegistration() {
        btnRegisterModal.click();
    }



    function CloseLogin() {
        btnModalLoginClose.click();
    }

    function CloseEdit() {
        btnCloseEdit.click();
    }
</script>


<%--<asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>--%>
<asp:UpdatePanel ID="UpdatePanel2" runat="server" UpdateMode="Conditional">
    <Triggers>
        <asp:AsyncPostBackTrigger ControlID="btnHidden" EventName="Click" />

    </Triggers>
    <ContentTemplate>
        
        <asp:Button ID="btnHidden" runat="server" Style="display: none;" Text="" OnClick="btnHidden_Click"></asp:Button>
        <uc1:Info runat="server" ID="Info" PublicId="42" />
        <div id="divNotLogedIn" runat="server" style="display: flex;justify-content: center;" class="col-md-12 col-sm-12 col-xs-12  noPad">
            <div class=" " id="divRegister" style="display: none;" runat="server">
                <div class="col-md-12 col-sm-12 col-xs-12 noPad matn-login">
                    <p><%=Resources.Resource.SignUp %></p>
                    <p><%=Resources.Resource.SignUpDes %></p>
                </div>
                <div id="divLocalReg" runat="server">
                    <NN:Registration runat="server" ID="ucRegistration" />
                </div>
                <div id="divportalReg" runat="server" style="text-align:center;">
                    <i class="fas fa-registered fa-8x" style="display: block;color:#a9165b;margin-bottom: 15px;"></i>
                     <asp:LinkButton ID="btnPortalReg" class="btn btn-primary" runat="server" OnClick="btnPortalReg_Click"> <%= Resources.Resource.Register %></asp:LinkButton>
                </div>
            </div>
            <div class=" " id="divLogin" style="display:flex;justify-content:center" runat="server">
                <i class="fas fa-lock lock-custom" aria-hidden="true"></i>
                <p><%=Resources.Resource.SignIn %> </p>
                <p><%=Resources.Resource.SingInDes %>  </p>
                <div id="divLocal" runat="server">
                    <button type="button" class="btn btn-primary" data-toggle="modal"
                        data-target="#gridSystemModal">
                        <%=Resources.Resource.SigningIn %>
                    </button>
                </div>
                <div id="divportal" runat="server">
                    <asp:LinkButton ID="btnLogin" class="btn btn-primary" runat="server" OnClick="btnLogin_Click"> <%= Resources.Resource.SigningIn %> </asp:LinkButton>  
                </div>

            </div>
        </div>

    </ContentTemplate>
</asp:UpdatePanel>



<div class="modal fade logModal " tabindex="-1" role="dialog" aria-labelledby="gridSystemModalLabel" id="gridSystemModal">
    <div class="modal-dialog mt-30" role="document">
        <div class="modal-content">
            <%--<div class="modal-header">--%>
            <%--  <button id="btnModalLoginClose" type="button" class="close" data-dismiss="modal" aria-label="Close" style="padding: 0 10px"><span aria-hidden="true">&times;</span></button>--%>
            <button type="button" class="close" data-dismiss="modal">&times;</button>
            <%-- <h4 class="modal-title" id="gridSystemModalLabel"><%=Resources.Resource.Login %></h4>--%>
            <%--</div>--%>
            <div class="modal-body">
                <asp:UpdatePanel runat="server">
                    <ContentTemplate>
                        <NN:login runat="server" ID="ucloginUser" />
                    </ContentTemplate>
                </asp:UpdatePanel>
            </div>
            <div class="modal-footer">
            </div>
        </div>
        <!-- /.modal-content -->
    </div>
    <!-- /.modal-dialog -->
</div>
<%--<asp:UpdatePanel runat="server" ID="updatePanelTop" UpdateMode="Conditional" ChildrenAsTriggers="True">
    <ContentTemplate>
        <div class="modal fade" tabindex="-1" role="dialog" aria-labelledby="RegEditProfileLabel" id="RegEditProfile" data-backdrop="static">
            <div class="modal-dialog RegEditProfile" role="document">
                <div class="modal-content">
                    <div class="modal-header">
                        <button type="button" class="close" data-dismiss="modal" id="btnCloseEdit" aria-label="Close"><span aria-hidden="true">&times;</span></button>
                        <h4 class="modal-title" id="RegEditProfileLabel"><%=Resources.Resource.EditProfile %></h4>
                    </div>
                    <div class="modal-body">
                        <asp:UpdatePanel runat="server">
                            <ContentTemplate>
                                <uc1:Registration runat="server" ID="ucRegEditProfile" />
                                        <uc1:Registration runat="server" ID="ucRegEditProfile" />
                            </ContentTemplate>
                            <Triggers>
                                <asp:AsyncPostBackTrigger ControlID="ucRegEditProfile" />
                            </Triggers>
                        </asp:UpdatePanel>
                    </div>
                    <div class="modal-footer">
                    </div>
                </div>
                <!-- /.modal-content -->
            </div>
            <!-- /.modal-dialog -->
        </div>
        <!-- /.modal -->
    </ContentTemplate>
</asp:UpdatePanel>--%>
