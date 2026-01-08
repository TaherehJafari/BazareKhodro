<%@ Control Language="C#" AutoEventWireup="true" CodeFile="NewsSummeryAndDate.ascx.cs" Inherits="Module_NewsSummeryAndDate" %>



<div class="aiu-news-large-img">
    <div class="row">
        <asp:Repeater ID="RpNews" OnItemCreated="RpNews_ItemCreated" runat="server">
            <ItemTemplate>
                <div
                    class="news-block col-md-4 col-sm-6 col-xs-12">
                    <div class="news-info">
                        <div class="news-container">
                            <div class="news-image"  id="dvimage" runat="server" >
                            </div>
                          
                            <div
                                class="news-title">
                                <asp:HyperLink runat="server" ID="Url">
                                         <%#Eval("Title")%>
                           
                                </asp:HyperLink>


                            </div>
                            <p class="news-abstract">
                                <%#Eval("Summary")%>
                            </p>
                        </div>
                    </div>
                    <span
                        class="news-date"><i></i><%#Helper.GetFarsiDate(Eval("CreatDate").ToString(),false).ToString()%> </span>
                    <asp:HyperLink CssClass="news-readmore" runat="server" ID="Url2">
                                       بیشتر بدانید ...
                           
                    </asp:HyperLink>

                </div>

            </ItemTemplate>
        </asp:Repeater>
    </div>
</div>
