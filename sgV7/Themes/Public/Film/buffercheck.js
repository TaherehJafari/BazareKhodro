(function(jwplayer) {

    var buffercheck = function(player, config, div) {
        var bufferTime = 0;
        var bufferStart = -1;
        var lastPlay = Date.now();
        var hideBufferTimeout;
        var checkBufferTimeout;
        var canSelectLower = function(){
            if (player.getPlaylist()[0].sources.length > 1)
                return true;
            return false;
        };
        var setupBuffer = function() {
            if (canSelectLower()){
                player.onBuffer(startBuffer);
                player.onPlay(stopBuffer);
                player.onPause( stopBuffer );
                player.onQualityLevels(hideBuffer);
                if (!div.hasChildNodes('div')){
                    var mydiv = document.createElement("div");
                    mydiv.innerHTML = 'برای تطابق سرعت اینترنت با کیفیت ویدیو اینجا کلیک کنید.';
                    mydiv.onclick = function(){
                        var currentQ = player.getCurrentQuality();
                        if (currentQ > 0){
                            currentQ--;
                            player.setCurrentQuality(currentQ);
                        }
                        hideBuffer();
                    };

                    mydiv.style['color'] = 'white';
                    mydiv.style['direction'] = 'rtl';
                    mydiv.style['font-family'] = 'IRANSans,tahoma';
                    mydiv.style['font-size'] = '12px';
                    mydiv.style['border-radius'] = '6px';
                    mydiv.style['background-color'] = 'rgba(0, 0, 0, .3)';
                    mydiv.style['padding'] = '5px 25px';
                    mydiv.style['margin'] = '0px 20px';
                    mydiv.style['cursor'] = 'pointer';
                    div.appendChild(mydiv);
                }
                if (player.renderingMode == 'flash') {
                    setStyle({
                        position: 'absolute',
                        bottom: '45px',
                        margin: '0',
                        padding: '0',
                        width: '100%',
                        direction: 'ltr',
                        textAlign: 'right',
                        opacity: 0,
                        display: 'none'
                    });
                }
            }
        };

        var showBuffer = function() {
            clearTimeout(hideBufferTimeout);
            var currentQ = player.getCurrentQuality();
            if (currentQ > 0){
                setStyle({
                    opacity: 1,
                    display: 'block'
                });
            }
        };

        var hideBuffer = function() {
            setStyle({
                opacity: 0,
                display: 'none'
            });
        };

        var setStyle = function(object) {
            for (var style in object) {
                div.style[style] = object[style];
            }
            div.style['top'] = null;
        };

        var stopBuffer = function(){
            if (bufferStart > 0){
                var now = Date.now();
                // console.log('stopBuffer', (now - lastPlay)/1000);
                bufferTime += now - bufferStart;
                if ((now - lastPlay) >= 10000){
                    bufferStart = -1;
                    lastPlay = now;
                }
            }
        };
        var startBuffer = function(state){
            var now = Date.now();
            // console.log('startBuffer', (now - lastPlay)/1000);
            // if (state.oldstate == "PLAYING" || state.oldstate == "IDLE"){
                if ((now - lastPlay) >= 10000 || bufferStart < 0){
                    bufferStart = now;
                }
            // }
            clearTimeout(checkBufferTimeout);
            checkBufferTimeout = setTimeout(checkBuffer, 11000);
            checkBuffer();
        };
        var checkBuffer = function(){
            var now = Date.now();
            // console.log('checkBuffer', (now - bufferStart)/1000, player.getState());
            if ((bufferStart > 0) && ((now - bufferStart) > 10000)){

                if (player.getState() == 'PLAYING' && (now - lastPlay) >= 10000){
                    bufferStart = -1;
                    lastPlay = now;
                    hideBuffer();
                } else {
                    showBuffer();
                }
                clearTimeout(checkBufferTimeout);
                hideBufferTimeout = setTimeout(function(){
                    if (bufferStart == -1){
                        hideBuffer();
                    } else {
                        clearTimeout(checkBufferTimeout);
                        checkBuffer();
                    }
                }, 12000);
            } else {
                hideBufferTimeout = setTimeout(function(){
                    if (bufferStart == -1){
                        hideBuffer();
                    } else {
                        clearTimeout(checkBufferTimeout);
                        checkBuffer();
                    }
                }, 6000);
            }
        };

        // Matches our text container to the size of the player instance
        this.resize = function(width, height) {
            setStyle({
                position: 'absolute',
                bottom: '45px',
                margin: '0',
                padding: '0',
                width: '100%',
                textAlign: 'right',
                opacity: 0,
                display: 'none'
            });
        };

        // Bind player events
        player.onBeforePlay(setupBuffer);

        player.onComplete(hideBuffer);
    };

    jwplayer().registerPlugin('buffercheck', '6.9', buffercheck);

})(jwplayer);
