document.addEventListener("DOMContentLoaded", function () {
    const profileLink = document.querySelector(".profile-link");
    const profileSidebar = document.getElementById("profileSidebar");

    if (profileLink && profileSidebar) {
        profileLink.addEventListener("click", function (e) {
            e.preventDefault();
            profileSidebar.classList.toggle("active");
        });
    }

    const closeSidebarBtn = document.querySelector("#profileSidebar .close-sidebar");
    if (closeSidebarBtn && profileSidebar) {
        closeSidebarBtn.addEventListener("click", function () {
            profileSidebar.classList.remove("active");
        });
    }
});
document.querySelectorAll("#profileSidebar a").forEach(link => {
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
