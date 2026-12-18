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
  let showSaved = new URLSearchParams(location.search).get("saved") === "1";
  const savedBanner = document.querySelector("#saved-banner");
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
  let saved = readSet(savedKey);

  const navParams = new URLSearchParams(location.search);
  let activeNav = navParams.get("nav") === "strand" ? "strand" : (navParams.has("careers") ? "careers" : null);
  const syncNav = () => {
    const mode = showSaved ? "saved" : (activeNav || "find");
    [["find", "[data-find-link]"], ["careers", "[data-careers-link]"],
     ["strand", "[data-strand-link]"], ["saved", "[data-saved-link]"]]
      .forEach(([name, selector]) => document.querySelector(selector)?.classList.toggle("active", mode === name));
  };

  const updateSavedCount = () => {
    savedCount.textContent = String([...saved].filter((id) => cards.some((c) => c.dataset.id === id)).length);
  };

  const haystacks = new Map(cards.map((card) => [card,
  [card.dataset.degree, card.dataset.title, card.dataset.code, card.dataset.school,
   card.dataset.strand, card.dataset.category, card.dataset.careers,
   card.dataset.summary, card.dataset.description].join(" ").toLocaleLowerCase()]));

  const icons = new Map(cards.map((card) => [card, card.querySelector(".cover-symbol")?.textContent.trim() || ""]));
  const selectedIcons = new Set();

  const filterCourses = () => {
    const terms = search.value.trim().toLocaleLowerCase().split(/\s+/).filter(Boolean);
    const selectedCategories = categoryInputs.filter((input) => input.checked).map((input) => input.value);
    let visible = 0;

    cards.forEach((card) => {
      const matchesTerms = terms.every((term) => haystacks.get(card).includes(term));
      const matchesStrand = !strand.value || card.dataset.strand.split(",").includes(strand.value);
      const matchesCategories = !selectedCategories.length || selectedCategories.includes(card.dataset.category);
      const matchesSaved = !showSaved || saved.has(card.dataset.id);
      const matchesIcon = !selectedIcons.size || selectedIcons.has(icons.get(card));
      const shown = matchesTerms && matchesStrand && matchesCategories && matchesSaved && matchesIcon;
      card.hidden = !shown;
      if (shown) visible++;
    });

    savedBanner.hidden = !showSaved;
    syncNav();

    resultCount.textContent = `(${visible})`;
    empty.hidden = visible !== 0;
    empty.querySelector("p").textContent = showSaved && saved.size === 0
      ? "You haven't saved any courses yet. Tap the heart on a card to save one."
      : "Try another keyword or clear your filters to see more courses.";
    updateSavedCount();
  };

  const iconButtons = new Map();
  const syncIconButtons = () => iconButtons.forEach((btn, symbol) => {
    const on = selectedIcons.has(symbol);
    btn.classList.toggle("is-on", on);
    btn.setAttribute("aria-pressed", String(on));
  });
  const iconNames = {
    "⌘": "Technology", "+": "Health", "◉": "People & society", "₱": "Business & finance",
    "⌂": "Design & building", "✳": "Hospitality & media", "⚙": "Engineering", "✎": "Education",
    "✿": "Agriculture & environment", "§": "Law & public service", "✦": "General"
  };
  {
    const counts = new Map();
    cards.forEach((card) => {
      const symbol = icons.get(card);
      if (symbol) counts.set(symbol, (counts.get(symbol) || 0) + 1);
    });
    const after = document.querySelector(".interest-list");
    if (after && counts.size) {
      const wrap = document.createElement("div");
      wrap.className = "icon-filter";
      wrap.innerHTML = '<div class="icon-filter-list"></div>';
      const list = wrap.querySelector(".icon-filter-list");
      [...counts.entries()].sort((a, b) => b[1] - a[1] || a[0].localeCompare(b[0])).forEach(([symbol, n]) => {
        const btn = document.createElement("button");
        btn.type = "button";
        btn.className = "icon-chip";
        const label = iconNames[symbol] || "Other";
        btn.title = `${label}: ${n} course${n === 1 ? "" : "s"}`;
        btn.setAttribute("aria-label", btn.title);
        btn.setAttribute("aria-pressed", "false");
        const sym = document.createElement("span");
        sym.className = "icon-chip-symbol";
        sym.textContent = symbol;
        const name = document.createElement("span");
        name.className = "icon-chip-name";
        name.textContent = label;
        const count = document.createElement("span");
        count.className = "icon-chip-count";
        count.textContent = String(n);
        btn.append(sym, name, count);
        btn.addEventListener("click", () => {
          if (selectedIcons.has(symbol)) selectedIcons.delete(symbol);
          else selectedIcons.add(symbol);
          activeNav = selectedIcons.size ? "careers" : null;
          syncIconButtons();
          filterCourses();
        });
        iconButtons.set(symbol, btn);
        list.append(btn);
      });
      after.replaceWith(wrap);
    }
  }

  let openEdit = () => {};

  const wireCard = (card, index) => {
    const key = card.dataset.id;
    const bookmark = card.querySelector(".bookmark-button");
    const remove = card.querySelector(".remove-button");
    card.querySelector(".course-index span").textContent = String(index + 1).padStart(2, "0");

    bookmark.setAttribute("aria-pressed", String(saved.has(key)));
    bookmark.classList.toggle("is-saved", saved.has(key));
    bookmark.textContent = saved.has(key) ? "♥" : "♡";
    bookmark.addEventListener("click", () => {
      if (saved.has(key)) saved.delete(key);
      else saved.add(key);
      writeSet(savedKey, saved);
      bookmark.classList.toggle("is-saved", saved.has(key));
      bookmark.setAttribute("aria-pressed", String(saved.has(key)));
      bookmark.textContent = saved.has(key) ? "♥" : "♡";
      filterCourses();
    });

    const edit = card.querySelector(".edit-button");
    if (edit) edit.addEventListener("click", () => openEdit(card));

    if (remove) remove.addEventListener("click", async () => {
      if (!confirm(`Remove "${card.dataset.title}" from the list for all visitors?`)) return;
      const token = document.querySelector('input[name="__RequestVerificationToken"]').value;
      try {
        const res = await fetch("/courses/remove/" + encodeURIComponent(key), {
          method: "POST",
          headers: { "RequestVerificationToken": token }
        });
        if (res.ok) location.reload();
        else alert(res.status === 401 || res.status === 403
          ? "Editor access expired. Enter the access code again."
          : "Could not remove the course.");
      } catch {
        alert("Could not reach the server.");
      }
    });
  };
  cards.forEach(wireCard);

  let searchTimer;
  search.addEventListener("input", () => {
    activeNav = null;
    clearTimeout(searchTimer);
    searchTimer = setTimeout(filterCourses, 120);
  });
  document.querySelector("#search-button").addEventListener("click", filterCourses);
  strand.addEventListener("change", () => { activeNav = null; filterCourses(); });
  categoryInputs.forEach((input) => input.addEventListener("change", () => { activeNav = null; filterCourses(); }));
  sort.addEventListener("change", () => {
    const ordered = [...cards].sort((a, b) => sort.value === "az"
      ? a.dataset.title.localeCompare(b.dataset.title)
      : Number(a.querySelector(".course-index span").textContent) - Number(b.querySelector(".course-index span").textContent));
    ordered.forEach((card) => grid.append(card));
  });

  const clearSearchAndFilters = () => {
    activeNav = null;
    selectedIcons.clear();
    syncIconButtons();
    search.value = "";
    strand.value = "";
    showSaved = false;
    history.replaceState(null, "", location.pathname);
    categoryInputs.forEach((input) => { input.checked = false; });
    filterCourses();
  };
  document.querySelector("#clear-filters").addEventListener("click", clearSearchAndFilters);
  document.querySelector("#show-all").addEventListener("click", () => {
    activeNav = null;
    showSaved = false;
    history.replaceState(null, "", location.pathname);
    filterCourses();
  });

  document.querySelector("[data-saved-link]")?.addEventListener("click", (event) => {
    event.preventDefault();
    showSaved = true;
    history.replaceState(null, "", "?saved=1#courses");
    filterCourses();
    document.querySelector("#courses").scrollIntoView({ behavior: "smooth" });
  });
  document.querySelector("[data-find-link]")?.addEventListener("click", (event) => {
    event.preventDefault();
    clearSearchAndFilters();
    document.querySelector("#courses").scrollIntoView({ behavior: "smooth", block: "start" });
  });
  document.querySelector("[data-strand-link]")?.addEventListener("click", (event) => {
    event.preventDefault();
    clearSearchAndFilters();
    activeNav = "strand";
    search.value = "STEM";
    history.replaceState(null, "", "?q=STEM&nav=strand#courses");
    filterCourses();
    document.querySelector("#courses").scrollIntoView({ behavior: "smooth", block: "start" });
  });
  document.querySelector("#empty-clear").addEventListener("click", clearSearchAndFilters);
  document.querySelectorAll("[data-query]").forEach((button) => button.addEventListener("click", () => {
    activeNav = null;
    search.value = button.dataset.query;
    filterCourses();
    document.querySelector("#courses").scrollIntoView({ behavior: "smooth", block: "start" });
  }));
  document.querySelectorAll("[data-filter-shortcut]").forEach((link) => link.addEventListener("click", () => {
    search.value = link.dataset.filterShortcut;
    filterCourses();
  }));

  const browseCareers = document.querySelector("#browse-careers");
  const focusIcons = () => {
    activeNav = "careers";
    syncNav();
    const list = document.querySelector(".icon-filter-list");
    if (!list) return;
    (list.closest(".filters") || list).scrollIntoView({ behavior: "smooth", block: "start" });
    list.classList.remove("flash");
    void list.offsetWidth;
    list.classList.add("flash");
    setTimeout(() => list.classList.remove("flash"), 1800);
  };
  if (browseCareers) browseCareers.addEventListener("click", (event) => {
    event.preventDefault();
    focusIcons();
  });

  const dialog = document.querySelector("#add-course-dialog");
  const form = document.querySelector("#add-course-form");
  const openBtn = document.querySelector("#open-add-course");

  if (dialog && form && openBtn) {
    let editingId = null;
    const titleEl = document.querySelector("#add-course-title");
    const eyebrowEl = document.querySelector("#dialog-eyebrow");
    const saveLabel = document.querySelector("#save-label");

    const setMode = (id) => {
      editingId = id;
      titleEl.textContent = id ? "Edit course" : "Add a course";
      eyebrowEl.textContent = id ? "UPDATE THE CATALOG" : "GROW THE CATALOG";
      saveLabel.textContent = id ? "Save changes" : "Add course";
    };

    openBtn.addEventListener("click", () => {
      form.reset();
      setMode(null);
      dialog.showModal();
    });

    openEdit = (card) => {
      let c;
      try { c = JSON.parse(card.dataset.edit || "{}"); } catch { return; }
      form.reset();
      setMode(card.dataset.id);
      form.elements.degree.value = c.Degree ?? "";
      form.elements.title.value = c.Course_Name ?? "";
      form.elements.colleges.value = (c.Colleges || []).join("\n");
      form.querySelectorAll('input[name="strand"]').forEach((box) => { box.checked = (c.Strand || []).includes(box.value); });
      form.elements.category.value = Array.from(form.elements.category.options)
        .find(option => option.value.toLowerCase() === c.Category?.toLowerCase())?.value ?? "";
      form.elements.summary.value = c.Summary ?? "";
      form.elements.description.value = c.Course_Description ?? "";
      form.elements.careers.value = (c.Careers || []).join("\n");
      form.elements.duration.value = c.Duration ?? "4 years";
      form.elements.icon.value = c.Icon ?? "✳";
      form.elements.color.value = c.Color ?? "violet";
      dialog.showModal();
    };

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
      const strands = data.getAll("strand").map(String);
      const colleges = String(data.get("colleges")).split(/\r?\n/).map((s) => s.trim()).filter(Boolean);
      if (!strands.length) { alert("Choose at least one SHS strand."); return; }
      if (!colleges.length) { alert("Add at least one college or university."); return; }

      const course = {
        degree: String(data.get("degree")).trim(),
        title: String(data.get("title")).trim(),
        colleges,
        strands,
        category: String(data.get("category")),
        summary: String(data.get("summary")).trim(),
        description: String(data.get("description")).trim(),
        careers: String(data.get("careers")).trim(),
        careersByLine: true,
        duration: String(data.get("duration") || "4 years").trim(),
        icon: String(data.get("icon") || "✳"),
        color: String(data.get("color") || "violet")
      };

      const url = editingId ? "/courses/edit/" + encodeURIComponent(editingId) : "/courses/add";
      const token = document.querySelector('input[name="__RequestVerificationToken"]').value;
      try {
        const res = await fetch(url, {
          method: "POST",
          headers: { "Content-Type": "application/json", "RequestVerificationToken": token },
          body: JSON.stringify(course)
        });
        if (res.ok) {
          location.reload();
        } else if (res.status === 401 || res.status === 403) {
          alert("Editor access expired. Enter the access code again.");
        } else if (res.status === 409) {
          alert(editingId
            ? "Another course already has that name."
            : "This course is already listed for one of those schools.");
        } else {
          alert("Could not save the course. Check the fields.");
        }
      } catch {
        alert("Could not reach the server.");
      }
    });
  }

  const initialQuery = new URLSearchParams(location.search).get("q");
  if (initialQuery) search.value = initialQuery;

  updateSavedCount();
  filterCourses();
  if (initialQuery || showSaved) document.querySelector("#courses").scrollIntoView();

  const params = new URLSearchParams(location.search);
  if (params.get("careers") === "1") {
    focusIcons();
    params.delete("careers");
    const rest = params.toString();
    history.replaceState(null, "", location.pathname + (rest ? "?" + rest : "") + location.hash);
  }
})();
