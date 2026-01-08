<%@ Control Language="C#" AutoEventWireup="true" CodeFile="Concert_Event.ascx.cs" Inherits="Module_Concert_Event" %>
<%@ Register Src="~/Module/CountdownTimer.ascx" TagPrefix="uc1" TagName="CountdownTimer" %>


<%--<link href='<%=ResolveUrl("../Themes/ModuleCss/Concert_Event.css")%>' rel="stylesheet" />--%>


<h2  class="concert-cat">
<asp:Label ID="ListTitle" runat="server" Text="لیست برنامه ها"></asp:Label></h2>
<asp:Repeater ID="RpEvents" runat="server" OnItemCreated="RpEvents_ItemCreated"  OnItemDataBound="RpEvents_ItemDataBound" >
    <ItemTemplate>
        
        <%--  CheckForFinishReseveTime(DateTime.Parse(Eval("SellEndDate").ToString()),Eval("SelEndTime").ToString()--%>
        <asp:HyperLink ID="hfLink" runat="server">
            <div class="thumbnail block-thumbnail col-md-12">

                <asp:Image ID="Image2" ImageUrl='<%# Eval("Image").ToString()!=""?((Eval("Image").ToString().ToLower().StartsWith("http")) ? Eval("Image") : ("~/Upload/Image/Large/"+Eval("Image").ToString())):"~/Themes/Admintheme/Image/concert-default.jpg"  %>' class="list-concert-img" runat="server" />
                <asp:Image ID="ImgSoldOut" Visible="false" ImageUrl="../Themes/Concert/images/sold-out.png" class="soldOut" runat="server" />
                <div class="detail-list-concert col-md-12">
                    <h5 class="title-concert"><%#Eval("EventName").ToString()%> </h5>
                    <%--  <div><%#"شروع رزرو بلیت :"+ Eval("ShamsiDate").ToString()%></div>--%>
                    <div class="block-sans">
                        
                        <div id="spnSans" runat="server" visible='<%#Eval("SansTime").ToString().Length>0?true:false%>' class="spnSans">
                            <span class="block-sans2">
                                <%#GetEventDayTime2(Eval("SansTime").ToString())%>
                            </span>
                        </div>
                        <span class="block-sans1">
                            <%#Eval("Name").ToString() %>
                        </span>
                    </div>

                   <div class="btn btn-success" style="width: 100%;">خرید بلیت</div>
                    <asp:Label ID="LblActive" Visible="false" runat="server" class="endTime"></asp:Label>
                       <div class="div-off text-center" runat="server" visible='<%#Eval("Discount").ToString().Length>0?true:false%>' >
                        <asp:Label ID="Label2" runat="server" class="sale-off"><%#"%"+ Eval("Discount")+ "تخفیف "%></asp:Label>
                    </div>
                    <div id="divCommingSoon" runat="server" visible="true">
                          <asp:PlaceHolder ID="plcCounter" Visible="false" runat="server"></asp:PlaceHolder>
                          <asp:Label ID="LblComingSoon" runat="server" Visible="false" CssClass="comming-soon-Rate" Text="   به زودی..."> </asp:Label>
                    </div>
           
                    
                </div>
            </div>
        </asp:HyperLink>

    </ItemTemplate>
    <FooterTemplate>
           <asp:Label ID="lblErrorMsg" runat="server" CssClass="errMsg alert alert-danger" style="display:block;text-align:center"  Visible="false">  </asp:Label>
    </FooterTemplate>
</asp:Repeater>

<script src='<%= ResolveUrl("../Themes/Concert/script/grids.js")%>' type="text/javascript"></script>
<script type="text/javascript">
    $(document).ready(function () { $(".thumbnail .detail-list-concert").equalHeight() });
</script>
<%--<script type="text/javascript">
    $(document).ready(function () { $(".thumbnail .detail-list-concert").responsiveEqualHeightGrid() });
</script>--%>

