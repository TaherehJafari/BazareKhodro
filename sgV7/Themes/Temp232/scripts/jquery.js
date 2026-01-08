/*! jQuery v3.6.0 | (c) OpenJS Foundation and other contributors | jquery.org/license */
!function(e, t) {
    "use strict";
    "object" == typeof module && "object" == typeof module.exports ? module.exports = e.document ? t(e, !0) : function(e) {
        if (!e.document)
            throw new Error("jQuery requires a window with a document");
        return t(e)
    }
    : t(e)
}("undefined" != typeof window ? window : this, function(C, e) {
    "use strict";
    var t = []
      , r = Object.getPrototypeOf
      , s = t.slice
      , g = t.flat ? function(e) {
        return t.flat.call(e)
    }
    : function(e) {
        return t.concat.apply([], e)
    }
      , u = t.push
      , i = t.indexOf
      , n = {}
      , o = n.toString
      , v = n.hasOwnProperty
      , a = v.toString
      , l = a.call(Object)
      , y = {}
      , m = function(e) {
        return "function" == typeof e && "number" != typeof e.nodeType && "function" != typeof e.item
    }
      , x = function(e) {
        return null != e && e === e.window
    }
      , E = C.document
      , c = {
        type: !0,
        src: !0,
        nonce: !0,
        noModule: !0
    };
    function b(e, t, n) {
        var r, i, o = (n = n || E).createElement("script");
        if (o.text = e,
        t)
            for (r in c)
                (i = t[r] || t.getAttribute && t.getAttribute(r)) && o.setAttribute(r, i);
        n.head.appendChild(o).parentNode.removeChild(o)
    }
    function w(e) {
        return null == e ? e + "" : "object" == typeof e || "function" == typeof e ? n[o.call(e)] || "object" : typeof e
    }
    var f = "3.6.0"
      , S = function(e, t) {
        return new S.fn.init(e,t)
    };
    function p(e) {
        var t = !!e && "length"in e && e.length
          , n = w(e);
        return !m(e) && !x(e) && ("array" === n || 0 === t || "number" == typeof t && 0 < t && t - 1 in e)
    }
    S.fn = S.prototype = {
        jquery: f,
        constructor: S,
        length: 0,
        toArray: function() {
            return s.call(this)
        },
        get: function(e) {
            return null == e ? s.call(this) : e < 0 ? this[e + this.length] : this[e]
        },
        pushStack: function(e) {
            var t = S.merge(this.constructor(), e);
            return t.prevObject = this,
            t
        },
        each: function(e) {
            return S.each(this, e)
        },
        map: function(n) {
            return this.pushStack(S.map(this, function(e, t) {
                return n.call(e, t, e)
            }))
        },
        slice: function() {
            return this.pushStack(s.apply(this, arguments))
        },
        first: function() {
            return this.eq(0)
        },
        last: function() {
            return this.eq(-1)
        },
        even: function() {
            return this.pushStack(S.grep(this, function(e, t) {
                return (t + 1) % 2
            }))
        },
        odd: function() {
            return this.pushStack(S.grep(this, function(e, t) {
                return t % 2
            }))
        },
        eq: function(e) {
            var t = this.length
              , n = +e + (e < 0 ? t : 0);
            return this.pushStack(0 <= n && n < t ? [this[n]] : [])
        },
        end: function() {
            return this.prevObject || this.constructor()
        },
        push: u,
        sort: t.sort,
        splice: t.splice
    },
    S.extend = S.fn.extend = function() {
        var e, t, n, r, i, o, a = arguments[0] || {}, s = 1, u = arguments.length, l = !1;
        for ("boolean" == typeof a && (l = a,
        a = arguments[s] || {},
        s++),
        "object" == typeof a || m(a) || (a = {}),
        s === u && (a = this,
        s--); s < u; s++)
            if (null != (e = arguments[s]))
                for (t in e)
                    r = e[t],
                    "__proto__" !== t && a !== r && (l && r && (S.isPlainObject(r) || (i = Array.isArray(r))) ? (n = a[t],
                    o = i && !Array.isArray(n) ? [] : i || S.isPlainObject(n) ? n : {},
                    i = !1,
                    a[t] = S.extend(l, o, r)) : void 0 !== r && (a[t] = r));
        return a
    }
    ,
    S.extend({
        expando: "jQuery" + (f + Math.random()).replace(/\D/g, ""),
        isReady: !0,
        error: function(e) {
            throw new Error(e)
        },
        noop: function() {},
        isPlainObject: function(e) {
            var t, n;
            return !(!e || "[object Object]" !== o.call(e)) && (!(t = r(e)) || "function" == typeof (n = v.call(t, "constructor") && t.constructor) && a.call(n) === l)
        },
        isEmptyObject: function(e) {
            var t;
            for (t in e)
                return !1;
            return !0
        },
        globalEval: function(e, t, n) {
            b(e, {
                nonce: t && t.nonce
            }, n)
        },
        each: function(e, t) {
            var n, r = 0;
            if (p(e)) {
                for (n = e.length; r < n; r++)
                    if (!1 === t.call(e[r], r, e[r]))
                        break
            } else
                for (r in e)
                    if (!1 === t.call(e[r], r, e[r]))
                        break;
            return e
        },
        makeArray: function(e, t) {
            var n = t || [];
            return null != e && (p(Object(e)) ? S.merge(n, "string" == typeof e ? [e] : e) : u.call(n, e)),
            n
        },
        inArray: function(e, t, n) {
            return null == t ? -1 : i.call(t, e, n)
        },
        merge: function(e, t) {
            for (var n = +t.length, r = 0, i = e.length; r < n; r++)
                e[i++] = t[r];
            return e.length = i,
            e
        },
        grep: function(e, t, n) {
            for (var r = [], i = 0, o = e.length, a = !n; i < o; i++)
                !t(e[i], i) !== a && r.push(e[i]);
            return r
        },
        map: function(e, t, n) {
            var r, i, o = 0, a = [];
            if (p(e))
                for (r = e.length; o < r; o++)
                    null != (i = t(e[o], o, n)) && a.push(i);
            else
                for (o in e)
                    null != (i = t(e[o], o, n)) && a.push(i);
            return g(a)
        },
        guid: 1,
        support: y
    }),
    "function" == typeof Symbol && (S.fn[Symbol.iterator] = t[Symbol.iterator]),
    S.each("Boolean Number String Function Array Date RegExp Object Error Symbol".split(" "), function(e, t) {
        n["[object " + t + "]"] = t.toLowerCase()
    });
    var d = function(n) {
        var e, d, b, o, i, h, f, g, w, u, l, T, C, a, E, v, s, c, y, S = "sizzle" + 1 * new Date, p = n.document, k = 0, r = 0, m = ue(), x = ue(), A = ue(), N = ue(), j = function(e, t) {
            return e === t && (l = !0),
            0
        }, D = {}.hasOwnProperty, t = [], q = t.pop, L = t.push, H = t.push, O = t.slice, P = function(e, t) {
            for (var n = 0, r = e.length; n < r; n++)
                if (e[n] === t)
                    return n;
            return -1
        }, R = "checked|selected|async|autofocus|autoplay|controls|defer|disabled|hidden|ismap|loop|multiple|open|readonly|required|scoped", M = "[\\x20\\t\\r\\n\\f]", I = "(?:\\\\[\\da-fA-F]{1,6}" + M + "?|\\\\[^\\r\\n\\f]|[\\w-]|[^\0-\\x7f])+", W = "\\[" + M + "*(" + I + ")(?:" + M + "*([*^$|!~]?=)" + M + "*(?:'((?:\\\\.|[^\\\\'])*)'|\"((?:\\\\.|[^\\\\\"])*)\"|(" + I + "))|)" + M + "*\\]", F = ":(" + I + ")(?:\\((('((?:\\\\.|[^\\\\'])*)'|\"((?:\\\\.|[^\\\\\"])*)\")|((?:\\\\.|[^\\\\()[\\]]|" + W + ")*)|.*)\\)|)", B = new RegExp(M + "+","g"), $ = new RegExp("^" + M + "+|((?:^|[^\\\\])(?:\\\\.)*)" + M + "+$","g"), _ = new RegExp("^" + M + "*," + M + "*"), z = new RegExp("^" + M + "*([>+~]|" + M + ")" + M + "*"), U = new RegExp(M + "|>"), X = new RegExp(F), V = new RegExp("^" + I + "$"), G = {
            ID: new RegExp("^#(" + I + ")"),
            CLASS: new RegExp("^\\.(" + I + ")"),
            TAG: new RegExp("^(" + I + "|[*])"),
            ATTR: new RegExp("^" + W),
            PSEUDO: new RegExp("^" + F),
            CHILD: new RegExp("^:(only|first|last|nth|nth-last)-(child|of-type)(?:\\(" + M + "*(even|odd|(([+-]|)(\\d*)n|)" + M + "*(?:([+-]|)" + M + "*(\\d+)|))" + M + "*\\)|)","i"),
            bool: new RegExp("^(?:" + R + ")$","i"),
            needsContext: new RegExp("^" + M + "*[>+~]|:(even|odd|eq|gt|lt|nth|first|last)(?:\\(" + M + "*((?:-\\d)?\\d*)" + M + "*\\)|)(?=[^-]|$)","i")
        }, Y = /HTML$/i, Q = /^(?:input|select|textarea|button)$/i, J = /^h\d$/i, K = /^[^{]+\{\s*\[native \w/, Z = /^(?:#([\w-]+)|(\w+)|\.([\w-]+))$/, ee = /[+~]/, te = new RegExp("\\\\[\\da-fA-F]{1,6}" + M + "?|\\\\([^\\r\\n\\f])","g"), ne = function(e, t) {
            var n = "0x" + e.slice(1) - 65536;
            return t || (n < 0 ? String.fromCharCode(n + 65536) : String.fromCharCode(n >> 10 | 55296, 1023 & n | 56320))
        }, re = /([\0-\x1f\x7f]|^-?\d)|^-$|[^\0-\x1f\x7f-\uFFFF\w-]/g, ie = function(e, t) {
            return t ? "\0" === e ? "\ufffd" : e.slice(0, -1) + "\\" + e.charCodeAt(e.length - 1).toString(16) + " " : "\\" + e
        }, oe = function() {
            T()
        }, ae = be(function(e) {
            return !0 === e.disabled && "fieldset" === e.nodeName.toLowerCase()
        }, {
            dir: "parentNode",
            next: "legend"
        });
        try {
            H.apply(t = O.call(p.childNodes), p.childNodes),
            t[p.childNodes.length].nodeType
        } catch (e) {
            H = {
                apply: t.length ? function(e, t) {
                    L.apply(e, O.call(t))
                }
                : function(e, t) {
                    var n = e.length
                      , r = 0;
                    while (e[n++] = t[r++])
                        ;
                    e.length = n - 1
                }
            }
        }
        function se(t, e, n, r) {
            var i, o, a, s, u, l, c, f = e && e.ownerDocument, p = e ? e.nodeType : 9;
            if (n = n || [],
            "string" != typeof t || !t || 1 !== p && 9 !== p && 11 !== p)
                return n;
            if (!r && (T(e),
            e = e || C,
            E)) {
                if (11 !== p && (u = Z.exec(t)))
                    if (i = u[1]) {
                        if (9 === p) {
                            if (!(a = e.getElementById(i)))
                                return n;
                            if (a.id === i)
                                return n.push(a),
                                n
                        } else if (f && (a = f.getElementById(i)) && y(e, a) && a.id === i)
                            return n.push(a),
                            n
                    } else {
                        if (u[2])
                            return H.apply(n, e.getElementsByTagName(t)),
                            n;
                        if ((i = u[3]) && d.getElementsByClassName && e.getElementsByClassName)
                            return H.apply(n, e.getElementsByClassName(i)),
                            n
                    }
                if (d.qsa && !N[t + " "] && (!v || !v.test(t)) && (1 !== p || "object" !== e.nodeName.toLowerCase())) {
                    if (c = t,
                    f = e,
                    1 === p && (U.test(t) || z.test(t))) {
                        (f = ee.test(t) && ye(e.parentNode) || e) === e && d.scope || ((s = e.getAttribute("id")) ? s = s.replace(re, ie) : e.setAttribute("id", s = S)),
                        o = (l = h(t)).length;
                        while (o--)
                            l[o] = (s ? "#" + s : ":scope") + " " + xe(l[o]);
                        c = l.join(",")
                    }
                    try {
                        return H.apply(n, f.querySelectorAll(c)),
                        n
                    } catch (e) {
                        N(t, !0)
                    } finally {
                        s === S && e.removeAttribute("id")
                    }
                }
            }
            return g(t.replace($, "$1"), e, n, r)
        }
        function ue() {
            var r = [];
            return function e(t, n) {
                return r.push(t + " ") > b.cacheLength && delete e[r.shift()],
                e[t + " "] = n
            }
        }
        function le(e) {
            return e[S] = !0,
            e
        }
        function ce(e) {
            var t = C.createElement("fieldset");
            try {
                return !!e(t)
            } catch (e) {
                return !1
            } finally {
                t.parentNode && t.parentNode.removeChild(t),
                t = null
            }
        }
        function fe(e, t) {
            var n = e.split("|")
              , r = n.length;
            while (r--)
                b.attrHandle[n[r]] = t
        }
        function pe(e, t) {
            var n = t && e
              , r = n && 1 === e.nodeType && 1 === t.nodeType && e.sourceIndex - t.sourceIndex;
            if (r)
                return r;
            if (n)
                while (n = n.nextSibling)
                    if (n === t)
                        return -1;
            return e ? 1 : -1
        }
        function de(t) {
            return function(e) {
                return "input" === e.nodeName.toLowerCase() && e.type === t
            }
        }
        function he(n) {
            return function(e) {
                var t = e.nodeName.toLowerCase();
                return ("input" === t || "button" === t) && e.type === n
            }
        }
        function ge(t) {
            return function(e) {
                return "form"in e ? e.parentNode && !1 === e.disabled ? "label"in e ? "label"in e.parentNode ? e.parentNode.disabled === t : e.disabled === t : e.isDisabled === t || e.isDisabled !== !t && ae(e) === t : e.disabled === t : "label"in e && e.disabled === t
            }
        }
        function ve(a) {
            return le(function(o) {
                return o = +o,
                le(function(e, t) {
                    var n, r = a([], e.length, o), i = r.length;
                    while (i--)
                        e[n = r[i]] && (e[n] = !(t[n] = e[n]))
                })
            })
        }
        function ye(e) {
            return e && "undefined" != typeof e.getElementsByTagName && e
        }
        for (e in d = se.support = {},
        i = se.isXML = function(e) {
            var t = e && e.namespaceURI
              , n = e && (e.ownerDocument || e).documentElement;
            return !Y.test(t || n && n.nodeName || "HTML")
        }
        ,
        T = se.setDocument = function(e) {
            var t, n, r = e ? e.ownerDocument || e : p;
            return r != C && 9 === r.nodeType && r.documentElement && (a = (C = r).documentElement,
            E = !i(C),
            p != C && (n = C.defaultView) && n.top !== n && (n.addEventListener ? n.addEventListener("unload", oe, !1) : n.attachEvent && n.attachEvent("onunload", oe)),
            d.scope = ce(function(e) {
                return a.appendChild(e).appendChild(C.createElement("div")),
                "undefined" != typeof e.querySelectorAll && !e.querySelectorAll(":scope fieldset div").length
            }),
            d.attributes = ce(function(e) {
                return e.className = "i",
                !e.getAttribute("className")
            }),
            d.getElementsByTagName = ce(function(e) {
                return e.appendChild(C.createComment("")),
                !e.getElementsByTagName("*").length
            }),
            d.getElementsByClassName = K.test(C.getElementsByClassName),
            d.getById = ce(function(e) {
                return a.appendChild(e).id = S,
                !C.getElementsByName || !C.getElementsByName(S).length
            }),
            d.getById ? (b.filter.ID = function(e) {
                var t = e.replace(te, ne);
                return function(e) {
                    return e.getAttribute("id") === t
                }
            }
            ,
            b.find.ID = function(e, t) {
                if ("undefined" != typeof t.getElementById && E) {
                    var n = t.getElementById(e);
                    return n ? [n] : []
                }
            }
            ) : (b.filter.ID = function(e) {
                var n = e.replace(te, ne);
                return function(e) {
                    var t = "undefined" != typeof e.getAttributeNode && e.getAttributeNode("id");
                    return t && t.value === n
                }
            }
            ,
            b.find.ID = function(e, t) {
                if ("undefined" != typeof t.getElementById && E) {
                    var n, r, i, o = t.getElementById(e);
                    if (o) {
                        if ((n = o.getAttributeNode("id")) && n.value === e)
                            return [o];
                        i = t.getElementsByName(e),
                        r = 0;
                        while (o = i[r++])
                            if ((n = o.getAttributeNode("id")) && n.value === e)
                                return [o]
                    }
                    return []
                }
            }
            ),
            b.find.TAG = d.getElementsByTagName ? function(e, t) {
                return "undefined" != typeof t.getElementsByTagName ? t.getElementsByTagName(e) : d.qsa ? t.querySelectorAll(e) : void 0
            }
            : function(e, t) {
                var n, r = [], i = 0, o = t.getElementsByTagName(e);
                if ("*" === e) {
                    while (n = o[i++])
                        1 === n.nodeType && r.push(n);
                    return r
                }
                return o
            }
            ,
            b.find.CLASS = d.getElementsByClassName && function(e, t) {
                if ("undefined" != typeof t.getElementsByClassName && E)
                    return t.getElementsByClassName(e)
            }
            ,
            s = [],
            v = [],
            (d.qsa = K.test(C.querySelectorAll)) && (ce(function(e) {
                var t;
                a.appendChild(e).innerHTML = "<a id='" + S + "'></a><select id='" + S + "-\r\\' msallowcapture=''><option selected=''></option></select>",
                e.querySelectorAll("[msallowcapture^='']").length && v.push("[*^$]=" + M + "*(?:''|\"\")"),
                e.querySelectorAll("[selected]").length || v.push("\\[" + M + "*(?:value|" + R + ")"),
                e.querySelectorAll("[id~=" + S + "-]").length || v.push("~="),
                (t = C.createElement("input")).setAttribute("name", ""),
                e.appendChild(t),
                e.querySelectorAll("[name='']").length || v.push("\\[" + M + "*name" + M + "*=" + M + "*(?:''|\"\")"),
                e.querySelectorAll(":checked").length || v.push(":checked"),
                e.querySelectorAll("a#" + S + "+*").length || v.push(".#.+[+~]"),
                e.querySelectorAll("\\\f"),
                v.push("[\\r\\n\\f]")
            }),
            ce(function(e) {
                e.innerHTML = "<a href='' disabled='disabled'></a><select disabled='disabled'><option/></select>";
                var t = C.createElement("input");
                t.setAttribute("type", "hidden"),
                e.appendChild(t).setAttribute("name", "D"),
                e.querySelectorAll("[name=d]").length && v.push("name" + M + "*[*^$|!~]?="),
                2 !== e.querySelectorAll(":enabled").length && v.push(":enabled", ":disabled"),
                a.appendChild(e).disabled = !0,
                2 !== e.querySelectorAll(":disabled").length && v.push(":enabled", ":disabled"),
                e.querySelectorAll("*,:x"),
                v.push(",.*:")
            })),
            (d.matchesSelector = K.test(c = a.matches || a.webkitMatchesSelector || a.mozMatchesSelector || a.oMatchesSelector || a.msMatchesSelector)) && ce(function(e) {
                d.disconnectedMatch = c.call(e, "*"),
                c.call(e, "[s!='']:x"),
                s.push("!=", F)
            }),
            v = v.length && new RegExp(v.join("|")),
            s = s.length && new RegExp(s.join("|")),
            t = K.test(a.compareDocumentPosition),
            y = t || K.test(a.contains) ? function(e, t) {
                var n = 9 === e.nodeType ? e.documentElement : e
                  , r = t && t.parentNode;
                return e === r || !(!r || 1 !== r.nodeType || !(n.contains ? n.contains(r) : e.compareDocumentPosition && 16 & e.compareDocumentPosition(r)))
            }
            : function(e, t) {
                if (t)
                    while (t = t.parentNode)
                        if (t === e)
                            return !0;
                return !1
            }
            ,
            j = t ? function(e, t) {
                if (e === t)
                    return l = !0,
                    0;
                var n = !e.compareDocumentPosition - !t.compareDocumentPosition;
                return n || (1 & (n = (e.ownerDocument || e) == (t.ownerDocument || t) ? e.compareDocumentPosition(t) : 1) || !d.sortDetached && t.compareDocumentPosition(e) === n ? e == C || e.ownerDocument == p && y(p, e) ? -1 : t == C || t.ownerDocument == p && y(p, t) ? 1 : u ? P(u, e) - P(u, t) : 0 : 4 & n ? -1 : 1)
            }
            : function(e, t) {
                if (e === t)
                    return l = !0,
                    0;
                var n, r = 0, i = e.parentNode, o = t.parentNode, a = [e], s = [t];
                if (!i || !o)
                    return e == C ? -1 : t == C ? 1 : i ? -1 : o ? 1 : u ? P(u, e) - P(u, t) : 0;
                if (i === o)
                    return pe(e, t);
                n = e;
                while (n = n.parentNode)
                    a.unshift(n);
                n = t;
                while (n = n.parentNode)
                    s.unshift(n);
                while (a[r] === s[r])
                    r++;
                return r ? pe(a[r], s[r]) : a[r] == p ? -1 : s[r] == p ? 1 : 0
            }
            ),
            C
        }
        ,
        se.matches = function(e, t) {
            return se(e, null, null, t)
        }
        ,
        se.matchesSelector = function(e, t) {
            if (T(e),
            d.matchesSelector && E && !N[t + " "] && (!s || !s.test(t)) && (!v || !v.test(t)))
                try {
                    var n = c.call(e, t);
                    if (n || d.disconnectedMatch || e.document && 11 !== e.document.nodeType)
                        return n
                } catch (e) {
                    N(t, !0)
                }
            return 0 < se(t, C, null, [e]).length
        }
        ,
        se.contains = function(e, t) {
            return (e.ownerDocument || e) != C && T(e),
            y(e, t)
        }
        ,
        se.attr = function(e, t) {
            (e.ownerDocument || e) != C && T(e);
            var n = b.attrHandle[t.toLowerCase()]
              , r = n && D.call(b.attrHandle, t.toLowerCase()) ? n(e, t, !E) : void 0;
            return void 0 !== r ? r : d.attributes || !E ? e.getAttribute(t) : (r = e.getAttributeNode(t)) && r.specified ? r.value : null
        }
        ,
        se.escape = function(e) {
            return (e + "").replace(re, ie)
        }
        ,
        se.error = function(e) {
            throw new Error("Syntax error, unrecognized expression: " + e)
        }
        ,
        se.uniqueSort = function(e) {
            var t, n = [], r = 0, i = 0;
            if (l = !d.detectDuplicates,
            u = !d.sortStable && e.slice(0),
            e.sort(j),
            l) {
                while (t = e[i++])
                    t === e[i] && (r = n.push(i));
                while (r--)
                    e.splice(n[r], 1)
            }
            return u = null,
            e
        }
        ,
        o = se.getText = function(e) {
            var t, n = "", r = 0, i = e.nodeType;
            if (i) {
                if (1 === i || 9 === i || 11 === i) {
                    if ("string" == typeof e.textContent)
                        return e.textContent;
                    for (e = e.firstChild; e; e = e.nextSibling)
                        n += o(e)
                } else if (3 === i || 4 === i)
                    return e.nodeValue
            } else
                while (t = e[r++])
                    n += o(t);
            return n
        }
        ,
        (b = se.selectors = {
            cacheLength: 50,
            createPseudo: le,
            match: G,
            attrHandle: {},
            find: {},
            relative: {
                ">": {
                    dir: "parentNode",
                    first: !0
                },
                " ": {
                    dir: "parentNode"
                },
                "+": {
                    dir: "previousSibling",
                    first: !0
                },
                "~": {
                    dir: "previousSibling"
                }
            },
            preFilter: {
                ATTR: function(e) {
                    return e[1] = e[1].replace(te, ne),
                    e[3] = (e[3] || e[4] || e[5] || "").replace(te, ne),
                    "~=" === e[2] && (e[3] = " " + e[3] + " "),
                    e.slice(0, 4)
                },
                CHILD: function(e) {
                    return e[1] = e[1].toLowerCase(),
                    "nth" === e[1].slice(0, 3) ? (e[3] || se.error(e[0]),
                    e[4] = +(e[4] ? e[5] + (e[6] || 1) : 2 * ("even" === e[3] || "odd" === e[3])),
                    e[5] = +(e[7] + e[8] || "odd" === e[3])) : e[3] && se.error(e[0]),
                    e
                },
                PSEUDO: function(e) {
                    var t, n = !e[6] && e[2];
                    return G.CHILD.test(e[0]) ? null : (e[3] ? e[2] = e[4] || e[5] || "" : n && X.test(n) && (t = h(n, !0)) && (t = n.indexOf(")", n.length - t) - n.length) && (e[0] = e[0].slice(0, t),
                    e[2] = n.slice(0, t)),
                    e.slice(0, 3))
                }
            },
            filter: {
                TAG: function(e) {
                    var t = e.replace(te, ne).toLowerCase();
                    return "*" === e ? function() {
                        return !0
                    }
                    : function(e) {
                        return e.nodeName && e.nodeName.toLowerCase() === t
                    }
                },
                CLASS: function(e) {
                    var t = m[e + " "];
                    return t || (t = new RegExp("(^|" + M + ")" + e + "(" + M + "|$)")) && m(e, function(e) {
                        return t.test("string" == typeof e.className && e.className || "undefined" != typeof e.getAttribute && e.getAttribute("class") || "")
                    })
                },
                ATTR: function(n, r, i) {
                    return function(e) {
                        var t = se.attr(e, n);
                        return null == t ? "!=" === r : !r || (t += "",
                        "=" === r ? t === i : "!=" === r ? t !== i : "^=" === r ? i && 0 === t.indexOf(i) : "*=" === r ? i && -1 < t.indexOf(i) : "$=" === r ? i && t.slice(-i.length) === i : "~=" === r ? -1 < (" " + t.replace(B, " ") + " ").indexOf(i) : "|=" === r && (t === i || t.slice(0, i.length + 1) === i + "-"))
                    }
                },
                CHILD: function(h, e, t, g, v) {
                    var y = "nth" !== h.slice(0, 3)
                      , m = "last" !== h.slice(-4)
                      , x = "of-type" === e;
                    return 1 === g && 0 === v ? function(e) {
                        return !!e.parentNode
                    }
                    : function(e, t, n) {
                        var r, i, o, a, s, u, l = y !== m ? "nextSibling" : "previousSibling", c = e.parentNode, f = x && e.nodeName.toLowerCase(), p = !n && !x, d = !1;
                        if (c) {
                            if (y) {
                                while (l) {
                                    a = e;
                                    while (a = a[l])
                                        if (x ? a.nodeName.toLowerCase() === f : 1 === a.nodeType)
                                            return !1;
                                    u = l = "only" === h && !u && "nextSibling"
                                }
                                return !0
                            }
                            if (u = [m ? c.firstChild : c.lastChild],
                            m && p) {
                                d = (s = (r = (i = (o = (a = c)[S] || (a[S] = {}))[a.uniqueID] || (o[a.uniqueID] = {}))[h] || [])[0] === k && r[1]) && r[2],
                                a = s && c.childNodes[s];
                                while (a = ++s && a && a[l] || (d = s = 0) || u.pop())
                                    if (1 === a.nodeType && ++d && a === e) {
                                        i[h] = [k, s, d];
                                        break
                                    }
                            } else if (p && (d = s = (r = (i = (o = (a = e)[S] || (a[S] = {}))[a.uniqueID] || (o[a.uniqueID] = {}))[h] || [])[0] === k && r[1]),
                            !1 === d)
                                while (a = ++s && a && a[l] || (d = s = 0) || u.pop())
                                    if ((x ? a.nodeName.toLowerCase() === f : 1 === a.nodeType) && ++d && (p && ((i = (o = a[S] || (a[S] = {}))[a.uniqueID] || (o[a.uniqueID] = {}))[h] = [k, d]),
                                    a === e))
                                        break;
                            return (d -= v) === g || d % g == 0 && 0 <= d / g
                        }
                    }
                },
                PSEUDO: function(e, o) {
                    var t, a = b.pseudos[e] || b.setFilters[e.toLowerCase()] || se.error("unsupported pseudo: " + e);
                    return a[S] ? a(o) : 1 < a.length ? (t = [e, e, "", o],
                    b.setFilters.hasOwnProperty(e.toLowerCase()) ? le(function(e, t) {
                        var n, r = a(e, o), i = r.length;
                        while (i--)
                            e[n = P(e, r[i])] = !(t[n] = r[i])
                    }) : function(e) {
                        return a(e, 0, t)
                    }
                    ) : a
                }
            },
            pseudos: {
                not: le(function(e) {
                    var r = []
                      , i = []
                      , s = f(e.replace($, "$1"));
                    return s[S] ? le(function(e, t, n, r) {
                        var i, o = s(e, null, r, []), a = e.length;
                        while (a--)
                            (i = o[a]) && (e[a] = !(t[a] = i))
                    }) : function(e, t, n) {
                        return r[0] = e,
                        s(r, null, n, i),
                        r[0] = null,
                        !i.pop()
                    }
                }),
                has: le(function(t) {
                    return function(e) {
                        return 0 < se(t, e).length
                    }
                }),
                contains: le(function(t) {
                    return t = t.replace(te, ne),
                    function(e) {
                        return -1 < (e.textContent || o(e)).indexOf(t)
                    }
                }),
                lang: le(function(n) {
                    return V.test(n || "") || se.error("unsupported lang: " + n),
                    n = n.replace(te, ne).toLowerCase(),
                    function(e) {
                        var t;
                        do {
                            if (t = E ? e.lang : e.getAttribute("xml:lang") || e.getAttribute("lang"))
                                return (t = t.toLowerCase()) === n || 0 === t.indexOf(n + "-")
                        } while ((e = e.parentNode) && 1 === e.nodeType);
                        return !1
                    }
                }),
                target: function(e) {
                    var t = n.location && n.location.hash;
                    return t && t.slice(1) === e.id
                },
                root: function(e) {
                    return e === a
                },
                focus: function(e) {
                    return e === C.activeElement && (!C.hasFocus || C.hasFocus()) && !!(e.type || e.href || ~e.tabIndex)
                },
                enabled: ge(!1),
                disabled: ge(!0),
                checked: function(e) {
                    var t = e.nodeName.toLowerCase();
                    return "input" === t && !!e.checked || "option" === t && !!e.selected
                },
                selected: function(e) {
                    return e.parentNode && e.parentNode.selectedIndex,
                    !0 === e.selected
                },
                empty: function(e) {
                    for (e = e.firstChild; e; e = e.nextSibling)
                        if (e.nodeType < 6)
                            return !1;
                    return !0
                },
                parent: function(e) {
                    return !b.pseudos.empty(e)
                },
                header: function(e) {
                    return J.test(e.nodeName)
                },
                input: function(e) {
                    return Q.test(e.nodeName)
                },
                button: function(e) {
                    var t = e.nodeName.toLowerCase();
                    return "input" === t && "button" === e.type || "button" === t
                },
                text: function(e) {
                    var t;
                    return "input" === e.nodeName.toLowerCase() && "text" === e.type && (null == (t = e.getAttribute("type")) || "text" === t.toLowerCase())
                },
                first: ve(function() {
                    return [0]
                }),
                last: ve(function(e, t) {
                    return [t - 1]
                }),
                eq: ve(function(e, t, n) {
                    return [n < 0 ? n + t : n]
                }),
                even: ve(function(e, t) {
                    for (var n = 0; n < t; n += 2)
                        e.push(n);
                    return e
                }),
                odd: ve(function(e, t) {
                    for (var n = 1; n < t; n += 2)
                        e.push(n);
                    return e
                }),
                lt: ve(function(e, t, n) {
                    for (var r = n < 0 ? n + t : t < n ? t : n; 0 <= --r; )
                        e.push(r);
                    return e
                }),
                gt: ve(function(e, t, n) {
                    for (var r = n < 0 ? n + t : n; ++r < t; )
                        e.push(r);
                    return e
                })
            }
        }).pseudos.nth = b.pseudos.eq,
        {
            radio: !0,
            checkbox: !0,
            file: !0,
            password: !0,
            image: !0
        })
            b.pseudos[e] = de(e);
        for (e in {
            submit: !0,
            reset: !0
        })
            b.pseudos[e] = he(e);
        function me() {}
        function xe(e) {
            for (var t = 0, n = e.length, r = ""; t < n; t++)
                r += e[t].value;
            return r
        }
        function be(s, e, t) {
            var u = e.dir
              , l = e.next
              , c = l || u
              , f = t && "parentNode" === c
              , p = r++;
            return e.first ? function(e, t, n) {
                while (e = e[u])
                    if (1 === e.nodeType || f)
                        return s(e, t, n);
                return !1
            }
            : function(e, t, n) {
                var r, i, o, a = [k, p];
                if (n) {
                    while (e = e[u])
                        if ((1 === e.nodeType || f) && s(e, t, n))
                            return !0
                } else
                    while (e = e[u])
                        if (1 === e.nodeType || f)
                            if (i = (o = e[S] || (e[S] = {}))[e.uniqueID] || (o[e.uniqueID] = {}),
                            l && l === e.nodeName.toLowerCase())
                                e = e[u] || e;
                            else {
                                if ((r = i[c]) && r[0] === k && r[1] === p)
                                    return a[2] = r[2];
                                if ((i[c] = a)[2] = s(e, t, n))
                                    return !0
                            }
                return !1
            }
        }
        function we(i) {
            return 1 < i.length ? function(e, t, n) {
                var r = i.length;
                while (r--)
                    if (!i[r](e, t, n))
                        return !1;
                return !0
            }
            : i[0]
        }
        function Te(e, t, n, r, i) {
            for (var o, a = [], s = 0, u = e.length, l = null != t; s < u; s++)
                (o = e[s]) && (n && !n(o, r, i) || (a.push(o),
                l && t.push(s)));
            return a
        }
        function Ce(d, h, g, v, y, e) {
            return v && !v[S] && (v = Ce(v)),
            y && !y[S] && (y = Ce(y, e)),
            le(function(e, t, n, r) {
                var i, o, a, s = [], u = [], l = t.length, c = e || function(e, t, n) {
                    for (var r = 0, i = t.length; r < i; r++)
                        se(e, t[r], n);
                    return n
                }(h || "*", n.nodeType ? [n] : n, []), f = !d || !e && h ? c : Te(c, s, d, n, r), p = g ? y || (e ? d : l || v) ? [] : t : f;
                if (g && g(f, p, n, r),
                v) {
                    i = Te(p, u),
                    v(i, [], n, r),
                    o = i.length;
                    while (o--)
                        (a = i[o]) && (p[u[o]] = !(f[u[o]] = a))
                }
                if (e) {
                    if (y || d) {
                        if (y) {
                            i = [],
                            o = p.length;
                            while (o--)
                                (a = p[o]) && i.push(f[o] = a);
                            y(null, p = [], i, r)
                        }
                        o = p.length;
                        while (o--)
                            (a = p[o]) && -1 < (i = y ? P(e, a) : s[o]) && (e[i] = !(t[i] = a))
                    }
                } else
                    p = Te(p === t ? p.splice(l, p.length) : p),
                    y ? y(null, t, p, r) : H.apply(t, p)
            })
        }
        function Ee(e) {
            for (var i, t, n, r = e.length, o = b.relative[e[0].type], a = o || b.relative[" "], s = o ? 1 : 0, u = be(function(e) {
                return e === i
            }, a, !0), l = be(function(e) {
                return -1 < P(i, e)
            }, a, !0), c = [function(e, t, n) {
                var r = !o && (n || t !== w) || ((i = t).nodeType ? u(e, t, n) : l(e, t, n));
                return i = null,
                r
            }
            ]; s < r; s++)
                if (t = b.relative[e[s].type])
                    c = [be(we(c), t)];
                else {
                    if ((t = b.filter[e[s].type].apply(null, e[s].matches))[S]) {
                        for (n = ++s; n < r; n++)
                            if (b.relative[e[n].type])
                                break;
                        return Ce(1 < s && we(c), 1 < s && xe(e.slice(0, s - 1).concat({
                            value: " " === e[s - 2].type ? "*" : ""
                        })).replace($, "$1"), t, s < n && Ee(e.slice(s, n)), n < r && Ee(e = e.slice(n)), n < r && xe(e))
                    }
                    c.push(t)
                }
            return we(c)
        }
        return me.prototype = b.filters = b.pseudos,
        b.setFilters = new me,
        h = se.tokenize = function(e, t) {
            var n, r, i, o, a, s, u, l = x[e + " "];
            if (l)
                return t ? 0 : l.slice(0);
            a = e,
            s = [],
            u = b.preFilter;
            while (a) {
                for (o in n && !(r = _.exec(a)) || (r && (a = a.slice(r[0].length) || a),
                s.push(i = [])),
                n = !1,
                (r = z.exec(a)) && (n = r.shift(),
                i.push({
                    value: n,
                    type: r[0].replace($, " ")
                }),
                a = a.slice(n.length)),
                b.filter)
                    !(r = G[o].exec(a)) || u[o] && !(r = u[o](r)) || (n = r.shift(),
                    i.push({
                        value: n,
                        type: o,
                        matches: r
                    }),
                    a = a.slice(n.length));
                if (!n)
                    break
            }
            return t ? a.length : a ? se.error(e) : x(e, s).slice(0)
        }
        ,
        f = se.compile = function(e, t) {
            var n, v, y, m, x, r, i = [], o = [], a = A[e + " "];
            if (!a) {
                t || (t = h(e)),
                n = t.length;
                while (n--)
                    (a = Ee(t[n]))[S] ? i.push(a) : o.push(a);
                (a = A(e, (v = o,
                m = 0 < (y = i).length,
                x = 0 < v.length,
                r = function(e, t, n, r, i) {
                    var o, a, s, u = 0, l = "0", c = e && [], f = [], p = w, d = e || x && b.find.TAG("*", i), h = k += null == p ? 1 : Math.random() || .1, g = d.length;
                    for (i && (w = t == C || t || i); l !== g && null != (o = d[l]); l++) {
                        if (x && o) {
                            a = 0,
                            t || o.ownerDocument == C || (T(o),
                            n = !E);
                            while (s = v[a++])
                                if (s(o, t || C, n)) {
                                    r.push(o);
                                    break
                                }
                            i && (k = h)
                        }
                        m && ((o = !s && o) && u--,
                        e && c.push(o))
                    }
                    if (u += l,
                    m && l !== u) {
                        a = 0;
                        while (s = y[a++])
                            s(c, f, t, n);
                        if (e) {
                            if (0 < u)
                                while (l--)
                                    c[l] || f[l] || (f[l] = q.call(r));
                            f = Te(f)
                        }
                        H.apply(r, f),
                        i && !e && 0 < f.length && 1 < u + y.length && se.uniqueSort(r)
                    }
                    return i && (k = h,
                    w = p),
                    c
                }
                ,
                m ? le(r) : r))).selector = e
            }
            return a
        }
        ,
        g = se.select = function(e, t, n, r) {
            var i, o, a, s, u, l = "function" == typeof e && e, c = !r && h(e = l.selector || e);
            if (n = n || [],
            1 === c.length) {
                if (2 < (o = c[0] = c[0].slice(0)).length && "ID" === (a = o[0]).type && 9 === t.nodeType && E && b.relative[o[1].type]) {
                    if (!(t = (b.find.ID(a.matches[0].replace(te, ne), t) || [])[0]))
                        return n;
                    l && (t = t.parentNode),
                    e = e.slice(o.shift().value.length)
                }
                i = G.needsContext.test(e) ? 0 : o.length;
                while (i--) {
                    if (a = o[i],
                    b.relative[s = a.type])
                        break;
                    if ((u = b.find[s]) && (r = u(a.matches[0].replace(te, ne), ee.test(o[0].type) && ye(t.parentNode) || t))) {
                        if (o.splice(i, 1),
                        !(e = r.length && xe(o)))
                            return H.apply(n, r),
                            n;
                        break
                    }
                }
            }
            return (l || f(e, c))(r, t, !E, n, !t || ee.test(e) && ye(t.parentNode) || t),
            n
        }
        ,
        d.sortStable = S.split("").sort(j).join("") === S,
        d.detectDuplicates = !!l,
        T(),
        d.sortDetached = ce(function(e) {
            return 1 & e.compareDocumentPosition(C.createElement("fieldset"))
        }),
        ce(function(e) {
            return e.innerHTML = "<a href='#'></a>",
            "#" === e.firstChild.getAttribute("href")
        }) || fe("type|href|height|width", function(e, t, n) {
            if (!n)
                return e.getAttribute(t, "type" === t.toLowerCase() ? 1 : 2)
        }),
        d.attributes && ce(function(e) {
            return e.innerHTML = "<input/>",
            e.firstChild.setAttribute("value", ""),
            "" === e.firstChild.getAttribute("value")
        }) || fe("value", function(e, t, n) {
            if (!n && "input" === e.nodeName.toLowerCase())
                return e.defaultValue
        }),
        ce(function(e) {
            return null == e.getAttribute("disabled")
        }) || fe(R, function(e, t, n) {
            var r;
            if (!n)
                return !0 === e[t] ? t.toLowerCase() : (r = e.getAttributeNode(t)) && r.specified ? r.value : null
        }),
        se
    }(C);
    S.find = d,
    S.expr = d.selectors,
    S.expr[":"] = S.expr.pseudos,
    S.uniqueSort = S.unique = d.uniqueSort,
    S.text = d.getText,
    S.isXMLDoc = d.isXML,
    S.contains = d.contains,
    S.escapeSelector = d.escape;
    var h = function(e, t, n) {
        var r = []
          , i = void 0 !== n;
        while ((e = e[t]) && 9 !== e.nodeType)
            if (1 === e.nodeType) {
                if (i && S(e).is(n))
                    break;
                r.push(e)
            }
        return r
    }
      , T = function(e, t) {
        for (var n = []; e; e = e.nextSibling)
            1 === e.nodeType && e !== t && n.push(e);
        return n
    }
      , k = S.expr.match.needsContext;
    function A(e, t) {
        return e.nodeName && e.nodeName.toLowerCase() === t.toLowerCase()
    }
    var N = /^<([a-z][^\/\0>:\x20\t\r\n\f]*)[\x20\t\r\n\f]*\/?>(?:<\/\1>|)$/i;
    function j(e, n, r) {
        return m(n) ? S.grep(e, function(e, t) {
            return !!n.call(e, t, e) !== r
        }) : n.nodeType ? S.grep(e, function(e) {
            return e === n !== r
        }) : "string" != typeof n ? S.grep(e, function(e) {
            return -1 < i.call(n, e) !== r
        }) : S.filter(n, e, r)
    }
    S.filter = function(e, t, n) {
        var r = t[0];
        return n && (e = ":not(" + e + ")"),
        1 === t.length && 1 === r.nodeType ? S.find.matchesSelector(r, e) ? [r] : [] : S.find.matches(e, S.grep(t, function(e) {
            return 1 === e.nodeType
        }))
    }
    ,
    S.fn.extend({
        find: function(e) {
            var t, n, r = this.length, i = this;
            if ("string" != typeof e)
                return this.pushStack(S(e).filter(function() {
                    for (t = 0; t < r; t++)
                        if (S.contains(i[t], this))
                            return !0
                }));
            for (n = this.pushStack([]),
            t = 0; t < r; t++)
                S.find(e, i[t], n);
            return 1 < r ? S.uniqueSort(n) : n
        },
        filter: function(e) {
            return this.pushStack(j(this, e || [], !1))
        },
        not: function(e) {
            return this.pushStack(j(this, e || [], !0))
        },
        is: function(e) {
            return !!j(this, "string" == typeof e && k.test(e) ? S(e) : e || [], !1).length
        }
    });
    var D, q = /^(?:\s*(<[\w\W]+>)[^>]*|#([\w-]+))$/;
    (S.fn.init = function(e, t, n) {
        var r, i;
        if (!e)
            return this;
        if (n = n || D,
        "string" == typeof e) {
            if (!(r = "<" === e[0] && ">" === e[e.length - 1] && 3 <= e.length ? [null, e, null] : q.exec(e)) || !r[1] && t)
                return !t || t.jquery ? (t || n).find(e) : this.constructor(t).find(e);
            if (r[1]) {
                if (t = t instanceof S ? t[0] : t,
                S.merge(this, S.parseHTML(r[1], t && t.nodeType ? t.ownerDocument || t : E, !0)),
                N.test(r[1]) && S.isPlainObject(t))
                    for (r in t)
                        m(this[r]) ? this[r](t[r]) : this.attr(r, t[r]);
                return this
            }
            return (i = E.getElementById(r[2])) && (this[0] = i,
            this.length = 1),
            this
        }
        return e.nodeType ? (this[0] = e,
        this.length = 1,
        this) : m(e) ? void 0 !== n.ready ? n.ready(e) : e(S) : S.makeArray(e, this)
    }
    ).prototype = S.fn,
    D = S(E);
    var L = /^(?:parents|prev(?:Until|All))/
      , H = {
        children: !0,
        contents: !0,
        next: !0,
        prev: !0
    };
    function O(e, t) {
        while ((e = e[t]) && 1 !== e.nodeType)
            ;
        return e
    }
    S.fn.extend({
        has: function(e) {
            var t = S(e, this)
              , n = t.length;
            return this.filter(function() {
                for (var e = 0; e < n; e++)
                    if (S.contains(this, t[e]))
                        return !0
            })
        },
        closest: function(e, t) {
            var n, r = 0, i = this.length, o = [], a = "string" != typeof e && S(e);
            if (!k.test(e))
                for (; r < i; r++)
                    for (n = this[r]; n && n !== t; n = n.parentNode)
                        if (n.nodeType < 11 && (a ? -1 < a.index(n) : 1 === n.nodeType && S.find.matchesSelector(n, e))) {
                            o.push(n);
                            break
                        }
            return this.pushStack(1 < o.length ? S.uniqueSort(o) : o)
        },
        index: function(e) {
            return e ? "string" == typeof e ? i.call(S(e), this[0]) : i.call(this, e.jquery ? e[0] : e) : this[0] && this[0].parentNode ? this.first().prevAll().length : -1
        },
        add: function(e, t) {
            return this.pushStack(S.uniqueSort(S.merge(this.get(), S(e, t))))
        },
        addBack: function(e) {
            return this.add(null == e ? this.prevObject : this.prevObject.filter(e))
        }
    }),
    S.each({
        parent: function(e) {
            var t = e.parentNode;
            return t && 11 !== t.nodeType ? t : null
        },
        parents: function(e) {
            return h(e, "parentNode")
        },
        parentsUntil: function(e, t, n) {
            return h(e, "parentNode", n)
        },
        next: function(e) {
            return O(e, "nextSibling")
        },
        prev: function(e) {
            return O(e, "previousSibling")
        },
        nextAll: function(e) {
            return h(e, "nextSibling")
        },
        prevAll: function(e) {
            return h(e, "previousSibling")
        },
        nextUntil: function(e, t, n) {
            return h(e, "nextSibling", n)
        },
        prevUntil: function(e, t, n) {
            return h(e, "previousSibling", n)
        },
        siblings: function(e) {
            return T((e.parentNode || {}).firstChild, e)
        },
        children: function(e) {
            return T(e.firstChild)
        },
        contents: function(e) {
            return null != e.contentDocument && r(e.contentDocument) ? e.contentDocument : (A(e, "template") && (e = e.content || e),
            S.merge([], e.childNodes))
        }
    }, function(r, i) {
        S.fn[r] = function(e, t) {
            var n = S.map(this, i, e);
            return "Until" !== r.slice(-5) && (t = e),
            t && "string" == typeof t && (n = S.filter(t, n)),
            1 < this.length && (H[r] || S.uniqueSort(n),
            L.test(r) && n.reverse()),
            this.pushStack(n)
        }
    });
    var P = /[^\x20\t\r\n\f]+/g;
    function R(e) {
        return e
    }
    function M(e) {
        throw e
    }
    function I(e, t, n, r) {
        var i;
        try {
            e && m(i = e.promise) ? i.call(e).done(t).fail(n) : e && m(i = e.then) ? i.call(e, t, n) : t.apply(void 0, [e].slice(r))
        } catch (e) {
            n.apply(void 0, [e])
        }
    }
    S.Callbacks = function(r) {
        var e, n;
        r = "string" == typeof r ? (e = r,
        n = {},
        S.each(e.match(P) || [], function(e, t) {
            n[t] = !0
        }),
        n) : S.extend({}, r);
        var i, t, o, a, s = [], u = [], l = -1, c = function() {
            for (a = a || r.once,
            o = i = !0; u.length; l = -1) {
                t = u.shift();
                while (++l < s.length)
                    !1 === s[l].apply(t[0], t[1]) && r.stopOnFalse && (l = s.length,
                    t = !1)
            }
            r.memory || (t = !1),
            i = !1,
            a && (s = t ? [] : "")
        }, f = {
            add: function() {
                return s && (t && !i && (l = s.length - 1,
                u.push(t)),
                function n(e) {
                    S.each(e, function(e, t) {
                        m(t) ? r.unique && f.has(t) || s.push(t) : t && t.length && "string" !== w(t) && n(t)
                    })
                }(arguments),
                t && !i && c()),
                this
            },
            remove: function() {
                return S.each(arguments, function(e, t) {
                    var n;
                    while (-1 < (n = S.inArray(t, s, n)))
                        s.splice(n, 1),
                        n <= l && l--
                }),
                this
            },
            has: function(e) {
                return e ? -1 < S.inArray(e, s) : 0 < s.length
            },
            empty: function() {
                return s && (s = []),
                this
            },
            disable: function() {
                return a = u = [],
                s = t = "",
                this
            },
            disabled: function() {
                return !s
            },
            lock: function() {
                return a = u = [],
                t || i || (s = t = ""),
                this
            },
            locked: function() {
                return !!a
            },
            fireWith: function(e, t) {
                return a || (t = [e, (t = t || []).slice ? t.slice() : t],
                u.push(t),
                i || c()),
                this
            },
            fire: function() {
                return f.fireWith(this, arguments),
                this
            },
            fired: function() {
                return !!o
            }
        };
        return f
    }
    ,
    S.extend({
        Deferred: function(e) {
            var o = [["notify", "progress", S.Callbacks("memory"), S.Callbacks("memory"), 2], ["resolve", "done", S.Callbacks("once memory"), S.Callbacks("once memory"), 0, "resolved"], ["reject", "fail", S.Callbacks("once memory"), S.Callbacks("once memory"), 1, "rejected"]]
              , i = "pending"
              , a = {
                state: function() {
                    return i
                },
                always: function() {
                    return s.done(arguments).fail(arguments),
                    this
                },
                "catch": function(e) {
                    return a.then(null, e)
                },
                pipe: function() {
                    var i = arguments;
                    return S.Deferred(function(r) {
                        S.each(o, function(e, t) {
                            var n = m(i[t[4]]) && i[t[4]];
                            s[t[1]](function() {
                                var e = n && n.apply(this, arguments);
                                e && m(e.promise) ? e.promise().progress(r.notify).done(r.resolve).fail(r.reject) : r[t[0] + "With"](this, n ? [e] : arguments)
                            })
                        }),
                        i = null
                    }).promise()
                },
                then: function(t, n, r) {
                    var u = 0;
                    function l(i, o, a, s) {
                        return function() {
                            var n = this
                              , r = arguments
                              , e = function() {
                                var e, t;
                                if (!(i < u)) {
                                    if ((e = a.apply(n, r)) === o.promise())
                                        throw new TypeError("Thenable self-resolution");
                                    t = e && ("object" == typeof e || "function" == typeof e) && e.then,
                                    m(t) ? s ? t.call(e, l(u, o, R, s), l(u, o, M, s)) : (u++,
                                    t.call(e, l(u, o, R, s), l(u, o, M, s), l(u, o, R, o.notifyWith))) : (a !== R && (n = void 0,
                                    r = [e]),
                                    (s || o.resolveWith)(n, r))
                                }
                            }
                              , t = s ? e : function() {
                                try {
                                    e()
                                } catch (e) {
                                    S.Deferred.exceptionHook && S.Deferred.exceptionHook(e, t.stackTrace),
                                    u <= i + 1 && (a !== M && (n = void 0,
                                    r = [e]),
                                    o.rejectWith(n, r))
                                }
                            }
                            ;
                            i ? t() : (S.Deferred.getStackHook && (t.stackTrace = S.Deferred.getStackHook()),
                            C.setTimeout(t))
                        }
                    }
                    return S.Deferred(function(e) {
                        o[0][3].add(l(0, e, m(r) ? r : R, e.notifyWith)),
                        o[1][3].add(l(0, e, m(t) ? t : R)),
                        o[2][3].add(l(0, e, m(n) ? n : M))
                    }).promise()
                },
                promise: function(e) {
                    return null != e ? S.extend(e, a) : a
                }
            }
              , s = {};
            return S.each(o, function(e, t) {
                var n = t[2]
                  , r = t[5];
                a[t[1]] = n.add,
                r && n.add(function() {
                    i = r
                }, o[3 - e][2].disable, o[3 - e][3].disable, o[0][2].lock, o[0][3].lock),
                n.add(t[3].fire),
                s[t[0]] = function() {
                    return s[t[0] + "With"](this === s ? void 0 : this, arguments),
                    this
                }
                ,
                s[t[0] + "With"] = n.fireWith
            }),
            a.promise(s),
            e && e.call(s, s),
            s
        },
        when: function(e) {
            var n = arguments.length
              , t = n
              , r = Array(t)
              , i = s.call(arguments)
              , o = S.Deferred()
              , a = function(t) {
                return function(e) {
                    r[t] = this,
                    i[t] = 1 < arguments.length ? s.call(arguments) : e,
                    --n || o.resolveWith(r, i)
                }
            };
            if (n <= 1 && (I(e, o.done(a(t)).resolve, o.reject, !n),
            "pending" === o.state() || m(i[t] && i[t].then)))
                return o.then();
            while (t--)
                I(i[t], a(t), o.reject);
            return o.promise()
        }
    });
    var W = /^(Eval|Internal|Range|Reference|Syntax|Type|URI)Error$/;
    S.Deferred.exceptionHook = function(e, t) {
        C.console && C.console.warn && e && W.test(e.name) && C.console.warn("jQuery.Deferred exception: " + e.message, e.stack, t)
    }
    ,
    S.readyException = function(e) {
        C.setTimeout(function() {
            throw e
        })
    }
    ;
    var F = S.Deferred();
    function B() {
        E.removeEventListener("DOMContentLoaded", B),
        C.removeEventListener("load", B),
        S.ready()
    }
    S.fn.ready = function(e) {
        return F.then(e)["catch"](function(e) {
            S.readyException(e)
        }),
        this
    }
    ,
    S.extend({
        isReady: !1,
        readyWait: 1,
        ready: function(e) {
            (!0 === e ? --S.readyWait : S.isReady) || (S.isReady = !0) !== e && 0 < --S.readyWait || F.resolveWith(E, [S])
        }
    }),
    S.ready.then = F.then,
    "complete" === E.readyState || "loading" !== E.readyState && !E.documentElement.doScroll ? C.setTimeout(S.ready) : (E.addEventListener("DOMContentLoaded", B),
    C.addEventListener("load", B));
    var $ = function(e, t, n, r, i, o, a) {
        var s = 0
          , u = e.length
          , l = null == n;
        if ("object" === w(n))
            for (s in i = !0,
            n)
                $(e, t, s, n[s], !0, o, a);
        else if (void 0 !== r && (i = !0,
        m(r) || (a = !0),
        l && (a ? (t.call(e, r),
        t = null) : (l = t,
        t = function(e, t, n) {
            return l.call(S(e), n)
        }
        )),
        t))
            for (; s < u; s++)
                t(e[s], n, a ? r : r.call(e[s], s, t(e[s], n)));
        return i ? e : l ? t.call(e) : u ? t(e[0], n) : o
    }
      , _ = /^-ms-/
      , z = /-([a-z])/g;
    function U(e, t) {
        return t.toUpperCase()
    }
    function X(e) {
        return e.replace(_, "ms-").replace(z, U)
    }
    var V = function(e) {
        return 1 === e.nodeType || 9 === e.nodeType || !+e.nodeType
    };
    function G() {
        this.expando = S.expando + G.uid++
    }
    G.uid = 1,
    G.prototype = {
        cache: function(e) {
            var t = e[this.expando];
            return t || (t = {},
            V(e) && (e.nodeType ? e[this.expando] = t : Object.defineProperty(e, this.expando, {
                value: t,
                configurable: !0
            }))),
            t
        },
        set: function(e, t, n) {
            var r, i = this.cache(e);
            if ("string" == typeof t)
                i[X(t)] = n;
            else
                for (r in t)
                    i[X(r)] = t[r];
            return i
        },
        get: function(e, t) {
            return void 0 === t ? this.cache(e) : e[this.expando] && e[this.expando][X(t)]
        },
        access: function(e, t, n) {
            return void 0 === t || t && "string" == typeof t && void 0 === n ? this.get(e, t) : (this.set(e, t, n),
            void 0 !== n ? n : t)
        },
        remove: function(e, t) {
            var n, r = e[this.expando];
            if (void 0 !== r) {
                if (void 0 !== t) {
                    n = (t = Array.isArray(t) ? t.map(X) : (t = X(t))in r ? [t] : t.match(P) || []).length;
                    while (n--)
                        delete r[t[n]]
                }
                (void 0 === t || S.isEmptyObject(r)) && (e.nodeType ? e[this.expando] = void 0 : delete e[this.expando])
            }
        },
        hasData: function(e) {
            var t = e[this.expando];
            return void 0 !== t && !S.isEmptyObject(t)
        }
    };
    var Y = new G
      , Q = new G
      , J = /^(?:\{[\w\W]*\}|\[[\w\W]*\])$/
      , K = /[A-Z]/g;
    function Z(e, t, n) {
        var r, i;
        if (void 0 === n && 1 === e.nodeType)
            if (r = "data-" + t.replace(K, "-$&").toLowerCase(),
            "string" == typeof (n = e.getAttribute(r))) {
                try {
                    n = "true" === (i = n) || "false" !== i && ("null" === i ? null : i === +i + "" ? +i : J.test(i) ? JSON.parse(i) : i)
                } catch (e) {}
                Q.set(e, t, n)
            } else
                n = void 0;
        return n
    }
    S.extend({
        hasData: function(e) {
            return Q.hasData(e) || Y.hasData(e)
        },
        data: function(e, t, n) {
            return Q.access(e, t, n)
        },
        removeData: function(e, t) {
            Q.remove(e, t)
        },
        _data: function(e, t, n) {
            return Y.access(e, t, n)
        },
        _removeData: function(e, t) {
            Y.remove(e, t)
        }
    }),
    S.fn.extend({
        data: function(n, e) {
            var t, r, i, o = this[0], a = o && o.attributes;
            if (void 0 === n) {
                if (this.length && (i = Q.get(o),
                1 === o.nodeType && !Y.get(o, "hasDataAttrs"))) {
                    t = a.length;
                    while (t--)
                        a[t] && 0 === (r = a[t].name).indexOf("data-") && (r = X(r.slice(5)),
                        Z(o, r, i[r]));
                    Y.set(o, "hasDataAttrs", !0)
                }
                return i
            }
            return "object" == typeof n ? this.each(function() {
                Q.set(this, n)
            }) : $(this, function(e) {
                var t;
                if (o && void 0 === e)
                    return void 0 !== (t = Q.get(o, n)) ? t : void 0 !== (t = Z(o, n)) ? t : void 0;
                this.each(function() {
                    Q.set(this, n, e)
                })
            }, null, e, 1 < arguments.length, null, !0)
        },
        removeData: function(e) {
            return this.each(function() {
                Q.remove(this, e)
            })
        }
    }),
    S.extend({
        queue: function(e, t, n) {
            var r;
            if (e)
                return t = (t || "fx") + "queue",
                r = Y.get(e, t),
                n && (!r || Array.isArray(n) ? r = Y.access(e, t, S.makeArray(n)) : r.push(n)),
                r || []
        },
        dequeue: function(e, t) {
            t = t || "fx";
            var n = S.queue(e, t)
              , r = n.length
              , i = n.shift()
              , o = S._queueHooks(e, t);
            "inprogress" === i && (i = n.shift(),
            r--),
            i && ("fx" === t && n.unshift("inprogress"),
            delete o.stop,
            i.call(e, function() {
                S.dequeue(e, t)
            }, o)),
            !r && o && o.empty.fire()
        },
        _queueHooks: function(e, t) {
            var n = t + "queueHooks";
            return Y.get(e, n) || Y.access(e, n, {
                empty: S.Callbacks("once memory").add(function() {
                    Y.remove(e, [t + "queue", n])
                })
            })
        }
    }),
    S.fn.extend({
        queue: function(t, n) {
            var e = 2;
            return "string" != typeof t && (n = t,
            t = "fx",
            e--),
            arguments.length < e ? S.queue(this[0], t) : void 0 === n ? this : this.each(function() {
                var e = S.queue(this, t, n);
                S._queueHooks(this, t),
                "fx" === t && "inprogress" !== e[0] && S.dequeue(this, t)
            })
        },
        dequeue: function(e) {
            return this.each(function() {
                S.dequeue(this, e)
            })
        },
        clearQueue: function(e) {
            return this.queue(e || "fx", [])
        },
        promise: function(e, t) {
            var n, r = 1, i = S.Deferred(), o = this, a = this.length, s = function() {
                --r || i.resolveWith(o, [o])
            };
            "string" != typeof e && (t = e,
            e = void 0),
            e = e || "fx";
            while (a--)
                (n = Y.get(o[a], e + "queueHooks")) && n.empty && (r++,
                n.empty.add(s));
            return s(),
            i.promise(t)
        }
    });
    var ee = /[+-]?(?:\d*\.|)\d+(?:[eE][+-]?\d+|)/.source
      , te = new RegExp("^(?:([+-])=|)(" + ee + ")([a-z%]*)$","i")
      , ne = ["Top", "Right", "Bottom", "Left"]
      , re = E.documentElement
      , ie = function(e) {
        return S.contains(e.ownerDocument, e)
    }
      , oe = {
        composed: !0
    };
    re.getRootNode && (ie = function(e) {
        return S.contains(e.ownerDocument, e) || e.getRootNode(oe) === e.ownerDocument
    }
    );
    var ae = function(e, t) {
        return "none" === (e = t || e).style.display || "" === e.style.display && ie(e) && "none" === S.css(e, "display")
    };
    function se(e, t, n, r) {
        var i, o, a = 20, s = r ? function() {
            return r.cur()
        }
        : function() {
            return S.css(e, t, "")
        }
        , u = s(), l = n && n[3] || (S.cssNumber[t] ? "" : "px"), c = e.nodeType && (S.cssNumber[t] || "px" !== l && +u) && te.exec(S.css(e, t));
        if (c && c[3] !== l) {
            u /= 2,
            l = l || c[3],
            c = +u || 1;
            while (a--)
                S.style(e, t, c + l),
                (1 - o) * (1 - (o = s() / u || .5)) <= 0 && (a = 0),
                c /= o;
            c *= 2,
            S.style(e, t, c + l),
            n = n || []
        }
        return n && (c = +c || +u || 0,
        i = n[1] ? c + (n[1] + 1) * n[2] : +n[2],
        r && (r.unit = l,
        r.start = c,
        r.end = i)),
        i
    }
    var ue = {};
    function le(e, t) {
        for (var n, r, i, o, a, s, u, l = [], c = 0, f = e.length; c < f; c++)
            (r = e[c]).style && (n = r.style.display,
            t ? ("none" === n && (l[c] = Y.get(r, "display") || null,
            l[c] || (r.style.display = "")),
            "" === r.style.display && ae(r) && (l[c] = (u = a = o = void 0,
            a = (i = r).ownerDocument,
            s = i.nodeName,
            (u = ue[s]) || (o = a.body.appendChild(a.createElement(s)),
            u = S.css(o, "display"),
            o.parentNode.removeChild(o),
            "none" === u && (u = "block"),
            ue[s] = u)))) : "none" !== n && (l[c] = "none",
            Y.set(r, "display", n)));
        for (c = 0; c < f; c++)
            null != l[c] && (e[c].style.display = l[c]);
        return e
    }
    S.fn.extend({
        show: function() {
            return le(this, !0)
        },
        hide: function() {
            return le(this)
        },
        toggle: function(e) {
            return "boolean" == typeof e ? e ? this.show() : this.hide() : this.each(function() {
                ae(this) ? S(this).show() : S(this).hide()
            })
        }
    });
    var ce, fe, pe = /^(?:checkbox|radio)$/i, de = /<([a-z][^\/\0>\x20\t\r\n\f]*)/i, he = /^$|^module$|\/(?:java|ecma)script/i;
    ce = E.createDocumentFragment().appendChild(E.createElement("div")),
    (fe = E.createElement("input")).setAttribute("type", "radio"),
    fe.setAttribute("checked", "checked"),
    fe.setAttribute("name", "t"),
    ce.appendChild(fe),
    y.checkClone = ce.cloneNode(!0).cloneNode(!0).lastChild.checked,
    ce.innerHTML = "<textarea>x</textarea>",
    y.noCloneChecked = !!ce.cloneNode(!0).lastChild.defaultValue,
    ce.innerHTML = "<option></option>",
    y.option = !!ce.lastChild;
    var ge = {
        thead: [1, "<table>", "</table>"],
        col: [2, "<table><colgroup>", "</colgroup></table>"],
        tr: [2, "<table><tbody>", "</tbody></table>"],
        td: [3, "<table><tbody><tr>", "</tr></tbody></table>"],
        _default: [0, "", ""]
    };
    function ve(e, t) {
        var n;
        return n = "undefined" != typeof e.getElementsByTagName ? e.getElementsByTagName(t || "*") : "undefined" != typeof e.querySelectorAll ? e.querySelectorAll(t || "*") : [],
        void 0 === t || t && A(e, t) ? S.merge([e], n) : n
    }
    function ye(e, t) {
        for (var n = 0, r = e.length; n < r; n++)
            Y.set(e[n], "globalEval", !t || Y.get(t[n], "globalEval"))
    }
    ge.tbody = ge.tfoot = ge.colgroup = ge.caption = ge.thead,
    ge.th = ge.td,
    y.option || (ge.optgroup = ge.option = [1, "<select multiple='multiple'>", "</select>"]);
    var me = /<|&#?\w+;/;
    function xe(e, t, n, r, i) {
        for (var o, a, s, u, l, c, f = t.createDocumentFragment(), p = [], d = 0, h = e.length; d < h; d++)
            if ((o = e[d]) || 0 === o)
                if ("object" === w(o))
                    S.merge(p, o.nodeType ? [o] : o);
                else if (me.test(o)) {
                    a = a || f.appendChild(t.createElement("div")),
                    s = (de.exec(o) || ["", ""])[1].toLowerCase(),
                    u = ge[s] || ge._default,
                    a.innerHTML = u[1] + S.htmlPrefilter(o) + u[2],
                    c = u[0];
                    while (c--)
                        a = a.lastChild;
                    S.merge(p, a.childNodes),
                    (a = f.firstChild).textContent = ""
                } else
                    p.push(t.createTextNode(o));
        f.textContent = "",
        d = 0;
        while (o = p[d++])
            if (r && -1 < S.inArray(o, r))
                i && i.push(o);
            else if (l = ie(o),
            a = ve(f.appendChild(o), "script"),
            l && ye(a),
            n) {
                c = 0;
                while (o = a[c++])
                    he.test(o.type || "") && n.push(o)
            }
        return f
    }
    var be = /^([^.]*)(?:\.(.+)|)/;
    function we() {
        return !0
    }
    function Te() {
        return !1
    }
    function Ce(e, t) {
        return e === function() {
            try {
                return E.activeElement
            } catch (e) {}
        }() == ("focus" === t)
    }
    function Ee(e, t, n, r, i, o) {
        var a, s;
        if ("object" == typeof t) {
            for (s in "string" != typeof n && (r = r || n,
            n = void 0),
            t)
                Ee(e, s, n, r, t[s], o);
            return e
        }
        if (null == r && null == i ? (i = n,
        r = n = void 0) : null == i && ("string" == typeof n ? (i = r,
        r = void 0) : (i = r,
        r = n,
        n = void 0)),
        !1 === i)
            i = Te;
        else if (!i)
            return e;
        return 1 === o && (a = i,
        (i = function(e) {
            return S().off(e),
            a.apply(this, arguments)
        }
        ).guid = a.guid || (a.guid = S.guid++)),
        e.each(function() {
            S.event.add(this, t, i, r, n)
        })
    }
    function Se(e, i, o) {
        o ? (Y.set(e, i, !1),
        S.event.add(e, i, {
            namespace: !1,
            handler: function(e) {
                var t, n, r = Y.get(this, i);
                if (1 & e.isTrigger && this[i]) {
                    if (r.length)
                        (S.event.special[i] || {}).delegateType && e.stopPropagation();
                    else if (r = s.call(arguments),
                    Y.set(this, i, r),
                    t = o(this, i),
                    this[i](),
                    r !== (n = Y.get(this, i)) || t ? Y.set(this, i, !1) : n = {},
                    r !== n)
                        return e.stopImmediatePropagation(),
                        e.preventDefault(),
                        n && n.value
                } else
                    r.length && (Y.set(this, i, {
                        value: S.event.trigger(S.extend(r[0], S.Event.prototype), r.slice(1), this)
                    }),
                    e.stopImmediatePropagation())
            }
        })) : void 0 === Y.get(e, i) && S.event.add(e, i, we)
    }
    S.event = {
        global: {},
        add: function(t, e, n, r, i) {
            var o, a, s, u, l, c, f, p, d, h, g, v = Y.get(t);
            if (V(t)) {
                n.handler && (n = (o = n).handler,
                i = o.selector),
                i && S.find.matchesSelector(re, i),
                n.guid || (n.guid = S.guid++),
                (u = v.events) || (u = v.events = Object.create(null)),
                (a = v.handle) || (a = v.handle = function(e) {
                    return "undefined" != typeof S && S.event.triggered !== e.type ? S.event.dispatch.apply(t, arguments) : void 0
                }
                ),
                l = (e = (e || "").match(P) || [""]).length;
                while (l--)
                    d = g = (s = be.exec(e[l]) || [])[1],
                    h = (s[2] || "").split(".").sort(),
                    d && (f = S.event.special[d] || {},
                    d = (i ? f.delegateType : f.bindType) || d,
                    f = S.event.special[d] || {},
                    c = S.extend({
                        type: d,
                        origType: g,
                        data: r,
                        handler: n,
                        guid: n.guid,
                        selector: i,
                        needsContext: i && S.expr.match.needsContext.test(i),
                        namespace: h.join(".")
                    }, o),
                    (p = u[d]) || ((p = u[d] = []).delegateCount = 0,
                    f.setup && !1 !== f.setup.call(t, r, h, a) || t.addEventListener && t.addEventListener(d, a)),
                    f.add && (f.add.call(t, c),
                    c.handler.guid || (c.handler.guid = n.guid)),
                    i ? p.splice(p.delegateCount++, 0, c) : p.push(c),
                    S.event.global[d] = !0)
            }
        },
        remove: function(e, t, n, r, i) {
            var o, a, s, u, l, c, f, p, d, h, g, v = Y.hasData(e) && Y.get(e);
            if (v && (u = v.events)) {
                l = (t = (t || "").match(P) || [""]).length;
                while (l--)
                    if (d = g = (s = be.exec(t[l]) || [])[1],
                    h = (s[2] || "").split(".").sort(),
                    d) {
                        f = S.event.special[d] || {},
                        p = u[d = (r ? f.delegateType : f.bindType) || d] || [],
                        s = s[2] && new RegExp("(^|\\.)" + h.join("\\.(?:.*\\.|)") + "(\\.|$)"),
                        a = o = p.length;
                        while (o--)
                            c = p[o],
                            !i && g !== c.origType || n && n.guid !== c.guid || s && !s.test(c.namespace) || r && r !== c.selector && ("**" !== r || !c.selector) || (p.splice(o, 1),
                            c.selector && p.delegateCount--,
                            f.remove && f.remove.call(e, c));
                        a && !p.length && (f.teardown && !1 !== f.teardown.call(e, h, v.handle) || S.removeEvent(e, d, v.handle),
                        delete u[d])
                    } else
                        for (d in u)
                            S.event.remove(e, d + t[l], n, r, !0);
                S.isEmptyObject(u) && Y.remove(e, "handle events")
            }
        },
        dispatch: function(e) {
            var t, n, r, i, o, a, s = new Array(arguments.length), u = S.event.fix(e), l = (Y.get(this, "events") || Object.create(null))[u.type] || [], c = S.event.special[u.type] || {};
            for (s[0] = u,
            t = 1; t < arguments.length; t++)
                s[t] = arguments[t];
            if (u.delegateTarget = this,
            !c.preDispatch || !1 !== c.preDispatch.call(this, u)) {
                a = S.event.handlers.call(this, u, l),
                t = 0;
                while ((i = a[t++]) && !u.isPropagationStopped()) {
                    u.currentTarget = i.elem,
                    n = 0;
                    while ((o = i.handlers[n++]) && !u.isImmediatePropagationStopped())
                        u.rnamespace && !1 !== o.namespace && !u.rnamespace.test(o.namespace) || (u.handleObj = o,
                        u.data = o.data,
                        void 0 !== (r = ((S.event.special[o.origType] || {}).handle || o.handler).apply(i.elem, s)) && !1 === (u.result = r) && (u.preventDefault(),
                        u.stopPropagation()))
                }
                return c.postDispatch && c.postDispatch.call(this, u),
                u.result
            }
        },
        handlers: function(e, t) {
            var n, r, i, o, a, s = [], u = t.delegateCount, l = e.target;
            if (u && l.nodeType && !("click" === e.type && 1 <= e.button))
                for (; l !== this; l = l.parentNode || this)
                    if (1 === l.nodeType && ("click" !== e.type || !0 !== l.disabled)) {
                        for (o = [],
                        a = {},
                        n = 0; n < u; n++)
                            void 0 === a[i = (r = t[n]).selector + " "] && (a[i] = r.needsContext ? -1 < S(i, this).index(l) : S.find(i, this, null, [l]).length),
                            a[i] && o.push(r);
                        o.length && s.push({
                            elem: l,
                            handlers: o
                        })
                    }
            return l = this,
            u < t.length && s.push({
                elem: l,
                handlers: t.slice(u)
            }),
            s
        },
        addProp: function(t, e) {
            Object.defineProperty(S.Event.prototype, t, {
                enumerable: !0,
                configurable: !0,
                get: m(e) ? function() {
                    if (this.originalEvent)
                        return e(this.originalEvent)
                }
                : function() {
                    if (this.originalEvent)
                        return this.originalEvent[t]
                }
                ,
                set: function(e) {
                    Object.defineProperty(this, t, {
                        enumerable: !0,
                        configurable: !0,
                        writable: !0,
                        value: e
                    })
                }
            })
        },
        fix: function(e) {
            return e[S.expando] ? e : new S.Event(e)
        },
        special: {
            load: {
                noBubble: !0
            },
            click: {
                setup: function(e) {
                    var t = this || e;
                    return pe.test(t.type) && t.click && A(t, "input") && Se(t, "click", we),
                    !1
                },
                trigger: function(e) {
                    var t = this || e;
                    return pe.test(t.type) && t.click && A(t, "input") && Se(t, "click"),
                    !0
                },
                _default: function(e) {
                    var t = e.target;
                    return pe.test(t.type) && t.click && A(t, "input") && Y.get(t, "click") || A(t, "a")
                }
            },
            beforeunload: {
                postDispatch: function(e) {
                    void 0 !== e.result && e.originalEvent && (e.originalEvent.returnValue = e.result)
                }
            }
        }
    },
    S.removeEvent = function(e, t, n) {
        e.removeEventListener && e.removeEventListener(t, n)
    }
    ,
    S.Event = function(e, t) {
        if (!(this instanceof S.Event))
            return new S.Event(e,t);
        e && e.type ? (this.originalEvent = e,
        this.type = e.type,
        this.isDefaultPrevented = e.defaultPrevented || void 0 === e.defaultPrevented && !1 === e.returnValue ? we : Te,
        this.target = e.target && 3 === e.target.nodeType ? e.target.parentNode : e.target,
        this.currentTarget = e.currentTarget,
        this.relatedTarget = e.relatedTarget) : this.type = e,
        t && S.extend(this, t),
        this.timeStamp = e && e.timeStamp || Date.now(),
        this[S.expando] = !0
    }
    ,
    S.Event.prototype = {
        constructor: S.Event,
        isDefaultPrevented: Te,
        isPropagationStopped: Te,
        isImmediatePropagationStopped: Te,
        isSimulated: !1,
        preventDefault: function() {
            var e = this.originalEvent;
            this.isDefaultPrevented = we,
            e && !this.isSimulated && e.preventDefault()
        },
        stopPropagation: function() {
            var e = this.originalEvent;
            this.isPropagationStopped = we,
            e && !this.isSimulated && e.stopPropagation()
        },
        stopImmediatePropagation: function() {
            var e = this.originalEvent;
            this.isImmediatePropagationStopped = we,
            e && !this.isSimulated && e.stopImmediatePropagation(),
            this.stopPropagation()
        }
    },
    S.each({
        altKey: !0,
        bubbles: !0,
        cancelable: !0,
        changedTouches: !0,
        ctrlKey: !0,
        detail: !0,
        eventPhase: !0,
        metaKey: !0,
        pageX: !0,
        pageY: !0,
        shiftKey: !0,
        view: !0,
        "char": !0,
        code: !0,
        charCode: !0,
        key: !0,
        keyCode: !0,
        button: !0,
        buttons: !0,
        clientX: !0,
        clientY: !0,
        offsetX: !0,
        offsetY: !0,
        pointerId: !0,
        pointerType: !0,
        screenX: !0,
        screenY: !0,
        targetTouches: !0,
        toElement: !0,
        touches: !0,
        which: !0
    }, S.event.addProp),
    S.each({
        focus: "focusin",
        blur: "focusout"
    }, function(e, t) {
        S.event.special[e] = {
            setup: function() {
                return Se(this, e, Ce),
                !1
            },
            trigger: function() {
                return Se(this, e),
                !0
            },
            _default: function() {
                return !0
            },
            delegateType: t
        }
    }),
    S.each({
        mouseenter: "mouseover",
        mouseleave: "mouseout",
        pointerenter: "pointerover",
        pointerleave: "pointerout"
    }, function(e, i) {
        S.event.special[e] = {
            delegateType: i,
            bindType: i,
            handle: function(e) {
                var t, n = e.relatedTarget, r = e.handleObj;
                return n && (n === this || S.contains(this, n)) || (e.type = r.origType,
                t = r.handler.apply(this, arguments),
                e.type = i),
                t
            }
        }
    }),
    S.fn.extend({
        on: function(e, t, n, r) {
            return Ee(this, e, t, n, r)
        },
        one: function(e, t, n, r) {
            return Ee(this, e, t, n, r, 1)
        },
        off: function(e, t, n) {
            var r, i;
            if (e && e.preventDefault && e.handleObj)
                return r = e.handleObj,
                S(e.delegateTarget).off(r.namespace ? r.origType + "." + r.namespace : r.origType, r.selector, r.handler),
                this;
            if ("object" == typeof e) {
                for (i in e)
                    this.off(i, t, e[i]);
                return this
            }
            return !1 !== t && "function" != typeof t || (n = t,
            t = void 0),
            !1 === n && (n = Te),
            this.each(function() {
                S.event.remove(this, e, n, t)
            })
        }
    });
    var ke = /<script|<style|<link/i
      , Ae = /checked\s*(?:[^=]|=\s*.checked.)/i
      , Ne = /^\s*<!(?:\[CDATA\[|--)|(?:\]\]|--)>\s*$/g;
    function je(e, t) {
        return A(e, "table") && A(11 !== t.nodeType ? t : t.firstChild, "tr") && S(e).children("tbody")[0] || e
    }
    function De(e) {
        return e.type = (null !== e.getAttribute("type")) + "/" + e.type,
        e
    }
    function qe(e) {
        return "true/" === (e.type || "").slice(0, 5) ? e.type = e.type.slice(5) : e.removeAttribute("type"),
        e
    }
    function Le(e, t) {
        var n, r, i, o, a, s;
        if (1 === t.nodeType) {
            if (Y.hasData(e) && (s = Y.get(e).events))
                for (i in Y.remove(t, "handle events"),
                s)
                    for (n = 0,
                    r = s[i].length; n < r; n++)
                        S.event.add(t, i, s[i][n]);
            Q.hasData(e) && (o = Q.access(e),
            a = S.extend({}, o),
            Q.set(t, a))
        }
    }
    function He(n, r, i, o) {
        r = g(r);
        var e, t, a, s, u, l, c = 0, f = n.length, p = f - 1, d = r[0], h = m(d);
        if (h || 1 < f && "string" == typeof d && !y.checkClone && Ae.test(d))
            return n.each(function(e) {
                var t = n.eq(e);
                h && (r[0] = d.call(this, e, t.html())),
                He(t, r, i, o)
            });
        if (f && (t = (e = xe(r, n[0].ownerDocument, !1, n, o)).firstChild,
        1 === e.childNodes.length && (e = t),
        t || o)) {
            for (s = (a = S.map(ve(e, "script"), De)).length; c < f; c++)
                u = e,
                c !== p && (u = S.clone(u, !0, !0),
                s && S.merge(a, ve(u, "script"))),
                i.call(n[c], u, c);
            if (s)
                for (l = a[a.length - 1].ownerDocument,
                S.map(a, qe),
                c = 0; c < s; c++)
                    u = a[c],
                    he.test(u.type || "") && !Y.access(u, "globalEval") && S.contains(l, u) && (u.src && "module" !== (u.type || "").toLowerCase() ? S._evalUrl && !u.noModule && S._evalUrl(u.src, {
                        nonce: u.nonce || u.getAttribute("nonce")
                    }, l) : b(u.textContent.replace(Ne, ""), u, l))
        }
        return n
    }
    function Oe(e, t, n) {
        for (var r, i = t ? S.filter(t, e) : e, o = 0; null != (r = i[o]); o++)
            n || 1 !== r.nodeType || S.cleanData(ve(r)),
            r.parentNode && (n && ie(r) && ye(ve(r, "script")),
            r.parentNode.removeChild(r));
        return e
    }
    S.extend({
        htmlPrefilter: function(e) {
            return e
        },
        clone: function(e, t, n) {
            var r, i, o, a, s, u, l, c = e.cloneNode(!0), f = ie(e);
            if (!(y.noCloneChecked || 1 !== e.nodeType && 11 !== e.nodeType || S.isXMLDoc(e)))
                for (a = ve(c),
                r = 0,
                i = (o = ve(e)).length; r < i; r++)
                    s = o[r],
                    u = a[r],
                    void 0,
                    "input" === (l = u.nodeName.toLowerCase()) && pe.test(s.type) ? u.checked = s.checked : "input" !== l && "textarea" !== l || (u.defaultValue = s.defaultValue);
            if (t)
                if (n)
                    for (o = o || ve(e),
                    a = a || ve(c),
                    r = 0,
                    i = o.length; r < i; r++)
                        Le(o[r], a[r]);
                else
                    Le(e, c);
            return 0 < (a = ve(c, "script")).length && ye(a, !f && ve(e, "script")),
            c
        },
        cleanData: function(e) {
            for (var t, n, r, i = S.event.special, o = 0; void 0 !== (n = e[o]); o++)
                if (V(n)) {
                    if (t = n[Y.expando]) {
                        if (t.events)
                            for (r in t.events)
                                i[r] ? S.event.remove(n, r) : S.removeEvent(n, r, t.handle);
                        n[Y.expando] = void 0
                    }
                    n[Q.expando] && (n[Q.expando] = void 0)
                }
        }
    }),
    S.fn.extend({
        detach: function(e) {
            return Oe(this, e, !0)
        },
        remove: function(e) {
            return Oe(this, e)
        },
        text: function(e) {
            return $(this, function(e) {
                return void 0 === e ? S.text(this) : this.empty().each(function() {
                    1 !== this.nodeType && 11 !== this.nodeType && 9 !== this.nodeType || (this.textContent = e)
                })
            }, null, e, arguments.length)
        },
        append: function() {
            return He(this, arguments, function(e) {
                1 !== this.nodeType && 11 !== this.nodeType && 9 !== this.nodeType || je(this, e).appendChild(e)
            })
        },
        prepend: function() {
            return He(this, arguments, function(e) {
                if (1 === this.nodeType || 11 === this.nodeType || 9 === this.nodeType) {
                    var t = je(this, e);
                    t.insertBefore(e, t.firstChild)
                }
            })
        },
        before: function() {
            return He(this, arguments, function(e) {
                this.parentNode && this.parentNode.insertBefore(e, this)
            })
        },
        after: function() {
            return He(this, arguments, function(e) {
                this.parentNode && this.parentNode.insertBefore(e, this.nextSibling)
            })
        },
        empty: function() {
            for (var e, t = 0; null != (e = this[t]); t++)
                1 === e.nodeType && (S.cleanData(ve(e, !1)),
                e.textContent = "");
            return this
        },
        clone: function(e, t) {
            return e = null != e && e,
            t = null == t ? e : t,
            this.map(function() {
                return S.clone(this, e, t)
            })
        },
        html: function(e) {
            return $(this, function(e) {
                var t = this[0] || {}
                  , n = 0
                  , r = this.length;
                if (void 0 === e && 1 === t.nodeType)
                    return t.innerHTML;
                if ("string" == typeof e && !ke.test(e) && !ge[(de.exec(e) || ["", ""])[1].toLowerCase()]) {
                    e = S.htmlPrefilter(e);
                    try {
                        for (; n < r; n++)
                            1 === (t = this[n] || {}).nodeType && (S.cleanData(ve(t, !1)),
                            t.innerHTML = e);
                        t = 0
                    } catch (e) {}
                }
                t && this.empty().append(e)
            }, null, e, arguments.length)
        },
        replaceWith: function() {
            var n = [];
            return He(this, arguments, function(e) {
                var t = this.parentNode;
                S.inArray(this, n) < 0 && (S.cleanData(ve(this)),
                t && t.replaceChild(e, this))
            }, n)
        }
    }),
    S.each({
        appendTo: "append",
        prependTo: "prepend",
        insertBefore: "before",
        insertAfter: "after",
        replaceAll: "replaceWith"
    }, function(e, a) {
        S.fn[e] = function(e) {
            for (var t, n = [], r = S(e), i = r.length - 1, o = 0; o <= i; o++)
                t = o === i ? this : this.clone(!0),
                S(r[o])[a](t),
                u.apply(n, t.get());
            return this.pushStack(n)
        }
    });
    var Pe = new RegExp("^(" + ee + ")(?!px)[a-z%]+$","i")
      , Re = function(e) {
        var t = e.ownerDocument.defaultView;
        return t && t.opener || (t = C),
        t.getComputedStyle(e)
    }
      , Me = function(e, t, n) {
        var r, i, o = {};
        for (i in t)
            o[i] = e.style[i],
            e.style[i] = t[i];
        for (i in r = n.call(e),
        t)
            e.style[i] = o[i];
        return r
    }
      , Ie = new RegExp(ne.join("|"),"i");
    function We(e, t, n) {
        var r, i, o, a, s = e.style;
        return (n = n || Re(e)) && ("" !== (a = n.getPropertyValue(t) || n[t]) || ie(e) || (a = S.style(e, t)),
        !y.pixelBoxStyles() && Pe.test(a) && Ie.test(t) && (r = s.width,
        i = s.minWidth,
        o = s.maxWidth,
        s.minWidth = s.maxWidth = s.width = a,
        a = n.width,
        s.width = r,
        s.minWidth = i,
        s.maxWidth = o)),
        void 0 !== a ? a + "" : a
    }
    function Fe(e, t) {
        return {
            get: function() {
                if (!e())
                    return (this.get = t).apply(this, arguments);
                delete this.get
            }
        }
    }
    !function() {
        function e() {
            if (l) {
                u.style.cssText = "position:absolute;left:-11111px;width:60px;margin-top:1px;padding:0;border:0",
                l.style.cssText = "position:relative;display:block;box-sizing:border-box;overflow:scroll;margin:auto;border:1px;padding:1px;width:60%;top:1%",
                re.appendChild(u).appendChild(l);
                var e = C.getComputedStyle(l);
                n = "1%" !== e.top,
                s = 12 === t(e.marginLeft),
                l.style.right = "60%",
                o = 36 === t(e.right),
                r = 36 === t(e.width),
                l.style.position = "absolute",
                i = 12 === t(l.offsetWidth / 3),
                re.removeChild(u),
                l = null
            }
        }
        function t(e) {
            return Math.round(parseFloat(e))
        }
        var n, r, i, o, a, s, u = E.createElement("div"), l = E.createElement("div");
        l.style && (l.style.backgroundClip = "content-box",
        l.cloneNode(!0).style.backgroundClip = "",
        y.clearCloneStyle = "content-box" === l.style.backgroundClip,
        S.extend(y, {
            boxSizingReliable: function() {
                return e(),
                r
            },
            pixelBoxStyles: function() {
                return e(),
                o
            },
            pixelPosition: function() {
                return e(),
                n
            },
            reliableMarginLeft: function() {
                return e(),
                s
            },
            scrollboxSize: function() {
                return e(),
                i
            },
            reliableTrDimensions: function() {
                var e, t, n, r;
                return null == a && (e = E.createElement("table"),
                t = E.createElement("tr"),
                n = E.createElement("div"),
                e.style.cssText = "position:absolute;left:-11111px;border-collapse:separate",
                t.style.cssText = "border:1px solid",
                t.style.height = "1px",
                n.style.height = "9px",
                n.style.display = "block",
                re.appendChild(e).appendChild(t).appendChild(n),
                r = C.getComputedStyle(t),
                a = parseInt(r.height, 10) + parseInt(r.borderTopWidth, 10) + parseInt(r.borderBottomWidth, 10) === t.offsetHeight,
                re.removeChild(e)),
                a
            }
        }))
    }();
    var Be = ["Webkit", "Moz", "ms"]
      , $e = E.createElement("div").style
      , _e = {};
    function ze(e) {
        var t = S.cssProps[e] || _e[e];
        return t || (e in $e ? e : _e[e] = function(e) {
            var t = e[0].toUpperCase() + e.slice(1)
              , n = Be.length;
            while (n--)
                if ((e = Be[n] + t)in $e)
                    return e
        }(e) || e)
    }
    var Ue = /^(none|table(?!-c[ea]).+)/
      , Xe = /^--/
      , Ve = {
        position: "absolute",
        visibility: "hidden",
        display: "block"
    }
      , Ge = {
        letterSpacing: "0",
        fontWeight: "400"
    };
    function Ye(e, t, n) {
        var r = te.exec(t);
        return r ? Math.max(0, r[2] - (n || 0)) + (r[3] || "px") : t
    }
    function Qe(e, t, n, r, i, o) {
        var a = "width" === t ? 1 : 0
          , s = 0
          , u = 0;
        if (n === (r ? "border" : "content"))
            return 0;
        for (; a < 4; a += 2)
            "margin" === n && (u += S.css(e, n + ne[a], !0, i)),
            r ? ("content" === n && (u -= S.css(e, "padding" + ne[a], !0, i)),
            "margin" !== n && (u -= S.css(e, "border" + ne[a] + "Width", !0, i))) : (u += S.css(e, "padding" + ne[a], !0, i),
            "padding" !== n ? u += S.css(e, "border" + ne[a] + "Width", !0, i) : s += S.css(e, "border" + ne[a] + "Width", !0, i));
        return !r && 0 <= o && (u += Math.max(0, Math.ceil(e["offset" + t[0].toUpperCase() + t.slice(1)] - o - u - s - .5)) || 0),
        u
    }
    function Je(e, t, n) {
        var r = Re(e)
          , i = (!y.boxSizingReliable() || n) && "border-box" === S.css(e, "boxSizing", !1, r)
          , o = i
          , a = We(e, t, r)
          , s = "offset" + t[0].toUpperCase() + t.slice(1);
        if (Pe.test(a)) {
            if (!n)
                return a;
            a = "auto"
        }
        return (!y.boxSizingReliable() && i || !y.reliableTrDimensions() && A(e, "tr") || "auto" === a || !parseFloat(a) && "inline" === S.css(e, "display", !1, r)) && e.getClientRects().length && (i = "border-box" === S.css(e, "boxSizing", !1, r),
        (o = s in e) && (a = e[s])),
        (a = parseFloat(a) || 0) + Qe(e, t, n || (i ? "border" : "content"), o, r, a) + "px"
    }
    function Ke(e, t, n, r, i) {
        return new Ke.prototype.init(e,t,n,r,i)
    }
    S.extend({
        cssHooks: {
            opacity: {
                get: function(e, t) {
                    if (t) {
                        var n = We(e, "opacity");
                        return "" === n ? "1" : n
                    }
                }
            }
        },
        cssNumber: {
            animationIterationCount: !0,
            columnCount: !0,
            fillOpacity: !0,
            flexGrow: !0,
            flexShrink: !0,
            fontWeight: !0,
            gridArea: !0,
            gridColumn: !0,
            gridColumnEnd: !0,
            gridColumnStart: !0,
            gridRow: !0,
            gridRowEnd: !0,
            gridRowStart: !0,
            lineHeight: !0,
            opacity: !0,
            order: !0,
            orphans: !0,
            widows: !0,
            zIndex: !0,
            zoom: !0
        },
        cssProps: {},
        style: function(e, t, n, r) {
            if (e && 3 !== e.nodeType && 8 !== e.nodeType && e.style) {
                var i, o, a, s = X(t), u = Xe.test(t), l = e.style;
                if (u || (t = ze(s)),
                a = S.cssHooks[t] || S.cssHooks[s],
                void 0 === n)
                    return a && "get"in a && void 0 !== (i = a.get(e, !1, r)) ? i : l[t];
                "string" === (o = typeof n) && (i = te.exec(n)) && i[1] && (n = se(e, t, i),
                o = "number"),
                null != n && n == n && ("number" !== o || u || (n += i && i[3] || (S.cssNumber[s] ? "" : "px")),
                y.clearCloneStyle || "" !== n || 0 !== t.indexOf("background") || (l[t] = "inherit"),
                a && "set"in a && void 0 === (n = a.set(e, n, r)) || (u ? l.setProperty(t, n) : l[t] = n))
            }
        },
        css: function(e, t, n, r) {
            var i, o, a, s = X(t);
            return Xe.test(t) || (t = ze(s)),
            (a = S.cssHooks[t] || S.cssHooks[s]) && "get"in a && (i = a.get(e, !0, n)),
            void 0 === i && (i = We(e, t, r)),
            "normal" === i && t in Ge && (i = Ge[t]),
            "" === n || n ? (o = parseFloat(i),
            !0 === n || isFinite(o) ? o || 0 : i) : i
        }
    }),
    S.each(["height", "width"], function(e, u) {
        S.cssHooks[u] = {
            get: function(e, t, n) {
                if (t)
                    return !Ue.test(S.css(e, "display")) || e.getClientRects().length && e.getBoundingClientRect().width ? Je(e, u, n) : Me(e, Ve, function() {
                        return Je(e, u, n)
                    })
            },
            set: function(e, t, n) {
                var r, i = Re(e), o = !y.scrollboxSize() && "absolute" === i.position, a = (o || n) && "border-box" === S.css(e, "boxSizing", !1, i), s = n ? Qe(e, u, n, a, i) : 0;
                return a && o && (s -= Math.ceil(e["offset" + u[0].toUpperCase() + u.slice(1)] - parseFloat(i[u]) - Qe(e, u, "border", !1, i) - .5)),
                s && (r = te.exec(t)) && "px" !== (r[3] || "px") && (e.style[u] = t,
                t = S.css(e, u)),
                Ye(0, t, s)
            }
        }
    }),
    S.cssHooks.marginLeft = Fe(y.reliableMarginLeft, function(e, t) {
        if (t)
            return (parseFloat(We(e, "marginLeft")) || e.getBoundingClientRect().left - Me(e, {
                marginLeft: 0
            }, function() {
                return e.getBoundingClientRect().left
            })) + "px"
    }),
    S.each({
        margin: "",
        padding: "",
        border: "Width"
    }, function(i, o) {
        S.cssHooks[i + o] = {
            expand: function(e) {
                for (var t = 0, n = {}, r = "string" == typeof e ? e.split(" ") : [e]; t < 4; t++)
                    n[i + ne[t] + o] = r[t] || r[t - 2] || r[0];
                return n
            }
        },
        "margin" !== i && (S.cssHooks[i + o].set = Ye)
    }),
    S.fn.extend({
        css: function(e, t) {
            return $(this, function(e, t, n) {
                var r, i, o = {}, a = 0;
                if (Array.isArray(t)) {
                    for (r = Re(e),
                    i = t.length; a < i; a++)
                        o[t[a]] = S.css(e, t[a], !1, r);
                    return o
                }
                return void 0 !== n ? S.style(e, t, n) : S.css(e, t)
            }, e, t, 1 < arguments.length)
        }
    }),
    ((S.Tween = Ke).prototype = {
        constructor: Ke,
        init: function(e, t, n, r, i, o) {
            this.elem = e,
            this.prop = n,
            this.easing = i || S.easing._default,
            this.options = t,
            this.start = this.now = this.cur(),
            this.end = r,
            this.unit = o || (S.cssNumber[n] ? "" : "px")
        },
        cur: function() {
            var e = Ke.propHooks[this.prop];
            return e && e.get ? e.get(this) : Ke.propHooks._default.get(this)
        },
        run: function(e) {
            var t, n = Ke.propHooks[this.prop];
            return this.options.duration ? this.pos = t = S.easing[this.easing](e, this.options.duration * e, 0, 1, this.options.duration) : this.pos = t = e,
            this.now = (this.end - this.start) * t + this.start,
            this.options.step && this.options.step.call(this.elem, this.now, this),
            n && n.set ? n.set(this) : Ke.propHooks._default.set(this),
            this
        }
    }).init.prototype = Ke.prototype,
    (Ke.propHooks = {
        _default: {
            get: function(e) {
                var t;
                return 1 !== e.elem.nodeType || null != e.elem[e.prop] && null == e.elem.style[e.prop] ? e.elem[e.prop] : (t = S.css(e.elem, e.prop, "")) && "auto" !== t ? t : 0
            },
            set: function(e) {
                S.fx.step[e.prop] ? S.fx.step[e.prop](e) : 1 !== e.elem.nodeType || !S.cssHooks[e.prop] && null == e.elem.style[ze(e.prop)] ? e.elem[e.prop] = e.now : S.style(e.elem, e.prop, e.now + e.unit)
            }
        }
    }).scrollTop = Ke.propHooks.scrollLeft = {
        set: function(e) {
            e.elem.nodeType && e.elem.parentNode && (e.elem[e.prop] = e.now)
        }
    },
    S.easing = {
        linear: function(e) {
            return e
        },
        swing: function(e) {
            return .5 - Math.cos(e * Math.PI) / 2
        },
        _default: "swing"
    },
    S.fx = Ke.prototype.init,
    S.fx.step = {};
    var Ze, et, tt, nt, rt = /^(?:toggle|show|hide)$/, it = /queueHooks$/;
    function ot() {
        et && (!1 === E.hidden && C.requestAnimationFrame ? C.requestAnimationFrame(ot) : C.setTimeout(ot, S.fx.interval),
        S.fx.tick())
    }
    function at() {
        return C.setTimeout(function() {
            Ze = void 0
        }),
        Ze = Date.now()
    }
    function st(e, t) {
        var n, r = 0, i = {
            height: e
        };
        for (t = t ? 1 : 0; r < 4; r += 2 - t)
            i["margin" + (n = ne[r])] = i["padding" + n] = e;
        return t && (i.opacity = i.width = e),
        i
    }
    function ut(e, t, n) {
        for (var r, i = (lt.tweeners[t] || []).concat(lt.tweeners["*"]), o = 0, a = i.length; o < a; o++)
            if (r = i[o].call(n, t, e))
                return r
    }
    function lt(o, e, t) {
        var n, a, r = 0, i = lt.prefilters.length, s = S.Deferred().always(function() {
            delete u.elem
        }), u = function() {
            if (a)
                return !1;
            for (var e = Ze || at(), t = Math.max(0, l.startTime + l.duration - e), n = 1 - (t / l.duration || 0), r = 0, i = l.tweens.length; r < i; r++)
                l.tweens[r].run(n);
            return s.notifyWith(o, [l, n, t]),
            n < 1 && i ? t : (i || s.notifyWith(o, [l, 1, 0]),
            s.resolveWith(o, [l]),
            !1)
        }, l = s.promise({
            elem: o,
            props: S.extend({}, e),
            opts: S.extend(!0, {
                specialEasing: {},
                easing: S.easing._default
            }, t),
            originalProperties: e,
            originalOptions: t,
            startTime: Ze || at(),
            duration: t.duration,
            tweens: [],
            createTween: function(e, t) {
                var n = S.Tween(o, l.opts, e, t, l.opts.specialEasing[e] || l.opts.easing);
                return l.tweens.push(n),
                n
            },
            stop: function(e) {
                var t = 0
                  , n = e ? l.tweens.length : 0;
                if (a)
                    return this;
                for (a = !0; t < n; t++)
                    l.tweens[t].run(1);
                return e ? (s.notifyWith(o, [l, 1, 0]),
                s.resolveWith(o, [l, e])) : s.rejectWith(o, [l, e]),
                this
            }
        }), c = l.props;
        for (!function(e, t) {
            var n, r, i, o, a;
            for (n in e)
                if (i = t[r = X(n)],
                o = e[n],
                Array.isArray(o) && (i = o[1],
                o = e[n] = o[0]),
                n !== r && (e[r] = o,
                delete e[n]),
                (a = S.cssHooks[r]) && "expand"in a)
                    for (n in o = a.expand(o),
                    delete e[r],
                    o)
                        n in e || (e[n] = o[n],
                        t[n] = i);
                else
                    t[r] = i
        }(c, l.opts.specialEasing); r < i; r++)
            if (n = lt.prefilters[r].call(l, o, c, l.opts))
                return m(n.stop) && (S._queueHooks(l.elem, l.opts.queue).stop = n.stop.bind(n)),
                n;
        return S.map(c, ut, l),
        m(l.opts.start) && l.opts.start.call(o, l),
        l.progress(l.opts.progress).done(l.opts.done, l.opts.complete).fail(l.opts.fail).always(l.opts.always),
        S.fx.timer(S.extend(u, {
            elem: o,
            anim: l,
            queue: l.opts.queue
        })),
        l
    }
    S.Animation = S.extend(lt, {
        tweeners: {
            "*": [function(e, t) {
                var n = this.createTween(e, t);
                return se(n.elem, e, te.exec(t), n),
                n
            }
            ]
        },
        tweener: function(e, t) {
            m(e) ? (t = e,
            e = ["*"]) : e = e.match(P);
            for (var n, r = 0, i = e.length; r < i; r++)
                n = e[r],
                lt.tweeners[n] = lt.tweeners[n] || [],
                lt.tweeners[n].unshift(t)
        },
        prefilters: [function(e, t, n) {
            var r, i, o, a, s, u, l, c, f = "width"in t || "height"in t, p = this, d = {}, h = e.style, g = e.nodeType && ae(e), v = Y.get(e, "fxshow");
            for (r in n.queue || (null == (a = S._queueHooks(e, "fx")).unqueued && (a.unqueued = 0,
            s = a.empty.fire,
            a.empty.fire = function() {
                a.unqueued || s()
            }
            ),
            a.unqueued++,
            p.always(function() {
                p.always(function() {
                    a.unqueued--,
                    S.queue(e, "fx").length || a.empty.fire()
                })
            })),
            t)
                if (i = t[r],
                rt.test(i)) {
                    if (delete t[r],
                    o = o || "toggle" === i,
                    i === (g ? "hide" : "show")) {
                        if ("show" !== i || !v || void 0 === v[r])
                            continue;
                        g = !0
                    }
                    d[r] = v && v[r] || S.style(e, r)
                }
            if ((u = !S.isEmptyObject(t)) || !S.isEmptyObject(d))
                for (r in f && 1 === e.nodeType && (n.overflow = [h.overflow, h.overflowX, h.overflowY],
                null == (l = v && v.display) && (l = Y.get(e, "display")),
                "none" === (c = S.css(e, "display")) && (l ? c = l : (le([e], !0),
                l = e.style.display || l,
                c = S.css(e, "display"),
                le([e]))),
                ("inline" === c || "inline-block" === c && null != l) && "none" === S.css(e, "float") && (u || (p.done(function() {
                    h.display = l
                }),
                null == l && (c = h.display,
                l = "none" === c ? "" : c)),
                h.display = "inline-block")),
                n.overflow && (h.overflow = "hidden",
                p.always(function() {
                    h.overflow = n.overflow[0],
                    h.overflowX = n.overflow[1],
                    h.overflowY = n.overflow[2]
                })),
                u = !1,
                d)
                    u || (v ? "hidden"in v && (g = v.hidden) : v = Y.access(e, "fxshow", {
                        display: l
                    }),
                    o && (v.hidden = !g),
                    g && le([e], !0),
                    p.done(function() {
                        for (r in g || le([e]),
                        Y.remove(e, "fxshow"),
                        d)
                            S.style(e, r, d[r])
                    })),
                    u = ut(g ? v[r] : 0, r, p),
                    r in v || (v[r] = u.start,
                    g && (u.end = u.start,
                    u.start = 0))
        }
        ],
        prefilter: function(e, t) {
            t ? lt.prefilters.unshift(e) : lt.prefilters.push(e)
        }
    }),
    S.speed = function(e, t, n) {
        var r = e && "object" == typeof e ? S.extend({}, e) : {
            complete: n || !n && t || m(e) && e,
            duration: e,
            easing: n && t || t && !m(t) && t
        };
        return S.fx.off ? r.duration = 0 : "number" != typeof r.duration && (r.duration in S.fx.speeds ? r.duration = S.fx.speeds[r.duration] : r.duration = S.fx.speeds._default),
        null != r.queue && !0 !== r.queue || (r.queue = "fx"),
        r.old = r.complete,
        r.complete = function() {
            m(r.old) && r.old.call(this),
            r.queue && S.dequeue(this, r.queue)
        }
        ,
        r
    }
    ,
    S.fn.extend({
        fadeTo: function(e, t, n, r) {
            return this.filter(ae).css("opacity", 0).show().end().animate({
                opacity: t
            }, e, n, r)
        },
        animate: function(t, e, n, r) {
            var i = S.isEmptyObject(t)
              , o = S.speed(e, n, r)
              , a = function() {
                var e = lt(this, S.extend({}, t), o);
                (i || Y.get(this, "finish")) && e.stop(!0)
            };
            return a.finish = a,
            i || !1 === o.queue ? this.each(a) : this.queue(o.queue, a)
        },
        stop: function(i, e, o) {
            var a = function(e) {
                var t = e.stop;
                delete e.stop,
                t(o)
            };
            return "string" != typeof i && (o = e,
            e = i,
            i = void 0),
            e && this.queue(i || "fx", []),
            this.each(function() {
                var e = !0
                  , t = null != i && i + "queueHooks"
                  , n = S.timers
                  , r = Y.get(this);
                if (t)
                    r[t] && r[t].stop && a(r[t]);
                else
                    for (t in r)
                        r[t] && r[t].stop && it.test(t) && a(r[t]);
                for (t = n.length; t--; )
                    n[t].elem !== this || null != i && n[t].queue !== i || (n[t].anim.stop(o),
                    e = !1,
                    n.splice(t, 1));
                !e && o || S.dequeue(this, i)
            })
        },
        finish: function(a) {
            return !1 !== a && (a = a || "fx"),
            this.each(function() {
                var e, t = Y.get(this), n = t[a + "queue"], r = t[a + "queueHooks"], i = S.timers, o = n ? n.length : 0;
                for (t.finish = !0,
                S.queue(this, a, []),
                r && r.stop && r.stop.call(this, !0),
                e = i.length; e--; )
                    i[e].elem === this && i[e].queue === a && (i[e].anim.stop(!0),
                    i.splice(e, 1));
                for (e = 0; e < o; e++)
                    n[e] && n[e].finish && n[e].finish.call(this);
                delete t.finish
            })
        }
    }),
    S.each(["toggle", "show", "hide"], function(e, r) {
        var i = S.fn[r];
        S.fn[r] = function(e, t, n) {
            return null == e || "boolean" == typeof e ? i.apply(this, arguments) : this.animate(st(r, !0), e, t, n)
        }
    }),
    S.each({
        slideDown: st("show"),
        slideUp: st("hide"),
        slideToggle: st("toggle"),
        fadeIn: {
            opacity: "show"
        },
        fadeOut: {
            opacity: "hide"
        },
        fadeToggle: {
            opacity: "toggle"
        }
    }, function(e, r) {
        S.fn[e] = function(e, t, n) {
            return this.animate(r, e, t, n)
        }
    }),
    S.timers = [],
    S.fx.tick = function() {
        var e, t = 0, n = S.timers;
        for (Ze = Date.now(); t < n.length; t++)
            (e = n[t])() || n[t] !== e || n.splice(t--, 1);
        n.length || S.fx.stop(),
        Ze = void 0
    }
    ,
    S.fx.timer = function(e) {
        S.timers.push(e),
        S.fx.start()
    }
    ,
    S.fx.interval = 13,
    S.fx.start = function() {
        et || (et = !0,
        ot())
    }
    ,
    S.fx.stop = function() {
        et = null
    }
    ,
    S.fx.speeds = {
        slow: 600,
        fast: 200,
        _default: 400
    },
    S.fn.delay = function(r, e) {
        return r = S.fx && S.fx.speeds[r] || r,
        e = e || "fx",
        this.queue(e, function(e, t) {
            var n = C.setTimeout(e, r);
            t.stop = function() {
                C.clearTimeout(n)
            }
        })
    }
    ,
    tt = E.createElement("input"),
    nt = E.createElement("select").appendChild(E.createElement("option")),
    tt.type = "checkbox",
    y.checkOn = "" !== tt.value,
    y.optSelected = nt.selected,
    (tt = E.createElement("input")).value = "t",
    tt.type = "radio",
    y.radioValue = "t" === tt.value;
    var ct, ft = S.expr.attrHandle;
    S.fn.extend({
        attr: function(e, t) {
            return $(this, S.attr, e, t, 1 < arguments.length)
        },
        removeAttr: function(e) {
            return this.each(function() {
                S.removeAttr(this, e)
            })
        }
    }),
    S.extend({
        attr: function(e, t, n) {
            var r, i, o = e.nodeType;
            if (3 !== o && 8 !== o && 2 !== o)
                return "undefined" == typeof e.getAttribute ? S.prop(e, t, n) : (1 === o && S.isXMLDoc(e) || (i = S.attrHooks[t.toLowerCase()] || (S.expr.match.bool.test(t) ? ct : void 0)),
                void 0 !== n ? null === n ? void S.removeAttr(e, t) : i && "set"in i && void 0 !== (r = i.set(e, n, t)) ? r : (e.setAttribute(t, n + ""),
                n) : i && "get"in i && null !== (r = i.get(e, t)) ? r : null == (r = S.find.attr(e, t)) ? void 0 : r)
        },
        attrHooks: {
            type: {
                set: function(e, t) {
                    if (!y.radioValue && "radio" === t && A(e, "input")) {
                        var n = e.value;
                        return e.setAttribute("type", t),
                        n && (e.value = n),
                        t
                    }
                }
            }
        },
        removeAttr: function(e, t) {
            var n, r = 0, i = t && t.match(P);
            if (i && 1 === e.nodeType)
                while (n = i[r++])
                    e.removeAttribute(n)
        }
    }),
    ct = {
        set: function(e, t, n) {
            return !1 === t ? S.removeAttr(e, n) : e.setAttribute(n, n),
            n
        }
    },
    S.each(S.expr.match.bool.source.match(/\w+/g), function(e, t) {
        var a = ft[t] || S.find.attr;
        ft[t] = function(e, t, n) {
            var r, i, o = t.toLowerCase();
            return n || (i = ft[o],
            ft[o] = r,
            r = null != a(e, t, n) ? o : null,
            ft[o] = i),
            r
        }
    });
    var pt = /^(?:input|select|textarea|button)$/i
      , dt = /^(?:a|area)$/i;
    function ht(e) {
        return (e.match(P) || []).join(" ")
    }
    function gt(e) {
        return e.getAttribute && e.getAttribute("class") || ""
    }
    function vt(e) {
        return Array.isArray(e) ? e : "string" == typeof e && e.match(P) || []
    }
    S.fn.extend({
        prop: function(e, t) {
            return $(this, S.prop, e, t, 1 < arguments.length)
        },
        removeProp: function(e) {
            return this.each(function() {
                delete this[S.propFix[e] || e]
            })
        }
    }),
    S.extend({
        prop: function(e, t, n) {
            var r, i, o = e.nodeType;
            if (3 !== o && 8 !== o && 2 !== o)
                return 1 === o && S.isXMLDoc(e) || (t = S.propFix[t] || t,
                i = S.propHooks[t]),
                void 0 !== n ? i && "set"in i && void 0 !== (r = i.set(e, n, t)) ? r : e[t] = n : i && "get"in i && null !== (r = i.get(e, t)) ? r : e[t]
        },
        propHooks: {
            tabIndex: {
                get: function(e) {
                    var t = S.find.attr(e, "tabindex");
                    return t ? parseInt(t, 10) : pt.test(e.nodeName) || dt.test(e.nodeName) && e.href ? 0 : -1
                }
            }
        },
        propFix: {
            "for": "htmlFor",
            "class": "className"
        }
    }),
    y.optSelected || (S.propHooks.selected = {
        get: function(e) {
            var t = e.parentNode;
            return t && t.parentNode && t.parentNode.selectedIndex,
            null
        },
        set: function(e) {
            var t = e.parentNode;
            t && (t.selectedIndex,
            t.parentNode && t.parentNode.selectedIndex)
        }
    }),
    S.each(["tabIndex", "readOnly", "maxLength", "cellSpacing", "cellPadding", "rowSpan", "colSpan", "useMap", "frameBorder", "contentEditable"], function() {
        S.propFix[this.toLowerCase()] = this
    }),
    S.fn.extend({
        addClass: function(t) {
            var e, n, r, i, o, a, s, u = 0;
            if (m(t))
                return this.each(function(e) {
                    S(this).addClass(t.call(this, e, gt(this)))
                });
            if ((e = vt(t)).length)
                while (n = this[u++])
                    if (i = gt(n),
                    r = 1 === n.nodeType && " " + ht(i) + " ") {
                        a = 0;
                        while (o = e[a++])
                            r.indexOf(" " + o + " ") < 0 && (r += o + " ");
                        i !== (s = ht(r)) && n.setAttribute("class", s)
                    }
            return this
        },
        removeClass: function(t) {
            var e, n, r, i, o, a, s, u = 0;
            if (m(t))
                return this.each(function(e) {
                    S(this).removeClass(t.call(this, e, gt(this)))
                });
            if (!arguments.length)
                return this.attr("class", "");
            if ((e = vt(t)).length)
                while (n = this[u++])
                    if (i = gt(n),
                    r = 1 === n.nodeType && " " + ht(i) + " ") {
                        a = 0;
                        while (o = e[a++])
                            while (-1 < r.indexOf(" " + o + " "))
                                r = r.replace(" " + o + " ", " ");
                        i !== (s = ht(r)) && n.setAttribute("class", s)
                    }
            return this
        },
        toggleClass: function(i, t) {
            var o = typeof i
              , a = "string" === o || Array.isArray(i);
            return "boolean" == typeof t && a ? t ? this.addClass(i) : this.removeClass(i) : m(i) ? this.each(function(e) {
                S(this).toggleClass(i.call(this, e, gt(this), t), t)
            }) : this.each(function() {
                var e, t, n, r;
                if (a) {
                    t = 0,
                    n = S(this),
                    r = vt(i);
                    while (e = r[t++])
                        n.hasClass(e) ? n.removeClass(e) : n.addClass(e)
                } else
                    void 0 !== i && "boolean" !== o || ((e = gt(this)) && Y.set(this, "__className__", e),
                    this.setAttribute && this.setAttribute("class", e || !1 === i ? "" : Y.get(this, "__className__") || ""))
            })
        },
        hasClass: function(e) {
            var t, n, r = 0;
            t = " " + e + " ";
            while (n = this[r++])
                if (1 === n.nodeType && -1 < (" " + ht(gt(n)) + " ").indexOf(t))
                    return !0;
            return !1
        }
    });
    var yt = /\r/g;
    S.fn.extend({
        val: function(n) {
            var r, e, i, t = this[0];
            return arguments.length ? (i = m(n),
            this.each(function(e) {
                var t;
                1 === this.nodeType && (null == (t = i ? n.call(this, e, S(this).val()) : n) ? t = "" : "number" == typeof t ? t += "" : Array.isArray(t) && (t = S.map(t, function(e) {
                    return null == e ? "" : e + ""
                })),
                (r = S.valHooks[this.type] || S.valHooks[this.nodeName.toLowerCase()]) && "set"in r && void 0 !== r.set(this, t, "value") || (this.value = t))
            })) : t ? (r = S.valHooks[t.type] || S.valHooks[t.nodeName.toLowerCase()]) && "get"in r && void 0 !== (e = r.get(t, "value")) ? e : "string" == typeof (e = t.value) ? e.replace(yt, "") : null == e ? "" : e : void 0
        }
    }),
    S.extend({
        valHooks: {
            option: {
                get: function(e) {
                    var t = S.find.attr(e, "value");
                    return null != t ? t : ht(S.text(e))
                }
            },
            select: {
                get: function(e) {
                    var t, n, r, i = e.options, o = e.selectedIndex, a = "select-one" === e.type, s = a ? null : [], u = a ? o + 1 : i.length;
                    for (r = o < 0 ? u : a ? o : 0; r < u; r++)
                        if (((n = i[r]).selected || r === o) && !n.disabled && (!n.parentNode.disabled || !A(n.parentNode, "optgroup"))) {
                            if (t = S(n).val(),
                            a)
                                return t;
                            s.push(t)
                        }
                    return s
                },
                set: function(e, t) {
                    var n, r, i = e.options, o = S.makeArray(t), a = i.length;
                    while (a--)
                        ((r = i[a]).selected = -1 < S.inArray(S.valHooks.option.get(r), o)) && (n = !0);
                    return n || (e.selectedIndex = -1),
                    o
                }
            }
        }
    }),
    S.each(["radio", "checkbox"], function() {
        S.valHooks[this] = {
            set: function(e, t) {
                if (Array.isArray(t))
                    return e.checked = -1 < S.inArray(S(e).val(), t)
            }
        },
        y.checkOn || (S.valHooks[this].get = function(e) {
            return null === e.getAttribute("value") ? "on" : e.value
        }
        )
    }),
    y.focusin = "onfocusin"in C;
    var mt = /^(?:focusinfocus|focusoutblur)$/
      , xt = function(e) {
        e.stopPropagation()
    };
    S.extend(S.event, {
        trigger: function(e, t, n, r) {
            var i, o, a, s, u, l, c, f, p = [n || E], d = v.call(e, "type") ? e.type : e, h = v.call(e, "namespace") ? e.namespace.split(".") : [];
            if (o = f = a = n = n || E,
            3 !== n.nodeType && 8 !== n.nodeType && !mt.test(d + S.event.triggered) && (-1 < d.indexOf(".") && (d = (h = d.split(".")).shift(),
            h.sort()),
            u = d.indexOf(":") < 0 && "on" + d,
            (e = e[S.expando] ? e : new S.Event(d,"object" == typeof e && e)).isTrigger = r ? 2 : 3,
            e.namespace = h.join("."),
            e.rnamespace = e.namespace ? new RegExp("(^|\\.)" + h.join("\\.(?:.*\\.|)") + "(\\.|$)") : null,
            e.result = void 0,
            e.target || (e.target = n),
            t = null == t ? [e] : S.makeArray(t, [e]),
            c = S.event.special[d] || {},
            r || !c.trigger || !1 !== c.trigger.apply(n, t))) {
                if (!r && !c.noBubble && !x(n)) {
                    for (s = c.delegateType || d,
                    mt.test(s + d) || (o = o.parentNode); o; o = o.parentNode)
                        p.push(o),
                        a = o;
                    a === (n.ownerDocument || E) && p.push(a.defaultView || a.parentWindow || C)
                }
                i = 0;
                while ((o = p[i++]) && !e.isPropagationStopped())
                    f = o,
                    e.type = 1 < i ? s : c.bindType || d,
                    (l = (Y.get(o, "events") || Object.create(null))[e.type] && Y.get(o, "handle")) && l.apply(o, t),
                    (l = u && o[u]) && l.apply && V(o) && (e.result = l.apply(o, t),
                    !1 === e.result && e.preventDefault());
                return e.type = d,
                r || e.isDefaultPrevented() || c._default && !1 !== c._default.apply(p.pop(), t) || !V(n) || u && m(n[d]) && !x(n) && ((a = n[u]) && (n[u] = null),
                S.event.triggered = d,
                e.isPropagationStopped() && f.addEventListener(d, xt),
                n[d](),
                e.isPropagationStopped() && f.removeEventListener(d, xt),
                S.event.triggered = void 0,
                a && (n[u] = a)),
                e.result
            }
        },
        simulate: function(e, t, n) {
            var r = S.extend(new S.Event, n, {
                type: e,
                isSimulated: !0
            });
            S.event.trigger(r, null, t)
        }
    }),
    S.fn.extend({
        trigger: function(e, t) {
            return this.each(function() {
                S.event.trigger(e, t, this)
            })
        },
        triggerHandler: function(e, t) {
            var n = this[0];
            if (n)
                return S.event.trigger(e, t, n, !0)
        }
    }),
    y.focusin || S.each({
        focus: "focusin",
        blur: "focusout"
    }, function(n, r) {
        var i = function(e) {
            S.event.simulate(r, e.target, S.event.fix(e))
        };
        S.event.special[r] = {
            setup: function() {
                var e = this.ownerDocument || this.document || this
                  , t = Y.access(e, r);
                t || e.addEventListener(n, i, !0),
                Y.access(e, r, (t || 0) + 1)
            },
            teardown: function() {
                var e = this.ownerDocument || this.document || this
                  , t = Y.access(e, r) - 1;
                t ? Y.access(e, r, t) : (e.removeEventListener(n, i, !0),
                Y.remove(e, r))
            }
        }
    });
    var bt = C.location
      , wt = {
        guid: Date.now()
    }
      , Tt = /\?/;
    S.parseXML = function(e) {
        var t, n;
        if (!e || "string" != typeof e)
            return null;
        try {
            t = (new C.DOMParser).parseFromString(e, "text/xml")
        } catch (e) {}
        return n = t && t.getElementsByTagName("parsererror")[0],
        t && !n || S.error("Invalid XML: " + (n ? S.map(n.childNodes, function(e) {
            return e.textContent
        }).join("\n") : e)),
        t
    }
    ;
    var Ct = /\[\]$/
      , Et = /\r?\n/g
      , St = /^(?:submit|button|image|reset|file)$/i
      , kt = /^(?:input|select|textarea|keygen)/i;
    function At(n, e, r, i) {
        var t;
        if (Array.isArray(e))
            S.each(e, function(e, t) {
                r || Ct.test(n) ? i(n, t) : At(n + "[" + ("object" == typeof t && null != t ? e : "") + "]", t, r, i)
            });
        else if (r || "object" !== w(e))
            i(n, e);
        else
            for (t in e)
                At(n + "[" + t + "]", e[t], r, i)
    }
    S.param = function(e, t) {
        var n, r = [], i = function(e, t) {
            var n = m(t) ? t() : t;
            r[r.length] = encodeURIComponent(e) + "=" + encodeURIComponent(null == n ? "" : n)
        };
        if (null == e)
            return "";
        if (Array.isArray(e) || e.jquery && !S.isPlainObject(e))
            S.each(e, function() {
                i(this.name, this.value)
            });
        else
            for (n in e)
                At(n, e[n], t, i);
        return r.join("&")
    }
    ,
    S.fn.extend({
        serialize: function() {
            return S.param(this.serializeArray())
        },
        serializeArray: function() {
            return this.map(function() {
                var e = S.prop(this, "elements");
                return e ? S.makeArray(e) : this
            }).filter(function() {
                var e = this.type;
                return this.name && !S(this).is(":disabled") && kt.test(this.nodeName) && !St.test(e) && (this.checked || !pe.test(e))
            }).map(function(e, t) {
                var n = S(this).val();
                return null == n ? null : Array.isArray(n) ? S.map(n, function(e) {
                    return {
                        name: t.name,
                        value: e.replace(Et, "\r\n")
                    }
                }) : {
                    name: t.name,
                    value: n.replace(Et, "\r\n")
                }
            }).get()
        }
    });
    var Nt = /%20/g
      , jt = /#.*$/
      , Dt = /([?&])_=[^&]*/
      , qt = /^(.*?):[ \t]*([^\r\n]*)$/gm
      , Lt = /^(?:GET|HEAD)$/
      , Ht = /^\/\//
      , Ot = {}
      , Pt = {}
      , Rt = "*/".concat("*")
      , Mt = E.createElement("a");
    function It(o) {
        return function(e, t) {
            "string" != typeof e && (t = e,
            e = "*");
            var n, r = 0, i = e.toLowerCase().match(P) || [];
            if (m(t))
                while (n = i[r++])
                    "+" === n[0] ? (n = n.slice(1) || "*",
                    (o[n] = o[n] || []).unshift(t)) : (o[n] = o[n] || []).push(t)
        }
    }
    function Wt(t, i, o, a) {
        var s = {}
          , u = t === Pt;
        function l(e) {
            var r;
            return s[e] = !0,
            S.each(t[e] || [], function(e, t) {
                var n = t(i, o, a);
                return "string" != typeof n || u || s[n] ? u ? !(r = n) : void 0 : (i.dataTypes.unshift(n),
                l(n),
                !1)
            }),
            r
        }
        return l(i.dataTypes[0]) || !s["*"] && l("*")
    }
    function Ft(e, t) {
        var n, r, i = S.ajaxSettings.flatOptions || {};
        for (n in t)
            void 0 !== t[n] && ((i[n] ? e : r || (r = {}))[n] = t[n]);
        return r && S.extend(!0, e, r),
        e
    }
    Mt.href = bt.href,
    S.extend({
        active: 0,
        lastModified: {},
        etag: {},
        ajaxSettings: {
            url: bt.href,
            type: "GET",
            isLocal: /^(?:about|app|app-storage|.+-extension|file|res|widget):$/.test(bt.protocol),
            global: !0,
            processData: !0,
            async: !0,
            contentType: "application/x-www-form-urlencoded; charset=UTF-8",
            accepts: {
                "*": Rt,
                text: "text/plain",
                html: "text/html",
                xml: "application/xml, text/xml",
                json: "application/json, text/javascript"
            },
            contents: {
                xml: /\bxml\b/,
                html: /\bhtml/,
                json: /\bjson\b/
            },
            responseFields: {
                xml: "responseXML",
                text: "responseText",
                json: "responseJSON"
            },
            converters: {
                "* text": String,
                "text html": !0,
                "text json": JSON.parse,
                "text xml": S.parseXML
            },
            flatOptions: {
                url: !0,
                context: !0
            }
        },
        ajaxSetup: function(e, t) {
            return t ? Ft(Ft(e, S.ajaxSettings), t) : Ft(S.ajaxSettings, e)
        },
        ajaxPrefilter: It(Ot),
        ajaxTransport: It(Pt),
        ajax: function(e, t) {
            "object" == typeof e && (t = e,
            e = void 0),
            t = t || {};
            var c, f, p, n, d, r, h, g, i, o, v = S.ajaxSetup({}, t), y = v.context || v, m = v.context && (y.nodeType || y.jquery) ? S(y) : S.event, x = S.Deferred(), b = S.Callbacks("once memory"), w = v.statusCode || {}, a = {}, s = {}, u = "canceled", T = {
                readyState: 0,
                getResponseHeader: function(e) {
                    var t;
                    if (h) {
                        if (!n) {
                            n = {};
                            while (t = qt.exec(p))
                                n[t[1].toLowerCase() + " "] = (n[t[1].toLowerCase() + " "] || []).concat(t[2])
                        }
                        t = n[e.toLowerCase() + " "]
                    }
                    return null == t ? null : t.join(", ")
                },
                getAllResponseHeaders: function() {
                    return h ? p : null
                },
                setRequestHeader: function(e, t) {
                    return null == h && (e = s[e.toLowerCase()] = s[e.toLowerCase()] || e,
                    a[e] = t),
                    this
                },
                overrideMimeType: function(e) {
                    return null == h && (v.mimeType = e),
                    this
                },
                statusCode: function(e) {
                    var t;
                    if (e)
                        if (h)
                            T.always(e[T.status]);
                        else
                            for (t in e)
                                w[t] = [w[t], e[t]];
                    return this
                },
                abort: function(e) {
                    var t = e || u;
                    return c && c.abort(t),
                    l(0, t),
                    this
                }
            };
            if (x.promise(T),
            v.url = ((e || v.url || bt.href) + "").replace(Ht, bt.protocol + "//"),
            v.type = t.method || t.type || v.method || v.type,
            v.dataTypes = (v.dataType || "*").toLowerCase().match(P) || [""],
            null == v.crossDomain) {
                r = E.createElement("a");
                try {
                    r.href = v.url,
                    r.href = r.href,
                    v.crossDomain = Mt.protocol + "//" + Mt.host != r.protocol + "//" + r.host
                } catch (e) {
                    v.crossDomain = !0
                }
            }
            if (v.data && v.processData && "string" != typeof v.data && (v.data = S.param(v.data, v.traditional)),
            Wt(Ot, v, t, T),
            h)
                return T;
            for (i in (g = S.event && v.global) && 0 == S.active++ && S.event.trigger("ajaxStart"),
            v.type = v.type.toUpperCase(),
            v.hasContent = !Lt.test(v.type),
            f = v.url.replace(jt, ""),
            v.hasContent ? v.data && v.processData && 0 === (v.contentType || "").indexOf("application/x-www-form-urlencoded") && (v.data = v.data.replace(Nt, "+")) : (o = v.url.slice(f.length),
            v.data && (v.processData || "string" == typeof v.data) && (f += (Tt.test(f) ? "&" : "?") + v.data,
            delete v.data),
            !1 === v.cache && (f = f.replace(Dt, "$1"),
            o = (Tt.test(f) ? "&" : "?") + "_=" + wt.guid++ + o),
            v.url = f + o),
            v.ifModified && (S.lastModified[f] && T.setRequestHeader("If-Modified-Since", S.lastModified[f]),
            S.etag[f] && T.setRequestHeader("If-None-Match", S.etag[f])),
            (v.data && v.hasContent && !1 !== v.contentType || t.contentType) && T.setRequestHeader("Content-Type", v.contentType),
            T.setRequestHeader("Accept", v.dataTypes[0] && v.accepts[v.dataTypes[0]] ? v.accepts[v.dataTypes[0]] + ("*" !== v.dataTypes[0] ? ", " + Rt + "; q=0.01" : "") : v.accepts["*"]),
            v.headers)
                T.setRequestHeader(i, v.headers[i]);
            if (v.beforeSend && (!1 === v.beforeSend.call(y, T, v) || h))
                return T.abort();
            if (u = "abort",
            b.add(v.complete),
            T.done(v.success),
            T.fail(v.error),
            c = Wt(Pt, v, t, T)) {
                if (T.readyState = 1,
                g && m.trigger("ajaxSend", [T, v]),
                h)
                    return T;
                v.async && 0 < v.timeout && (d = C.setTimeout(function() {
                    T.abort("timeout")
                }, v.timeout));
                try {
                    h = !1,
                    c.send(a, l)
                } catch (e) {
                    if (h)
                        throw e;
                    l(-1, e)
                }
            } else
                l(-1, "No Transport");
            function l(e, t, n, r) {
                var i, o, a, s, u, l = t;
                h || (h = !0,
                d && C.clearTimeout(d),
                c = void 0,
                p = r || "",
                T.readyState = 0 < e ? 4 : 0,
                i = 200 <= e && e < 300 || 304 === e,
                n && (s = function(e, t, n) {
                    var r, i, o, a, s = e.contents, u = e.dataTypes;
                    while ("*" === u[0])
                        u.shift(),
                        void 0 === r && (r = e.mimeType || t.getResponseHeader("Content-Type"));
                    if (r)
                        for (i in s)
                            if (s[i] && s[i].test(r)) {
                                u.unshift(i);
                                break
                            }
                    if (u[0]in n)
                        o = u[0];
                    else {
                        for (i in n) {
                            if (!u[0] || e.converters[i + " " + u[0]]) {
                                o = i;
                                break
                            }
                            a || (a = i)
                        }
                        o = o || a
                    }
                    if (o)
                        return o !== u[0] && u.unshift(o),
                        n[o]
                }(v, T, n)),
                !i && -1 < S.inArray("script", v.dataTypes) && S.inArray("json", v.dataTypes) < 0 && (v.converters["text script"] = function() {}
                ),
                s = function(e, t, n, r) {
                    var i, o, a, s, u, l = {}, c = e.dataTypes.slice();
                    if (c[1])
                        for (a in e.converters)
                            l[a.toLowerCase()] = e.converters[a];
                    o = c.shift();
                    while (o)
                        if (e.responseFields[o] && (n[e.responseFields[o]] = t),
                        !u && r && e.dataFilter && (t = e.dataFilter(t, e.dataType)),
                        u = o,
                        o = c.shift())
                            if ("*" === o)
                                o = u;
                            else if ("*" !== u && u !== o) {
                                if (!(a = l[u + " " + o] || l["* " + o]))
                                    for (i in l)
                                        if ((s = i.split(" "))[1] === o && (a = l[u + " " + s[0]] || l["* " + s[0]])) {
                                            !0 === a ? a = l[i] : !0 !== l[i] && (o = s[0],
                                            c.unshift(s[1]));
                                            break
                                        }
                                if (!0 !== a)
                                    if (a && e["throws"])
                                        t = a(t);
                                    else
                                        try {
                                            t = a(t)
                                        } catch (e) {
                                            return {
                                                state: "parsererror",
                                                error: a ? e : "No conversion from " + u + " to " + o
                                            }
                                        }
                            }
                    return {
                        state: "success",
                        data: t
                    }
                }(v, s, T, i),
                i ? (v.ifModified && ((u = T.getResponseHeader("Last-Modified")) && (S.lastModified[f] = u),
                (u = T.getResponseHeader("etag")) && (S.etag[f] = u)),
                204 === e || "HEAD" === v.type ? l = "nocontent" : 304 === e ? l = "notmodified" : (l = s.state,
                o = s.data,
                i = !(a = s.error))) : (a = l,
                !e && l || (l = "error",
                e < 0 && (e = 0))),
                T.status = e,
                T.statusText = (t || l) + "",
                i ? x.resolveWith(y, [o, l, T]) : x.rejectWith(y, [T, l, a]),
                T.statusCode(w),
                w = void 0,
                g && m.trigger(i ? "ajaxSuccess" : "ajaxError", [T, v, i ? o : a]),
                b.fireWith(y, [T, l]),
                g && (m.trigger("ajaxComplete", [T, v]),
                --S.active || S.event.trigger("ajaxStop")))
            }
            return T
        },
        getJSON: function(e, t, n) {
            return S.get(e, t, n, "json")
        },
        getScript: function(e, t) {
            return S.get(e, void 0, t, "script")
        }
    }),
    S.each(["get", "post"], function(e, i) {
        S[i] = function(e, t, n, r) {
            return m(t) && (r = r || n,
            n = t,
            t = void 0),
            S.ajax(S.extend({
                url: e,
                type: i,
                dataType: r,
                data: t,
                success: n
            }, S.isPlainObject(e) && e))
        }
    }),
    S.ajaxPrefilter(function(e) {
        var t;
        for (t in e.headers)
            "content-type" === t.toLowerCase() && (e.contentType = e.headers[t] || "")
    }),
    S._evalUrl = function(e, t, n) {
        return S.ajax({
            url: e,
            type: "GET",
            dataType: "script",
            cache: !0,
            async: !1,
            global: !1,
            converters: {
                "text script": function() {}
            },
            dataFilter: function(e) {
                S.globalEval(e, t, n)
            }
        })
    }
    ,
    S.fn.extend({
        wrapAll: function(e) {
            var t;
            return this[0] && (m(e) && (e = e.call(this[0])),
            t = S(e, this[0].ownerDocument).eq(0).clone(!0),
            this[0].parentNode && t.insertBefore(this[0]),
            t.map(function() {
                var e = this;
                while (e.firstElementChild)
                    e = e.firstElementChild;
                return e
            }).append(this)),
            this
        },
        wrapInner: function(n) {
            return m(n) ? this.each(function(e) {
                S(this).wrapInner(n.call(this, e))
            }) : this.each(function() {
                var e = S(this)
                  , t = e.contents();
                t.length ? t.wrapAll(n) : e.append(n)
            })
        },
        wrap: function(t) {
            var n = m(t);
            return this.each(function(e) {
                S(this).wrapAll(n ? t.call(this, e) : t)
            })
        },
        unwrap: function(e) {
            return this.parent(e).not("body").each(function() {
                S(this).replaceWith(this.childNodes)
            }),
            this
        }
    }),
    S.expr.pseudos.hidden = function(e) {
        return !S.expr.pseudos.visible(e)
    }
    ,
    S.expr.pseudos.visible = function(e) {
        return !!(e.offsetWidth || e.offsetHeight || e.getClientRects().length)
    }
    ,
    S.ajaxSettings.xhr = function() {
        try {
            return new C.XMLHttpRequest
        } catch (e) {}
    }
    ;
    var Bt = {
        0: 200,
        1223: 204
    }
      , $t = S.ajaxSettings.xhr();
    y.cors = !!$t && "withCredentials"in $t,
    y.ajax = $t = !!$t,
    S.ajaxTransport(function(i) {
        var o, a;
        if (y.cors || $t && !i.crossDomain)
            return {
                send: function(e, t) {
                    var n, r = i.xhr();
                    if (r.open(i.type, i.url, i.async, i.username, i.password),
                    i.xhrFields)
                        for (n in i.xhrFields)
                            r[n] = i.xhrFields[n];
                    for (n in i.mimeType && r.overrideMimeType && r.overrideMimeType(i.mimeType),
                    i.crossDomain || e["X-Requested-With"] || (e["X-Requested-With"] = "XMLHttpRequest"),
                    e)
                        r.setRequestHeader(n, e[n]);
                    o = function(e) {
                        return function() {
                            o && (o = a = r.onload = r.onerror = r.onabort = r.ontimeout = r.onreadystatechange = null,
                            "abort" === e ? r.abort() : "error" === e ? "number" != typeof r.status ? t(0, "error") : t(r.status, r.statusText) : t(Bt[r.status] || r.status, r.statusText, "text" !== (r.responseType || "text") || "string" != typeof r.responseText ? {
                                binary: r.response
                            } : {
                                text: r.responseText
                            }, r.getAllResponseHeaders()))
                        }
                    }
                    ,
                    r.onload = o(),
                    a = r.onerror = r.ontimeout = o("error"),
                    void 0 !== r.onabort ? r.onabort = a : r.onreadystatechange = function() {
                        4 === r.readyState && C.setTimeout(function() {
                            o && a()
                        })
                    }
                    ,
                    o = o("abort");
                    try {
                        r.send(i.hasContent && i.data || null)
                    } catch (e) {
                        if (o)
                            throw e
                    }
                },
                abort: function() {
                    o && o()
                }
            }
    }),
    S.ajaxPrefilter(function(e) {
        e.crossDomain && (e.contents.script = !1)
    }),
    S.ajaxSetup({
        accepts: {
            script: "text/javascript, application/javascript, application/ecmascript, application/x-ecmascript"
        },
        contents: {
            script: /\b(?:java|ecma)script\b/
        },
        converters: {
            "text script": function(e) {
                return S.globalEval(e),
                e
            }
        }
    }),
    S.ajaxPrefilter("script", function(e) {
        void 0 === e.cache && (e.cache = !1),
        e.crossDomain && (e.type = "GET")
    }),
    S.ajaxTransport("script", function(n) {
        var r, i;
        if (n.crossDomain || n.scriptAttrs)
            return {
                send: function(e, t) {
                    r = S("<script>").attr(n.scriptAttrs || {}).prop({
                        charset: n.scriptCharset,
                        src: n.url
                    }).on("load error", i = function(e) {
                        r.remove(),
                        i = null,
                        e && t("error" === e.type ? 404 : 200, e.type)
                    }
                    ),
                    E.head.appendChild(r[0])
                },
                abort: function() {
                    i && i()
                }
            }
    });
    var _t, zt = [], Ut = /(=)\?(?=&|$)|\?\?/;
    S.ajaxSetup({
        jsonp: "callback",
        jsonpCallback: function() {
            var e = zt.pop() || S.expando + "_" + wt.guid++;
            return this[e] = !0,
            e
        }
    }),
    S.ajaxPrefilter("json jsonp", function(e, t, n) {
        var r, i, o, a = !1 !== e.jsonp && (Ut.test(e.url) ? "url" : "string" == typeof e.data && 0 === (e.contentType || "").indexOf("application/x-www-form-urlencoded") && Ut.test(e.data) && "data");
        if (a || "jsonp" === e.dataTypes[0])
            return r = e.jsonpCallback = m(e.jsonpCallback) ? e.jsonpCallback() : e.jsonpCallback,
            a ? e[a] = e[a].replace(Ut, "$1" + r) : !1 !== e.jsonp && (e.url += (Tt.test(e.url) ? "&" : "?") + e.jsonp + "=" + r),
            e.converters["script json"] = function() {
                return o || S.error(r + " was not called"),
                o[0]
            }
            ,
            e.dataTypes[0] = "json",
            i = C[r],
            C[r] = function() {
                o = arguments
            }
            ,
            n.always(function() {
                void 0 === i ? S(C).removeProp(r) : C[r] = i,
                e[r] && (e.jsonpCallback = t.jsonpCallback,
                zt.push(r)),
                o && m(i) && i(o[0]),
                o = i = void 0
            }),
            "script"
    }),
    y.createHTMLDocument = ((_t = E.implementation.createHTMLDocument("").body).innerHTML = "<form></form><form></form>",
    2 === _t.childNodes.length),
    S.parseHTML = function(e, t, n) {
        return "string" != typeof e ? [] : ("boolean" == typeof t && (n = t,
        t = !1),
        t || (y.createHTMLDocument ? ((r = (t = E.implementation.createHTMLDocument("")).createElement("base")).href = E.location.href,
        t.head.appendChild(r)) : t = E),
        o = !n && [],
        (i = N.exec(e)) ? [t.createElement(i[1])] : (i = xe([e], t, o),
        o && o.length && S(o).remove(),
        S.merge([], i.childNodes)));
        var r, i, o
    }
    ,
    S.fn.load = function(e, t, n) {
        var r, i, o, a = this, s = e.indexOf(" ");
        return -1 < s && (r = ht(e.slice(s)),
        e = e.slice(0, s)),
        m(t) ? (n = t,
        t = void 0) : t && "object" == typeof t && (i = "POST"),
        0 < a.length && S.ajax({
            url: e,
            type: i || "GET",
            dataType: "html",
            data: t
        }).done(function(e) {
            o = arguments,
            a.html(r ? S("<div>").append(S.parseHTML(e)).find(r) : e)
        }).always(n && function(e, t) {
            a.each(function() {
                n.apply(this, o || [e.responseText, t, e])
            })
        }
        ),
        this
    }
    ,
    S.expr.pseudos.animated = function(t) {
        return S.grep(S.timers, function(e) {
            return t === e.elem
        }).length
    }
    ,
    S.offset = {
        setOffset: function(e, t, n) {
            var r, i, o, a, s, u, l = S.css(e, "position"), c = S(e), f = {};
            "static" === l && (e.style.position = "relative"),
            s = c.offset(),
            o = S.css(e, "top"),
            u = S.css(e, "left"),
            ("absolute" === l || "fixed" === l) && -1 < (o + u).indexOf("auto") ? (a = (r = c.position()).top,
            i = r.left) : (a = parseFloat(o) || 0,
            i = parseFloat(u) || 0),
            m(t) && (t = t.call(e, n, S.extend({}, s))),
            null != t.top && (f.top = t.top - s.top + a),
            null != t.left && (f.left = t.left - s.left + i),
            "using"in t ? t.using.call(e, f) : c.css(f)
        }
    },
    S.fn.extend({
        offset: function(t) {
            if (arguments.length)
                return void 0 === t ? this : this.each(function(e) {
                    S.offset.setOffset(this, t, e)
                });
            var e, n, r = this[0];
            return r ? r.getClientRects().length ? (e = r.getBoundingClientRect(),
            n = r.ownerDocument.defaultView,
            {
                top: e.top + n.pageYOffset,
                left: e.left + n.pageXOffset
            }) : {
                top: 0,
                left: 0
            } : void 0
        },
        position: function() {
            if (this[0]) {
                var e, t, n, r = this[0], i = {
                    top: 0,
                    left: 0
                };
                if ("fixed" === S.css(r, "position"))
                    t = r.getBoundingClientRect();
                else {
                    t = this.offset(),
                    n = r.ownerDocument,
                    e = r.offsetParent || n.documentElement;
                    while (e && (e === n.body || e === n.documentElement) && "static" === S.css(e, "position"))
                        e = e.parentNode;
                    e && e !== r && 1 === e.nodeType && ((i = S(e).offset()).top += S.css(e, "borderTopWidth", !0),
                    i.left += S.css(e, "borderLeftWidth", !0))
                }
                return {
                    top: t.top - i.top - S.css(r, "marginTop", !0),
                    left: t.left - i.left - S.css(r, "marginLeft", !0)
                }
            }
        },
        offsetParent: function() {
            return this.map(function() {
                var e = this.offsetParent;
                while (e && "static" === S.css(e, "position"))
                    e = e.offsetParent;
                return e || re
            })
        }
    }),
    S.each({
        scrollLeft: "pageXOffset",
        scrollTop: "pageYOffset"
    }, function(t, i) {
        var o = "pageYOffset" === i;
        S.fn[t] = function(e) {
            return $(this, function(e, t, n) {
                var r;
                if (x(e) ? r = e : 9 === e.nodeType && (r = e.defaultView),
                void 0 === n)
                    return r ? r[i] : e[t];
                r ? r.scrollTo(o ? r.pageXOffset : n, o ? n : r.pageYOffset) : e[t] = n
            }, t, e, arguments.length)
        }
    }),
    S.each(["top", "left"], function(e, n) {
        S.cssHooks[n] = Fe(y.pixelPosition, function(e, t) {
            if (t)
                return t = We(e, n),
                Pe.test(t) ? S(e).position()[n] + "px" : t
        })
    }),
    S.each({
        Height: "height",
        Width: "width"
    }, function(a, s) {
        S.each({
            padding: "inner" + a,
            content: s,
            "": "outer" + a
        }, function(r, o) {
            S.fn[o] = function(e, t) {
                var n = arguments.length && (r || "boolean" != typeof e)
                  , i = r || (!0 === e || !0 === t ? "margin" : "border");
                return $(this, function(e, t, n) {
                    var r;
                    return x(e) ? 0 === o.indexOf("outer") ? e["inner" + a] : e.document.documentElement["client" + a] : 9 === e.nodeType ? (r = e.documentElement,
                    Math.max(e.body["scroll" + a], r["scroll" + a], e.body["offset" + a], r["offset" + a], r["client" + a])) : void 0 === n ? S.css(e, t, i) : S.style(e, t, n, i)
                }, s, n ? e : void 0, n)
            }
        })
    }),
    S.each(["ajaxStart", "ajaxStop", "ajaxComplete", "ajaxError", "ajaxSuccess", "ajaxSend"], function(e, t) {
        S.fn[t] = function(e) {
            return this.on(t, e)
        }
    }),
    S.fn.extend({
        bind: function(e, t, n) {
            return this.on(e, null, t, n)
        },
        unbind: function(e, t) {
            return this.off(e, null, t)
        },
        delegate: function(e, t, n, r) {
            return this.on(t, e, n, r)
        },
        undelegate: function(e, t, n) {
            return 1 === arguments.length ? this.off(e, "**") : this.off(t, e || "**", n)
        },
        hover: function(e, t) {
            return this.mouseenter(e).mouseleave(t || e)
        }
    }),
    S.each("blur focus focusin focusout resize scroll click dblclick mousedown mouseup mousemove mouseover mouseout mouseenter mouseleave change select submit keydown keypress keyup contextmenu".split(" "), function(e, n) {
        S.fn[n] = function(e, t) {
            return 0 < arguments.length ? this.on(n, null, e, t) : this.trigger(n)
        }
    });
    var Xt = /^[\s\uFEFF\xA0]+|[\s\uFEFF\xA0]+$/g;
    S.proxy = function(e, t) {
        var n, r, i;
        if ("string" == typeof t && (n = e[t],
        t = e,
        e = n),
        m(e))
            return r = s.call(arguments, 2),
            (i = function() {
                return e.apply(t || this, r.concat(s.call(arguments)))
            }
            ).guid = e.guid = e.guid || S.guid++,
            i
    }
    ,
    S.holdReady = function(e) {
        e ? S.readyWait++ : S.ready(!0)
    }
    ,
    S.isArray = Array.isArray,
    S.parseJSON = JSON.parse,
    S.nodeName = A,
    S.isFunction = m,
    S.isWindow = x,
    S.camelCase = X,
    S.type = w,
    S.now = Date.now,
    S.isNumeric = function(e) {
        var t = S.type(e);
        return ("number" === t || "string" === t) && !isNaN(e - parseFloat(e))
    }
    ,
    S.trim = function(e) {
        return null == e ? "" : (e + "").replace(Xt, "")
    }
    ,
    "function" == typeof define && define.amd && define("jquery", [], function() {
        return S
    });
    var Vt = C.jQuery
      , Gt = C.$;
    return S.noConflict = function(e) {
        return C.$ === S && (C.$ = Gt),
        e && C.jQuery === S && (C.jQuery = Vt),
        S
    }
    ,
    "undefined" == typeof e && (C.jQuery = C.$ = S),
    S
});
;(function() {
    var method;
    var noop = function() {};
    var methods = ['assert', 'clear', 'count', 'debug', 'dir', 'dirxml', 'error', 'exception', 'group', 'groupCollapsed', 'groupEnd', 'info', 'log', 'markTimeline', 'profile', 'profileEnd', 'table', 'time', 'timeEnd', 'timeStamp', 'trace', 'warn'];
    var length = methods.length;
    var console = (window.console = window.console || {});
    while (length--) {
        method = methods[length];
        if (!console[method]) {
            console[method] = noop;
        }
    }
}());
;(function(f) {
    "use strict";
    "function" === typeof define && define.amd ? define(["jquery"], f) : "undefined" !== typeof module && module.exports ? module.exports = f(require("jquery")) : f(jQuery)
}
)(function($) {
    "use strict";
    function n(a) {
        return !a.nodeName || -1 !== $.inArray(a.nodeName.toLowerCase(), ["iframe", "#document", "html", "body"])
    }
    function h(a) {
        return $.isFunction(a) || $.isPlainObject(a) ? a : {
            top: a,
            left: a
        }
    }
    var p = $.scrollTo = function(a, d, b) {
        return $(window).scrollTo(a, d, b)
    }
    ;
    p.defaults = {
        axis: "xy",
        duration: 0,
        limit: !0
    };
    $.fn.scrollTo = function(a, d, b) {
        "object" === typeof d && (b = d,
        d = 0);
        "function" === typeof b && (b = {
            onAfter: b
        });
        "max" === a && (a = 9E9);
        b = $.extend({}, p.defaults, b);
        d = d || b.duration;
        var u = b.queue && 1 < b.axis.length;
        u && (d /= 2);
        b.offset = h(b.offset);
        b.over = h(b.over);
        return this.each(function() {
            function k(a) {
                var k = $.extend({}, b, {
                    queue: !0,
                    duration: d,
                    complete: a && function() {
                        a.call(q, e, b)
                    }
                });
                r.animate(f, k)
            }
            if (null !== a) {
                var l = n(this), q = l ? this.contentWindow || window : this, r = $(q), e = a, f = {}, t;
                switch (typeof e) {
                case "number":
                case "string":
                    if (/^([+-]=?)?\d+(\.\d+)?(px|%)?$/.test(e)) {
                        e = h(e);
                        break
                    }
                    e = l ? $(e) : $(e, q);
                case "object":
                    if (e.length === 0)
                        return;
                    if (e.is || e.style)
                        t = (e = $(e)).offset()
                }
                var v = $.isFunction(b.offset) && b.offset(q, e) || b.offset;
                $.each(b.axis.split(""), function(a, c) {
                    var d = "x" === c ? "Left" : "Top"
                      , m = d.toLowerCase()
                      , g = "scroll" + d
                      , h = r[g]()
                      , n = p.max(q, c);
                    t ? (f[g] = t[m] + (l ? 0 : h - r.offset()[m]),
                    b.margin && (f[g] -= parseInt(e.css("margin" + d), 10) || 0,
                    f[g] -= parseInt(e.css("border" + d + "Width"), 10) || 0),
                    f[g] += v[m] || 0,
                    b.over[m] && (f[g] += e["x" === c ? "width" : "height"]() * b.over[m])) : (d = e[m],
                    f[g] = d.slice && "%" === d.slice(-1) ? parseFloat(d) / 100 * n : d);
                    b.limit && /^\d+$/.test(f[g]) && (f[g] = 0 >= f[g] ? 0 : Math.min(f[g], n));
                    !a && 1 < b.axis.length && (h === f[g] ? f = {} : u && (k(b.onAfterFirst),
                    f = {}))
                });
                k(b.onAfter)
            }
        })
    }
    ;
    p.max = function(a, d) {
        var b = "x" === d ? "Width" : "Height"
          , h = "scroll" + b;
        if (!n(a))
            return a[h] - $(a)[b.toLowerCase()]();
        var b = "client" + b
          , k = a.ownerDocument || a.document
          , l = k.documentElement
          , k = k.body;
        return Math.max(l[h], k[h]) - Math.min(l[b], k[b])
    }
    ;
    $.Tween.propHooks.scrollLeft = $.Tween.propHooks.scrollTop = {
        get: function(a) {
            return $(a.elem)[a.prop]()
        },
        set: function(a) {
            var d = this.get(a);
            if (a.options.interrupt && a._last && a._last !== d)
                return $(a.elem).stop();
            var b = Math.round(a.now);
            d !== b && ($(a.elem)[a.prop](b),
            a._last = this.get(a))
        }
    };
    return p
});
jQuery.easing.jswing = jQuery.easing.swing;
jQuery.extend(jQuery.easing, {
    def: "easeOutQuad",
    swing: function(e, f, a, h, g) {
        return jQuery.easing[jQuery.easing.def](e, f, a, h, g)
    },
    easeInQuad: function(e, f, a, h, g) {
        return h * (f /= g) * f + a
    },
    easeOutQuad: function(e, f, a, h, g) {
        return -h * (f /= g) * (f - 2) + a
    },
    easeInOutQuad: function(e, f, a, h, g) {
        if ((f /= g / 2) < 1) {
            return h / 2 * f * f + a
        }
        return -h / 2 * ((--f) * (f - 2) - 1) + a
    },
    easeInCubic: function(e, f, a, h, g) {
        return h * (f /= g) * f * f + a
    },
    easeOutCubic: function(e, f, a, h, g) {
        return h * ((f = f / g - 1) * f * f + 1) + a
    },
    easeInOutCubic: function(e, f, a, h, g) {
        if ((f /= g / 2) < 1) {
            return h / 2 * f * f * f + a
        }
        return h / 2 * ((f -= 2) * f * f + 2) + a
    },
    easeInQuart: function(e, f, a, h, g) {
        return h * (f /= g) * f * f * f + a
    },
    easeOutQuart: function(e, f, a, h, g) {
        return -h * ((f = f / g - 1) * f * f * f - 1) + a
    },
    easeInOutQuart: function(e, f, a, h, g) {
        if ((f /= g / 2) < 1) {
            return h / 2 * f * f * f * f + a
        }
        return -h / 2 * ((f -= 2) * f * f * f - 2) + a
    },
    easeInQuint: function(e, f, a, h, g) {
        return h * (f /= g) * f * f * f * f + a
    },
    easeOutQuint: function(e, f, a, h, g) {
        return h * ((f = f / g - 1) * f * f * f * f + 1) + a
    },
    easeInOutQuint: function(e, f, a, h, g) {
        if ((f /= g / 2) < 1) {
            return h / 2 * f * f * f * f * f + a
        }
        return h / 2 * ((f -= 2) * f * f * f * f + 2) + a
    },
    easeInSine: function(e, f, a, h, g) {
        return -h * Math.cos(f / g * (Math.PI / 2)) + h + a
    },
    easeOutSine: function(e, f, a, h, g) {
        return h * Math.sin(f / g * (Math.PI / 2)) + a
    },
    easeInOutSine: function(e, f, a, h, g) {
        return -h / 2 * (Math.cos(Math.PI * f / g) - 1) + a
    },
    easeInExpo: function(e, f, a, h, g) {
        return (f == 0) ? a : h * Math.pow(2, 10 * (f / g - 1)) + a
    },
    easeOutExpo: function(e, f, a, h, g) {
        return (f == g) ? a + h : h * (-Math.pow(2, -10 * f / g) + 1) + a
    },
    easeInOutExpo: function(e, f, a, h, g) {
        if (f == 0) {
            return a
        }
        if (f == g) {
            return a + h
        }
        if ((f /= g / 2) < 1) {
            return h / 2 * Math.pow(2, 10 * (f - 1)) + a
        }
        return h / 2 * (-Math.pow(2, -10 * --f) + 2) + a
    },
    easeInCirc: function(e, f, a, h, g) {
        return -h * (Math.sqrt(1 - (f /= g) * f) - 1) + a
    },
    easeOutCirc: function(e, f, a, h, g) {
        return h * Math.sqrt(1 - (f = f / g - 1) * f) + a
    },
    easeInOutCirc: function(e, f, a, h, g) {
        if ((f /= g / 2) < 1) {
            return -h / 2 * (Math.sqrt(1 - f * f) - 1) + a
        }
        return h / 2 * (Math.sqrt(1 - (f -= 2) * f) + 1) + a
    },
    easeInElastic: function(f, h, e, l, k) {
        var i = 1.70158;
        var j = 0;
        var g = l;
        if (h == 0) {
            return e
        }
        if ((h /= k) == 1) {
            return e + l
        }
        if (!j) {
            j = k * 0.3
        }
        if (g < Math.abs(l)) {
            g = l;
            var i = j / 4
        } else {
            var i = j / (2 * Math.PI) * Math.asin(l / g)
        }
        return -(g * Math.pow(2, 10 * (h -= 1)) * Math.sin((h * k - i) * (2 * Math.PI) / j)) + e
    },
    easeOutElastic: function(f, h, e, l, k) {
        var i = 1.70158;
        var j = 0;
        var g = l;
        if (h == 0) {
            return e
        }
        if ((h /= k) == 1) {
            return e + l
        }
        if (!j) {
            j = k * 0.3
        }
        if (g < Math.abs(l)) {
            g = l;
            var i = j / 4
        } else {
            var i = j / (2 * Math.PI) * Math.asin(l / g)
        }
        return g * Math.pow(2, -10 * h) * Math.sin((h * k - i) * (2 * Math.PI) / j) + l + e
    },
    easeInOutElastic: function(f, h, e, l, k) {
        var i = 1.70158;
        var j = 0;
        var g = l;
        if (h == 0) {
            return e
        }
        if ((h /= k / 2) == 2) {
            return e + l
        }
        if (!j) {
            j = k * (0.3 * 1.5)
        }
        if (g < Math.abs(l)) {
            g = l;
            var i = j / 4
        } else {
            var i = j / (2 * Math.PI) * Math.asin(l / g)
        }
        if (h < 1) {
            return -0.5 * (g * Math.pow(2, 10 * (h -= 1)) * Math.sin((h * k - i) * (2 * Math.PI) / j)) + e
        }
        return g * Math.pow(2, -10 * (h -= 1)) * Math.sin((h * k - i) * (2 * Math.PI) / j) * 0.5 + l + e
    },
    easeInBack: function(e, f, a, i, h, g) {
        if (g == undefined) {
            g = 1.70158
        }
        return i * (f /= h) * f * ((g + 1) * f - g) + a
    },
    easeOutBack: function(e, f, a, i, h, g) {
        if (g == undefined) {
            g = 1.70158
        }
        return i * ((f = f / h - 1) * f * ((g + 1) * f + g) + 1) + a
    },
    easeInOutBack: function(e, f, a, i, h, g) {
        if (g == undefined) {
            g = 1.70158
        }
        if ((f /= h / 2) < 1) {
            return i / 2 * (f * f * (((g *= (1.525)) + 1) * f - g)) + a
        }
        return i / 2 * ((f -= 2) * f * (((g *= (1.525)) + 1) * f + g) + 2) + a
    },
    easeInBounce: function(e, f, a, h, g) {
        return h - jQuery.easing.easeOutBounce(e, g - f, 0, h, g) + a
    },
    easeOutBounce: function(e, f, a, h, g) {
        if ((f /= g) < (1 / 2.75)) {
            return h * (7.5625 * f * f) + a
        } else {
            if (f < (2 / 2.75)) {
                return h * (7.5625 * (f -= (1.5 / 2.75)) * f + 0.75) + a
            } else {
                if (f < (2.5 / 2.75)) {
                    return h * (7.5625 * (f -= (2.25 / 2.75)) * f + 0.9375) + a
                } else {
                    return h * (7.5625 * (f -= (2.625 / 2.75)) * f + 0.984375) + a
                }
            }
        }
    },
    easeInOutBounce: function(e, f, a, h, g) {
        if (f < g / 2) {
            return jQuery.easing.easeInBounce(e, f * 2, 0, h, g) * 0.5 + a
        }
        return jQuery.easing.easeOutBounce(e, f * 2 - g, 0, h, g) * 0.5 + h * 0.5 + a
    }
});
/*! Copyright (c) 2006 Brandon Aaron (brandon.aaron@gmail.com || http://brandonaaron.net)
 * Dual licensed under the MIT (http://www.opensource.org/licenses/mit-license.php) 
 * and GPL (http://www.opensource.org/licenses/gpl-license.php) licenses.
 */
(function($) {
    var div;
    $.fn.outerHTML = function() {
        var elem = this[0], tmp;
        return !elem ? null : typeof (tmp = elem.outerHTML) === 'string' ? tmp : (div = div || $('<div/>')).html(this.eq(0).clone()).html();
    }
    ;
}
)(jQuery);
(function($) {
    var a = $(window);
    $.fn.viewportOffset = function() {
        var b = $(this).offset();
        return {
            left: b.left - a.scrollLeft(),
            top: b.top - a.scrollTop()
        }
    }
}
)(jQuery);
/*!
 * JavaScript Cookie v2.0.3
 * https://github.com/js-cookie/js-cookie
 *
 * Copyright 2006, 2015 Klaus Hartl & Fagner Brack
 * Released under the MIT license
 */
(function(factory) {
    if (typeof define === 'function' && define.amd) {
        define(factory);
    } else if (typeof exports === 'object') {
        module.exports = factory();
    } else {
        var _OldCookies = window.Cookies;
        var api = window.Cookies = factory();
        api.noConflict = function() {
            window.Cookies = _OldCookies;
            return api;
        }
        ;
    }
}(function() {
    function extend() {
        var i = 0;
        var result = {};
        for (; i < arguments.length; i++) {
            var attributes = arguments[i];
            for (var key in attributes) {
                result[key] = attributes[key];
            }
        }
        return result;
    }
    function init(converter) {
        function api(key, value, attributes) {
            var result;
            if (arguments.length > 1) {
                attributes = extend({
                    path: '/'
                }, api.defaults, attributes);
                if (typeof attributes.expires === 'number') {
                    var expires = new Date();
                    expires.setMilliseconds(expires.getMilliseconds() + attributes.expires * 864e+5);
                    attributes.expires = expires;
                }
                try {
                    result = JSON.stringify(value);
                    if (/^[\{\[]/.test(result)) {
                        value = result;
                    }
                } catch (e) {}
                value = encodeURIComponent(String(value));
                value = value.replace(/%(23|24|26|2B|3A|3C|3E|3D|2F|3F|40|5B|5D|5E|60|7B|7D|7C)/g, decodeURIComponent);
                key = encodeURIComponent(String(key));
                key = key.replace(/%(23|24|26|2B|5E|60|7C)/g, decodeURIComponent);
                key = key.replace(/[\(\)]/g, escape);
                return (document.cookie = [key, '=', value, attributes.expires && '; expires=' + attributes.expires.toUTCString(), attributes.path && '; path=' + attributes.path, attributes.domain && '; domain=' + attributes.domain, attributes.secure ? '; secure' : ''].join(''));
            }
            if (!key) {
                result = {};
            }
            var cookies = document.cookie ? document.cookie.split('; ') : [];
            var rdecode = /(%[0-9A-Z]{2})+/g;
            var i = 0;
            for (; i < cookies.length; i++) {
                var parts = cookies[i].split('=');
                var name = parts[0].replace(rdecode, decodeURIComponent);
                var cookie = parts.slice(1).join('=');
                if (cookie.charAt(0) === '"') {
                    cookie = cookie.slice(1, -1);
                }
                try {
                    cookie = converter && converter(cookie, name) || cookie.replace(rdecode, decodeURIComponent);
                    if (this.json) {
                        try {
                            cookie = JSON.parse(cookie);
                        } catch (e) {}
                    }
                    if (key === name) {
                        result = cookie;
                        break;
                    }
                    if (!key) {
                        result[name] = cookie;
                    }
                } catch (e) {}
            }
            return result;
        }
        api.get = api.set = api;
        api.getJSON = function() {
            return api.apply({
                json: true
            }, [].slice.call(arguments));
        }
        ;
        api.defaults = {};
        api.remove = function(key, attributes) {
            api(key, '', extend(attributes, {
                expires: -1
            }));
        }
        ;
        api.withConverter = init;
        return api;
    }
    return init();
}));
!function(factory) {
    "function" == typeof define && define.amd ? define(["jquery"], factory) : "object" == typeof exports ? module.exports = factory(require("jquery")) : factory(jQuery)
}(function($) {
    var dispatch = $.event.dispatch || $.event.handle
      , special = $.event.special
      , uid1 = "D" + +new Date
      , uid2 = "D" + (+new Date + 1);
    special.scrollstart = {
        setup: function(data) {
            var timer, _data = $.extend({
                latency: special.scrollstop.latency
            }, data), handler = function(evt) {
                var _self = this
                  , _args = arguments;
                timer ? clearTimeout(timer) : (evt.type = "scrollstart",
                dispatch.apply(_self, _args)),
                timer = setTimeout(function() {
                    timer = null
                }, _data.latency)
            };
            $(this).bind("scroll", handler).data(uid1, handler)
        },
        teardown: function() {
            $(this).unbind("scroll", $(this).data(uid1))
        }
    },
    special.scrollstop = {
        latency: 250,
        setup: function(data) {
            var timer, _data = $.extend({
                latency: special.scrollstop.latency
            }, data), handler = function(evt) {
                var _self = this
                  , _args = arguments;
                timer && clearTimeout(timer),
                timer = setTimeout(function() {
                    timer = null,
                    evt.type = "scrollstop",
                    dispatch.apply(_self, _args)
                }, _data.latency)
            };
            $(this).bind("scroll", handler).data(uid2, handler)
        },
        teardown: function() {
            $(this).unbind("scroll", $(this).data(uid2))
        }
    }
});
(function(b, c) {
    var $ = b.jQuery || b.Cowboy || (b.Cowboy = {}), a;
    $.throttle = a = function(e, f, j, i) {
        var h, d = 0;
        if (typeof f !== "boolean") {
            i = j;
            j = f;
            f = c
        }
        function g() {
            var o = this
              , m = +new Date() - d
              , n = arguments;
            function l() {
                d = +new Date();
                j.apply(o, n)
            }
            function k() {
                h = c
            }
            if (i && !h) {
                l()
            }
            h && clearTimeout(h);
            if (i === c && m > e) {
                l()
            } else {
                if (f !== true) {
                    h = setTimeout(i ? k : l, i === c ? e - m : e)
                }
            }
        }
        if ($.guid) {
            g.guid = j.guid = j.guid || $.guid++
        }
        return g
    }
    ;
    $.debounce = function(d, e, f) {
        return f === c ? a(d, e, false) : a(d, f, e !== false)
    }
}
)(this);
jQuery.fn.redraw = function() {
    return jQuery(this).each(function() {
        var redraw = this.offsetHeight;
    });
}
;
/*!
 * Bez @VERSION
 * http://github.com/rdallasgray/bez
 *
 * A plugin to convert CSS3 cubic-bezier co-ordinates to jQuery-compatible easing functions
 *
 * With thanks to Nikolay Nemshilov for clarification on the cubic-bezier maths
 * See http://st-on-it.blogspot.com/2011/05/calculating-cubic-bezier-function.html
 *
 * Copyright @YEAR Robert Dallas Gray. All rights reserved.
 * Provided under the FreeBSD license: https://github.com/rdallasgray/bez/blob/master/LICENSE.txt
 */
(function(factory) {
    if (typeof exports === "object") {
        factory(require("jquery"));
    } else if (typeof define === "function" && define.amd) {
        define(["jquery"], factory);
    } else {
        factory(jQuery);
    }
}(function($) {
    $.extend({
        bez: function(encodedFuncName, coOrdArray) {
            if ($.isArray(encodedFuncName)) {
                coOrdArray = encodedFuncName;
                encodedFuncName = 'bez_' + coOrdArray.join('_').replace(/\./g, 'p');
            }
            if (typeof $.easing[encodedFuncName] !== "function") {
                var polyBez = function(p1, p2) {
                    var A = [null, null]
                      , B = [null, null]
                      , C = [null, null]
                      , bezCoOrd = function(t, ax) {
                        C[ax] = 3 * p1[ax],
                        B[ax] = 3 * (p2[ax] - p1[ax]) - C[ax],
                        A[ax] = 1 - C[ax] - B[ax];
                        return t * (C[ax] + t * (B[ax] + t * A[ax]));
                    }
                      , xDeriv = function(t) {
                        return C[0] + t * (2 * B[0] + 3 * A[0] * t);
                    }
                      , xForT = function(t) {
                        var x = t, i = 0, z;
                        while (++i < 14) {
                            z = bezCoOrd(x, 0) - t;
                            if (Math.abs(z) < 1e-3)
                                break;
                            x -= z / xDeriv(x);
                        }
                        return x;
                    };
                    return function(t) {
                        return bezCoOrd(xForT(t), 1);
                    }
                };
                $.easing[encodedFuncName] = function(x, t, b, c, d) {
                    return c * polyBez([coOrdArray[0], coOrdArray[1]], [coOrdArray[2], coOrdArray[3]])(t / d) + b;
                }
            }
            return encodedFuncName;
        }
    });
}));
!function(e, n) {
    "object" == typeof exports && "undefined" != typeof module ? n(require("jquery")) : "function" == typeof define && define.amd ? define(["jquery"], n) : n(e.jQuery)
}(this, function(e) {
    "use strict";
    function n(n) {
        var t = this;
        if (1 === arguments.length && "function" == typeof n && (n = [n]),
        !(n instanceof Array))
            throw new SyntaxError("isInViewport: Argument(s) passed to .do/.run should be a function or an array of functions");
        return n.forEach(function(n) {
            "function" != typeof n ? (console.warn("isInViewport: Argument(s) passed to .do/.run should be a function or an array of functions"),
            console.warn("isInViewport: Ignoring non-function values in array and moving on")) : [].slice.call(t).forEach(function(t) {
                return n.call(e(t))
            })
        }),
        this
    }
    function t(n) {
        var t = e("<div></div>").css({
            width: "100%"
        });
        n.append(t);
        var o = n.width() - t.width();
        return t.remove(),
        o
    }
    function o(n, r) {
        var i = n.getBoundingClientRect()
          , a = i.top
          , u = i.bottom
          , c = i.left
          , f = i.right
          , s = e.extend({
            tolerance: 0,
            viewport: window
        }, r)
          , d = !1
          , l = s.viewport.jquery ? s.viewport : e(s.viewport);
        l.length || (console.warn("isInViewport: The viewport selector you have provided matches no element on page."),
        console.warn("isInViewport: Defaulting to viewport as window"),
        l = e(window));
        var p = l.height()
          , w = l.width()
          , h = l[0].toString();
        if (l[0] !== window && "[object Window]" !== h && "[object DOMWindow]" !== h) {
            var v = l[0].getBoundingClientRect();
            a -= v.top,
            u -= v.top,
            c -= v.left,
            f -= v.left,
            o.scrollBarWidth = o.scrollBarWidth || t(l),
            w -= o.scrollBarWidth
        }
        return s.tolerance = ~~Math.round(parseFloat(s.tolerance)),
        s.tolerance < 0 && (s.tolerance = p + s.tolerance),
        f <= 0 || c >= w ? d : d = s.tolerance ? a <= s.tolerance && u >= s.tolerance : u > 0 && a <= p
    }
    function r(n) {
        if (n) {
            var t = n.split(",");
            return 1 === t.length && isNaN(t[0]) && (t[1] = t[0],
            t[0] = void 0),
            {
                tolerance: t[0] ? t[0].trim() : void 0,
                viewport: t[1] ? e(t[1].trim()) : void 0
            }
        }
        return {}
    }
    e = e && e.hasOwnProperty("default") ? e.default : e,
    e.extend(e.expr.pseudos || e.expr[":"], {
        "in-viewport": e.expr.createPseudo ? e.expr.createPseudo(function(e) {
            return function(n) {
                return o(n, r(e))
            }
        }) : function(e, n, t) {
            return o(e, r(t[3]))
        }
    }),
    e.fn.isInViewport = function(e) {
        return this.filter(function(n, t) {
            return o(t, e)
        })
    }
    ,
    e.fn.run = n
});
;/*
* onScreen 0.0.0
* Checks if matched elements are inside the viewport.
* Built on Mon Mar 09 2015 12:00:07
*
* Copyright 2015 Silvestre Herrera <silvestre.herrera@gmail.com> and contributors, Licensed under the MIT license:
* http://www.opensource.org/licenses/mit-license.php
*
* You can find a list of contributors at:
* https://github.com/silvestreh/onScreen/graphs/contributors
*/

!function(a) {
    a.fn.onScreen = function(b) {
        var c = {
            container: window,
            direction: "vertical",
            toggleClass: null,
            doIn: null,
            doOut: null,
            tolerance: 0,
            throttle: null,
            lazyAttr: null,
            lazyPlaceholder: "data:image/gif;base64,R0lGODlhEAAFAIAAAP///////yH/C05FVFNDQVBFMi4wAwEAAAAh+QQJCQAAACwAAAAAEAAFAAACCIyPqcvtD00BACH5BAkJAAIALAAAAAAQAAUAgfT29Pz6/P///wAAAAIQTGCiywKPmjxUNhjtMlWrAgAh+QQJCQAFACwAAAAAEAAFAIK8urzc2tzEwsS8vrzc3tz///8AAAAAAAADFEiyUf6wCEBHvLPemIHdTzCMDegkACH5BAkJAAYALAAAAAAQAAUAgoSChLS2tIyKjLy+vIyOjMTCxP///wAAAAMUWCQ09jAaAiqQmFosdeXRUAkBCCUAIfkECQkACAAsAAAAABAABQCDvLq83N7c3Nrc9Pb0xMLE/P78vL68/Pr8////AAAAAAAAAAAAAAAAAAAAAAAAAAAABCEwkCnKGbegvQn4RjGMx8F1HxBi5Il4oEiap2DcVYlpZwQAIfkECQkACAAsAAAAABAABQCDvLq85OLkxMLE9Pb0vL685ObkxMbE/Pr8////AAAAAAAAAAAAAAAAAAAAAAAAAAAABCDwnCGHEcIMxPn4VAGMQNBx0zQEZHkiYNiap5RaBKG9EQAh+QQJCQAJACwAAAAAEAAFAIOEgoTMysyMjozs6uyUlpSMiozMzsyUkpTs7uz///8AAAAAAAAAAAAAAAAAAAAAAAAEGTBJiYgoBM09DfhAwHEeKI4dGKLTIHzCwEUAIfkECQkACAAsAAAAABAABQCDvLq85OLkxMLE9Pb0vL685ObkxMbE/Pr8////AAAAAAAAAAAAAAAAAAAAAAAAAAAABCAQSTmMEGaco8+UBSACwWBqHxKOJYd+q1iaXFoRRMbtEQAh+QQJCQAIACwAAAAAEAAFAIO8urzc3tzc2tz09vTEwsT8/vy8vrz8+vz///8AAAAAAAAAAAAAAAAAAAAAAAAAAAAEIhBJWc6wJZAtJh3gcRBAaXiIZV2kiRbgNZbA6VXiUAhGL0QAIfkECQkABgAsAAAAABAABQCChIKEtLa0jIqMvL68jI6MxMLE////AAAAAxRoumxFgoxGCbiANos145e3DJcQJAAh+QQJCQAFACwAAAAAEAAFAIK8urzc2tzEwsS8vrzc3tz///8AAAAAAAADFFi6XCQwtCmAHbPVm9kGWKcEQxkkACH5BAkJAAIALAAAAAAQAAUAgfT29Pz6/P///wAAAAIRlI8SAZsPYnuJMUCRnNksWwAAOw==",
            debug: !1
        };
        return "remove" !== b && a.extend(c, b),
        "check" !== b && a.extend(c, b),
        this.each(function() {
            function d() {
                a(l).off("scroll.onScreen resize.onScreen"),
                a(window).off("resize.onScreen")
            }
            function e() {
                return z ? v < r - c.tolerance && m < v + t - c.tolerance : v < p - c.tolerance && v > -t + c.tolerance
            }
            function f() {
                return z ? v + (t - c.tolerance) < m || v > r - c.tolerance : v > p - c.tolerance || -t + c.tolerance > v
            }
            function g() {
                return z ? w < s - c.tolerance && n < w + u - c.tolerance : w < q - c.tolerance && w > -u + c.tolerance
            }
            function h() {
                return z ? w + (u - c.tolerance) < n || w > s - c.tolerance : w > q - c.tolerance || -u + c.tolerance > w
            }
            function i() {
                return x ? !1 : "horizontal" === c.direction ? g() : e()
            }
            function j() {
                return x ? "horizontal" === c.direction ? h() : f() : !1
            }
            function k(a, b, c) {
                var d, e, f;
                return function() {
                    e = arguments,
                    f = !0,
                    c = c || this,
                    d || !function() {
                        f ? (a.apply(c, e),
                        f = !1,
                        d = setTimeout(arguments.callee, b)) : d = null
                    }()
                }
            }
            var l = this;
            if ("remove" === b)
                return void d();
            var m, n, o, p, q, r, s, t, u, v, w, x = !1, y = a(this), z = a.isWindow(c.container), A = function() {
                if (z || "static" !== a(c.container).css("position") || a(c.container).css("position", "relative"),
                o = a(c.container),
                p = o.height(),
                q = o.width(),
                r = o.scrollTop() + p,
                s = o.scrollLeft() + q,
                t = y.outerHeight(!0),
                u = y.outerWidth(!0),
                z) {
                    var d = y.offset();
                    v = d.top,
                    w = d.left
                } else {
                    var e = y.position();
                    v = e.top,
                    w = e.left
                }
                if (m = o.scrollTop(),
                n = o.scrollLeft(),
                c.debug,
                i()) {
                    if (c.toggleClass && y.addClass(c.toggleClass),
                    a.isFunction(c.doIn) && c.doIn.call(y[0]),
                    c.lazyAttr && "IMG" === y.prop("tagName")) {
                        var f = y.attr(c.lazyAttr);
                        f !== y.prop("src") && (y.css({
                            background: "url(" + c.lazyPlaceholder + ") 50% 50% no-repeat",
                            minHeight: "5px",
                            minWidth: "16px"
                        }),
                        y.prop("src", f).load(function() {
                            a(this).css({
                                background: "none"
                            })
                        }))
                    }
                    x = !0
                } else
                    j() && (c.toggleClass && y.removeClass(c.toggleClass),
                    a.isFunction(c.doOut) && c.doOut.call(y[0]),
                    x = !1);
                return "check" === b ? x : void 0
            };
            window.location.hash ? k(A, 50) : A(),
            c.throttle && (A = k(A, c.throttle)),
            a(c.container).on("scroll.onScreen resize.onScreen", A),
            z || a(window).on("resize.onScreen", A),
            "object" == typeof module && module && "object" == typeof module.exports ? module.exports = jQuery : "function" == typeof define && define.amd && define("jquery-onscreen", [], function() {
                return jQuery
            })
        })
    }
}(jQuery);
;!function(t) {
    if ("object" == typeof exports && "undefined" != typeof module)
        module.exports = t();
    else if ("function" == typeof define && define.amd)
        define([], t);
    else {
        ("undefined" != typeof window ? window : "undefined" != typeof global ? global : "undefined" != typeof self ? self : this).basicScroll = t()
    }
}((function() {
    return function t(n, o, e) {
        function r(i, c) {
            if (!o[i]) {
                if (!n[i]) {
                    var f = "function" == typeof require && require;
                    if (!c && f)
                        return f(i, !0);
                    if (u)
                        return u(i, !0);
                    var a = new Error("Cannot find module '" + i + "'");
                    throw a.code = "MODULE_NOT_FOUND",
                    a
                }
                var s = o[i] = {
                    exports: {}
                };
                n[i][0].call(s.exports, (function(t) {
                    return r(n[i][1][t] || t)
                }
                ), s, s.exports, t, n, o, e)
            }
            return o[i].exports
        }
        for (var u = "function" == typeof require && require, i = 0; i < e.length; i++)
            r(e[i]);
        return r
    }({
        1: [function(t, n, o) {
            n.exports = function(t) {
                var n = 2.5949095;
                return (t *= 2) < 1 ? t * t * ((n + 1) * t - n) * .5 : .5 * ((t -= 2) * t * ((n + 1) * t + n) + 2)
            }
        }
        , {}],
        2: [function(t, n, o) {
            n.exports = function(t) {
                var n = 1.70158;
                return t * t * ((n + 1) * t - n)
            }
        }
        , {}],
        3: [function(t, n, o) {
            n.exports = function(t) {
                var n = 1.70158;
                return --t * t * ((n + 1) * t + n) + 1
            }
        }
        , {}],
        4: [function(t, n, o) {
            var e = t("./bounce-out");
            n.exports = function(t) {
                return t < .5 ? .5 * (1 - e(1 - 2 * t)) : .5 * e(2 * t - 1) + .5
            }
        }
        , {
            "./bounce-out": 6
        }],
        5: [function(t, n, o) {
            var e = t("./bounce-out");
            n.exports = function(t) {
                return 1 - e(1 - t)
            }
        }
        , {
            "./bounce-out": 6
        }],
        6: [function(t, n, o) {
            n.exports = function(t) {
                var n = t * t;
                return t < 4 / 11 ? 7.5625 * n : t < 8 / 11 ? 9.075 * n - 9.9 * t + 3.4 : t < .9 ? 4356 / 361 * n - 35442 / 1805 * t + 16061 / 1805 : 10.8 * t * t - 20.52 * t + 10.72
            }
        }
        , {}],
        7: [function(t, n, o) {
            n.exports = function(t) {
                return (t *= 2) < 1 ? -.5 * (Math.sqrt(1 - t * t) - 1) : .5 * (Math.sqrt(1 - (t -= 2) * t) + 1)
            }
        }
        , {}],
        8: [function(t, n, o) {
            n.exports = function(t) {
                return 1 - Math.sqrt(1 - t * t)
            }
        }
        , {}],
        9: [function(t, n, o) {
            n.exports = function(t) {
                return Math.sqrt(1 - --t * t)
            }
        }
        , {}],
        10: [function(t, n, o) {
            n.exports = function(t) {
                return t < .5 ? 4 * t * t * t : .5 * Math.pow(2 * t - 2, 3) + 1
            }
        }
        , {}],
        11: [function(t, n, o) {
            n.exports = function(t) {
                return t * t * t
            }
        }
        , {}],
        12: [function(t, n, o) {
            n.exports = function(t) {
                var n = t - 1;
                return n * n * n + 1
            }
        }
        , {}],
        13: [function(t, n, o) {
            n.exports = function(t) {
                return t < .5 ? .5 * Math.sin(13 * Math.PI / 2 * 2 * t) * Math.pow(2, 10 * (2 * t - 1)) : .5 * Math.sin(-13 * Math.PI / 2 * (2 * t - 1 + 1)) * Math.pow(2, -10 * (2 * t - 1)) + 1
            }
        }
        , {}],
        14: [function(t, n, o) {
            n.exports = function(t) {
                return Math.sin(13 * t * Math.PI / 2) * Math.pow(2, 10 * (t - 1))
            }
        }
        , {}],
        15: [function(t, n, o) {
            n.exports = function(t) {
                return Math.sin(-13 * (t + 1) * Math.PI / 2) * Math.pow(2, -10 * t) + 1
            }
        }
        , {}],
        16: [function(t, n, o) {
            n.exports = function(t) {
                return 0 === t || 1 === t ? t : t < .5 ? .5 * Math.pow(2, 20 * t - 10) : -.5 * Math.pow(2, 10 - 20 * t) + 1
            }
        }
        , {}],
        17: [function(t, n, o) {
            n.exports = function(t) {
                return 0 === t ? t : Math.pow(2, 10 * (t - 1))
            }
        }
        , {}],
        18: [function(t, n, o) {
            n.exports = function(t) {
                return 1 === t ? t : 1 - Math.pow(2, -10 * t)
            }
        }
        , {}],
        19: [function(t, n, o) {
            n.exports = {
                backInOut: t("./back-in-out"),
                backIn: t("./back-in"),
                backOut: t("./back-out"),
                bounceInOut: t("./bounce-in-out"),
                bounceIn: t("./bounce-in"),
                bounceOut: t("./bounce-out"),
                circInOut: t("./circ-in-out"),
                circIn: t("./circ-in"),
                circOut: t("./circ-out"),
                cubicInOut: t("./cubic-in-out"),
                cubicIn: t("./cubic-in"),
                cubicOut: t("./cubic-out"),
                elasticInOut: t("./elastic-in-out"),
                elasticIn: t("./elastic-in"),
                elasticOut: t("./elastic-out"),
                expoInOut: t("./expo-in-out"),
                expoIn: t("./expo-in"),
                expoOut: t("./expo-out"),
                linear: t("./linear"),
                quadInOut: t("./quad-in-out"),
                quadIn: t("./quad-in"),
                quadOut: t("./quad-out"),
                quartInOut: t("./quart-in-out"),
                quartIn: t("./quart-in"),
                quartOut: t("./quart-out"),
                quintInOut: t("./quint-in-out"),
                quintIn: t("./quint-in"),
                quintOut: t("./quint-out"),
                sineInOut: t("./sine-in-out"),
                sineIn: t("./sine-in"),
                sineOut: t("./sine-out")
            }
        }
        , {
            "./back-in": 2,
            "./back-in-out": 1,
            "./back-out": 3,
            "./bounce-in": 5,
            "./bounce-in-out": 4,
            "./bounce-out": 6,
            "./circ-in": 8,
            "./circ-in-out": 7,
            "./circ-out": 9,
            "./cubic-in": 11,
            "./cubic-in-out": 10,
            "./cubic-out": 12,
            "./elastic-in": 14,
            "./elastic-in-out": 13,
            "./elastic-out": 15,
            "./expo-in": 17,
            "./expo-in-out": 16,
            "./expo-out": 18,
            "./linear": 20,
            "./quad-in": 22,
            "./quad-in-out": 21,
            "./quad-out": 23,
            "./quart-in": 25,
            "./quart-in-out": 24,
            "./quart-out": 26,
            "./quint-in": 28,
            "./quint-in-out": 27,
            "./quint-out": 29,
            "./sine-in": 31,
            "./sine-in-out": 30,
            "./sine-out": 32
        }],
        20: [function(t, n, o) {
            n.exports = function(t) {
                return t
            }
        }
        , {}],
        21: [function(t, n, o) {
            n.exports = function(t) {
                return (t /= .5) < 1 ? .5 * t * t : -.5 * (--t * (t - 2) - 1)
            }
        }
        , {}],
        22: [function(t, n, o) {
            n.exports = function(t) {
                return t * t
            }
        }
        , {}],
        23: [function(t, n, o) {
            n.exports = function(t) {
                return -t * (t - 2)
            }
        }
        , {}],
        24: [function(t, n, o) {
            n.exports = function(t) {
                return t < .5 ? 8 * Math.pow(t, 4) : -8 * Math.pow(t - 1, 4) + 1
            }
        }
        , {}],
        25: [function(t, n, o) {
            n.exports = function(t) {
                return Math.pow(t, 4)
            }
        }
        , {}],
        26: [function(t, n, o) {
            n.exports = function(t) {
                return Math.pow(t - 1, 3) * (1 - t) + 1
            }
        }
        , {}],
        27: [function(t, n, o) {
            n.exports = function(t) {
                return (t *= 2) < 1 ? .5 * t * t * t * t * t : .5 * ((t -= 2) * t * t * t * t + 2)
            }
        }
        , {}],
        28: [function(t, n, o) {
            n.exports = function(t) {
                return t * t * t * t * t
            }
        }
        , {}],
        29: [function(t, n, o) {
            n.exports = function(t) {
                return --t * t * t * t * t + 1
            }
        }
        , {}],
        30: [function(t, n, o) {
            n.exports = function(t) {
                return -.5 * (Math.cos(Math.PI * t) - 1)
            }
        }
        , {}],
        31: [function(t, n, o) {
            n.exports = function(t) {
                var n = Math.cos(t * Math.PI * .5);
                return Math.abs(n) < 1e-14 ? 1 : 1 - n
            }
        }
        , {}],
        32: [function(t, n, o) {
            n.exports = function(t) {
                return Math.sin(t * Math.PI / 2)
            }
        }
        , {}],
        33: [function(t, n, o) {
            n.exports = function(t, n) {
                n || (n = [0, ""]),
                t = String(t);
                var o = parseFloat(t, 10);
                return n[0] = o,
                n[1] = t.match(/[\d.\-\+]*\s*(.*)/)[1] || "",
                n
            }
        }
        , {}],
        34: [function(t, n, o) {
            "use strict";
            Object.defineProperty(o, "__esModule", {
                value: !0
            }),
            o.create = void 0;
            var e = u(t("parse-unit"))
              , r = u(t("eases"));
            function u(t) {
                return t && t.__esModule ? t : {
                    default: t
                }
            }
            function i(t) {
                return (i = "function" == typeof Symbol && "symbol" == typeof Symbol.iterator ? function(t) {
                    return typeof t
                }
                : function(t) {
                    return t && "function" == typeof Symbol && t.constructor === Symbol && t !== Symbol.prototype ? "symbol" : typeof t
                }
                )(t)
            }
            var c, f, a, s = [], p = "undefined" != typeof window, l = function() {
                return (document.scrollingElement || document.documentElement).scrollTop
            }, d = function() {
                return window.innerHeight || window.outerHeight
            }, m = function(t) {
                return !1 === isNaN((0,
                e.default)(t)[0])
            }, b = function(t) {
                var n = (0,
                e.default)(t);
                return {
                    value: n[0],
                    unit: n[1]
                }
            }, h = function(t) {
                return null !== String(t).match(/^[a-z]+-[a-z]+$/)
            }, w = function(t, n) {
                return !0 === t ? n.elem : t instanceof HTMLElement == !0 ? n.direct : n.global
            }, y = function(t, n) {
                var o = arguments.length > 2 && void 0 !== arguments[2] ? arguments[2] : l()
                  , e = arguments.length > 3 && void 0 !== arguments[3] ? arguments[3] : d()
                  , r = n.getBoundingClientRect()
                  , u = t.match(/^[a-z]+/)[0]
                  , i = t.match(/[a-z]+$/)[0]
                  , c = 0;
                return "top" === i && (c -= 0),
                "middle" === i && (c -= e / 2),
                "bottom" === i && (c -= e),
                "top" === u && (c += r.top + o),
                "middle" === u && (c += r.top + o + r.height / 2),
                "bottom" === u && (c += r.top + o + r.height),
                "".concat(c, "px")
            }, v = function(t) {
                var n = arguments.length > 1 && void 0 !== arguments[1] ? arguments[1] : l()
                  , o = t.getData()
                  , e = o.to.value - o.from.value
                  , r = n - o.from.value
                  , u = r / (e / 100)
                  , i = Math.min(Math.max(u, 0), 100)
                  , c = w(o.direct, {
                    global: document.documentElement,
                    elem: o.elem,
                    direct: o.direct
                })
                  , f = Object.keys(o.props).reduce((function(t, n) {
                    var e = o.props[n]
                      , r = e.from.unit || e.to.unit
                      , u = e.from.value - e.to.value
                      , c = e.timing(i / 100)
                      , f = e.from.value - u * c
                      , a = Math.round(1e4 * f) / 1e4;
                    return t[n] = a + r,
                    t
                }
                ), {})
                  , a = u >= 0 && u <= 100
                  , s = u < 0 || u > 100;
                return !0 === a && o.inside(t, u, f),
                !0 === s && o.outside(t, u, f),
                {
                    elem: c,
                    props: f
                }
            }, x = function(t, n) {
                Object.keys(n).forEach((function(o) {
                    return function(t, n) {
                        t.style.setProperty(n.key, n.value)
                    }(t, {
                        key: o,
                        value: n[o]
                    })
                }
                ))
            };
            o.create = function(t) {
                var n = null
                  , o = !1
                  , e = {
                    isActive: function() {
                        return o
                    },
                    getData: function() {
                        return n
                    },
                    calculate: function() {
                        n = function() {
                            var t = arguments.length > 0 && void 0 !== arguments[0] ? arguments[0] : {};
                            if (null == (t = Object.assign({}, t)).inside && (t.inside = function() {}
                            ),
                            null == t.outside && (t.outside = function() {}
                            ),
                            null == t.direct && (t.direct = !1),
                            null == t.track && (t.track = !0),
                            null == t.props && (t.props = {}),
                            null == t.from)
                                throw new Error("Missing property `from`");
                            if (null == t.to)
                                throw new Error("Missing property `to`");
                            if ("function" != typeof t.inside)
                                throw new Error("Property `inside` must be undefined or a function");
                            if ("function" != typeof t.outside)
                                throw new Error("Property `outside` must be undefined or a function");
                            if ("boolean" != typeof t.direct && t.direct instanceof HTMLElement == 0)
                                throw new Error("Property `direct` must be undefined, a boolean or a DOM element/node");
                            if (!0 === t.direct && null == t.elem)
                                throw new Error("Property `elem` is required when `direct` is true");
                            if ("boolean" != typeof t.track)
                                throw new Error("Property `track` must be undefined or a boolean");
                            if ("object" !== i(t.props))
                                throw new Error("Property `props` must be undefined or an object");
                            if (null == t.elem) {
                                if (!1 === m(t.from))
                                    throw new Error("Property `from` must be a absolute value when no `elem` has been provided");
                                if (!1 === m(t.to))
                                    throw new Error("Property `to` must be a absolute value when no `elem` has been provided")
                            } else
                                !0 === h(t.from) && (t.from = y(t.from, t.elem)),
                                !0 === h(t.to) && (t.to = y(t.to, t.elem));
                            return t.from = b(t.from),
                            t.to = b(t.to),
                            t.props = Object.keys(t.props).reduce((function(n, o) {
                                var e = Object.assign({}, t.props[o]);
                                if (!1 === m(e.from))
                                    throw new Error("Property `from` of prop must be a absolute value");
                                if (!1 === m(e.to))
                                    throw new Error("Property `from` of prop must be a absolute value");
                                if (e.from = b(e.from),
                                e.to = b(e.to),
                                null == e.timing && (e.timing = r.default.linear),
                                "string" != typeof e.timing && "function" != typeof e.timing)
                                    throw new Error("Property `timing` of prop must be undefined, a string or a function");
                                if ("string" == typeof e.timing && null == r.default[e.timing])
                                    throw new Error("Unknown timing for property `timing` of prop");
                                return "string" == typeof e.timing && (e.timing = r.default[e.timing]),
                                n[o] = e,
                                n
                            }
                            ), {}),
                            t
                        }(t)
                    },
                    update: function() {
                        var t = v(e)
                          , n = t.elem
                          , o = t.props;
                        return x(n, o),
                        o
                    },
                    start: function() {
                        o = !0
                    },
                    stop: function() {
                        o = !1
                    },
                    destroy: function() {
                        s[u] = void 0
                    }
                }
                  , u = s.push(e) - 1;
                return e.calculate(),
                e
            }
            ,
            !0 === p ? (!function t(n, o) {
                var e = function() {
                    requestAnimationFrame((function() {
                        return t(n, o)
                    }
                    ))
                }
                  , r = function(t) {
                    return t.filter((function(t) {
                        return null != t && t.isActive()
                    }
                    ))
                }(s);
                if (0 === r.length)
                    return e();
                var u = l();
                if (o === u)
                    return e();
                o = u,
                r.map((function(t) {
                    return v(t, u)
                }
                )).forEach((function(t) {
                    var n = t.elem
                      , o = t.props;
                    return x(n, o)
                }
                )),
                e()
            }(),
            window.addEventListener("resize", (c = function() {
                (function(t) {
                    return t.filter((function(t) {
                        return null != t && t.getData().track
                    }
                    ))
                }
                )(s).forEach((function(t) {
                    t.calculate(),
                    t.update()
                }
                ))
            }
            ,
            f = 50,
            a = null,
            function() {
                for (var t = arguments.length, n = new Array(t), o = 0; o < t; o++)
                    n[o] = arguments[o];
                clearTimeout(a),
                a = setTimeout((function() {
                    return c.apply(void 0, n)
                }
                ), f)
            }
            ))) : console.warn("basicScroll is not executing because you are using it in an environment without a `window` object")
        }
        , {
            eases: 19,
            "parse-unit": 33
        }]
    }, {}, [34])(34)
}
));
;function At(n, t) {
    for (var i = 0; i < t.length; i++) {
        var r = t[i];
        r.enumerable = r.enumerable || !1,
        r.configurable = !0,
        "value"in r && (r.writable = !0),
        Object.defineProperty(n, r.key, r)
    }
}
/*!
 * Splide.js
 * Version  : 3.6.9
 * License  : MIT
 * Copyright: 2021 Naotoshi Fujita
 */
var n, t;
n = this,
t = function() {
    "use strict";
    var m = "splide"
      , a = "data-" + m
      , n = {
        CREATED: 1,
        MOUNTED: 2,
        IDLE: 3,
        MOVING: 4,
        DESTROYED: 5
    }
      , R = 10;
    function _(n) {
        n.length = 0
    }
    function I(n) {
        return !u(n) && "object" == typeof n
    }
    function r(n) {
        return Array.isArray(n)
    }
    function D(n) {
        return "string" == typeof n
    }
    function M(n) {
        return void 0 === n
    }
    function u(n) {
        return null === n
    }
    function y(n) {
        return n instanceof HTMLElement
    }
    function w(n) {
        return r(n) ? n : [n]
    }
    function b(n, t) {
        w(n).forEach(t)
    }
    function x(n, t) {
        return -1 < n.indexOf(t)
    }
    function k(n, t) {
        return n.push.apply(n, w(t)),
        n
    }
    var o = Array.prototype;
    function s(n, t, i) {
        return o.slice.call(n, t, i)
    }
    function E(t, n, i) {
        t && b(n, function(n) {
            n && t.classList[i ? "add" : "remove"](n)
        })
    }
    function A(n, t) {
        E(n, D(t) ? t.split(" ") : t, !0)
    }
    function L(n, t) {
        b(t, n.appendChild.bind(n))
    }
    function S(n, i) {
        b(n, function(n) {
            var t = i.parentNode;
            t && t.insertBefore(n, i)
        })
    }
    function W(n, t) {
        return y(n) && (n.msMatchesSelector || n.matches).call(n, t)
    }
    function z(n, t) {
        return n ? s(n.children).filter(function(n) {
            return W(n, t)
        }) : []
    }
    function P(n, t) {
        return t ? z(n, t)[0] : n.firstElementChild
    }
    function e(n, t, i) {
        if (n)
            for (var r = Object.keys(n), r = i ? r.reverse() : r, u = 0; u < r.length; u++) {
                var o = r[u];
                if ("__proto__" !== o && !1 === t(n[o], o))
                    break
            }
        return n
    }
    function O(r) {
        return s(arguments, 1).forEach(function(i) {
            e(i, function(n, t) {
                r[t] = i[t]
            })
        }),
        r
    }
    function l(i, n) {
        return e(n, function(n, t) {
            r(n) ? i[t] = n.slice() : I(n) ? i[t] = l(I(i[t]) ? i[t] : {}, n) : i[t] = n
        }),
        i
    }
    function T(t, n) {
        t && b(n, function(n) {
            t.removeAttribute(n)
        })
    }
    function j(i, n, t) {
        I(n) ? e(n, function(n, t) {
            j(i, t, n)
        }) : u(t) ? T(i, n) : i.setAttribute(n, String(t))
    }
    function F(n, t, i) {
        n = document.createElement(n);
        return t && (D(t) ? A : j)(n, t),
        i && L(i, n),
        n
    }
    function C(n, t, i) {
        if (M(i))
            return getComputedStyle(n)[t];
        u(i) || (n = n.style)[t] !== (i = "" + i) && (n[t] = i)
    }
    function N(n, t) {
        C(n, "display", t)
    }
    function X(n, t) {
        return n.getAttribute(t)
    }
    function B(n, t) {
        return n && n.classList.contains(t)
    }
    function G(n) {
        return n.getBoundingClientRect()
    }
    function H(n) {
        b(n, function(n) {
            n && n.parentNode && n.parentNode.removeChild(n)
        })
    }
    function Y(n) {
        return P((new DOMParser).parseFromString(n, "text/html").body)
    }
    function U(n, t) {
        n.preventDefault(),
        t && (n.stopPropagation(),
        n.stopImmediatePropagation())
    }
    function q(n, t) {
        return n && n.querySelector(t)
    }
    function J(n, t) {
        return s(n.querySelectorAll(t))
    }
    function K(n, t) {
        E(n, t, !1)
    }
    function V(n) {
        return D(n) ? n : n ? n + "px" : ""
    }
    function Q(n, t) {
        if (void 0 === t && (t = ""),
        !n)
            throw new Error("[" + m + "] " + t)
    }
    function g(n) {
        setTimeout(n)
    }
    function Z() {}
    function v(n) {
        return requestAnimationFrame(n)
    }
    var $ = Math.min
      , nn = Math.max
      , tn = Math.floor
      , rn = Math.ceil
      , un = Math.abs;
    function on(n, t, i, r) {
        var u = $(t, i)
          , i = nn(t, i);
        return r ? u < n && n < i : u <= n && n <= i
    }
    function en(n, t, i) {
        var r = $(t, i)
          , i = nn(t, i);
        return $(nn(r, n), i)
    }
    function cn(n) {
        return (0 < n) - (n < 0)
    }
    function fn(t, n) {
        return b(n, function(n) {
            t = t.replace("%s", "" + n)
        }),
        t
    }
    function an(n) {
        return n < 10 ? "0" + n : "" + n
    }
    var sn = {};
    function c() {
        var o = {};
        function r(n, r) {
            t(n, function(n, t) {
                var i = o[n];
                o[n] = i && i.filter(function(n) {
                    return n.n ? n.n !== r : r || n.t !== t
                })
            })
        }
        function t(n, t) {
            w(n).join(" ").split(" ").forEach(function(n) {
                n = n.split(".");
                t(n[0], n[1])
            })
        }
        return {
            on: function(n, i, r, u) {
                void 0 === u && (u = R),
                t(n, function(n, t) {
                    o[n] = o[n] || [],
                    k(o[n], {
                        i: n,
                        r: i,
                        t: t,
                        u: u,
                        n: r
                    }).sort(function(n, t) {
                        return n.u - t.u
                    })
                })
            },
            off: r,
            offBy: function(i) {
                e(o, function(n, t) {
                    r(t, i)
                })
            },
            emit: function(n) {
                var t = arguments;
                (o[n] || []).forEach(function(n) {
                    n.r.apply(n, s(t, 1))
                })
            },
            destroy: function() {
                o = {}
            }
        }
    }
    var ln = "mounted"
      , dn = "move"
      , vn = "moved"
      , hn = "shifted"
      , pn = "click"
      , gn = "active"
      , mn = "inactive"
      , yn = "visible"
      , wn = "hidden"
      , _n = "slide:keydown"
      , bn = "refresh"
      , xn = "updated"
      , kn = "resize"
      , An = "resized"
      , Ln = "repositioned"
      , En = "scrolled"
      , f = "destroy"
      , Sn = "navigation:mounted"
      , zn = "lazyload:loaded";
    function Pn(n) {
        var r = n.event
          , u = {}
          , o = [];
        function t(n, t, r) {
            e(n, t, function(t, i) {
                o = o.filter(function(n) {
                    return !!(n[0] !== t || n[1] !== i || r && n[2] !== r) || (t.removeEventListener(i, n[2], n[3]),
                    !1)
                })
            })
        }
        function e(n, t, i) {
            b(n, function(n) {
                n && t.split(" ").forEach(i.bind(null, n))
            })
        }
        function i() {
            o = o.filter(function(n) {
                return t(n[0], n[1])
            }),
            r.offBy(u)
        }
        return r.on(f, i, u),
        {
            on: function(n, t, i) {
                r.on(n, t, u, i)
            },
            off: function(n) {
                r.off(n, u)
            },
            emit: r.emit,
            bind: function(n, t, i, r) {
                e(n, t, function(n, t) {
                    o.push([n, t, i, r]),
                    n.addEventListener(t, i, r)
                })
            },
            unbind: t,
            destroy: i
        }
    }
    function Rn(t, i, r, u) {
        var o, n, e = Date.now, c = 0, f = !0, a = 0;
        function s() {
            if (!f) {
                var n = e() - o;
                if (t <= n ? (c = 1,
                o = e()) : c = n / t,
                r && r(c),
                1 === c && (i(),
                u && ++a >= u))
                    return l();
                v(s)
            }
        }
        function l() {
            f = !0
        }
        function d() {
            cancelAnimationFrame(n),
            f = !(n = c = 0)
        }
        return {
            start: function(n) {
                n || d(),
                o = e() - (n ? c * t : 0),
                f = !1,
                v(s)
            },
            rewind: function() {
                o = e(),
                c = 0,
                r && r(c)
            },
            pause: l,
            cancel: d,
            set: function(n) {
                t = n
            },
            isPaused: function() {
                return f
            }
        }
    }
    function d(n) {
        var t = n;
        return {
            set: function(n) {
                t = n
            },
            is: function(n) {
                return x(w(n), t)
            }
        }
    }
    function Dn(i, r) {
        var u;
        return function() {
            var n = arguments
              , t = this;
            u || (u = Rn(r || 0, function() {
                i.apply(t, n),
                u = null
            }, null, 1)).start()
        }
    }
    var h = {
        marginRight: ["marginBottom", "marginLeft"],
        autoWidth: ["autoHeight"],
        fixedWidth: ["fixedHeight"],
        paddingLeft: ["paddingTop", "paddingRight"],
        paddingRight: ["paddingBottom", "paddingLeft"],
        width: ["height"],
        left: ["top", "right"],
        right: ["bottom", "left"],
        x: ["y"],
        X: ["Y"],
        Y: ["X"],
        ArrowLeft: ["ArrowUp", "ArrowRight"],
        ArrowRight: ["ArrowDown", "ArrowLeft"]
    };
    var Mn = m
      , On = m + "__slider"
      , Tn = m + "__track"
      , jn = m + "__list"
      , Fn = m + "__slide"
      , In = Fn + "--clone"
      , Wn = Fn + "__container"
      , Cn = m + "__arrows"
      , t = m + "__arrow"
      , Nn = t + "--prev"
      , Xn = t + "--next"
      , i = m + "__pagination"
      , Bn = m + "__progress"
      , Gn = Bn + "__bar"
      , Hn = m + "__autoplay"
      , Yn = m + "__play"
      , Un = m + "__pause"
      , qn = "is-active"
      , Jn = "is-prev"
      , Kn = "is-next"
      , Vn = "is-visible"
      , Qn = "is-loading"
      , Zn = [qn, Vn, Jn, Kn, Qn];
    var $n = "role"
      , nt = "aria-controls"
      , tt = "aria-current"
      , it = "aria-label"
      , rt = "aria-hidden"
      , ut = "tabindex"
      , p = "aria-orientation"
      , ot = [$n, nt, tt, it, rt, p, ut, "disabled"]
      , et = "slide"
      , ct = "loop"
      , ft = "fade";
    function at(u, i, r, o) {
        var t, n = Pn(u), e = n.on, c = n.emit, f = n.bind, a = n.destroy, s = u.Components, l = u.root, d = u.options, v = d.isNavigation, h = d.updateOnMove, p = s.Direction.resolve, g = X(o, "style"), m = -1 < r, y = P(o, "." + Wn), w = d.focusableNodes && J(o, d.focusableNodes);
        function _() {
            var n = m ? r : i
              , t = fn(d.i18n.slideX, n + 1)
              , n = u.splides.map(function(n) {
                return n.splide.root.id
            }).join(" ");
            j(o, it, t),
            j(o, nt, n),
            j(o, $n, "menuitem"),
            k(A())
        }
        function b() {
            t || x()
        }
        function x() {
            var n;
            t || (n = u.index,
            k(A()),
            function(n) {
                var t = !n && (!A() || m);
                j(o, rt, t || null),
                j(o, ut, !t && d.slideFocus ? 0 : null),
                w && w.forEach(function(n) {
                    j(n, ut, t ? -1 : null)
                });
                n !== B(o, Vn) && (E(o, Vn, n),
                c(n ? yn : wn, L))
            }(function() {
                if (u.is(ft))
                    return A();
                var n = G(s.Elements.track)
                  , t = G(o)
                  , i = p("left")
                  , r = p("right");
                return tn(n[i]) <= rn(t[i]) && tn(t[r]) <= rn(n[r])
            }()),
            E(o, Jn, i === n - 1),
            E(o, Kn, i === n + 1))
        }
        function k(n) {
            n !== B(o, qn) && (E(o, qn, n),
            v && j(o, tt, n || null),
            c(n ? gn : mn, L))
        }
        function A() {
            var n = u.index;
            return n === i || d.cloneStatus && n === r
        }
        var L = {
            index: i,
            slideIndex: r,
            slide: o,
            container: y,
            isClone: m,
            mount: function() {
                m || (o.id = l.id + "-slide" + an(i + 1)),
                f(o, "click keydown", function(n) {
                    c("click" === n.type ? pn : _n, L, n)
                }),
                e([bn, Ln, hn, vn, En], x),
                e(Sn, _),
                h && e(dn, b)
            },
            destroy: function() {
                t = !0,
                a(),
                K(o, Zn),
                T(o, ot),
                j(o, "style", g)
            },
            update: x,
            style: function(n, t, i) {
                C(i && y || o, n, t)
            },
            isWithin: function(n, t) {
                return n = un(n - i),
                (n = !m && (d.rewind || u.is(ct)) ? $(n, u.length - n) : n) <= t
            }
        };
        return L
    }
    var st = a + "-interval";
    var lt = {
        passive: !1,
        capture: !0
    }
      , dt = "touchmove mousemove"
      , vt = "touchend touchcancel mouseup";
    var ht = ["Left", "Right", "Up", "Down"]
      , pt = "keydown";
    var gt = a + "-lazy"
      , mt = gt + "-srcset"
      , yt = "[" + gt + "], [" + mt + "]";
    var wt = [" ", "Enter", "Spacebar"];
    var _t = Object.freeze({
        __proto__: null,
        Options: function(t, n, r) {
            var u, o, i, e = Dn(f);
            function c(n) {
                n && removeEventListener("resize", e)
            }
            function f() {
                var n, n = (n = function(n) {
                    return n[1].matches
                }
                ,
                s(o).filter(n)[0] || []);
                n[0] !== i && function(n) {
                    n = r.breakpoints[n] || u;
                    n.destroy ? (t.options = u,
                    t.destroy("completely" === n.destroy)) : (t.state.is(5) && (c(!0),
                    t.mount()),
                    t.options = n)
                }(i = n[0])
            }
            return {
                setup: function() {
                    try {
                        l(r, JSON.parse(X(t.root, a)))
                    } catch (n) {
                        Q(!1, n.message)
                    }
                    u = l({}, r);
                    var i, n = r.breakpoints;
                    n && (i = "min" === r.mediaQuery,
                    o = Object.keys(n).sort(function(n, t) {
                        return i ? +t - +n : +n - +t
                    }).map(function(n) {
                        return [n, matchMedia("(" + (i ? "min" : "max") + "-width:" + n + "px)")]
                    }),
                    f())
                },
                mount: function() {
                    o && addEventListener("resize", e)
                },
                destroy: c
            }
        },
        Direction: function(n, t, r) {
            return {
                resolve: function(n, t) {
                    var i = r.direction;
                    return h[n]["rtl" !== i || t ? "ttb" === i ? 0 : -1 : 1] || n
                },
                orient: function(n) {
                    return n * ("rtl" === r.direction ? 1 : -1)
                }
            }
        },
        Elements: function(n, t, i) {
            var r, u, o, e, c = Pn(n).on, f = n.root, a = {}, s = [];
            function l() {
                var n;
                !function() {
                    u = P(f, "." + On),
                    o = q(f, "." + Tn),
                    e = P(o, "." + jn),
                    Q(o && e, "A track/list element is missing."),
                    k(s, z(e, "." + Fn + ":not(." + In + ")"));
                    var n = p("." + Hn)
                      , t = p("." + Cn);
                    O(a, {
                        root: f,
                        slider: u,
                        track: o,
                        list: e,
                        slides: s,
                        arrows: t,
                        autoplay: n,
                        prev: q(t, "." + Nn),
                        next: q(t, "." + Xn),
                        bar: q(p("." + Bn), "." + Gn),
                        play: q(n, "." + Yn),
                        pause: q(n, "." + Un)
                    })
                }(),
                n = f.id || function(n) {
                    return "" + n + an(sn[n] = (sn[n] || 0) + 1)
                }(m),
                f.id = n,
                o.id = o.id || n + "-track",
                e.id = e.id || n + "-list",
                A(f, r = g())
            }
            function d() {
                [f, o, e].forEach(function(n) {
                    T(n, "style")
                }),
                _(s),
                K(f, r)
            }
            function v() {
                d(),
                l()
            }
            function h() {
                K(f, r),
                A(f, r = g())
            }
            function p(n) {
                return P(f, n) || P(u, n)
            }
            function g() {
                return [Mn + "--" + i.type, Mn + "--" + i.direction, i.drag && Mn + "--draggable", i.isNavigation && Mn + "--nav", qn]
            }
            return O(a, {
                setup: l,
                mount: function() {
                    c(bn, v, R - 2),
                    c(xn, h)
                },
                destroy: d
            })
        },
        Slides: function(r, u, o) {
            var n = Pn(r)
              , t = n.on
              , e = n.emit
              , c = n.bind
              , f = (n = u.Elements).slides
              , a = n.list
              , s = [];
            function i() {
                f.forEach(function(n, t) {
                    v(n, t, -1)
                })
            }
            function l() {
                p(function(n) {
                    n.destroy()
                }),
                _(s)
            }
            function d() {
                l(),
                i()
            }
            function v(n, t, i) {
                n = at(r, t, i, n);
                n.mount(),
                s.push(n)
            }
            function h(n) {
                return n ? g(function(n) {
                    return !n.isClone
                }) : s
            }
            function p(n, t) {
                h(t).forEach(n)
            }
            function g(t) {
                return s.filter("function" == typeof t ? t : function(n) {
                    return D(t) ? W(n.slide, t) : x(w(t), n.index)
                }
                )
            }
            return {
                mount: function() {
                    i(),
                    t(bn, d),
                    t([ln, bn], function() {
                        s.sort(function(n, t) {
                            return n.index - t.index
                        })
                    })
                },
                destroy: l,
                update: function() {
                    p(function(n) {
                        n.update()
                    })
                },
                register: v,
                get: h,
                getIn: function(n) {
                    var t = u.Controller
                      , i = t.toIndex(n)
                      , r = t.hasFocus() ? 1 : o.perPage;
                    return g(function(n) {
                        return on(n.index, i, i + r - 1)
                    })
                },
                getAt: function(n) {
                    return g(n)[0]
                },
                add: function(n, u) {
                    b(n, function(n) {
                        var t, i, r;
                        y(n = D(n) ? Y(n) : n) && ((t = f[u]) ? S(n, t) : L(a, n),
                        A(n, o.classes.slide),
                        n = n,
                        i = e.bind(null, kn),
                        n = J(n, "img"),
                        (r = n.length) ? n.forEach(function(n) {
                            c(n, "load error", function() {
                                --r || i()
                            })
                        }) : i())
                    }),
                    e(bn)
                },
                remove: function(n) {
                    H(g(n).map(function(n) {
                        return n.slide
                    })),
                    e(bn)
                },
                forEach: p,
                filter: g,
                style: function(t, i, r) {
                    p(function(n) {
                        n.style(t, i, r)
                    })
                },
                getLength: function(n) {
                    return (n ? f : s).length
                },
                isEnough: function() {
                    return s.length > o.perPage
                }
            }
        },
        Layout: function(n, t, i) {
            var r, u, o = Pn(n), e = o.on, c = o.bind, f = o.emit, a = t.Slides, s = t.Direction.resolve, l = (t = t.Elements).root, d = t.track, v = t.list, h = a.getAt;
            function p() {
                u = null,
                r = "ttb" === i.direction,
                C(l, "maxWidth", V(i.width)),
                C(d, s("paddingLeft"), m(!1)),
                C(d, s("paddingRight"), m(!0)),
                g()
            }
            function g() {
                var n = G(l);
                u && u.width === n.width && u.height === n.height || (C(d, "height", function() {
                    var n = "";
                    r && (Q(n = y(), "height or heightRatio is missing."),
                    n = "calc(" + n + " - " + m(!1) + " - " + m(!0) + ")");
                    return n
                }()),
                a.style(s("marginRight"), V(i.gap)),
                a.style("width", (i.autoWidth ? "" : V(i.fixedWidth) || (r ? "" : w())) || null),
                a.style("height", V(i.fixedHeight) || (r ? i.autoHeight ? "" : w() : y()) || null, !0),
                u = n,
                f(An))
            }
            function m(n) {
                var t = i.padding
                  , n = s(n ? "right" : "left");
                return t && V(t[n] || (I(t) ? 0 : t)) || "0px"
            }
            function y() {
                return V(i.height || G(v).width * i.heightRatio)
            }
            function w() {
                var n = V(i.gap);
                return "calc((100%" + (n && " + " + n) + ")/" + (i.perPage || 1) + (n && " - " + n) + ")"
            }
            function _(n, t) {
                var i = h(n);
                if (i) {
                    n = G(i.slide)[s("right")],
                    i = G(v)[s("left")];
                    return un(n - i) + (t ? 0 : b())
                }
                return 0
            }
            function b() {
                var n = h(0);
                return n && parseFloat(C(n.slide, s("marginRight"))) || 0
            }
            return {
                mount: function() {
                    p(),
                    c(window, "resize load", Dn(f.bind(this, kn))),
                    e([xn, bn], p),
                    e(kn, g)
                },
                listSize: function() {
                    return G(v)[s("width")]
                },
                slideSize: function(n, t) {
                    return (n = h(n || 0)) ? G(n.slide)[s("width")] + (t ? 0 : b()) : 0
                },
                sliderSize: function() {
                    return _(n.length - 1, !0) - _(-1, !0)
                },
                totalSize: _,
                getPadding: function(n) {
                    return parseFloat(C(d, s("padding" + (n ? "Right" : "Left")))) || 0
                }
            }
        },
        Clones: function(c, n, f) {
            var t, i = Pn(c), r = i.on, u = i.emit, a = n.Elements, s = n.Slides, o = n.Direction.resolve, l = [];
            function e() {
                (t = p()) && (function(u) {
                    var o = s.get().slice()
                      , e = o.length;
                    if (e) {
                        for (; o.length < u; )
                            k(o, o);
                        k(o.slice(-u), o.slice(0, u)).forEach(function(n, t) {
                            var i = t < u
                              , r = function(n, t) {
                                n = n.cloneNode(!0);
                                return A(n, f.classes.clone),
                                n.id = c.root.id + "-clone" + an(t + 1),
                                n
                            }(n.slide, t);
                            i ? S(r, o[0].slide) : L(a.list, r),
                            k(l, r),
                            s.register(r, t - u + (i ? 0 : e), n.index)
                        })
                    }
                }(t),
                u(kn))
            }
            function d() {
                H(l),
                _(l)
            }
            function v() {
                d(),
                e()
            }
            function h() {
                t < p() && u(bn)
            }
            function p() {
                var n, t, i = f.clones;
                return c.is(ct) ? i || (n = a.list,
                D(t = f[o("fixedWidth")]) && (t = G(n = F("div", {
                    style: "width: " + t + "; position: absolute;"
                }, n)).width,
                H(n)),
                i = ((t = t) && rn(G(a.track)[o("width")] / t) || f[o("autoWidth")] && c.length || f.perPage) * (f.drag ? (f.flickMaxPages || 1) + 1 : 2)) : i = 0,
                i
            }
            return {
                mount: function() {
                    e(),
                    r(bn, v),
                    r([xn, kn], h)
                },
                destroy: d
            }
        },
        Move: function(e, c, f) {
            var a, n = Pn(e), t = n.on, s = n.emit, r = (n = c.Layout).slideSize, i = n.getPadding, u = n.totalSize, o = n.listSize, l = n.sliderSize, d = (n = c.Direction).resolve, v = n.orient, h = (n = c.Elements).list, p = n.track;
            function g() {
                k() || (c.Scroll.cancel(),
                m(e.index),
                s(Ln))
            }
            function m(n) {
                y(_(n, !0))
            }
            function y(n, t) {
                e.is(ft) || (t = t ? n : function(n) {
                    {
                        var t, i;
                        e.is(ct) && (i = v(n - b()),
                        t = A(!1, n) && i < 0,
                        i = A(!0, n) && 0 < i,
                        (t || i) && (n = w(n, i)))
                    }
                    return n
                }(n),
                h.style.transform = "translate" + d("X") + "(" + t + "px)",
                n !== t && s(hn))
            }
            function w(n, t) {
                var i = n - x(t)
                  , r = l();
                return n -= v(r * (rn(un(i) / r) || 1)) * (t ? 1 : -1)
            }
            function _(n, t) {
                var i, i = v(u(n - 1) - (i = n,
                "center" === (n = f.focus) ? (o() - r(i, !0)) / 2 : +n * r(i) || 0));
                return t ? function(n) {
                    f.trimSpace && e.is(et) && (n = en(n, 0, v(l() - o())));
                    return n
                }(i) : i
            }
            function b() {
                var n = d("left");
                return G(h)[n] - G(p)[n] + v(i(!1))
            }
            function x(n) {
                return _(n ? c.Controller.getEnd() : 0, !!f.trimSpace)
            }
            function k() {
                return e.state.is(4) && f.waitForTransition
            }
            function A(n, t) {
                t = M(t) ? b() : t;
                var i = !0 !== n && v(t) < v(x(!1))
                  , t = !1 !== n && v(t) > v(x(!0));
                return i || t
            }
            return {
                mount: function() {
                    a = c.Transition,
                    t([ln, An, xn, bn], g)
                },
                destroy: function() {
                    T(h, "style")
                },
                move: function(n, t, i, r) {
                    var u, o;
                    k() || (u = e.state.set,
                    o = b(),
                    n !== t && (a.cancel(),
                    y(w(o, t < n), !0)),
                    u(4),
                    s(dn, t, i, n),
                    a.start(t, function() {
                        u(3),
                        s(vn, t, i, n),
                        "move" === f.trimSpace && n !== i && o === b() ? c.Controller.go(i < n ? ">" : "<", !1, r) : r && r()
                    }))
                },
                jump: m,
                translate: y,
                shift: w,
                cancel: function() {
                    y(b()),
                    a.cancel()
                },
                toIndex: function(n) {
                    for (var t = c.Slides.get(), i = 0, r = 1 / 0, u = 0; u < t.length; u++) {
                        var o = t[u].index
                          , e = un(_(o, !0) - n);
                        if (!(e <= r))
                            break;
                        r = e,
                        i = o
                    }
                    return i
                },
                toPosition: _,
                getPosition: b,
                getLimit: x,
                isBusy: k,
                exceededLimit: A
            }
        },
        Controller: function(n, e, u) {
            var o, c, f, t = Pn(n).on, a = e.Move, s = a.getPosition, l = a.getLimit, i = e.Slides, d = i.isEnough, r = i.getLength, v = n.is(ct), h = n.is(et), p = u.start || 0, g = p;
            function m() {
                o = r(!0),
                c = u.perMove,
                f = u.perPage,
                p = en(p, 0, o - 1)
            }
            function y(n, t, i, r, u) {
                var o = t ? n : S(n);
                e.Scroll.scroll(t || i ? a.toPosition(o, !0) : n, r, function() {
                    z(a.toIndex(a.getPosition())),
                    u && u()
                })
            }
            function w(n) {
                return b(!1, n)
            }
            function _(n) {
                return b(!0, n)
            }
            function b(n, t) {
                var i, r, u = c || (P() ? 1 : f), o = x(p + u * (n ? -1 : 1), p);
                return -1 !== o || !h || (i = s(),
                r = l(!n),
                u = 1,
                un(i - r) < u) ? t ? o : A(o) : n ? 0 : k()
            }
            function x(n, t, i) {
                var r;
                return d() ? (r = k(),
                n < 0 || r < n ? n = on(0, n, t, !0) || on(r, t, n, !0) ? L(E(n)) : v ? c || P() ? n : n < 0 ? -(o % f || f) : o : u.rewind ? n < 0 ? r : 0 : -1 : i || n === t || (n = c ? n : L(E(t) + (n < t ? -1 : 1)))) : n = -1,
                n
            }
            function k() {
                var n = o - f;
                return (P() || v && c) && (n = o - 1),
                nn(n, 0)
            }
            function A(n) {
                return v ? d() ? n % o + (n < 0 ? o : 0) : -1 : n
            }
            function L(n) {
                return en(P() ? n : f * n, 0, k())
            }
            function E(n) {
                return P() || (n = on(n, o - f, o - 1) ? o - 1 : n,
                n = tn(n / f)),
                n
            }
            function S(n) {
                n = a.toIndex(n);
                return h ? en(n, 0, k()) : n
            }
            function z(n) {
                n !== p && (g = p,
                p = n)
            }
            function P() {
                return !M(u.focus) || u.isNavigation
            }
            return {
                mount: function() {
                    m(),
                    t([xn, bn], m, R - 1)
                },
                go: function(n, t, i) {
                    var r = function(n) {
                        var t = p;
                        {
                            var i, r;
                            D(n) ? (r = n.match(/([+\-<>])(\d+)?/) || [],
                            i = r[1],
                            r = r[2],
                            "+" === i || "-" === i ? t = x(p + +("" + i + (+r || 1)), p, !0) : ">" === i ? t = r ? L(+r) : w(!0) : "<" === i && (t = _(!0))) : t = v ? n : en(n, 0, k())
                        }
                        return t
                    }(n);
                    u.useScroll ? y(r, !0, !0, u.speed, i) : -1 < (n = A(r)) && !a.isBusy() && (t || n !== p) && (z(n),
                    a.move(r, n, g, i))
                },
                scroll: y,
                getNext: w,
                getPrev: _,
                getAdjacent: b,
                getEnd: k,
                setIndex: z,
                getIndex: function(n) {
                    return n ? g : p
                },
                toIndex: L,
                toPage: E,
                toDest: S,
                hasFocus: P
            }
        },
        Arrows: function(u, n, i) {
            var r, t = Pn(u), o = t.on, e = t.bind, c = t.emit, f = i.classes, a = i.i18n, s = n.Elements, l = n.Controller, d = s.arrows, v = s.prev, h = s.next, p = {};
            function g() {
                var n, t;
                i.arrows && (v && h || (d = F("div", f.arrows),
                v = m(!0),
                h = m(!1),
                r = !0,
                L(d, [v, h]),
                S(d, P("slider" === i.arrows && s.slider || u.root)))),
                v && h && (p.prev ? N(d, !1 === i.arrows ? "none" : "") : (n = s.track.id,
                j(v, nt, n),
                j(h, nt, n),
                p.prev = v,
                p.next = h,
                t = l.go,
                o([ln, vn, xn, bn, En], y),
                e(h, "click", function() {
                    t(">", !0)
                }),
                e(v, "click", function() {
                    t("<", !0)
                }),
                c("arrows:mounted", v, h)))
            }
            function m(n) {
                return Y('<button class="' + f.arrow + " " + (n ? f.prev : f.next) + '" type="button"><svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 40 40" width="40" height="40"><path d="' + (i.arrowPath || "m15.5 0.932-4.3 4.38 14.5 14.6-14.5 14.5 4.3 4.4 14.6-14.6 4.4-4.3-4.4-4.4-14.6-14.6z") + '" />')
            }
            function y() {
                var n = u.index
                  , t = l.getPrev()
                  , i = l.getNext()
                  , r = -1 < t && n < t ? a.last : a.prev
                  , n = -1 < i && i < n ? a.first : a.next;
                v.disabled = t < 0,
                h.disabled = i < 0,
                j(v, it, r),
                j(h, it, n),
                c("arrows:updated", v, h, t, i)
            }
            return {
                arrows: p,
                mount: function() {
                    g(),
                    o(xn, g)
                },
                destroy: function() {
                    r ? H(d) : (T(v, ot),
                    T(h, ot))
                }
            }
        },
        Autoplay: function(t, i, r) {
            var u, o, e, n = Pn(t), c = n.on, f = n.bind, a = n.emit, s = Rn(r.interval, t.go.bind(t, ">"), function(n) {
                var t = d.bar;
                t && C(t, "width", 100 * n + "%"),
                a("autoplay:playing", n)
            }), l = s.isPaused, d = i.Elements;
            function v(n) {
                var t = n ? "pause" : "play"
                  , i = d[t];
                i && (j(i, nt, d.track.id),
                j(i, it, r.i18n[t]),
                f(i, "click", n ? p : h))
            }
            function h() {
                l() && i.Slides.isEnough() && (s.start(!r.resetProgress),
                o = u = e = !1,
                a("autoplay:play"))
            }
            function p(n) {
                void 0 === n && (n = !0),
                l() || (s.pause(),
                a("autoplay:pause")),
                e = n
            }
            function g() {
                e || (u || o ? p(!1) : h())
            }
            function m() {
                var n = i.Slides.getAt(t.index);
                s.set(n && +X(n.slide, st) || r.interval)
            }
            return {
                mount: function() {
                    var n = r.autoplay;
                    n && (v(!0),
                    v(!1),
                    function() {
                        var n = d.root;
                        r.pauseOnHover && f(n, "mouseenter mouseleave", function(n) {
                            u = "mouseenter" === n.type,
                            g()
                        });
                        r.pauseOnFocus && f(n, "focusin focusout", function(n) {
                            o = "focusin" === n.type,
                            g()
                        });
                        c([dn, "scroll", bn], s.rewind),
                        c(dn, m)
                    }(),
                    "pause" !== n && h())
                },
                destroy: s.cancel,
                play: h,
                pause: p,
                isPaused: l
            }
        },
        Cover: function(n, t, i) {
            var r = Pn(n).on;
            function u(i) {
                t.Slides.forEach(function(n) {
                    var t = P(n.container || n.slide, "img");
                    t && t.src && o(i, t, n)
                })
            }
            function o(n, t, i) {
                i.style("background", n ? 'center/cover no-repeat url("' + t.src + '")' : "", !0),
                N(t, n ? "none" : "")
            }
            return {
                mount: function() {
                    i.cover && (r(zn, function(n, t) {
                        o(!0, n, t)
                    }),
                    r([ln, xn, bn], u.bind(null, !0)))
                },
                destroy: function() {
                    u(!1)
                }
            }
        },
        Scroll: function(c, n, f) {
            var a, s, t = Pn(c), i = t.on, l = t.emit, d = n.Move, v = d.getPosition, h = d.getLimit, p = d.exceededLimit;
            function g(r, n, t, u) {
                var i, o = v(), e = 1;
                n = n || (i = un(r - o),
                nn(i / 1.5, 800)),
                s = t,
                y(),
                a = Rn(n, m, function(n) {
                    var t = v()
                      , i = (o + (r - o) * (i = n,
                    (n = f.easingFunc) ? n(i) : 1 - Math.pow(1 - i, 4)) - v()) * e;
                    d.translate(t + i),
                    c.is(et) && !u && p() && (e *= .6,
                    un(i) < 10 && (i = p(!1),
                    g(h(!i), 600, null, !0)))
                }, 1),
                l("scroll"),
                a.start()
            }
            function m() {
                var n = v()
                  , t = d.toIndex(n);
                on(t, 0, c.length - 1) || d.translate(d.shift(n, 0 < t), !0),
                s && s(),
                l(En)
            }
            function y() {
                a && a.cancel()
            }
            function r() {
                a && !a.isPaused() && (y(),
                m())
            }
            return {
                mount: function() {
                    i(dn, y),
                    i([xn, bn], r)
                },
                destroy: y,
                scroll: g,
                cancel: r
            }
        },
        Drag: function(u, o, e) {
            var c, f, a, s, l, d, v, r, h, n = Pn(u), t = n.on, p = n.emit, g = n.bind, m = n.unbind, y = o.Move, w = o.Scroll, _ = o.Controller, b = o.Elements.track, i = (n = o.Direction).resolve, x = n.orient, k = y.getPosition, A = y.exceededLimit, L = !1;
            function E() {
                var n = e.drag;
                F(!n),
                l = "free" === n
            }
            function S(n) {
                var t, i;
                r || (i = e.noDrag,
                t = j(n),
                i = !i || !W(n.target, i),
                v = !1,
                !i || !t && n.button || (y.isBusy() ? U(n, !0) : (h = t ? b : window,
                s = a = null,
                g(h, dt, z, lt),
                g(h, vt, P, lt),
                y.cancel(),
                w.cancel(),
                R(n))))
            }
            function z(n) {
                var t, i, r;
                s || p("drag"),
                (s = n).cancelable && (t = O(n) - O(f),
                d ? (y.translate(c + t / (L && u.is(et) ? 5 : 1)),
                i = 200 < T(n) - T(f),
                r = L !== (L = A()),
                (i || r) && R(n),
                p("dragging"),
                v = !0,
                U(n)) : (r = I(r = e.dragMinThreshold) ? r : {
                    mouse: 0,
                    touch: +r || 10
                },
                d = un(t) > (j(n) ? r.touch : r.mouse),
                M() && U(n)))
            }
            function P(n) {
                m(h, dt, z),
                m(h, vt, P);
                var t, i, r = u.index;
                s ? ((d || n.cancelable && M()) && (t = function(n) {
                    if (u.is(ct) || !L) {
                        var t = f === s && a || f
                          , i = O(s) - O(t)
                          , t = T(n) - T(t)
                          , n = T(n) - T(s) < 200;
                        if (t && n)
                            return i / t
                    }
                    return 0
                }(n),
                i = t,
                i = k() + cn(i) * $(un(i) * (e.flickPower || 600), l ? 1 / 0 : o.Layout.listSize() * (e.flickMaxPages || 1)),
                l ? _.scroll(i) : u.is(ft) ? _.go(r + x(cn(t))) : _.go(_.toDest(i), !0),
                U(n)),
                p("dragged")) : l || k() === y.toPosition(r) || _.go(r, !0),
                d = !1
            }
            function R(n) {
                a = f,
                f = n,
                c = k()
            }
            function D(n) {
                !r && v && U(n, !0)
            }
            function M() {
                var n = un(O(s) - O(f));
                return un(O(s, !0) - O(f, !0)) < n
            }
            function O(n, t) {
                return (j(n) ? n.touches[0] : n)["page" + i(t ? "Y" : "X")]
            }
            function T(n) {
                return n.timeStamp
            }
            function j(n) {
                return "undefined" != typeof TouchEvent && n instanceof TouchEvent
            }
            function F(n) {
                r = n
            }
            return {
                mount: function() {
                    g(b, dt, Z, lt),
                    g(b, vt, Z, lt),
                    g(b, "touchstart mousedown", S, lt),
                    g(b, "click", D, {
                        capture: !0
                    }),
                    g(b, "dragstart", U),
                    t([ln, xn], E)
                },
                disable: F,
                isDragging: function() {
                    return d
                }
            }
        },
        Keyboard: function(t, n, i) {
            var r, u, o = Pn(t), e = o.on, c = o.bind, f = o.unbind, a = t.root, s = n.Direction.resolve;
            function l() {
                var n = i.keyboard;
                n && ("focused" === n ? j(r = a, ut, 0) : r = window,
                c(r, pt, p))
            }
            function d() {
                f(r, pt),
                y(r) && T(r, ut)
            }
            function v() {
                var n = u;
                u = !0,
                g(function() {
                    u = n
                })
            }
            function h() {
                d(),
                l()
            }
            function p(n) {
                u || (n = n.key,
                (n = x(ht, n) ? "Arrow" + n : n) === s("ArrowLeft") ? t.go("<") : n === s("ArrowRight") && t.go(">"))
            }
            return {
                mount: function() {
                    l(),
                    e(xn, h),
                    e(dn, v)
                },
                destroy: d,
                disable: function(n) {
                    u = n
                }
            }
        },
        LazyLoad: function(i, n, e) {
            var t = Pn(i)
              , r = t.on
              , u = t.off
              , o = t.bind
              , c = t.emit
              , f = "sequential" === e.lazyLoad
              , a = []
              , s = 0;
            function l() {
                v(),
                d()
            }
            function d() {
                n.Slides.forEach(function(o) {
                    J(o.slide, yt).forEach(function(n) {
                        var t, i, r = X(n, gt), u = X(n, mt);
                        r === n.src && u === n.srcset || (t = e.classes.spinner,
                        j(i = P(i = n.parentElement, "." + t) || F("span", t, i), $n, "presentation"),
                        a.push({
                            o: n,
                            e: o,
                            src: r,
                            srcset: u,
                            c: i
                        }),
                        n.src || N(n, "none"))
                    })
                }),
                f && g()
            }
            function v() {
                s = 0,
                a = []
            }
            function h() {
                (a = a.filter(function(n) {
                    var t = e.perPage * ((e.preloadPages || 1) + 1) - 1;
                    return !n.e.isWithin(i.index, t) || p(n)
                })).length || u(vn)
            }
            function p(t) {
                var i = t.o;
                A(t.e.slide, Qn),
                o(i, "load error", function(n) {
                    !function(n, t) {
                        var i = n.e;
                        K(i.slide, Qn),
                        t || (H(n.c),
                        N(n.o, ""),
                        c(zn, n.o, i),
                        c(kn));
                        f && g()
                    }(t, "error" === n.type)
                }),
                ["src", "srcset"].forEach(function(n) {
                    t[n] && (j(i, n, t[n]),
                    T(i, "src" === n ? gt : mt))
                })
            }
            function g() {
                s < a.length && p(a[s++])
            }
            return {
                mount: function() {
                    e.lazyLoad && (d(),
                    r(bn, l),
                    f || r([ln, bn, vn, En], h))
                },
                destroy: v
            }
        },
        Pagination: function(l, n, d) {
            var v, t = Pn(l), i = t.on, r = t.emit, h = t.bind, u = t.unbind, p = n.Slides, g = n.Elements, o = n.Controller, m = o.hasFocus, e = o.getIndex, y = [];
            function c() {
                f(),
                d.pagination && p.isEnough() && (function() {
                    var n = l.length
                      , t = d.classes
                      , i = d.i18n
                      , r = d.perPage
                      , u = "slider" === d.pagination && g.slider || g.root
                      , o = m() ? n : rn(n / r);
                    v = F("ul", t.pagination, u);
                    for (var e = 0; e < o; e++) {
                        var c = F("li", null, v)
                          , f = F("button", {
                            class: t.page,
                            type: "button"
                        }, c)
                          , a = p.getIn(e).map(function(n) {
                            return n.slide.id
                        })
                          , s = !m() && 1 < r ? i.pageX : i.slideX;
                        h(f, "click", w.bind(null, e)),
                        j(f, nt, a.join(" ")),
                        j(f, it, fn(s, e + 1)),
                        y.push({
                            li: c,
                            button: f,
                            page: e
                        })
                    }
                }(),
                r("pagination:mounted", {
                    list: v,
                    items: y
                }, a(l.index)),
                s())
            }
            function f() {
                v && (H(v),
                y.forEach(function(n) {
                    u(n.button, "click")
                }),
                _(y),
                v = null)
            }
            function w(t) {
                o.go(">" + t, !0, function() {
                    var n = p.getAt(o.toIndex(t));
                    n && ((n = n.slide).setActive && n.setActive() || n.focus({
                        preventScroll: !0
                    }))
                })
            }
            function a(n) {
                return y[o.toPage(n)]
            }
            function s() {
                var n = a(e(!0))
                  , t = a(e());
                n && (K(n.button, qn),
                T(n.button, tt)),
                t && (A(t.button, qn),
                j(t.button, tt, !0)),
                r("pagination:updated", {
                    list: v,
                    items: y
                }, n, t)
            }
            return {
                items: y,
                mount: function() {
                    c(),
                    i([xn, bn], c),
                    i([dn, En], s)
                },
                destroy: f,
                getAt: a,
                update: s
            }
        },
        Sync: function(u, n, i) {
            var r = n.Elements.list
              , o = [];
            function t() {
                var n, t;
                u.splides.forEach(function(n) {
                    var i;
                    n.isParent || (i = n.splide,
                    [u, i].forEach(function(n) {
                        var t = Pn(n)
                          , r = n === u ? i : u;
                        t.on(dn, function(n, t, i) {
                            r.go(r.is(ct) ? i : n)
                        }),
                        o.push(t)
                    }))
                }),
                i.isNavigation && (n = Pn(u),
                (t = n.on)(pn, f),
                t(_n, a),
                t([ln, xn], c),
                j(r, $n, "menu"),
                o.push(n),
                n.emit(Sn, u.splides))
            }
            function e() {
                T(r, ot),
                o.forEach(function(n) {
                    n.destroy()
                }),
                _(o)
            }
            function c() {
                j(r, p, "ttb" !== i.direction ? "horizontal" : null)
            }
            function f(n) {
                u.go(n.index)
            }
            function a(n, t) {
                x(wt, t.key) && (f(n),
                U(t))
            }
            return {
                mount: t,
                destroy: e,
                remount: function() {
                    e(),
                    t()
                }
            }
        },
        Wheel: function(i, r, u) {
            var n = Pn(i).bind;
            function t(n) {
                var t;
                !n.cancelable || (t = n.deltaY) && (i.go((t = t < 0) ? "<" : ">"),
                t = t,
                u.releaseWheel && !i.state.is(4) && -1 === r.Controller.getAdjacent(t) || U(n))
            }
            return {
                mount: function() {
                    u.wheel && n(r.Elements.track, "wheel", t, lt)
                }
            }
        }
    })
      , bt = {
        type: "slide",
        speed: 400,
        waitForTransition: !0,
        perPage: 1,
        cloneStatus: !0,
        arrows: !0,
        pagination: !0,
        interval: 5e3,
        pauseOnHover: !0,
        pauseOnFocus: !0,
        resetProgress: !0,
        keyboard: !0,
        easing: "cubic-bezier(0.25, 1, 0.5, 1)",
        drag: !0,
        direction: "ltr",
        slideFocus: !0,
        trimSpace: !0,
        focusableNodes: "a, button, textarea, input, select, iframe",
        classes: {
            slide: Fn,
            clone: In,
            arrows: Cn,
            arrow: t,
            prev: Nn,
            next: Xn,
            pagination: i,
            page: i + "__page",
            spinner: m + "__spinner"
        },
        i18n: {
            prev: "Previous slide",
            next: "Next slide",
            first: "Go to first slide",
            last: "Go to last slide",
            slideX: "Go to slide %s",
            pageX: "Go to page %s",
            play: "Start autoplay",
            pause: "Pause autoplay"
        }
    };
    function xt(n, r, t) {
        var i = Pn(n).on;
        return {
            mount: function() {
                i([ln, bn], function() {
                    g(function() {
                        r.Slides.style("transition", "opacity " + t.speed + "ms " + t.easing)
                    })
                })
            },
            start: function(n, t) {
                var i = r.Elements.track;
                C(i, "height", V(G(i).height)),
                g(function() {
                    t(),
                    C(i, "height", "")
                })
            },
            cancel: Z
        }
    }
    function kt(o, n, e) {
        var c, t = Pn(o).bind, f = n.Move, a = n.Controller, i = n.Elements.list;
        function r() {
            s("")
        }
        function s(n) {
            C(i, "transition", n)
        }
        return {
            mount: function() {
                t(i, "transitionend", function(n) {
                    n.target === i && c && (r(),
                    c())
                })
            },
            start: function(n, t) {
                var i = f.toPosition(n, !0)
                  , r = f.getPosition()
                  , u = function(n) {
                    var t = e.rewindSpeed;
                    if (o.is(et) && t) {
                        var i = a.getIndex(!0)
                          , r = a.getEnd();
                        if (0 === i && r <= n || r <= i && 0 === n)
                            return t
                    }
                    return e.speed
                }(n);
                1 <= un(i - r) && 1 <= u ? (s("transform " + u + "ms " + e.easing),
                f.translate(i, !0),
                c = t) : (f.jump(n),
                t())
            },
            cancel: r
        }
    }
    i = function() {
        function i(n, t) {
            this.event = c(),
            this.Components = {},
            this.state = d(1),
            this.splides = [],
            this.f = {},
            this.a = {};
            n = D(n) ? q(document, n) : n;
            Q(n, n + " is invalid."),
            this.root = n,
            l(bt, i.defaults),
            l(l(this.f, bt), t || {})
        }
        var n, t, r = i.prototype;
        return r.mount = function(n, t) {
            var i = this
              , r = this.state
              , u = this.Components;
            return Q(r.is([1, 5]), "Already mounted!"),
            r.set(1),
            this.s = u,
            this.l = t || this.l || (this.is(ft) ? xt : kt),
            this.a = n || this.a,
            e(O({}, _t, this.a, {
                Transition: this.l
            }), function(n, t) {
                n = n(i, u, i.f);
                (u[t] = n).setup && n.setup()
            }),
            e(u, function(n) {
                n.mount && n.mount()
            }),
            this.emit(ln),
            A(this.root, "is-initialized"),
            r.set(3),
            this.emit("ready"),
            this
        }
        ,
        r.sync = function(n) {
            return this.splides.push({
                splide: n
            }),
            n.splides.push({
                splide: this,
                isParent: !0
            }),
            this.state.is(3) && (this.s.Sync.remount(),
            n.Components.Sync.remount()),
            this
        }
        ,
        r.go = function(n) {
            return this.s.Controller.go(n),
            this
        }
        ,
        r.on = function(n, t) {
            return this.event.on(n, t, null, 20),
            this
        }
        ,
        r.off = function(n) {
            return this.event.off(n),
            this
        }
        ,
        r.emit = function(n) {
            var t;
            return (t = this.event).emit.apply(t, [n].concat(s(arguments, 1))),
            this
        }
        ,
        r.add = function(n, t) {
            return this.s.Slides.add(n, t),
            this
        }
        ,
        r.remove = function(n) {
            return this.s.Slides.remove(n),
            this
        }
        ,
        r.is = function(n) {
            return this.f.type === n
        }
        ,
        r.refresh = function() {
            return this.emit(bn),
            this
        }
        ,
        r.destroy = function(t) {
            void 0 === t && (t = !0);
            var n = this.event
              , i = this.state;
            return i.is(1) ? n.on("ready", this.destroy.bind(this, t), this) : (e(this.s, function(n) {
                n.destroy && n.destroy(t)
            }, !0),
            n.emit(f),
            n.destroy(),
            t && _(this.splides),
            i.set(5)),
            this
        }
        ,
        n = i,
        (r = [{
            key: "options",
            get: function() {
                return this.f
            },
            set: function(n) {
                var t = this.f;
                l(t, n),
                this.state.is(1) || this.emit(xn, t)
            }
        }, {
            key: "length",
            get: function() {
                return this.s.Slides.getLength(!0)
            }
        }, {
            key: "index",
            get: function() {
                return this.s.Controller.getIndex()
            }
        }]) && At(n.prototype, r),
        t && At(n, t),
        i
    }();
    return i.defaults = {},
    i.STATES = n,
    i
}
,
"object" == typeof exports && "undefined" != typeof module ? module.exports = t() : "function" == typeof define && define.amd ? define(t) : (n = "undefined" != typeof globalThis ? globalThis : n || self).Splide = t();

;!function(t, e) {
    "object" == typeof exports && "undefined" != typeof module ? module.exports = e() : "function" == typeof define && define.amd ? define(e) : (t || self).Lenis = e()
}(this, function() {
    function t(t, e) {
        for (var i = 0; i < e.length; i++) {
            var o = e[i];
            o.enumerable = o.enumerable || !1,
            o.configurable = !0,
            "value"in o && (o.writable = !0),
            Object.defineProperty(t, "symbol" == typeof (n = function(t, e) {
                if ("object" != typeof t || null === t)
                    return t;
                var i = t[Symbol.toPrimitive];
                if (void 0 !== i) {
                    var o = i.call(t, "string");
                    if ("object" != typeof o)
                        return o;
                    throw new TypeError("@@toPrimitive must return a primitive value.")
                }
                return String(t)
            }(o.key)) ? n : String(n), o)
        }
        var n
    }
    function e(e, i, o) {
        return i && t(e.prototype, i),
        o && t(e, o),
        Object.defineProperty(e, "prototype", {
            writable: !1
        }),
        e
    }
    function i() {
        return i = Object.assign ? Object.assign.bind() : function(t) {
            for (var e = 1; e < arguments.length; e++) {
                var i = arguments[e];
                for (var o in i)
                    Object.prototype.hasOwnProperty.call(i, o) && (t[o] = i[o])
            }
            return t
        }
        ,
        i.apply(this, arguments)
    }
    function o(t, e, i) {
        return Math.max(t, Math.min(e, i))
    }
    var n = /*#__PURE__*/
    function() {
        function t() {}
        var e = t.prototype;
        return e.advance = function(t) {
            var e, i, n, s;
            if (this.isRunning) {
                var r = !1;
                if (this.lerp)
                    this.value = (i = this.value,
                    n = this.to,
                    (1 - (s = 1 - Math.exp(-60 * this.lerp * t))) * i + s * n),
                    Math.round(this.value) === this.to && (this.value = this.to,
                    r = !0);
                else {
                    this.currentTime += t;
                    var l = o(0, this.currentTime / this.duration, 1)
                      , h = (r = l >= 1) ? 1 : this.easing(l);
                    this.value = this.from + (this.to - this.from) * h
                }
                null == (e = this.onUpdate) || e.call(this, this.value, {
                    completed: r
                }),
                r && this.stop()
            }
        }
        ,
        e.stop = function() {
            this.isRunning = !1
        }
        ,
        e.fromTo = function(t, e, i) {
            var o = i.lerp
              , n = void 0 === o ? .1 : o
              , s = i.duration
              , r = void 0 === s ? 1 : s
              , l = i.easing
              , h = void 0 === l ? function(t) {
                return t
            }
            : l
              , a = i.onUpdate;
            this.from = this.value = t,
            this.to = e,
            this.lerp = n,
            this.duration = r,
            this.easing = h,
            this.currentTime = 0,
            this.isRunning = !0,
            this.onUpdate = a
        }
        ,
        t
    }()
      , s = /*#__PURE__*/
    function() {
        function t(t) {
            var e, i, o = this, n = void 0 === t ? {} : t, s = n.wrapper, r = n.content, l = n.autoResize, h = void 0 === l || l;
            if (this.resize = function() {
                o.onWrapperResize(),
                o.onContentResize()
            }
            ,
            this.onWrapperResize = function() {
                o.wrapper === window ? (o.width = window.innerWidth,
                o.height = window.innerHeight) : (o.width = o.wrapper.clientWidth,
                o.height = o.wrapper.clientHeight)
            }
            ,
            this.onContentResize = function() {
                o.scrollHeight = o.content.scrollHeight,
                o.scrollWidth = o.content.scrollWidth
            }
            ,
            this.wrapper = s,
            this.content = r,
            h) {
                var a = (e = this.resize,
                function() {
                    var t = arguments
                      , o = this;
                    clearTimeout(i),
                    i = setTimeout(function() {
                        e.apply(o, t)
                    }, 250)
                }
                );
                this.wrapper !== window && (this.wrapperResizeObserver = new ResizeObserver(a),
                this.wrapperResizeObserver.observe(this.wrapper)),
                this.contentResizeObserver = new ResizeObserver(a),
                this.contentResizeObserver.observe(this.content)
            }
            this.resize()
        }
        return t.prototype.destroy = function() {
            var t, e;
            null == (t = this.wrapperResizeObserver) || t.disconnect(),
            null == (e = this.contentResizeObserver) || e.disconnect()
        }
        ,
        e(t, [{
            key: "limit",
            get: function() {
                return {
                    x: this.scrollWidth - this.width,
                    y: this.scrollHeight - this.height
                }
            }
        }]),
        t
    }()
      , r = /*#__PURE__*/
    function() {
        function t(t, e) {
            var i = this
              , n = e.wheelMultiplier
              , s = void 0 === n ? 1 : n
              , r = e.touchMultiplier
              , l = void 0 === r ? 2 : r
              , h = e.normalizeWheel
              , a = void 0 !== h && h;
            this.onTouchStart = function(t) {
                var e = t.targetTouches ? t.targetTouches[0] : t
                  , o = e.clientY;
                i.touchStart.x = e.clientX,
                i.touchStart.y = o,
                i.lastDelta = {
                    x: 0,
                    y: 0
                }
            }
            ,
            this.onTouchMove = function(t) {
                var e = t.targetTouches ? t.targetTouches[0] : t
                  , o = e.clientX
                  , n = e.clientY
                  , s = -(o - i.touchStart.x) * i.touchMultiplier
                  , r = -(n - i.touchStart.y) * i.touchMultiplier;
                i.touchStart.x = o,
                i.touchStart.y = n,
                i.lastDelta = {
                    x: s,
                    y: r
                },
                i.emitter.emit("scroll", {
                    type: "touch",
                    deltaX: s,
                    deltaY: r,
                    event: t
                })
            }
            ,
            this.onTouchEnd = function(t) {
                i.emitter.emit("scroll", {
                    type: "touch",
                    inertia: !0,
                    deltaX: i.lastDelta.x,
                    deltaY: i.lastDelta.y,
                    event: t
                })
            }
            ,
            this.onWheel = function(t) {
                var e = t.deltaX
                  , n = t.deltaY;
                i.normalizeWheel && (e = o(-100, e, 100),
                n = o(-100, n, 100)),
                i.emitter.emit("scroll", {
                    type: "wheel",
                    deltaX: e *= i.wheelMultiplier,
                    deltaY: n *= i.wheelMultiplier,
                    event: t
                })
            }
            ,
            this.element = t,
            this.wheelMultiplier = s,
            this.touchMultiplier = l,
            this.normalizeWheel = a,
            this.touchStart = {
                x: null,
                y: null
            },
            this.emitter = {
                events: {},
                emit: function(t) {
                    for (var e = this.events[t] || [], i = 0, o = e.length; i < o; i++)
                        e[i].apply(e, [].slice.call(arguments, 1))
                },
                on: function(t, e) {
                    var i, o = this;
                    return (null == (i = this.events[t]) ? void 0 : i.push(e)) || (this.events[t] = [e]),
                    function() {
                        var i;
                        o.events[t] = null == (i = o.events[t]) ? void 0 : i.filter(function(t) {
                            return e !== t
                        })
                    }
                }
            },
            this.element.addEventListener("wheel", this.onWheel, {
                passive: !1
            }),
            this.element.addEventListener("touchstart", this.onTouchStart, {
                passive: !1
            }),
            this.element.addEventListener("touchmove", this.onTouchMove, {
                passive: !1
            }),
            this.element.addEventListener("touchend", this.onTouchEnd, {
                passive: !1
            })
        }
        var e = t.prototype;
        return e.on = function(t, e) {
            return this.emitter.on(t, e)
        }
        ,
        e.destroy = function() {
            this.emitter.events = {},
            this.element.removeEventListener("wheel", this.onWheel, {
                passive: !1
            }),
            this.element.removeEventListener("touchstart", this.onTouchStart, {
                passive: !1
            }),
            this.element.removeEventListener("touchmove", this.onTouchMove, {
                passive: !1
            }),
            this.element.removeEventListener("touchend", this.onTouchEnd, {
                passive: !1
            })
        }
        ,
        t
    }()
      , l = /*#__PURE__*/
    function() {
        function t(t) {
            var e = this
              , o = void 0 === t ? {} : t
              , l = o.direction
              , h = o.gestureDirection
              , a = o.mouseMultiplier
              , c = o.smooth
              , u = o.wrapper
              , p = void 0 === u ? window : u
              , d = o.content
              , v = void 0 === d ? document.documentElement : d
              , m = o.wheelEventsTarget
              , f = void 0 === m ? p : m
              , g = o.smoothWheel
              , S = void 0 === g ? null == c || c : g
              , y = o.smoothTouch
              , w = void 0 !== y && y
              , T = o.syncTouch
              , b = void 0 !== T && T
              , z = o.syncTouchLerp
              , M = void 0 === z ? .1 : z
              , L = o.touchInertiaMultiplier
              , E = void 0 === L ? 35 : L
              , O = o.duration
              , R = o.easing
              , W = void 0 === R ? function(t) {
                return Math.min(1, 1.001 - Math.pow(2, -10 * t))
            }
            : R
              , _ = o.lerp
              , k = void 0 === _ ? O ? null : .1 : _
              , x = o.infinite
              , H = void 0 !== x && x
              , j = o.orientation
              , D = void 0 === j ? null != l ? l : "vertical" : j
              , X = o.gestureOrientation
              , Y = void 0 === X ? null != h ? h : "vertical" : X
              , P = o.touchMultiplier
              , C = void 0 === P ? 1 : P
              , U = o.wheelMultiplier
              , A = void 0 === U ? null != a ? a : 1 : U
              , I = o.normalizeWheel
              , V = void 0 !== I && I
              , q = o.autoResize
              , B = void 0 === q || q;
            this.onVirtualScroll = function(t) {
                var o = t.type
                  , n = t.inertia
                  , s = t.deltaX
                  , r = t.deltaY
                  , l = t.event;
                if (!l.ctrlKey) {
                    var h = "touch" === o
                      , a = "wheel" === o;
                    if (!("vertical" === e.options.gestureOrientation && 0 === r || "horizontal" === e.options.gestureOrientation && 0 === s || h && "vertical" === e.options.gestureOrientation && 0 === e.scroll && !e.options.infinite && r <= 0 || l.composedPath().find(function(t) {
                        return null == t || null == t.hasAttribute ? void 0 : t.hasAttribute("data-lenis-prevent")
                    })))
                        if (e.isStopped || e.isLocked)
                            l.preventDefault();
                        else {
                            if (e.isSmooth = (e.options.smoothTouch || e.options.syncTouch) && h || e.options.smoothWheel && a,
                            !e.isSmooth)
                                return e.isScrolling = !1,
                                void e.animate.stop();
                            l.preventDefault();
                            var c = r;
                            "both" === e.options.gestureOrientation ? c = Math.abs(r) > Math.abs(s) ? r : s : "horizontal" === e.options.gestureOrientation && (c = s);
                            var u = h && e.options.syncTouch
                              , p = h && n && Math.abs(c) > 1;
                            p && (c = e.velocity * e.options.touchInertiaMultiplier),
                            e.scrollTo(e.targetScroll + c, i({
                                programmatic: !1
                            }, u && {
                                lerp: p ? e.syncTouchLerp : .4
                            }))
                        }
                }
            }
            ,
            this.onScroll = function() {
                if (!e.isScrolling) {
                    var t = e.animatedScroll;
                    e.animatedScroll = e.targetScroll = e.actualScroll,
                    e.velocity = 0,
                    e.direction = Math.sign(e.animatedScroll - t),
                    e.emit()
                }
            }
            ,
            l && console.warn("Lenis: `direction` option is deprecated, use `orientation` instead"),
            h && console.warn("Lenis: `gestureDirection` option is deprecated, use `gestureOrientation` instead"),
            a && console.warn("Lenis: `mouseMultiplier` option is deprecated, use `wheelMultiplier` instead"),
            c && console.warn("Lenis: `smooth` option is deprecated, use `smoothWheel` instead"),
            window.lenisVersion = "1.0.14",
            p !== document.documentElement && p !== document.body || (p = window),
            this.options = {
                wrapper: p,
                content: v,
                wheelEventsTarget: f,
                smoothWheel: S,
                smoothTouch: w,
                syncTouch: b,
                syncTouchLerp: M,
                touchInertiaMultiplier: E,
                duration: O,
                easing: W,
                lerp: k,
                infinite: H,
                gestureOrientation: Y,
                orientation: D,
                touchMultiplier: C,
                wheelMultiplier: A,
                normalizeWheel: V,
                autoResize: B
            },
            this.dimensions = new s({
                wrapper: p,
                content: v,
                autoResize: B
            }),
            this.rootElement.classList.add("lenis"),
            this.velocity = 0,
            this.isStopped = !1,
            this.isSmooth = S || w,
            this.isScrolling = !1,
            this.targetScroll = this.animatedScroll = this.actualScroll,
            this.animate = new n,
            this.emitter = {
                events: {},
                emit: function(t) {
                    for (var e = this.events[t] || [], i = 0, o = e.length; i < o; i++)
                        e[i].apply(e, [].slice.call(arguments, 1))
                },
                on: function(t, e) {
                    var i, o = this;
                    return (null == (i = this.events[t]) ? void 0 : i.push(e)) || (this.events[t] = [e]),
                    function() {
                        var i;
                        o.events[t] = null == (i = o.events[t]) ? void 0 : i.filter(function(t) {
                            return e !== t
                        })
                    }
                }
            },
            this.options.wrapper.addEventListener("scroll", this.onScroll, {
                passive: !1
            }),
            this.virtualScroll = new r(f,{
                touchMultiplier: C,
                wheelMultiplier: A,
                normalizeWheel: V
            }),
            this.virtualScroll.on("scroll", this.onVirtualScroll)
        }
        var l = t.prototype;
        return l.destroy = function() {
            this.emitter.events = {},
            this.options.wrapper.removeEventListener("scroll", this.onScroll, {
                passive: !1
            }),
            this.virtualScroll.destroy(),
            this.dimensions.destroy(),
            this.rootElement.classList.remove("lenis"),
            this.rootElement.classList.remove("lenis-smooth"),
            this.rootElement.classList.remove("lenis-scrolling"),
            this.rootElement.classList.remove("lenis-stopped")
        }
        ,
        l.on = function(t, e) {
            return this.emitter.on(t, e)
        }
        ,
        l.off = function(t, e) {
            var i;
            this.emitter.events[t] = null == (i = this.emitter.events[t]) ? void 0 : i.filter(function(t) {
                return e !== t
            })
        }
        ,
        l.setScroll = function(t) {
            this.isHorizontal ? this.rootElement.scrollLeft = t : this.rootElement.scrollTop = t
        }
        ,
        l.resize = function() {
            this.dimensions.resize()
        }
        ,
        l.emit = function() {
            this.emitter.emit("scroll", this)
        }
        ,
        l.reset = function() {
            this.isLocked = !1,
            this.isScrolling = !1,
            this.velocity = 0,
            this.animate.stop()
        }
        ,
        l.start = function() {
            this.isStopped = !1,
            this.reset()
        }
        ,
        l.stop = function() {
            this.isStopped = !0,
            this.animate.stop(),
            this.reset()
        }
        ,
        l.raf = function(t) {
            var e = t - (this.time || t);
            this.time = t,
            this.animate.advance(.001 * e)
        }
        ,
        l.scrollTo = function(t, e) {
            var i = this
              , n = void 0 === e ? {} : e
              , s = n.offset
              , r = void 0 === s ? 0 : s
              , l = n.immediate
              , h = void 0 !== l && l
              , a = n.lock
              , c = void 0 !== a && a
              , u = n.duration
              , p = void 0 === u ? this.options.duration : u
              , d = n.easing
              , v = void 0 === d ? this.options.easing : d
              , m = n.lerp
              , f = void 0 === m ? !p && this.options.lerp : m
              , g = n.onComplete
              , S = void 0 === g ? null : g
              , y = n.force
              , w = n.programmatic
              , T = void 0 === w || w;
            if (!this.isStopped || void 0 !== y && y) {
                if (["top", "left", "start"].includes(t))
                    t = 0;
                else if (["bottom", "right", "end"].includes(t))
                    t = this.limit;
                else {
                    var b, z;
                    if ("string" == typeof t ? z = document.querySelector(t) : null != (b = t) && b.nodeType && (z = t),
                    z) {
                        if (this.options.wrapper !== window) {
                            var M = this.options.wrapper.getBoundingClientRect();
                            r -= this.isHorizontal ? M.left : M.top
                        }
                        var L = z.getBoundingClientRect();
                        t = (this.isHorizontal ? L.left : L.top) + this.animatedScroll
                    }
                }
                if ("number" == typeof t) {
                    if (t += r,
                    t = Math.round(t),
                    this.options.infinite ? T && (this.targetScroll = this.animatedScroll = this.scroll) : t = o(0, t, this.limit),
                    h)
                        return this.animatedScroll = this.targetScroll = t,
                        this.setScroll(this.scroll),
                        this.reset(),
                        this.emit(),
                        void (null == S || S());
                    if (!T) {
                        if (t === this.targetScroll)
                            return;
                        this.targetScroll = t
                    }
                    this.animate.fromTo(this.animatedScroll, t, {
                        duration: p,
                        easing: v,
                        lerp: f,
                        onUpdate: function(t, e) {
                            var o = e.completed;
                            c && (i.isLocked = !0),
                            i.isScrolling = !0,
                            i.velocity = t - i.animatedScroll,
                            i.direction = Math.sign(i.velocity),
                            i.animatedScroll = t,
                            i.setScroll(i.scroll),
                            T && (i.targetScroll = t),
                            o && (c && (i.isLocked = !1),
                            requestAnimationFrame(function() {
                                i.isScrolling = !1
                            }),
                            i.velocity = 0,
                            null == S || S()),
                            i.emit()
                        }
                    })
                }
            }
        }
        ,
        e(t, [{
            key: "rootElement",
            get: function() {
                return this.options.wrapper === window ? this.options.content : this.options.wrapper
            }
        }, {
            key: "limit",
            get: function() {
                return this.isHorizontal ? this.dimensions.limit.x : this.dimensions.limit.y
            }
        }, {
            key: "isHorizontal",
            get: function() {
                return "horizontal" === this.options.orientation
            }
        }, {
            key: "actualScroll",
            get: function() {
                return this.isHorizontal ? this.rootElement.scrollLeft : this.rootElement.scrollTop
            }
        }, {
            key: "scroll",
            get: function() {
                return this.options.infinite ? (this.animatedScroll % (t = this.limit) + t) % t : this.animatedScroll;
                var t
            }
        }, {
            key: "progress",
            get: function() {
                return 0 === this.limit ? 1 : this.scroll / this.limit
            }
        }, {
            key: "isSmooth",
            get: function() {
                return this.__isSmooth
            },
            set: function(t) {
                this.__isSmooth !== t && (this.rootElement.classList.toggle("lenis-smooth", t),
                this.__isSmooth = t)
            }
        }, {
            key: "isScrolling",
            get: function() {
                return this.__isScrolling
            },
            set: function(t) {
                this.__isScrolling !== t && (this.rootElement.classList.toggle("lenis-scrolling", t),
                this.__isScrolling = t)
            }
        }, {
            key: "isStopped",
            get: function() {
                return this.__isStopped
            },
            set: function(t) {
                this.__isStopped !== t && (this.rootElement.classList.toggle("lenis-stopped", t),
                this.__isStopped = t)
            }
        }]),
        t
    }();
    return l
});

;jQuery(function($) {
    window.sn_marquee = {
        setup: function() {
            $('*[data-marquee]').each(function(a, b) {
                var _content = $(b).find('*[data-marquee-content]');
                _content.after('<div class="clone" aria-hidden="true">' + _content.html() + _content.html() + '</div>');
            });
            this.refresh();
        },
        refresh: function() {
            $('*[data-marquee-content]').each(function(a, b) {
                $(b).closest('*[data-marquee]').css('--marquee-width', $(b).width() + 'px');
                $(b).closest('*[data-marquee]').addClass('is-set-up');
            });
        }
    }
    $(document).on('document:ready', function() {
        if ($('*[data-marquee]').length)
            window.sn_marquee.setup();
    });
    $(window).on('load resize', function() {
        if ($('*[data-marquee]').length)
            window.sn_marquee.refresh();
    });
    $(document).on('document:ready window:resize window:load', function() {
        $('.module-large-image-with-ticker').each(function(a, b) {
            $(b).css('--module-height', $(b).height() + 'px');
        });
    });
});
;jQuery(function($) {
    $(document).on('document:leave', function() {
        $('.module-slider-teaser .splide').each(function(a, b) {
            var _splide = $(b).data('splide');
            _splide.destroy(true);
        });
    });
    $(document).on('document:ready:once transition:finished', function() {
        $('.module-slider-teaser .splide').each(function(a, b) {
            $(b).find('img[loading="lazy"]').attr('loading', 'eager');
            var _splide = new Splide($(b).get(0),{
                type: 'slide',
                autoHeight: true,
                autoWidth: true,
                arrows: false,
                drag: (Modernizr.touchevents ? false : false),
                waitForTransition: false,
                swipeDistanceThreshold: 2000,
                flickVelocityThreshold: 0,
                flickPower: 300,
                flickMaxPages: 1,
                pagination: false,
                speed: 2000,
                focus: 'center',
                easing: 'cubic-bezier(0.075, 0.820, 0.165, 1)',
                gap: 'var(--slide-gap)',
                updateOnMove: true,
                padding: {
                    left: 0,
                    right: 0,
                },
                trimSpace: true,
            });
            _splide.on('move move_', function(newIndex, oldIndex, destIndex) {
                var _module = $(b).closest('.module');
                var _position = 'start';
                if (newIndex != 0)
                    _position = 'inbetween';
                if (newIndex >= (_splide.length - _splide.options.perPage))
                    _position = 'end';
                _module.attr('data-splide-position', _position);
                var _current_count = newIndex + 1;
                if (_current_count.toString().length == 1)
                    _current_count = '0' + _current_count;
                _module.find('.slide-counter .current').text(_current_count);
                _module.find('.btn-slide-page').removeClass('current');
                _module.find('.btn-slide-page').eq(newIndex).addClass('current');
                _module.find('.splide__slide').removeClass('sn-is-active');
                _module.find('.splide__slide').eq(destIndex).addClass('sn-is-active');
                _module.addClass('is-moving');
            });
            _splide.on('moved moved_', function(newIndex, oldIndex, destIndex) {
                var _module = $(b).closest('.module');
                var _caption = _module.find('.splide__slide').eq(newIndex).find('figcaption');
                _module.find('.slideshow-captions .caption > div').html(_caption.html());
                _module.removeClass('is-moving');
            });
            _splide.mount();
            $(b).data('splide', _splide);
        });
    });
    $(document).on('click', '.module-slider-teaser .slider-nav .btn-next, .module-slider-teaser .slider-nav .btn-prev', function(e) {
        e.preventDefault();
        var _splide_element = $(this).closest('.module').find('.splide');
        if (_splide_element)
            _splide = _splide_element.data('splide');
        _splide_element.find('img[loading="lazy"]').attr('loading', 'eager');
        _splide.go($(this).is('.btn-next') ? '+' : '-');
    });
    $(document).on('click', '.module-slider-teaser .slider-pages button', function(e) {
        e.preventDefault();
        var _splide_element = $(this).closest('.module').find('.splide');
        if (_splide_element)
            _splide = _splide_element.data('splide');
        _splide_element.find('img[loading="lazy"]').attr('loading', 'eager');
        _splide.go($(this).closest('li').index());
    });
});
;jQuery(function($) {
    $(document).on('click', '.module-video-teaser .btn-b', function(e) {
        e.preventDefault();
        $('html').addClass('is-forced-scrolling');
        $.scrollTo($('.module-full-bleed-copy.has-button'), {
            duration: 1000,
            easing: 'easeInOutExpo',
            onAfter: function() {
                $('html').removeClass('is-forced-scrolling');
            },
            fail: function() {
                $('html').removeClass('is-forced-scrolling');
            }
        });
    });
});
;jQuery.noConflict();
jQuery(function($) {
    var _is_dev = true;
    var is_chrome = navigator.userAgent.indexOf('Chrome') > -1;
    var is_explorer = navigator.userAgent.indexOf('MSIE') > -1 || navigator.userAgent.indexOf('Trident') > -1 || navigator.userAgent.indexOf('Edge') > -1;
    var is_firefox = navigator.userAgent.indexOf('Firefox') > -1;
    var is_safari = navigator.userAgent.indexOf("Safari") > -1;
    var is_opera = navigator.userAgent.indexOf("Presto") > -1;
    if ((is_chrome) && (is_safari)) {
        is_safari = false;
    }
    $('html').addClass(((is_firefox) ? 'firefox ' : '') + ((is_chrome) ? 'chrome ' : '') + ((is_safari) ? 'safari ' : '') + ((is_explorer) ? 'explorer ' : ''));
    $(window).on('resize', function() {
        $(document).trigger('window:resize');
    });
    $(window).on('load', function() {
        $(document).trigger('window:load');
    });
    Modernizr.addTest('highresdisplay', function() {
        if (window.matchMedia) {
            var mq = window.matchMedia("only screen and (-moz-min-device-pixel-ratio: 1.3), only screen and (-o-min-device-pixel-ratio: 2.6/2), only screen and (-webkit-min-device-pixel-ratio: 1.3), only screen  and (min-device-pixel-ratio: 1.3), only screen and (min-resolution: 1.3dppx)");
            if (mq && mq.matches) {
                return true;
            }
        }
    });
    Modernizr.addTest('mobile', function() {
        if (window.innerHeight < 800 && Modernizr.mq('only screen and (max-width: 500px)') && Modernizr.highresdisplay && Modernizr.touchevents) {
            return true;
        }
    });
    function iosvhissue() {
        $('style#iosvhissue').remove();
        $('html').removeClass('no-iosvhissue iosvhissue');
        var _t = $('<div style="position:fixed;top:0;left:0;height:100vh;" />');
        $('body').append(_t);
        var _t_height = _t.height();
        $(_t).remove();
        if (window.innerHeight != _t_height) {
            $('<style type="text/css" id="iosvhissue">:root { --ios-vh-issue: ' + (_t_height - window.innerHeight) + 'px; }</style>').appendTo('head');
            $('html').addClass('iosvhissue');
            return true;
        } else {
            $('html').addClass('no-iosvhissue');
        }
    }
    iosvhissue();
    function scrollbarwidthissue() {
        $('html').removeClass('no-scrollbarwidthissue scrollbarwidthissue');
        var _scrollbar_width = window.innerWidth - document.documentElement.clientWidth;
        if (_scrollbar_width > 0) {
            $('html').addClass('scrollbarwidthissue');
        } else {
            $('html').addClass('no-scrollbarwidthissue');
        }
        $('html').css('--scrollbar-width', _scrollbar_width + 'px');
    }
    scrollbarwidthissue();
    var supportsFn = (window.CSS && window.CSS.supports.bind(window.CSS)) || (window.supportsCSS);
    Modernizr.addTest('customproperties', !!supportsFn && supportsFn('color', 'var(--f)'));
    if ($('body').is('.logged-in') && _is_dev) {
        window.setInterval(function() {
            $.ajax($('body').data('ajax-url'), {
                data: 'action=css',
                dataType: 'json',
                context: $(this),
                complete: function(t) {
                    var _data = t.responseJSON;
                    $.each(_data, function(a, b) {
                        $('link[href*="' + b + '"]').each(function(a, b) {
                            $(b).attr('href', $(b).attr('href') + '&v=' + Date.now());
                        });
                    });
                }
            });
        }, 1000);
    }
    function _enhance_cookiebot_tables() {
        $('.CookieDeclarationTable:not(.is-enhanced), .CybotCookiebotDialogDetailBodyContentCookieTypeTable:not(.is-enhanced)').each(function(a, b) {
            var _values = [];
            $(b).find('thead th').each(function(c, d) {
                _values.push($(d).html());
            });
            $(b).find('tbody tr').each(function(c, d) {
                $(d).find('td').each(function(e, f) {
                    $(f).attr('data-label', _values[e]);
                });
            });
            $(b).addClass('is-enhanced CookieDeclarationTable');
        });
    }
    _enhance_cookiebot_tables();
    $(window).on('load', _enhance_cookiebot_tables);
    $(window).on('CookiebotOnDialogDisplay', _enhance_cookiebot_tables);
    $(window).on('CookiebotOnTagsExecuted CookiebotOnAccept', function() {
        window.setTimeout(function() {
            $(document).trigger('cookiebot:accepted');
        }, 500);
    });
    $(window).on('CookiebotOnDecline', function() {
        window.setTimeout(function() {
            $(document).trigger('cookiebot:declined');
        }, 500);
    });
    $(document).on('barba:finished', function() {
        if (typeof Cookiebot !== 'undefined') {
            Cookiebot.runScripts();
        }
    });
    $(document).on('cookiebot:accepted cookiebot:declined', function() {
        $('.cookieconsent-placeholder').each(function(a, b) {
            if ($(b).is(':visible')) {
                $(b).attr('data-accepted', 'false');
            } else {
                $(b).attr('data-accepted', 'true');
            }
        });
    });
    $(document).on('click', '.btn-cookie-settings', function(e) {
        e.preventDefault();
        if (typeof Cookiebot !== 'undefined')
            Cookiebot.show();
    });
    $(document).on('barba:finished', function() {
        if ($('script#CookieDeclaration').length) {
            window.setTimeout(function() {
                Cookiebot.getScript($('script#CookieDeclaration').attr('src'));
                window.setTimeout(function() {
                    _enhance_cookiebot_tables();
                }, 1000);
            }, 500);
        }
    });
    $(document).on('barba:finished', function() {
        if ($('.wpcf7-form').length) {
            $('.wpcf7-form').each(function(a, b) {
                wpcf7.init($(b).get(0));
            });
        }
    });
    $(document).on('document:ready', function() {
        if ($('.wpcf7-form').length) {
            $('.wpcf7').on('wpcf7submit', function(e) {
                var _this = $(this);
                $(this).removeClass('is-loading');
                $(this).find('.form-list > li').removeClass('error');
                window.setTimeout(function() {
                    _this.find('.wpcf7-not-valid').each(function(a, b) {
                        $(b).closest('li').addClass('error');
                    });
                }, 200);
                _spinner.hide($(this).find('.submit button'));
            });
            $('.wpcf7').on('wpcf7mailsent', function(e) {
                $(this).closest('.module').find('.success-copy').slideDown();
                $(this).find('.wpcf7-form.sent .form-wrap').slideUp(function() {
                    $.scrollTo($(this).closest('.wpcf7-form'), {
                        duration: 500,
                        axis: 'y',
                        easing: 'easeInOutExpo',
                        offset: -300
                    });
                });
            });
            $('.wpcf7 .submit button').click(function(e) {
                $(this).closest('.wpcf7').addClass('is-loading');
                _spinner.show(this);
            });
        }
    });
    $(document).on('click', '.btn-menu', function(e) {
        e.preventDefault();
        if ($('body').is('.menu')) {
            $(this).attr('aria-expanded', 'false');
            $('body').addClass('menu-closing');
            window.setTimeout(function() {
                $('body').removeClass('menu-closing');
            }, 500);
        } else {
            $(this).attr('aria-expanded', 'true');
        }
        $('body').toggleClass('menu');
        $(window).resize();
    });
    $(document).on('keyup', function(e) {
        if (e.which == 27 && $('body').is('.menu')) {
            $('.btn-menu').first().trigger('click');
        }
    });
    var _toggle_scroll_classes = function() {
        if (!$('body').is('.scrolled-locked') && !$('body').is('.scrolled-locked-responsive')) {
            var _scrolltop = $(window).scrollTop();
            if (_scrolltop > (window.innerHeight)) {
                $('body:not(.scrolled-2)').addClass('scrolled-2');
            } else {
                $('body.scrolled-2').removeClass('scrolled-2');
            }
            if (_scrolltop > (window.innerHeight / 2)) {
                $('body:not(.scrolled-1)').addClass('scrolled-1');
            } else {
                $('body.scrolled-1').removeClass('scrolled-1');
            }
        }
    }
    $(window).scroll($.throttle(10, _toggle_scroll_classes)).scroll();
    $(document).on('click', '.btn-back-to-top', function(e) {
        e.preventDefault();
        $('html').addClass('is-forced-scrolling');
        $.scrollTo(0, {
            duration: 1000,
            easing: 'easeInOutExpo',
            onAfter: function() {
                $('html').removeClass('is-forced-scrolling');
            },
            fail: function() {
                $('html').removeClass('is-forced-scrolling');
            }
        });
    });
    var _is_resizing = false;
    $(window).on('resize', function(e) {
        if (e.isTrigger)
            return false;
        $('body').addClass('is-resizing');
        window.clearTimeout(_is_resizing);
        _is_resizing = false;
        _is_resizing = window.setTimeout(function() {
            $('body').removeClass('is-resizing');
        }, 300);
    });
    $(document).on('isonscreen:ready barba:finished', function() {
        if (Modernizr.objectfit) {
            $('[data-ios]').each(function(a, b) {
                var _ios_items = $(b).find('[data-ios-item]');
                var _ios_items_length = _ios_items.length;
                _ios_items.each(function(c, d) {
                    $(d).addClass('ios-item-' + (c + 1)).css('--ios-item-index', c).css('--ios-random', Math.floor(Math.random() * Math.floor(_ios_items_length)));
                });
            });
            $('[data-ios]').addClass('is-set-up').onScreen({
                doIn: function() {
                    $(this).addClass('is-on-screen');
                    if ($(this).data('ios-function') == 'count') {
                        $(this).data('ios-function', '');
                    }
                    if ($(this).data('ios-function') == 'lazy-load-images') {
                        $(this).data('ios-function', '');
                        $(this).find('img[loading="lazy"]').attr('loading', 'eager');
                    }
                },
                tolerance: $(window).height() / 6,
                toggleClass: '',
            });
            $('[data-ios]:in-viewport').each(function(a, b) {
                $(this).addClass('is-on-screen');
            });
            window.setTimeout(function() {
                $(window).trigger('scroll');
            }, 500);
        } else {
            $('[data-ios]').removeAttr('data-ios');
        }
    });
    window.setTimeout(function() {
        $(document).trigger('isonscreen:ready');
    }, 1000);
    window._basicscroll_instances = [];
    $(document).on('document:ready:once transition:almostfinished', function() {
        $('*[data-basic-scroll="parallax-y"]').each(function(a, b) {
            var instance = basicScroll.create({
                elem: b,
                from: 'top-bottom',
                to: 'bottom-top',
                direct: true,
                props: {
                    '--parallax-y': {
                        from: '1',
                        to: '-1',
                    },
                }
            });
            instance.start();
            _basicscroll_instances.push(instance);
        });
        $('*[data-basic-scroll="hero"]').each(function(a, b) {
            var instance = basicScroll.create({
                elem: b,
                from: 'top-top',
                to: 'bottom-middle',
                direct: $('header.main').get(0),
                props: {
                    '--hero-y': {
                        from: 0,
                        to: 1,
                        timing: 'cubicOut',
                    },
                }
            });
            instance.start();
            _basicscroll_instances.push(instance);
        });
    });
    function _update_basicscroll_instances() {
        $.each(_basicscroll_instances, function(a, b) {
            b.calculate();
            b.update();
        });
    }
    $(window).on('load resize', function() {
        _update_basicscroll_instances();
    });
    $(document).on('images:loaded', function() {
        _update_basicscroll_instances();
    });
    $(document).on('document:leave', function() {
        $.each(_basicscroll_instances, function(a, b) {
            b.destroy();
        });
        _basicscroll_instances = [];
    });
    $(document).on('document:ready:once lenis:restart overlay:closed', function() {
        window.sn_lenis = new Lenis({
            duration: 1.2,
        });
        if (typeof window.sn_lenis_raf === 'undefined') {
            window.sn_lenis_raf = function(time) {
                window.sn_lenis.raf(time);
                requestAnimationFrame(window.sn_lenis_raf);
            }
            requestAnimationFrame(window.sn_lenis_raf);
        }
    });
    $(document).on('lenis:destroy overlay:ready', function() {
        if (typeof window.sn_lenis !== 'undefined')
            window.sn_lenis.destroy();
    });
    $(document).on('document:ready', function() {
        $('video[autoplay]').each(function(a, b) {
            var _promise = $(b).get(0).play();
            if (_promise !== undefined) {
                _promise.then(function() {}).catch(function(error) {});
            }
        });
    });
    function _track_pageview(_title, _location, _path) {
        if (typeof gtag === 'function' && typeof window.gtag_measurement_id !== 'undefined') {
            gtag('config', window.gtag_measurement_id, {
                'page_title': _title,
                'page_path': _path,
                'page_location': _location
            });
        }
        if (typeof gtag === 'undefined' && typeof dataLayer !== 'undefined') {
            dataLayer.push({
                event: 'pageview',
                page: {
                    path: _location,
                    title: _title
                }
            });
        }
        if (typeof _paq === 'object') {
            _paq.push(['setCustomUrl', _location]);
            _paq.push(['setDocumentTitle', _title]);
            _paq.push(['trackPageView']);
        }
    }
    function _track_event(_event_name) {
        if (typeof gtag === 'function' && typeof window.gtag_measurement_id !== 'undefined') {
            gtag('event', _event_name);
        }
        if (typeof gtag === 'undefined' && typeof dataLayer !== 'undefined') {
            dataLayer.push({
                event: _event_name
            });
        }
    }
    $(window).on('load', function() {
        $(document).trigger('images:loaded');
    });
    $(document).trigger('document:ready');
    $(document).trigger('document:ready:once');
    $(window).on('load', function() {
        $('body').attr('data-is-loading', 'false');
    })
    window.setTimeout(function() {
        if ($('body').is('.quick-onload') && $('body').is('[data-is-loading="true"]')) {
            $(window).trigger('load');
        }
    }, 150);
});
