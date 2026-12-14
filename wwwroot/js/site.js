document.addEventListener("DOMContentLoaded", () => {
    const toastEl = document.getElementById("toast");

    function showToast(message) {
        if (!toastEl) return;
        toastEl.textContent = message;
        toastEl.classList.add("show");
        setTimeout(() => toastEl.classList.remove("show"), 2800);
    }

    // ---------------------------------------------------------
    // FEATURE 1: Client-Side Form Validation
    // ---------------------------------------------------------
    function validateField(input) {
        const rules = (input.dataset.validate || "").split(" ").filter(Boolean);
        if (rules.length === 0) return true;

        const value = input.value.trim();
        let error = "";

        if (rules.includes("required") && !value) {
            error = "This field is required.";
        } else if (rules.includes("email") && value && !/^[^\s@]+@[^\s@]+\.[^\s@]+$/.test(value)) {
            error = "Please enter a valid email address.";
        } else if (rules.includes("min6") && value.length < 6) {
            error = "Must be at least 6 characters.";
        } else if (rules.includes("number") && (isNaN(Number(value)) || Number(value) < 0)) {
            error = "Must be a valid non-negative number.";
        } else {
            const matchRule = rules.find(r => r.startsWith("match:"));
            if (matchRule) {
                const target = document.querySelector(matchRule.replace("match:", ""));
                if (target && value !== target.value.trim()) {
                    error = "Passwords do not match.";
                }
            }
        }

        const errorSpan = input.parentElement.querySelector(".field-error");
        if (error) {
            input.classList.add("is-invalid");
            if (errorSpan) errorSpan.textContent = error;
            return false;
        } else {
            input.classList.remove("is-invalid");
            if (errorSpan) errorSpan.textContent = "";
            return true;
        }
    }

    document.querySelectorAll(".validated-form").forEach(form => {
        const inputs = form.querySelectorAll("[data-validate]");
        inputs.forEach(input => {
            input.addEventListener("input", () => validateField(input));
            input.addEventListener("blur", () => validateField(input));
        });

        form.addEventListener("submit", e => {
            let valid = true;
            inputs.forEach(input => {
                if (!validateField(input)) valid = false;
            });
            if (!valid) {
                e.preventDefault();
                showToast("Please fix the highlighted form errors.");
            }
        });
    });

    // ---------------------------------------------------------
    // FEATURE 2: Dynamic Content Updates (Live Filter + AJAX Add/Delete)
    // ---------------------------------------------------------
    const searchInput = document.getElementById("searchInput");
    const categoryFilter = document.getElementById("categoryFilter");
    const tableBody = document.querySelector("#equipmentTable tbody");
    const visibleCountEl = document.getElementById("visibleCount");

    function filterTable() {
        if (!tableBody) return;
        const query = (searchInput?.value || "").trim().toLowerCase();
        const cat = categoryFilter?.value || "";
        let visible = 0;

        tableBody.querySelectorAll("tr").forEach(row => {
            const name = row.dataset.name || "";
            const serial = row.dataset.serial || "";
            const rowCat = row.dataset.category || "";
            const matchesText = !query || name.includes(query) || serial.includes(query) || rowCat.toLowerCase().includes(query);
            const matchesCat = !cat || rowCat === cat;

            if (matchesText && matchesCat) {
                row.style.display = "";
                visible++;
            } else {
                row.style.display = "none";
            }
        });

        if (visibleCountEl) visibleCountEl.textContent = String(visible);
    }

    searchInput?.addEventListener("input", filterTable);
    categoryFilter?.addEventListener("change", filterTable);

    // Toggle Quick-Add panel
    const toggleBtn = document.getElementById("toggleQuickAddBtn");
    const quickPanel = document.getElementById("quickAddPanel");
    toggleBtn?.addEventListener("click", () => {
        quickPanel?.classList.toggle("hidden");
    });

    // AJAX Quick-Add (Admin)
    const quickAddForm = document.getElementById("quickAddForm");
    if (quickAddForm && tableBody) {
        quickAddForm.addEventListener("submit", async e => {
            e.preventDefault();
            const inputs = quickAddForm.querySelectorAll("[data-validate]");
            let valid = true;
            inputs.forEach(inp => { if (!validateField(inp)) valid = false; });
            if (!valid) return;

            const token = quickAddForm.querySelector('input[name="__RequestVerificationToken"]')?.value || "";
            const payload = {
                name: document.getElementById("qaName").value.trim(),
                category: document.getElementById("qaCategory").value.trim(),
                serialNumber: document.getElementById("qaSerial").value.trim(),
                quantity: parseInt(document.getElementById("qaQuantity").value, 10) || 0,
                condition: document.getElementById("qaCondition").value,
                isAvailable: true
            };

            const res = await fetch("/Equipment/QuickAdd", {
                method: "POST",
                headers: {
                    "Content-Type": "application/json",
                    "RequestVerificationToken": token
                },
                body: JSON.stringify(payload)
            });

            if (!res.ok) {
                showToast("Could not add equipment. Check your input.");
                return;
            }

            const item = await res.json();
            const tr = document.createElement("tr");
            tr.dataset.id = item.id;
            tr.dataset.name = item.name.toLowerCase();
            tr.dataset.category = item.category;
            tr.dataset.serial = item.serialNumber.toLowerCase();
            tr.innerHTML = `
                <td><strong>${escapeHtml(item.name)}</strong></td>
                <td>${escapeHtml(item.category)}</td>
                <td><code>${escapeHtml(item.serialNumber)}</code></td>
                <td>${item.quantity}</td>
                <td>${escapeHtml(item.condition)}</td>
                <td><span class="badge badge-success">Available</span></td>
                <td class="row-actions">
                    <a href="/Equipment/Details/${item.id}" class="btn btn-sm btn-outline">Details</a>
                    <a href="/Equipment/Edit/${item.id}" class="btn btn-sm btn-outline">Edit</a>
                    <button type="button" class="btn btn-sm btn-danger js-quick-delete" data-id="${item.id}">Delete</button>
                </td>
            `;
            tableBody.prepend(tr);
            quickAddForm.reset();
            filterTable();
            showToast("Equipment added without page refresh!");
        });
    }

    // AJAX Quick-Delete (Admin)
    tableBody?.addEventListener("click", async e => {
        const btn = e.target.closest(".js-quick-delete");
        if (!btn) return;

        const id = btn.dataset.id;
        if (!confirm("Delete this equipment item?")) return;

        const token = document.querySelector('#antiForgeryForm input[name="__RequestVerificationToken"]')?.value || "";
        const res = await fetch(`/Equipment/QuickDelete/${id}`, {
            method: "DELETE",
            headers: { "RequestVerificationToken": token }
        });

        if (res.ok) {
            btn.closest("tr")?.remove();
            filterTable();
            showToast("Equipment deleted.");
        } else {
            showToast("Failed to delete equipment.");
        }
    });

    function escapeHtml(str) {
        const div = document.createElement("div");
        div.textContent = str;
        return div.innerHTML;
    }
});
