(() => {
    const side = document.getElementById("AdminSide");
    const button = side.querySelector(".MenuBtn");
    const compact = window.matchMedia("(max-width: 1280px)");

    function setMenu(open) {
        side.classList.toggle("NavOpen", open);
        button.setAttribute("aria-expanded", String(open));
    }

    button.addEventListener("click", () => setMenu(!side.classList.contains("NavOpen")));
    document.querySelector("main.Main").addEventListener("click", () => setMenu(false));
    compact.addEventListener("change", () => setMenu(false));
    document.addEventListener("keydown", event => {
        if (event.key === "Escape" && side.classList.contains("NavOpen")) {
            setMenu(false);
            button.focus();
        }
    });
})();
