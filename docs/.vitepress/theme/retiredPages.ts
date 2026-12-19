import { inBrowser, type Router } from "vitepress";

/* Retired addresses and the page that replaced them. The QuestPDF library links them from its README, NuGet page,
   XML docs and Companion messages, and the Companion App from its welcome screen, so they must keep working. A full load of the .html address gets the static forward of the same name in
   docs/public, before any script runs; this covers the rest: the address without .html, links inside the site, and
   Back or Forward to an old history entry. */
const retiredPages: Record<string, string> = {
  "/quick-start": "/getting-started.html",
  "/invoice-tutorial": "/getting-started.html",
  "/companion/usage": "/companion.html",
  "/companion/features": "/companion.html",
  "/companion/download": "/companion.html",
  "/companion/warnings": "/companion.html",
  "/api-reference/height": "/api-reference/width.html#height",
  "/api-reference/shrink": "/api-reference/extend.html#shrink",
  "/api-reference/scale-to-fit": "/api-reference/scale.html#scale-to-fit",
  "/api-reference/prevent-page-break": "/api-reference/keep-together.html",
  "/api-reference/show-entire": "/api-reference/keep-together.html#show-entire",
  "/api-reference/show-once": "/api-reference/show-only-first-occurrence.html",
  "/api-reference/skip-once": "/api-reference/skip-first-occurrence.html",
  "/api-reference/text/style-inheritance": "/api-reference/default-text-style.html"
};

const replacementOf = (href: string) => retiredPages[new URL(href, location.origin).pathname.replace(/\.html$/, "")];

export function redirectRetiredPages(router: Router) {
  if (!inBrowser)
    return;

  const replacement = replacementOf(location.href);

  if (replacement) {
    location.replace(replacement);
    return;
  }

  /* the retired address takes no place in the history: Back goes to the page the link was on */
  router.onBeforePageLoad = async to => {
    const target = replacementOf(to);

    if (!target)
      return;

    await router.go(target, { replace: true });
    return false;
  };
}
