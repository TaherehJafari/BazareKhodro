<%@ Control Language="C#" AutoEventWireup="true" CodeFile="FormBuilderQuestions.ascx.cs" Inherits="UserControl_FormBuilderQuestions" %>
<%@ Register Src="~/Module/FBRender.ascx" TagPrefix="uc2" TagName="FBRender" %>

<link href="../Themes/ModuleCss/Form.css" rel="stylesheet" />
<%-- <link href="../Themes/Public/Paging/datepicker/Js/css/jquery-ui-1.8.14.css" rel="stylesheet" type="text/css" />--%>
<%--<link href="../Themes/Public/css/Ticket.css" rel="stylesheet" />--%>
<%--<link href="../Themes/Admintheme/Styles/grd_details.css" rel="stylesheet" />--%>
<style>
    @font-face {
        font-family: iransans;
        src: url(/Themes/Public/Fonts/iranian-sans-fontface/IRANSansWeb.eot?#iefix) format('embedded-opentype'), url(/Themes/Public/Fonts/iranian-sans-fontface/IRANSansWeb.woff) format('woff'), url(/Themes/Public/Fonts/iranian-sans-fontface/IRANSansWeb.ttf) format('truetype')
    }

    .font {
        font-family: iransans;
    }

    h3 {
        margin: 5px 0
    }
</style>
 <link href='<%= ResolveUrl("~/Themes/Admin/Module/jquery-ui-1.9.1.custom.css")%>' rel="stylesheet" />
    <script src='<%=ResolveUrl("~/Themes/Admin/Js/jquery.js")%>' type="text/javascript"></script>
    <script src='<%=ResolveUrl("~/Themes/Admin/Module/jquery-ui-1.8.24.custom.min.js")%>' type="text/javascript"></script>
    <script src='<%=ResolveUrl("~/Themes/Admin/Js/Grid.js")%>' type="text/javascript"></script>
<script type="text/javascript">
    function SuccessSubmit() {
        window.location.href = "FormList.aspx";
         //window.top.window.RefreshPage();
    }

    function fail(Msg) {
        success(Msg);
    }
</script>

<asp:UpdatePanel ID="UpdatePanel1" runat="server" UpdateMode="Conditional">
    <ContentTemplate>

        <div class="col-md-12 col-sm-12 col-xs-12">
            <%--   <h2>پرسش و پاسخ </h2>--%>
            <asp:PlaceHolder ID="plcinfo" runat="server"></asp:PlaceHolder>
            <div class="col-md-12 col-sm-12 col-xs-12 noPad">
                <asp:Repeater ID="rpQuestion" runat="server" OnItemDataBound="rpQuestion_ItemDataBound">
                    <HeaderTemplate>
                    </HeaderTemplate>
                    <ItemTemplate>
                        <asp:Label ID="lblUserId" runat="server" Visible="false" Text='<%#Eval("UserId") %>'></asp:Label>
                        <div id="divRoot" runat="server">
                            <div class="panel-heading col-md-12">
                                <div class="col-md-4 noPad">
                                    <span>ایجاد کننده :</span>
                                    <span><%#Eval("AdminName")%> </span>
                                </div>
                                <div class="col-md-4 noPad">
                                    <span>تاریخ ایجاد: </span>
                                    <span><%# Helper.GetFarsiDate(Eval("Date"),false) %> </span>
                                </div>
                                <div class="col-md-4  noPad">
                                    <span>ساعت  ایجاد :</span>
                                    <span><%# DateTime.Parse(Eval("Date").ToString()).ToString("hh:mm tt") %></span>
                                </div>
                            </div>
                            <div class="panel-body col-md-12">
                                <div class="col-md-12 noPad" runat="server" id="dvSection">
                                    <span><%#Session["UserId"]!=null? Eval("UserId").ToString()==Session["UserId"].ToString().Split('~')[0]?"پرسش شما :":"پاسخ شما :" :"پاسخ / پرسش "%></span>
                                    <span><%#Eval("Text")%>  </span>
                                </div>
                            </div>
                        </div>
                    </ItemTemplate>
                </asp:Repeater>
            </div>
            <div class="col-md-12 col-sm-12 col-xs-12 noPad">
                <hr />
            </div>
            <div class="col-md-6 col-md-offset-3 col-sm-6 col-sm-offset-3 col-xs-12 noPad">
                <h3 style="margin: 0 0 5px; color: #d81010; font-weight: bold;">پرسش شما :</h3>
                <asp:TextBox ID="txtQuestion" TextMode="MultiLine" Columns="60" Rows="4" runat="server" CssClass="form-control"></asp:TextBox>
                <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" Display="Dynamic" ForeColor="Red" ErrorMessage="*" ControlToValidate="txtQuestion" ValidationGroup="SaveQuestion"></asp:RequiredFieldValidator>
                <asp:Button CssClass="btn btn-success center-block" OnClick="Confirm_Click" runat="server" ID="Confirm" Text=" ثبت پرسش " ValidationGroup="SaveQuestion" ClientIDMode="AutoID" Style="margin-top: 10px" />
            </div>
        </div>
    </ContentTemplate>
</asp:UpdatePanel>
