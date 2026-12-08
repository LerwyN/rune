"use strict";

const mobileMenuToggle = document.querySelector("#mobileMenuToggle");
const mobileProfileToggle = document.querySelector("#mobileProfileToggle");
const mobileMenu = document.querySelector("#mobileMenu");
const mobileMenuClose = document.querySelector("#mobileMenuClose");
const mobileMenuBackdrop = document.querySelector("#mobileMenuBackdrop");
const mobileAccountSheet = document.querySelector("#mobileAccountSheet");
const mobileAccountScrim = document.querySelector("#mobileAccountScrim");
const mobileAccountClose = document.querySelector("#mobileAccountClose");
const mobileHelpToggle = document.querySelector("#mobileHelpToggle");
const mobileHelpLinks = document.querySelector("#mobileHelpLinks");
let setMobileMenuOpen = () => {};
let setMobileAccountOpen = () => {};
const siteHeader = document.querySelector(".site-header");

document
  .querySelectorAll(".rune-auth-simple .rune-auth-input-invalid, .rune-auth-simple .rune-auth-input.input-validation-error")
  .forEach((input) => {
    input.closest(".rune-auth-field")?.classList.add("auth-field-shake");
  });

function readStoredValue(key, fallback = null) {
  try {
    return window.localStorage.getItem(key) ?? fallback;
  } catch (error) {
    return fallback;
  }
}

function writeStoredValue(key, value) {
  try {
    window.localStorage.setItem(key, value);
    return true;
  } catch (error) {
    return false;
  }
}


const carouselButtonsByScroller = new Map();

document
  .querySelectorAll("[data-catalog-scroll][aria-controls]")
  .forEach((button) => {
    const scroller = document.getElementById(button.getAttribute("aria-controls"));
    if (!scroller) return;

    const buttons = carouselButtonsByScroller.get(scroller) || [];
    buttons.push(button);
    carouselButtonsByScroller.set(scroller, buttons);
  });

carouselButtonsByScroller.forEach((buttons, scroller) => {
  const updateScrollButtons = () => {
    const maxScrollLeft = Math.max(0, scroller.scrollWidth - scroller.clientWidth);
    const isAtStart = scroller.scrollLeft <= 1;
    const isAtEnd = scroller.scrollLeft >= maxScrollLeft - 1;

    buttons.forEach((button) => {
      const direction = Number(button.dataset.catalogScroll);
      button.disabled = direction < 0 ? isAtStart : isAtEnd;
    });
  };

  buttons.forEach((button) => {
    button.addEventListener("click", (event) => {
      event.preventDefault();
      event.stopPropagation();

      const direction = Number(button.dataset.catalogScroll);
      const scrollDistance = Math.max(scroller.clientWidth * 0.8, 260);

      scroller.scrollBy({
        left: direction * scrollDistance,
        behavior: "smooth",
      });
    });
  });

  scroller.addEventListener("scroll", updateScrollButtons, { passive: true });
  window.addEventListener("resize", updateScrollButtons, { passive: true });
  updateScrollButtons();
});

const storeSearch = document.querySelector("#storeSearch");
const storeSearchButton = document.querySelector("#storeSearchButton");
const catalogCards = Array.from(document.querySelectorAll(".catalog-game-card"));
const storeSearchEmpty = document.querySelector("#storeSearchEmpty");

