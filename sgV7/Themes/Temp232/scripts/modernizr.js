/*! modernizr 3.6.0 (Custom Build) | MIT *
 * https://modernizr.com/download/?-canvas-cssfilters-csstransforms-csstransforms3d-fullscreen-geolocation-hashchange-history-inlinesvg-localstorage-objectfit-sessionstorage-svg-svgclippaths-touchevents-addtest-domprefixes-hasevent-mq-prefixes-setclasses-shiv-testallprops-testprop-teststyles !*/
 !function(e, t, n) {
    function r(e, t) {
        return typeof e === t
    }
    function o() {
        var e, t, n, o, i, a, s;
        for (var l in b)
            if (b.hasOwnProperty(l)) {
                if (e = [],
                t = b[l],
                t.name && (e.push(t.name.toLowerCase()),
                t.options && t.options.aliases && t.options.aliases.length))
                    for (n = 0; n < t.options.aliases.length; n++)
                        e.push(t.options.aliases[n].toLowerCase());
                for (o = r(t.fn, "function") ? t.fn() : t.fn,
                i = 0; i < e.length; i++)
                    a = e[i],
                    s = a.split("."),
                    1 === s.length ? Modernizr[s[0]] = o : (!Modernizr[s[0]] || Modernizr[s[0]]instanceof Boolean || (Modernizr[s[0]] = new Boolean(Modernizr[s[0]])),
                    Modernizr[s[0]][s[1]] = o),
                    C.push((o ? "" : "no-") + s.join("-"))
            }
    }
    function i(e) {
        var t = E.className
          , n = Modernizr._config.classPrefix || "";
        if (_ && (t = t.baseVal),
        Modernizr._config.enableJSClass) {
            var r = new RegExp("(^|\\s)" + n + "no-js(\\s|$)");
            t = t.replace(r, "$1" + n + "js$2")
        }
        Modernizr._config.enableClasses && (t += " " + n + e.join(" " + n),
        _ ? E.className.baseVal = t : E.className = t)
    }
    function a(e, t) {
        if ("object" == typeof e)
            for (var n in e)
                P(e, n) && a(n, e[n]);
        else {
            e = e.toLowerCase();
            var r = e.split(".")
              , o = Modernizr[r[0]];
            if (2 == r.length && (o = o[r[1]]),
            "undefined" != typeof o)
                return Modernizr;
            t = "function" == typeof t ? t() : t,
            1 == r.length ? Modernizr[r[0]] = t : (!Modernizr[r[0]] || Modernizr[r[0]]instanceof Boolean || (Modernizr[r[0]] = new Boolean(Modernizr[r[0]])),
            Modernizr[r[0]][r[1]] = t),
            i([(t && 0 != t ? "" : "no-") + r.join("-")]),
            Modernizr._trigger(e, t)
        }
        return Modernizr
    }
    function s() {
        return "function" != typeof t.createElement ? t.createElement(arguments[0]) : _ ? t.createElementNS.call(t, "http://www.w3.org/2000/svg", arguments[0]) : t.createElement.apply(t, arguments)
    }
    function l(e, t) {
        return !!~("" + e).indexOf(t)
    }
    function u() {
        var e = t.body;
        return e || (e = s(_ ? "svg" : "body"),
        e.fake = !0),
        e
    }
    function c(e, n, r, o) {
        var i, a, l, c, f = "modernizr", d = s("div"), p = u();
        if (parseInt(r, 10))
            for (; r--; )
                l = s("div"),
                l.id = o ? o[r] : f + (r + 1),
                d.appendChild(l);
        return i = s("style"),
        i.type = "text/css",
        i.id = "s" + f,
        (p.fake ? p : d).appendChild(i),
        p.appendChild(d),
        i.styleSheet ? i.styleSheet.cssText = e : i.appendChild(t.createTextNode(e)),
        d.id = f,
        p.fake && (p.style.background = "",
        p.style.overflow = "hidden",
        c = E.style.overflow,
        E.style.overflow = "hidden",
        E.appendChild(p)),
        a = n(d, e),
        p.fake ? (p.parentNode.removeChild(p),
        E.style.overflow = c,
        E.offsetHeight) : d.parentNode.removeChild(d),
        !!a
    }
    function f(e) {
        return e.replace(/([a-z])-([a-z])/g, function(e, t, n) {
            return t + n.toUpperCase()
        }).replace(/^-/, "")
    }
    function d(e, t) {
        return function() {
            return e.apply(t, arguments)
        }
    }
    function p(e, t, n) {
        var o;
        for (var i in e)
            if (e[i]in t)
                return n === !1 ? e[i] : (o = t[e[i]],
                r(o, "function") ? d(o, n || t) : o);
        return !1
    }
    function m(e) {
        return e.replace(/([A-Z])/g, function(e, t) {
            return "-" + t.toLowerCase()
        }).replace(/^ms-/, "-ms-")
    }
    function h(t, n, r) {
        var o;
        if ("getComputedStyle"in e) {
            o = getComputedStyle.call(e, t, n);
            var i = e.console;
            if (null !== o)
                r && (o = o.getPropertyValue(r));
            else if (i) {
                var a = i.error ? "error" : "log";
                i[a].call(i, "getComputedStyle returning null, its possible modernizr test results are inaccurate")
            }
        } else
            o = !n && t.currentStyle && t.currentStyle[r];
        return o
    }
    function v(t, r) {
        var o = t.length;
        if ("CSS"in e && "supports"in e.CSS) {
            for (; o--; )
                if (e.CSS.supports(m(t[o]), r))
                    return !0;
            return !1
        }
        if ("CSSSupportsRule"in e) {
            for (var i = []; o--; )
                i.push("(" + m(t[o]) + ":" + r + ")");
            return i = i.join(" or "),
            c("@supports (" + i + ") { #modernizr { position: absolute; } }", function(e) {
                return "absolute" == h(e, null, "position")
            })
        }
        return n
    }
    function g(e, t, o, i) {
        function a() {
            c && (delete R.style,
            delete R.modElem)
        }
        if (i = r(i, "undefined") ? !1 : i,
        !r(o, "undefined")) {
            var u = v(e, o);
            if (!r(u, "undefined"))
                return u
        }
        for (var c, d, p, m, h, g = ["modernizr", "tspan", "samp"]; !R.style && g.length; )
            c = !0,
            R.modElem = s(g.shift()),
            R.style = R.modElem.style;
        for (p = e.length,
        d = 0; p > d; d++)
            if (m = e[d],
            h = R.style[m],
            l(m, "-") && (m = f(m)),
            R.style[m] !== n) {
                if (i || r(o, "undefined"))
                    return a(),
                    "pfx" == t ? m : !0;
                try {
                    R.style[m] = o
                } catch (y) {}
                if (R.style[m] != h)
                    return a(),
                    "pfx" == t ? m : !0
            }
        return a(),
        !1
    }
    function y(e, t, n, o, i) {
        var a = e.charAt(0).toUpperCase() + e.slice(1)
          , s = (e + " " + k.join(a + " ") + a).split(" ");
        return r(t, "string") || r(t, "undefined") ? g(s, t, o, i) : (s = (e + " " + z.join(a + " ") + a).split(" "),
        p(s, t, n))
    }
    function S(e, t, r) {
        return y(e, n, n, t, r)
    }
    var C = []
      , b = []
      , w = {
        _version: "3.6.0",
        _config: {
            classPrefix: "",
            enableClasses: !0,
            enableJSClass: !0,
            usePrefixes: !0
        },
        _q: [],
        on: function(e, t) {
            var n = this;
            setTimeout(function() {
                t(n[e])
            }, 0)
        },
        addTest: function(e, t, n) {
            b.push({
                name: e,
                fn: t,
                options: n
            })
        },
        addAsyncTest: function(e) {
            b.push({
                name: null,
                fn: e
            })
        }
    }
      , Modernizr = function() {};
    Modernizr.prototype = w,
    Modernizr = new Modernizr,
    Modernizr.addTest("geolocation", "geolocation"in navigator),
    Modernizr.addTest("history", function() {
        var t = navigator.userAgent;
        return -1 === t.indexOf("Android 2.") && -1 === t.indexOf("Android 4.0") || -1 === t.indexOf("Mobile Safari") || -1 !== t.indexOf("Chrome") || -1 !== t.indexOf("Windows Phone") || "file:" === location.protocol ? e.history && "pushState"in e.history : !1
    }),
    Modernizr.addTest("svg", !!t.createElementNS && !!t.createElementNS("http://www.w3.org/2000/svg", "svg").createSVGRect),
    Modernizr.addTest("localstorage", function() {
        var e = "modernizr";
        try {
            return localStorage.setItem(e, e),
            localStorage.removeItem(e),
            !0
        } catch (t) {
            return !1
        }
    }),
    Modernizr.addTest("sessionstorage", function() {
        var e = "modernizr";
        try {
            return sessionStorage.setItem(e, e),
            sessionStorage.removeItem(e),
            !0
        } catch (t) {
            return !1
        }
    });
    var x = w._config.usePrefixes ? " -webkit- -moz- -o- -ms- ".split(" ") : ["", ""];
    w._prefixes = x;
    var E = t.documentElement
      , _ = "svg" === E.nodeName.toLowerCase();
    _ || !function(e, t) {
        function n(e, t) {
            var n = e.createElement("p")
              , r = e.getElementsByTagName("head")[0] || e.documentElement;
            return n.innerHTML = "x<style>" + t + "</style>",
            r.insertBefore(n.lastChild, r.firstChild)
        }
        function r() {
            var e = S.elements;
            return "string" == typeof e ? e.split(" ") : e
        }
        function o(e, t) {
            var n = S.elements;
            "string" != typeof n && (n = n.join(" ")),
            "string" != typeof e && (e = e.join(" ")),
            S.elements = n + " " + e,
            u(t)
        }
        function i(e) {
            var t = y[e[v]];
            return t || (t = {},
            g++,
            e[v] = g,
            y[g] = t),
            t
        }
        function a(e, n, r) {
            if (n || (n = t),
            f)
                return n.createElement(e);
            r || (r = i(n));
            var o;
            return o = r.cache[e] ? r.cache[e].cloneNode() : h.test(e) ? (r.cache[e] = r.createElem(e)).cloneNode() : r.createElem(e),
            !o.canHaveChildren || m.test(e) || o.tagUrn ? o : r.frag.appendChild(o)
        }
        function s(e, n) {
            if (e || (e = t),
            f)
                return e.createDocumentFragment();
            n = n || i(e);
            for (var o = n.frag.cloneNode(), a = 0, s = r(), l = s.length; l > a; a++)
                o.createElement(s[a]);
            return o
        }
        function l(e, t) {
            t.cache || (t.cache = {},
            t.createElem = e.createElement,
            t.createFrag = e.createDocumentFragment,
            t.frag = t.createFrag()),
            e.createElement = function(n) {
                return S.shivMethods ? a(n, e, t) : t.createElem(n)
            }
            ,
            e.createDocumentFragment = Function("h,f", "return function(){var n=f.cloneNode(),c=n.createElement;h.shivMethods&&(" + r().join().replace(/[\w\-:]+/g, function(e) {
                return t.createElem(e),
                t.frag.createElement(e),
                'c("' + e + '")'
            }) + ");return n}")(S, t.frag)
        }
        function u(e) {
            e || (e = t);
            var r = i(e);
            return !S.shivCSS || c || r.hasCSS || (r.hasCSS = !!n(e, "article,aside,dialog,figcaption,figure,footer,header,hgroup,main,nav,section{display:block}mark{background:#FF0;color:#000}template{display:none}")),
            f || l(e, r),
            e
        }
        var c, f, d = "3.7.3", p = e.html5 || {}, m = /^<|^(?:button|map|select|textarea|object|iframe|option|optgroup)$/i, h = /^(?:a|b|code|div|fieldset|h1|h2|h3|h4|h5|h6|i|label|li|ol|p|q|span|strong|style|table|tbody|td|th|tr|ul)$/i, v = "_html5shiv", g = 0, y = {};
        !function() {
            try {
                var e = t.createElement("a");
                e.innerHTML = "<xyz></xyz>",
                c = "hidden"in e,
                f = 1 == e.childNodes.length || function() {
                    t.createElement("a");
                    var e = t.createDocumentFragment();
                    return "undefined" == typeof e.cloneNode || "undefined" == typeof e.createDocumentFragment || "undefined" == typeof e.createElement
                }()
            } catch (n) {
                c = !0,
                f = !0
            }
        }();
        var S = {
            elements: p.elements || "abbr article aside audio bdi canvas data datalist details dialog figcaption figure footer header hgroup main mark meter nav output picture progress section summary template time video",
            version: d,
            shivCSS: p.shivCSS !== !1,
            supportsUnknownElements: f,
            shivMethods: p.shivMethods !== !1,
            type: "default",
            shivDocument: u,
            createElement: a,
            createDocumentFragment: s,
            addElements: o
        };
        e.html5 = S,
        u(t),
        "object" == typeof module && module.exports && (module.exports = S)
    }("undefined" != typeof e ? e : this, t);
    var T = "CSS"in e && "supports"in e.CSS
      , j = "supportsCSS"in e;
    Modernizr.addTest("supports", T || j);
    var N = "Moz O ms Webkit"
      , z = w._config.usePrefixes ? N.toLowerCase().split(" ") : [];
    w._domPrefixes = z;
    var P;
    !function() {
        var e = {}.hasOwnProperty;
        P = r(e, "undefined") || r(e.call, "undefined") ? function(e, t) {
            return t in e && r(e.constructor.prototype[t], "undefined")
        }
        : function(t, n) {
            return e.call(t, n)
        }
    }(),
    w._l = {},
    w.on = function(e, t) {
        this._l[e] || (this._l[e] = []),
        this._l[e].push(t),
        Modernizr.hasOwnProperty(e) && setTimeout(function() {
            Modernizr._trigger(e, Modernizr[e])
        }, 0)
    }
    ,
    w._trigger = function(e, t) {
        if (this._l[e]) {
            var n = this._l[e];
            setTimeout(function() {
                var e, r;
                for (e = 0; e < n.length; e++)
                    (r = n[e])(t)
            }, 0),
            delete this._l[e]
        }
    }
    ,
    Modernizr._q.push(function() {
        w.addTest = a
    });
    var M = function() {
        function e(e, t) {
            var o;
            return e ? (t && "string" != typeof t || (t = s(t || "div")),
            e = "on" + e,
            o = e in t,
            !o && r && (t.setAttribute || (t = s("div")),
            t.setAttribute(e, ""),
            o = "function" == typeof t[e],
            t[e] !== n && (t[e] = n),
            t.removeAttribute(e)),
            o) : !1
        }
        var r = !("onblur"in t.documentElement);
        return e
    }();
    w.hasEvent = M,
    Modernizr.addTest("hashchange", function() {
        return M("hashchange", e) === !1 ? !1 : t.documentMode === n || t.documentMode > 7
    }),
    Modernizr.addTest("canvas", function() {
        var e = s("canvas");
        return !(!e.getContext || !e.getContext("2d"))
    }),
    Modernizr.addTest("inlinesvg", function() {
        var e = s("div");
        return e.innerHTML = "<svg/>",
        "http://www.w3.org/2000/svg" == ("undefined" != typeof SVGRect && e.firstChild && e.firstChild.namespaceURI)
    });
    var A = {}.toString;
    Modernizr.addTest("svgclippaths", function() {
        return !!t.createElementNS && /SVGClipPath/.test(A.call(t.createElementNS("http://www.w3.org/2000/svg", "clipPath")))
    });
    var F = function() {
        var t = e.matchMedia || e.msMatchMedia;
        return t ? function(e) {
            var n = t(e);
            return n && n.matches || !1
        }
        : function(t) {
            var n = !1;
            return c("@media " + t + " { #modernizr { position: absolute; } }", function(t) {
                n = "absolute" == (e.getComputedStyle ? e.getComputedStyle(t, null) : t.currentStyle).position
            }),
            n
        }
    }();
    w.mq = F;
    var O = w.testStyles = c;
    Modernizr.addTest("touchevents", function() {
        var n;
        if ("ontouchstart"in e || e.DocumentTouch && t instanceof DocumentTouch)
            n = !0;
        else {
            var r = ["@media (", x.join("touch-enabled),("), "heartz", ")", "{#modernizr{top:9px;position:absolute}}"].join("");
            O(r, function(e) {
                n = 9 === e.offsetTop
            })
        }
        return n
    });
    var k = w._config.usePrefixes ? N.split(" ") : [];
    w._cssomPrefixes = k;
    var L = function(t) {
        var r, o = x.length, i = e.CSSRule;
        if ("undefined" == typeof i)
            return n;
        if (!t)
            return !1;
        if (t = t.replace(/^@/, ""),
        r = t.replace(/-/g, "_").toUpperCase() + "_RULE",
        r in i)
            return "@" + t;
        for (var a = 0; o > a; a++) {
            var s = x[a]
              , l = s.toUpperCase() + "_" + r;
            if (l in i)
                return "@-" + s.toLowerCase() + "-" + t
        }
        return !1
    };
    w.atRule = L;
    var D = {
        elem: s("modernizr")
    };
    Modernizr._q.push(function() {
        delete D.elem
    });
    var R = {
        style: D.elem.style
    };
    Modernizr._q.unshift(function() {
        delete R.style
    });
    w.testProp = function(e, t, r) {
        return g([e], n, t, r)
    }
    ;
    w.testAllProps = y,
    w.testAllProps = S,
    Modernizr.addTest("cssfilters", function() {
        if (Modernizr.supports)
            return S("filter", "blur(2px)");
        var e = s("a");
        return e.style.cssText = x.join("filter:blur(2px); "),
        !!e.style.length && (t.documentMode === n || t.documentMode > 9)
    }),
    Modernizr.addTest("csstransforms", function() {
        return -1 === navigator.userAgent.indexOf("Android 2.") && S("transform", "scale(1)", !0)
    }),
    Modernizr.addTest("csstransforms3d", function() {
        return !!S("perspective", "1px", !0)
    });
    var q = w.prefixed = function(e, t, n) {
        return 0 === e.indexOf("@") ? L(e) : (-1 != e.indexOf("-") && (e = f(e)),
        t ? y(e, t, n) : y(e, "pfx"))
    }
    ;
    Modernizr.addTest("fullscreen", !(!q("exitFullscreen", t, !1) && !q("cancelFullScreen", t, !1))),
    Modernizr.addTest("objectfit", !!q("objectFit"), {
        aliases: ["object-fit"]
    }),
    o(),
    i(C),
    delete w.addTest,
    delete w.addAsyncTest;
    for (var U = 0; U < Modernizr._q.length; U++)
        Modernizr._q[U]();
    e.Modernizr = Modernizr
}(window, document);