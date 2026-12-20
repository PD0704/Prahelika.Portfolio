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