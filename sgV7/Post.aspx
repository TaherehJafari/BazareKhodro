<%@ Page Title="" Language="C#" AutoEventWireup="true" CodeFile="Post.aspx.cs" Inherits="Post" %>

<%@ Register Src="~/Module/CategoryWithSubCategory.ascx" TagPrefix="uc1" TagName="CategoryWithSubCategory" %>

<%@ Reference Control="~/Module/BlogPosts.ascx" %>
<%@ Reference Control="~/Module/BlogPosts100.ascx" %>
<%@ Reference Control="~/Module/BlogPosts-TopImage.ascx" %>
<%@ Reference Control="~/Module/BlogPosts-TopTitleAndImage.ascx" %>
<%@ Reference Control="~/Module/BlogPosts113.ascx" %>
<%@ Register Src="~/Module/Paging.ascx" TagName="Paging" TagPrefix="Paging" %>

<asp:content id="Content1" contentplaceholderid="head" runat="Server">

</asp:content>

<asp:content id="Content2" contentplaceholderid="ContentPlaceHolder2" runat="Server">
    <link href="/Themes/Public/Paging/Post.css" rel="stylesheet" />
    <div class="Post-pg container fullPage">
        <div class="col-md-12 noPad">
         <div class="col-md-3 listCategory" runat="server" id="Categorydiv">
                <div class="panel panel-primary">
                    <div class="panel-heading" ><%=Resources.Resource.Subject %></div>
                    <div class="panel-body">
                        <uc1:CategoryWithSubCategory runat="server" ID="CategoryWithSubCategory" Type="3" />
                    </div>
                </div>
            </div>
            <div id="News" class="col-md-9" runat="server">
                <div class="col-md-12 col-sm-12 col-xs-12  listPost">
                    <div class="col-md-12 noPad">
                        <h1 class="title-Listpost titr-pg">
                            <asp:Label ID="lblTitle" runat="server" Text=""></asp:Label> &nbsp;
                           
                        </h1>
                        
                    </div>
                    <div class="col-md-12 col-sm-12 col-xs-12 form-inline form-group search-post">
                        <span><%=Resources.Resource.SearchDes %></span>
                         <asp:TextBox ID="txtSearch" runat="server" class="form-control"></asp:TextBox>
                            <asp:Button ID="btnSearch" runat="server" Text="<%$Resources:Resource, Search %>"  OnClick="btnSearch_Click" class="btn btn-success"></asp:Button>
                    </div>
                    <asp:PlaceHolder ID="PlcPost" runat="server"></asp:PlaceHolder>
                    <Paging:Paging runat="server" ID="PageId" />
                </div>
            </div>
        </div>
    </div>
</asp:content>

