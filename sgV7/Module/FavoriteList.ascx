<%@ Control Language="C#" AutoEventWireup="true" CodeFile="FavoriteList.ascx.cs" Inherits="Module_FavoriteList" %>
<link href="/Themes/ModuleCss/FavoriteList.css" rel="stylesheet" />

<%--<div id="cartButton" class="cartButton"><i class="material-icons" style="font-size:36px">favorite_border</i></div>--%>

<div class="cartButton">
    <%--<i id="cartButton"  title="علاقه مندی ها" class="material-icons">favorite_border</i>--%>
    <i id="cartButton" title="علاقه مندی ها" class="far fa-heart " style="font-size: 24px;"></i>
</div>

<div id="hideMe" dir="rtl" class="cart col-md-3 col-sm-5 col-xs-12">



    <div class="titleFavorite">
        مورد علاقه ها <span class="lblCountFavorite">0</span>

    </div>
    <div class="interior container clearfix" style="width: 100%; padding-left: 0px; padding-right: 0px;">
        <div class="row">
            <div id="DivFavoriteList"></div>


            <div id="loadMore" style="">
                <a id="subloadMore" href="#">موارد بیشتر</a>
            </div>


        </div>
    </div>
</div>

<script>
    window.onload = function () {
        var hideMe = document.getElementById('hideMe');
        document.onclick = function (e) {

            if ((e.target.id == 'hideMe') || (e.target.id == 'cartButton') || (e.target.id == 'subloadMore') || (e.target.id == 'delete-btn')) {
                hideMe.style.display = 'block';


            }
            else {

                hideMe.style.display = 'none';
            }
        };
    };

    function DelFavorite(s, l) {

        var i = {
            objCartListString: s,
            length: l
        };

        $.ajax({
            dataType: "json",
            type: "POST",
            url: "/WebService/WebService.asmx/DeleteFavorite",
            data: JSON.stringify(i),
            contentType: "application/json; charset=utf-8",
            success: function (response) {

                if (Boolean(response.d)) {
                    location.reload();

                    //if (!$("#favorite").hasClass("heartPost"))
                    //    $("#favorite").toggleClass("fa-heart-o fa-heart");
                    //else
                    //    $("#favorite").toggleClass("fa-heart-o fa-heart");
                }


                else {

                    $("#favorite").toggleClass("fa-heart");
                }

            }
            , error: function (e) {
                alert(JSON.parse(e.responseText).Message)
            }
        });

    }
</script>


<script>

    //$(document).ready(function () {
    //    if ($(".moreBox").length > 0) {
    //        $(".moreBox").slice(0, 3).show();
    //        if ($(".blogBox:hidden").length != 0) {
    //            $("#loadMore").show();
    //        }
    //        else
    //            $("#loadMore").hide();
    //        $("#loadMore").on('click', function (e) {
    //            e.preventDefault();
    //            $(".moreBox:hidden").slice(0, 6).slideDown();
    //            if ($(".moreBox:hidden").length == 0) {
    //                $("#loadMore").fadeOut('slow');
    //            }
    //        });
    //    }
    //  });
</script>




<script>
        $('#cartButton').click(function () {


            $('#cartButton').toggleClass('active');
            $('.cart').fadeToggle();
            $(".moreBox").slice(0, 3).show();
            if ($(".blogBox:hidden").length != 0) {
                $("#loadMore").show();
            }
            else
                $("#loadMore").hide();

            $.ajax({
                dataType: "json",
                type: "POST",
                url: "/WebService/WebService.asmx/GetFavorite",
                data: {},
                contentType: "application/json; charset=utf-8",
                success: function (response) {

                    var arr = response.d.split('@');
                    var info = arr.shift(); //or arr[arr.length-1];
                    var count = arr.pop(); //

                    //document.getElementById('DivFavoriteList').innerHTML = response.d;
                    $('#DivFavoriteList').html(info);
                    $('.lblCountFavorite').html(count)
                    return;
                }




                , error: function (e) {
                    alert(JSON.parse(e.responseText).Message)
                }
            });
        })
</script>
