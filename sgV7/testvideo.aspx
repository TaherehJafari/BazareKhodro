<%@ Page Language="C#" AutoEventWireup="true" CodeFile="testvideo.aspx.cs" Inherits="testvideo" %>

<%@ Register Src="~/Module/Comments.ascx" TagPrefix="uc1" TagName="Comments" %>


<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
     <script src="https://content.jwplatform.com/players/JGjET8HV-DzNBF8a9.js"></script>
    <style type="text/css">
        body {
            overflow-x: hidden; overflow-y: hidden; 
        }
    </style>
    <script>
        document.ontouchstart = function (e) {
            e.preventDefault();
        }
    </script>
     <script type="text/javascript">
         if (navigator.userAgent.match(/iPhone/i) != null) {
             document.write('<meta name="viewport" content="width=device-width;initial-scale=1,minimum-scale=1,maximum-scale=1,user-scalable=no" />');
         } else
             if (navigator.userAgent.match(/iPad/i) != null) {
                 document.write('<meta name="viewport" content="width=device-width;initial-scale=1,minimum-scale=1,maximum-scale=1,user-scalable=no" />');
             } else {
                 document.write('<meta name="viewport" content="width=device-width,initial-scale=1,minimum-scale=1,maximum-scale=1,user-scalable=no,target-densityDpi=310" />');
             }
    </script>
    <script type="text/javascript">
        function hideURLbar() {
            if (window.location.hash.indexOf('#') == -1) {
                window.scrollTo(0, 1);
            }
        }
        if (navigator.userAgent.indexOf('iPhone') != -1 || navigator.userAgent.indexOf('Android') != -1 || navigator.userAgent.indexOf('iPad') != -1) {
            addEventListener("load", function () {
                setTimeout(hideURLbar, 0);
            }, false);
        }
    </script>
 
    <link href="reset.css" rel="stylesheet" type="text/css" />
    <link href="video.css" rel="stylesheet" type="text/css" />
    <!-- html5shiv -->
        <!--[if lt IE 9]>
            <script src="http://html5shiv.googlecode.com/svn/trunk/html5.js"></script>
        <![endif]-->
    <script type="text/javascript" src="http://ajax.googleapis.com/ajax/libs/jquery/1.7.1/jquery.min.js"></script>




    <script src="/Themes/Clips/JwPlayer/newJwPlayer/jwplayer-8.2.4.js"></script>
    <script src="/Themes/Clips/JwPlayer/newJwPlayer/jwp.js"></script>
    <script type="text/javascript">
        //var player;
        //function playerReady(thePlayer) {
        //    //this gets fired in IE, FF
        //    player = window.document[thePlayer.id];
        //}
        //function createPlayer() {
        //    var flashvars = { autostart: "true", skin: "http://localhost/app/Binn/flv/modieus.swf", lightcolor: "33cc00", frontcolor: "cccccc", quality: "true" }
        //    var params = { allowfullscreen: "true", allowscriptaccess: "always", wmode: "opaque" }
        //    var attributes = { id: "player1", name: "player1" }
        //    swfobject.embedSWF("/app/Binn/flv/player.swf", "VPlayer", "717", "420", "10.0.1", false, flashvars, params, attributes);
        //}

        //function Play() {
        //    //this line gives error in IE saying player is null or not an object
        //    player.sendEvent('LOAD', 'http://localhost/kvs/u/bob/soccer.flv');
        //}
        //$(function () {
        //    alert('Creating the player on page load');
        //    createPlayer();
        //});
        //$(window).load(function () {
        //    alert('window loaded, so auto playing video');
        //    Play();
        //});



        

   </script>

    

<script type="text/javascript">

        // Start User Controlled Example
        //jwplayer('user-player').setup({
        //    playlist: 'https://cdn.jwplayer.com/v2/media/gaCRFWjn',
        //    // Set the available playback rates of your choice
        //    playbackRateControls: [0.75, 1, 1.25, 1.5],
        //    autostart: false,
        //    mute: false
        //});












        // End User Controlled Example

//        // Start Publisher Curated Example
//        var seekComplete, automationComplete;
//        var SLOW_PLAYBACK_RATE = 0.5;
//        var PLAYBACK_TIMES = {
//            startEvent: 16,
//            endEvent: 20
//        }; // Time in seconds of start and end of an interesting point in video

//        function initPublisherPlayer(config) {
//            var player = jwplayer('publisher-player').setup(config);

//            // Set custom, out-of-player controls
//            setupPlayerControls(player);

//            // Listen if the video is at the time when we want to change playback rate
//            player.on('time', automatePlayback.bind(this, player));
//        }

//        function setupPlayerControls(player) {
//            var playBtn = document.querySelector('.play-btn');
//            var pauseBtn = document.querySelector('.pause-btn');
//            var unmuteBtn = document.querySelector('.unmute-btn');
//            var muteBtn = document.querySelector('.mute-btn');

//            playBtn.addEventListener('click', function () {
//                player.play(true);
//                toggleControls(playBtn, pauseBtn);
//            });

//            pauseBtn.addEventListener('click', function () {
//                player.pause(true);
//                toggleControls(pauseBtn, playBtn);
//            });

//            unmuteBtn.addEventListener('click', function () {
//                player.setMute(false);
//                toggleControls(unmuteBtn, muteBtn);
//            });

