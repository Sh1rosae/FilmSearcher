(function () {
    "use strict";
    document.addEventListener("DOMContentLoaded", function () {
        var closeConfirmEmailBtn = document.getElementById("closeConfirmEmailModal");
        if (closeConfirmEmailBtn) {
            closeConfirmEmailBtn.addEventListener("click", function () {
                document.getElementById("confirmEmailModal").classList.remove("open");
            });
        }
        var submitConfirmEmailBtn = document.getElementById("submitConfirmEmailBtn");
        if (submitConfirmEmailBtn) {
            submitConfirmEmailBtn.addEventListener("click", function () {
                var code = document.getElementById("emailCodeInput").value.trim();
                var token = document.querySelector("#confirmEmailForm input[name='__RequestVerificationToken']").value;
                if (!code) {
                    alert("Введите код подтверждения");
                    return;
                }
                submitConfirmEmailBtn.disabled = true;
                fetch('/Profile/ConfirmEmailChange', {
                    method: "POST",
                    headers: { "Content-Type": "application/x-www-form-urlencoded" },
                    body: "confirmationCode=" + encodeURIComponent(code) + "&__RequestVerificationToken=" + encodeURIComponent(token)
                }).then(function (response) { return response.json(); })
                    .then(function (data) {
                        if (data.success) {
                            alert("Email успешно изменён");
                            location.reload();
                        } else {
                            alert("Ошибка: " + (data.errors ? data.errors.join(", ") : "Неверный код"));
                        }
                    }).catch(function (err) {
                        console.error(err);
                        alert("Ошибка при подтверждении кода");
                    }).finally(function () { submitConfirmEmailBtn.disabled = false; });
            });
        }
    });
})();