if (catalogCards.length) {
  const gameHoverPreview = document.createElement("aside");
  gameHoverPreview.className = "game-hover-preview";
  gameHoverPreview.id = "gameHoverPreview";
  gameHoverPreview.setAttribute("role", "tooltip");
  document.body.appendChild(gameHoverPreview);

  let activeGameCard = null;

  const positionGamePreview = (card) => {
    const rect = card.getBoundingClientRect();
    const previewWidth = gameHoverPreview.offsetWidth;
    const margin = 12;
    let left = rect.right + margin;
    if (left + previewWidth > window.innerWidth - margin) {
      left = rect.left - previewWidth - margin;
    }
    left = Math.max(margin, Math.min(left, window.innerWidth - previewWidth - margin));
    const isPreviewOnRight = left >= rect.right;
    gameHoverPreview.classList.toggle("points-left", isPreviewOnRight);
    gameHoverPreview.classList.toggle("points-right", !isPreviewOnRight);

    const previewHeight = gameHoverPreview.offsetHeight;
    const top = Math.max(
      margin,
      Math.min(rect.top, window.innerHeight - previewHeight - margin),
    );
    gameHoverPreview.style.left = `${left}px`;
    gameHoverPreview.style.top = `${top}px`;
  };

  const hideGamePreview = () => {
    activeGameCard?.removeAttribute("aria-describedby");
    activeGameCard = null;
    gameHoverPreview.classList.remove("is-visible");
  };

  const showGamePreview = (card) => {
    if (activeGameCard && activeGameCard !== card) {
      activeGameCard.removeAttribute("aria-describedby");
    }
    activeGameCard = card;
    card.setAttribute("aria-describedby", gameHoverPreview.id);
    gameHoverPreview.replaceChildren();

    const title = document.createElement("h3");
    title.textContent = card.dataset.gameTitle || "Oyun";
    const releaseDate = document.createElement("time");
    releaseDate.textContent = `Yayınlandı: ${card.dataset.gameReleaseDate || "Tarih açıklanmadı"}`;
    const description = document.createElement("p");
    description.textContent = card.dataset.gameDescription || "Bu oyun için henüz açıklama eklenmedi.";
    const tagLabel = document.createElement("div");
    tagLabel.className = "game-hover-preview-label";
    tagLabel.textContent = "Etiketler:";
    const tags = document.createElement("div");
    tags.className = "game-hover-preview-tags";
    (card.dataset.gameTags || "").split("|").filter(Boolean).forEach((tag) => {
      const chip = document.createElement("span");
      chip.textContent = tag;
      tags.appendChild(chip);
    });
    const divider = document.createElement("div");
    divider.className = "game-hover-preview-divider";
    const genreLine = document.createElement("div");
    genreLine.className = "game-hover-preview-genre";
    const genreLabel = document.createElement("strong");
    genreLabel.textContent = "Tür:";
    const genreNames = document.createElement("span");
    genreNames.textContent = (card.dataset.gameGenres || "").split("|").filter(Boolean).join(", ") || "Belirtilmedi";
    genreLine.append(genreLabel, genreNames);

    gameHoverPreview.append(title, releaseDate, description);
    if (tags.childElementCount) gameHoverPreview.append(tagLabel, tags);
    gameHoverPreview.append(divider, genreLine);
    gameHoverPreview.classList.add("is-visible");
    positionGamePreview(card);
  };

  catalogCards.forEach((card) => {
    card.addEventListener("pointerenter", (event) => {
      if (event.pointerType !== "touch") showGamePreview(card);
    });
    card.addEventListener("pointerleave", hideGamePreview);
    card.addEventListener("focusin", () => showGamePreview(card));
    card.addEventListener("focusout", (event) => {
      if (!card.contains(event.relatedTarget)) hideGamePreview();
    });
  });

  window.addEventListener("resize", () => {
    if (activeGameCard) positionGamePreview(activeGameCard);
  });
  document.addEventListener("keydown", (event) => {
    if (event.key === "Escape") hideGamePreview();
  });
}

function filterStoreGames() {
  if (!storeSearch) return;

  const query = storeSearch.value.trim().toLocaleLowerCase("tr-TR");
  let visibleCount = 0;

  catalogCards.forEach((card) => {
    const title = card.querySelector("h3")?.textContent || "";
    const isVisible = title.toLocaleLowerCase("tr-TR").includes(query);
    card.hidden = !isVisible;
    if (isVisible) visibleCount += 1;
  });

  if (storeSearchEmpty) {
    storeSearchEmpty.hidden = query.length === 0 || visibleCount > 0;
  }

  window.dispatchEvent(new Event("resize"));
}

