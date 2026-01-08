<%@ Page Title="" Language="C#" AutoEventWireup="true" CodeFile="ListNews.aspx.cs" Inherits="ListNews" %>

<%@ Register Src="~/Module/CategoryWithSubCategory.ascx" TagPrefix="uc1" TagName="CategoryWithSubCategory" %>
<%@ Register Src="~/Module/Paging.ascx" TagName="Paging" TagPrefix="Paging" %>
<%@ Register Src="~/Module/News.ascx" TagPrefix="N" TagName="News" %>

<asp:content id="Content1" contentplaceholderid="head" runat="Server">
</asp:content>
<asp:content id="Content2" contentplaceholderid="ContentPlaceHolder2" runat="Server">
    
    <%--remove container for temp223  --%>
    <div class="ListNews-pg container fullPage">
        <div class="col-md-12">
            <div class="col-md-3 listCategory" runat="server" id="Categorydiv">
                <div class="panel panel-primary">
                    <div class="panel-heading"><%=Resources.Resource.NewsTopics %></div>
                    <div class="panel-body">
                        <uc1:CategoryWithSubCategory runat="server" ID="CategoryWithSubCategory" Type="2" />
                    </div>
                </div>
            </div>

            <div id="News" class="col-md-9" runat="server">
                <div class="col-md-12 listNews">
                    <div class="col-md-12 noPad">
                        <h1 class="title-ListNews titr-pg">
                            <asp:Label runat="server" Text="" Id="lblTitle"></asp:Label>
                          </h1>
                    </div> 
                    <div class="col-md-12 col-sm-12 col-xs-12 form-inline form-group search-post">
                        <span><%=Resources.Resource.SearchDes %></span>
                         <asp:TextBox ID="txtSearch" runat="server" class="form-control"></asp:TextBox>
                            <asp:Button ID="btnSearch" runat="server" Text="<%$Resources:Resource, Search %>" OnClick="btnSearch_Click" class="btn btn-success"></asp:Button>
                    </div>                  
                     <N:News runat="server" ID="LisALLtNews" Param=",Summary" />
                    <Paging:Paging runat="server" ID="PageId" />
                </div>
            </div>
        </div>
    </div>

</asp:content>
<asp:content id="Content3" contentplaceholderid="ContentPlaceHolder1" runat="Server">
</asp:content>
<%--<asp:content id="Content4" contentplaceholderid="ContentPlaceHolder3" runat="Server">
    <div class="ListNews-pg container fullPage">
        <div class="col-md-12">
            <div class="col-md-3 listCategory" runat="server" id="CategorydivHolder3">
                <div class="panel panel-primary">
                    <div class="panel-heading"><%=Resources.Resource.NewsTopics %></div>
                    <div class="panel-body">
                        <uc1:CategoryWithSubCategory runat="server" ID="CategoryWithSubCategoryHolder3" Type="2" />
                    </div>
                </div>
            </div>

            <div id="NewsHolder3" class="col-md-9" runat="server">
                <div class="col-md-12 listNews">
                    <div class="col-md-12 noPad">
                        <h1 class="titr-pg">
                            <asp:Label runat="server" Text="" Id="lblTitleHolder3"></asp:Label>
                          </h1>
                    </div> 
                    <div class="col-md-12 col-sm-12 col-xs-12 form-inline form-group search-post">
                        <span>خبر مورد نظر خود را اینجا پیدا کنید.</span>
                         <asp:TextBox ID="txtSearchHolder3" runat="server" class="form-control"></asp:TextBox>
                            <asp:Button ID="btnSearchHolder3" runat="server" Text="جستجو" OnClick="btnSearchHolder3_Click" class="btn btn-success"></asp:Button>
                    </div>                  
                     <N:News runat="server" ID="LisALLtNewsHolder3" Param=",Summary" />
                    <Paging:Paging runat="server" ID="PageIdHolder3" />
                </div>
            </div>
        </div>
    </div>
</asp:content>--%>

