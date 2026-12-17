import { inBrowser } from "vitepress";

/* A folded local function (../codeFold.ts) opens in place on a click on its "{ … }" pill. */
export function openCodeFolds() {
  if (!inBrowser)
    return;

  window.addEventListener("click", event => {
    const pill = (event.target as Element).closest<HTMLElement>(".vp-doc .code-fold-pill");

    if (!pill)
      return;

    pill.closest("code")?.querySelector(`.code-fold-lines[data-fold="${pill.dataset.fold}"]`)?.removeAttribute("hidden");
    pill.closest(".code-fold-only")?.setAttribute("hidden", "");
  });
}
