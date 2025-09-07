document.addEventListener("DOMContentLoaded", function () {
    const aboutSection = document.querySelector('.about');
    aboutSection.style.opacity = 0;
    setTimeout(() => {
        aboutSection.style.transition = 'opacity 1s ease-in';
        aboutSection.style.opacity = 1;
    }, 200);
});
