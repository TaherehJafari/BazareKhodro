<%@ Register Src="~/Module/Info.ascx" TagName="Info" TagPrefix="Info" %>

<%@ Page Title="" Language="C#" AutoEventWireup="true" CodeFile="Reservebelit2.aspx.cs" Inherits="Reservebelit2" %>


<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <link href="Themes/Admin/Styles/Grid.css" rel="stylesheet" type="text/css" />
    <link href="Themes/Concert/css/concert.css" rel="stylesheet" type="text/css" />
    <link href="Themes/Admin/Dialog/jquery-ui.css" rel="stylesheet" />
    <link href="Themes/Admin/Dialog/jquery.mobile-1.4.5.min.css" rel="stylesheet" />
    <script src="Themes/Admin/Dialog/jquery-ui.js"></script>
    <script src="Themes/Admin/Js/jquery.mobile-1.4.5.js"></script>
    <script type="text/javascript">
    </script>


</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder2" runat="Server">
    <asp:ScriptManager ID="ScriptManager" runat="server" ScriptMode="Release">
        <CompositeScript>
            <Scripts>
                <asp:ScriptReference Path="Themes/Admin/Module/jquery-1.8.2.min.js" />
                <asp:ScriptReference Path="Themes/Admin/Js/jquery.blockUI.js" />
                <asp:ScriptReference Path="Themes/Admin/Module/jquery-ui-1.8.24.custom.min.js" />

            </Scripts>
        </CompositeScript>
    </asp:ScriptManager>

    <div class="mainDiv container">
        <div class="toparticle-title col-md-12 noPad">
            <h3 class="h3">راهنمای خرید بلیت اینترنتی</h3>
        </div>
        <div class="countr col-md-12 noPad hr" id="router">
            <span class="msis ">انتخاب کنسرت</span>
            <span class="point">></span>

            <span class="msis activmsi">انتخاب سانس</span>
            <span class="point">></span>

            <span class="msis">انتخاب صندلی</span>
            <span class="point">></span>

            <span class="msis">پرداخت هزینه</span>
            <span class="point">></span>

            <span class="msis">دریافت بلیت</span>
        </div>
        <div class="col-md-12 noPad">
            <Info:Info PublicId="31" runat="server" />
        </div>
        <div id="Add" style="overflow: none; display: none;">
        </div>


        <asp:UpdatePanel ID="UpdatePanel" runat="server" UpdateMode="Conditional">
            <Triggers>
                <asp:AsyncPostBackTrigger ControlID="grdPrice" />

            </Triggers>
            <ContentTemplate>
                <asp:UpdateProgress ID="updateProgress" runat="server">
                    <ProgressTemplate>
                        <div>
                            <div class="raDiv">
                            </div>
                            <div class="raTransp">
                            </div>
                        </div>
                    </ProgressTemplate>
                </asp:UpdateProgress>
                <asp:HiddenField ID="hfedId" runat="server" />
                <asp:HiddenField ID="hfHallId" runat="server" />
                <asp:HiddenField ID="hfeId" runat="server" />
                <div>
                    <asp:Panel ID="pnlPosition" runat="server" Visible="false">

                        <div class="col-md-12 noPad" style="margin: 5px;">
                            <div class="col-md-12 noPad">
                                <Info:Info runat="server" ID="Info2" PublicId="22" />
                            </div>
                            <div class="col-md-12 noPad" style="color: #333; font-size: 14px;">
                                <asp:GridView ID="grdPrice" runat="server" AutoGenerateColumns="False" BorderWidth="1px" BackColor="White" BorderColor="#CCCCCC" BorderStyle="None" CellPadding="4" ForeColor="Black" GridLines="Horizontal">
                                    <Columns>
                                        <asp:BoundField HeaderText="جایگاه" DataField="BlockName" />
                                        <asp:TemplateField HeaderText="قیمت بلیت (ریال)">
                                            <ItemTemplate>
                                                <asp:Label ID="lblPrice" runat="server" Text='<%# string.Format("{0:#,#;#,#;0}",Eval("ChairTypePrice")) %>' />

                                            </ItemTemplate>
                                        </asp:TemplateField>
                                    </Columns>
                                    <FooterStyle BackColor="#CCCC99" ForeColor="Black" />
                                    <HeaderStyle BackColor="#333333" Font-Bold="True" ForeColor="White" />
                                    <PagerStyle BackColor="White" ForeColor="Black" HorizontalAlign="Right" />
                                    <SelectedRowStyle BackColor="#CC3333" Font-Bold="True" ForeColor="White" />
                                    <SortedAscendingCellStyle BackColor="#F7F7F7" />
                                    <SortedAscendingHeaderStyle BackColor="#4B4B4B" />
                                    <SortedDescendingCellStyle BackColor="#E5E5E5" />
                                    <SortedDescendingHeaderStyle BackColor="#242121" />
                                </asp:GridView>
                            </div>
                        </div>
                        <div>
                            <asp:Image ID="imgHallMapImage" usemap="#map34" Style="border-width: 0px;" runat="server" />

                            <asp:Literal ID="literalArea" Mode="PassThrough" runat="server"></asp:Literal>

                        </div>
                        <div class="col-md-12">
                            <div class="jaygahcenter">
                                <fieldset class="jaygah">
                                    <legend style="display: none;">
                                        <div class="chairtitr">جایگاه</div>
                                    </legend>
                                    <div class="stage col-md-6 col-md-offset-3">
                                        <h2 class="text-center">stage</h2>
                                    </div>
                                    <div class="jaygahha col-md-6 col-md-offset-3 col-sm-12 col-xs-12" style="padding: 10px">
                                        <asp:Repeater ID="repPosition" runat="server" OnItemDataBound="repPosition_ItemDataBound">
                                            <ItemTemplate>
                                                <div class="product pics ">
                                                    <a style="text-decoration: none;" href="#" onclick="OpenShowChair('<%#Eval("BlockId").ToString() %>',  '<%= hfeId.Value %>'  
                                                    ,'<%= hfedId.Value %>','<%= hfHallId.Value+"&mod="+Request["mod"] %>')">
                                                        <asp:Image ID="ImgPosition" runat="server" ImageUrl='<%#Eval("BlockImage").ToString()!=""?"~/Upload/Concert/Block/"+Eval("BlockImage"):"~/Upload/Concert/Block/" %>' />
                                                    </a>
                                                </div>
                                                <asp:HiddenField ID="hfBlockId" runat="server" />
                                                <asp:HiddenField ID="hfposition" runat="server" Value='<%#Eval("PositionName") %>' />
                                                <asp:HiddenField ID="hfBlockName" runat="server" Value='<%#Eval("BlockName") %>' />

                                            </ItemTemplate>
                                        </asp:Repeater>
                                    </div>
                                </fieldset>
                            </div>
                        </div>
                    </asp:Panel>
                </div>
                <div>
                    <asp:Panel ID="pnlShowPosition" runat="server">
                    </asp:Panel>
                </div>
            </ContentTemplate>
        </asp:UpdatePanel>
    </div>
    </>
    <style>
        .ui-dialog {
            width: 70% !important;
            right: 15%;
        }

        @media(max-width:768px) {
            .ui-dialog {
                width: 100% !important;
                right: 0%;
            }
        }
    </style>
    <script type="text/javascript">

        $(document).ready(function () {
            $("#Add").dialog({
                autoOpen: false,
                bgiframe: true,
                position: 'center',
                //width: '100%',

                modal: true
            });
        });
        function pageLoad(sender, args) {
            if (args.get_isPartialLoad()) {
                $("#Add").dialog({
                    autoOpen: false,
                    bgiframe: true,
                    position: 'center',
                    //width: '100%',


                    modal: true
                });
            }
        }


        function OpenShowChair(blockId, eId, edId, HallId, HallName) {


            $("#Add").css('display', 'block');
            $("#Add").empty();
            $("#Add").append('<iframe id="I1"  onload="resizeIframe(this)"   style="border: 1px dotted #000000; background-color: White;width:100%; name="I1" src=ShowChair.aspx?blockId=' + blockId + '&eId=' + eId + '&edId=' + edId + '&HallId=' + HallId + '&HallName=' + HallName + '></iframe>');

            $("#Add").dialog('open');
            //$("#Add").parent().css("top", "10px");
            return false;
        }
        function OpenShowChair2() {


            $("#Add").css('display', 'block');
            $("#Add").empty();
            $("#Add").append('<iframe id="I1"  onload="resizeIframe(this)"  style="border: 1px dotted #000000; background-color: White;width:100%; name="I1" src=Default4.aspx ></iframe>');

            $("#Add").dialog('open');
            $("#Add").css('display', 'block');
             return false;


            //$("#Add").css('display', 'block');
            //$("#Add").empty();
            //$("#Add").append('<iframe id="I2"  onload="resizeIframe(this)"   style="border: 1px dotted #000000; background-color: White;width:100%; name="I2" ></iframe>');

            //$("#Add").dialog('open');
            ////$("#Add").parent().css("top", "10px");
            ////return false;
        }
    </script>
    <script>
        function resizeIframe(obj) {

            obj.style.height = obj.contentWindow.document.body.scrollHeight + 'px';
        }
    </script>
</asp:Content>

