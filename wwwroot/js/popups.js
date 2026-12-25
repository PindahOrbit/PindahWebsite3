// Shows live pop-ups from /api/popups one at a time. Closing one remembers it in this browser for good.
(function () {
    'use strict';

    var STORAGE_KEY = 'pindah.popups.dismissed';

    var PLAIN_HTML =
        '<div class="modal-dialog modal-dialog-centered"><div class="modal-content">' +
        '<div class="modal-header"><h2 class="modal-title fs-4" id="sitePopupTitle"></h2>' +
        '<button type="button" class="btn-close" data-bs-dismiss="modal" aria-label="Close"></button></div>' +
        '<div class="modal-body"><p class="popup-message mb-0"></p></div>' +
        '<div class="modal-footer"><button type="button" class="btn btn-primary btn-sm" data-bs-dismiss="modal">Close</button></div>' +
        '</div></div>';

    var CHRISTMAS_HTML =
        '<div class="modal-dialog modal-dialog-centered"><div class="modal-content popup-christmas">' +
        '<button type="button" class="btn-close btn-close-white" data-bs-dismiss="modal" aria-label="Close"></button>' +
        '<img class="popup-art" src="/images/popups/christmas.svg" width="560" height="270" alt="">' +
        '<div class="popup-body"><p class="popup-kicker">Season\u2019s greetings from Pindah</p>' +
        '<h2 class="modal-title" id="sitePopupTitle"></h2>' +
        '<span class="popup-rule" aria-hidden="true"></span>' +
        '<p class="popup-message"></p>' +
        '<button type="button" class="btn btn-primary" data-bs-dismiss="modal">Thank you</button></div>' +
        '</div></div>';

    function dismissedIds() {
        try {
            return JSON.parse(localStorage.getItem(STORAGE_KEY)) || [];
        } catch (e) {
            return [];
        }
    }

    function dismiss(id) {
        try {
            localStorage.setItem(STORAGE_KEY, JSON.stringify(dismissedIds().concat(id)));
        } catch (e) { /* storage blocked: the pop-up shows again next visit */ }
    }

    function show(queue) {
        var popup = queue.shift();
        if (!popup) return;

        var el = document.createElement('div');
        el.className = 'modal fade';
        el.tabIndex = -1;
        el.setAttribute('aria-labelledby', 'sitePopupTitle');
        el.innerHTML = popup.theme === 'christmas' ? CHRISTMAS_HTML : PLAIN_HTML;
        el.querySelector('.modal-title').textContent = popup.title;
        el.querySelector('.popup-message').textContent = popup.message;
        document.body.appendChild(el);

        el.addEventListener('hidden.bs.modal', function () {
            dismiss(popup.id);
            el.remove();
            show(queue);
        });
        new bootstrap.Modal(el).show();
    }

    fetch('/api/popups?system=website')
        .then(function (res) { return res.ok ? res.json() : []; })
        .then(function (popups) {
            var seen = dismissedIds();
            show(popups.filter(function (p) { return seen.indexOf(p.id) === -1; }));
        })
        .catch(function (err) { console.warn('Pop-ups unavailable', err); });
})();
