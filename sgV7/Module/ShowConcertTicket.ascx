<%@ Control Language="C#" AutoEventWireup="true" CodeFile="ShowConcertTicket.ascx.cs" Inherits="Module_ShowConcertTicket" %>
<%@ Register Src="~/Module/PagingControl.ascx" TagName="PagingControl" TagPrefix="uc1" %>

<link href="../Themes/Concert/css/Chair.css" rel="stylesheet" />

<style type="text/css" media="print">
    div.pageBreak {
        page-break-after: always;
        page-break-inside: avoid;
    }
</style>
<asp:PlaceHolder ID="PlcTicket" Visible="false" runat="server">

    <div class="col-xs-12 text-center center-block" style="margin: 10px 0 10px 0;">
        <asp:Button ID="BtnPdf" runat="server" CssClass="btn btn-primary" ValidationGroup="TicketStatus" OnClick="BtnPdf_Click" Text="دانلود بلیت" />
       
        <input id="BtnPrint" onclick="return PrintPanel();" type="button" class="btn btn-info" style="display:none" value="چاپ بلیت" />

    </div>
    <div class="col-md-12 col-sm-12 col-xs-12 noPad mt-10 text-center">
        <uc1:PagingControl ID="PgNumber" runat="server" PageSize="50" />
    </div>

    <div id="divtoPrint">
        <asp:PlaceHolder ID="PlcTicketPrint" runat="server">

            <asp:Repeater ID="RpTicket" runat="server" OnItemDataBound="RpTicket_ItemDataBound">
                <ItemTemplate>

            <%--        <div class="container" dir="rtl" style="padding: 15px;">
                        <div class="pageBreak">
                            <div class="col-xs-12 pdf-content">--%>
                             <%--   <div class="pdf-content2 col-xs-12">--%>
                                   
                                   
                                        <%#Eval("TicketHeader") %>
                                    
                             <%--   </div>
                                <div class="col-xs-12 pdf-content">
                                    <div class="col-xs-3 img-print pdr-0">--%>
                                        <asp:Image ID="Image2" ImageUrl='<%#"/Upload/Image/small/"+Eval("Image") %>' runat="server" />
                                   <%-- </div>
                                    <div class="col-xs-9 noPad">--%>
                                        <h4 style="margin-top: 0;"><%#Eval("EventName") %></h4>
                                       <%-- <div class="mb-10">--%>
                                            <img src="/Themes/Concert/images/PDF/calendar.png" />
                                            <asp:Label ID="LblEventDayDate" runat="server"></asp:Label>
                                      <%--  </div>
                                        <div class="mb-10">--%>
                                            <img src="/Themes/Concert/images/PDF/time.png" />
                                            <span><%#Eval("EventDayStartTime") %></span>
                                      <%--  </div>
                                        <div class="mb-10">--%>
                                            <img src="/Themes/Concert/images/PDF/gps.png" />
                                            <span><%#Eval("HallName") %></span>
                                      <%--  </div>
                                        <div class="mb-10">--%>
                                            <span><%#Eval("Address") %></span>
                                       <%-- </div>
                                        <div class="col-xs-12 info-price">--%>
                                            <strong><%#Eval("Name") %> <%#Eval("LastName") %></strong>
                                            <strong class="pull-left"><%#Eval("Mobile") %></strong>
                                       <%-- </div>
                                    </div>--%>

                    <%--            </div>
                                <div class="col-xs-12 pdf-content">
                                    <div class="col-xs-9 noPad">
                                        <div class="col-xs-12 info-price">
                                            <div class="col-xs-4">--%>
                                                <strong>جایگاه : 
                                                </strong>
                                                <strong><%#Eval("PositionName") %> _ <%#Eval("BlockName") %></strong>
                                        <%--    </div>
                                            <div class="col-xs-4 text-center">--%>
                                                <strong>ردیف : </strong>
                                                <strong><%#Eval("Radif") %></strong>
                                            <%--</div>
                                            <div class="col-xs-4 text-left">--%>
                                                <strong>صندلی : </strong>
                                                <strong><%#Eval("ChairInRadif") %></strong>
                                      <%--      </div>
                                        </div>
                                        <div class="col-xs-12 info-factor">
                                            <div class="col-xs-4">--%>
                                                <span>شماره فاکتور :</span>
                                                 <span><%#Eval("TicketId") %></span>
                                          <%--  </div>
                                            <div class="col-xs-4 text-center">--%>
                                                <span>شماره بلیت :</span>
                                                <span><%#Eval("TicketChairId") %></span>
                                           <%-- </div>
                                            <div class="col-xs-4 text-left">--%>
                                                <span>تعداد بلیت :</span>
                                                 <span><%#Eval("CountTicketChair") %></span>
                                         <%--   </div>
                                        </div>

                                        <div runat="server" visible=<%#Convert.ToBoolean(Eval("ShowPrice"))==true?true:false %> class="col-xs-12 info-price">
                                            <div class="col-xs-6">--%>
                                                <span>قیمت بلیت : </span>
                                                <span><%#Eval("ChairTypePrice") %></span>
                                          <%--  </div>

                                        </div>
                                    </div>
                                    <div class="col-xs-3">--%>
                                         <asp:Image ID="ingQrCode" ImageUrl='<%#"~/QrCodeGen.ashx?code="+Eval("TrackingCode") %>' runat="server" CssClass="img-responsive-QRcode" />
                                        
                                <%--    </div>
                                </div>

                                <div class="col-xs-12 pdf-content2">--%>
                                    <asp:Image ID="Image1" Height="50" ImageUrl='<%#"~/BarcodeGen.ashx?code="+Eval("TrackingCode") %>' runat="server" CssClass="img-responsive center-block " />                                  
                               <%-- </div>
                                <div class="col-xs-12 pdf-content">--%>
                                    <%#Eval("TicketFooter") %>
                              <%--  </div>--%>

                       <%--     </div>
                        </div>
                    </div>--%>

                    <%--    <div  class="page-break"></div>--%>
                    <%--<br clear="all" style="page-break-after: always" />--%>
                    <div class="printBreak"></div>
                </ItemTemplate>
            </asp:Repeater>

        </asp:PlaceHolder>

    </div>
</asp:PlaceHolder>

<script type="text/javascript">
    function PrintPanel() {

        var panel = document.getElementById("divtoPrint");
        var printWindow = window.open('', '', 'height=400,width=800');
        printWindow.document.write('<html><head><link href="http://'+
            //+ window.location.hostname 
            'rooyaketab.ir'+ '/Themes/Concert/css/PDF.css" rel="stylesheet" /> <style type="text/css" media="print"> div.pageBreak {page-break-after: always; page-break-inside: avoid; } </style>');
        printWindow.document.write('</head><body>');
        printWindow.document.write(panel.innerHTML);
        printWindow.document.write('</body></html>');
        printWindow.document.close();
        setTimeout(function () {
            printWindow.print();
        }, 500);
        return false;
    }
</script>

