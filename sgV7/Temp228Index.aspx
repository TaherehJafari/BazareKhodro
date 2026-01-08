<%@ Page Title="" Language="C#" MasterPageFile="~/Temp228Master.master" AutoEventWireup="true" CodeFile="Temp228Index.aspx.cs" Inherits="Temp228Index" %>

<%@ Register Src="~/Module/ProductOffTimer1.ascx" TagName="ProductOffTimer1" TagPrefix="ProductOffTimer1" %>
<%@ Register Src="~/Module/Image.ascx" TagPrefix="Image" TagName="Image" %>
<%@ Register Src="~/Module/Info.ascx" TagPrefix="Info" TagName="Info" %>
<%@ Register Src="~/Module/Box.ascx" TagPrefix="Box" TagName="Box" %>
<%@ Register Src="~/Module/ImageSmallTitl.ascx" TagPrefix="ImageSmallTitl" TagName="ImageSmallTitl" %>
<%@ Register Src="~/Module/Concert_Event.ascx" TagPrefix="Box" TagName="Concert_Event" %>
<%@ Register Src="~/Module/Concert_Event_v2.ascx" TagPrefix="Box" TagName="Concert_Event_v2" %>
<%@ Register Src="~/Module/ImageWithDescription.ascx" TagPrefix="Box" TagName="ImageWithDescription" %>
<%@ Register Src="~/Module/ImageWithDescriptionTemp228.ascx" TagPrefix="Box" TagName="ImageWithDescriptionTemp228" %>



<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>


<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <!------------------ carousel start------------------>
    <section id="home-slider">
        <div class="container">
            <div class="home-slider__wrapper owl-carousel owl-theme owl-rtl">
                <Box:ImageWithDescriptionTemp228 runat="server" ID="ImageWithDescriptionTemp228" PublicId="1" />

            </div>
        </div>
    </section>
    <!------------------ carousel end------------------>
    <!------------------ concerts-list start------------------>
    <section id="concerts-list" class="my-5">
        <div class="concerts-list__wrapper container p-4">
            <ul class="nav concerts-list__nav justify-content-center" id="tab" role="tablist">
                <li class="nav-item px-2">
                    <asp:HyperLink ID="hfCategiryLink" runat="server" class="nav-link active" data-bs-toggle="tab" data-bs-target="#tab-first" role="tab">
                            <span class="nav-link--icon me-2"></span>
                           همه برنامه ها
                         
                    </asp:HyperLink>
                </li>

                <asp:Repeater ID="rpGeneralCategory" runat="server" OnItemCreated="rpGeneralCategory_ItemCreated">
                    <ItemTemplate>
                        <li class="nav-item px-2">
                            <asp:HyperLink ID="hfCategiryLink" runat="server" class="nav-link" data-bs-toggle="tab" role="tab">
                            <span class="nav-link--icon me-2"></span>
                                <%#Eval("Title").ToString() %>
                            </asp:HyperLink>
                        </li>
                    </ItemTemplate>
                </asp:Repeater>

            </ul>
            <div id="tabContent" class="tab-content">
                <div class="tab-pane fade show active" id="tab-first" role="tabpanel">
                    <asp:Repeater ID="rpTabfirst" runat="server" OnItemCreated="rpTabfirst_ItemCreated">
                        <ItemTemplate>
                            <asp:Literal ID="ltrTitle" runat="server"></asp:Literal>
                            <asp:PlaceHolder ID="plcEvents" runat="server"></asp:PlaceHolder>
                            <%--  <Box:Concert_Event_v2 runat="server" ID="Concert_Event_v2" ShowCategoryName="false" CategoryId='<%#Int32.Parse(Eval("EventCatID").ToString()) %>'/>--%>
                        </ItemTemplate>
                    </asp:Repeater>

                </div>

                <asp:Repeater ID="rpTabItem" runat="server">
                    <ItemTemplate>
                        <div class="tab-pane fade" id='<%# "tab-"+ Eval("Id").ToString() %>' role="tabpanel">
                            <ul class="d-flex flex-wrap justify-content-center">
                                <asp:PlaceHolder id="PlcEvent" runat="server"></asp:PlaceHolder>
                                <%--<Box:Concert_Event_v2 runat="server" ID="Concert_Event_v1" ShowCategoryName="false" CategoryId='<%#Int32.Parse(Eval("Id").ToString()) %>' />--%>
                            </ul>
                        </div>
                    </ItemTemplate>
                </asp:Repeater>

            </div>
        </div>
    </section>
</asp:Content>

