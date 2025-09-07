(function () {
    "use strict";
    document.addEventListener("DOMContentLoaded", function () {
        var updateEmailBtn = document.getElementById("openChangeEmailModalButton");
        if (updateEmailBtn) {
            updateEmailBtn.addEventListener("click", function () {
                document.getElementById("updateEmailModal").classList.add("open");
            });
        }
        var closeUpdateEmailBtn = document.getElementById("closeUpdateEmailModal");
        if (closeUpdateEmailBtn) {
            closeUpdateEmailBtn.addEventListener("click", function () {
                document.getElementById("updateEmailModal").classList.remove("open");
            });
        }
        var submitUpdateEmailBtn = document.getElementById("submitUpdateEmailBtn");
        if (submitUpdateEmailBtn) {
            submitUpdateEmailBtn.addEventListener("click", function () {
                var newEmail = document.getElementById("newEmailInput").value.trim();
                var token = document.querySelector("#updateEmailForm input[name='__RequestVerificationToken']").value;
                if (!newEmail) {
                    alert("Введите новый email");
                    return;
                }
                submitUpdateEmailBtn.disabled = true;
                fetch('/Profile/ChangeEmail', {
                    method: "POST",
                    headers: { "Content-Type": "application/x-www-form-urlencoded" },
                    body: "newEmail=" + encodeURIComponent(newEmail) + "&__RequestVerificationToken=" + encodeURIComponent(token)
                }).then(function (response) { return response.json(); })
                    .then(function (data) {
                        if (data.success) {
                            document.getElementById("updateEmailModal").classList.remove("open");
                            document.getElementById("confirmEmailModal").classList.add("open");
                        } else {
                            alert("Ошибка: " + (data.errors ? data.errors.join(", ") : "Не удалось отправить код"));
                        }
                    }).catch(function (err) {
                        console.error(err);
                        alert("Ошибка при отправке запроса");
                    }).finally(function () { submitUpdateEmailBtn.disabled = false; });
            });
        }
    });
})();
