(() => {
  const grid = document.querySelector("#course-grid");
  if (!grid) return;

  let cards = [...grid.querySelectorAll(".course-card")];
  const search = document.querySelector("#course-search");
  const strand = document.querySelector("#strand-filter");
  const categoryInputs = [...document.querySelectorAll(".interest-list input")];
  const sort = document.querySelector("#course-sort");
  const empty = document.querySelector("#empty-state");
  const resultCount = document.querySelector("#result-count");
  const savedCount = document.querySelector("#saved-count");
  const removedKey = "coursecompass.removedCourses";
  const savedKey = "coursecompass.savedCourses";
  const addedKey = "coursecompass.addedCourses";

  const readSet = (key) => {
    try {
      const values = JSON.parse(localStorage.getItem(key) || "[]");
      return new Set(Array.isArray(values) ? values : []);
    } catch {
      return new Set();
    }
  };
  const writeSet = (key, values) => localStorage.setItem(key, JSON.stringify([...values]));
  const readAddedCourses = () => {
    try {
      const courses = JSON.parse(localStorage.getItem(addedKey) || "[]");
      return Array.isArray(courses) ? courses : [];
    } catch {
      return [];
    }
  };
  let removed = readSet(removedKey);
  let saved = readSet(savedKey);

  const escapeHtml = (value) => value.replace(/[&<>"']/g, (character) => ({
    "&": "&amp;", "<": "&lt;", ">": "&gt;", '"': "&quot;", "'": "&#39;"
  })[character]);
  const createCourseCard = (course, index) => {
    const card = document.createElement("article");
    card.className = "course-card";
    card.dataset.title = course.title;
    card.dataset.school = course.school;
    card.dataset.strand = course.strand;
    card.dataset.category = course.category;
    card.dataset.careers = course.careers;
    card.dataset.description = course.description;
    card.innerHTML = `<div class="card-cover cover-${course.color}"><span class="cover-symbol">${course.icon}</span><button class="bookmark-button" type="button" aria-label="Save ${escapeHtml(course.title)}" aria-pressed="false">♡</button><span class="strand-chip">${escapeHtml(course.strand)}</span><span class="course-index">COURSE <span>${String(index + 1).padStart(2, "0")}</span></span></div><div class="card-body"><div class="course-school"><span>⌂</span> ${escapeHtml(course.school)}</div><h3>${escapeHtml(course.title)}</h3><p class="course-description">${escapeHtml(course.description)}</p><div class="course-careers"><span>RELATED CAREERS &amp; KEYWORDS</span><p>${escapeHtml(course.careers)}</p></div><div class="card-footer"><span class="duration"><span>◷</span> Duration varies</span><button class="remove-button" type="button" aria-label="Remove ${escapeHtml(course.title)} course from this list" title="Remove from course list">×</button></div></div>`;
    return card;
  };
  readAddedCourses().forEach((course, index) => grid.append(createCourseCard(course, cards.length + index)));
  cards = [...grid.querySelectorAll(".course-card")];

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
      const isRemoved = removed.has(title);
      const matches = !isRemoved && matchesTerms && matchesStrand && matchesCategories;
      card.hidden = !matches;
      if (matches) visible++;
    });

    resultCount.textContent = `(${visible})`;
    empty.hidden = visible !== 0;
    updateSavedCount();
  };

  const wireCard = (card, index) => {
    const title = card.dataset.title;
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

  const dialog = document.querySelector("#add-course-dialog");
  const form = document.querySelector("#add-course-form");
  form.elements.title.addEventListener("input", () => form.elements.title.setCustomValidity(""));
  document.querySelector("#open-add-course").addEventListener("click", () => dialog.showModal());
  ["#close-add-course", "#cancel-add-course"].forEach((selector) => document.querySelector(selector).addEventListener("click", () => dialog.close()));
  dialog.addEventListener("click", (event) => {
    if (event.target === dialog) dialog.close();
  });
  form.addEventListener("submit", (event) => {
    event.preventDefault();
    const data = new FormData(form);
    const course = {
      title: String(data.get("title")).trim(),
      school: String(data.get("school")).trim(),
      strand: String(data.get("strand")),
      category: String(data.get("category")),
      description: String(data.get("description")).trim(),
      careers: String(data.get("careers")).trim(),
      color: ["violet", "blue", "mint", "peach", "yellow"][readAddedCourses().length % 5],
      icon: "✦"
    };
    if (cards.some((card) => card.dataset.title.toLocaleLowerCase() === course.title.toLocaleLowerCase())) {
      form.elements.title.setCustomValidity("A course with this name is already in the list.");
      form.reportValidity();
      return;
    }
    form.elements.title.setCustomValidity("");
    const added = readAddedCourses();
    added.push(course);
    localStorage.setItem(addedKey, JSON.stringify(added));
    const card = createCourseCard(course, cards.length);
    grid.append(card);
    cards.push(card);
    wireCard(card, cards.length - 1);
    clearSearchAndFilters();
    sort.value = "recommended";
    dialog.close();
    form.reset();
    document.querySelector("#courses").scrollIntoView({ behavior: "smooth", block: "start" });
  });

  updateSavedCount();
  filterCourses();
})();
