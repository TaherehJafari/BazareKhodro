<%@ Control Language="C#" AutoEventWireup="true" CodeFile="Concert_SearchPanel.ascx.cs" Inherits="Module_Concert_SearchPanel" %>

    <link href='<%= ResolveUrl("~/Themes/Public/Paging/ListProduct.css")%>' rel="stylesheet" />

  <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
<asp:PlaceHolder ID="plcSearch"  runat="server">
    <div class="panel panel-primary">
       
        <div class="panel-body">
            <asp:UpdatePanel ID="updatePanelList" runat="server" UpdateMode="Conditional">
                <ContentTemplate>
                    <asp:UpdateProgress ID="updateProgress1" runat="server">
                        <ProgressTemplate>
                            <div class="divWaiting2" id="divWaiting">
                                <div class="loadmtn">
                                    <asp:Image ID="imgWait" Width="65px" Height="65px" runat="server" ImageAlign="Middle" ImageUrl="~/Themes/Admintheme/Image/ajax-loader.gif" />
                                </div>
                            </div>
                        </ProgressTemplate>
                    </asp:UpdateProgress>


                    <asp:Repeater ID="rpPChield" runat="server" OnItemDataBound="rpPChield_ItemDataBound">
                        <ItemTemplate>
                            <div class="Clear" style="border-bottom-width: medium; border-bottom-style: ridge; margin-top: 10px; padding-bottom: 10px" runat="server" id="dvMain" visible="true">
                                <div class="divRight" style="width: 600px">
                                    <div class="DivFieldSection">

                                        <asp:HiddenField ID="hfId" Value='<%#Eval("SearchParamId")%>' runat="server" />
                                        <asp:HiddenField ID="hfType" Value='<%#Eval("Type")%>' runat="server" />

                                        <asp:Label ID="Label1" runat="server" Style="color: #43778f; float: right; font-size: 12pt; font-weight: bold;"
                                            Text='<%# Container.ItemIndex + 1 +")"+Eval("Title")%>'></asp:Label>
                                    </div>
                                </div>
                                <div class="Clear" id="Value">
                                    <asp:Repeater ID="rpValue" runat="server">
                                        <ItemTemplate>
                                            <asp:HiddenField ID="hfIdDetail" Value='<%#Eval("SearchParamValueId")%>' runat="server" />
                                            <asp:CheckBox ID="chbSelect" runat="server"  />
                                            <asp:Label ID="Label1" runat="server" Text='<%#Eval("Title")%>'></asp:Label>



                                            <br />
                                        </ItemTemplate>
                                    </asp:Repeater>
                                </div>
                            </div>
                        </ItemTemplate>
                    </asp:Repeater>


                </ContentTemplate>
            </asp:UpdatePanel>
            <asp:Button runat="server" CssClass="btn btn-success pull-left" ID="btnsearch" Text="<%$Resources:Resource, Search %>" CommandName="Search" Style="margin-top: 10px" />
        </div>
    </div>
</asp:PlaceHolder>

