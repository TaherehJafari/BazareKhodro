<%@ Page Language="C#" AutoEventWireup="true" CodeFile="LevelUpgrade.aspx.cs" Inherits="LevelUpgrade" %>

<asp:content id="Content1" contentplaceholderid="head" runat="Server">
     <link href='<%= ResolveUrl("~/Themes/Public/Paging/LevelUpgrade.css")%>' rel="stylesheet" />
</asp:content>
<asp:content id="Content2" contentplaceholderid="ContentPlaceHolder1" runat="Server">
    <div class="LevelUpgrade-pg container fullPage">
        <div class="col-md-12 col-sm-12 col-xs-12 main-LevelUpgrade noPad">
            <div class="col-md-12 col-sm-12 col-xs-12 noPad">
                <h3 class="title-LevelUpgrade titr-pg"><%=Resources.Resource.LevelUp %></h3>
            </div>
            <div class="col-md-12 col-sm-12 col-xs-12">
               <p> کاربر گرامی در صورت تمایل برای مشاهده محصول مورد نظر باید سطح کاربری خود را ارتقا دهید.</p>
                <p>
                    <b class="text-danger">سطوح قابل دسترس برای شما :</b>
                </p>
            </div>
            <br />  
            <div class="col-md-12 col-sm-12 col-xs-12">
                <div class="table-responsive text-center">          
                    <table class="table table-bordered bg-white">
                    <thead>
                        <tr class="info">
                            <th class="text-center"><%=Resources.Resource.LevelTitle %></th>
                            <th class="text-center"><%=Resources.Resource.Price %></th>
                            <th class="text-center"></th>
                        </tr>
                    </thead>
                    <tbody>
                        <asp:repeater id="rptUpgrade" runat="server" onitemcommand="rptUpgrade_ItemCommand">
                            <ItemTemplate>
                                <tr>
                                    <td><asp:Label runat="server" ID="txtTitle" Text='<%# Eval("Title") %>'></asp:Label></td>
                                    <td><%# Convert.ToInt32(Eval("StartPrice")) - Convert.ToInt32(Eval("LastPayedPrice")) %> (<%# Eval("PriceUnit") %>)</td>
                                    <td><asp:Button runat="server" ID="btnPay" CommandArgument='<%# Eval("LevelId") %>' CommandName="PayPrice" class="btn btn-primary btn-sm" Text="پرداخت"></asp:Button></td>
                                </tr>
                            </ItemTemplate>
                        </asp:repeater>
                    </tbody>
                    </table>
                </div>              
            </div>             
            <div class="col-md-12 col-sm-12 col-xs-12 form-inline">
                <div class="form-group">
                    <label><%=Resources.Resource.SelectBank %></label>
                    <asp:dropdownlist id="drpPayment" class="form-control" runat="server" datatextfield="Text" datavaluefield="Id" font-size="13px">
                    </asp:dropdownlist>
                </div>
            </div>
             <div class="col-md-12 col-sm-12 col-xs-12">
                 <br />
                <asp:label id="lblError" runat="server" text="" forecolor="Red" cssclass="errororder"></asp:label>
            </div>
        </div>
    </div>
    <script type="text/javascript">
        //function PayPrice(LevelId) {
        //    $.ajax({
        //        type: "POST",
        //        url: 'LevelUpgrade.aspx/PayPrice',
        //        data: '{"LevelId":"' + LevelId + '", "PaymentId":'', "Price":'',"Title":"''"}',
        //        contentType: "application/json; charset=utf-8",
        //        dataType: "json",
        //        success: function (data) {
        //            var strSplit = data.d.split('-');
        //            if (strSplit[0] == '1')
        //            {
        //            }
        //        },
        //        error: function (error) {
        //            console.log(error);
        //        }
        //    });
        //}
    </script>
</asp:content>

