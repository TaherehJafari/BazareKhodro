<%@ Page Title="" Language="C#" AutoEventWireup="true" CodeFile="PurchasedSenfList.aspx.cs" Inherits="PurchasedSenfList" %>

<%@ Register Src="~/Module/PagingControl.ascx" TagName="PagingControl" TagPrefix="uc1" %>

<asp:content id="Content1" contentplaceholderid="head" runat="Server">
    <link href='<%= ResolveUrl("~/Themes/Public/Paging/ShoppingList.css")%>' rel="stylesheet" />
    <link href='<%= ResolveUrl("~/Themes/Admin/Module/jquery-ui-1.9.1.custom.css")%>' rel="stylesheet" />
    <script src='<%=ResolveUrl("~/Themes/Admin/Js/jquery.js")%>' type="text/javascript"></script>
    <script src='<%=ResolveUrl("~/Themes/Admin/Module/jquery-ui-1.8.24.custom.min.js")%>' type="text/javascript"></script>
    <script src='<%=ResolveUrl("~/Themes/Admin/Js/Grid.js")%>' type="text/javascript"></script>
    
    <style>
        .hiddenItem {
            display: none;
        }

        .downloadinfo td {
            border-right: 1px solid #dddddd;
            float: none;
            width: inherit;
            border-radius: 0px;
        }

        .row2-1 {
            width: 98%;
            padding: 1%;
        }

        .downloadinfo .table-bordered th {
            background: #dcf7d9;
        }

        .table-bordered {
            margin-bottom: 0px;
        }

        .scroll-wrapper {
            width: 100%;
            overflow: auto;
        }

        /*.ttle {
            color: #1c397b !important;
        }*/

        .shopidn {
            text-align: inherit;
        }

        .download, .row1-1 {
            width: 98%;
            padding: 1%;
        }

        .row1-1, .row2-1 {
            margin-bottom: 0px;
            border-bottom: 0px 0px 0px 0px;
            box-shadow: 0px 0px 0px 0px;
            -o-box-shadow: 0px 0px 0px 0px;
            -ms-box-shadow: 0px 0px 0px 0px;
            -webkit-box-shadow: 0px 0px 0px 0px;
            -moz-box-shadow: 0px 0px 0px 0px;
            -khtml-box-shadow: 0px 0px 0px 0px;
            border-radius: 0px;
            -o-border-radius: 0px;
            -ms-border-radius: 0px;
            -moz-border-radius: 0px;
            -webkit-border-radius: 0px;
            -khtml-border-radius: 0px;
            border-bottom: solid 0px #ddd;
        }

        .download {
            margin-bottom: 0px;
            border-bottom: 0px 0px 0px 0px;
            box-shadow: 0px 0px 0px 0px;
            -o-box-shadow: 0px 0px 0px 0px;
            -ms-box-shadow: 0px 0px 0px 0px;
            -webkit-box-shadow: 0px 0px 0px 0px;
            -moz-box-shadow: 0px 0px 0px 0px;
            -khtml-box-shadow: 0px 0px 0px 0px;
            border-radius: 0px;
            -o-border-radius: 0px;
            -ms-border-radius: 0px;
            -moz-border-radius: 0px;
            -webkit-border-radius: 0px;
            -khtml-border-radius: 0px;
            border-top: solid 0px #ddd;
        }

            .download .ttle {
                margin-bottom: 10px;
            }

        th [scope="col"] {
            display: none !important;
        }

        .emptyGrid {
            border: 0 none inherit !important;
        }

        .datatt th {
            background-color: #0e1f49;
            padding: 5px;
        }

        .main-block {
            width: 100%;
            float: right;
            margin-bottom: 15px;
            border: 1px solid #999;
        }
    </style>
