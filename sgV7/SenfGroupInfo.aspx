<%@ Page Title="" Language="C#" AutoEventWireup="true" CodeFile="SenfGroupInfo.aspx.cs" Inherits="SenfGroupInfo" %>

<asp:content id="Content1" contentplaceholderid="head" runat="Server">
</asp:content>
<asp:content id="Content2" contentplaceholderid="ContentPlaceHolder2" runat="Server">
</asp:content>
<asp:content id="Content3" contentplaceholderid="ContentPlaceHolder1" runat="Server">
</asp:content>
<asp:content id="Content4" contentplaceholderid="ContentPlaceHolder3" runat="Server">
    <style>
        h1 {
            font-size: 20px;
            border-bottom: solid 2px #7a7374;
            padding: 12px;
        }

       

        th {
            background-color: #8a5779;
            color: white;
            padding: 10px;
            text-align: center;
        }

        legend {
            padding-bottom: 19px;
        }

        .page.dark {
            background-color: #c3c8cc !important;
            color: black !important;
            padding: 4px !important;
        }

        td {
            text-align: center;
            padding: 2px 2px 2px 2px;
            padding: 6px;
        }

        .paginationn {
            padding: 10px;
            text-align: center;
        }

        select option {
            font-family: iransans !important;
        }
    </style>
    <div>
        <div>
            <asp:HiddenField ID="hfPTitle" runat="server" />
            <div class="col-md-9" style="text-align:right">
                <h1>
                   <asp:HyperLink ID="hlLink" runat="server"></asp:HyperLink>
                </h1>
            </div>
            <div class="col-md-3 " style="padding-top: 39px;">
                <asp:DropDownList runat="server" ID="ddlProvience" AutoPostBack="true" OnSelectedIndexChanged="ddlProvience_SelectedIndexChanged" CssClass="form-control">
                </asp:DropDownList>
            </div>
        </div>
        <div class="col-md-12" style="padding:10px">
            <asp:Label ID="lblText1" runat="server"></asp:Label>
        </div>
        <div class="col-md-12" style="border:solid 2px black;">
           <span style="padding:10px"> <asp:Panel ID="pnlRelatedSenf" GroupingText="اتحادیه های مرتبط" runat="server"></span>
                <asp:Repeater ID="rptRelated" OnItemDataBound="rptRelated_ItemDataBound" runat="server">
                    <ItemTemplate>
                        <div class="col-md-2">
                            <asp:HyperLink ID="hlImage" runat="server" NavigateUrl='<%# "~/SenfBuy.aspx?SId=" + Eval("Id") %>'
                                Style="display: block; background-size: 214px 242px !important; background: url('../Themes/Public/img/Senf.jpeg') center no-repeat; 
                                        background-position: 1px 1px; height: 228px; width: 200px;opacity:0.7;border: solid 1px #777071;">
                                     <span class="col-lg-12" style="
color: white
    ;padding-top:28px;
font-size: 10px;text-align:center;display: block;
"> دانلود بانک اطلاعات و<br /> شماره موبایل<br /> <%# Eval("Title") %><br />
                                <asp:Label ID="lblWhere" runat="server" Text=" کل کشور"></asp:Label><br />
                            </asp:HyperLink>
                            </span>
                        </div>
                    </ItemTemplate>
                </asp:Repeater>
            </asp:Panel>
        </div>
        <br />
        <div class="col-md-12" style="padding:10px">
            واحد های ثبت شده در گروه
            <asp:HyperLink ID="lblTitle2" runat="server"></asp:HyperLink>
            به تعداد
            <asp:Label ID="lblRowCount" runat="server"></asp:Label>
            ردیف می باشد.
        <br />
            <div class="panel-body pdR-10 table3 table-responsive">
            <asp:GridView ID="grdProduct" runat="server" PagerStyle-CssClass="FooterGrid" AllowPaging="true" CssClass="data-table" PageSize="25"
                PagerSettings-Visible="false" Width="100%" HeaderStyle-CssClass="HeadGrid" AutoGenerateColumns="False"
                DataKeyNames="Id" OnRowDataBound="grdProduct_RowDataBound">
                <Columns>
                    <asp:TemplateField HeaderText="نوع فعالیت">
                        <ItemTemplate>
                            <asp:HyperLink ID="HpCompany" runat="server">
                                <asp:Label ID="lblheaderCheild" runat="server" Text=' <%# Eval("Title") %>'></asp:Label>
                            </asp:HyperLink>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:BoundField DataField="CatGroup" HeaderText="گروه-زیرگروه" />
                    <%--<asp:BoundField DataField="City" HeaderText="استان-شهر" />--%>
                    <asp:BoundField DataField="Manager" HeaderText="مدیریت" />
                    <asp:BoundField DataField="Adress" HeaderText="آدرس" />
                    <asp:BoundField DataField="VisitProduct" HeaderText="بازدید" />
                </Columns>
                <EmptyDataTemplate>
                    تاکنون هیچ اطلاعاتی ثبت نشده است
                </EmptyDataTemplate>
                <HeaderStyle CssClass="HeadGrid" />
                <PagerSettings Position="TopAndBottom" />
            </asp:GridView>
                </div>
            <div class="PagingControlLink" runat="server" id="Paging">
                <div class="paginationn dark">
                    <asp:Repeater ID="rptPager" runat="server">
                        <ItemTemplate>
                            <asp:LinkButton ID="lnkPage" runat="server" CssClass="page dark" Text='<%#Eval("Text") %>' CommandArgument='<%# Eval("Value") %>'
                                Enabled='<%# Eval("Enabled") %>'
                                Style='<%#  Convert.ToBoolean(Eval("Enabled"))==false?"background-color:#c82a2a": "background-color:#3e4347" %>' OnClick="lnkPage_Click"></asp:LinkButton>
                        </ItemTemplate>
                    </asp:Repeater>
                </div>
            </div>
                    <div class="col-md-12 col-sm-12" id="divLabel" runat="server">
                        برچسب ها : 
                         <div id="divKeywords">
                             <asp:Repeater ID="rptLbels" runat="server">
                                 <ItemTemplate>
                                     <h4>
                                         <asp:HyperLink ID="hlLabels" NavigateUrl='<%# (ProvId == null) ? ("SenfGroupInfo.aspx?SId=" + SId + "&PId=" + Eval("Id")) : ("SenfGroupInfo.aspx?SId=" + SId + "&PId=" + ProvId + "&CId=" + Eval("Id"))  %>' runat="server">
                                            <%#Eval("Title")%>
                                         </asp:HyperLink>
                                     </h4>
                                 </ItemTemplate>
                             </asp:Repeater>
                         </div>
                    </div>
        </div>
    </div>
</asp:content>
