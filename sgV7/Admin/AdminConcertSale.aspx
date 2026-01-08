<%@ Page Title="" Language="C#" AutoEventWireup="true" CodeFile="AdminConcertSale.aspx.cs" Inherits="Admin_AdminConcertSale" %>

<asp:content id="Content1" contentplaceholderid="head" runat="Server">
</asp:content>
<asp:content id="Content2" contentplaceholderid="ContentPlaceHolder1" runat="Server">

    	<div style="width:100%">
        <%--    <div class="span12">
                 <div class="span3">
                     <img src="../Themes/Admintheme/Image/count-min.png" />
                     <span class="text-top">تعداد خرید : </span>
                     <span runat="server" id="txtTotalCount" class="number-top">0</span>
                </div>
                 <div class="span4">
                     <img src="../Themes/Admintheme/Image/sum-min.png" />
                     <span class="text-top">مجموع خریدهای انجام شده : </span>
                     <span runat="server" id="txtTotalPrices" class="number-top">0</span>
                </div>
                 <div class="span5">
                     <img src="../Themes/Admintheme/Image/calender-min.png" />
                     <span class="text-top">مجموع خریدهای انجام شده در ماه اخیر : </span>
                     <span runat="server" id="txtTotalPricesInMonth" class="number-top">0</span>
                </div>
            </div>--%>
            <div class="container">
	  <ul>
          <asp:Literal ID="LiteralItems" runat="server"></asp:Literal>

	  </ul>
                </div>
	</div>

	<script type="text/javascript">
        // - Noel Delgado | @pixelia_me

        var nodes = document.querySelectorAll('.container li'),
            _nodes = [].slice.call(nodes, 0);

        var getDirection = function (ev, obj) {
            var w = obj.offsetWidth,
                h = obj.offsetHeight,
                x = (ev.pageX - obj.offsetLeft - (w / 2) * (w > h ? (h / w) : 1)),
                y = (ev.pageY - obj.offsetTop - (h / 2) * (h > w ? (w / h) : 1)),
                d = Math.round(Math.atan2(y, x) / 1.57079633 + 5) % 4;

            return d;
        };

        var addClass = function (ev, obj, state) {
            var direction = getDirection(ev, obj),
                class_suffix = "";

            obj.className = "";

            switch (direction) {
                case 0:
                    class_suffix = '-top';
                    break;
                case 1:
                    class_suffix = '-right';
                    break;
                case 2:
                    class_suffix = '-bottom';
                    break;
                case 3:
                    class_suffix = '-left';
                    break;
            }

            obj.classList.add(state + class_suffix);
        };

        // bind events
        _nodes.forEach(function (el) {
            el.addEventListener('mouseover', function (ev) {
                addClass(ev, this, 'in');
            }, false);

            el.addEventListener('mouseout', function (ev) {
                addClass(ev, this, 'out');
            }, false);
        });
	</script>



</asp:content>

