// Interactive 3D "AR view" in the hero.
// Drag to orbit, tap the floor to place an anchor.
// If WebGL isn't available, the CSS cube stays instead.
import * as THREE from "three";

const view = document.getElementById("view");
if (view) startScene(view);

function startScene(view) {
    const status = document.getElementById("view-status");
    const hint = document.getElementById("view-hint");
    const calm = matchMedia("(prefers-reduced-motion: reduce)").matches;

    // ---------- 1. Renderer (falls back to the CSS cube) ----------
    let renderer;
    try {
        renderer = new THREE.WebGLRenderer({ antialias: true, alpha: true });
    } catch {
        return;
    }
    renderer.setPixelRatio(Math.min(devicePixelRatio, 2));

    const canvas = renderer.domElement;
    canvas.setAttribute("role", "img");
    canvas.setAttribute("aria-label", "Interactive 3D scene: drag to orbit, tap the floor to place an anchor");
    view.querySelector(".cube")?.remove();
    view.prepend(canvas);
    if (hint) hint.textContent = "Drag to orbit · tap the floor to place an anchor";

    // ---------- 2. Scene, camera and objects ----------
    const scene = new THREE.Scene();
    const camera = new THREE.PerspectiveCamera(40, 1, 0.1, 100);

    const grey = new THREE.Color("#8e8e95");
    const white = new THREE.Color("#ffffff");
    const greyLines = new THREE.LineBasicMaterial({ color: grey });
    const whiteLines = new THREE.LineBasicMaterial({ color: white });

    // Floor grid
    const grid = new THREE.GridHelper(26, 26, grey, grey);
    grid.material.transparent = true;
    grid.material.opacity = 0.35;
    scene.add(grid);

    // Floating object: a wireframe cube with a spinning shape inside
    const object = new THREE.Group();
    object.add(new THREE.LineSegments(new THREE.EdgesGeometry(new THREE.BoxGeometry(1.4, 1.4, 1.4)), greyLines));
    const inner = new THREE.LineSegments(new THREE.EdgesGeometry(new THREE.IcosahedronGeometry(0.55, 0)), whiteLines);
    object.add(inner);
    scene.add(object);

    // Soft shadow under the object
    const shadow = new THREE.Mesh(
        new THREE.CircleGeometry(1, 48),
        new THREE.MeshBasicMaterial({ color: white, transparent: true, opacity: 0.08 }));
    shadow.rotation.x = -Math.PI / 2;
    shadow.position.y = 0.01;
    scene.add(shadow);

    // Invisible floor plane: used to work out where a click lands
    const floor = new THREE.Mesh(new THREE.PlaneGeometry(40, 40), new THREE.MeshBasicMaterial({ visible: false }));
    floor.rotation.x = -Math.PI / 2;
    scene.add(floor);

    // Placement ring that follows the mouse across the floor
    const reticle = new THREE.Mesh(
        new THREE.RingGeometry(0.22, 0.27, 40),
        new THREE.MeshBasicMaterial({ color: white, transparent: true, opacity: 0.7, side: THREE.DoubleSide }));
    reticle.rotation.x = -Math.PI / 2;
    reticle.visible = false;
    scene.add(reticle);

    // ---------- 3. Anchors ----------
    const anchors = [];
    const maxAnchors = 6;
    const raycaster = new THREE.Raycaster();
    const pointer = new THREE.Vector2();

    function floorPointUnderPointer() {
        raycaster.setFromCamera(pointer, camera);
        return raycaster.intersectObject(floor)[0]?.point;
    }

    function placeAnchor(point) {
        const size = 0.28 + Math.random() * 0.22;
        const anchor = new THREE.Group();

        const box = new THREE.LineSegments(new THREE.EdgesGeometry(new THREE.BoxGeometry(size, size, size)), whiteLines);
        box.position.y = size / 2;
        anchor.add(box);

        const ring = new THREE.Mesh(
            new THREE.RingGeometry(0.3, 0.36, 48),
            new THREE.MeshBasicMaterial({ color: white, transparent: true, opacity: 0.9, side: THREE.DoubleSide }));
        ring.rotation.x = -Math.PI / 2;
        ring.position.y = 0.02;
        anchor.add(ring);

        anchor.position.set(point.x, 0, point.z);
        anchor.scale.setScalar(0.01);
        anchor.userData = { born: performance.now(), box, ring };
        scene.add(anchor);
        anchors.push(anchor);

        if (anchors.length > maxAnchors) scene.remove(anchors.shift());   // oldest goes first
        if (status) status.textContent = `Anchors placed: ${anchors.length}`;
    }

    // ---------- 4. Mouse and touch ----------
    let theta = 0.7;          // camera angle around the object
    let phi = 1.05;           // camera angle from above
    let drag = null;
    let moved = 0;
    let lastInput = 0;
    let hovering = false;

    function setPointer(e) {
        const r = canvas.getBoundingClientRect();
        pointer.set(((e.clientX - r.left) / r.width) * 2 - 1, -((e.clientY - r.top) / r.height) * 2 + 1);
    }

    canvas.addEventListener("pointerdown", e => {
        drag = { x: e.clientX, y: e.clientY };
        moved = 0;
        canvas.setPointerCapture(e.pointerId);
    });

    canvas.addEventListener("pointermove", e => {
        setPointer(e);
        hovering = e.pointerType === "mouse";
        if (!drag) return;

        const dx = e.clientX - drag.x;
        const dy = e.clientY - drag.y;
        moved += Math.abs(dx) + Math.abs(dy);
        theta -= dx * 0.008;
        phi = Math.min(1.4, Math.max(0.45, phi - dy * 0.006));   // keep the camera above the floor
        drag = { x: e.clientX, y: e.clientY };
        lastInput = performance.now();
    });

    canvas.addEventListener("pointerup", e => {
        if (drag && moved < 6) {           // barely moved = a tap, not a drag
            setPointer(e);
            const point = floorPointUnderPointer();
            if (point) placeAnchor(point);
        }
        drag = null;
        lastInput = performance.now();
    });

    canvas.addEventListener("pointerleave", () => { hovering = false; });

    // ---------- 5. Size, visibility and the render loop ----------
    function resize() {
        const w = view.clientWidth;
        const h = view.clientHeight;
        renderer.setSize(w, h, false);
        camera.aspect = w / h;
        camera.updateProjectionMatrix();
    }
    new ResizeObserver(resize).observe(view);
    resize();

    let onScreen = true;
    new IntersectionObserver(([entry]) => { onScreen = entry.isIntersecting; }).observe(view);

    function frame(now) {
        requestAnimationFrame(frame);
        if (!onScreen) return;                         // don't draw when scrolled away

        const t = now / 1000;
        if (!calm && !drag && now - lastInput > 2500) theta += 0.0025;   // slow idle orbit

        camera.position.set(
            Math.sin(theta) * Math.sin(phi) * 7,
            Math.cos(phi) * 7 + 0.6,
            Math.cos(theta) * Math.sin(phi) * 7);
        camera.lookAt(0, 0.8, 0);

        object.position.y = calm ? 1.2 : 1.2 + Math.sin(t * 1.4) * 0.14;
        if (!calm) {
            object.rotation.y = t * 0.4;
            inner.rotation.x = t * 0.9;
            inner.rotation.z = t * 0.5;
        }
        shadow.scale.setScalar(1 - (object.position.y - 1.2) * 0.8);

        const hit = hovering && !drag ? floorPointUnderPointer() : null;
        reticle.visible = Boolean(hit);
        if (hit) reticle.position.set(hit.x, 0.03, hit.z);

        for (const anchor of anchors) {
            const age = now - anchor.userData.born;
            const grow = Math.min(1, age / 380);
            anchor.scale.setScalar(0.01 + (1 - (1 - grow) ** 3) * 0.99);   // ease-out pop
            const pulse = (age / 1400) % 1;
            anchor.userData.ring.scale.setScalar(1 + pulse * 0.9);
            anchor.userData.ring.material.opacity = 0.9 * (1 - pulse);
            if (!calm) anchor.userData.box.rotation.y = t * 0.8;
        }

        renderer.render(scene, camera);
    }
    requestAnimationFrame(frame);
}