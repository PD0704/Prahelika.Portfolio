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

// Scroll reveal and card tilt (both skipped when the device asks for reduced motion)
(() => {
    if (matchMedia("(prefers-reduced-motion: reduce)").matches) return;

    // Reveal: watch each heading, intro and grid inside the sections
    if ("IntersectionObserver" in window) {
        const items = document.querySelectorAll(".section .wrap > *");

        const observer = new IntersectionObserver(entries => {
            for (const entry of entries) {
                if (entry.isIntersecting) {
                    entry.target.classList.add("in");
                    observer.unobserve(entry.target);   // reveal once, then stop watching
                }
            }
        }, { threshold: 0.1 });

        items.forEach(el => {
            el.classList.add("reveal");
            observer.observe(el);
        });
    }

    // Tilt: only for real mouse users
    if (!matchMedia("(hover: hover)").matches) return;

    document.querySelectorAll(".track, .project").forEach(card => {
        card.classList.add("tilt");

        card.addEventListener("pointermove", e => {
            const r = card.getBoundingClientRect();
            const x = (e.clientX - r.left) / r.width - 0.5;    // -0.5 (left) to 0.5 (right)
            const y = (e.clientY - r.top) / r.height - 0.5;    // -0.5 (top) to 0.5 (bottom)
            card.style.transform = `perspective(1000px) rotateY(${x * 5}deg) rotateX(${-y * 5}deg) translateY(-4px)`;
        });

        card.addEventListener("pointerleave", () => card.style.transform = "");
    });
})();