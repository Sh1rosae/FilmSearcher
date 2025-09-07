function toggleSection(sectionId) {
    var sections = document.getElementsByClassName('settings-section');
    for (var i = 0; i < sections.length; i++) {
        if (sections[i].id === sectionId) {
            sections[i].style.display = (sections[i].style.display === 'none' || sections[i].style.display === '') ? 'block' : 'none';
        } else {
            sections[i].style.display = 'none';
        }
    }
}

document.addEventListener("DOMContentLoaded", function () {
    const openEmailBtn = document.getElementById("openChangeEmailModalButton");
    if (openEmailBtn) {
        openEmailBtn.addEventListener("click", function () {
            document.getElementById("updateEmailModal").classList.add("open");
        });
    }

    const closeUpdateEmailBtn = document.getElementById("closeUpdateEmailModal");
    if (closeUpdateEmailBtn) {
        closeUpdateEmailBtn.addEventListener("click", function () {
            document.getElementById("updateEmailModal").classList.remove("open");
        });
    }

    const closeConfirmEmailBtn = document.getElementById("closeConfirmEmailModal");
    if (closeConfirmEmailBtn) {
        closeConfirmEmailBtn.addEventListener("click", function () {
            document.getElementById("confirmEmailModal").classList.remove("open");
        });
    }
});