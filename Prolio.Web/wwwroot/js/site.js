   // RESPONSIVE NAVIGATION

document.addEventListener("DOMContentLoaded", function () {

    const menuButton = document.querySelector(".nav-toggle");
    const navigation = document.querySelector(".header-navigation");
    if (!menuButton || !navigation) return;
    menuButton.addEventListener("click", function () {
        const isOpen = navigation.classList.toggle("show");
        menuButton.setAttribute("aria-expanded", isOpen);
        menuButton.innerHTML = isOpen
            ? '<i class="fa-solid fa-xmark"></i>'
            : '<i class="fa-solid fa-bars"></i>';
    });

    // Close menu after clicking navigation link
    navigation.querySelectorAll("a").forEach(link => {
        link.addEventListener("click", function () {
            navigation.classList.remove("show");
            menuButton.setAttribute("aria-expanded", "false");
            menuButton.innerHTML = '<i class="fa-solid fa-bars"></i>';
        });
    });
});

$(function () {
    if ($('div.alert.notification').length) {
        setTimeout(() => {
            $('div.alert.notification').fadeOut();
        }, 3000)
    }
});