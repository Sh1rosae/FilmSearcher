function initHomePage() {
    const navLinks = document.querySelectorAll("nav a:not(.btn-signin):not(.profile-link)");
    navLinks.forEach(link => {
        link.addEventListener("click", function (event) {
            const target = link.getAttribute("href");
            if (target.startsWith("http")) return;
            event.preventDefault();
            document.body.classList.add("fade-out");
            setTimeout(() => {
                window.location.href = target;
            }, 500);
        });
    });
    const loginButton = document.querySelector(".btn-signin");
    const loginModal = document.getElementById("loginModal");
    if (loginButton && loginModal) {
        const loginOverlay = loginModal.querySelector(".modal-overlay");
        const loginCloseBtn = loginModal.querySelector(".closeModal");
        loginButton.addEventListener("click", function (e) {
            e.preventDefault();
            loginModal.classList.add("open");
        });
        loginOverlay.addEventListener("click", function () {
            loginModal.classList.remove("open");
        });
        loginCloseBtn.addEventListener("click", function () {
            loginModal.classList.remove("open");
        });
    }

    const signupButton = document.querySelector(".btn-signup");
    const registerModal = document.getElementById("registerModal");
    if (signupButton && registerModal) {
        const registerOverlay = registerModal.querySelector(".modal-overlay");
        const registerCloseBtn = registerModal.querySelector(".closeModal");
        signupButton.addEventListener("click", function (e) {
            e.preventDefault();
            registerModal.classList.add("open");
            if (loginModal) {
                loginModal.classList.remove("open");
            }
        });
        registerOverlay.addEventListener("click", function () {
            registerModal.classList.remove("open");
        });
        registerCloseBtn.addEventListener("click", function () {
            registerModal.classList.remove("open");
        });
    }

    const heroSection = document.querySelector('.hero');
    if (heroSection) {
        heroSection.addEventListener('click', function () {
            const heroHeading = heroSection.querySelector('h1');
            if (heroHeading) {
                heroHeading.classList.add('scale-out');
            }
            setTimeout(function () {
                window.location.href = '/catalog';
            }, 1500);
        });
    }
}

function ajaxFormSubmit(formElement) {
    formElement.addEventListener("submit", function (event) {
        event.preventDefault();
        const formData = new FormData(formElement);
        const token = formData.get("__RequestVerificationToken");

        fetch(formElement.action, {
            method: "POST",
            body: formData,
            headers: {
                "Accept": "application/json",
                "RequestVerificationToken": token 
            },
            credentials: "same-origin"
        })
            .then(response => {
                if (response.redirected) {
                    window.location.href = response.url;
                    return;
                }
                if (!response.ok) {
                    let contentType = response.headers.get("content-type");
                    if (contentType && contentType.indexOf("application/json") !== -1) {
                        return response.json().then(data => {
                            let message = data.errors ? data.errors.join("\n") : "Ошибка при отправке формы";
                            throw new Error(message);
                        });
                    } else {
                        return response.text().then(text => {
                            throw new Error(text || "Ошибка при отправке формы");
                        });
                    }
                }
                return response.json();
            })
            .then(data => {
                console.log("Успешно", data);
            })
            .catch(err => {
                console.error("Ошибка при отправке формы:", err);
                let errorContainer = formElement.querySelector(".error-message");
                if (errorContainer) {
                    errorContainer.innerText = err.message;
                } else {
                    alert("Ошибка при отправке формы:\n" + err.message);
                }
            });
    });
}



document.addEventListener("DOMContentLoaded", function () {
    console.log("DOMContentLoaded: инициализация страницы.");
    initHomePage();

    const registerForm = document.querySelector("#registerModal form");
    if (registerForm) {
        ajaxFormSubmit(registerForm);
    }
    const loginForm = document.querySelector("#loginModal form");
    if (loginForm) {
        ajaxFormSubmit(loginForm);
    }
});

window.addEventListener("pageshow", function (event) {
    if (event.persisted) {
        console.log("pageshow (persisted): страница восстановлена из кэша.");
        initHomePage();
    }
    setTimeout(() => {
        document.body.classList.remove("fade-out");
        const heroHeading = document.querySelector('.hero h1');
        if (heroHeading) {
            heroHeading.classList.remove("scale-out");
        }
    }, 10);
});
