// Opens a dialog rendered by Components/Shared/Modal.razor.
// Escape closes a dialog in the browser only, so pass it on to the Close button to keep the page in step.
window.tripWiseOpenModal = dialog => {
    if (!dialog?.isConnected || dialog.open)
        return;
    dialog.addEventListener("close", () => dialog.querySelector("[data-tw-close]").click());
    dialog.showModal();
};

// Inline validation for server-rendered forms marked with data-tw-validate.
// The server applies the same rules (see Models/AccountForms.cs); this only gives faster feedback.
(() => {
    const clean = value => value.replace(/[\s()-]/g, "");
    const passwordChecks = {
        length: value => value.length >= 8,
        upper: value => /[A-Z]/.test(value),
        lower: value => /[a-z]/.test(value),
        digit: value => /[0-9]/.test(value),
        symbol: value => /[^A-Za-z0-9]/.test(value)
    };
    const rules = {
        name: value => /^\p{L}[\p{L}\p{M} .'-]{2,79}$/u.test(value.trim())
            || "Enter your full name using 3 to 80 letters.",
        email: value => /^[^@\s]+@[^@\s]+\.[^@\s]+$/.test(value.trim())
            || "Enter a valid email address, such as you@example.com.",
        phone: value => /^(0\d{9,10}|\+\d{8,15})$/.test(clean(value))
            || "Enter a valid phone number, such as 0300 1234567 or +92 300 1234567.",
        password: value => Object.values(passwordChecks).every(check => check(value))
            || "Password does not meet all the requirements below."
    };

    const errorFor = field => {
        if (field.type === "checkbox") return field.required && !field.checked ? field.dataset.required : "";
        if (!field.value.trim()) return field.required ? field.dataset.required || "This field is required." : "";
        const result = rules[field.dataset.rule]?.(field.value) ?? true;
        if (result !== true) return result;
        const other = field.dataset.match && document.getElementById(field.dataset.match);
        return other && other.value !== field.value ? "The passwords do not match." : "";
    };

    const validate = field => {
        const message = errorFor(field);
        const box = field.closest("[data-field]");
        box.querySelectorAll(".validation-message").forEach(element => element.remove());
        field.classList.remove("invalid");
        field.toggleAttribute("aria-invalid", false);
        if (message) {
            const element = document.createElement("div");
            element.className = "validation-message";
            element.id = field.id + "-error";
            element.textContent = message;
            box.append(element);
            field.setAttribute("aria-invalid", "true");
            field.setAttribute("aria-describedby", element.id);
        }
        return !message;
    };

    const fieldsOf = form => [...form.querySelectorAll("[data-field] input:not([type=hidden])")];
    const isField = element => element.matches?.("form[data-tw-validate] [data-field] input:not([type=hidden])");

    document.addEventListener("focusout", event => {
        if (isField(event.target) && event.target.type !== "checkbox" && event.target.value) validate(event.target);
    });

    document.addEventListener("input", event => {
        const field = event.target;
        if (!isField(field)) return;
        if (field.dataset.rule === "password") {
            field.form.querySelectorAll("[data-check]").forEach(item =>
                item.classList.toggle("met", passwordChecks[item.dataset.check](field.value)));
        }
        if (field.hasAttribute("aria-invalid") || field.type === "checkbox") validate(field);
        const confirm = field.form.querySelector(`[data-match="${field.id}"]`);
        if (confirm?.value) validate(confirm);
    });

    document.addEventListener("submit", event => {
        if (!event.target.matches("form[data-tw-validate]")) return;
        const invalid = fieldsOf(event.target).filter(field => !validate(field));
        if (invalid.length) {
            event.preventDefault();
            event.stopPropagation();
            invalid[0].focus();
        }
    }, true);

    document.addEventListener("click", event => {
        const button = event.target.closest("[data-toggle-password]");
        if (!button) return;
        const input = document.getElementById(button.dataset.togglePassword);
        const show = input.type === "password";
        input.type = show ? "text" : "password";
        button.setAttribute("aria-pressed", String(show));
        button.querySelector("i").className = show ? "bi bi-eye-slash" : "bi bi-eye";
    });
})();