storeSearch?.addEventListener("input", filterStoreGames);
storeSearchButton?.addEventListener("click", () => {
  filterStoreGames();
  storeSearch?.focus();
  document.querySelector("#popularGamesScroller")?.scrollIntoView({
    behavior: "smooth",
    block: "center",
  });
});
storeSearch?.addEventListener("keydown", (event) => {
  if (event.key !== "Enter") return;
  event.preventDefault();
  storeSearchButton?.click();
  if (!storeSearchButton) filterStoreGames();
});

if (siteHeader) {
  let lastHeaderScrollY = window.scrollY;
  const updateHeaderTransparency = () => {
    const currentScrollY = window.scrollY;
    const scrollProgress = Math.min(Math.max(currentScrollY, 0) / 220, 1);
    const alpha = 0.92 - scrollProgress * 0.64;

    siteHeader.style.setProperty("--navbar-background-alpha", alpha.toFixed(3));

    if (currentScrollY <= 12 || document.body.classList.contains("mobile-menu-open")) {
      siteHeader.classList.remove("is-hidden");
    } else if (currentScrollY > lastHeaderScrollY + 4) {
      siteHeader.classList.add("is-hidden");
    } else if (currentScrollY < lastHeaderScrollY - 4) {
      siteHeader.classList.remove("is-hidden");
    }

    lastHeaderScrollY = currentScrollY;
  };

  updateHeaderTransparency();
  window.addEventListener("scroll", updateHeaderTransparency, { passive: true });
}

document.querySelectorAll(".profile-dropdown-language, .mobile-sheet-language").forEach((picker) => {
  const trigger = picker.querySelector(".language-picker-trigger");
  const options = picker.querySelector(".language-picker-options");
  const currentLanguage = picker.querySelector(".language-picker-current");
  if (!trigger || !options || !currentLanguage) return;

  trigger.addEventListener("click", () => {
    const shouldOpen = trigger.getAttribute("aria-expanded") !== "true";
    document.querySelectorAll(".language-picker-trigger").forEach((otherTrigger) => {
      otherTrigger.setAttribute("aria-expanded", "false");
      const otherOptions = otherTrigger.parentElement?.querySelector(".language-picker-options");
      if (otherOptions) otherOptions.hidden = true;
    });
    trigger.setAttribute("aria-expanded", String(shouldOpen));
    options.hidden = !shouldOpen;
  });

  options.querySelectorAll('[role="option"]').forEach((option) => {
    option.addEventListener("click", () => {
      currentLanguage.textContent = option.dataset.language || option.textContent.trim();
      options.querySelectorAll('[role="option"]').forEach((item) => {
        item.setAttribute("aria-selected", String(item === option));
      });
      options.hidden = true;
      trigger.setAttribute("aria-expanded", "false");
    });
  });
});

document.addEventListener("click", (event) => {
  document.querySelectorAll(".profile-dropdown-language, .mobile-sheet-language").forEach((picker) => {
    if (picker.contains(event.target)) return;
    picker.querySelector(".language-picker-options")?.setAttribute("hidden", "");
    picker.querySelector(".language-picker-trigger")?.setAttribute("aria-expanded", "false");
  });
});

document.addEventListener("keydown", (event) => {
  if (event.key !== "Escape") return;
  document.querySelectorAll(".profile-dropdown-language, .mobile-sheet-language").forEach((picker) => {
    picker.querySelector(".language-picker-options")?.setAttribute("hidden", "");
    picker.querySelector(".language-picker-trigger")?.setAttribute("aria-expanded", "false");
  });
});

