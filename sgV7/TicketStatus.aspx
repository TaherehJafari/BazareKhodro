  <%@ Page Title="" Language="C#" AutoEventWireup="true" CodeFile="TicketStatus.aspx.cs" Inherits="TicketStatus" %>



<asp:content id="Content1" contentplaceholderid="head" runat="Server">
    <link href="Themes/Concert/css/Chair.css" rel="stylesheet" />
    <link href="Themes/Public/Paging/Bank.css" rel="stylesheet" />
     <script src="../../Themes/Admin/Js/Grid.js"></script>
    <script src="Themes/Concert/script/grids.js"></script>
</asp:content>
<asp:content id="Content2" contentplaceholderid="ContentPlaceHolder2" runat="Server">
     
    <asp:PlaceHolder ID="PlcSearch" runat="server">
        <div class="Reserv-pg container fullPage">
            <div class="col-md-12 col-sm-12 col-xs-12 listReserv">
                <h3>
                <span class="concert-cat"><%=Resources.Resource.FollowonlinetTicket %></span>
                    </h3>
                <div class="col-md-12 col-sm-12 col-xs-12 form-group form-inline">
                    <p style="width: 140px; display: inline-block;"><%=Resources.Resource.Mobile %> :</p>
                    <asp:TextBox ID="TxtMobile" runat="server" onkeypress="return IsNumber(event);" CssClass="form-control"></asp:TextBox>
                    <asp:RequiredFieldValidator runat="server" ForeColor="Red" ValidationGroup="TicketStatus" ClientIDMode="Static" ID="vldRqTitle" Display="Dynamic" ControlToValidate="TxtMobile" ErrorMessage="*"></asp:RequiredFieldValidator>

                </div>

                <div class="col-md-12 col-sm-12 col-xs-12 form-group form-inline">
                    <p style="width: 140px; display: inline-block;"><%=Resources.Resource.Factor %> :</p>
                    <asp:TextBox ID="TxtTicketId" runat="server" onkeypress="return IsNumber(event);" CssClass="form-control"></asp:TextBox>
                    <asp:RequiredFieldValidator runat="server" ForeColor="Red" ValidationGroup="TicketStatus" ClientIDMode="Static" ID="RequiredFieldValidator1" Display="Dynamic" ControlToValidate="TxtTicketId" ErrorMessage="*"></asp:RequiredFieldValidator>
                </div>
                <div class="col-md-12 col-sm-12 col-xs-12 form-group form-inline">
                    <p style="width: 140px; display: inline-block;vertical-align: top;"><%=Resources.Resource.Captcha%> :</p>
                    <div style="display: inline-block">
                        <asp:Image ID="Img_Captcha" runat="server" CssClass="chapta" />

                        <p class="txt-chapta"><%=Resources.Resource.CaptchaDes %>.</p>
                        <asp:TextBox ID="txtCaptcha" runat="server" CssClass="form-control"></asp:TextBox>

                        <asp:RequiredFieldValidator runat="server" ForeColor="Red" ValidationGroup="TicketStatus" ClientIDMode="Static" ID="RequiredFieldValidator2" Display="Dynamic" ControlToValidate="txtCaptcha" ErrorMessage="*"></asp:RequiredFieldValidator>
                    </div>
                </div>
                <div class="col-md-4 col-sm-12 col-xs-12 form-group text-center">
                    <asp:Button ID="btnSearch" OnClick="btnSearch_Click" CssClass="btn btn-success" style="padding: 6px;font-size: 14px;" runat="server" Text="<%$Resources:Resource, Search %>"/>
                </div>
                <div class="col-md-12 col-sm-12 col-xs-12 text-center bg-danger">
                   
                    <asp:Label ID="LblMessage" visible="false" class="alert alert-danger" runat="server" Text=""></asp:Label>
                </div>
            </div>
        </div>
    </asp:PlaceHolder>

     <div class="paymentp container bank-pg fullPage">

           
   
      <asp:PlaceHolder ID="PlcMessage" runat="server" Visible="false">
        <div class="finall col-md-12 col-sm-12 col-xs-12 pd-30">
        
        <%--    <p>از اینکه توانستیم امکان فروش اینترنتی بلیت توسط انتخاب ردیف و صندلی را برای شما عزیزان فراهم کنیم بر خود می بالیم.</p>--%>
            
            <p>
                <img src="Themes/Concert/images/tik.png" />
                در این مرحله،حتما می بایست دکمه <b>دانلود بلیت </b> را زده و بلیت را پرینت نمایید.دقت فرمایید میبایست به تعداد بلیت های خریداری شده ،پرینت داشته باشید و هر بلیت دارای بارکد باشد.پس از این مرحله دیگر نیازی به تماس یا مراجعه حضوری نخواهید داشت.
            </p>
            <p>
                با سپاس
            </p>
        </div>
           <div class="finall col-md-12 col-sm-12 col-xs-12 pd-30" id="divmsg" runat="server" visible="false">
                    <asp:Label ID="lblmsg"  class="alert alert-danger" runat="server" Text=""></asp:Label>

               </div>
      <div class="col-md-12 col-sm-12 col-xs-12 text-center">
       <%--  <asp:HyperLink ID="btnDownload" CssClass="btn btn-primary"   runat="server">دانلود</asp:HyperLink>--%>
                 <asp:Repeater ID="RpPrint" runat="server" >
             <ItemTemplate>
                   <asp:HyperLink ID="btndown" CssClass="btn btn-primary"  NavigateUrl =<%# "~/"+Eval("Value1").ToString()+"?i="+Eval("TicketId").ToString()+ "&g=" +Eval("TrackingCode").ToString() %>   runat="server"><%# Eval("Name").ToString() %></asp:HyperLink>
                 </ItemTemplate>
        
         </asp:Repeater>   
          

                   <%-- <asp:GridView ID="grdPrint" runat="server"  AllowPaging="True"
                            PagerSettings-Visible="false" Width="50%"  AutoGenerateColumns="False"
                            DataKeyNames="Value" CellPadding="4" ForeColor="#333333" GridLines="None" >
                            <AlternatingRowStyle BackColor="White" ForeColor="#284775" />
                            <Columns>
                            
                                <asp:BoundField DataField="Name" HeaderText="عنوان" />
                                <asp:TemplateField>
                                    <ItemTemplate>

                                        <asp:ImageButton ID="ImageButton1" OnClientClick="javascript:return selectedRowInGridView(this)"
                                            CommandName="DeleteRow" ImageUrl="~/Themes/Admintheme/Image/Grid/delete.png"
                                            data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="حذف" ToolTip="حذف"
                                            CommandArgument='<%# Eval("Value")%>' Width="15px" runat="server" />
                                    </ItemTemplate>
                                  
                                </asp:TemplateField>


                            </Columns>
                            <EditRowStyle BackColor="#999999" />
                            <EmptyDataTemplate>
                                تاکنون هیچ اطلاعاتی ثبت نشده است
                            </EmptyDataTemplate>
                            <FooterStyle BackColor="#5D7B9D" Font-Bold="True" ForeColor="White" />
                            <HeaderStyle CssClass="HeadGrid" BackColor="#5D7B9D" Font-Bold="True" ForeColor="White" />
                            <PagerSettings Position="TopAndBottom" />

                              <PagerStyle CssClass="FooterGrid" BackColor="#284775" ForeColor="White" HorizontalAlign="Center"></PagerStyle>
                            <RowStyle BackColor="#F7F6F3" ForeColor="#333333" />
                            <SelectedRowStyle BackColor="#E2DED6" Font-Bold="True" ForeColor="#333333" />
                            <SortedAscendingCellStyle BackColor="#E9E7E2" />
                            <SortedAscendingHeaderStyle BackColor="#506C8C" />
                            <SortedDescendingCellStyle BackColor="#FFFDF8" />
                            <SortedDescendingHeaderStyle BackColor="#6F8DAE" />
                        </asp:GridView>--%>

             


          </div>
                  </asp:PlaceHolder>                       
             </div>
                     

    




    <script type="text/javascript">
        $(document).ready(function () {
            $("#<%=Img_Captcha.ClientID%>").on("click", function () {

                $.ajax({
                    type: "POST",
                    contentType: "application/json; charset=utf-8",
                    url: '<%: this.ResolveClientUrl("~/BuyTicket.asmx/UpdateCaptchaText") %>',
                    dataType: "json",
                    success: function (data) {

                    }
                });

                var randomnumber = Math.floor(Math.random() * (1000 + 1) + 1); // la fonction magique


                $(this).attr('src', '<%: this.ResolveClientUrl("~/GenerateCaptcha.ashx") %>' + "?c=" + randomnumber.toString())

            });

        });







    </script>
</asp:content>

