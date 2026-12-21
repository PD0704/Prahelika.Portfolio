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
// Focus switch: Both / .NET / XR
(() => {
    const group = document.querySelector(".seg");
    if (!group) return;

    const buttons = group.querySelectorAll("button[data-f]");
    const status = document.getElementById("focus-status");
    const valid = ["all", "net", "xr"];
    const names = { net: ".NET", xr: "XR" };

    const apply = (focus, remember) => {
        buttons.forEach(b => b.setAttribute("aria-pressed", String(b.dataset.f === focus)));

        if (focus === "all") delete document.body.dataset.focus;
        else document.body.dataset.focus = focus;

        if (status) {
            status.textContent = focus === "all" ? "Showing both tracks" : `Highlighting ${names[focus]} work`;
        }

        if (remember) {
            try { sessionStorage.setItem("focus", focus); } catch { /* storage blocked: still works */ }
        }
    };

    group.addEventListener("click", e => {
        const button = e.target.closest("button[data-f]");
        if (button) apply(button.dataset.f, true);
    });

    // Start from ?focus=xr in the link, or from earlier in this visit
    let start = new URLSearchParams(location.search).get("focus");
    if (!valid.includes(start)) {
        try { start = sessionStorage.getItem("focus"); } catch { start = null; }
    }
    if (valid.includes(start)) apply(start, false);
})();