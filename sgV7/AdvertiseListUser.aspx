<%@ Page Title="" Language="C#" AutoEventWireup="true" CodeFile="AdvertiseListUser.aspx.cs" Inherits="AdvertiseListUser" %>

<%@ Register Src="~/Module/AdvertiseButton.ascx" TagPrefix="uc1" TagName="AdvertiseButton" %>
<%@ Register Src="~/Admin/Pager.ascx" TagPrefix="custom" TagName="Pager" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <link href='<%= ResolveUrl("~/Themes/Public/Paging/AdvertiseListUser.css")%>' rel="stylesheet" />
    <script src="../Themes/Admintheme/Js/Grid.js" type="text/javascript"></script>
    <script type="text/javascript">
        function OnTreeViewNodeClick(s, e) {
            $('#<%=hfId.ClientID %>').val(s.focusedKey);
        }
        function success(msg) { 
            alert(msg);
        }
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder2" runat="Server">
    <div class="AdvertiseListUser-pg container fullPage">
        <div class="AdvertiseListUser-page col-md-12 col-sm-12 col-xs-12 noPad">
            <asp:Panel ID="Panel3" runat="server">
                <asp:Panel ID="Panel1" GroupingText="" runat="server">
                    <div class="col-md-6">
                        <h4 class="adv-h4-title">لیست آگهی های من
                        </h4>
                    </div>
                    <div class="col-md-6 text-left">
                        <uc1:AdvertiseButton runat="server" ID="AdvertiseButton" />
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
                        <div class="form-group col-md-4 col-sm-4 col-xs-12">
                            <label>عنوان</label>
                            <asp:TextBox ID="txtTitle" CssClass="form-control" runat="server"></asp:TextBox>
                        </div>
                        <div class="form-group col-md-4 col-sm-4 col-xs-12">
                            <label>دسته بندی</label>
                            <asp:DropDownList ID="drpCategory" IncrementalFilteringMode="Contains" CssClass="form-control" runat="server"></asp:DropDownList>
                        </div>
                        <div class="form-group col-md-4 col-sm-4 col-xs-12">
                            <label>وضعیت</label>
                            <asp:DropDownList ID="drpStatus" IncrementalFilteringMode="Contains" CssClass="form-control" runat="server">
                                <asp:ListItem Selected="True" Text="انتخاب کنید" Value="-2"></asp:ListItem>
                                <asp:ListItem Text="در انتظار تایید" Value="-1"></asp:ListItem>
                                <asp:ListItem Text="تایید شده" Value="1"></asp:ListItem>
                                <asp:ListItem Text="تایید نشده" Value="0"></asp:ListItem>
                            </asp:DropDownList>
                        </div>
                        <div class="text-center">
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
                            <asp:GridView ID="grdAdvertisment" runat="server" PagerStyle-CssClass="FooterGrid" AllowPaging="True" CssClass="grid table table-bordered"
                                PagerSettings-Visible="false" Width="100%" HeaderStyle-CssClass="HeadGrid" AutoGenerateColumns="False" ShowHeader="true"
                                DataKeyNames="Id,CategoryId" OnRowCommand="grdAdvertisment_RowCommand" OnPageIndexChanging="grdAdvertisment_PageIndexChanging"
                                PagerSettings-PageButtonCount="10" PageSize="10" CellPadding="4" ForeColor="#333333" GridLines="None">
                                <AlternatingRowStyle BackColor="White" ForeColor="#284775" />
                                <Columns>
                                    <asp:BoundField DataField="RowNumber" HeaderText="ردیف" SortExpression="RowNumber" />
                                    <asp:TemplateField HeaderText="وضعیت">
                                        <ItemTemplate>
                                            <asp:Label runat="server" ID="lblStatuseDesc" Text='<%# Eval("StatuseDesc") %>' /><br />
                                            <asp:Label runat="server" ID="lblAdminDesc" Text='<%# Eval("AdminDescription") %>' />
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="عکس آگهی">
                                        <ItemTemplate>
                                            <asp:HiddenField runat="server" ID="hfAdvertismentId" Visible="false" Value='<%# Eval("Id") %>' />
                                            <asp:Image ID="Img" ImageUrl='<%# (Eval("Image")!=null && Eval("Image").ToString()!=string.Empty)?("~/Upload/Image/Small/"+Eval("Image")):"~/Themes/Public/img/melk-default.jpg"   %>' Height="50" runat="server" />
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="ویژه">
                                        <ItemTemplate>
                                            <asp:CheckBox ID="chbSpecial" runat="server" Enabled="false" Checked='<%#Convert.ToBoolean(Eval("IsSpecial")) ==true %>' />
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:CheckBoxField DataField="Urgent" HeaderText="فوری" />
                                    <asp:BoundField DataField="Title" HeaderText="نام آگهی" />
                                    <asp:TemplateField HeaderText="هزینه آگهی">
                                        <ItemTemplate>
                                            <asp:Label runat="server" ID="lblprice" Text='<%# Eval("price") + " " + Eval("PriceUnit") %>' />
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:BoundField DataField="CreatDate" HeaderText="تاریخ ثبت" />
                                    <asp:BoundField DataField="RefreshDate" HeaderText="تاریخ بروزرسانی" />
                                    <asp:BoundField DataField="VisitAdvertise" HeaderText="تعداد مشاهده" NullDisplayText="0" />
                                    <asp:TemplateField HeaderText="مدت زمان آگهی">
                                        <ItemTemplate>
                                            <asp:Label runat="server" ID="lblTimespan" Text='<%# Eval("TimeSpanTitle") %>' />
                                            <asp:Image itemprop="image" title="منقضی شده" ImageUrl="~/Themes/Public/img/monghazi.png" Style="float: left" Width="88px"
                                                Visible='<%# !Convert.ToBoolean(Eval("HasTime")) %>' runat="server" />
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField>
                                        <ItemTemplate>
                                            <asp:ImageButton ID="imgExtended" runat="server" ImageUrl="~/Themes/Public/img/extended-icon.png" Width="15px" Height="15px" 
                                                ToolTip="تمدید آگهی" Visible='<%# !Convert.ToBoolean(Eval("HasTime")) || (Eval("price").ToString() == "0") %>' 
                                                CommandArgument='<%# Eval("Id").ToString()+"-"+ Eval("CategoryId").ToString()%>' data-toggle="modal" data-target="#AdvExtended"
                                               CommandName="ExtendedRow" />
                                            <asp:ImageButton ID="imgRefresh" runat="server" CommandArgument='<%# Eval("Id").ToString()+"-"+ Eval("CategoryId").ToString()%>'
                                                ImageUrl="~/Themes/Public/img/refresh.png" Width="15px" Height="15px" ToolTip="بروزرسانی آگهی" CommandName="RefreshRow"
                                                Visible='<%# Convert.ToBoolean(Eval("HasTime")) %>' />
                                            <asp:ImageButton ID="btnEdit" CommandName="EditRow" runat="server" ImageUrl="~/Themes/Admintheme/Image/Grid/edit.png"
                                                Width="15px" Height="15px" ToolTip="ویرایش آگهی" CommandArgument='<%# Eval("Id").ToString()+"-"+ Eval("CategoryId").ToString()%>' />
                                            <asp:ImageButton ID="imgBtnDelete" OnClientClick="javascript:return selectedRowInGridView(this)"
                                                CommandName="DeleteRow" ImageUrl="~/Themes/Admintheme/Image/Grid/delete.png" ToolTip="حذف آگهی"
                                                CommandArgument='<%# Eval("Id").ToString()+"-"+ Eval("CategoryId").ToString()%>' Width="15px" runat="server" />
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
            <asp:Button ID="Button1" runat="server" Text="Button" style="display:none"  />
            <asp:UpdatePanel runat="server" ID="updatePanelTop" UpdateMode="Conditional" ChildrenAsTriggers="True">
                <ContentTemplate>
                    <div class="modal fade" tabindex="-1" role="dialog" aria-labelledby="AdvExtendedLabel" id="AdvExtended" data-backdrop="static">
                        <div class="modal-dialog AdvExtended" role="document">
                            <div class="modal-content">
                                <div class="modal-header">
                                    <button type="button" class="close" data-dismiss="modal" id="btnCloseEdit" aria-label="Close"><span aria-hidden="true">&times;</span></button>
                                    <h4 class="modal-title" id="AdvExtendedLabel">تمدید آگهی</h4>
                                </div>
                                <div class="modal-body">
                                    <asp:UpdatePanel runat="server">
                                        <ContentTemplate>
                                            <div class="form-group col-md-12 col-sm-12 col-xs-12" id="divDuration">
                                                <div id="divType" runat="server" class="col-md-4 col-sm-4 col-xs-12">
                                                    <asp:Label ID="lblType" runat="server" Text="نوع آگهی"></asp:Label>
                                                    <asp:DropDownList ID="drpType" CssClass="form-group form-control" runat="server" onchange="SetPrice();" DataTextField="Name" DataValueField="Id"
                                                        OnSelectedIndexChanged="drpType_SelectedIndexChanged" AutoPostBack="True">
                                                    </asp:DropDownList>
                                                    <asp:Label runat="server" ID="txtType" Text=""></asp:Label>
                                                </div>
                                                <div id="divTimeSpan" runat="server" class="col-md-4 col-sm-4 col-xs-12">
                                                    <asp:Label ID="lblTimeSpan" runat="server" Text="بازه زمانی "></asp:Label>
                                                    <asp:DropDownList ID="drpTimeSpan" CssClass="form-group form-control" runat="server" onchange="SetPrice();" DataTextField="Name" DataValueField="Id">
                                                    </asp:DropDownList>
                                                    <asp:Label runat="server" ID="txtTimeSpan" Text=""></asp:Label>
                                                </div>
                                                <div id="divCost" runat="server" class="form-group col-md-4 col-sm-4 col-xs-12">
                                                    <div class="col-md-12 col-sm-12 col-xs-12 alert alert-info alert-pay">
                                                        <asp:Label ID="Label3" runat="server" Text="هزینه آگهی : "></asp:Label>
                                                        <asp:Label ID="lblPrice" runat="server" Text="0"></asp:Label>
                                                    </div>
                                                </div>
                                            </div>
                                            <div id="divBank" runat="server" style="display: none" class="DivFieldsContainerSection alrigt form-group col-md-3 col-sm-3 col-xs-12">
                                                <div id="Div4" class="alrigt firstselect">
                                                    <span>انتخاب نوع درگاه</span>
                                                    <asp:DropDownList ID="drpPayment" runat="server" DataTextField="Text" DataValueField="Id" Font-Size="13px" class="form-control">
                                                    </asp:DropDownList>
                                                    <asp:HiddenField ID="hfPMethod" runat="server" />
                                                    <asp:HiddenField ID="hfAdvId" runat="server" />
                                                </div>
                                            </div>
                                            <div><asp:Button runat="server" ID="btnExtended" class="btn btn-success" Text="تمدید آگهی" OnClick="btnExtended_Click" /></div>
                                        </ContentTemplate>
                                        <Triggers>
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
            </asp:UpdatePanel>
        </div>
    </div>
    <script type="text/javascript">
        function fail(msg) {
            alert(msg);
        }
        function CloseAdvExt(msg) {
            alert(msg);
            btnCloseEdit.click();
        }
        function SetPrice() {
            var tyId = $("#<%=drpType.ClientID %>").val();
            var tsId = $("#<%=drpTimeSpan.ClientID %>").val();

            if (tyId != -1 && tsId != -1) {
                $.ajax({
                    type: "POST",
                    contentType: "application/json; charset=utf-8",
                    url: "NewAdvertise.aspx/GetAdvPrice",
                    data: '{"TypeId":"' + tyId + '","TimeSpanId":"' + tsId + '"}',
                    dataType: "json",
                    success: function (data) {
                        var price = data.d;
                        if (price != "-1") {
                            $("#<%=divBank.ClientID %>").css("display", "inline");
                            $("#<%=lblPrice.ClientID %>").html(price);
                        }
                        else {
                            $("#<%=divBank.ClientID %>").css("display", "none");
                            $("#<%=lblPrice.ClientID %>").html('---');
                        }
                    },
                    error: function (result) {
                        alert('عملیات تعیین قیمت آگهی با خطا مواجه شد');
                    }
                });
            }
        }
    </script>
</asp:Content>

