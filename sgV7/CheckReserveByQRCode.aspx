<%@ Page Title="" Language="C#" AutoEventWireup="true" CodeFile="CheckReserveByQRCode.aspx.cs" Inherits="_CheckReserveByQRCode" %>


<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div class="row" style="text-align:center">
        <div class="col-md-12 col-xs-12 jumbotron">
            <div id="divInfo" runat="server" visible="false" class="bs-example" data-example-id="striped-table">
                <table class="table table-striped">
                    <thead>
                        <tr>

                            <th>نام و نام خانوادگی</th>
                            <th>موبایل</th>
                            <th>کد ملی</th>
                        </tr>
                    </thead>
                    <tbody>
                        <tr>

                            <td>
                                <asp:Label ID="lblFullName" runat="server" Text="Label"></asp:Label></td>
                            <td>
                                <asp:Label ID="lblMobile" runat="server" Text="Label"></asp:Label></td>
                            <td>
                                <asp:Label ID="lblNationCode" runat="server" Text="Label"></asp:Label></td>
                        </tr>

                    </tbody>
                </table>
            </div>
            <div id="divAlert" runat="server" visible="false" class="alert alert-danger" role="alert">
               مشخصاتی یافت نشد!!
            </div>
        </div>
    </div>
</asp:Content>