if (mobileMenuToggle && mobileMenu) {
  const menuTriggers = [mobileMenuToggle];
  const mobileMenuHome = mobileMenu.querySelector("[data-mobile-menu-home]");
  const mobileSubmenuTriggers = mobileMenu.querySelectorAll("[data-mobile-submenu-open]");
  const mobileSubmenus = mobileMenu.querySelectorAll("[data-mobile-submenu]");

  const showMobileMenuHome = () => {
    mobileMenuHome.hidden = false;
    mobileSubmenus.forEach((submenu) => {
      submenu.hidden = true;
    });
    mobileSubmenuTriggers.forEach((trigger) => {
      trigger.setAttribute("aria-expanded", "false");
    });
  };

  mobileSubmenuTriggers.forEach((trigger) => {
    trigger.setAttribute("aria-expanded", "false");
    trigger.addEventListener("click", () => {
      const submenuName = trigger.dataset.mobileSubmenuOpen;
      const submenu = mobileMenu.querySelector(`[data-mobile-submenu="${submenuName}"]`);
      if (!submenu || !mobileMenuHome) return;

      mobileMenuHome.hidden = true;
      mobileSubmenus.forEach((item) => {
        item.hidden = item !== submenu;
      });
      mobileSubmenuTriggers.forEach((item) => {
        item.setAttribute("aria-expanded", String(item === trigger));
      });
      submenu.querySelector("h2")?.focus();
    });
  });

  mobileMenu.querySelectorAll("[data-mobile-submenu-back]").forEach((button) => {
    button.addEventListener("click", () => {
      const activeSubmenu = button.closest("[data-mobile-submenu]");
      const submenuName = activeSubmenu?.dataset.mobileSubmenu;
      showMobileMenuHome();
      mobileMenu.querySelector(`[data-mobile-submenu-open="${submenuName}"]`)?.focus();
    });
  });

  setMobileMenuOpen = (isOpen) => {
    if (!isOpen) showMobileMenuHome();
    if (isOpen) siteHeader?.classList.remove("is-hidden");
    mobileMenu.classList.toggle("show", isOpen);
    mobileMenuBackdrop?.classList.toggle("show", isOpen);
    mobileMenu.setAttribute("aria-hidden", String(!isOpen));
    document.body.classList.toggle("mobile-menu-open", isOpen);
    menuTriggers.forEach((trigger) => {
      trigger.setAttribute("aria-expanded", String(isOpen));
      trigger.setAttribute("aria-label", isOpen ? "Menüyü kapat" : "Menüyü aç");
    });
  };

  menuTriggers.forEach((trigger) => {
    trigger.addEventListener("click", () => {
      setMobileMenuOpen(!mobileMenu.classList.contains("show"));
    });
  });
  mobileMenuClose?.addEventListener("click", () => setMobileMenuOpen(false));
  mobileMenuBackdrop?.addEventListener("click", () => setMobileMenuOpen(false));
  mobileMenu.querySelectorAll("a").forEach((link) => {
    if (!link.matches("[data-whats-new-open]")) {
      link.addEventListener("click", () => setMobileMenuOpen(false));
    }
  });
  document.addEventListener("keydown", (event) => {
    if (event.key === "Escape" && mobileMenu.classList.contains("show")) {
      setMobileMenuOpen(false);
      mobileMenuToggle.focus();
    }
  });
}

if (mobileProfileToggle && mobileAccountSheet) {
  setMobileAccountOpen = (isOpen) => {
    mobileAccountSheet.classList.toggle("show", isOpen);
    mobileAccountScrim?.classList.toggle("show", isOpen);
    mobileAccountSheet.setAttribute("aria-hidden", String(!isOpen));
    mobileProfileToggle.setAttribute("aria-expanded", String(isOpen));
    mobileProfileToggle.setAttribute(
      "aria-label",
      isOpen ? "Hesap menüsünü kapat" : "Hesap menüsünü aç",
    );
    document.body.classList.toggle("mobile-account-open", isOpen);
  };

  mobileProfileToggle.addEventListener("click", () => {
    if (mobileMenu?.classList.contains("show")) setMobileMenuOpen(false);
    setMobileAccountOpen(!mobileAccountSheet.classList.contains("show"));
  });
  mobileAccountScrim?.addEventListener("click", () => setMobileAccountOpen(false));
  mobileAccountClose?.addEventListener("click", () => setMobileAccountOpen(false));
  mobileAccountSheet.querySelectorAll("a").forEach((link) => {
    link.addEventListener("click", () => setMobileAccountOpen(false));
  });
  mobileHelpToggle?.addEventListener("click", () => {
    const isExpanded = mobileHelpToggle.getAttribute("aria-expanded") !== "true";
    mobileHelpToggle.setAttribute("aria-expanded", String(isExpanded));
    if (mobileHelpLinks) mobileHelpLinks.hidden = !isExpanded;
  });
  document.addEventListener("keydown", (event) => {
    if (event.key === "Escape" && mobileAccountSheet.classList.contains("show")) {
      setMobileAccountOpen(false);
      mobileProfileToggle.focus();
    }
  });
}

