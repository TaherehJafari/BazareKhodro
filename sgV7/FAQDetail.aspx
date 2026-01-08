<%@ Page Title="" Language="C#" AutoEventWireup="true" CodeFile="FAQDetail.aspx.cs" Inherits="FAQDetail" %>

<%@ Register Src="~/Module/TicketAdd.ascx" TagPrefix="uc1" TagName="TicketAdd" %>
<%@ Register Src="~/Module/Like.ascx" TagPrefix="uc1" TagName="Like" %>

<asp:content id="Content1" contentplaceholderid="head" runat="Server">
    <link href='<%=ResolveUrl("Themes/Public/Paging/TicketFrequently.css")%>' rel="stylesheet" />
    <script src="Themes/Public/scripts-main/jquery-2.2.0.min.js"></script>
    <style>
        .divTicketAdd {
            margin-top: 20px;
            margin-bottom: 20px;
            background: #f7f7f7;
            padding: 20px;
            border: 1px solid #e2e2e2;
            border-radius: 8px;
        }

        .title-TicketAdd {
            background: url(/Themes/Public/img/تیتر5.png);
            background-repeat: no-repeat;
            background-size: 100% 100%;
            height: 40px;
            text-align: center;
            margin: 0px 0 8px 0;
            padding-top: 6px;
            color: #3e3e3e;
            text-shadow: 3px 3px 2px #c0c0c0;
        }

        canvas {
            display: inline-block;
            background: #202020;
            width: 95%;
            height: 45%;
            box-shadow: 0px 0px 10px blue;
        }
    </style>
</asp:content>
<asp:content id="Content3" contentplaceholderid="ContentPlaceHolder2" runat="Server">
    <div class="FAQDetail-pg container fullPage">
        <div class="col-md-12 noPad ticket-main">
            <div id="Add">
            </div>
            <asp:Panel ID="PanelGrid" runat="server">
                <div class="col-md-12">
                    <div class="col-md-12 noPad scroll-wrapper">
                        <table class="table table-bordered">
                            <thead>
                                <tr>
                                    <th>
                                        <asp:Label runat="server" ID="Label6" Text="<%$Resources:Resource, CreateDate %>"></asp:Label></th>
                                    <th>
                                        <asp:Label runat="server" ID="Label7" Text="<%$Resources:Resource, Title %>"></asp:Label></th>
                                    <th style="display: none">
                                        <asp:Label runat="server" ID="Label8" Text="<%$Resources:Resource, Priority %>"></asp:Label></th>
                                    <th>
                                        <asp:Label runat="server" ID="Label9" Text="<%$Resources:Resource, Part %>"></asp:Label></th>
                                    <th style="display: none">
                                        <asp:Label runat="server" ID="Label10" Text="<%$Resources:Resource, status %>"></asp:Label></th>
                                </tr>
                            </thead>
                            <tbody>
                                <tr>
                                    <td>
                                        <asp:Label runat="server" ID="lblDate"></asp:Label></td>
                                    <td>
                                        <asp:Label runat="server" ID="lblSubject"></asp:Label></td>
                                    <td style="display: none">
                                        <asp:Label runat="server" ID="lblPriority"></asp:Label></td>
                                    <td>
                                        <asp:Label runat="server" ID="lblSection"></asp:Label></td>
                                    <td style="display: none">
                                        <asp:Label runat="server" ID="lblstatus"></asp:Label></td>
                                </tr>
                            </tbody>
                        </table>
                    </div>
                    <div class="col-md-12 noPad">
                        <asp:Repeater ID="repTicketDetail" runat="server" OnItemDataBound="repTicketDetail_ItemDataBound">
                            <HeaderTemplate>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <div class="panel panel-info col-md-12 noPad" >
                                    <div class="panel-heading col-md-12">
                                        <div class="col-md-8 noPad">
                                            <span><%=Resources.Resource.Creator %> :</span>
                                            <span><%#Eval("Tname")%></span>
                                        </div>
                                        <div class="col-md-4 text-left noPad">
                                            <span><%=Resources.Resource.CreateDate %> : </span>
                                            <span><%#Eval("CreateDate")%></span>
                                        </div>
                                    </div>
                                    <div class="panel-body col-md-12" runat="server" id="divRep" visible='<%# Convert.ToBoolean(Eval("admRepDisplay")) %>' >
                                        <div class="col-md-12 noPad">
                                            <span><%=Resources.Resource.Text %>: </span>
                                            <span><%#Eval("TickContent")%></span>
                                        </div>
                                        <div class="col-md-12 noPad">
                                            <asp:Button ID="btnDownload" Visible='<%# Eval("FileName").ToString() != ""?true:false %>' CommandArgument='<%#Eval("FileName") %>'
                                                CommandName='<%#Eval("FileName") %>' CssClass="TicketDetailbtn pull-left" runat="server" OnClick="btnDownload_Click" />
                                        </div>
                                    </div>
                                    <div class="panel-body col-md-12" runat="server" id="divPay" visible='<%# !Convert.ToBoolean(Eval("admRepDisplay")) %>'>
                                        <div class="col-md-12 noPad">مشاهده پاسخ نیازمند پرداخت هزینه میباشد</div>
                                    </div>
                                   <div class="pull-left">
                                        <asp:HiddenField ID="hfId" Value='<%#Eval("Id")%>' runat="server"></asp:HiddenField>
                                        <asp:PlaceHolder ID="plcLike" runat="server"></asp:PlaceHolder>
                                   </div>
                                </div>
                            </ItemTemplate>
                        </asp:Repeater>
                    </div>
                </div>
                <div class="col-md-12 form-group">
                    <asp:Button ID="btnsendTicket" runat="server" Text="<%$Resources:Resource, Reply %>" OnClick="btnsendTicket_Click" CssClass="btn btn-success" />
                   <%-- <asp:Button ID="btnExcel" runat="server" Text="<%$Resources:Resource,SendFile %>" OnClick="btnExcel_Click" CssClass="btn btn-primary" />--%>
                </div>
            </asp:Panel>
            <div id="divTicketAdd" runat="server" visible="false" class="col-md-12">
                <hr /><uc1:TicketAdd runat="server" id="ucTicketAdd" />
            </div>
        </div>
                <asp:HiddenField ID="hfFileName" runat="server"></asp:HiddenField>
                <asp:HiddenField ID="ddd" runat="server" ></asp:HiddenField>
    </div>
</asp:content>


