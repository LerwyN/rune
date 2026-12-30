"use strict";

const mobileMenuToggle = document.querySelector("#mobileMenuToggle");
const mobileProfileToggle = document.querySelector("#mobileProfileToggle");
const mobileSearchToggle = document.querySelector("#mobileSearchToggle");
const storeSubnav = document.querySelector(".store-subnav");
const storeSubnavToggle = document.querySelector(".store-subnav-toggle");
const storeSubnavDesktopGroups = Array.from(document.querySelectorAll(".store-subnav-group"));
const mobileMenu = document.querySelector("#mobileMenu");
const mobileMenuClose = document.querySelector("#mobileMenuClose");
const mobileMenuBackdrop = document.querySelector("#mobileMenuBackdrop");
const mobileAccountSheet = document.querySelector("#mobileAccountSheet");
const mobileMenuAccountToggle = document.querySelector("#mobileMenuAccountToggle");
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
        // Görselden renk alınamazsa hafif yedek parıltıyı koru.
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
  const galleryVideoWindowed = gameGalleryStage.querySelector("[data-gallery-video-windowed]");
  const galleryImageFullscreen = gameGalleryStage.querySelector("[data-gallery-image-fullscreen]");
  const galleryImageWindowed = gameGalleryStage.querySelector("[data-gallery-image-windowed]");
  const galleryThumbnails = Array.from(document.querySelectorAll("[data-gallery-select]"));
  const galleryLightbox = document.querySelector("[data-gallery-lightbox]");
  const galleryLightboxImage = galleryLightbox?.querySelector("[data-gallery-lightbox-image]");
  const galleryLightboxVideo = galleryLightbox?.querySelector("[data-gallery-lightbox-video]");
  const galleryLightboxThumbnails = galleryLightbox?.querySelector("[data-gallery-lightbox-thumbnails]");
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

  const syncGalleryLightbox = () => {
    if (!galleryLightbox || galleryLightbox.hidden) return;
    const activeThumbnail = galleryThumbnails[activeGalleryIndex];
    if (!activeThumbnail) return;
    const isVideo = activeThumbnail.dataset.galleryType === "video";
    if (galleryLightboxImage) {
      galleryLightboxImage.hidden = isVideo;
      if (!isVideo) {
        galleryLightboxImage.src = activeThumbnail.dataset.galleryImage;
        galleryLightboxImage.alt = activeThumbnail.dataset.galleryAlt || "Oyun görseli";
      }
    }
    if (galleryLightboxVideo) {
      galleryLightboxVideo.hidden = !isVideo;
      if (isVideo && galleryLightboxVideo.src !== new URL(activeThumbnail.dataset.galleryImage, location.href).href) {
        galleryLightboxVideo.src = activeThumbnail.dataset.galleryImage;
        galleryLightboxVideo.setAttribute("aria-label", activeThumbnail.dataset.galleryAlt || "Oyun fragmanı");
        galleryLightboxVideo.load();
      } else if (!isVideo) {
        galleryLightboxVideo.pause();
        galleryLightboxVideo.removeAttribute("src");
        galleryLightboxVideo.load();
      }
    }
    galleryLightboxThumbnails?.querySelectorAll("[data-lightbox-index]").forEach((thumbnail) => {
      const isActive = Number(thumbnail.dataset.lightboxIndex) === activeGalleryIndex;
      thumbnail.classList.toggle("active", isActive);
      thumbnail.setAttribute("aria-pressed", String(isActive));
    });
  };

  const openGalleryLightbox = () => {
    if (!galleryLightbox) return;
    galleryLightbox.hidden = false;
    document.body.classList.add("has-gallery-lightbox");
    syncGalleryLightbox();
    galleryLightbox.querySelector("[data-gallery-lightbox-close]")?.focus({ preventScroll: true });
  };

  const closeGalleryLightbox = () => {
    if (!galleryLightbox || galleryLightbox.hidden) return;
    galleryLightbox.hidden = true;
    document.body.classList.remove("has-gallery-lightbox");
    galleryLightboxVideo?.pause();
    galleryLightboxVideo?.removeAttribute("src");
    galleryLightboxVideo?.load();
    galleryImageWindowed?.focus({ preventScroll: true });
  };

  if (galleryLightboxThumbnails) {
    galleryThumbnails.forEach((thumbnail, index) => {
      const button = document.createElement("button");
      button.className = "game-gallery-lightbox-thumbnail";
      button.type = "button";
      button.dataset.lightboxIndex = String(index);
      button.setAttribute("aria-label", thumbnail.dataset.galleryAlt || thumbnail.getAttribute("aria-label") || `Görsel ${index + 1}`);
      button.setAttribute("aria-pressed", String(index === activeGalleryIndex));
      if (thumbnail.dataset.galleryType === "video") {
        button.classList.add("is-video");
        button.innerHTML = '<span aria-hidden="true">▶</span>';
      } else {
        const image = document.createElement("img");
        image.src = thumbnail.dataset.galleryImage;
        image.alt = "";
        button.append(image);
      }
      button.addEventListener("click", () => showGalleryImage(index));
      galleryLightboxThumbnails.append(button);
    });
  }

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
      if (galleryImageWindowed) galleryImageWindowed.hidden = true;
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
      if (galleryImageWindowed) galleryImageWindowed.hidden = false;
    }

    galleryThumbnails.forEach((thumbnail, thumbnailIndex) => {
      const isActive = thumbnailIndex === activeGalleryIndex;
      thumbnail.classList.toggle("active", isActive);
      thumbnail.setAttribute("aria-pressed", String(isActive));
    });
    syncGalleryLightbox();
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
    if (!document.fullscreenElement) gameGalleryStage.requestFullscreen?.();
  });
  galleryImageFullscreen?.addEventListener("click", () => {
    if (!document.fullscreenElement) gameGalleryStage.requestFullscreen?.();
  });
  galleryVideoWindowed?.addEventListener("click", () => {
    if (document.fullscreenElement) document.exitFullscreen?.();
    openGalleryLightbox();
  });
  galleryImageWindowed?.addEventListener("click", () => {
    if (document.fullscreenElement) document.exitFullscreen?.();
    openGalleryLightbox();
  });
  galleryLightbox?.querySelectorAll("[data-gallery-lightbox-close]").forEach((button) => {
    button.addEventListener("click", closeGalleryLightbox);
  });
  galleryLightbox?.querySelector("[data-gallery-lightbox-prev]")?.addEventListener("click", () => showGalleryImage(activeGalleryIndex - 1));
  galleryLightbox?.querySelector("[data-gallery-lightbox-next]")?.addEventListener("click", () => showGalleryImage(activeGalleryIndex + 1));
  galleryImage?.addEventListener("click", openGalleryLightbox);
  galleryVideo?.addEventListener("dblclick", openGalleryLightbox);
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
  document.addEventListener("keydown", (event) => {
    if (!galleryLightbox || galleryLightbox.hidden) return;
    if (event.key === "Escape") {
      event.preventDefault();
      closeGalleryLightbox();
    } else if (event.key === "ArrowLeft") {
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
  const carouselWrap = scroller.closest(".catalog-games-wrap");
  let scrollActivityTimeout = null;

  const updateScrollButtons = () => {
    const maxScrollLeft = Math.max(0, scroller.scrollWidth - scroller.clientWidth);
    const isAtStart = scroller.scrollLeft <= 1;
    const isAtEnd = scroller.scrollLeft >= maxScrollLeft - 1;

    buttons.forEach((button) => {
      const direction = Number(button.dataset.catalogScroll);
      button.disabled = direction < 0 ? isAtStart : isAtEnd;
    });
  };

  const revealButtonsWhileScrolling = () => {
    if (!carouselWrap || !window.matchMedia("(max-width: 767.98px)").matches) return;
    carouselWrap.classList.add("is-scrolling");
    window.clearTimeout(scrollActivityTimeout);
    scrollActivityTimeout = window.setTimeout(() => {
      carouselWrap.classList.remove("is-scrolling");
    }, 650);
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

  scroller.addEventListener("scroll", () => {
    updateScrollButtons();
    revealButtonsWhileScrolling();
  }, { passive: true });
  window.addEventListener("resize", updateScrollButtons, { passive: true });
  updateScrollButtons();
});

document.querySelectorAll(".catalog-games").forEach((scroller) => {
  let activePointerId = null;
  let startX = 0;
  let startY = 0;
  let startScrollLeft = 0;
  let didDrag = false;
  let suppressClickUntil = 0;

  const finishDrag = (event) => {
    if (activePointerId === null || (event && event.pointerId !== activePointerId)) return;
    activePointerId = null;
    scroller.classList.remove("is-dragging");

    if (didDrag) {
      suppressClickUntil = Date.now() + 500;
    }
    didDrag = false;
  };

  scroller.addEventListener("pointerdown", (event) => {
    if (event.pointerType === "touch" && window.matchMedia("(max-width: 700px)").matches) return;
    if ((event.pointerType === "mouse" && event.button !== 0)
      || event.target.closest("button, input, select, textarea, .catalog-game-wishlist-button")) return;

    activePointerId = event.pointerId;
    startX = event.clientX;
    startY = event.clientY;
    startScrollLeft = scroller.scrollLeft;
    didDrag = false;
  });

  scroller.addEventListener("pointermove", (event) => {
    if (event.pointerId !== activePointerId) return;

    const distanceX = event.clientX - startX;
    const distanceY = event.clientY - startY;
    if (Math.abs(distanceX) > 10 && Math.abs(distanceX) > Math.abs(distanceY) * 1.1 && !didDrag) {
      didDrag = true;
      scroller.classList.add("is-dragging");
      scroller.setPointerCapture?.(event.pointerId);
    }
    if (!didDrag) return;

    scroller.scrollLeft = startScrollLeft - distanceX;
    event.preventDefault();
  });

  scroller.addEventListener("pointerup", finishDrag);
  scroller.addEventListener("pointercancel", finishDrag);
  document.addEventListener("pointerup", finishDrag);
  document.addEventListener("pointercancel", finishDrag);
  window.addEventListener("blur", () => finishDrag());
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
const storeSearchClear = document.querySelector("#storeSearchClear");
const catalogCards = Array.from(document.querySelectorAll(".catalog-game-card"));
const storeSearchSuggestions = document.querySelector("#storeSearchSuggestions");
const storeSearchSuggestionList = document.querySelector("#storeSearchSuggestionList");
const storeSearchNoResults = document.querySelector("#storeSearchNoResults");
const storeSearchCatalog = Array.from(
  document.querySelectorAll("#storeSearchCatalogSource [data-search-title]"),
);

function normalizeStoreSearch(value) {
  return value
    .toLocaleLowerCase("tr-TR")
    .replaceAll("ı", "i")
    .normalize("NFD")
    .replace(/[\u0300-\u036f]/g, "")
    .trim();
}

function storeSearchEditDistance(left, right) {
  const row = Array.from({ length: right.length + 1 }, (_, index) => index);
  for (let leftIndex = 1; leftIndex <= left.length; leftIndex += 1) {
    let previous = row[0];
    row[0] = leftIndex;
    for (let rightIndex = 1; rightIndex <= right.length; rightIndex += 1) {
      const above = row[rightIndex];
      const replacementCost = left[leftIndex - 1] === right[rightIndex - 1] ? 0 : 1;
      row[rightIndex] = Math.min(
        row[rightIndex] + 1,
        row[rightIndex - 1] + 1,
        previous + replacementCost,
      );
      previous = above;
    }
  }
  return row[right.length];
}

function storeSearchTokenScore(query, token) {
  if (!query || !token) return 0;
  if (token === query) return 1;
  if (token.startsWith(query)) return 0.98;
  if (token.includes(query)) return 0.92;

  let best = 0;
  const minimumLength = Math.max(1, query.length - 1);
  const maximumLength = Math.min(token.length, query.length + 1);
  for (let length = minimumLength; length <= maximumLength; length += 1) {
    for (let start = 0; start <= token.length - length; start += 1) {
      const part = token.slice(start, start + length);
      const distance = storeSearchEditDistance(query, part);
      best = Math.max(best, 1 - distance / Math.max(query.length, part.length));
    }
  }
  return best;
}

function storeSearchScore(title, query) {
  if (title === query) return 2;
  if (title.startsWith(query)) return 1.8;
  if (title.includes(query)) return 1.6;

  const queryWords = query.split(/\s+/).filter(Boolean);
  const titleWords = title.split(/[^a-z0-9]+/).filter(Boolean);
  if (!queryWords.length || !titleWords.length) return 0;

  const wordScores = queryWords.map((queryWord) =>
    Math.max(...titleWords.map((titleWord) => storeSearchTokenScore(queryWord, titleWord))),
  );
  return wordScores.reduce((sum, score) => sum + score, 0) / wordScores.length;
}

function formatStoreSearchPrice(value) {
  const price = Number(value);
  return new Intl.NumberFormat("tr-TR", {
    style: "currency",
    currency: "TRY",
    minimumFractionDigits: 2,
    maximumFractionDigits: 2,
  }).format(Number.isFinite(price) ? price : 0);
}

function createStoreSearchSuggestion(game) {
  const link = document.createElement("a");
  link.className = "store-search-suggestion";
  link.href = game.href;
  link.setAttribute("role", "option");
  link.setAttribute("aria-label", game.title);

  if (game.cover) {
    const image = document.createElement("img");
    image.className = "store-search-suggestion-cover";
    image.src = game.cover;
    image.alt = "";
    image.loading = "eager";
    image.decoding = "async";
    link.appendChild(image);
  }

  const details = document.createElement("span");
  details.className = "store-search-suggestion-details";
  const title = document.createElement("strong");
  title.className = "store-search-suggestion-title";
  title.textContent = game.title;
  details.appendChild(title);

  const priceRow = document.createElement("span");
  priceRow.className = "store-search-suggestion-price";
  if (game.free) {
    const freeLabel = document.createElement("strong");
    freeLabel.textContent = "Ücretsiz";
    priceRow.appendChild(freeLabel);
  } else {
    if (game.discount > 0 && game.originalPrice > game.price) {
      const discount = document.createElement("span");
      discount.className = "store-search-suggestion-discount";
      discount.textContent = `-${game.discount}%`;
      const original = document.createElement("del");
      original.textContent = formatStoreSearchPrice(game.originalPrice);
      priceRow.append(discount, original);
    }
    const current = document.createElement("strong");
    current.textContent = game.price > 0 ? formatStoreSearchPrice(game.price) : "Fiyat yakında";
    priceRow.appendChild(current);
  }
  details.appendChild(priceRow);
  link.appendChild(details);
  return link;
}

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

let storeSearchCloseTimer = 0;

function openStoreSearchSuggestions() {
  if (!storeSearchSuggestions || !storeSearch) return;
  window.clearTimeout(storeSearchCloseTimer);
  const wasHidden = storeSearchSuggestions.hidden;
  storeSearchSuggestions.hidden = false;
  storeSearchSuggestions.classList.remove("is-closing");
  if (wasHidden) {
    storeSearchSuggestions.classList.remove("is-open");
    requestAnimationFrame(() => storeSearchSuggestions.classList.add("is-open"));
  } else {
    storeSearchSuggestions.classList.add("is-open");
  }
  document.body.classList.add("store-search-open");
  storeSearch.setAttribute("aria-expanded", "true");
}

function closeStoreSearchSuggestions() {
  if (!storeSearchSuggestions || storeSearchSuggestions.hidden) return;
  window.clearTimeout(storeSearchCloseTimer);
  storeSearchSuggestions.classList.remove("is-open");
  storeSearchSuggestions.classList.add("is-closing");
  document.body.classList.remove("store-search-open");
  storeSearch?.setAttribute("aria-expanded", "false");
  storeSearchCloseTimer = window.setTimeout(() => {
    if (!storeSearchSuggestions.classList.contains("is-open")) {
      storeSearchSuggestions.hidden = true;
      storeSearchSuggestions.classList.remove("is-closing");
    }
  }, 300);
}


storeSubnavToggle?.addEventListener("click", () => {
  const isOpen = storeSubnavToggle.getAttribute("aria-expanded") !== "true";
  storeSubnavToggle.setAttribute("aria-expanded", String(isOpen));
  storeSubnav?.classList.toggle("is-open", isOpen);
});

storeSubnavDesktopGroups.forEach((group) => {
  const toggle = group.querySelector(".store-subnav-group-toggle");
  const menu = group.querySelector(".store-subnav-dropdown");
  if (!toggle || !menu) return;

  toggle.addEventListener("click", () => {
    const isOpen = toggle.getAttribute("aria-expanded") !== "true";
    storeSubnavDesktopGroups.forEach((otherGroup) => {
      const otherToggle = otherGroup.querySelector(".store-subnav-group-toggle");
      const otherMenu = otherGroup.querySelector(".store-subnav-dropdown");
      const keepOpen = otherGroup === group && isOpen;
      otherToggle?.setAttribute("aria-expanded", String(keepOpen));
      if (otherMenu) otherMenu.hidden = !keepOpen;
    });
  });

  menu.querySelectorAll("a").forEach((link) => {
    link.addEventListener("click", () => {
      menu.hidden = true;
      toggle.setAttribute("aria-expanded", "false");
    });
  });
});

document.addEventListener("pointerdown", (event) => {
  if (!storeSubnav?.contains(event.target)) {
    storeSubnav?.classList.remove("is-open");
    storeSubnavToggle?.setAttribute("aria-expanded", "false");
  }
  storeSubnavDesktopGroups.forEach((group) => {
    if (group.contains(event.target)) return;
    group.querySelector(".store-subnav-dropdown")?.setAttribute("hidden", "");
    group.querySelector(".store-subnav-group-toggle")?.setAttribute("aria-expanded", "false");
  });
});
document.addEventListener("keydown", (event) => {
  if (event.key !== "Escape") return;
  if (storeSubnav?.classList.contains("is-open")) {
    storeSubnav.classList.remove("is-open");
    storeSubnavToggle?.setAttribute("aria-expanded", "false");
    storeSubnavToggle?.focus();
  }
  storeSubnavDesktopGroups.forEach((group) => {
    group.querySelector(".store-subnav-dropdown")?.setAttribute("hidden", "");
    group.querySelector(".store-subnav-group-toggle")?.setAttribute("aria-expanded", "false");
  });
});
mobileSearchToggle?.addEventListener("click", () => {
  const isOpen = !document.body.classList.contains("mobile-search-open");
  document.body.classList.toggle("mobile-search-open", isOpen);
  mobileSearchToggle.setAttribute("aria-expanded", String(isOpen));
  if (isOpen) {
    requestAnimationFrame(() => storeSearch?.focus());
  } else {
    closeStoreSearchSuggestions();
  }
});

document.addEventListener("pointerdown", (event) => {
  if (!document.body.classList.contains("mobile-search-open")) return;
  if (event.target.closest("#mobileSearchToggle, .search-container")) return;
  document.body.classList.remove("mobile-search-open");
  mobileSearchToggle?.setAttribute("aria-expanded", "false");
  closeStoreSearchSuggestions();
});

document.addEventListener("keydown", (event) => {
  if (event.key !== "Escape" || !document.body.classList.contains("mobile-search-open")) return;
  document.body.classList.remove("mobile-search-open");
  mobileSearchToggle?.setAttribute("aria-expanded", "false");
  closeStoreSearchSuggestions();
  mobileSearchToggle?.focus();
});
function filterStoreGames() {
  if (!storeSearch || !storeSearchSuggestions || !storeSearchSuggestionList) return;

  const query = normalizeStoreSearch(storeSearch.value);
  if (storeSearchClear) storeSearchClear.hidden = query.length === 0;
  storeSearchSuggestionList.replaceChildren();
  const shouldShowSuggestions = query.length > 0;
  if (storeSearchNoResults) storeSearchNoResults.hidden = true;
  if (!shouldShowSuggestions || storeSearchCatalog.length === 0) {
    closeStoreSearchSuggestions();
    return;
  }
  openStoreSearchSuggestions();

  const rankedGames = storeSearchCatalog
    .map((source) => {
      const title = source.dataset.searchTitle || "";
      return {
        title,
        normalizedTitle: normalizeStoreSearch(title),
        href: source.href,
        cover: source.dataset.searchImage || "",
        price: Number(source.dataset.searchPrice),
        originalPrice: Number(source.dataset.searchOriginalPrice),
        discount: Number(source.dataset.searchDiscount) || 0,
        free: source.dataset.searchFree === "True" || source.dataset.searchFree === "true",
      };
    })
    .map((game) => ({ ...game, score: storeSearchScore(game.normalizedTitle, query) }))
    .sort((left, right) => right.score - left.score || left.title.localeCompare(right.title, "tr-TR"))
    .filter((game) => game.score >= 0.76)
    .slice(0, 4);

  rankedGames.forEach((game) => {
    storeSearchSuggestionList.appendChild(createStoreSearchSuggestion(game));
  });
  if (storeSearchNoResults) storeSearchNoResults.hidden = rankedGames.length > 0;
}

storeSearch?.addEventListener("input", filterStoreGames);
storeSearchClear?.addEventListener("click", () => {
  if (!storeSearch) return;
  storeSearch.value = "";
  storeSearch.focus();
  filterStoreGames();
});
storeSearchButton?.addEventListener("click", () => {
  storeSearch?.focus();
  filterStoreGames();
});
storeSearch?.addEventListener("keydown", (event) => {
  if (event.key === "Escape") {
    closeStoreSearchSuggestions();
    return;
  }
  if (event.key === "ArrowDown" && storeSearchSuggestionList?.firstElementChild) {
    event.preventDefault();
    storeSearchSuggestionList.firstElementChild.focus();
    return;
  }
  if (event.key === "Enter" && storeSearchSuggestionList?.firstElementChild) {
    event.preventDefault();
    window.location.assign(storeSearchSuggestionList.firstElementChild.href);
  }
});

storeSearchSuggestionList?.addEventListener("keydown", (event) => {
  const suggestions = Array.from(storeSearchSuggestionList.querySelectorAll(".store-search-suggestion"));
  const currentIndex = suggestions.indexOf(document.activeElement);
  if (event.key === "Escape") {
    event.preventDefault();
    storeSearch?.focus();
    closeStoreSearchSuggestions();
    return;
  }
  if (event.key !== "ArrowDown" && event.key !== "ArrowUp") return;
  event.preventDefault();
  const nextIndex = event.key === "ArrowDown"
    ? Math.min(suggestions.length - 1, currentIndex + 1)
    : Math.max(0, currentIndex - 1);
  suggestions[nextIndex]?.focus();
});

storeSearch?.addEventListener("focus", filterStoreGames);
document.addEventListener("pointerdown", (event) => {
  if (!(event.target instanceof Element) || event.target.closest(".search-container")) return;
  closeStoreSearchSuggestions();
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

const notificationsToggles = document.querySelectorAll("#navbarNotifications");
const notificationsPanel = document.querySelector("#runeNotificationsPanel");
if (notificationsToggles.length && notificationsPanel) {
  const setNotificationsOpen = (isOpen) => {
    notificationsPanel.hidden = !isOpen;
    notificationsToggles.forEach((toggle) => toggle.setAttribute("aria-expanded", String(isOpen)));
  };

  notificationsToggles.forEach((toggle) => {
    toggle.addEventListener("click", () => setNotificationsOpen(notificationsPanel.hidden));
  });
  document.addEventListener("pointerdown", (event) => {
    if (!(event.target instanceof Element)) return;
    if (event.target.closest("#navbarNotifications, #runeNotificationsPanel")) return;
    setNotificationsOpen(false);
  });
  document.addEventListener("keydown", (event) => {
    if (event.key !== "Escape" || notificationsPanel.hidden) return;
    setNotificationsOpen(false);
    document.querySelector("#navbarNotifications")?.focus({ preventScroll: true });
  });
}

document.querySelectorAll("[data-notification-age]").forEach((element) => {
  const createdAt = Number(element.dataset.notificationAge) * 1000;
  if (!Number.isFinite(createdAt)) return;
  const updateAge = () => {
    const minutes = Math.max(1, Math.floor((Date.now() - createdAt) / 60000));
    element.textContent = minutes < 60 ? `${minutes} dk` : `${Math.floor(minutes / 60)} sa`;
  };
  updateAge();
  window.setInterval(updateAge, 60000);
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
    siteHeader.style.setProperty("--navbar-background-alpha", "1");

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

document.querySelectorAll(".profile-dropdown-language, .mobile-sheet-language, .footer-language-picker").forEach((picker) => {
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
      otherTrigger.closest(".profile-dropdown-language, .mobile-sheet-language, .footer-language-picker")?.classList.remove("is-open");
    });
    trigger.setAttribute("aria-expanded", String(shouldOpen));
    options.hidden = !shouldOpen;
    picker.classList.toggle("is-open", shouldOpen);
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
  document.querySelectorAll(".profile-dropdown-language, .mobile-sheet-language, .footer-language-picker").forEach((picker) => {
    if (picker.contains(event.target)) return;
    picker.querySelector(".language-picker-options")?.setAttribute("hidden", "");
    picker.querySelector(".language-picker-trigger")?.setAttribute("aria-expanded", "false");
    picker.classList.remove("is-open");
  });
});

document.addEventListener("keydown", (event) => {
  if (event.key !== "Escape") return;
  document.querySelectorAll(".profile-dropdown-language, .mobile-sheet-language, .footer-language-picker").forEach((picker) => {
    picker.querySelector(".language-picker-options")?.setAttribute("hidden", "");
    picker.querySelector(".language-picker-trigger")?.setAttribute("aria-expanded", "false");
    picker.classList.remove("is-open");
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

if (mobileAccountSheet) {
  setMobileAccountOpen = (isOpen) => {
    mobileAccountSheet.classList.toggle("show", isOpen);
    mobileAccountScrim?.classList.toggle("show", isOpen);
    mobileAccountSheet.setAttribute("aria-hidden", String(!isOpen));
    mobileProfileToggle?.setAttribute("aria-expanded", String(isOpen));
    mobileMenuAccountToggle?.setAttribute("aria-expanded", String(isOpen));
    mobileProfileToggle?.setAttribute(
      "aria-label",
      isOpen ? "Hesap menüsünü kapat" : "Hesap menüsünü aç",
    );
    document.body.classList.toggle("mobile-account-open", isOpen);
  };

  mobileProfileToggle?.addEventListener("click", () => {
    if (mobileMenu?.classList.contains("show")) setMobileMenuOpen(false);
    setMobileAccountOpen(!mobileAccountSheet.classList.contains("show"));
  });
  mobileMenuAccountToggle?.addEventListener("click", () => {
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
  price: option.dataset.featuredPrice === "" ? null : Number(option.dataset.featuredPrice),
  originalPrice: Number(option.dataset.featuredOriginalPrice || 0),
  discount: Number(option.dataset.featuredDiscount || 0),
}));

const featuredBanner = document.querySelector("#featuredBanner");
const bannerSlides = featuredGames;
const featuredShowcase = featuredBanner?.closest(".featured-showcase");
const featuredDots = Array.from(document.querySelectorAll(".featured-mobile-pagination-dot"));
const featuredImagePromises = new Map();
let currentFeaturedBannerLayer = null;

function setFeaturedBannerImage(source, direction = 1) {
  if (!featuredBanner || !source) return;

  if (window.matchMedia("(max-width: 700px)").matches) {
    featuredBanner.querySelectorAll(".banner-image-layer").forEach((layer) => layer.remove());
    currentFeaturedBannerLayer = null;
    featuredBanner.style.backgroundImage = `linear-gradient(to right, rgba(0, 0, 0, 0.75) 0%, rgba(0, 0, 0, 0.35) 50%, rgba(0, 0, 0, 0) 100%), url("${source}")`;
    return;
  }

  const nextLayer = document.createElement("div");
  nextLayer.className = "banner-image-layer";
  nextLayer.style.backgroundImage = `linear-gradient(to right, rgba(0, 0, 0, 0.75) 0%, rgba(0, 0, 0, 0.35) 50%, rgba(0, 0, 0, 0) 100%), url("${source}")`;

  const previousLayer = currentFeaturedBannerLayer;
  if (previousLayer) {
    nextLayer.classList.add(direction >= 0 ? "is-entering" : "is-entering-from-left");
  }
  const bannerContent = featuredBanner.querySelector(".banner-content");
  featuredBanner.insertBefore(nextLayer, bannerContent || null);
  currentFeaturedBannerLayer = nextLayer;

  if (!previousLayer) return;

  // İki katman hareket etmeden önce gelen fotoğrafın sağ kenarda görünmesini sağla.
  void nextLayer.offsetWidth;
  requestAnimationFrame(() => {
    nextLayer.classList.remove("is-entering", "is-entering-from-left");
    previousLayer.classList.add(direction >= 0 ? "is-leaving" : "is-leaving-to-right");
  });
  window.setTimeout(() => previousLayer.remove(), 900);
}

function preloadFeaturedImage(source) {
  if (!source) return Promise.resolve();
  if (featuredImagePromises.has(source)) return featuredImagePromises.get(source);

  const image = new Image();
  image.decoding = "async";
  const loaded = new Promise((resolve) => {
    let finished = false;
    const finish = () => {
      if (finished) return;
      finished = true;
      if (typeof image.decode === "function") {
        image.decode().catch(() => {}).finally(resolve);
      } else {
        resolve();
      }
    };

    image.onload = finish;
    image.onerror = resolve;
    image.src = source;
    if (image.complete && image.naturalWidth > 0) finish();
  });

  featuredImagePromises.set(source, loaded);
  return loaded;
}

bannerSlides.forEach((game) => preloadFeaturedImage(game.image));

let currentGameIndex = 0;
let suppressBannerClickUntil = 0;
let suppressFeaturedOptionClickUntil = 0;
const bannerTitle = document.querySelector("#bannerTitle");
const bannerDescription = document.querySelector("#bannerDescription");
const bannerPrice = document.querySelector("#bannerPrice");
const detailsButton = document.querySelector("#detailsButton");
let bannerInterval;
let featuredRenderId = 0;
let bannerTransitionTimeout;

function syncMobileFeaturedCarousel() {
  if (!featuredShowcase || bannerSlides.length < 2) return;

  const previousIndex = (currentGameIndex - 1 + bannerSlides.length) % bannerSlides.length;
  const nextIndex = (currentGameIndex + 1) % bannerSlides.length;
  const isMobile = window.matchMedia("(max-width: 700px)").matches;

  featuredOptions.forEach((option, index) => {
    const isNeighbor = index === previousIndex || index === nextIndex;
    option.classList.toggle("mobile-hidden", !isNeighbor);
    option.classList.toggle("mobile-previous", isMobile && index === previousIndex);
    option.classList.toggle("mobile-next", isMobile && index === nextIndex);
  });

  featuredDots.forEach((dot, index) => {
    const isActive = index === currentGameIndex;
    dot.classList.toggle("active", isActive);
    dot.setAttribute("aria-pressed", String(isActive));
  });

}

function startFeaturedCardProgress() {
  const progressFills = document.querySelectorAll(".featured-game-option-progress-fill");
  progressFills.forEach((fill) => {
    fill.style.transition = "none";
    fill.style.width = "0%";
  });

  if (bannerSlides.length < 2) return;

  const activeFill = featuredOptions[currentGameIndex]?.querySelector(
    ".featured-game-option-progress-fill",
  );
  if (!activeFill) return;

  requestAnimationFrame(() => {
    requestAnimationFrame(() => {
      activeFill.style.transition = "width 5s linear";
      activeFill.style.width = "100%";
    });
  });
}

function showFeaturedGame(direction = 1) {
  if (!featuredBanner || !bannerTitle || !bannerDescription) {
    return;
  }

  const game = bannerSlides[currentGameIndex];

  if (!game) return;

  if (bannerPrice) {
    const discountElement = bannerPrice.querySelector("#bannerPriceDiscount");
    const originalPriceElement = bannerPrice.querySelector("#bannerPriceOriginal");
    const currentPriceElement = bannerPrice.querySelector("#bannerPriceCurrent");
    const hasPrice = game.gameId && game.price !== null && Number.isFinite(game.price);
    bannerPrice.style.display = hasPrice ? "flex" : "none";

    if (hasPrice && currentPriceElement) {
      const hasDiscount = game.discount > 0 && game.originalPrice > game.price;
      const formatPrice = (price) => new Intl.NumberFormat("tr-TR", {
        style: "currency",
        currency: "TRY",
        minimumFractionDigits: 2,
        maximumFractionDigits: 2,
      }).format(price);

      if (discountElement) {
        discountElement.textContent = hasDiscount ? `-${game.discount}%` : "";
        discountElement.style.display = hasDiscount ? "inline-flex" : "none";
      }
      if (originalPriceElement) {
        originalPriceElement.textContent = hasDiscount ? formatPrice(game.originalPrice) : "";
        originalPriceElement.style.display = hasDiscount ? "inline" : "none";
      }
      currentPriceElement.textContent = game.isFree ? "Ücretsiz" : formatPrice(game.price);
    }
  }

  featuredOptions.forEach((option, index) => {
    const isActive = index === currentGameIndex;
    option.classList.toggle("active", isActive);
    option.setAttribute("aria-pressed", String(isActive));
  });
  syncMobileFeaturedCarousel();
  startFeaturedCardProgress();

  const detailsUrl = game.url || (game.gameId ? `/Games/Details/${game.gameId}` : "/");
  featuredBanner.setAttribute("aria-label", `${game.title} oyun detaylarını aç`);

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
  if (window.matchMedia("(max-width: 700px)").matches) {
    bannerTitle.textContent = game.title;
    bannerDescription.textContent = game.description;
    setFeaturedBannerImage(game.image, direction);
    featuredBanner.classList.remove("banner-entering");
    return;
  }

  const renderId = ++featuredRenderId;
  clearTimeout(bannerTransitionTimeout);
  preloadFeaturedImage(game.image).then(() => {
    if (renderId !== featuredRenderId) return;

    featuredBanner.classList.add("banner-entering");
    bannerTransitionTimeout = setTimeout(() => {
      if (renderId !== featuredRenderId) return;

      bannerTitle.textContent = game.title;
      bannerDescription.textContent = game.description;

      setFeaturedBannerImage(game.image, direction);

      requestAnimationFrame(() => {
        if (renderId === featuredRenderId) {
          featuredBanner.classList.remove("banner-entering");
        }
      });
    }, 220);
  });
}

function advanceFeaturedGame() {
  if (bannerSlides.length < 2) return;

  currentGameIndex = (currentGameIndex + 1) % bannerSlides.length;
  showFeaturedGame(1);
}

function previousFeaturedGame() {
  if (bannerSlides.length < 2) return;

  currentGameIndex = (currentGameIndex - 1 + bannerSlides.length) % bannerSlides.length;
  showFeaturedGame(-1);
}

function animateMobileFeaturedSwipe(direction) {
  if (!featuredShowcase || !window.matchMedia("(max-width: 700px)").matches) return;

  const card = featuredShowcase.querySelector(".featured-game");
  if (!card) return;

  card.classList.remove("mobile-swipe-next", "mobile-swipe-previous");
  void card.offsetWidth;
  card.classList.add(direction >= 0 ? "mobile-swipe-next" : "mobile-swipe-previous");
  window.setTimeout(() => card.classList.remove("mobile-swipe-next", "mobile-swipe-previous"), 300);
}

function restartBannerInterval() {
  clearInterval(bannerInterval);

  if (bannerSlides.length > 1 && featuredBanner) {
    bannerInterval = setInterval(advanceFeaturedGame, 5000);
  }
}

// Banner otomatik geçişi
if (bannerSlides.length > 0 && featuredBanner) {
  showFeaturedGame();
  restartBannerInterval();

  featuredOptions.forEach((option, index) => {
    option.addEventListener("click", () => {
      if (performance.now() < suppressFeaturedOptionClickUntil) return;
      const direction = index >= currentGameIndex ? 1 : -1;
      currentGameIndex = index;
      showFeaturedGame(direction);
      restartBannerInterval();
    });
  });

  featuredDots.forEach((dot, index) => {
    dot.addEventListener("click", () => {
      if (index === currentGameIndex) return;
      const direction = index > currentGameIndex ? 1 : -1;
      currentGameIndex = index;
      showFeaturedGame(direction);
      restartBannerInterval();
    });
  });

  let featuredPointerStart = null;
  let featuredPointerMoved = false;
  const featuredSwipeSettleDuration = 420;
  const settleFeaturedSwipe = () => {
    if (!featuredShowcase) return;
    featuredShowcase.classList.remove("is-manually-swiping");
    featuredShowcase.classList.add("is-settling");
    featuredShowcase.style.setProperty("--featured-swipe-offset", "0px");
    window.setTimeout(() => featuredShowcase.classList.remove("is-settling"), featuredSwipeSettleDuration);
  };
  const commitMobileFeaturedSwipe = (direction) => {
    if (!featuredShowcase) return;
    const card = featuredShowcase.querySelector(".featured-game");
    const cardWidth = card?.getBoundingClientRect().width || 270;
    const exitOffset = direction > 0 ? -(cardWidth + 16) : cardWidth + 16;
    featuredShowcase.classList.remove("is-manually-swiping");
    featuredShowcase.classList.add("is-settling");
    featuredShowcase.style.setProperty("--featured-swipe-offset", `${exitOffset}px`);

    window.setTimeout(() => {
      currentGameIndex = (currentGameIndex + direction + bannerSlides.length) % bannerSlides.length;
      showFeaturedGame(direction);
      featuredShowcase.classList.remove("is-settling");
      featuredShowcase.classList.add("is-manually-swiping");
      featuredShowcase.style.setProperty("--featured-swipe-offset", `${-exitOffset}px`);
      requestAnimationFrame(() => requestAnimationFrame(() => {
        featuredShowcase.classList.remove("is-manually-swiping");
        featuredShowcase.classList.add("is-settling");
        featuredShowcase.style.setProperty("--featured-swipe-offset", "0px");
        window.setTimeout(() => featuredShowcase.classList.remove("is-settling"), featuredSwipeSettleDuration);
      }));
      restartBannerInterval();
    }, featuredSwipeSettleDuration);
  };
  featuredShowcase?.addEventListener("pointerdown", (event) => {
    if (!window.matchMedia("(max-width: 700px)").matches || event.button !== 0 || featuredShowcase.classList.contains("is-settling")) return;
    const interactiveTarget = event.target.closest("a, button, input, select, textarea");
    if (interactiveTarget && interactiveTarget !== featuredBanner) return;
    featuredPointerStart = { x: event.clientX, y: event.clientY, pointerId: event.pointerId };
    featuredPointerMoved = false;
    featuredShowcase.style.setProperty("--featured-swipe-offset", "0px");
    featuredShowcase.setPointerCapture?.(event.pointerId);
  });
  featuredShowcase?.addEventListener("pointermove", (event) => {
    if (!featuredPointerStart || event.pointerId !== featuredPointerStart.pointerId) return;
    const deltaX = event.clientX - featuredPointerStart.x;
    const deltaY = event.clientY - featuredPointerStart.y;
    if (Math.abs(deltaX) > 12 && Math.abs(deltaX) > Math.abs(deltaY)) {
      featuredPointerMoved = true;
      featuredShowcase.classList.add("is-manually-swiping");
      featuredShowcase.style.setProperty("--featured-swipe-offset", `${Math.max(-220, Math.min(220, deltaX))}px`);
      suppressBannerClickUntil = performance.now() + 700;
      suppressFeaturedOptionClickUntil = performance.now() + 700;
    }
  });
  featuredShowcase?.addEventListener("pointerup", (event) => {
    if (!featuredPointerStart || event.pointerId !== featuredPointerStart.pointerId) return;
    const deltaX = event.clientX - featuredPointerStart.x;
    const deltaY = event.clientY - featuredPointerStart.y;
    const didMove = featuredPointerMoved;
    featuredPointerStart = null;
    featuredPointerMoved = false;
    const swipeThreshold = Math.max(42, Math.min(84, featuredShowcase.clientWidth * 0.18));
    if (Math.abs(deltaX) < swipeThreshold || Math.abs(deltaX) <= Math.abs(deltaY) * 1.2) {
      if (didMove) {
        suppressBannerClickUntil = performance.now() + 700;
        suppressFeaturedOptionClickUntil = performance.now() + 700;
      }
      settleFeaturedSwipe();
      return;
    }

    suppressBannerClickUntil = performance.now() + 900;
    suppressFeaturedOptionClickUntil = performance.now() + 900;
    const direction = deltaX < 0 ? 1 : -1;
    commitMobileFeaturedSwipe(direction);
  });
  featuredShowcase?.addEventListener("pointercancel", () => {
    featuredPointerStart = null;
    featuredPointerMoved = false;
    settleFeaturedSwipe();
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
    if (window.matchMedia("(max-width: 680px)").matches) {
      const historyToggle = document.querySelector("#whatsNewHistoryToggle");
      const historyList = document.querySelector("#whatsNewHistoryList");
      historyToggle?.setAttribute("aria-expanded", "false");
      if (historyList) historyList.hidden = true;
    }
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
  const openFeaturedGame = (event) => {
    if (performance.now() < suppressBannerClickUntil) return;
    if (event.target.closest("a, button, input, select, textarea")) return;
    const target = featuredBanner.dataset.detailsUrl || detailsButton.href;
    if (target) window.location.assign(target);
  };

  featuredBanner.addEventListener("click", openFeaturedGame);
  featuredBanner.addEventListener("keydown", (event) => {
    if (event.key !== "Enter" && event.key !== " ") return;
    event.preventDefault();
    openFeaturedGame(event);
  });
}

const runeTooltip = document.createElement("div");
runeTooltip.className = "rune-hover-tooltip";
runeTooltip.id = "runeHoverTooltip";
runeTooltip.setAttribute("role", "tooltip");
document.body.appendChild(runeTooltip);

let runeTooltipTarget = null;

function positionRuneTooltip() {
  if (!runeTooltipTarget) return;

  const rect = runeTooltipTarget.getBoundingClientRect();
  const tooltipWidth = runeTooltip.offsetWidth;
  const tooltipHeight = runeTooltip.offsetHeight;
  const centerX = rect.left + rect.width / 2;
  const left = Math.min(window.innerWidth - tooltipWidth / 2 - 8, Math.max(tooltipWidth / 2 + 8, centerX));
  const top = rect.bottom + tooltipHeight + 9 <= window.innerHeight
    ? rect.bottom + 9
    : Math.max(8, rect.top - tooltipHeight - 9);

  runeTooltip.style.left = `${left}px`;
  runeTooltip.style.top = `${top}px`;
}

function showRuneTooltip(target) {
  runeTooltipTarget?.removeAttribute("aria-describedby");
  runeTooltipTarget = target;
  runeTooltip.textContent = target.dataset.tooltip || "";
  target.setAttribute("aria-describedby", runeTooltip.id);
  runeTooltip.classList.add("is-visible");
  positionRuneTooltip();
}

function hideRuneTooltip(target) {
  if (runeTooltipTarget !== target) return;
  target.removeAttribute("aria-describedby");
  runeTooltipTarget = null;
  runeTooltip.classList.remove("is-visible");
}

function getRuneTooltipTarget(event) {
  const target = event.target.closest?.([
    "[data-tooltip]",
    ".catalog-game-wishlist-button",
    ".store-banner-action",
    ".navbar-notifications",
    ".game-gallery-image-expand",
    ".game-gallery-windowed",
    ".game-gallery-video-icon-button",
    ".game-gallery-lightbox-close",
    ".game-gallery-lightbox-arrow",
  ].join(", "));
  if (!target) return null;
  if (!target.dataset.tooltip) {
    const label = target.getAttribute("aria-label") || "";
    if (/istek list/i.test(label)) target.dataset.tooltip = "İstek Listesi";
    else if (/sepete ekle|sepet/i.test(label)) target.dataset.tooltip = "Sepete Ekle";
    else if (/hediye/i.test(label)) target.dataset.tooltip = "Hediye Et";
    else target.dataset.tooltip = label;
  }
  return target;
}

document.addEventListener("pointerover", (event) => {
  const target = getRuneTooltipTarget(event);
  if (target && target !== runeTooltipTarget) showRuneTooltip(target);
});

document.addEventListener("pointerout", (event) => {
  const target = getRuneTooltipTarget(event);
  if (target && !target.contains(event.relatedTarget)) hideRuneTooltip(target);
});

document.addEventListener("focusin", (event) => {
  const target = getRuneTooltipTarget(event);
  if (target) showRuneTooltip(target);
});

document.addEventListener("focusout", (event) => {
  const target = getRuneTooltipTarget(event);
  if (target && !target.contains(event.relatedTarget)) hideRuneTooltip(target);
});

function syncGalleryFullscreenTooltip() {
  const isFullscreen = Boolean(document.fullscreenElement);
  document.querySelectorAll("[data-gallery-image-fullscreen], [data-gallery-video-fullscreen], [data-gallery-image-windowed], [data-gallery-video-windowed]").forEach((button) => {
    const isWindowedButton = button.matches("[data-gallery-image-windowed], [data-gallery-video-windowed]");
    const label = isWindowedButton ? "Pencereli Mod" : "Tam Ekran";
    button.dataset.tooltip = label;
    button.setAttribute("aria-label", label);
    button.setAttribute("aria-pressed", String(isWindowedButton ? !isFullscreen : isFullscreen));
    if (runeTooltipTarget === button) showRuneTooltip(button);
  });
}

document.addEventListener("fullscreenchange", syncGalleryFullscreenTooltip);
syncGalleryFullscreenTooltip();

window.addEventListener("resize", positionRuneTooltip);
window.addEventListener("scroll", positionRuneTooltip, true);

