<%@ Control Language="C#" AutoEventWireup="true" CodeFile="CinemaTemp.ascx.cs" Inherits="Module_CinemaTemp" %>
<%@ Register Src="~/Module/Image.ascx" TagPrefix="Image" TagName="Image" %>
<%@ Register Src="~/Module/GalleryPopup.ascx" TagPrefix="GalleryPopup" TagName="GalleryPopup" %>

<link href='<%=ResolveUrl("~/Themes/Public/scripts-main/date.js")%>' rel="stylesheet" />
<style>
    a:hover {
        color: white;
    }
</style>
<div class="row">
    <div class="col-md-4 col-sm-12 col-xs-12">
        <asp:Image ID="EventImage2" class="movie-cover2 list-concert-img" runat="server" />

    </div>
    <div class="col-md-8 col-sm-12 col-xs-12">
        <div class="movie-detail">
            <h1>
                <asp:Label ID="lblEventName" runat="server"> </asp:Label>
            </h1>
            <!-- sans -->
            <div class="sans-container">
                <!-- sans header -->
                <div class="sans-header">
                    <h2 class="sans-title">انتخاب سانس</h2>
                    <svg width="821" height="2" viewBox="0 0 821 2" fill="none" xmlns="http://www.w3.org/2000/svg">
                        <path d="M821 1.00007L0 1" stroke="url(#paint0_linear_190_428-880862)" stroke-width="2" />
                        <defs>
                            <linearGradient id="paint0_linear_190_428-880862" x1="-4.37114e-08" y1="1.5" x2="821" y2="1.50007" gradientUnits="userSpaceOnUse">
                                <stop stop-color="white" stop-opacity="0" />
                                <stop offset="1" stop-color="white" />
                            </linearGradient>
                        </defs>
                    </svg>
                    <asp:HyperLink ID="hfLink" NavigateUrl="~/Temp233Index.aspx" CssClass="sans-title" runat="server">بازگشت</asp:HyperLink>
                </div>
                <!-- cards -->
                <div class="row">
                    <div class="sans-cards-container">
                        <asp:Repeater ID="RpEventday" runat="server" OnItemDataBound="RpEventday_ItemDataBound">
                            <ItemTemplate>
                                <div class="col-md-4 col-sm-12 col-xs-12">
                                    <div class="sans-cards">
                                        <div class="sans-card-details">

                                            <asp:Image ID="ImgSoldOut" Visible="false" ImageUrl="../Themes/Concert/images/sold-out.png" class="soldOut" runat="server" />

                                            <span class="time"><%#Eval("EventDayEndTime").ToString()%> </span>
                                            <span class="salon"><%#Eval("HallName").ToString()%> </span>
                                            <div class="amount">
                                                <span><%#string.Format("{0:#,#;#,#;0}", Eval("chairTypePrice"))+Eval("PriceType").ToString()%></span>
                                              <%--  <svg width="26" height="31" viewBox="0 0 26 31" fill="none" xmlns="http://www.w3.org/2000/svg">
                                                    <path d="M7.96439 9.13626V10.6784H7.00973C7.04645 11.1313 7.03421 11.5352 6.97301 11.8901C6.92405 12.245 6.83838 12.5571 6.71599 12.8264C6.60583 13.1079 6.41612 13.3588 6.14686 13.5791C5.8776 13.7994 5.59609 13.9891 5.30235 14.1482C5.02084 14.3074 4.63531 14.4603 4.14574 14.6072C3.6684 14.7663 3.19719 14.901 2.7321 15.0111C2.26701 15.1213 1.6734 15.2498 0.951283 15.3966L0.675899 13.8729C2.90345 13.42 4.30485 13.0283 4.88009 12.6979C5.46758 12.3674 5.70624 11.7126 5.59609 10.7335V10.6784H3.19107C2.30984 10.6784 1.59385 10.4214 1.04308 9.90733C0.504549 9.39328 0.198567 8.6834 0.125131 7.7777C0.0516955 6.78631 0.296481 5.89897 0.859488 5.11565C1.43473 4.3201 2.19969 3.90396 3.15435 3.86724C4.09678 3.81829 4.88621 4.14263 5.52266 4.84027C6.17134 5.53791 6.55688 6.46809 6.67927 7.63082L6.8445 9.13626H7.96439ZM3.19107 9.13626H5.43086L5.28399 7.79605C5.19831 7.02498 4.97189 6.43137 4.60471 6.01524C4.23753 5.58686 3.77856 5.38492 3.22779 5.40939C2.65254 5.43387 2.21193 5.67254 1.90595 6.12539C1.59996 6.56601 1.47145 7.08006 1.52041 7.66754C1.59385 8.64668 2.15073 9.13626 3.19107 9.13626ZM7.7864 10.6784V9.13626H13.4777V10.6784H7.7864ZM13.2905 10.6784V9.13626H18.9818V10.6784H13.2905ZM21.1629 2.25166L20.0246 1.13176L21.1629 -0.00648994L22.3011 1.13176L21.1629 2.25166ZM24.339 2.25166L23.2191 1.13176L24.339 -0.00648994L25.4772 1.13176L24.339 2.25166ZM18.7946 10.6784V9.13626H21.475C23.1395 9.13626 23.7576 8.35294 23.3292 6.78631L22.6132 4.05083L23.9534 3.6653L24.7062 6.47421C25.0611 7.78381 24.902 8.81191 24.2288 9.55851C23.5557 10.3051 22.6377 10.6784 21.475 10.6784H18.7946ZM5.3471 21.7129L4.08033 20.4461L5.3471 19.161L6.63222 20.4461L5.3471 21.7129ZM6.33848 30.0111C5.13903 30.2926 4.08033 30.2743 3.16239 29.956C2.24444 29.6501 1.55292 29.1054 1.08783 28.3221C0.622735 27.5388 0.35959 26.5658 0.298394 25.403C0.237197 24.2281 0.463624 22.9246 0.977674 21.4926L2.29952 22.025C1.49172 24.326 1.43665 26.0884 2.13429 27.3124C2.84416 28.5363 4.14153 28.9279 6.02638 28.4873C7.28703 28.1936 8.10706 27.9366 8.48647 27.7162C9.20859 27.2879 9.49622 26.5474 9.34934 25.4948L8.61499 20.4645L9.99191 20.2258C10.408 23.0286 10.6528 24.7115 10.7263 25.2745C10.8119 25.8987 10.7997 26.4556 10.6895 26.9452C10.5794 27.4347 10.408 27.8386 10.1755 28.1569C9.94295 28.4751 9.60637 28.7566 9.16576 29.0014C8.73738 29.2462 8.30901 29.4359 7.88063 29.5705C7.46449 29.7174 6.95044 29.8642 6.33848 30.0111ZM15.9709 25.6784C14.8082 25.6784 13.9942 25.4153 13.5292 24.889C13.0641 24.3504 12.8009 23.4019 12.7397 22.0433L12.4093 13.5982L13.8045 13.5248L14.135 22.0433C14.1595 22.9368 14.2819 23.5121 14.5022 23.7691C14.7225 24.0139 15.2121 24.1363 15.9709 24.1363H16.1545V25.6784H15.9709ZM22.8827 19.3446C23.6905 19.7852 24.1862 20.5195 24.3698 21.5476C24.5534 22.5757 24.3759 23.6161 23.8374 24.6687C23.5926 25.146 23.2193 25.4765 22.7175 25.66C22.2157 25.8436 21.6955 25.8069 21.157 25.5499L18.8071 24.3382C18.1217 25.2317 17.2466 25.6784 16.1817 25.6784H15.9798V24.1363H16.1817C17.0262 24.1363 17.626 23.7874 17.9809 23.0898L19.3395 20.5012C19.6944 19.8158 20.2085 19.3629 20.8816 19.1426C21.567 18.9223 22.2341 18.9896 22.8827 19.3446ZM22.7359 24.0261C23.0908 23.3285 23.2438 22.6614 23.1948 22.025C23.1459 21.3885 22.8766 20.9418 22.3871 20.6848C22.0076 20.4767 21.6282 20.4522 21.2488 20.6113C20.8694 20.7582 20.5695 21.052 20.3492 21.4926L19.5231 23.0714L21.9097 24.2831C22.2647 24.4545 22.54 24.3688 22.7359 24.0261Z" fill="white" />
                                                </svg>--%>
                                            </div>
                                            <svg class="sans-card-details-border" width="260" height="354" viewBox="0 0 280 354" fill="none" xmlns="http://www.w3.org/2000/svg">
                                                <rect x="6.30119" y="6.30119" width="267.406" height="341.928" rx="55.6005" stroke="url(#paint0_linear_197_261-234582)" stroke-width="11.3976" />
                                                <defs>
                                                    <linearGradient id="paint0_linear_197_261-234582" x1="140.073" y1="-58.462" x2="140.073" y2="234.489" gradientUnits="userSpaceOnUse">
                                                        <stop stop-color="#247224" stop-opacity="0.6" />
                                                        <stop offset="1" stop-color="#247224" stop-opacity="0" />
                                                    </linearGradient>
                                                </defs>
                                            </svg>
                                        </div>
                                        <%--  <div>
                                <span style="background: url(/Themes/Concert/images/sold-out.png) no-repeat top left;" />
                            </div>--%>
                                        <asp:Label ID="LblActive" runat="server" class="endTime"></asp:Label>
                                        <asp:LinkButton class="select-sans" Style="display: inline-block;" ID="hfLink" runat="server">انتخاب سانس</asp:LinkButton>
                                    </div>
                                </div>
                            </ItemTemplate>
                            <FooterTemplate>
                                <asp:Label ID="lblErrorMsg" runat="server" CssClass="errMsg alert alert-danger" Style="display: block; text-align: center" Visible="false">  </asp:Label>
                            </FooterTemplate>
                        </asp:Repeater>

                    </div>
                </div>
            </div>
        </div>
    </div>

</div>