const navMiddle = document.querySelector(".navbar-middle");
const activePill = document.querySelector(".nav-active-pill");

if (navMiddle && activePill) {
  const navLinks = navMiddle.querySelectorAll(
    ":scope > a, :scope > .nav-dropdown > a",
  );
  const activeLink = navMiddle.querySelector(
    ":scope > a.active, :scope > .nav-dropdown > a.active",
  );
  function moveActivePill(link) {
    if (!link) return;
    const navRect = navMiddle.getBoundingClientRect();
    const linkRect = link.getBoundingClientRect();

    activePill.style.left = `${linkRect.left - navRect.left}px`;
    activePill.style.top = `${linkRect.top - navRect.top}px`;
    activePill.style.width = `${linkRect.width}px`;
    activePill.style.height = `${linkRect.height}px`;
  }
  if (activeLink) {
    activePill.style.transition = "none";
    moveActivePill(activeLink);
    requestAnimationFrame(() => {
      requestAnimationFrame(() => {
        activePill.style.transition =
          "all 0.35s cubic-bezier(0.2, 0.8, 0.2, 1)";
      });
    });
  }
  navLinks.forEach((link) => {
    link.addEventListener("click", (event) => {
    const href = link.getAttribute("href");
    if (!href || href === "#") return;
    // Yeni sekmede açılacak bağlantılara müdahale etme.
    if (link.target === "_blank") return;
    if (link.classList.contains("active")) return;
      event.preventDefault();
      navLinks.forEach((navLink) => {
        navLink.classList.remove("active");
      });
      link.classList.add("active");
      moveActivePill(link);
      setTimeout(() => {
        window.location.href = link.href;
      }, 350);
    });
  });
  window.addEventListener("resize", () => {
    const currentActiveLink = navMiddle.querySelector(
      ":scope > a.active, :scope > .nav-dropdown > a.active",
    );
    if (currentActiveLink) moveActivePill(currentActiveLink);
  });
}

const featuredOptions = Array.from(
  document.querySelectorAll(".featured-game-list .featured-game-option"),
);
const featuredGames = featuredOptions.map((option) => ({
  id: Number(option.dataset.featuredId),
  title: option.dataset.featuredTitle || "",
  description: option.dataset.featuredDescription || "",
  image: option.dataset.featuredImage || "",
}));

const featuredBanner = document.querySelector("#featuredBanner");
const bannerSlides = featuredGames;

bannerSlides.forEach((game) => {
  if (!game.image) return;

  const img = new Image();
  img.src = game.image;
});

let currentGameIndex = 0;
const bannerTitle = document.querySelector("#bannerTitle");
const bannerDescription = document.querySelector("#bannerDescription");
const detailsButton = document.querySelector("#detailsButton");
const bannerProgressFill = document.querySelector(".banner-progress-fill");
let bannerInterval;
let bannerTransitionTimeout;

