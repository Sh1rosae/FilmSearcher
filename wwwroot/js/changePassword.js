document.addEventListener("DOMContentLoaded", function () {
    const openPasswordBtn = document.getElementById("openChangePasswordModalButton");
    const closeUpdatePasswordBtn = document.getElementById("closeUpdatePasswordModal");
    const submitUpdatePasswordBtn = document.getElementById("submitUpdatePasswordBtn");

    if (openPasswordBtn) {
        openPasswordBtn.addEventListener("click", function () {
            document.getElementById("updatePasswordModal").classList.add("open");
        });
    }

    if (closeUpdatePasswordBtn) {
        closeUpdatePasswordBtn.addEventListener("click", function () {
            document.getElementById("updatePasswordModal").classList.remove("open");
        });
    }

    if (submitUpdatePasswordBtn) {
        submitUpdatePasswordBtn.addEventListener("click", function () {
            const currentPassword = document.getElementById("currentPasswordInput").value.trim();
            const newPassword = document.getElementById("newPasswordInput").value.trim();
            const confirmNewPassword = document.getElementById("confirmNewPasswordInput").value.trim();
            const token = document.querySelector("#updatePasswordForm input[name='__RequestVerificationToken']").value;

            if (!currentPassword || !newPassword || !confirmNewPassword) {
                alert("Заполните все поля");
                return;
            }

            submitUpdatePasswordBtn.disabled = true;

            fetch('/Profile/ChangePassword', {
                method: "POST",
                headers: {
                    "Content-Type": "application/x-www-form-urlencoded",
                    "RequestVerificationToken": token
                },
                body: new URLSearchParams({
                    currentPassword,
                    newPassword,
                    confirmNewPassword,
                    __RequestVerificationToken: token
                })
            })
                .then(response => {
                    if (!response.ok) {
                        return response.json().then(err => { throw err; });
                    }
                    return response.json();
                })
                .then(data => {
                    if (data.message) {
                        alert(data.message);
                        document.getElementById("updatePasswordModal").classList.remove("open");

                        document.getElementById("currentPasswordInput").value = "";
                        document.getElementById("newPasswordInput").value = "";
                        document.getElementById("confirmNewPasswordInput").value = "";
                    }
                })
                .catch(error => {
                    const errorMessage = error.errors ? error.errors.join(", ") : "Не удалось изменить пароль";
                    alert(`Ошибка: ${errorMessage}`);
                })
                .finally(() => {
                    submitUpdatePasswordBtn.disabled = false;
                });
        });
    }
});