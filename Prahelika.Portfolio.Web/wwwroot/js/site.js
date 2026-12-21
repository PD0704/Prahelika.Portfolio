// Scroll progress line under the nav
(() => {
    const prog = document.getElementById("prog");
    if (!prog) return;

    const update = () => {
        const scrollable = document.documentElement.scrollHeight - innerHeight;
        prog.style.width = (scrollable > 0 ? scrollY / scrollable * 100 : 0) + "%";
    };

    addEventListener("scroll", update, { passive: true });
    addEventListener("resize", update);
    update();
})();

// Tap to open details on touch screens (no hover)
(() => {
    if (matchMedia("(hover: hover)").matches) return;   // mouse users already have hover

    document.addEventListener("click", e => {
        if (e.target.closest("a, button")) return;      // let links and buttons work normally
        const box = e.target.closest(".exp, .project");
        if (box) box.classList.toggle("open");
    });
})();