</asp:content>
<asp:content id="Content2" contentplaceholderid="ContentPlaceHolder2" runat="Server">
    
            <div class="menuouter">
                <div class="menuinner">
                    <div class="menuinnercontent" style="min-width: 100%;overflow-x: auto;">
                        <asp:GridView ID="grSenf" CssClass="downloadinfo" runat="server" AllowPaging="true" OnRowDataBound="grSenf_RowDataBound"
                            OnPageIndexChanging="OnPaging" DataKeyNames="Id,PStatus" PageSize="10" Width="100%" AutoGenerateColumns="False"
                            CellPadding="4" GridLines="None">
                            <Columns>
                                <asp:TemplateField>
                                    <ItemTemplate>
                                        <div class="main-block">
                                        <div class="row1-1">
                                            <h4 class="ttle">مشخصات خرید</h4>
                                            <div class="shoppid">
                                                تاریخ :
                                        <asp:Label ID="lnlDate" runat="server" Text='<%#Eval("Date") %>'></asp:Label>
                                            </div>
                                            <div class="shoppip">
                                                مبلغ کل :
                                        <asp:Label ID="Label1" runat="server" Text='<%# SplitMoney(Eval("PayPrice").ToString()) %>'></asp:Label>
                                                (ریال)
                                            </div>
                                        </div>
                                        <asp:Repeater ID="RpPayment" OnItemCommand="rpDownload_ItemCommand" runat="server">
                                            <ItemTemplate>
                                                <div class="row2-1">
                                                    <h4 class="ttle">مشخصات پرداخت</h4>
                                                    <div class="scroll-wrapper">
                                                        <table class="table table-bordered">
                                                            <thead>
                                                                <tr>
                                                                    <th>تاریخ پرداخت</th>
                                                                    <th>کد پیگیری</th>
                                                                    <th>مبلغ پرداخت شده</th>
                                                                    <th>توضیحات</th>
                                                                    <th>وضعیت</th>
                                                                </tr>
                                                            </thead>
                                                            <tbody>
                                                                <tr>
                                                                    <td id="Td1" runat="server"><%#Eval("date") %></td>
                                                                    <td id="Td2" runat="server"><%# Eval("TrackingBank") %></td>
                                                                    <td id="Label3" runat="server"><%# SplitMoney(Eval("PayPrice").ToString()) %>(ریال)</td>
                                                                    <td id="Label2" runat="server"><%# Eval("Description") %></td>
                                                                    <td id="Label4" runat="server"><%# Eval("PayStatus") %></td>
                                                                </tr>
                                                            </tbody>
                                                        </table>
                                                    </div>
                                                </div>
                                            </ItemTemplate>
                                        </asp:Repeater>
                                        <div class="download">
                                            <h4 class="ttle">دانلودها</h4>
                                            <asp:Repeater ID="rpDownload" OnItemCommand="rpDownload_ItemCommand" runat="server">
                                                <ItemTemplate>
                                                    <div class="shopidn" style="margin-bottom: 16px;">
                                                        <div style="display: inline-block; width: 80%; vertical-align: top;">
                                                            <%#  Eval("OrderText") %>
                                                            <br />
                                                            <asp:Label Visible='<%# Convert.ToInt32(Eval("Count")) < 300000 ? false: true %>' ID="lblInf" 
                                                                runat="server" ForeColor="#003399" Font-Bold="true" Text="برای دانلود بانک اطلاعاتی با مدیریت تماس بگیرید"></asp:Label>
                                                        </div>
                                                        <div style="display: inline-block; width: 19%; ">
                                                            <asp:Button ID="btnDownload" runat="server" Enabled="false" CssClass="dnlink btn btn-danger" CommandName="Download" 
                                                                CommandArgument=' <%# Eval("OrderId") %>' Visible='<%# Convert.ToInt32(Eval("Count")) > 300000 ? false: true %>' Text="دانلود" 
                                                                style="margin-left:5px;margin-bottom: 5px;" />
                                                            <asp:Button ID="btnUpdate" runat="server" Enabled="false" CssClass="dnlink btn btn-danger" visible="false" CommandName="Update" 
                                                                CommandArgument='<%# Eval("OrderId") %>' Text="بروزرسانی" />
                                                        </div>
                                                        <asp:GridView EmptyDataRowStyle-CssClass="emptyGrid" ID="grdProductPrice" runat="server" AllowPaging="true" ShowFooter="true" 
                                                            OnRowDataBound="grdProductPrice_RowDataBound" PagerSettings-Visible="false" Width="100%" 
                                                            HeaderStyle-CssClass="HeadGrid" AutoGenerateColumns="False" CssClass="datatt hiddenItem" style="margin-top:15px!important;margin-bottom: 0!important;">
                                                            <Columns>
                                                                <asp:TemplateField HeaderText="تعداد">
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="Lblcn" runat="server" Text='<%# Eval("cn") %>'></asp:Label>
                                                                    </ItemTemplate>
                                                                    <FooterTemplate>
                                                                        جمع: 
                                                                     <asp:Label ID="LblSumcn" runat="server"></asp:Label>
                                                                    </FooterTemplate>
                                                                </asp:TemplateField>
                                                                <asp:BoundField DataField="Description" HeaderText="" />
                                                                <asp:TemplateField HeaderText="قیمت (ریال)">
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="LblPrice" runat="server" Text='<%# SplitMoney( Convert.ToInt32(Eval("Price")).ToString())%>'></asp:Label>
                                                                    </ItemTemplate>
                                                                    <FooterTemplate>
                                                                        جمع: 
                                                                <asp:Label ID="LblSumPrice" runat="server"></asp:Label>
                                                                        قیمت (ریال)
                                                                    </FooterTemplate>
                                                                </asp:TemplateField>
                                                            </Columns>
                                                            <EmptyDataTemplate>
                                                            </EmptyDataTemplate>
                                                            <HeaderStyle CssClass="HeadGrid" />
                                                            <PagerSettings Position="TopAndBottom" />
                                                        </asp:GridView>
                                                        <div id="divInfo" runat="server" visible="false" class="alert alert-info" style="margin-top: 10px;">
                                                            کاربر گرامی آخرین نسخه این بانک اطلاعاتی را قبلا دریافت کرده اید.
                                                        </div>
                                                     
                                                        <asp:HiddenField ID="hfCityId" runat="server" />
                                                        <asp:HiddenField ID="hfProvienceId" runat="server"></asp:HiddenField>
                                                        <asp:HiddenField ID="hfSupGroupId" runat="server" />
                                                        <asp:HiddenField ID="hfGroupId" runat="server" />
                                                        <div style="width: 99%;float: right;margin: 10px 0;border-bottom:1px solid #d6d6d6;padding-bottom: 10px;">
                                                        <asp:Button ID="btnAdd" OnClick="btnAdd_Click" CommandArgument='<%# Eval("OrderId") %>' Visible="false" runat="server" 
                                                            Text="افزودن به لیست خرید و محاسبه تخفیف" CssClass="btn btn-primary srch1" />
                                                        </div>
                                                    </div>
                                                </ItemTemplate>
                                            </asp:Repeater>
                                        </div>
                                            </div>
                                    </ItemTemplate>
                                </asp:TemplateField>
                            </Columns>
                        </asp:GridView>
                    </div>
                </div>
            </div>
</asp:content>
<asp:content id="Content3" contentplaceholderid="ContentPlaceHolder1" runat="Server">
</asp:content>
