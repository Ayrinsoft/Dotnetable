(function () {
    var form = document.getElementById('report-form');
    if (!form) return;
    var alertBox = document.getElementById('report-alert');
    var captchaHost = document.getElementById('report-captcha');
    var submitBtn = document.getElementById('report-submit');
    var challenge = null;
    var turnstileWidgetId = null;
    var turnstileScriptPromise = null;

    function showAlert(message, kind) {
        alertBox.innerHTML = message
            ? '<div class="alert alert-' + (kind || 'danger') + ' mb-3">' + escapeHtml(message) + '</div>'
            : '';
    }

    function escapeHtml(s) {
        var div = document.createElement('div');
        div.textContent = s;
        return div.innerHTML;
    }

    function captchaToken() {
        if (challenge && challenge.provider === 'turnstile') {
            return window.turnstile && turnstileWidgetId != null ? window.turnstile.getResponse(turnstileWidgetId) : null;
        }
        return challenge ? challenge.token : null;
    }

    function renderCaptcha() {
        captchaHost.innerHTML = '';
        if (!challenge) return;
        if (challenge.provider === 'turnstile' && challenge.siteKey) {
            var box = document.createElement('div');
            captchaHost.appendChild(box);
            var start = function () {
                turnstileWidgetId = window.turnstile.render(box, { sitekey: challenge.siteKey });
            };
            if (window.turnstile) start();
            else {
                if (!turnstileScriptPromise) {
                    turnstileScriptPromise = new Promise(function (resolve, reject) {
                        var script = document.createElement('script');
                        script.src = 'https://challenges.cloudflare.com/turnstile/v0/api.js?render=explicit';
                        script.onload = resolve;
                        script.onerror = reject;
                        document.head.appendChild(script);
                    });
                }
                turnstileScriptPromise.then(start).catch(function () {
                    captchaHost.innerHTML = '<div class="text-danger small">Could not load the verification challenge. Please reload the page.</div>';
                });
            }
            return;
        }
        captchaHost.innerHTML =
            '<label class="form-label">Solve the captcha</label>' +
            '<div class="d-flex align-items-center gap-2">' +
            '  <span>' + (challenge.svg || '') + '</span>' +
            '  <input type="text" class="form-control" style="max-width:100px" name="captchaAnswer" inputmode="numeric" autocomplete="off" placeholder="?" />' +
            '</div>';
    }

    function fetchCaptcha() {
        fetch('/Home/ContactCaptcha', { headers: { 'Accept': 'application/json' } })
            .then(function (r) { return r.ok ? r.json() : null; })
            .then(function (body) {
                challenge = body;
                if (!challenge) {
                    captchaHost.innerHTML = '<div class="text-danger small">Could not load the verification challenge. Please reload the page.</div>';
                    return;
                }
                renderCaptcha();
            })
            .catch(function () {
                captchaHost.innerHTML = '<div class="text-danger small">Could not load the verification challenge. Please reload the page.</div>';
            });
    }

    fetchCaptcha();

    form.addEventListener('submit', function (event) {
        event.preventDefault();
        showAlert(null);
        var data = new FormData(form);
        var payload = {
            reporterName: (data.get('reporterName') || '').toString().trim(),
            emailAddress: (data.get('emailAddress') || '').toString().trim(),
            kind: Number(data.get('kind') || 1),
            subject: (data.get('subject') || '').toString().trim(),
            messageBody: (data.get('messageBody') || '').toString().trim(),
            pageUrl: window.location.pathname + window.location.search,
            website: data.get('website') || '',
            captchaToken: captchaToken(),
            captchaAnswer: data.get('captchaAnswer') || '',
        };
        submitBtn.disabled = true;
        fetch('/Home/ReportSubmit', {
            method: 'POST',
            headers: window.dnAntiforgeryHeaders({ 'Content-Type': 'application/json' }),
            body: JSON.stringify(payload),
        })
            .then(function (r) { return r.json().catch(function () { return {}; }).then(function (body) { return { ok: r.ok, body: body }; }); })
            .then(function (result) {
                submitBtn.disabled = false;
                if (!result.ok) {
                    showAlert(result.body.message || 'Could not send your report. Please try again.');
                    fetchCaptcha();
                    return;
                }
                form.reset();
                showAlert(result.body.message || 'Your report has been sent.', 'success');
                fetchCaptcha();
            })
            .catch(function () {
                submitBtn.disabled = false;
                showAlert('Could not send your report. Please try again.');
            });
    });
})();
