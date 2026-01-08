<%@ Page Title="" Language="C#" AutoEventWireup="true" CodeFile="SenfUserProductList.aspx.cs" Inherits="SenfUserProductList" %>

<%@ Register Src="~/Admin/Pager.ascx" TagPrefix="custom" TagName="Pager" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
    <style>
        .footer-data div{
    font-family: iransans!important;
}
    </style>
     <script src="../Themes/Admintheme/Js/Grid.js" type="text/javascript"></script>
    <script type="text/javascript">
        function success(msg) { 
            alert(msg);
        }
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder2" Runat="Server">
    <div class="AdvertiseListUser-pg container fullPage">
        <div class="AdvertiseListUser-page col-md-12 col-sm-12 col-xs-12 noPad">
            <asp:Panel ID="Panel3" runat="server">
                <asp:Panel ID="Panel1" GroupingText="" runat="server">
                    <div class="col-md-6">
                        <h4 class="adv-h4-title">لیست تعرفه قیمت کالا های من
                        </h4>
                    </div>
                    <div class="col-md-6 text-left">
                        <asp:HyperLink CssClass="btn" NavigateUrl="~/SenfProducer.aspx" Style="border-color: purple;margin-right: 15px;" runat="server" ID="hlSetProducer" >درخواست تامین کالای جدید</asp:HyperLink>
                    </div>
                    <div class="col-md-12">
                        <hr />
                    </div>
                </asp:Panel>
                <asp:Panel ID="pnlSearch" CssClass="innerserchdiv col-md-12 col-sm-12 col-xs-12 panel panel-info noPad" runat="server">
                    <div class="panel-heading">
                        <i class="glyphicon glyphicon-search"></i>
                        <span class="panel-title">جست و جو</span>
                    </div>
                    <div class="panel-body form-inline">
                        <div class="form-group col-md-3 col-sm-3 col-xs-12" style="display: grid;">
                            <label>عنوان</label>
                            <asp:TextBox ID="txtTitle" CssClass="form-control" runat="server"></asp:TextBox>
                        </div>
                        <div class="form-group col-md-3 col-sm-3 col-xs-12" style="display: grid;">
                            <label>دسته بندی</label>
                            <asp:DropDownList ID="drpCategory" IncrementalFilteringMode="Contains" CssClass="form-control" runat="server"></asp:DropDownList>
                        </div>
                        <div class="form-group col-md-3 col-sm-3 col-xs-12" style="display: grid;">
                            <label>وضعیت</label>
                            <asp:DropDownList ID="drpStatus" IncrementalFilteringMode="Contains" CssClass="form-control" runat="server">
                                <asp:ListItem Selected="True" Text="انتخاب کنید" Value="-2"></asp:ListItem>
                                <asp:ListItem Text="در انتظار تایید" Value="-1"></asp:ListItem>
                                <asp:ListItem Text="تایید شده" Value="1"></asp:ListItem>
                                <asp:ListItem Text="تایید نشده" Value="0"></asp:ListItem>
                            </asp:DropDownList>
                        </div>
                        <div class="text-center" style="margin-top: 2%;">
                            <asp:Button ID="btnSubmit" CssClass="btn btn-primary" runat="server" Text="جست و جو" OnClick="btnSubmit_Click" />
                        </div>
                    </div>
                </asp:Panel>
                &nbsp;
                <asp:Panel ID="Panel2" GroupingText=" " runat="server" CssClass="table-responsive">
                    <asp:UpdatePanel ID="UpdatePanel" runat="server" UpdateMode="Conditional">
                        <ContentTemplate>
                            <asp:UpdateProgress ID="updateProgress" runat="server">
                                <ProgressTemplate>
                                    <div>
                                        <div class="raDiv">
                                        </div>
                                        <div class="raTransp">
                                        </div>
                                    </div>
                                </ProgressTemplate>
                            </asp:UpdateProgress>
                            <asp:HiddenField ID="hfId" runat="server" />
                            <asp:GridView ID="grdSenfProduct" runat="server" PagerStyle-CssClass="FooterGrid" AllowPaging="True" CssClass="grid table table-bordered"
                                PagerSettings-Visible="false" Width="100%" HeaderStyle-CssClass="HeadGrid" AutoGenerateColumns="False" ShowHeader="true"
                                DataKeyNames="Id" OnRowCommand="grdSenfProduct_RowCommand" ForeColor="#333333" GridLines="None" CellPadding="4"
                                PagerSettings-PageButtonCount="10" PageSize="10">
                                <AlternatingRowStyle BackColor="White" ForeColor="#284775" />
                                <Columns>
                                    <asp:BoundField DataField="RowNumber" HeaderText="ردیف" SortExpression="RowNumber" />
                                    <asp:TemplateField HeaderText="وضعیت">
                                        <ItemTemplate>
                                            <asp:Label runat="server" ID="lblStatuseDesc" Text='<%# Eval("StatusDesc") %>' />
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:BoundField DataField="CategoryTitle" HeaderText="گروه محصول" />
                                    <asp:BoundField DataField="MainDesc" HeaderText="عنوان محصول" />
                                    <asp:TemplateField HeaderText="تاریخ ثبت">
                                        <ItemTemplate>
                                            <asp:Label runat="server" ID="lblCDate" Text='<%# Function.ConvertToShamsi(Convert.ToDateTime(Eval("CreateDate").ToString())) %>' />
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="تاریخ بروزرسانی">
                                        <ItemTemplate>
                                            <asp:Label runat="server" ID="lblUDate" Text='<%# Function.ConvertToShamsi(Convert.ToDateTime(Eval("UpdateDate").ToString())) %>' />
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:BoundField DataField="Price" HeaderText="مبلغ" />
                                    <asp:TemplateField>
                                        <ItemTemplate>
                                            <asp:ImageButton ID="imgCancel" runat="server" ImageUrl="~/Themes/Public/img/no.png" Width="15px" Height="15px" 
                                                ToolTip="لغو تامین کنندگی کالا" CommandArgument='<%# Eval("Id").ToString() %>' CommandName="CancelRow"
                                                Visible='<%# Convert.ToBoolean(Eval("IsActive")) %>' />
                                            <asp:ImageButton ID="imgOk" runat="server" ImageUrl="~/Themes/Public/img/yes.png" Width="15px" Height="15px" 
                                                ToolTip="فعال کردن تامین کنندگی کالا" CommandArgument='<%# Eval("Id").ToString() %>' CommandName="ActiveRow"
                                                Visible='<%# !Convert.ToBoolean(Eval("IsActive")) %>' />
                                            <asp:ImageButton ID="imgRefresh" runat="server" CommandArgument='<%# Eval("Id").ToString()%>'
                                                ImageUrl="~/Themes/Public/img/refresh.png" Width="15px" Height="15px" ToolTip="بروزرسانی" CommandName="RefreshRow" />
                                            <asp:ImageButton ID="btnEdit" CommandName="EditRow" runat="server" ImageUrl="~/Themes/Admintheme/Image/Grid/edit.png"
                                                Width="15px" Height="15px" ToolTip="ویرایش" CommandArgument='<%# Eval("Id").ToString()%>' />
                                        </ItemTemplate>
                                        <ItemStyle></ItemStyle>
                                    </asp:TemplateField>
                                </Columns>
                                <EditRowStyle BackColor="#999999" />
                                <FooterStyle BackColor="#5D7B9D" Font-Bold="True" ForeColor="White" />
                                <PagerSettings Position="TopAndBottom" />
                                <PagerStyle BackColor="#284775" CssClass="FooterGrid" ForeColor="White" HorizontalAlign="Center" />
                                <RowStyle BackColor="#F7F6F3" ForeColor="#333333" />
                                <SelectedRowStyle BackColor="#E2DED6" Font-Bold="True" ForeColor="#333333" />
                                <SortedAscendingCellStyle BackColor="#E9E7E2" />
                                <SortedAscendingHeaderStyle BackColor="#506C8C" />
                                <SortedDescendingCellStyle BackColor="#FFFDF8" />
                                <SortedDescendingHeaderStyle BackColor="#6F8DAE" />
                            </asp:GridView>
                            <asp:HiddenField runat="server" ID="hfPageIndex" />
                            <div class="footer-data">
                                <asp:PlaceHolder ID="Pg" runat="server">
                                    <custom:Pager ID="custPager" runat="server" OnPageChanged="custPager_PageChanged" />
                                </asp:PlaceHolder>
                            </div>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </asp:Panel>
            </asp:Panel>
        </div>
    </div>
    <script type="text/javascript">
        function fail(msg) {
            alert(msg);
        }
    </script>
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
</asp:Content>
<asp:Content ID="Content4" ContentPlaceHolderID="ContentPlaceHolder3" Runat="Server">
</asp:Content>