<%@ Control Language="C#" AutoEventWireup="true" CodeFile="BlogPostsTitleAndPic.ascx.cs" Inherits="Module_BlogPostsTitleAndPic" %>

<div data-aos="fade-up" data-aos-duration="300" data-aos-anchor-placement="top-bottom" data-aos-once="true">
    <div class="row">
        <asp:Repeater ID="RpNews" OnItemCreated="RpNews_ItemCreated" runat="server">
            <ItemTemplate>
                <div class="col-article col-lg-3 col-md-3 col-sm-6 col-xs-12">
                    <article class="news-item">
                        <asp:HyperLink runat="server" ID="Url">
                            <div class="news-image" id="dvimage" runat="server">
                            </div>
                            <h3 class="news-title"><%#Eval("Title")%></h3>
                        <span
                        class="news-date"><i></i><%#Helper.GetFarsiDate(Eval("CreatDate").ToString(),false).ToString()%> </span>
                        </asp:HyperLink>

                    </article>
                </div>

            </ItemTemplate>
        </asp:Repeater>
    </div>
</div>
