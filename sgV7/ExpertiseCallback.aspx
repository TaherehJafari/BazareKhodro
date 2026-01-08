<%@ Page Language="C#" AutoEventWireup="true" CodeFile="ExpertiseCallback.aspx.cs" Inherits="ExpertiseCallback" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <link href="Themes/Public/Paging/Bank.css" rel="stylesheet" />
    <link href="Themes/Concert/css/Chair.css" rel="stylesheet" />
    <script>

        function newtab(url) {

            var sURL = url;
            window.open(sURL, '_blank');
        }
    </script>
    <script type="text/javascript">
        function RefreshWindow() {

            setTimeout(function () {
                window.location = "temp233index.aspx";
            }, 2000);
            return false;
        }
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder2" runat="Server">
    <asp:Label ID="lbl1" runat="server" Visible="false" Text=""></asp:Label>

    <div class="paymentp container bank-pg fullPage">
       
        <asp:PlaceHolder ID="PlcMessage" runat="server" Visible="false">
            <div id="divfinal" runat="server" class="finall col-md-12 col-sm-12 col-xs-12 pd-30">
              
                <p>
                    ثبت درخواست شما با موفقیت انجام شد
                </p>
            </div>




        </asp:PlaceHolder>

        
        <div id="divShowResult" runat="server" class="alert alert-danger text-center col-md-12 col-sm-12 col-xs-12 noPad" style="font-size: 20px; padding: 15px">

            <asp:Label ID="lblMessage" runat="server" Text=" "></asp:Label>

        </div>


    </div>

    <div>
    </div>

</asp:Content>
