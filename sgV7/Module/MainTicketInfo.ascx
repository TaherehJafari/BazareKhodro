<%@ Control Language="C#" AutoEventWireup="true" CodeFile="MainTicketInfo.ascx.cs" Inherits="Module_MainTicketInfo" %>

<link href='<%=ResolveUrl("../Themes/ModuleCss/MainTicketInfo.css")%>' rel="stylesheet" />
<%--<div class="MainTicketInfo-pg container fullPage">
    <div class="col-md-12 noPad">
        <h3 class="title-MainTicketInfo titr-pg">لیست تیکت ها </h3>
    </div>--%>
<div class="col-md-12 col-sm-12 col-xs-12 jumbotron">
    <div class="col-md-3 col-sm-3 col-xs-12 form-group">
        <span><%=Resources.Resource.TrackingCode %> </span>
        <asp:TextBox runat="server" ID="txtTrackCod" CssClass="form-control input-wrapper"></asp:TextBox>
    </div>
    <div class="col-md-3 col-sm-3 col-xs-12 form-group">
        <span><%=Resources.Resource.Text %> </span>
        <asp:TextBox runat="server" ID="TxtText" CssClass="form-control input-wrapper"></asp:TextBox>
    </div>
    <div class="col-md-3 col-sm-3 col-xs-12 form-group">
        <span><%=Resources.Resource.Subject %> </span>
        <asp:DropDownList ID="ddlSubject" runat="server" CssClass="form-control input-wrapper"></asp:DropDownList>
    </div>
    <div class="col-md-3 col-sm-3 col-xs-12 text-center form-group" style="margin-top: 22px;">
        <asp:Button runat="server" ID="btnSearch" OnClick="btnSearch_Click" Text="<%$Resources:Resource, Search %>" CssClass="btn btn-primary" />
    </div>
</div>
<div class="col-md-12 col-sm-12 col-xs-12 noPad">
    <asp:Repeater ID="rptTicketInfo" runat="server" OnItemDataBound="rptTicketInfo_ItemDataBound">
        <ItemTemplate>
            <div class="col-md-12 col-sm-12 col-xs-12 div-mainTicket noPad">
                <div class="col-md-2 col-sm-3 col-xs-5">
                    <div class="col-md-12 col-sm-12 col-xs-12 text-center detail-mainTicket">
                        <asp:Label ID="Label1" runat="server" Text="تعداد آرا :"></asp:Label>
                        <asp:Label ID="lblCntLike" runat="server" Text='<%# Eval("cntLikes") %>'></asp:Label>
                    </div>
                    <div class="col-md-12 col-sm-12 col-xs-12 text-center detail-mainTicket">
                        <asp:Label ID="Label2" runat="server" Text="تعداد جواب :"></asp:Label>
                        <asp:Label ID="lblCntAnswer" runat="server" Text='<%# Eval("cntAnswers") %>'></asp:Label>
                    </div>
                    <div class="col-md-12 col-sm-12 col-xs-12 text-center detail-mainTicket1">
                        <asp:Label ID="Label3" runat="server" Text="تعداد مشاهده :"></asp:Label>
                        <asp:Label ID="lblCntView" runat="server" Text='<%# Eval("VisitTicket") %>'></asp:Label>
                    </div>
                </div>
                <div class="col-md-10 col-sm-9 col-xs-7 pd-15 div-Subject">
                    <div class="col-md-12 col-sm-12 col-xs-12 noPad">
                        <a href='../TicketDetail.aspx?Id=<%# Eval("Id") %>'><%# Eval("Subject") %></a>
                    </div>
                    <div class="col-md-12 col-sm-12 col-xs-12 noPad">

                        <%# ShortContent(Eval("TickContent").ToString()) %>
                    </div>
                    <div class="col-md-12 col-sm-12 col-xs-12 noPad div-clock">
                        <asp:HyperLink ID="hlGroup" runat="server" Style="color: #ff7361;" NavigateUrl='<%# "~/TicketList/" + Eval("TitleId") %>'><%# Eval("sectionNam") %></asp:HyperLink>
                        <div style="display: inline-block; float: left">
                            <i class="glyphicon glyphicon-time"></i>
                            <asp:Label ID="lblCalcCreatDate" Text='<%# Eval("CrDate") %>' runat="server"></asp:Label>
                        </div>
                    </div>
                </div>
            </div>
        </ItemTemplate>
    </asp:Repeater>
</div>

<%--</div>--%>






