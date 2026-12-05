document.addEventListener("click", async (event) => {
    const link = event.target.closest("a.category-filter");
    const results = document.getElementById("product-results");

    if (!link || !results) {
        return;
    }

    event.preventDefault();

    try {
        const response = await fetch(link.dataset.productsUrl, {
            headers: { "X-Requested-With": "XMLHttpRequest" }
        });

        if (!response.ok) {
            throw new Error("Could not load products.");
        }

        results.innerHTML = await response.text();
        window.history.pushState({}, "", link.href);
    } catch {
        window.location.href = link.href;
    }
});

window.addEventListener("popstate", () => window.location.reload());
