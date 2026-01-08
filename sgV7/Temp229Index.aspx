<%@ Page Title="" Language="C#" MasterPageFile="~/Temp229Master.master" AutoEventWireup="true" CodeFile="Temp229Index.aspx.cs" Inherits="Temp229Index" %>

<%@ Register Src="~/Module/ProductOffTimer1.ascx" TagName="ProductOffTimer1" TagPrefix="ProductOffTimer1" %>
<%@ Register Src="~/Module/Image.ascx" TagPrefix="Image" TagName="Image" %>
<%@ Register Src="~/Module/Info.ascx" TagPrefix="Info" TagName="Info" %>
<%@ Register Src="~/Module/Box.ascx" TagPrefix="Box" TagName="Box" %>
<%@ Register Src="~/Module/ImageSmallTitl.ascx" TagPrefix="ImageSmallTitl" TagName="ImageSmallTitl" %>
<%@ Register Src="~/Module/Concert_Event.ascx" TagPrefix="Box" TagName="Concert_Event" %>
<%@ Register Src="~/Module/ImageWithDescription.ascx" TagPrefix="Box" TagName="ImageWithDescription" %>
<%@ Register Src="~/Module/ImageWithDescription_swiper.ascx" TagPrefix="Box" TagName="ImageWithDescription_swiper" %>
<%@ Register Src="~/Module/Concert_Event_v3.ascx" TagPrefix="Box" TagName="Concert_Event_v3" %>





<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>


<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <%-- بنر--%>
    <Box:ImageWithDescription_swiper runat="server" ID="ImageWithDescription_swiper" PublicId="1" />
    <%-- بنر--%>
    <%-- دسته بندی برنامه ها--%>
    <div class="breadcrumb-container">
        <ul>
            <li>
                <a id="hfAllCategiryLink" href="#tab-first" role="tab" data-toggle="tab">
                    <span>
                        <img src="/Upload/Concert/EventCat/" alt="" height="30">
                    </span>
                    همه برنامه ها</a>
            </li>
            <asp:Repeater ID="rpGeneralCategory" runat="server" OnItemCreated="rpGeneralCategory_ItemCreated">
                <ItemTemplate>
                    <li>
                        <asp:HyperLink ID="hfCategiryLink" runat="server" role="tab" data-toggle="tab">
                            <span>
                                <img src='<%#"/Upload/Concert/EventCat/"+Eval("Pic").ToString() %>' alt="" height="30">
                            </span>
                                <%#Eval("Title").ToString() %>
                        </asp:HyperLink>
                    </li>
                </ItemTemplate>
            </asp:Repeater>


        </ul>
    </div>
    <%-- دسته بندی برنامه ها--%>
    <div id="tabContent" class="tab-content">
        <div class="tab-pane  active" id="tab-first" role="tabpanel">
            <div class="self-container">
                <div class="cards-container">
                    <Box:Concert_Event_v3 runat="server" ID="Concert_Event_v3" />
                </div>
            </div>
        </div>
        <asp:Repeater ID="rpTabItem" runat="server" OnItemCreated="rpTabItem_ItemCreated">
            <ItemTemplate>
                <div class="tab-pane fade" id='<%# "tab-"+ Eval("EventCatID").ToString() %>' role="tabpanel">
                    <div class="self-container">
                        <div class="cards-container">
                            <asp:PlaceHolder ID="PlcEvent" runat="server"></asp:PlaceHolder>

                        </div>
                    </div>
                </div>
            </ItemTemplate>
        </asp:Repeater>
    </div>

</asp:Content>

