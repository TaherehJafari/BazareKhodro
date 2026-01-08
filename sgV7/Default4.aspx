<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Default4.aspx.cs" Inherits="Default4" %>

<!DOCTYPE html>
<html lang="en" dir="ltr">
  <head>
    <meta charset="UTF-8">
    <meta name="viewport" content="width=device-width, initial-scale=1">
    <title>Player</title>
  </head>
  <body>
  <video controls class="player" url="http://test1.hostek.ir:4011/video/ApPiKSoSK56z3Lllv13h5djBmFBTGifAfai0KUZJl2gJy7ZqJajfIo0VYp6rVF3n"></video>
    <script src="http://ajax.googleapis.com/ajax/libs/jquery/1.9.1/jquery.min.js"></script>
    <script src="./assets/js/hls.js"></script>
    <script>
        $('.player').each((index, video) => {
            url = $(video).attr('url')

            if (Hls.isSupported()) {
                var hls = new Hls();
                hls.loadSource(url);
                hls.attachMedia(video);
            }
        })
    </script>

  </body>
</html>
