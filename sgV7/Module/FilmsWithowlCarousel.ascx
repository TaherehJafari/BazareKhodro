<%@ Control Language="C#" AutoEventWireup="true" CodeFile="FilmsWithowlCarousel.ascx.cs" Inherits="Module_FilmsWithowlCarousel" %>
<%@ Register Src="~/Module/Info.ascx" TagPrefix="Info" TagName="Info" %>



<div id="divLevel1" runat="server">
    <asp:Repeater runat="server" ID="RpFilm" OnItemCreated="RpFilm_ItemCreated">
        <ItemTemplate>

            <div class="item">
                <div class=' <%#RowClass %> '>


                    <div class=' <%#CssClass %> '>
                        <div id="divShowPattern" runat="server" visible="false">
                            <span class="pattern-bg"></span>
                            <span class="pattern-bg" style="margin-right: -1rem; background-image: none;"></span>
                        </div>
                        <video poster=' <%#"/Upload/Film/Large/" + Eval("Image").ToString()%>' src=' <%# "/Upload/Film/Video/"+Eval("ValueType").ToString() %> ' controls class=' <%#VideoClass %> '></video>
                        <div id="divShowBorder" runat="server" visible="false">
                            <span class="red-border">
                                <!-- Red Border -->
                            </span>
                        </div>
                    </div>
                  <%#Eval("Description")%>
                    
                </div>
            </div>





        </ItemTemplate>
    </asp:Repeater>
</div>
