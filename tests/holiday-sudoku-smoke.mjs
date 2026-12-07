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

  if (await page.title() !== "Holiday Sudoku · Experiences Observatory") {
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

  console.log("Holiday Sudoku host smoke passed: route, 81-cell board, seasonal skins, source provenance, and player entry.");
} finally {
  await browser.close();
}
