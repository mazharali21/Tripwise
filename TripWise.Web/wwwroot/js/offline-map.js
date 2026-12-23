// Pan, zoom and place details for the maps drawn by AreaMaps. Also copied into the offline guide, so it must stay self-contained.
window.tripWiseMaps = () => {
    for (const map of document.querySelectorAll(".tw-map:not([data-ready])")) {
        map.dataset.ready = "true";
        const svg = map.querySelector("svg"), world = svg.querySelector(".tw-map-world");
        const info = map.querySelector(".tw-map-info"), scaleText = map.querySelector(".tw-map-scale span");
        const fixed = [...svg.querySelectorAll(".tw-fixed")];
        let zoom = 1, x = 0, y = 0, moved = false, gap = 0;
        const pointers = new Map();
        // Screen pixels per map unit. The drawing fills the frame, so the larger side decides.
        const unit = () => Math.max(svg.clientWidth, svg.clientHeight) / 1000 || 1;

        const draw = () => {
            const visibleX = svg.clientWidth / unit(), visibleY = svg.clientHeight / unit();
            const left = (1000 - visibleX) / 2, top = (1000 - visibleY) / 2;
            x = Math.min(left, Math.max(left + visibleX - 1000 * zoom, x));
            y = Math.min(top, Math.max(top + visibleY - 1000 * zoom, y));
            world.setAttribute("transform", `translate(${x} ${y}) scale(${zoom})`);
            const size = 1 / (zoom * unit());
            for (const item of fixed) {
                item.setAttribute("transform", `translate(${item.dataset.x} ${item.dataset.y}) scale(${size})`);
                if (item.classList.contains("tw-map-place") || item.classList.contains("tw-map-peak"))
                    item.style.display = zoom * unit() < .9 ? "none" : "";
            }
            const kmPerPixel = map.dataset.km / 1000 / (zoom * unit());
            const step = [.1, .2, .5, 1, 2, 5, 10, 20, 50].find(km => km / kmPerPixel > 50) || 50;
            scaleText.style.width = `${step / kmPerPixel}px`;
            scaleText.textContent = step < 1 ? `${step * 1000} m` : `${step} km`;
        };

        const toMap = (clientX, clientY) => {
            const box = svg.getBoundingClientRect();
            return [500 + (clientX - box.left - box.width / 2) / unit(), 500 + (clientY - box.top - box.height / 2) / unit()];
        };

        const zoomAt = (factor, px, py) => {
            const next = Math.min(24, Math.max(1, zoom * factor));
            x = px - (px - x) * next / zoom;
            y = py - (py - y) * next / zoom;
            zoom = next;
            draw();
        };

        const show = pin => {
            info.replaceChildren();
            const name = document.createElement("strong");
            name.textContent = pin.dataset.name;
            info.append(name);
            if (pin.dataset.detail) {
                const detail = document.createElement("span");
                detail.textContent = pin.dataset.detail;
                info.append(detail);
            }
            if (pin.dataset.phone) {
                const phone = document.createElement("a");
                phone.href = `tel:${pin.dataset.phone.replace(/[^+\d]/g, "")}`;
                phone.textContent = pin.dataset.phone;
                info.append(phone);
            }
            info.hidden = false;
        };

        const filter = () => {
            const on = new Set([...map.querySelectorAll(".tw-map-layers input:checked")].map(box => box.value));
            for (const pin of svg.querySelectorAll(".tw-pin"))
                pin.style.display = on.has(pin.dataset.layer) ? "" : "none";
        };

        svg.addEventListener("wheel", event => {
            event.preventDefault();
            zoomAt(event.deltaY < 0 ? 1.25 : .8, ...toMap(event.clientX, event.clientY));
        }, { passive: false });
        svg.addEventListener("pointerdown", event => {
            pointers.set(event.pointerId, [event.clientX, event.clientY]);
            moved = false;
            gap = 0;
        });
        svg.addEventListener("pointermove", event => {
            const last = pointers.get(event.pointerId);
            if (!last)
                return;
            const [dx, dy] = [event.clientX - last[0], event.clientY - last[1]];
            if (!moved && Math.hypot(dx, dy) < 4)
                return;
            if (!moved)
                svg.setPointerCapture(event.pointerId);
            moved = true;
            pointers.set(event.pointerId, [event.clientX, event.clientY]);
            if (pointers.size === 2) {
                const [a, b] = [...pointers.values()], distance = Math.hypot(a[0] - b[0], a[1] - b[1]);
                if (gap)
                    zoomAt(distance / gap, ...toMap((a[0] + b[0]) / 2, (a[1] + b[1]) / 2));
                gap = distance;
            } else {
                x += dx / unit();
                y += dy / unit();
                draw();
            }
        });
        for (const type of ["pointerup", "pointercancel"])
            svg.addEventListener(type, event => { pointers.delete(event.pointerId); gap = 0; });
        svg.addEventListener("click", event => {
            const pin = event.target.closest(".tw-pin");
            if (moved)
                return;
            if (pin)
                show(pin);
            else
                info.hidden = true;
        });
        svg.addEventListener("keydown", event => {
            const pin = event.target.closest(".tw-pin");
            if (pin && (event.key === "Enter" || event.key === " ")) {
                event.preventDefault();
                show(pin);
            }
        });
        for (const button of map.querySelectorAll("[data-zoom]"))
            button.addEventListener("click", () => zoomAt(+button.dataset.zoom, 500, 500));
        map.addEventListener("change", filter);
        new ResizeObserver(draw).observe(svg);

        // Open on the area where most places are rather than on the whole region.
        const pins = [...svg.querySelectorAll(".tw-pin")];
        if (pins.length > 2) {
            const middle = key => pins.map(pin => +pin.dataset[key]).sort((a, b) => a - b)[pins.length >> 1];
            zoom = 1.8;
            x = 500 - middle("x") * zoom;
            y = 500 - middle("y") * zoom;
        }
        filter();
        draw();
    }
};
