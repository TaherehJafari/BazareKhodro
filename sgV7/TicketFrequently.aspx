<%@ Page Title="" Language="C#" AutoEventWireup="true" CodeFile="TicketFrequently.aspx.cs" Inherits="TicketFrequently" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <link href='<%=ResolveUrl("Themes/Public/Paging/TicketFrequently.css")%>' rel="stylesheet" />
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder2" runat="Server">
    <div class="TicketFrequently-pg container fullPage">
        <div class="col-md-12 noPad ticket-main">
            <div class="col-md-12 noPad">
                <h3 class="title-TicketFrequently titr-pg"><%=Resources.Resource.FrequentlyAskedQuestions %></h3>
            </div>
            <div class="col-md-12 form-group">
                <span><%=Resources.Resource.Text %> /<%=Resources.Resource.Subject %> </span>
                <asp:TextBox runat="server" ID="TxtText" CssClass="form-control input-wrapper"></asp:TextBox>
                <asp:Button runat="server" ID="btnSearch" OnClick="btnSearch_Click" Text="<%$Resources:Resource, Search %>" CssClass="btn btn-success" />
            </div>
            <div class="col-md-12">
                <asp:Repeater ID="repTicketDetail" runat="server">
                    <HeaderTemplate>
                    </HeaderTemplate>
                    <ItemTemplate> 
                        <div class="panel panel-info col-md-12 noPad">
                            <div class="panel-heading col-md-12">
                                <div class="col-md-8 noPad">
                                    <span><%=Resources.Resource.Creator %> : </span>
                                                <span><%#Eval("Name")%></span>
                                </div>
                                <div class="col-md-4 text-left noPad">
                       
                                    <span><%#Eval("CreateDate")%></span>
                                </div>
                            </div>
                            <div class="panel-body col-md-12">
                                <div class="col-md-12 noPad">
                                    <span><%=Resources.Resource.Part %> : </span>
                                    <span><%#Eval("sectionNam")%>   </span>
                                </div>
                                <div class="col-md-12 noPad">
                                     <span><%=Resources.Resource.Subject %>: </span>
                                    <span><%#Eval("Subject")%></span>
                                </div>
                                <div class="col-md-12 noPad">
                                  <span><%=Resources.Resource.Text %> :</span>
                                    <span><%#Eval("TickContent")%></span>
                                </div>
                                <div class="col-md-12 noPad">
                                    <a runat="server" id="url" href='<%#"~/FAQDetail.aspx?fr=1&Tic=" +Eval("Id").ToString() %>' class="btn btn-primary pull-left"><%=Resources.Resource.ViewProfile %></a>
                                    <asp:Button ID="btnDownload" Visible='<%# Eval("FileName").ToString() != ""?true:false %>' CommandArgument='<%#Eval("FileName") %>' CommandName='<%#Eval("FileName") %>' CssClass="TicketDetailbtn pull-left" runat="server" OnClick="btnDownload_Click" />
                                </div>
                            </div>
                        </div>
                    </ItemTemplate>
                </asp:Repeater>
            </div>
        </div>
    </div>
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
</asp:Content>

