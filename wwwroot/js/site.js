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

const gameStorePage = document.querySelector(".game-store-page[data-dominant-color-image]");
if (gameStorePage) {
  const coverColorSource = gameStorePage.dataset.dominantColorImage;
  if (coverColorSource) {
    const coverColorImage = new Image();
    coverColorImage.crossOrigin = "anonymous";
    coverColorImage.onload = () => {
      try {
        const canvas = document.createElement("canvas");
        canvas.width = 32;
        canvas.height = 32;
        const context = canvas.getContext("2d", { willReadFrequently: true });
        if (!context) return;

        context.drawImage(coverColorImage, 0, 0, canvas.width, canvas.height);
        const pixels = context.getImageData(0, 0, canvas.width, canvas.height).data;
        const colors = new Map();
        for (let index = 0; index < pixels.length; index += 4) {
          const red = pixels[index];
          const green = pixels[index + 1];
          const blue = pixels[index + 2];
          if (pixels[index + 3] < 128 || Math.max(red, green, blue) < 38) continue;

          const bucket = [red, green, blue].map((value) => Math.min(7, Math.floor(value / 32)));
          const key = bucket.join(",");
          const saturation = (Math.max(red, green, blue) - Math.min(red, green, blue)) / Math.max(red, green, blue);
          colors.set(key, (colors.get(key) || 0) + 1 + saturation * 0.4);
        }

        const dominantColor = [...colors.entries()].sort((first, second) => second[1] - first[1])[0]?.[0];
        if (!dominantColor) return;
        const rgb = dominantColor.split(",").map((bucket) => Math.min(255, Number(bucket) * 32 + 16));
        gameStorePage.style.setProperty("--game-cover-dominant", rgb.join(" "));
      } catch {
        // Keep the subtle fallback glow if the image cannot be sampled.
      }
    };
    coverColorImage.src = coverColorSource;
  }
}

document.querySelectorAll("img").forEach((image) => {
  image.draggable = false;
});

document.querySelectorAll(".rune-success-toast").forEach((toast) => {
  toast.querySelector(".rune-success-toast-close")?.addEventListener("click", () => {
    toast.classList.add("is-dismissed");
    window.setTimeout(() => toast.remove(), 200);
  });
});

document.addEventListener("dragstart", (event) => {
  if (event.target instanceof HTMLImageElement) event.preventDefault();
});

document.querySelectorAll("[data-password-visibility-toggle]").forEach((toggle) => {
  const passwordInput = toggle.closest(".rune-auth-password-input")?.querySelector("input");
  if (!passwordInput) return;

  toggle.addEventListener("click", () => {
    const showPassword = passwordInput.type === "password";
    passwordInput.type = showPassword ? "text" : "password";
    toggle.setAttribute("aria-pressed", String(showPassword));
    toggle.setAttribute("aria-label", showPassword ? "Şifreyi gizle" : "Şifreyi göster");
    toggle.querySelector("[data-password-eye]")?.toggleAttribute("hidden", showPassword);
    toggle.querySelector("[data-password-eye-off]")?.toggleAttribute("hidden", !showPassword);
    passwordInput.focus();
  });
});

document.querySelectorAll(".rune-login-page .rune-auth-form").forEach((form) => {
  form.addEventListener("submit", (event) => {
    if (!form.checkValidity()) return;

    const button = event.submitter || form.querySelector('button[type="submit"]');
    if (!button || button.disabled) {
      event.preventDefault();
      return;
    }

    button.disabled = true;
    button.classList.add("is-loading");
    button.querySelector(".rune-auth-submit-spinner")?.removeAttribute("hidden");
    const label = button.querySelector("[data-submit-label]");
    if (label) label.textContent = button.dataset.loadingText || "Bekleyin…";
  });
});

