(function () {
    'use strict';

    var currentPath = window.location.pathname.toLowerCase().replace(/\/$/, '') || '/';
    var navLinks = document.querySelectorAll('#mainNav .nav-link');
    for (var i = 0; i < navLinks.length; i++) {
        var href = navLinks[i].getAttribute('href');
        if (href) {
            var linkPath = href.toLowerCase().replace(/\/$/, '') || '/';
            if (linkPath === currentPath) {
                navLinks[i].classList.add('active');
                navLinks[i].setAttribute('aria-current', 'page');
            }
        }
    }
})();

// Product console tabs (home hero)
(function () {
    var root = document.getElementById('console');
    if (!root) return;
    var tabs = root.querySelectorAll('[role="tab"]');
    function show(tab) {
        tabs.forEach(function (t) {
            var on = t === tab;
            t.classList.toggle('is-on', on);
            t.setAttribute('aria-selected', on ? 'true' : 'false');
            t.tabIndex = on ? 0 : -1;
            var pane = document.getElementById(t.getAttribute('aria-controls'));
            if (pane) { pane.classList.toggle('is-on', on); pane.hidden = !on; }
        });
    }
    tabs.forEach(function (t, i) {
        t.addEventListener('click', function () { show(t); });
        t.addEventListener('keydown', function (e) {
            var n = e.key === 'ArrowRight' ? i + 1 : e.key === 'ArrowLeft' ? i - 1 : -1;
            if (n < 0) return;
            var next = tabs[(n + tabs.length) % tabs.length];
            show(next); next.focus();
        });
    });
})();
