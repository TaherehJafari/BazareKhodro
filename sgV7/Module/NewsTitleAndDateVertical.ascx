<%@ Control Language="C#" AutoEventWireup="true" CodeFile="NewsTitleAndDateVertical.ascx.cs" Inherits="Module_NewsTitleAndDateVertical" %>



 <div class="col-xs-12">
            <div class="row alerts">
<asp:Repeater ID="RpNews" OnItemCreated="RpNews_ItemCreated" runat="server">
    <ItemTemplate>
         <asp:HyperLink runat="server" ID="Url" data-aos="flip-up" data-aos-delay="0" data-aos-duration="300" data-aos-anchor-placement="bottom-bottom" data-aos-once="true"  CssClass="alert col-xs-12">
                   <h3 class="alertTitle">
                      <%#Eval("Title")%>
                   </h3>
                    <span class="date">
                       <%#Eval("CreatDate")%></span>
                   
                </asp:HyperLink>
               <%-- <a
                    href="https://n1yazdedu.ir/-/اطلاعیه-فوری"
                    class="alert col-xs-12"
                    data-aos="flip-up"
                    data-aos-delay="0"
                    data-aos-duration="300"
                    data-aos-anchor-placement="bottom-bottom"
                    data-aos-once="true">
                    <h3
                        class="alertTitle">اطلاعیه فوری
                    </h3>
                    <span
                        class="date">چهارشنبه،
                                                                                                        ۷ دی ۱۴۰۱</span>
                </a>--%>
        
        <%-- <%# (Container.ItemIndex + ColumCount) % ColumCount == 0 ? "<div class=\"row\">" : string.Empty %>
        <div runat="server" class='<%# "col-md-"+ColumCss+" col-sm-"+ColumCss+" col-xs-12 mb-15" %>'>

            <div class="row alerts">
              
            </div>
        </div>
        <%# (Container.ItemIndex + ColumCount) % ColumCount == ColumCount-1 || count==Container.ItemIndex+1 ? "</div>" : string.Empty %>--%>
    </ItemTemplate>
</asp:Repeater>
                    </div>
        </div>