const gameGalleryStage = document.querySelector(".game-gallery-stage");
if (gameGalleryStage) {
  const galleryImage = gameGalleryStage.querySelector("[data-gallery-main-image]");
  const galleryVideo = gameGalleryStage.querySelector("[data-gallery-main-video]");
  const galleryVideoControls = gameGalleryStage.querySelector("[data-gallery-video-controls]");
  const galleryVideoPlay = gameGalleryStage.querySelector("[data-gallery-video-play]");
  const galleryVideoOverlayPlay = gameGalleryStage.querySelector("[data-gallery-video-overlay-play]");
  const galleryVideoProgress = gameGalleryStage.querySelector("[data-gallery-video-progress]");
  const galleryVideoCurrent = gameGalleryStage.querySelector("[data-gallery-video-current]");
  const galleryVideoDuration = gameGalleryStage.querySelector("[data-gallery-video-duration]");
  const galleryVideoMute = gameGalleryStage.querySelector("[data-gallery-video-mute]");
  const galleryVideoVolume = gameGalleryStage.querySelector("[data-gallery-video-volume]");
  const galleryVideoFullscreen = gameGalleryStage.querySelector("[data-gallery-video-fullscreen]");
  const galleryImageFullscreen = gameGalleryStage.querySelector("[data-gallery-image-fullscreen]");
  const galleryThumbnails = Array.from(document.querySelectorAll("[data-gallery-select]"));
  const previousGalleryButton = gameGalleryStage.querySelector("[data-gallery-prev]");
  const nextGalleryButton = gameGalleryStage.querySelector("[data-gallery-next]");
  let activeGalleryIndex = Math.max(
    0,
    galleryThumbnails.findIndex((thumbnail) => thumbnail.getAttribute("aria-pressed") === "true"),
  );
  let galleryPointerStart = null;
  let galleryArrowHideTimeout = null;
  let galleryVideoControlsHideTimeout = null;
  let lastVideoVolume = galleryVideo?.volume || 1;

  const revealGalleryArrows = () => {
    gameGalleryStage.classList.remove("is-arrows-hidden");
    window.clearTimeout(galleryArrowHideTimeout);
    galleryArrowHideTimeout = window.setTimeout(() => {
      gameGalleryStage.classList.add("is-arrows-hidden");
    }, 2000);
  };

  const revealGalleryVideoControls = () => {
    gameGalleryStage.classList.remove("is-video-controls-hidden");
    window.clearTimeout(galleryVideoControlsHideTimeout);
    if (galleryVideo && !galleryVideo.paused && !galleryVideo.ended) {
      galleryVideoControlsHideTimeout = window.setTimeout(() => {
        if (!galleryVideo.paused && !galleryVideo.ended)
          gameGalleryStage.classList.add("is-video-controls-hidden");
      }, 2000);
    }
  };

  const formatVideoTime = (time) => {
    if (!Number.isFinite(time)) return "0:00";
    const minutes = Math.floor(time / 60);
    const seconds = Math.floor(time % 60).toString().padStart(2, "0");
    return `${minutes}:${seconds}`;
  };

  const syncVideoControls = () => {
    if (!galleryVideo) return;
    const isPlaying = !galleryVideo.paused && !galleryVideo.ended;
    gameGalleryStage.classList.toggle("is-video-paused", !isPlaying && !galleryVideo.hidden && Boolean(galleryVideo.currentSrc));
    const playIcon = galleryVideoPlay?.querySelector("[data-video-play-icon]");
    const pauseIcon = galleryVideoPlay?.querySelector("[data-video-pause-icon]");
    if (playIcon) playIcon.hidden = isPlaying;
    if (pauseIcon) pauseIcon.hidden = !isPlaying;
    galleryVideoPlay?.setAttribute("aria-label", isPlaying ? "Duraklat" : "Oynat");
    if (galleryVideoCurrent) galleryVideoCurrent.textContent = formatVideoTime(galleryVideo.currentTime);
    if (galleryVideoDuration) galleryVideoDuration.textContent = formatVideoTime(galleryVideo.duration);
    if (galleryVideoProgress) {
      galleryVideoProgress.value = String(galleryVideo.duration ? Math.round((galleryVideo.currentTime / galleryVideo.duration) * 1000) : 0);
      galleryVideoProgress.style.setProperty("--video-progress", `${galleryVideoProgress.value / 10}%`);
    }
    const isMuted = galleryVideo.muted || galleryVideo.volume === 0;
    galleryVideoMute?.setAttribute("aria-label", isMuted ? "Sesi aç" : "Sesi kapat");
    galleryVideoMute?.querySelector("[data-video-volume-on]")?.toggleAttribute("hidden", isMuted);
    galleryVideoMute?.querySelector("[data-video-volume-off]")?.toggleAttribute("hidden", !isMuted);
    if (galleryVideoVolume) {
      galleryVideoVolume.value = isMuted ? "0" : String(galleryVideo.volume);
      galleryVideoVolume.style.setProperty("--volume-level", `${Number(galleryVideoVolume.value) * 100}%`);
    }
  };

  const showGalleryImage = (index) => {
    if (galleryThumbnails.length < 2) return;
    revealGalleryArrows();

    activeGalleryIndex = (index + galleryThumbnails.length) % galleryThumbnails.length;
    const activeThumbnail = galleryThumbnails[activeGalleryIndex];
    if (activeThumbnail.dataset.galleryType === "video" && galleryVideo) {
      if (galleryImage) galleryImage.hidden = true;
      galleryVideo.hidden = false;
      galleryVideo.src = activeThumbnail.dataset.galleryImage;
      galleryVideo.setAttribute("aria-label", activeThumbnail.dataset.galleryAlt || "Oyun fragmanı");
      if (galleryVideoControls) galleryVideoControls.hidden = false;
      if (galleryVideoOverlayPlay) galleryVideoOverlayPlay.hidden = false;
      if (galleryImageFullscreen) galleryImageFullscreen.hidden = true;
      galleryVideo.load();
      galleryVideo.play().catch(() => {});
    } else if (galleryImage) {
      galleryVideo?.pause();
      window.clearTimeout(galleryVideoControlsHideTimeout);
      gameGalleryStage.classList.remove("is-video-controls-hidden");
      if (galleryVideoControls) galleryVideoControls.hidden = true;
      if (galleryVideoOverlayPlay) galleryVideoOverlayPlay.hidden = true;
      gameGalleryStage.classList.remove("is-video-paused");
      if (galleryVideo) {
        galleryVideo.hidden = true;
        galleryVideo.removeAttribute("src");
        galleryVideo.load();
      }
      galleryImage.hidden = false;
      galleryImage.src = activeThumbnail.dataset.galleryImage;
      galleryImage.alt = activeThumbnail.dataset.galleryAlt || "Oyun görseli";
      if (galleryImageFullscreen) galleryImageFullscreen.hidden = false;
    }

    galleryThumbnails.forEach((thumbnail, thumbnailIndex) => {
      const isActive = thumbnailIndex === activeGalleryIndex;
      thumbnail.classList.toggle("active", isActive);
      thumbnail.setAttribute("aria-pressed", String(isActive));
    });
  };

  galleryThumbnails.forEach((thumbnail, index) => {
    thumbnail.addEventListener("click", () => showGalleryImage(index));
  });
  gameGalleryStage.addEventListener("pointermove", revealGalleryArrows);
  gameGalleryStage.addEventListener("pointerdown", revealGalleryArrows);
  gameGalleryStage.addEventListener("focusin", revealGalleryArrows);
  gameGalleryStage.addEventListener("pointermove", revealGalleryVideoControls);
  gameGalleryStage.addEventListener("pointerdown", revealGalleryVideoControls);
  gameGalleryStage.addEventListener("focusin", revealGalleryVideoControls);
  revealGalleryArrows();
  galleryVideoPlay?.addEventListener("click", () => {
    if (!galleryVideo) return;
    if (galleryVideo.paused) galleryVideo.play().catch(() => {});
    else galleryVideo.pause();
  });
  galleryVideoOverlayPlay?.addEventListener("click", () => {
    galleryVideo?.play().catch(() => {});
  });
  galleryVideo?.addEventListener("play", () => {
    syncVideoControls();
    revealGalleryVideoControls();
  });
  galleryVideo?.addEventListener("pause", () => {
    window.clearTimeout(galleryVideoControlsHideTimeout);
    gameGalleryStage.classList.remove("is-video-controls-hidden");
    syncVideoControls();
  });
  galleryVideo?.addEventListener("ended", () => {
    window.clearTimeout(galleryVideoControlsHideTimeout);
    gameGalleryStage.classList.remove("is-video-controls-hidden");
    syncVideoControls();
  });
  galleryVideo?.addEventListener("timeupdate", syncVideoControls);
  galleryVideo?.addEventListener("loadedmetadata", syncVideoControls);
  galleryVideoProgress?.addEventListener("input", () => {
    if (galleryVideo?.duration) galleryVideo.currentTime = (Number(galleryVideoProgress.value) / 1000) * galleryVideo.duration;
  });
  galleryVideoMute?.addEventListener("click", () => {
    if (!galleryVideo) return;
    if (galleryVideo.muted || galleryVideo.volume === 0) {
      galleryVideo.volume = Math.max(lastVideoVolume, 0.1);
      galleryVideo.muted = false;
    } else {
      lastVideoVolume = galleryVideo.volume;
      galleryVideo.muted = true;
    }
    syncVideoControls();
  });
  galleryVideoVolume?.addEventListener("input", () => {
    if (!galleryVideo) return;
    galleryVideo.volume = Number(galleryVideoVolume.value);
    if (galleryVideo.volume > 0) lastVideoVolume = galleryVideo.volume;
    galleryVideo.muted = galleryVideo.volume === 0;
    syncVideoControls();
  });
  galleryVideoFullscreen?.addEventListener("click", () => {
    if (!galleryVideo) return;
    if (document.fullscreenElement) document.exitFullscreen?.();
    else gameGalleryStage.requestFullscreen?.();
  });
  galleryImageFullscreen?.addEventListener("click", () => {
    if (document.fullscreenElement) document.exitFullscreen?.();
    else gameGalleryStage.requestFullscreen?.();
  });
  gameGalleryStage.addEventListener("click", (event) => {
    if (!galleryVideo || galleryVideo.hidden || event.target.closest("button, input")) return;
    if (galleryVideo.paused) galleryVideo.play().catch(() => {});
    else galleryVideo.pause();
  });
  document.addEventListener("keydown", (event) => {
    if (event.code !== "Space" || !galleryVideo || galleryVideo.hidden || !galleryVideo.currentSrc) return;
    if (event.target.closest("input, textarea, select, button, [contenteditable='true']")) return;
    event.preventDefault();
    if (galleryVideo.paused) galleryVideo.play().catch(() => {});
    else galleryVideo.pause();
  });
  syncVideoControls();
  previousGalleryButton?.addEventListener("click", () => showGalleryImage(activeGalleryIndex - 1));
  nextGalleryButton?.addEventListener("click", () => showGalleryImage(activeGalleryIndex + 1));

  gameGalleryStage.addEventListener("pointerdown", (event) => {
    if (!event.isPrimary || (event.pointerType === "mouse" && event.button !== 0)) return;
    if (event.target.closest("button, video, input")) return;

    galleryPointerStart = { x: event.clientX, y: event.clientY, pointerId: event.pointerId };
    gameGalleryStage.setPointerCapture?.(event.pointerId);
  });

  gameGalleryStage.addEventListener("pointerup", (event) => {
    if (!galleryPointerStart || galleryPointerStart.pointerId !== event.pointerId) return;

    const deltaX = event.clientX - galleryPointerStart.x;
    const deltaY = event.clientY - galleryPointerStart.y;
    galleryPointerStart = null;

    if (Math.abs(deltaX) < 44 || Math.abs(deltaX) < Math.abs(deltaY) * 1.2) return;
    showGalleryImage(activeGalleryIndex + (deltaX < 0 ? 1 : -1));
  });

  gameGalleryStage.addEventListener("pointercancel", () => {
    galleryPointerStart = null;
  });

  gameGalleryStage.addEventListener("dragstart", (event) => event.preventDefault());
  gameGalleryStage.addEventListener("keydown", (event) => {
    revealGalleryArrows();
    if (event.key === "ArrowLeft") {
      event.preventDefault();
      showGalleryImage(activeGalleryIndex - 1);
    } else if (event.key === "ArrowRight") {
      event.preventDefault();
      showGalleryImage(activeGalleryIndex + 1);
    }
  });
}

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

