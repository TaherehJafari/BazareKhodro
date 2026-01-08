<%@ Control Language="C#" AutoEventWireup="true" CodeFile="Concert_CounselingCenters.ascx.cs" Inherits="Module_Concert_CounselingCenters" %>
<%@ Register Src="~/Module/Rating.ascx" TagPrefix="uc1" TagName="Rating" %>
<%--<link href='<%=ResolveUrl("../Themes/ModuleCss/Concert_ListHall.css")%>' rel="stylesheet" />--%>

<style>
    .table-active, .table-active > td, .table-active > th {
        background-color: #2176ad;
    }

    .Center {
        font-weight: bold;
        padding-right: 14px;
        line-height: 56px;
        font-size: 18px
    }
</style>
<h2 class="concert-cat">
    <asp:Label ID="ListTitle" runat="server" Text="لیست سالن ها"></asp:Label></h2>


<table class="table table-bordered">
    <thead class="table-active">
        <tr>
            <asp:Literal ID="ltrTh" runat="server"></asp:Literal>
        </tr>
    </thead>
    <tbody>
        <asp:Literal ID="ltrTitle" Visible="false" runat="server"></asp:Literal>
        <asp:Literal ID="lblDescription" runat="server"></asp:Literal>

        <asp:Repeater ID="RpCounselingCenters" runat="server" OnItemDataBound="RpCounselingCenters_ItemDataBound" >
            <ItemTemplate>
                <asp:Label ID="lblHallId" runat="server" Visible="false" Text='<%# Eval("HallId") %>'></asp:Label>
                <div id="divHall" runat="server">
                    <tr>
                        <td>
                            <asp:Label ID="lblRadif" runat="server" Text='<%# Eval("RowNumber").ToString()%>'></asp:Label>
                            <asp:Label ID="lblCommentstatus" Visible="false" runat="server" Text='<%# Eval("CommentStatusId").ToString()%>'></asp:Label>
                        </td>
                        <td style='<%#(SearchType=="0" )?"display:none": "" %>'>
                            <asp:Label ID="lblCenterName" runat="server" Text='<%# Eval("HallName") %>'></asp:Label></td>
                        <td style='<%#(SearchType=="2" )?"display:none": "" %>'>
                            <asp:Label ID="lblCouncelingName" runat="server" Text='<%# Eval("ConsultName") %>'></asp:Label></td>
                        <td style='<%#(SearchType=="1" )?"display:none": "" %>'><%--||SearchType=="2"--%>
                            <asp:Label ID="lblSpecialName" runat="server" Text='<%# Eval("AllSpecialtyTitle") %>'></asp:Label></td>
                        <td style='<%#(SearchType=="2" )?"display:none": "" %>'>
                            <asp:Label ID="lblDgree" runat="server" Text='<%# Eval("Resume") %>'></asp:Label></td>
                        <%-- <td style='<%#(SearchType=="2")?"display:none": "" %>'>
                            <asp:Label ID="lblReseum" runat="server" Text='<%# Eval("Resume") %>'></asp:Label></td>--%>
                        <td style='<%#(SearchType=="2")?"display:none": "" %>'>
                            <asp:Label ID="workhistory" runat="server" Text='<%# Eval("Workhistory") %>'></asp:Label></td>
                        <td style='<%#(SearchType=="0"|| SearchType=="1")?"display:none": "" %>'>
                            <asp:Label ID="Label1" runat="server" Text='<%# Eval("address") %>'></asp:Label></td>
                     
                        <td style='<%#(SearchType=="0"|| SearchType=="1")?"display:none": "" %>'>
                            <asp:Label ID="Label2" runat="server" Text='<%# Eval("Tell") %>'></asp:Label></td>
                          <td>
                            <asp:HyperLink ID="hylComment" NavigateUrl='<%# "~/Comments.aspx?CommentStatusId="+Eval("CommentStatusId").ToString()+"&TableIdForComment="+Eval("TableIdForComment").ToString()+"&Name="+Eval("ConsultName").ToString() %>' runat="server">نظرات</asp:HyperLink></td>
                        <td>
                            <asp:HyperLink ID="HyperLink1" NavigateUrl='<%# Eval("SchedulingHall").ToString().Length>0? "~/HallReserve/" + Eval("SchedulingHall"):"" %>' runat="server">روزهای حضور مشاور</asp:HyperLink></td>

                      
                    </tr>
                </div>
            </ItemTemplate>
            <FooterTemplate>

                <asp:Label ID="lblDefaultMessage" runat="server" Text="Sorry, no item is there to show." Visible="false">
                </asp:Label>
            </FooterTemplate>

            <%-- <FooterTemplate>
                <asp:Label ID="lblErrorMsg" runat="server" CssClass="errMsg alert alert-danger" Style="display: block;" Text="رکوردی برای نمایش وجود ندارد" Visible="false">  </asp:Label>
            </FooterTemplate>--%>
        </asp:Repeater>
        
       
    </tbody>
</table>

<script src='<%= ResolveUrl("../Themes/Concert/script/grids.js")%>' type="text/javascript"></script>
<script type="text/javascript">
    $(document).ready(function () { $(".thumbnail .detail-list-concert").responsiveEqualHeightGrid() });
</script>

