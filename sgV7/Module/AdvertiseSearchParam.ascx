<%@ Control Language="C#" AutoEventWireup="true" CodeFile="AdvertiseSearchParam.ascx.cs" Inherits="Module_AdvertiseSearchParam" %>

<div class="form-group col-md-12 col-sm-12 panel panel-primary col-xs-12 div-AdvertseSearsh noPad">
    <div class="panel-heading">جستجو</div>
    <div class="panel-body" runat="server" id="divFields"></div>
    <div class="col-md-12 col-sm-12 col-xs-12 form-group">
        <asp:Button runat="server" CssClass="btn btn-success pull-left" ID="btnSearch" Text="جستجو" OnClick="btnSearch_Click" />
    </div>
</div>


<script type="text/javascript">
    function price(p) {
        var re = new RegExp("[^\\d]", "g");
        p = p.replace(re, "");
        if (p == '') 
            p2 = ''
        else {
            p = parseInt(p);
            p = '' + p
            var p2 = ''
            p = p.substr(0, 14)
            var j = 0
            for (var i = p.length - 1; i >= 0; i--) {
                j++
                p2 = p.charAt(i) + p2
                if (j == 3 && i != 0) {
                    p2 = ',' + p2
                    j = 0
                }
            }
        }
        return p2
    }
</script>
