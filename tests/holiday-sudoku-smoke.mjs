import { chromium } from "playwright";

const baseUrl = process.env.WORKSHOP_BASE_URL ?? "http://127.0.0.1:5260";
const root = baseUrl.endsWith("/") ? baseUrl : `${baseUrl}/`;
// The WebAssembly development host does not apply directory-default-file middleware to nested static folders.
// Request the staged index explicitly; GitHub Pages serves this same index at the clean directory URL.
const target = new URL("experiences/observatory/sudoku/index.html", root).toString();
const browser = await chromium.launch({ headless: true });

try {
  const page = await browser.newPage();
  await page.emulateMedia({ reducedMotion: "reduce" });

  const pageErrors = [];
  page.on("pageerror", error => pageErrors.push(error.message));

  const response = await page.goto(target, { waitUntil: "networkidle" });
  if (!response?.ok()) {
    throw new Error(`Holiday Sudoku returned HTTP ${response?.status() ?? "no response"}.`);
  }

  if (await page.title() !== "Christmas Sudoku · Experiences Observatory") {
    throw new Error("The hosted route did not serve the Experiences-owned Holiday Sudoku page.");
  }

  const soldierFieldResponse = await page.request.get(new URL("experiences/soldier-field/index.html", root).toString());
  if (!soldierFieldResponse.ok()) {
    throw new Error("Staging the Observatory removed or broke the existing Soldier Field Experience.");
  }

  const cells = page.locator("#board .cell");
  await cells.first().waitFor();
  if (await cells.count() !== 81) {
    throw new Error(`Expected 81 Sudoku cells, found ${await cells.count()}.`);
  }

  if (await page.locator("#keypad .key").count() !== 9) {
    throw new Error("The nine-symbol keypad did not render.");
  }

  if (await page.locator("#workshop-jazz-hands").count() !== 1) {
    throw new Error("The shared Jazz Hands signature was not stamped into the hosted Experience.");
  }

  const domainLink = page.locator("#webpage-sudoku-domain-lab");
  if (await domainLink.count() !== 1 || await domainLink.getAttribute("href") !== "./domain/") {
    throw new Error("Holiday Sudoku does not link to the C# Domain Lab route.");
  }

  const playerLink = page.locator("#webpage-sudoku-domain-play");
  if (await playerLink.count() !== 1 || await playerLink.getAttribute("href") !== "./play/") {
    throw new Error("Holiday Sudoku does not offer its domain-backed player route.");
  }

  const sourceLink = page.locator("#webpage-experience-source-link");
  if (await sourceLink.count() !== 1 ||
      !/\/tree\/[0-9a-f]{40}\/docs\/site\/sudoku$/.test(await sourceLink.getAttribute("href"))) {
    throw new Error("The hosted Experience does not expose its exact source revision.");
  }
  const returnLink = page.locator("#webpage-return-to-workshop");
  if (await returnLink.count() !== 1 || await returnLink.getAttribute("href") !== "../../../index.html") {
    throw new Error("The hosted Experience does not provide its Workshop return handoff.");
  }

  const holidayOptions = await page.locator("#skin option").evaluateAll(options =>
    options.map(option => option.value));
  if (!holidayOptions.includes("christmas") || !holidayOptions.includes("evergreen")) {
    throw new Error("Seasonal and evergreen skins are not both available.");
  }

  await page.locator("#skin").selectOption("christmas");
  if (!(await page.locator("#skinDescription").innerText()).includes("Christmas")) {
    throw new Error("The selected Christmas skin was not reflected in the active-skin description.");
  }

  const emptyCell = page.locator("#board .cell:not(.given)").first();
  await emptyCell.click();
  await page.locator("#keypad .key").first().click();

  const selectedCell = page.locator("#board .cell.selected");
  const enteredValue = Number(await selectedCell.getAttribute("data-value"));
  if (!(enteredValue >= 1 && enteredValue <= 9)) {
    throw new Error("Selecting a cell and entering a symbol did not update the board.");
  }

  await page.locator("#check").click();
  if (pageErrors.length) {
    throw new Error(`Browser runtime errors: ${pageErrors.join("; ")}`);
  }

  const playerUrl = new URL("experiences/observatory/sudoku/play/", root).toString();
  const playerResponse = await page.goto(playerUrl, { waitUntil: "networkidle" });
  if (!playerResponse?.ok()) {
    throw new Error(`Domain-backed Sudoku player returned HTTP ${playerResponse?.status() ?? "no response"}.`);
  }

  const playerCells = page.locator("#sudoku-player-board .player-cell");
  await playerCells.first().waitFor();
  if (await playerCells.count() !== 81) {
    throw new Error(`Expected 81 domain-backed player cells, found ${await playerCells.count()}.`);
  }
  const playerFilled = async () =>
    Number.parseInt(await page.locator("#sudoku-player-progress").innerText(), 10);
  const initialPlayerFilled = await playerFilled();
  const legalCandidate = page.locator("#sudoku-player-candidates button").first();
  await legalCandidate.waitFor();
  await legalCandidate.click();
  if (await playerFilled() !== initialPlayerFilled + 1) {
    throw new Error("A legal candidate did not update the authoritative C# player board.");
  }
  await page.locator(".player-actions button").filter({ hasText: "Reset puzzle" }).click();
  if (await playerFilled() !== initialPlayerFilled) {
    throw new Error("Reset did not restore the domain-backed player board.");
  }
  await page.locator(".player-actions button").filter({ hasText: "Pencil marks: OFF" }).click();
  await page.locator("#sudoku-player-board .player-cell:not(.given)[data-value='0']").first().click();
  await page.locator(".player-keypad .player-key").first().click();
  if ((await page.locator("#sudoku-player-notes").innerText()).trim() === "No notes") {
    throw new Error("A player pencil mark was not projected from the Experiences domain.");
  }
  await page.locator(".player-actions button").filter({ hasText: "Reset puzzle" }).click();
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
  const baseUrl = new URL(root);
  const basePath = baseUrl.pathname;
  const avatarHref = new URL(await avatar.getAttribute("href"), root);
  if (avatarHref.origin !== baseUrl.origin || avatarHref.pathname !== basePath) {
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
  if (repositoriesUrl.origin !== baseUrl.origin || !repositoriesUrl.pathname.startsWith(basePath)) {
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

  console.log("Holiday Sudoku host smoke passed: static puzzle, C# domain route, one-step deduction history, reset, and source provenance.");
} finally {
  await browser.close();
}
