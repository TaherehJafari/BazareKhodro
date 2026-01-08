<%@ Page Title="" Language="C#" MasterPageFile="~/Temp233Master.master" AutoEventWireup="true" CodeFile="Temp233Index.aspx.cs" Inherits="Temp233Index" %>

<%--<%@ Register Src="~/Module/ProductOffTimer1.ascx" TagName="ProductOffTimer1" TagPrefix="ProductOffTimer1" %>
<%@ Register Src="~/Module/Image.ascx" TagPrefix="Image" TagName="Image" %>
<%@ Register Src="~/Module/ImageWithTimer.ascx" TagPrefix="Image" TagName="ImageWithTimer" %>
<%@ Register Src="~/Module/Concert_Event_TicketRate_TopImage.ascx" TagPrefix="Concert" TagName="Concert_Event_TicketRate_TopImage" %>
<%@ Register Src="~/Module/Info.ascx" TagPrefix="Info" TagName="Info" %>
<%@ Register Src="~/Module/Cinema_Event_TopImage.ascx" TagPrefix="Cinema" TagName="Cinema_Event_TopImage" %>
<%@ Register Src="~/Module/Box.ascx" TagPrefix="Cinema" TagName="Box" %>
--%>




<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
  
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <section class="inner-container">

        <div class="header">
            <div class="row">
                <div class="col-md-4 col-sm-12 col-xs-12">
                      <h2>لیست برنامه های اکران شده</h2>
                </div>
                <div class="col-md-8 col-sm-12 col-xs-12">
                     <div class="days-container">
                <asp:Repeater ID="RpEvents" runat="server">
                    <itemtemplate>
                        <div class="col-md-2-c col-sm-12 col-xs-12">
                        <asp:LinkButton class='<%#"days-card "+Eval("ActiveDay").ToString()%>' OnCommand="btnSelect_Click" CommandArgument='<%# DataBinder.Eval(Container.DataItem, "MiladiDate").ToString()+"~"+Container.ItemIndex.ToString() %>' runat="server">
                            <span class="day"><%# Eval("NameOFDay")%></span>
                            <span class="date"><%#Eval("NumberOFDay")+" "+Eval("MonthOFDay")%></span>
                        </asp:LinkButton>
                            </div>
                    </itemtemplate>

                </asp:Repeater>
            </div>
                </div>
            </div>
          
           
        </div>

        <!-- cards -->
         <div class="row">
        <div class="movie-container">
            <asp:Repeater ID="RpEventday" runat="server" OnItemDataBound="RpEventday_ItemDataBound">
                <itemtemplate>
                   
                    <div class="col-md-3 col-sm-12 col-xs-12">
                    <div class="movie-card">
                        <asp:Image ID="Image2" ImageUrl='<%# Eval("Image").ToString()!=""?((Eval("Image").ToString().ToLower().StartsWith("http")) ? Eval("Image") : ("~/Upload/Image/Large/"+Eval("Image").ToString())):"~/Themes/Admintheme/Image/concert-default.jpg"  %>' class="list-concert-img" runat="server" />
                        <asp:Image ID="ImgSoldOut" Visible="false" ImageUrl="../Themes/Concert/images/sold-out.png" class="soldOut" runat="server" />
                        <h3 class="movie-title"><%#Eval("EventName").ToString()%> </h3>
                       <asp:HyperLink ID="hfLink" CssClass="movie-btn" runat="server">انتخاب سانس</asp:HyperLink>
                       </div>
                    </div>
                       
                </itemtemplate>
                
            </asp:Repeater>
            </div>
        </div>
        <div>
              <asp:Label ID="lblErrorMsg" runat="server" Text="رکوردی برای نمایش وجود ندارد ." CssClass="errMsg alert alert-danger" Style="display: block; text-align: center" Visible="false">  </asp:Label>
        </div>
    </section>

</asp:Content>

