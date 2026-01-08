<%@ Page Language="C#" AutoEventWireup="true" CodeFile="AccessDeny.aspx.cs" Inherits="AccessDeny" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <style>
        .deny {
            text-align: center;
            margin-top: 40px;
            line-height: 2em;
            font-size: 20px;
        }

        .deny-link {
            color: #3ec01e;
            text-shadow: 1px 1px 1px #595959;
        }
        .deny-link:hover{
            text-decoration:none;
            color:inherit;
        }
        .goback{
            font-size: 15px;
        }
    </style>
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceHolder2" runat="Server">
    <div class=" container AccessDeny-pg fullPage">
        <div id="Wellcom">
            <div id="header_top" runat="server">
                <div id="divRegister" runat="server" class="alert alert-danger col-md-10 col-md-offset-1 deny" role="alert">
                    <div>
                        <span class="glyphicon glyphicon-exclamation-sign" aria-hidden="true"></span>
                        <span><%=Resources.Resource.AccsecDenaid %>! </span>
                        <br />
                       
                        <asp:HyperLink ID="lbllogin" Text="<%$Resources:Resource,Login %>" NavigateUrl="login.aspx" runat="server" CssClass="deny-link ">
                        </asp:HyperLink>
                      
                        <asp:HyperLink ID="lblReg" Text="<%$Resources:Resource, Register %>" runat="server" NavigateUrl="register.aspx" CssClass="deny-link reg-btn">
                        </asp:HyperLink>
                    </div>
                    <div class="goback">
                        <asp:HyperLink ID="lnkbBack" Text="<%$Resources:Resource, Back %>"  runat="server">
                        </asp:HyperLink>
                    </div>
                </div>
            </div>
        </div>
    </div>

</asp:Content>
