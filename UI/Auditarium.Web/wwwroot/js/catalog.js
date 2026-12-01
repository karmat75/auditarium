// SPDX-License-Identifier: MIT
document.addEventListener("DOMContentLoaded", () => {
    const modal = document.querySelector(".aud-catalog-modal[data-open-on-load='true']");
    if (modal) bootstrap.Modal.getOrCreateInstance(modal).show();
});
