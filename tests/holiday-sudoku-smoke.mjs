import { chromium } from "playwright";
import { mkdir } from "node:fs/promises";

const baseUrl = process.env.WORKSHOP_BASE_URL ?? "http://127.0.0.1:5260";
const root = baseUrl.endsWith("/") ? baseUrl : `${baseUrl}/`;
const screenshotDir = process.env.WORKSHOP_SCREENSHOT_DIR ?? "TestResults/Browser";
await mkdir(screenshotDir, { recursive: true });
const browser = await chromium.launch({ headless: true });

try {
  const page = await browser.newPage();
  await page.emulateMedia({ reducedMotion: "reduce" });
  const pageErrors = [];
  const consoleErrors = [];
  page.on("pageerror", error => pageErrors.push(error.message));
  page.on("console", message => { if (message.type() === "error") consoleErrors.push(message.text()); });

  // The Observatory catalogue points to the staged landing page. The actual
  // interactive Sudoku board is the sibling index.html route.
  const landingUrl = new URL("experiences/observatory/sudoku/landing.html", root).toString();
  const landingResponse = await page.goto(landingUrl, { waitUntil: "networkidle" });
  if (!landingResponse?.ok()) {
    throw new Error(`Sudoku landing page returned HTTP ${landingResponse?.status() ?? "no response"}.`);
  }
  if (await page.title() !== "Sudoku · The Singularity Workshop") {
    throw new Error("The Observatory catalogue did not serve the current Experiences-owned Sudoku landing page.");
  }

  const domainLink = page.locator("#webpage-sudoku-domain-lab");
  if (await domainLink.count() !== 1 || await domainLink.getAttribute("href") !== "./domain/") {
    throw new Error("Sudoku landing page does not link to the C# Domain Lab route.");
  }
  const playerLink = page.locator("#webpage-sudoku-domain-play");
  if (await playerLink.count() !== 1 || await playerLink.getAttribute("href") !== "./play/") {
    throw new Error("Sudoku landing page does not offer its domain-backed player route.");
  }
  const sourceLink = page.locator("#webpage-experience-source-link");
  if (await sourceLink.count() !== 1 ||
      !/\/tree\/[0-9a-f]{40}\/docs\/site\/sudoku$/.test(await sourceLink.getAttribute("href"))) {
    throw new Error("The hosted Sudoku landing page does not expose its exact source revision.");
  }
  const returnLink = page.locator("#webpage-return-to-workshop");
  if (await returnLink.count() !== 1 || await returnLink.getAttribute("href") !== "../../../index.html") {
    throw new Error("The hosted Sudoku landing page does not provide its Workshop return handoff.");
  }

  // The former JavaScript board URL is now a no-script handoff to the C# Blazor player.
  const boardUrl = new URL("experiences/observatory/sudoku/index.html", root).toString();
  const boardResponse = await page.request.get(boardUrl);
  const boardHtml = await boardResponse.text();
  if (!boardResponse.ok() || !/<meta[^>]+http-equiv=["']refresh["'][^>]+url=\.\/play\//i.test(boardHtml)) {
    throw new Error("The legacy Sudoku entry did not provide its no-script handoff to the C# player.");
  }
  if (/<script\b/i.test(boardHtml)) {
    throw new Error("The retired static Sudoku entry must not contain browser-side game logic.");
  }

  const playerUrl = new URL("experiences/observatory/sudoku/play/", root).toString();
  const playerResponse = await page.goto(playerUrl, { waitUntil: "networkidle" });
  if (!playerResponse?.ok()) {
    throw new Error(`Domain-backed Sudoku player returned HTTP ${playerResponse?.status() ?? "no response"}.`);
  }

  const playerCells = page.locator("#sudoku-player-board .player-cell");
  try {
    await playerCells.first().waitFor({ state: "visible", timeout: 10000 });
  } catch (error) {
    throw new Error(`Sudoku player did not render its 81-cell board. Body: ${(await page.locator("body").innerText()).slice(0, 1600)}. Browser errors: ${pageErrors.join("; ")}. Console errors: ${consoleErrors.join("; ")}. Original: ${error.message}`);
  }
  if (await playerCells.count() !== 81) {
    throw new Error(`Expected 81 domain-backed player cells, found ${await playerCells.count()}.`);
  }  if (await page.locator("#sudoku-gui-actions #sudoku-load-seed").count() !== 1 ||
      await page.locator("#sudoku-gui-actions #sudoku-new-game").count() !== 1 ||
      await page.locator("#sudoku-gui-pulse-toggle").count() !== 1) {
    throw new Error("The Sudoku action and pulse controls were not manifested from the Workshop GUI semantic tree.");
  }
  const workshopSkin = await page.locator("#sudoku-player-board").evaluate(element => ({
    inlineStyle: element.getAttribute("style") ?? "",
    computedBackground: getComputedStyle(element).backgroundImage
  }));
  if (!workshopSkin.inlineStyle.includes("data:image/svg+xml;base64,") ||
      !workshopSkin.computedBackground.includes("data:image/svg+xml;base64,")) {
    throw new Error("The live Sudoku board is not using the Visualize-authored Workshop skin. " +
      `Inline style: ${workshopSkin.inlineStyle.slice(0, 180)}; computed background: ${workshopSkin.computedBackground.slice(0, 180)}`);
  }

  await page.locator(".player-settings summary").click();
  const themeCategory = page.locator(".player-settings-panel select").nth(0);
  const themeChoice = page.locator(".player-settings-panel select").nth(1);
  await themeCategory.selectOption("number-systems");
  await themeChoice.selectOption("numeric");
  const numericSymbol = await page.locator("#sudoku-player-board .player-cell[data-value='1']").first().innerText();
  if (numericSymbol.trim() !== "1") {
    throw new Error("The C# player did not project standard numeric digits from the canonical Experiences catalogue.");
  }
  await themeChoice.selectOption("roman-numerals");
  const romanSymbol = await page.locator("#sudoku-player-board .player-cell[data-value='1']").first().innerText();
  if (romanSymbol.trim() !== "I") {
    throw new Error("The C# player did not project Roman numerals from the canonical Experiences catalogue.");
  }
  await themeChoice.selectOption("arabic-indic");
  const arabicIndicSymbol = await page.locator("#sudoku-player-board .player-cell[data-value='1']").first().innerText();
  if (arabicIndicSymbol.trim() !== "١") {
    throw new Error("The C# player did not project Arabic-Indic numerals from the canonical Experiences catalogue.");
  }
  const localeChoice = page.locator("#sudoku-gui-locale-select");
  await localeChoice.selectOption("es");
  const localizedLoad = await page.locator("#sudoku-gui-actions #sudoku-load-seed").innerText();
  const localizedPulse = await page.locator("#sudoku-gui-pulse-label").innerText();
  const languageIndependentSymbol = await page.locator("#sudoku-player-board .player-cell[data-value='1']").first().innerText();
  if (localizedLoad.trim() !== "Cargar" || localizedPulse.trim() !== "Pulso del borde del símbolo" || languageIndependentSymbol.trim() !== "١") {
    throw new Error("Spanish localization changed the numeral alphabet or failed to translate GUI-owned controls.");
  }
  await localeChoice.selectOption("en");
  if ((await page.locator("#sudoku-gui-actions #sudoku-load-seed").innerText()).trim() !== "Load") {
    throw new Error("Switching the Sudoku interface language back to English did not restore its labels.");
  }
  await themeCategory.selectOption("rail");
  await themeChoice.selectOption("steam-trains");
  const steamSymbol = await page.locator("#sudoku-player-board .player-cell[data-value='1']").first().innerText();
  if (steamSymbol.trim() !== "🚂") {
    throw new Error("The C# player did not project the canonical steam-train symbol theme.");
  }
  await themeCategory.selectOption("holidays");
  await themeChoice.selectOption("christmas");
  const holidaySymbol = await page.locator("#sudoku-player-board .player-cell[data-value='1']").first().innerText();
  if (holidaySymbol.trim() !== "🍪") {
    throw new Error("The C# player did not project the canonical Christmas symbol theme.");
  }


  const expectFsmApi = process.env.SUDOKU_EXPECT_FSM_API === "true";
  const activeCycleClass = expectFsmApi ? "fsm-symbol-active" : "symbol-cycle";
  const activeCycleCells = page.locator(`#sudoku-player-board .player-cell.${activeCycleClass}`);
  await activeCycleCells.first().waitFor({ state: "visible", timeout: expectFsmApi ? 10000 : 2500 });

  const cyclePreview = page.locator("#sudoku-symbol-cycle-preview");
  await cyclePreview.waitFor({ state: "visible" });
  const cyclePreviewUrl = new URL(await cyclePreview.getAttribute("src"), root);
  const cyclePreviewResponse = await page.request.get(cyclePreviewUrl.toString());
  if (!cyclePreviewResponse.ok() || !(await cyclePreviewResponse.text()).includes("symbol-cycle")) {
    throw new Error("The current nine-symbol SVG preview is missing or stale.");
  }
  const pulseToggle = page.locator(".player-settings-panel input[type='checkbox']").first();
  if (!(await pulseToggle.isChecked())) throw new Error("Symbol border pulse must default to enabled.");
  await pulseToggle.uncheck();
  if (await activeCycleCells.count() !== 0) {
    throw new Error("Turning off symbol border pulse did not hide the active semantic group.");
  }
  await pulseToggle.check();
  await activeCycleCells.first().waitFor({ state: "visible", timeout: expectFsmApi ? 10000 : 2500 });
  await page.locator(".player-settings-panel input[type='range']").evaluate(el => { el.value = "12"; el.dispatchEvent(new Event("change", { bubbles: true })); });
  await page.locator(".player-settings-panel input[type='color']").last().evaluate(el => { el.value = "#ffcf5c"; el.dispatchEvent(new Event("change", { bubbles: true })); });
  await page.locator(".player-settings summary").click();
  if (await activeCycleCells.count() === 0) {
    throw new Error(`The expected ${activeCycleClass} symbol group was not projected into the live board.`);
  }
  // Capture the actual game surface, not the expanded settings popover. A taller
  // desktop viewport keeps the complete board and Workshop keypad in the evidence.
  await page.setViewportSize({ width: 1600, height: 1100 });
  await page.emulateMedia({ reducedMotion: "no-preference" });
  await page.waitForTimeout(250);
  await page.screenshot({ path: `${screenshotDir}/sudoku-player-christmas.png`, fullPage: true });
  await page.emulateMedia({ reducedMotion: "reduce" });

  const playerFilled = async () =>
    Number.parseInt((await page.locator(".player-board-meta span").first().innerText()).split("/")[0], 10);
  await page.locator(".player-settings summary").click();
  const initialPlayerFilled = await playerFilled();
  const legalCandidate = page.locator("#sudoku-player-candidates button:not([disabled])").first();
  await legalCandidate.waitFor();
  await legalCandidate.click();
  if (await playerFilled() !== initialPlayerFilled + 1) {
    throw new Error("A legal candidate did not update the authoritative C# player board.");
  }
  await page.locator(".player-settings summary").click();
  await page.locator(".player-settings-panel button").filter({ hasText: "Reset puzzle" }).click();
  if (await playerFilled() !== initialPlayerFilled) {
    throw new Error("Reset did not restore the domain-backed player board.");
  }
  await page.locator(".player-settings-panel button").filter({ hasText: "Pencil marks: Off" }).click();
  await page.locator("#sudoku-player-board .player-cell:not(.given)[data-value='0']").first().click();
  await page.locator(".player-keypad .player-key").first().click();
  if (await page.locator("#sudoku-player-board .player-pencil-marks").count() === 0) {
    throw new Error("A player pencil mark was not projected from the Experiences domain.");
  }
  await page.locator(".player-settings-panel button").filter({ hasText: "Reset puzzle" }).click();
  if (pageErrors.length) {
    throw new Error(`Browser runtime errors: ${pageErrors.join("; ")}`);
  }

  const domainUrl = new URL("experiences/observatory/sudoku/domain/", root).toString();
  const domainResponse = await page.goto(domainUrl, { waitUntil: "networkidle" });
  if (!domainResponse?.ok()) {
    throw new Error(`Sudoku Domain Lab returned HTTP ${domainResponse?.status() ?? "no response"}.`);
  }

  const domainStyles = await page.request.get(new URL("TheSingularityWorkshop.styles.css", root).toString());
  if (!domainStyles.ok()) {
    throw new Error("The C# Domain Lab host stylesheet was not served.");
  }

  const avatar = page.locator(".workshop-avatar-mark");
  const base = new URL(root);
  const basePath = base.pathname;
  const avatarHref = new URL(await avatar.getAttribute("href"), root);
  if (avatarHref.origin !== base.origin || avatarHref.pathname !== basePath) {
    throw new Error("The shared Workshop avatar link escapes the application base path.");
  }
  const avatarImage = await avatar.locator("img").getAttribute("src");
  const avatarImageUrl = new URL(avatarImage, root);
  if (!avatarImageUrl.pathname.startsWith(basePath)) {
    throw new Error("The shared Workshop avatar image does not respect the application base path.");
  }
  const avatarResponse = await page.request.get(avatarImageUrl.toString());
  if (!avatarResponse.ok()) {
    throw new Error("The shared Workshop avatar asset is not served from the application base path.");
  }
  await page.locator(".workshop-nav-toggle").click();
  const repositoriesLink = page.locator(".workshop-nav-links .nav-link").filter({ hasText: "Repositories" });
  const repositoriesUrl = new URL(await repositoriesLink.getAttribute("href"), root);
  if (repositoriesUrl.origin !== base.origin || !repositoriesUrl.pathname.startsWith(basePath)) {
    throw new Error("The shared Workshop navigation escapes the application base path.");
  }

  await page.locator("#sudoku-domain-board .domain-cell").first().waitFor();
  const domainCells = page.locator("#sudoku-domain-board .domain-cell");
  if (await domainCells.count() !== 81) {
    throw new Error(`Expected 81 C# domain cells, found ${await domainCells.count()}.`);
  }

  const readFilledCount = async () =>
    Number.parseInt(await page.locator("#sudoku-domain-filled-count").innerText(), 10);
  const initialFilled = await readFilledCount();
  const initialValues = await domainCells.evaluateAll(cells => cells.map(cell => cell.dataset.value));
  if (!(await page.locator("#sudoku-domain-explanation").innerText()).trim()) {
    throw new Error("The C# domain did not provide a deduction explanation.");
  }

  await page.locator("#sudoku-domain-find").click();
  const afterFindValues = await domainCells.evaluateAll(cells => cells.map(cell => cell.dataset.value));
  if (initialValues.join(",") !== afterFindValues.join(",")) {
    throw new Error("Finding the next deduction mutated the C# domain board.");
  }

  await page.locator("#sudoku-domain-apply").click();
  if (await page.locator("#sudoku-domain-history li").count() !== 1) {
    throw new Error("Applying one deduction did not record exactly one domain history step.");
  }
  const historyStep = page.locator("#sudoku-domain-history li").first();
  if (await historyStep.getAttribute("data-before-filled") !== String(initialFilled) ||
      await historyStep.getAttribute("data-after-filled") !== String(initialFilled + 1) ||
      !(await historyStep.locator(".domain-history-transition").innerText()).includes("→")) {
    throw new Error("The browser history did not expose its immutable before/after board transition.");
  }
  if (await readFilledCount() !== initialFilled + 1) {
    throw new Error("Applying one deduction did not fill exactly one domain cell.");
  }

  await page.locator("#sudoku-domain-reset").click();
  if (await readFilledCount() !== initialFilled ||
      await page.locator("#sudoku-domain-history li").count() !== 0) {
    throw new Error("Reset did not restore the original domain puzzle and clear its history.");
  }
  if (pageErrors.length) {
    throw new Error(`Browser runtime errors: ${pageErrors.join("; ")}`);
  }

  console.log("Sudoku Observatory smoke passed: current theme catalogue, interactive board, domain-backed player, deduction history, reset, and exact source provenance.");
} finally {
  await browser.close();
}
