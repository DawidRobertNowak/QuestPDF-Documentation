import { inBrowser } from "vitepress";

/* A folded local function (../codeFold.ts) opens in place on a click on its "{ … }" pill. The arrow next to its
   signature opens it too, and closes it again. */
export function toggleCodeFolds() {
  if (!inBrowser)
    return;

  window.addEventListener("click", event => {
    const button = (event.target as Element).closest<HTMLElement>(".vp-doc :is(.code-fold-pill, .code-fold-arrow)");
    const code = button?.closest("code");

    if (!button || !code)
      return;

    const find = (part: string) => code.querySelector<HTMLElement>(`.${part}[data-fold="${button.dataset.fold}"]`)!;
    const body = find("code-fold-lines");
    const arrow = find("code-fold-arrow");
    const open = body.hidden;

    body.hidden = !open;
    find("code-fold-only").hidden = open;
    arrow.setAttribute("aria-expanded", String(open));

    /* the clicked pill is gone now: the keyboard focus goes on to the arrow */
    if (button !== arrow)
      arrow.focus({ preventScroll: true });
  });
}
