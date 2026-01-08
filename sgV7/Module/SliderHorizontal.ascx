<%@ Control Language="C#" AutoEventWireup="true" CodeFile="SliderHorizontal.ascx.cs" Inherits="Module_SliderHorizontal" %>
<link href='<%=ResolveUrl("../Themes/slider/SliderHorizontal/css/style.css")%>' rel="stylesheet" />

<div class="jg-slider2">
    <div class="big">
        <ul>
            <asp:Repeater ID="repListImage" OnItemDataBound="repListImage_ItemDataBound" runat="server">
                <ItemTemplate>
                    <li>
                        <a href='<%# Eval("Adress") %>'>
                            <img src='<%#"../Upload/Image/Large/"+ Eval("Image") %>'>
                        </a>
                    </li>
                </ItemTemplate>
            </asp:Repeater>
        </ul>
    </div>
    <div class="small">
        <ul>
            <asp:Repeater ID="repListImageSmall" runat="server">
                <ItemTemplate>
                    <li>
                        <span><%# Eval("Title") %></span>
                        <img src='<%#"../Upload/Image/Small/"+ Eval("Image") %>'>
                    </li>
                </ItemTemplate>
            </asp:Repeater>
        </ul>
    </div>
</div>


<script src="../Themes/slider/SliderHorizontal/js/jgSlider.js"></script>
<script>
    jQuery(".jg-slider2").jgSlider({ effect: "top", mouseOverStop: true });
</script>