document.querySelectorAll(".catalog-games").forEach((scroller) => {
  if (window.matchMedia("(min-width: 1201px)").matches) return;

  let mouseDown = false;
  let startX = 0;
  let startScrollLeft = 0;
  let didDrag = false;
  let suppressClickUntil = 0;

  const finishDrag = () => {
    if (!mouseDown) return;
    mouseDown = false;
    scroller.classList.remove("is-dragging");

    if (didDrag) {
      suppressClickUntil = Date.now() + 500;
    }
  };

  scroller.addEventListener("mousedown", (event) => {
    if (event.button !== 0) return;

    mouseDown = true;
    startX = event.clientX;
    startScrollLeft = scroller.scrollLeft;
    didDrag = false;
  });

  window.addEventListener("mousemove", (event) => {
    if (!mouseDown) return;

    const distance = event.clientX - startX;
    if (Math.abs(distance) > 5 && !didDrag) {
      didDrag = true;
      scroller.classList.add("is-dragging");
    }
    if (!didDrag) return;

    scroller.scrollLeft = startScrollLeft - distance;
    event.preventDefault();
  }, true);

  window.addEventListener("mouseup", finishDrag, true);
  window.addEventListener("blur", finishDrag);
  scroller.addEventListener("click", (event) => {
    if (Date.now() > suppressClickUntil) return;
    event.preventDefault();
    event.stopPropagation();
    event.stopImmediatePropagation();
    suppressClickUntil = 0;
  }, true);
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
  document.querySelector("#featuredGamesScroller")?.scrollIntoView({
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

document.querySelectorAll("[data-free-games-toggle]").forEach((button) => {
  button.addEventListener("click", () => {
    const expanded = button.getAttribute("aria-expanded") !== "true";
    button.setAttribute("aria-expanded", String(expanded));
    document.querySelectorAll('[data-free-game-card="extra"]').forEach((card) => {
      card.hidden = !expanded;
    });
    button.textContent = expanded ? "Daha Az Göster" : "Daha Fazlası";
  });
});

const updateFreeGameCountdowns = () => {
  document.querySelectorAll("[data-free-game-countdown]").forEach((timer) => {
    const remaining = new Date(timer.dataset.freeGameCountdown).getTime() - Date.now();
    if (!Number.isFinite(remaining) || remaining <= 0) {
      timer.textContent = "Süre doldu";
      const card = timer.closest(".free-game-card") || (timer.dataset.freeGamePosition
        ? document.querySelector(`.free-game-card[data-free-game-position="${timer.dataset.freeGamePosition}"]`)
        : null);
      card?.setAttribute("hidden", "hidden");
      if (!timer.closest(".free-game-card")) timer.hidden = true;
      return;
    }
    const totalSeconds = Math.floor(remaining / 1000);
    const days = Math.floor(totalSeconds / 86400);
    const hours = Math.floor((totalSeconds % 86400) / 3600);
    const minutes = Math.floor((totalSeconds % 3600) / 60);
    const seconds = totalSeconds % 60;
    timer.textContent = `Kalan: ${days ? `${days}g ` : ""}${String(hours).padStart(2, "0")}:${String(minutes).padStart(2, "0")}:${String(seconds).padStart(2, "0")}`;
  });
};
updateFreeGameCountdowns();
if (document.querySelector("[data-free-game-countdown]")) {
  window.setInterval(updateFreeGameCountdowns, 1000);
}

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
  gameId: option.dataset.featuredGameId ? Number(option.dataset.featuredGameId) : null,
  url: option.dataset.featuredUrl || "",
  buttonText: option.dataset.featuredButton || "İncele",
  title: option.dataset.featuredTitle || "",
  description: option.dataset.featuredDescription || "",
  image: option.dataset.featuredImage || "",
  secondaryAction: option.dataset.featuredAction || "None",
  isFree: option.dataset.featuredFree === "true",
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

  const detailsUrl = game.url || (game.gameId ? `/Games/Details/${game.gameId}` : "/");

  if (detailsButton) {
    detailsButton.textContent = game.buttonText;
    detailsButton.href = detailsUrl;
    featuredBanner.dataset.detailsUrl = detailsUrl;
  }

  const wishlistButton = document.querySelector("#bannerWishlistButton");
  const wishlistForm = document.querySelector("#bannerWishlistAction");
  const wishlistContainer = wishlistForm || wishlistButton;
  const enabledBannerActions = new Set(game.secondaryAction.split(",").map((action) => action.trim()));
  const hasWishlistAction = enabledBannerActions.has("Wishlist");
  const hasGiftAction = enabledBannerActions.has("Gift");
  if (wishlistContainer) {
    wishlistContainer.style.display = hasWishlistAction && game.gameId ? "" : "none";
    if (hasWishlistAction && game.gameId && wishlistButton?.tagName === "A") {
      const returnUrl = `${window.location.pathname}${window.location.search}`;
      wishlistButton.href = `/Account/Login?returnUrl=${encodeURIComponent(returnUrl)}`;
    }
  }
  const wishlistGameId = wishlistForm?.querySelector('input[name="gameId"]');
  if (wishlistGameId && game.gameId) wishlistGameId.value = String(game.gameId);
  if (wishlistButton) wishlistButton.setAttribute("aria-label", `İstek listesine ekle: ${game.title}`);
  const giftButton = document.querySelector("#bannerGiftButton");
  if (giftButton) {
    giftButton.style.display = hasGiftAction && game.gameId && !game.isFree ? "" : "none";
    giftButton.href = detailsUrl;
    giftButton.setAttribute("aria-label", `Hediye et: ${game.title}`);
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

if (featuredBanner && detailsButton) {
  featuredBanner.addEventListener("click", function (e) {
    if (e.target.closest("a, button")) return;

    window.location.href = detailsButton.href;
  });
}

