<%@ Control Language="C#" AutoEventWireup="true" CodeFile="ImagewithDiv.ascx.cs" Inherits="Module_ImagewithDiv" %>

<%--ماژول نمایش تصویر است--%>
<asp:Repeater ID="rpImage" runat="server" OnItemCreated="rpImage_ItemCreated">
    <ItemTemplate>
        <div class='<%# div1Class  %>'>
            <div class='<%# div2Class  %>'>
               <div class='<%# div3Class  %>'>
                    <%--متن بنر--%>
                  <%#Eval("Description")%>
                </div>

            </div>
        </div>
        <%--تصویر بنر--%>
        
         <asp:Image ID="Image1" runat="server" style='<%# "aspect-ratio:"+ Width +" / "+ Height %>' Width='<%#Unit.Parse(Width) %>' Height='<%#Unit.Parse(Height) %>' ToolTip=' <%#Eval("Title")%>' ImageUrl='<%# (Eval("Image").ToString().ToLower().StartsWith("http")) ? Eval("Image") : ("~/Upload/Image/Large/"+ Eval("Image")) %>' AlternateText='<%#Eval("Title") %>' class='<%#Cssclass %>'></asp:Image>
       
       
    </ItemTemplate>
</asp:Repeater>


