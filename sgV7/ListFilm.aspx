<%@ Page Title="" Language="C#" AutoEventWireup="true" CodeFile="ListFilm.aspx.cs" Inherits="ListFilm" %>

<%@ Register Src="~/Module/Info.ascx" TagName="Info" TagPrefix="Info" %>
<%@ Register Src="~/Module/Paging.ascx" TagName="Paging" TagPrefix="Paging" %>
<%@ Register Src="~/Module/Films.ascx" TagPrefix="Films" TagName="Films" %>



<asp:content id="Content1" contentplaceholderid="head" runat="Server">
    <link href='<%= ResolveUrl("~/Themes/Public/Paging/ListFilm.css")%>' rel="stylesheet" />
   
</asp:content>


<asp:content id="Content2" contentplaceholderid="ContentPlaceHolder2" runat="Server">
<div class="ListFilm-pg container fullPage">
        <div class="col-md-12 col-sm-12 col-xs-12 noPad main-film">
            <div class="col-md-12 noPad">
                <h3 class="title-ListFilm titr-pg"><%=Resources.Resource.Videos %></h3>
            </div>
            <div class="col-md-12 mt-10" id="listgalleryTitle">
                <asp:HyperLink ID="hfRoot" runat="server"></asp:HyperLink>
            </div>
            <div class="col-md-12 mt-10">
                <Info:Info runat="server" ID="Info2" PublicId="12" />
            </div>
            <div class="listFilm col-md-12">
            
                  <Films:Films runat="server" ID="LisALLtFilms" /> <%--Param=",Summery"--%>
                    <Paging:Paging runat="server" ID="PageId" />
                        
            </div>
        </div>
    </div>



    
</asp:content>
<%--<asp:content id="Content3" contentplaceholderid="ContentPlaceHolder3" runat="Server">
    <div class="ListFilm-pg container fullPage">
        <div class="col-md-10 col-sm-12 col-xs-10 noPad main-film">
            <div class="col-md-12 noPad">
                <h3 class="titr-pg"><%=Resources.Resource.Videos %></h3>
            </div>
            <div class="col-md-12 mt-10" id="listgalleryTitleHolder3">
                <asp:HyperLink ID="hfRootHolder3" runat="server"></asp:HyperLink>
            </div>
            <div class="col-md-12 mt-10">
                <Info:Info runat="server" ID="Info1" PublicId="12" />
            </div>
            <div class="listFilm col-md-12">
            
                  <Films:Films runat="server" ID="LisALLtFilmsHolder3" /> 
                    <Paging:Paging runat="server" ID="PageIdHolder3" />
                        
            </div>
        </div>
    </div>
</asp:content>--%>