function showFeaturedGame() {
  if (!featuredBanner || !bannerTitle || !bannerDescription) {
    return;
  }

  const game = bannerSlides[currentGameIndex];

  if (!game) return;

  featuredOptions.forEach((option, index) => {
    const isActive = index === currentGameIndex;
    option.classList.toggle("active", isActive);
    option.setAttribute("aria-pressed", String(isActive));
  });

  const detailsUrl = new URL(featuredBanner.dataset.detailsUrl, window.location.origin);
  detailsUrl.searchParams.set("id", String(game.id));

  if (detailsButton) {
    detailsButton.textContent = "İncele";
    detailsButton.href = detailsUrl.pathname + detailsUrl.search;
    featuredBanner.dataset.detailsUrl = detailsUrl.pathname + detailsUrl.search;
  }
  
clearTimeout(bannerTransitionTimeout);
  featuredBanner.classList.add("banner-entering");

  bannerTransitionTimeout = setTimeout(() => {
    bannerTitle.textContent = game.title;
    bannerDescription.textContent = game.description;

    if (game.image) {
      featuredBanner.style.setProperty(
        "--banner-image",
        `linear-gradient(to right, rgba(0, 0, 0, 0.75) 0%, rgba(0, 0, 0, 0.35) 50%, rgba(0, 0, 0, 0) 100%), url("${game.image}")`,
      );
    }

    requestAnimationFrame(() => {
      featuredBanner.classList.remove("banner-entering");
    });
  }, 250);
}

function advanceFeaturedGame() {
  if (bannerSlides.length < 2) return;

  currentGameIndex = (currentGameIndex + 1) % bannerSlides.length;
  showFeaturedGame();
  resetBannerProgress();
}

function restartBannerInterval() {
  clearInterval(bannerInterval);

  if (bannerSlides.length > 1 && featuredBanner) {
    bannerInterval = setInterval(advanceFeaturedGame, 5000);
  }
}

function resetBannerProgress() {
  if (!bannerProgressFill) return;

  bannerProgressFill.style.transition = "none";
  bannerProgressFill.style.width = "0%";

  requestAnimationFrame(() => {
    requestAnimationFrame(() => {
      bannerProgressFill.style.transition = "width 5s linear";
      bannerProgressFill.style.width = "100%";
    });
  });
}

// Banner otomatik geçişi
if (bannerSlides.length > 0 && featuredBanner) {
  showFeaturedGame();
  resetBannerProgress();
  restartBannerInterval();

  featuredOptions.forEach((option, index) => {
    option.addEventListener("click", () => {
      currentGameIndex = index;
      showFeaturedGame();
      resetBannerProgress();
      restartBannerInterval();
    });
  });
}

// Profil menüsü
document.querySelectorAll("[data-profile-dropdown-toggle]").forEach((toggle) => {
  const dropdown = document.getElementById(toggle.getAttribute("aria-controls"));
  if (!dropdown) return;

  const closeDropdown = () => {
    dropdown.classList.remove("show");
    toggle.classList.remove("open");
    toggle.setAttribute("aria-expanded", "false");
  };

  toggle.addEventListener("click", () => {
    const isOpen = dropdown.classList.toggle("show");
    toggle.classList.toggle("open", isOpen);
    toggle.setAttribute("aria-expanded", String(isOpen));
  });

  document.addEventListener("click", (event) => {
    if (!dropdown.contains(event.target) && !toggle.contains(event.target)) {
      closeDropdown();
    }
  });

  document.addEventListener("keydown", (event) => {
    if (event.key === "Escape") closeDropdown();
  });
});

const guestHelpToggle = document.querySelector("#guestHelpToggle");
const guestHelpLinks = document.querySelector("#guestHelpLinks");
guestHelpToggle?.addEventListener("click", () => {
  const isExpanded = guestHelpToggle.getAttribute("aria-expanded") !== "true";
  guestHelpToggle.setAttribute("aria-expanded", String(isExpanded));
  if (guestHelpLinks) guestHelpLinks.hidden = !isExpanded;
});

// Tema değiştirme
const darkThemeBtn = document.querySelector(".dark-theme-btn");
const lightThemeBtn = document.querySelector(".light-theme-btn");

function setTheme(theme) {
  if (theme !== "dark" && theme !== "light") {
    theme = "light";
  }

  document.body.classList.remove("dark-mode", "light-mode");
  document.body.classList.add(theme + "-mode");

  writeStoredValue("rune-theme", theme);
}

setTheme(readStoredValue("rune-theme", "light"));

darkThemeBtn?.addEventListener("click", () => setTheme("dark"));
lightThemeBtn?.addEventListener("click", () => setTheme("light"));

