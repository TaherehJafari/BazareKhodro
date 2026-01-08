<%@ Control Language="C#" AutoEventWireup="true" CodeFile="SpecialNews.ascx.cs" Inherits="Module_SpecialNews" %>


<asp:Repeater ID="RpNews" OnItemCreated="RpNews_ItemCreated" runat="server"  >
<ItemTemplate>

            <div class="middle">
                         <div class="middle_titleP">
                            <div class="middle_title_text">   
                                 <asp:HyperLink runat="server" ID="Url" > 
    <%#Eval("Title")%>
</asp:HyperLink> 

                            </div>
                            <div class="middle_title_img">
                           <asp:Image ID="Image1" runat="server" ImageUrl='<%#"~/Upload/News/Small/"+ Eval("Image") %>' >
    </asp:Image>
                            </div>
                          </div>

                          <div class="middle_desc">
<asp:Label ID="lblSumery" runat="server" Text="">
     <%#Eval("Sumery")%>
</asp:Label>
    </div>
  </div>

</ItemTemplate>
    
</asp:Repeater>
