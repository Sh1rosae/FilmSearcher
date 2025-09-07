document.addEventListener("DOMContentLoaded", function () {
    var modals = document.querySelectorAll(".modal");
    modals.forEach(function (modal) {
        modal.addEventListener("click", function (e) {
            if (e.target === modal) {
                modal.classList.remove("open");
            }
        });
    });
});