function trapDialogFocus(dialog, event) {
  if (event.key !== "Tab") return;

  const focusable = Array.from(
    dialog.querySelectorAll(
      'a[href], button:not([disabled]), input:not([disabled]), [tabindex]:not([tabindex="-1"])',
    ),
  );

  if (focusable.length === 0) {
    event.preventDefault();
    dialog.focus();
    return;
  }

  const first = focusable[0];
  const last = focusable[focusable.length - 1];

  if (!dialog.contains(document.activeElement)) {
    event.preventDefault();
    first.focus();
  } else if (event.shiftKey && document.activeElement === first) {
    event.preventDefault();
    last.focus();
  } else if (!event.shiftKey && document.activeElement === last) {
    event.preventDefault();
    first.focus();
  }
}

const whatsNewOverlay = document.querySelector("#whatsNewOverlay");
const whatsNewDialog = document.querySelector("#whatsNewDialog");
const whatsNewClose = document.querySelector("#whatsNewClose");
const whatsNewOpenTriggers = document.querySelectorAll("[data-whats-new-open]");
let closeWhatsNewDialog = () => {};

if (whatsNewOverlay && whatsNewDialog && whatsNewClose) {
  const releaseVersion = whatsNewDialog.dataset.releaseVersion;
  const seenVersionKey = "rune-whats-new-seen-version";
  const seenVersion = readStoredValue(seenVersionKey);
  let whatsNewLastFocus = null;

  closeWhatsNewDialog = () => {
    whatsNewOverlay.hidden = true;
    document.body.classList.remove("whats-new-open");
    writeStoredValue(seenVersionKey, releaseVersion);
    whatsNewLastFocus?.focus?.({ preventScroll: true });
  };

  const openWhatsNewDialog = () => {
    whatsNewLastFocus = document.activeElement;
    whatsNewOverlay.hidden = false;
    document.body.classList.add("whats-new-open");
    requestAnimationFrame(() => whatsNewClose.focus({ preventScroll: true }));
  };

  whatsNewClose.addEventListener("click", closeWhatsNewDialog);

  whatsNewOpenTriggers.forEach((trigger) => {
    trigger.addEventListener("click", (event) => {
      event.preventDefault();

      if (mobileMenu?.contains(trigger)) {
        setMobileMenuOpen(false);
      }

      openWhatsNewDialog();
    });
  });

  const historyToggle = document.querySelector("#whatsNewHistoryToggle");
  const historyList = document.querySelector("#whatsNewHistoryList");
  historyToggle?.addEventListener("click", () => {
    const expanded = historyToggle.getAttribute("aria-expanded") !== "true";
    historyToggle.setAttribute("aria-expanded", String(expanded));
    if (historyList) historyList.hidden = !expanded;
  });

  document.querySelectorAll("[data-release-select]").forEach((button) => {
    button.addEventListener("click", () => {
      const selectedRelease = document.getElementById(button.dataset.releaseTarget);
      if (!selectedRelease) return;

      document.querySelectorAll("[data-release-panel]").forEach((panel) => {
        panel.hidden = panel !== selectedRelease;
      });
      document.querySelectorAll("[data-release-select]").forEach((releaseButton) => {
        if (releaseButton === button) releaseButton.setAttribute("aria-current", "true");
        else releaseButton.removeAttribute("aria-current");
      });
      document.querySelector("#whatsNewMain")?.scrollTo({ top: 0 });
    });
  });

  if (releaseVersion && seenVersion !== releaseVersion) {
    openWhatsNewDialog();
  }
}

document.addEventListener("keydown", (event) => {
  if (event.key === "Escape" && whatsNewOverlay && !whatsNewOverlay.hidden) {
    closeWhatsNewDialog();
  } else if (whatsNewDialog && whatsNewOverlay && !whatsNewOverlay.hidden) {
    trapDialogFocus(whatsNewDialog, event);
  }
});

featuredBanner.addEventListener("click", function (e) {
    if (e.target.closest("a, button")) return;

    window.location.href = detailsButton.href;
});

