(() => {
  const grid = document.querySelector("#course-grid");
  if (!grid) return;

  const cards = [...grid.querySelectorAll(".course-card")];
  const search = document.querySelector("#course-search");
  const strand = document.querySelector("#strand-filter");
  const categoryInputs = [...document.querySelectorAll(".interest-list input")];
  const sort = document.querySelector("#course-sort");
  const empty = document.querySelector("#empty-state");
  const resultCount = document.querySelector("#result-count");
  const savedCount = document.querySelector("#saved-count");
  const isEditor = !!document.querySelector("#open-add-course");
  const removedKey = "coursecompass.removedCourses";
  const savedKey = "coursecompass.savedCourses";

  const readSet = (key) => {
    try {
      const values = JSON.parse(localStorage.getItem(key) || "[]");
      return new Set(Array.isArray(values) ? values : []);
    } catch {
      return new Set();
    }
  };
  const writeSet = (key, values) => localStorage.setItem(key, JSON.stringify([...values]));
  let removed = readSet(removedKey);
  let saved = readSet(savedKey);

  const updateSavedCount = () => { savedCount.textContent = String(saved.size); };
  const filterCourses = () => {
    const terms = search.value.trim().toLocaleLowerCase().split(/\s+/).filter(Boolean);
    const selectedCategories = categoryInputs.filter((input) => input.checked).map((input) => input.value);
    let visible = 0;

    cards.forEach((card) => {
      const title = card.dataset.title;
      const haystack = [title, card.dataset.school, card.dataset.strand, card.dataset.category, card.dataset.careers, card.dataset.description].join(" ").toLocaleLowerCase();
      const matchesTerms = terms.every((term) => haystack.includes(term));
      const matchesStrand = !strand.value || card.dataset.strand === strand.value;
      const matchesCategories = !selectedCategories.length || selectedCategories.includes(card.dataset.category);
      const isRemoved = removed.has(title + "|" + card.dataset.school);
      const matches = matchesTerms && matchesStrand && matchesCategories;
      const shown = matches && (!isRemoved || isEditor);
      card.hidden = !shown;
      card.classList.toggle("is-removed", isRemoved);
      if (shown) visible++;
    });

    resultCount.textContent = `(${visible})`;
    empty.hidden = visible !== 0;
    updateSavedCount();
  };

  const wireCard = (card, index) => {
    const title = card.dataset.title + "|" + card.dataset.school;
    const bookmark = card.querySelector(".bookmark-button");
    const remove = card.querySelector(".remove-button");
    card.querySelector(".course-index span").textContent = String(index + 1).padStart(2, "0");

    bookmark.setAttribute("aria-pressed", String(saved.has(title)));
    bookmark.classList.toggle("is-saved", saved.has(title));
    bookmark.textContent = saved.has(title) ? "♥" : "♡";
    bookmark.addEventListener("click", () => {
      if (saved.has(title)) saved.delete(title);
      else saved.add(title);
      writeSet(savedKey, saved);
      bookmark.classList.toggle("is-saved", saved.has(title));
      bookmark.setAttribute("aria-pressed", String(saved.has(title)));
      bookmark.textContent = saved.has(title) ? "♥" : "♡";
      updateSavedCount();
    });

    remove.addEventListener("click", () => {
      removed.add(title);
      writeSet(removedKey, removed);
      filterCourses();
    });
  };
  cards.forEach(wireCard);

  search.addEventListener("input", filterCourses);
  document.querySelector("#search-button").addEventListener("click", filterCourses);
  strand.addEventListener("change", filterCourses);
  categoryInputs.forEach((input) => input.addEventListener("change", filterCourses));
  sort.addEventListener("change", () => {
    const ordered = [...cards].sort((a, b) => sort.value === "az"
      ? a.dataset.title.localeCompare(b.dataset.title)
      : Number(a.querySelector(".course-index span").textContent) - Number(b.querySelector(".course-index span").textContent));
    ordered.forEach((card) => grid.append(card));
  });

  const clearSearchAndFilters = () => {
    search.value = "";
    strand.value = "";
    categoryInputs.forEach((input) => { input.checked = false; });
    filterCourses();
  };
  document.querySelector("#clear-filters").addEventListener("click", clearSearchAndFilters);
  document.querySelector("#empty-clear").addEventListener("click", clearSearchAndFilters);
  document.querySelectorAll("[data-query]").forEach((button) => button.addEventListener("click", () => {
    search.value = button.dataset.query;
    filterCourses();
    document.querySelector("#courses").scrollIntoView({ behavior: "smooth", block: "start" });
  }));
  document.querySelectorAll("[data-filter-shortcut]").forEach((link) => link.addEventListener("click", () => {
    search.value = link.dataset.filterShortcut;
    filterCourses();
  }));

  // ---- Add course (editors only: these elements don't exist for other visitors) ----
  const dialog = document.querySelector("#add-course-dialog");
  const form = document.querySelector("#add-course-form");
  const openBtn = document.querySelector("#open-add-course");

  if (dialog && form && openBtn) {
    openBtn.addEventListener("click", () => dialog.showModal());
    ["#close-add-course", "#cancel-add-course"].forEach((selector) => {
      const btn = document.querySelector(selector);
      if (btn) btn.addEventListener("click", () => dialog.close());
    });
    dialog.addEventListener("click", (event) => {
      if (event.target === dialog) dialog.close();
    });

    form.addEventListener("submit", async (event) => {
      event.preventDefault();
      const data = new FormData(form);
      const course = {
        title: String(data.get("title")).trim(),
        school: String(data.get("school")).trim(),
        strand: String(data.get("strand")),
        category: String(data.get("category")),
        description: String(data.get("description")).trim(),
        careers: String(data.get("careers")).trim()
      };
      if (cards.some((card) =>
        card.dataset.title.toLocaleLowerCase() === course.title.toLocaleLowerCase() &&
        card.dataset.school.toLocaleLowerCase() === course.school.toLocaleLowerCase())) {
        alert("This course is already listed for that school.");
        return;
      }
      const token = document.querySelector('input[name="__RequestVerificationToken"]').value;
      try {
        const res = await fetch("/courses/add", {
          method: "POST",
          headers: { "Content-Type": "application/json", "RequestVerificationToken": token },
          body: JSON.stringify(course)
        });
        if (res.ok) {
          location.reload();
        } else {
          alert(res.status === 401 || res.status === 403
            ? "Editor access expired. Enter the access code again."
            : "Could not add the course. Check the fields.");
        }
      } catch {
        alert("Could not reach the server.");
      }
    });
  }

  updateSavedCount();
  filterCourses();
})();