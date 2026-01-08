<%@ Control Language="C#" AutoEventWireup="true" CodeFile="AdvertiseButton.ascx.cs" Inherits="Module_AdvertiseButton" %>

<link href='<%=ResolveUrl("../Themes/Public/Paging/login.css")%>' rel="stylesheet" />



<%@ Register Src="~/Module/Registration.ascx" TagPrefix="uc1" TagName="Registration" %>
<%@ Register Src="~/Module/Info.ascx" TagPrefix="Info" TagName="Info" %>
<%@ Register Src="~/Module/Login.ascx" TagPrefix="Info" TagName="Login" %>

<style>
    #login {
        text-align: right;
    }

    .seprate-L .col-md-7 {
        width: 100%;
    }

    .seprate-L {
        border-left: 0px solid #ccc;
    }

    .seprate-R {
        border-right: 1px solid #ccc;
    }

    .logModal .product_title_top {
        background: #20b2aa;
        border-radius: 20px;
        padding: 5px;
    }

    .fa-user-plus {
        color: lightseagreen;
    }
</style>

<asp:HiddenField ID="hfRedirect" runat="server" />
<asp:HiddenField ID="hfIsLogedIn" runat="server" />
<button type="button" id="btnAdvertis" class="btn btn-success btnAdvertis" onclick="SetNextLevel()"><i class="fas fa-plus"></i>درج آگهی</button>
<button type="button" id="btnOpenModal" data-toggle="modal" style="visibility: hidden" data-target="#gridSystemModal"></button>
<div class="modal fade logModal col-md-12 col-sm-12 col-xs-12" tabindex="-1" role="dialog" aria-labelledby="gridSystemModalLabel" id="gridSystemModal">
    <div class="modal-dialog modal-lg" role="document">
        <div class="modal-content">
            <button id="btnModalLoginClose" type="button" class="close" data-dismiss="modal" aria-label="Close" style="padding: 0 10px">
                <span aria-hidden="true">&times;</span>
            </button>
            <div class="modal-body">
                <asp:UpdatePanel runat="server">
                    <ContentTemplate>
                        <div class="col-md-6 col-sm-6 col-xs-12 seprate-L" id="divRegister" runat="server" style="padding: 15px">
                            <div class="col-md-12 col-sm-12 col-xs-12 noPad matn-login">
                                <p>برای درج آگهی در سایت وارد شوید</p>
                            </div>
                            <%--<uc1:Registration runat="server" ID="ucRegistration" />--%>
                            <Info:Login runat="server" ID="ucLogin" />
                        </div>
                        <div class="col-md-6 col-sm-6 col-xs-12 seprate-R" id="divlogin" runat="server" style="padding: 15px">
                            <Info:Info runat="server" ID="Info" PublicId="15" />
                        </div>
                    </ContentTemplate>
                </asp:UpdatePanel>
            </div>
            <div class="modal-footer">
            </div>
        </div>
    </div>
</div>
<script type="text/javascript">

    function ParentOpration() {
        //if (msg != '')
        //    alert(msg);
        window.location.href = "../NewAdvertise.aspx";
    }
    function SetNextLevel() {
        var IsLogedIn = $("#<%=hfIsLogedIn.ClientID %>").val();
        var IsRedirect = $("#<%=hfRedirect.ClientID %>").val();

        if (IsRedirect == "1")
            window.location.href = "../NewAdvertise.aspx";
        else if (IsLogedIn == "1")
            window.location.href = "../NewAdvertise.aspx";
        else {
            $("#btnOpenModal").click();
        }
    }
</script>