//            muteBtn.addEventListener('click', function () {
//                player.setMute(true);
//                toggleControls(muteBtn, unmuteBtn);
//            });

//            player.on('complete', function () {
//                toggleControls(pauseBtn, playBtn);

//                // Reset flags in case video is replayed
//                seekComplete = automationComplete = undefined;
//            });
//        }

//        function toggleControls(currentBtn, otherBtn) {
//            currentBtn.style.display = 'none';
//            otherBtn.style.display = 'block';
//        }

//        function automatePlayback(player) {
//            var position = Math.floor(player.getPosition());
//            var timeBox = document.querySelector('.publisher-player-time');
//            // Demo video is less than one minute long; you may want to build/install a time formatter.
//            timeBox.innerHTML = '00:' + (position.toString().length > 1 ? '' : '0') + position;

//            // If automation is complete, do nothing
//            if (automationComplete) {
//                return;
//            }

//            // If seek action hasn't yet occurred, attempt it
//            if (!seekComplete) {
//                seekVideo(player, position);
//                return;
//            }

//            // If seek action has occured and playback rate hasn't been set back to normal,
//            // attempt to reset it
//            resetPlaybackRate(player, position);
//        }

//        function seekVideo(player, currentTime) {
//            if (currentTime >= PLAYBACK_TIMES.endEvent) {
//                seekComplete = true;

//                // Rewind video to start of the interesting action
//                player.seek(PLAYBACK_TIMES.startEvent);

//                // Slow playback rate on replay of the interesting action
//                player.setPlaybackRate(SLOW_PLAYBACK_RATE);

//                document.querySelector('.publisher-player-replay-copy').style.display = 'block'; // For demo purposes only
//            }
//        }

//        function resetPlaybackRate(player, currentTime) {
//            if (currentTime >= PLAYBACK_TIMES.endEvent) {
//                // We have reached end of the interesting action and need to reset the playback to normal
//                player.setPlaybackRate(1);
//                automationComplete = true;

//                document.querySelector('.publisher-player-replay-copy').style.display = 'none'; // For demo purposes only
//            }
//        }

//        initPublisherPlayer({
//            playlist: 'https://cdn.jwplayer.com/v2/media/QcK3l9Uv',
//            controls: false,
//            autostart: false,

//            mute: true
//        });
//// End Publisher Curated Example

</script>

 <script src="http://ajax.googleapis.com/ajax/libs/jquery/1.9.1/jquery.min.js"></script>
    <script src="./assets/js/hls.js"></script>

   
</head>
<body>
    <form id="form1" runat="server">
         <script src="https://content.jwplatform.com/players/JGjET8HV-DzNBF8a9.js"></script>
          <div id="mediaplayer" class="player">
                    </div>
        <script type='text/javascript'>
            jwplayer('mediaplayer').setup({
                flashplayer: '/Themes/Clips/JwPlayer/newJwPlayer/jwplayer.flash.swf',
                file: 'http://localhost:4531/Upload/Film/Video/loop_112_1_simple_20170116_1535392018718167.mp4',
                image: 'http://atarirani.com/Upload/Film/Large/636671584293153441.jpg',
                title: 'title',
                controls: "false",
                autostart: true,
                autoplay: true,
                repeat: 'always',
                playbackRateControls: [0.25, 0.75, 1, 1.25],
                preload: 'auto',
               
                
            });
           
                        </script>
       
           
       
        

    
       



<%-- <div id="video_bck">
        <div id="video"></div>
        <script type="text/javascript">         
            $(document).ready(function ($) {
                var w_height = $(window).height();
                var w_width = $(window).width();
                if (navigator.userAgent.match(/iPad/i) != null || navigator.userAgent.match(/iPhone/i) != null || navigator.userAgent.match(/android/i) != null) {
                    jwplayer("video").setup({
                        height: w_height,
                        width: w_width,
                        file: "http://localhost:4531/Upload/Film/Video/loop_112_1_simple_20170116_1535392018718167.mp4",
                        stretching: "fill",
                        autostart: true,
                        repeat: "true",
                        skin: "six.xml",
                        events: {
                            onPause: function (event) {
                                jwplayer('video').play();
                            }
                        }
                    });
                } else {
                    jwplayer("video").setup({
                       /// height: w_height,
                       // width: w_width,
                        file: "http://localhost:4531/Upload/Film/Video/loop_112_1_simple_20170116_1535392018718167.mp4",
                        controls: "false",
                        stretching: "fill",
                        autostart: true,
                        repeat: "true",
                        events: {
                            onPause: function (event) {
                                jwplayer('video').play();
                            }
                        }
                    });
                }
                $(window).resize(function (e) {
                    var new_w_height = $(window).height();
                    var new_w_width = $(window).width();
                    jwplayer("video").resize(new_w_width, new_w_height);
                });
            });
        </script>
        </div>
        <div id="box">
            <br />
            <br />
            Hello GitHub! 
        </div>--%>
        <script>
            $('.player').each((index, video) => {
                url = $(video).attr('url')

                if (Hls.isSupported()) {
                    alert('00000');
                    var hls = new Hls();
                    hls.loadSource(url);
                    hls.attachMedia(video);
                }
            })
    </script>
    </form>
</body>
</html>
