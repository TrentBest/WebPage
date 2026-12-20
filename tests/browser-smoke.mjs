import { chromium } from "playwright";

const baseUrl = process.env.WORKSHOP_BASE_URL ?? "http://127.0.0.1:5260";
const outputDir = process.env.WORKSHOP_SCREENSHOT_DIR ?? "TestResults/Browser";
const browserErrors = [];
const browserConsoleErrors = [];

const browser = await chromium.launch({ headless: true });
try {
  const page = await browser.newPage({ viewport: { width: 1440, height: 900 }, deviceScaleFactor: 1 });
  await page.emulateMedia({ reducedMotion: "reduce" });
  const assertWorkshopAvatar = async (targetPage, routeLabel) => {
    const avatar = targetPage.locator("a.workshop-avatar-mark");
    await avatar.waitFor({ state: "visible", timeout: 10_000 });
    const evidence = await avatar.evaluate(el => {
      const rect = el.getBoundingClientRect();
      const image = el.querySelector("img");
      const style = getComputedStyle(el);
      return {
        width: rect.width, height: rect.height,
        left: rect.left, top: rect.top, right: rect.right, bottom: rect.bottom,
        viewportWidth: window.innerWidth, viewportHeight: window.innerHeight,
        display: style.display, visibility: style.visibility, opacity: Number(style.opacity),
        imageLoaded: !!image && image.complete && image.naturalWidth > 0
      };
    });
    if (evidence.width < 32 || evidence.height < 32 || evidence.left < 0 || evidence.top < 0 ||
        evidence.right > evidence.viewportWidth || evidence.bottom > evidence.viewportHeight ||
        evidence.display === "none" || evidence.visibility !== "visible" || evidence.opacity <= 0 || !evidence.imageLoaded) {
      throw new Error(routeLabel + " must visibly render the Workshop avatar within the viewport: " + JSON.stringify(evidence) + ".");
    }
  };
  page.on("pageerror", error => browserErrors.push(error.message));
  page.on("console", message => {
    if (message.type() === "error") browserConsoleErrors.push(message.text());
  });
  const failedRequests = [];
  page.on("requestfailed", request => failedRequests.push({
    url: request.url(),
    error: request.failure()?.errorText ?? "unknown request failure"
  }));

  await page.goto(baseUrl, { waitUntil: "domcontentloaded", timeout: 30_000 });
  // Preserve the founder-established entry beat before the existing first-contact
  // labels and gateway. The entry click is not itself the PageFSM entry signal.
  await page.locator(".entry-monolith-btn").waitFor({ state: "visible", timeout: 30_000 });
  await page.screenshot({ path: `${outputDir}/00-entry.png`, fullPage: true });
  await page.getByRole("button", { name: /enter the singularity workshop/i }).click();

  // Exercise the visitor's Skip/Replay contract through the actual browser UI.
  // The test runs with reduced motion enabled, then checks keyboard focus and mobile fit.
  await page.getByText("IF AN IMAGE IS WORTH A THOUSAND WORDS...", { exact: true }).waitFor({ state: "visible", timeout: 30_000 });
  const skipButton = page.getByRole("button", { name: /skip the opening statements and continue to the workshop gateway/i });
  await skipButton.waitFor({ state: "visible", timeout: 10_000 });
  const reducedMotionActive = await page.evaluate(() => window.matchMedia("(prefers-reduced-motion: reduce)").matches);
  if (!reducedMotionActive) {
    throw new Error("The browser must actually emulate prefers-reduced-motion: reduce for this acceptance check.");
  }
  const reducedMotionTransition = await page.locator(".contact-label").first().evaluate(el => getComputedStyle(el).transitionDuration);
  if (reducedMotionTransition !== "0s") {
    throw new Error(`First-contact text must not transition when reduced motion is requested; got ${reducedMotionTransition}.`);
  }
  await page.setViewportSize({ width: 390, height: 844 });
  const skipBounds = await skipButton.evaluate(el => {
    const rect = el.getBoundingClientRect();
    return { left: rect.left, right: rect.right, top: rect.top, bottom: rect.bottom, width: rect.width, height: rect.height };
  });
  if (skipBounds.left < 0 || skipBounds.right > 390 || skipBounds.bottom > 844 || skipBounds.width < 44 || skipBounds.height < 44) {
    throw new Error("Skip must remain a visible 44px-or-larger target on a narrow viewport: " + JSON.stringify(skipBounds));
  }
  await page.keyboard.press("Tab");
  if (!(await skipButton.evaluate(el => el === document.activeElement))) {
    throw new Error("Skip must be reachable through keyboard tab navigation.");
  }
  const focusStyle = await skipButton.evaluate(el => ({
    outlineStyle: getComputedStyle(el).outlineStyle,
    outlineWidth: getComputedStyle(el).outlineWidth
  }));
  if (focusStyle.outlineStyle === "none" || focusStyle.outlineWidth === "0px") {
    throw new Error("Skip must expose a visible keyboard focus indicator.");
  }
  await page.keyboard.press("Enter");
  await page.locator(".enter-workshop").waitFor({ state: "visible", timeout: 15_000 });
  if (await page.locator(".workshop-running-hub").count() !== 0) {
    throw new Error("Skip must stop at the gateway without starting the Living GUI.");
  }
  await page.screenshot({ path: `${outputDir}/01-gateway-after-skip.png`, fullPage: true });

  const replayButton = page.getByRole("button", { name: /replay the workshop opening statements/i });
  await replayButton.waitFor({ state: "visible", timeout: 10_000 });
  await replayButton.focus();
  await page.keyboard.press("Space");
  await page.getByText("IF AN IMAGE IS WORTH A THOUSAND WORDS...", { exact: true }).waitFor({ state: "visible", timeout: 10_000 });
  if (await page.locator(".workshop-running-hub").count() !== 0) {
    throw new Error("Replay must return to first contact without starting the Living GUI.");
  }
  await page.getByText("HOW MANY WORDS IS A LIVING IMAGE WORTH?", { exact: true }).waitFor({ state: "visible", timeout: 30_000 });
  await page.locator(".enter-workshop").waitFor({ state: "visible", timeout: 45_000 });
  await page.screenshot({ path: `${outputDir}/01-gateway-after-replay.png`, fullPage: true });
  await page.setViewportSize({ width: 1440, height: 900 });

  await page.getByRole("button", { name: /enter the singularity workshop/i }).click();
  const moniker = page.locator(".workshop-running-hub .living-experience-panel .hello-moniker");
  await moniker.waitFor({ state: "visible", timeout: 180_000 });
  const monikerNode = await moniker.elementHandle();
  if (!monikerNode) {
    throw new Error("The landing moniker must exist before hub arrival.");
  }
  await page.screenshot({ path: `${outputDir}/02-moniker.png`, fullPage: true });

  const hub = page.locator(".manifest-hub");
  await hub.waitFor({ state: "visible", timeout: 240_000 });
  await assertWorkshopAvatar(page, "Workshop hub");
  // Exercise the opt-in runtime observation surface against the running Blazor host.
  // This proves the real UI exposes the snapshot fields and refreshes on demand without
  // subscribing the whole page to every 33 ms heartbeat.
  const observationToggle = page.getByRole("button", { name: "RUNTIME OBSERVATION", exact: true });
  await observationToggle.waitFor({ state: "visible" });
  await observationToggle.click();
  await page.getByRole("button", { name: "CLOSE RUNTIME OBSERVATION", exact: true }).waitFor({ state: "visible" });
  const observationPanel = page.getByRole("complementary", { name: "Live runtime observation snapshot" });
  await observationPanel.getByText("Page state", { exact: true }).waitFor({ state: "visible" });
  await observationPanel.getByText("Host manifest", { exact: true }).waitFor({ state: "visible" });
  await observationPanel.getByText("Selected primary Experience", { exact: true }).waitFor({ state: "visible" });
  await observationPanel.getByText("Resolved Experience contract", { exact: true }).waitFor({ state: "visible" });
  await observationPanel.getByText("LIVING GUI · 3002", { exact: true }).waitFor({ state: "visible" });
  await observationPanel.getByText("Composition", { exact: true }).waitFor({ state: "visible" });
  await observationPanel.getByText(/ASSEMBLED · runtime \d+ · \d+ bundles/).waitFor({ state: "visible" });
  await observationPanel.getByText("Execution owner", { exact: true }).waitFor({ state: "visible" });
  await observationPanel.getByText("Manifest-bound host adapter: LIVING GUI → preserved PageFSM", { exact: true }).waitFor({ state: "visible" });
  await observationPanel.getByText("Manifest lifecycle binding", { exact: true }).waitFor({ state: "visible" });
  await observationPanel.getByText("BOUND TO HOST ADAPTER", { exact: true }).waitFor({ state: "visible" });
  await observationPanel.getByRole("link", { name: "PageFSM source", exact: true }).waitFor({ state: "visible" });
  await observationPanel.getByRole("link", { name: "Browser journey test", exact: true }).waitFor({ state: "visible" });
  await observationPanel.getByText("Living GUI state", { exact: true }).waitFor({ state: "visible" });
  await observationPanel.getByText("Population", { exact: true }).waitFor({ state: "visible" });
  await observationPanel.getByText("Observation only — composition is not execution. The manifest-selected RuntimeAssembly is assembled, while the bound host adapter currently delegates lifecycle ticks to the preserved PageFSM implementation.", { exact: true }).waitFor({ state: "visible" });
  await observationPanel.getByText("Sample 0", { exact: true }).waitFor({ state: "visible" });
  const totalTicksRow = observationPanel.locator(".runtime-observation-row")
    .filter({ hasText: "Total ticks" });
  const ticksBeforeRefresh = Number(await totalTicksRow.locator(".runtime-observation-value").innerText());
  await page.waitForTimeout(120);
  await observationPanel.getByRole("button", { name: "REFRESH SNAPSHOT", exact: true }).click();
  await observationPanel.getByText("Sample 1", { exact: true }).waitFor({ state: "visible" });
  const ticksAfterRefresh = Number(await totalTicksRow.locator(".runtime-observation-value").innerText());
  if (!Number.isFinite(ticksBeforeRefresh) || !Number.isFinite(ticksAfterRefresh) || ticksAfterRefresh <= ticksBeforeRefresh) {
    throw new Error(`Refreshing runtime observation must sample a newer heartbeat tick (before=${ticksBeforeRefresh}, after=${ticksAfterRefresh}).`);
  }
  const observationPanelWidth = await observationPanel.evaluate(el => el.getBoundingClientRect().width);
  if (observationPanelWidth > 450) {
    throw new Error(`Runtime observation panel should remain compact; width was ${observationPanelWidth}px.`);
  }
  await page.screenshot({ path: `${outputDir}/03-runtime-observation.png`, fullPage: true });
  await page.setViewportSize({ width: 390, height: 844 });
  const mobilePanelBounds = await observationPanel.evaluate(el => {
    const rect = el.getBoundingClientRect();
    return { x: rect.x, right: rect.right, width: rect.width, viewportWidth: window.innerWidth };
  });
  if (mobilePanelBounds.x < 0 || mobilePanelBounds.right > mobilePanelBounds.viewportWidth || mobilePanelBounds.width > mobilePanelBounds.viewportWidth - 24) {
    throw new Error("Runtime observation panel must fit a 390px mobile viewport: " + JSON.stringify(mobilePanelBounds));
  }
  await page.screenshot({ path: `${outputDir}/03-runtime-observation-mobile.png`, fullPage: true });
  await page.setViewportSize({ width: 1440, height: 900 });
  await page.getByRole("button", { name: "CLOSE RUNTIME OBSERVATION", exact: true }).click();
  await observationPanel.waitFor({ state: "hidden" });
  if (await page.locator(".manifest-hub-tabs").count() !== 0) {
    throw new Error("The primary canvas must not add a second tab strip; navigation belongs to the left rail.");
  }
  if (!(await monikerNode.evaluate(el => el.isConnected))) {
    throw new Error("Hub arrival must not unmount or replace the living moniker.");
  }
  await moniker.waitFor({ state: "visible", timeout: 10_000 });
  const hubHeight = await hub.evaluate(el => el.scrollHeight);
  const hubVisibleHeight = await hub.evaluate(el => el.clientHeight);
  if (hubHeight > hubVisibleHeight + 2) {
    throw new Error(`The manifested hub must fit its viewport without scrolling (scrollHeight=${hubHeight}, clientHeight=${hubVisibleHeight}).`);
  }
  await page.screenshot({ path: `${outputDir}/03-hub-moniker.png`, fullPage: true });

  const initialLinks = (await page.locator(".workshop-nav-links a").allTextContents()).map(label => label.trim());
  const expectedInitialLinks = ["Welcome", "Repositories", "NuGet Packages", "Pages Launch Control ↗", "Ecosystem Atlas", "StoryBuilder Archive ↗", "About Us"];
  if (initialLinks.length !== expectedInitialLinks.length ||
      expectedInitialLinks.some((label, i) => initialLinks[i] !== label)) {
    throw new Error(
      `Navigation stage zero should expose Welcome and the repository/package/publication/ecosystem/About utilities, not later Experience destinations; found: ${initialLinks.join(", ")}.`);
  }
  const ecosystemLink = page.getByRole("link", { name: "Ecosystem Atlas", exact: true });
  const expectedEcosystemHref = new URL("ecosystem", baseUrl.endsWith("/") ? baseUrl : baseUrl + "/").toString();
  if (await ecosystemLink.getAttribute("href") !== expectedEcosystemHref) {
    throw new Error("The Ecosystem Atlas must be directly discoverable from the initial Workshop navigation.");
  }
  const storyArchiveLink = page.getByRole("link", { name: "StoryBuilder Archive ↗", exact: true });
  if (await storyArchiveLink.getAttribute("href") !== "https://trentbest.github.io/StoryBuilder/" ||
      await storyArchiveLink.getAttribute("target") !== "_blank") {
    throw new Error("The initial Workshop navigation must expose the live StoryBuilder Archive as a separate narrative destination.");
  }
  // The Archive is the narrative context layer, not a runtime dependency or domain authority.
  const archivePage = await browser.newPage({ viewport: { width: 1280, height: 800 } });
  const archiveResponse = await archivePage.goto("https://trentbest.github.io/StoryBuilder/", { waitUntil: "domcontentloaded", timeout: 30_000 });
  if (!archiveResponse || !archiveResponse.ok()) {
    throw new Error(`The StoryBuilder Archive should load successfully; received HTTP ${archiveResponse?.status() ?? "no response"}.`);
  }
  await archivePage.locator("body").waitFor({ state: "visible", timeout: 10_000 });
  await archivePage.close();

  // Verify the public atlas is a working destination without disturbing the live FSM journey.
  const atlasPage = await browser.newPage({ viewport: { width: 1280, height: 800 } });
  await atlasPage.goto(`${baseUrl}/ecosystem`, { waitUntil: "domcontentloaded", timeout: 30_000 });
  await atlasPage.getByRole("heading", { name: /Explore the living stack/i }).waitFor({ state: "visible", timeout: 15_000 });
  await assertWorkshopAvatar(atlasPage, "Ecosystem Atlas");
  await atlasPage.getByRole("link", { name: /RETURN TO HUB/i }).waitFor({ state: "visible", timeout: 10_000 });
  await atlasPage.getByRole("heading", { name: /First, understand the world\./i }).waitFor({ state: "visible", timeout: 10_000 });
  const atlasArchiveLink = atlasPage.getByRole("link", { name: /ENTER THE STORYBUILDER ARCHIVE/i });
  await atlasArchiveLink.waitFor({ state: "visible", timeout: 10_000 });
  if (await atlasArchiveLink.getAttribute("href") !== "https://trentbest.github.io/StoryBuilder/") {
    throw new Error("The Ecosystem Atlas must link directly to the StoryBuilder Archive Pages destination.");
  }
  await atlasPage.getByText(/A narrative link is navigation, not a runtime dependency/i).waitFor({ state: "visible", timeout: 10_000 });
  const warehouseCard = atlasPage.locator(".application-grid article").filter({ has: atlasPage.getByRole("heading", { name: "Warehouse Studio", exact: true }) });
  await warehouseCard.getByText("LOGISTICS EXPERIENCE / PLANNED", { exact: true }).waitFor({ state: "visible", timeout: 10_000 });
  await warehouseCard.getByText(/The owner brief marks the Experience planned/i).waitFor({ state: "visible", timeout: 10_000 });
  await warehouseCard.getByText(/From one dock to a network of worlds/i).waitFor({ state: "visible", timeout: 10_000 });
  await warehouseCard.getByText(/constrained 3×3 facility/i).waitFor({ state: "visible", timeout: 10_000 });
  await warehouseCard.getByRole("link", { name: /Track Experience contract and fixture/i }).waitFor({ state: "visible", timeout: 10_000 });

  if (await warehouseCard.getByRole("link", { name: /Read the Experience brief/i }).getAttribute("href") !== "https://github.com/TrentBest/TheSingularityWorkshop.DataWarehouse/blob/development/docs/Experience/Warehouse-Studio-Interactive-Operations-Experience.md") {
    throw new Error("Warehouse Studio must link to its owner-side planned Experience brief.");
  }

  await atlasPage.getByRole("heading", { name: /Choose where to take the question\./i }).waitFor({ state: "visible", timeout: 10_000 });
  const institutionCards = atlasPage.locator(".institution-grid article");
  if (await institutionCards.count() !== 13) {
    throw new Error(`The Ecosystem Atlas should expose eight specialist institution/proving-ground destinations; found ${await institutionCards.count()}.`);
  }
  const galleryCard = institutionCards.filter({ has: atlasPage.getByRole("heading", { name: "Demonstration Gallery", exact: true }) });
  await galleryCard.getByRole("link", { name: /Explore the guided gallery/i }).waitFor({ state: "visible" });
  const gauntletCard = institutionCards.filter({ has: atlasPage.getByRole("heading", { name: "Gauntlet", exact: true }) });
  await gauntletCard.getByText("ADVERSARIAL PROVING GROUND / DEPLOYMENT GATED", { exact: true }).waitFor({ state: "visible" });
  if (await gauntletCard.getByRole("link", { name: /Pages artifact build evidence/i }).getAttribute("href") !== "https://github.com/TrentBest/TheSingularityWorkshop.Gauntlet/actions/runs/46827754141") {
    throw new Error("Gauntlet must link to the exact Pages artifact build evidence without claiming public deployment.");
  }
  const ontologyCard = institutionCards.filter({ has: atlasPage.getByRole("heading", { name: "Ontology Archive", exact: true }) });
  await ontologyCard.getByText("SEMANTIC ARCHIVE / IN DEVELOPMENT", { exact: true }).waitFor({ state: "visible" });
  const restCard = institutionCards.filter({ has: atlasPage.getByRole("heading", { name: "FSM_REST Exchange", exact: true }) });
  if (await restCard.getByRole("link", { name: /Open the live FSM_REST portal/i }).getAttribute("href") !== "https://trentbest.github.io/TheSingularityWorkshop.FSM_REST/") {
    throw new Error("FSM_REST must link to its verified live Pages destination.");
  }
  const soundCard = institutionCards.filter({ has: atlasPage.getByRole("heading", { name: "Sound Studio & Performance Hall", exact: true }) });
  await soundCard.getByRole("link", { name: /Future ensemble and conducting Experience/i }).waitFor({ state: "visible" });
  const universityCard = institutionCards.filter({ has: atlasPage.getByRole("heading", { name: "Singularity University", exact: true }) });
  await universityCard.getByText("LEARNING CAMPUS / PROTOTYPE", { exact: true }).waitFor({ state: "visible" });
  await universityCard.getByRole("link", { name: /Enter the University campus/i }).waitFor({ state: "visible" });
  const assemblyHallCard = institutionCards.filter({ has: atlasPage.getByRole("heading", { name: "Assembly Hall", exact: true }) });
  await assemblyHallCard.getByRole("link", { name: /Enter the composition portal/i }).waitFor({ state: "visible" });
  const motionStudioCard = institutionCards.filter({ has: atlasPage.getByRole("heading", { name: "Motion Studio", exact: true }) });
  await motionStudioCard.getByText("MOVEMENT / CPU REFERENCE / EARLY ALPHA", { exact: true }).waitFor({ state: "visible" });
  const marketHallCard = institutionCards.filter({ has: atlasPage.getByRole("heading", { name: "Market Hall", exact: true }) });
  await marketHallCard.getByRole("link", { name: /Pages build and deployment evidence/i }).waitFor({ state: "visible" });
  const creatorCard = institutionCards.filter({ has: atlasPage.getByRole("heading", { name: "CreatorNetwork", exact: true }) });
  await creatorCard.getByRole("link", { name: /Open the CreatorNetwork showcase/i }).waitFor({ state: "visible" });
  const ciAiCard = institutionCards.filter({ has: atlasPage.getByRole("heading", { name: "CiAi Evidence Observatory", exact: true }) });
  await ciAiCard.getByText("CI EVIDENCE / READ-ONLY PREVIEW", { exact: true }).waitFor({ state: "visible" });
  await ciAiCard.getByRole("link", { name: /Open the synthetic-data preview/i }).waitFor({ state: "visible" });
  await atlasPage.close();

  const repositoriesPage = await browser.newPage({ viewport: { width: 1280, height: 800 } });
  await repositoriesPage.goto(`${baseUrl}/repositories`, { waitUntil: "domcontentloaded", timeout: 30_000 });
  await assertWorkshopAvatar(repositoriesPage, "Repository directory");
  const storyBuilderRepository = repositoriesPage.locator(".catalog__card").filter({ has: repositoriesPage.getByRole("heading", { name: "StoryBuilder", exact: true }) });
  await storyBuilderRepository.getByRole("link", { name: /Live StoryBuilder Archive/i }).waitFor({ state: "visible", timeout: 10_000 });
  if (await storyBuilderRepository.getByRole("link", { name: /Live StoryBuilder Archive/i }).getAttribute("href") !== "https://trentbest.github.io/StoryBuilder/") {
    throw new Error("The repository directory must expose StoryBuilder's live Archive destination.");
  }
  const dataWarehouseRepository = repositoriesPage.locator(".catalog__card").filter({ has: repositoriesPage.getByRole("heading", { name: "DataWarehouse", exact: true }) });
  await dataWarehouseRepository.getByRole("link", { name: /Warehouse Studio brief \(planned\)/i }).waitFor({ state: "visible", timeout: 10_000 });
  await repositoriesPage.close();

  // The Studios sound-design surface must link visitors to the owner-side model
  // proposal and audible vertical-slice tracker without claiming implementation.
  const studiosPage = await browser.newPage({ viewport: { width: 1280, height: 800 } });
  await studiosPage.goto(`${baseUrl}/singularity-studios`, { waitUntil: "domcontentloaded", timeout: 30_000 });
  await studiosPage.getByRole("heading", { name: "Singularity Studios", exact: false }).waitFor({ state: "visible", timeout: 15_000 });
  await assertWorkshopAvatar(studiosPage, "Singularity Studios");
  await studiosPage.getByRole("link", { name: /READ THE MATHEMATICAL INSTRUMENTS PROPOSAL/i }).waitFor({ state: "visible", timeout: 10_000 });
  await studiosPage.getByRole("link", { name: /TRACK THE AUDIBLE SOUND VERTICAL SLICE/i }).waitFor({ state: "visible", timeout: 10_000 });
  await studiosPage.getByText(/Architecture proposal only: no procedural synthesis provider or generated instrument is claimed here/i).waitFor({ state: "visible", timeout: 10_000 });
  await studiosPage.close();

  // About Us is the initial navigation's human orientation page; keep a clear
  // path from that page to the actual Support & Contact destination.
  const aboutPage = await browser.newPage({ viewport: { width: 1280, height: 800 } });
  await aboutPage.goto(`${baseUrl}/about-us`, { waitUntil: "domcontentloaded", timeout: 30_000 });
  await aboutPage.getByRole("heading", { name: "We are not building one giant application.", exact: true })
    .waitFor({ state: "visible", timeout: 15_000 });
  await assertWorkshopAvatar(aboutPage, "About Us");
  const supportLink = aboutPage.getByRole("link", { name: "SUPPORT & CONTACT", exact: true });
  await supportLink.waitFor({ state: "visible", timeout: 10_000 });
  if (await supportLink.getAttribute("href") !== "/support") {
    throw new Error("About Us must provide a direct path to the Support & Contact page.");
  }
  await supportLink.click();
  await aboutPage.getByRole("heading", { name: "Help keep the Workshop alive.", exact: true })
    .waitFor({ state: "visible", timeout: 15_000 });
  const consultationLink = aboutPage.getByRole("link", { name: "Request a Consultation", exact: true });
  await consultationLink.waitFor({ state: "visible", timeout: 10_000 });
  if (await consultationLink.getAttribute("href") !== "/schedule") {
    throw new Error("Support & Contact must provide a direct consultation-request path.");
  }
  await consultationLink.click();
  await aboutPage.getByRole("heading", { name: /Let's find the right next step\./i })
    .waitFor({ state: "visible", timeout: 15_000 });
  await aboutPage.getByText("A request is not a confirmed booking. We confirm the time directly; no calendar slot is reserved by this form.", { exact: true })
    .waitFor({ state: "visible", timeout: 10_000 });
  await aboutPage.close();

  await page.getByRole("link", { name: "Welcome", exact: true }).click();
  await page.locator(".workshop-nav-shell.collapsed").waitFor({ state: "visible" });
  if (await page.locator(".workshop-nav-links").count() !== 0) {
    throw new Error("Selecting Welcome must retract the navigation to the expander only.");
  }
  await page.locator(".workshop-running-surface.destination-selected .living-experience-panel > .first-contact-stage").waitFor({ state: "hidden" });
  // The rail deliberately animates between expanded and collapsed widths. Wait for
  // the real layout to reach its target before asserting the final geometry; sampling
  // mid-transition makes this smoke test intermittently fail at fractional widths.
  await page.waitForFunction(() => {
    const sidebar = document.querySelector(".workshop-sidebar");
    return sidebar && sidebar.getBoundingClientRect().width <= 60;
  }, null, { timeout: 5_000 });
  const sidebarWidth = await page.locator(".workshop-sidebar").evaluate(el => el.getBoundingClientRect().width);
  if (sidebarWidth > 60) {
    throw new Error(`The collapsed navigation should leave only the expander rail; width was ${sidebarWidth}px.`);
  }

  await page.getByRole("heading", { name: "Welcome, friend." }).waitFor({ state: "visible" });
  await page.locator(".workshop-map").waitFor({ state: "visible" });
  const floorplanVoice = page.getByRole("button", { name: "VOICE ON", exact: true });
  await floorplanVoice.waitFor({ state: "visible" });
  await page.getByRole("button", { name: "Observatory: assemble solar systems", exact: true }).hover();
  await page.locator(".inspector-copy h2").getByText("The Observatory", { exact: true }).waitFor({ state: "visible" });
  await page.getByRole("button", { name: "Forge: construct MicroBundles and Experiences", exact: true }).hover();
  await page.locator(".inspector-copy h2").getByText("The Forge", { exact: true }).waitFor({ state: "visible" });
  await page.getByText(/full MicroBundle and Experience authoring remains a broader future capability/i).waitFor({ state: "visible" });
  await page.getByRole("button", { name: "Laboratory: live FSM_API demonstration station", exact: true }).hover();
  await page.locator(".inspector-copy h2").getByText("The Singularity Laboratory", { exact: true }).waitFor({ state: "visible" });
  await floorplanVoice.click(); // Mute browser speech so the remaining browser journey is quiet.
  await page.getByRole("button", { name: "VOICE OFF", exact: true }).waitFor({ state: "visible" });
  const floorplanDimensions = await page.evaluate(() => ({
    viewport: window.innerHeight,
    document: document.documentElement.scrollHeight
  }));
  if (floorplanDimensions.document > floorplanDimensions.viewport + 2) {
    throw new Error("The Welcome floor plan must fit the viewport without page scrolling: " + JSON.stringify(floorplanDimensions));
  }
  await page.getByRole("button", { name: "ENTER FSM_API STATION ↗" }).click();
  await page.getByRole("heading", { name: "Make a system. Change its state. Watch it respond." }).waitFor({ state: "visible" });
  await page.getByRole("button", { name: "REVEAL THE FSM" }).click();
  await page.getByRole("button", { name: "SEND START SIGNAL" }).waitFor({ state: "visible" });
  await page.getByRole("button", { name: "SEND START SIGNAL" }).click();
  // FSM_API advances the current-state name on one tick; the new state's OnEnter
  // callback occurs on the next tick. Assert state first, then verify actual lifecycle callbacks.
  // Each Welcome lab stamps its state and controls with the same instance identity.
  // Use that identity directly instead of guessing component boundaries in generated HTML.
  const welcomeLabHandle = await page.waitForFunction(() => {
    const isActuallyVisible = element => {
      for (let node = element; node instanceof HTMLElement; node = node.parentElement) {
        const style = getComputedStyle(node);
        if (style.display === "none" || style.visibility === "hidden" || Number(style.opacity) === 0)
          return false;
      }
      return element.getClientRects().length > 0;
    };
    for (const state of document.querySelectorAll(".welcome-fsm-current-state")) {
      if (state.textContent?.trim() !== "Running" || !isActuallyVisible(state))
        continue;
      const labId = state.getAttribute("data-welcome-lab");
      if (!labId)
        continue;
      const tick = [...document.querySelectorAll("button.welcome-fsm-action")]
        .find(button => button.getAttribute("data-welcome-lab") === labId
          && button.textContent?.includes("TICK RUNTIME"));
      if (tick && isActuallyVisible(tick) && !tick.disabled)
        return labId;
    }
    return false;
  }, null, { timeout: 15_000 });
  const welcomeLabId = await welcomeLabHandle.jsonValue();
  const tick = page.locator(`button.welcome-fsm-action[data-welcome-lab="${welcomeLabId}"]`)
    .filter({ hasText: "TICK RUNTIME" });
  await tick.click(); // enters Running and delivers its OnEnter callback
  await page.getByText("OnEnter → Running", { exact: false }).waitFor({ state: "visible" });
  await tick.click(); // first Running update
  await tick.click(); // second Running update selects Complete
  await tick.click(); // deliver OnEnter after the terminal state has been selected
  await page.getByText("OnEnter → Complete", { exact: false }).waitFor({ state: "visible" });

  await page.getByRole("button", { name: "Close the Laboratory station", exact: true }).click();
  await page.getByRole("button", { name: "Forge: construct MicroBundles and Experiences", exact: true }).hover();
  await page.getByRole("button", { name: "ENTER THE FORGE ↗", exact: true }).click();
  try {
    await page.waitForURL(url => {
      const current = new URL(url);
      return current.pathname === "/explore" && current.searchParams.get("room") === "forge";
    }, { timeout: 15_000 });
  } catch {
    throw new Error(`Forge action did not reach /explore?room=forge; current URL: ${page.url()}`);
  }
  // Assert the actual diegetic FSM assembly floor, not obsolete labels from an unimplemented
  // authoring/preview screen. Include a screenshot and visible DOM excerpt if routing succeeds
  // but the room does not render, so a future failure identifies the broken boundary.
  try {
    await page.getByText("FSM FORGE", { exact: true }).waitFor({ state: "visible", timeout: 15_000 });
  } catch {
    const visibleText = await page.locator("body").innerText().catch(() => "<body text unavailable>");
    await page.screenshot({ path: `${outputDir}/04-forge-failure.png`, fullPage: true }).catch(() => {});
    throw new Error(`Forge route reached ${page.url()} but its title was not visible. Body excerpt: ${visibleText.slice(0, 2500)}. Page errors: ${browserErrors.join(" | ") || "<none captured>"}. Console errors: ${browserConsoleErrors.join(" | ") || "<none captured>"}`);
  }
  await page.getByText("BLACKSMITH FLOOR // FSM ASSEMBLY", { exact: true }).waitFor({ state: "visible", timeout: 15_000 });
  await page.getByText("WELCOME TO THE FSM FORGE", { exact: true }).waitFor({ state: "visible", timeout: 15_000 });
  await page.getByRole("button", { name: "UNDERSTOOD — ENTER THE FORGE", exact: true }).click({ force: true });
  await page.getByText("FSM ASSEMBLY PLAN", { exact: true }).waitFor({ state: "visible", timeout: 15_000 });
  await page.getByText("STATE SHELF", { exact: true }).waitFor({ state: "visible", timeout: 15_000 });
  await page.getByRole("button", { name: "STATE +", exact: true }).click();
  await page.getByText("01 STATES // STRUCTURE ONLY", { exact: true }).waitFor({ state: "visible", timeout: 15_000 });
  await page.getByText("TRANSITIONS // FROM → TO", { exact: true }).waitFor({ state: "visible", timeout: 15_000 });
  await page.screenshot({ path: outputDir + "/04-forge.png", fullPage: true });
  // The Forge is an in-place Workshop room, not a browser route. Return through its
  // owned exit control rather than browser history, which exits the Workshop.
  await page.getByRole("button", { name: "← EXIT FORGE", exact: true }).click();
  // A fresh host load restores the requested destination but must not skip the
  // first-contact/gateway FSM. Complete that existing entry beat before asserting
  // that the selected Welcome floorplan is visible.
  await page.getByText("IF AN IMAGE IS WORTH A THOUSAND WORDS...", { exact: true })
    .waitFor({ state: "visible", timeout: 30_000 });
  await page.getByText("HOW MANY WORDS IS A LIVING IMAGE WORTH?", { exact: true })
    .waitFor({ state: "visible", timeout: 30_000 });
  await page.getByRole("button", { name: /enter the singularity workshop/i }).click();
  await page.locator('.workshop-hub-overlay[data-selected-hub-tab="WELCOME"] .manifest-hub')
    .waitFor({ state: "visible", timeout: 180_000 });
  await page.getByRole("heading", { name: /welcome/i }).first().waitFor({ state: "visible", timeout: 15_000 });
  await page.getByRole("button", { name: /expand workshop navigation/i }).click();
  await page.getByRole("link", { name: "About Us", exact: true }).waitFor({ state: "visible" });
  const expandedLinks = (await page.locator(".workshop-nav-links a").allTextContents()).map(label => label.trim());
  if (expandedLinks.length !== expectedInitialLinks.length ||
      expectedInitialLinks.some((label, i) => expandedLinks[i] !== label)) {
    throw new Error(
      "Navigation stage zero should expose Welcome and the repository/package/About utilities, not later Experience destinations; found: " +
      expandedLinks.join(", ") + ".");
  }
  await page.screenshot({ path: outputDir + "/03-welcome.png", fullPage: true });

  // About Us remains directly addressable for existing external and Unity package links.
  await page.goto(baseUrl + "/about-us", { waitUntil: "domcontentloaded" });
  await page.getByText("We are not building one giant application.", { exact: true }).waitFor({ state: "visible", timeout: 15000 });

  // The Physics replay experience must be catalog-driven, not a duplicate hardcoded card.
  await page.goto(`${baseUrl}/?tab=demonstrations`, { waitUntil: "domcontentloaded" });
  // Explicit destination URLs bypass the first-visit monolith, but do not fabricate
  // completion of the PageFSM first-contact/gateway lifecycle.
  await page.getByText("IF AN IMAGE IS WORTH A THOUSAND WORDS...", { exact: true })
    .waitFor({ state: "visible", timeout: 30_000 });
  await page.getByText("HOW MANY WORDS IS A LIVING IMAGE WORTH?", { exact: true })
    .waitFor({ state: "visible", timeout: 30_000 });
  await page.locator(".enter-workshop").waitFor({ state: "visible", timeout: 45_000 });
  await page.locator(".enter-workshop").click();
  await page.locator(".demonstration-grid").waitFor({ state: "visible", timeout: 180_000 });
  const replayCards = page.locator(".demonstration-card")
    .filter({ hasText: "Physics Replay Lab — Shareable Moments Prototype" });
  const replayCardCount = await replayCards.count();
  if (replayCardCount !== 1) {
    throw new Error(`The manifest must expose exactly one Physics Replay Lab demonstration card; found ${replayCardCount}.`);
  }
  await replayCards.getByRole("link", { name: "READ EXPLANATION", exact: true }).click();
  await page.getByRole("heading", { name: "Physics Replay Lab — Shareable Moments Prototype", exact: true })
    .waitFor({ state: "visible", timeout: 15_000 });
  await page.frameLocator('iframe[title="Physics Replay Lab — Shareable Moments Prototype"]')
    .getByRole("heading", { name: "Replay Lab", exact: true })
    .waitFor({ state: "visible", timeout: 15_000 });

  // Direct URLs remain available; entering a deeper experience may reveal related destinations.
  await page.goto(baseUrl + "/digitens", { waitUntil: "networkidle" });
  await page.getByRole("heading", { name: "DIGITENS", exact: true }).waitFor({ state: "visible", timeout: 15000 });
  // /digitens is independently addressable; its standalone page does not own the
  // Workshop navigation rail. Return to the host hub before testing hub navigation.
  await page.goto(baseUrl + "/?tab=welcome", { waitUntil: "domcontentloaded" });
  // The explicit Welcome destination survives a fresh load, but the host still
  // honors its first-contact/gateway FSM before rendering the selected floorplan.
  await page.getByText("IF AN IMAGE IS WORTH A THOUSAND WORDS...", { exact: true })
    .waitFor({ state: "visible", timeout: 30_000 });
  await page.getByText("HOW MANY WORDS IS A LIVING IMAGE WORTH?", { exact: true })
    .waitFor({ state: "visible", timeout: 30_000 });
  await page.getByRole("button", { name: /enter the singularity workshop/i }).click();
  await page.locator('.workshop-hub-overlay[data-selected-hub-tab="WELCOME"] .manifest-hub')
    .waitFor({ state: "visible", timeout: 180_000 });
  // The navigation may already be expanded when the gateway hands off to Welcome.
  // Open it only when its Welcome destination is not already visible.
  const welcomeNavLink = page.getByRole("link", { name: "Welcome", exact: true });
  if (!(await welcomeNavLink.isVisible().catch(() => false))) {
    await page.locator(".workshop-nav-toggle").click();
  }
  // Navigation reveals destinations progressively; advance the real navigation FSM
  // rather than assuming later destinations exist after a fresh session load. A route
  // transition can leave the rail either expanded or collapsed, so inspect state
  // instead of blindly clicking a button whose accessible name changes with that state.
  const openNavigationFor = async (destination) => {
    const link = page.getByRole("link", { name: destination, exact: true });
    if (!(await link.isVisible().catch(() => false))) {
      const expandButton = page.getByRole("button", { name: /expand workshop navigation/i });
      if (await expandButton.isVisible().catch(() => false)) await expandButton.click();
    }
    await link.waitFor({ state: "visible" });
    return link;
  };
  await (await openNavigationFor("Welcome")).click();
  await (await openNavigationFor("Singularity Laboratory")).click();
  await (await openNavigationFor("Singularity Architecture")).click();
  await (await openNavigationFor("Singularity City")).click();
  // City Lab deliberately uses BareLayout, so the Workshop navigation rail is not
  // present on that route. Verify its own return link instead of expecting the rail
  // to survive a layout boundary.
  await page.getByRole("heading", { name: "Singularity City Lab", exact: false }).waitFor({ state: "visible", timeout: 15_000 });
  await assertWorkshopAvatar(page, "Singularity City Lab (BareLayout)");
  await page.getByRole("link", { name: /digitens/i }).click();
  await page.getByRole("heading", { name: "DIGITENS", exact: true }).waitFor({ state: "visible", timeout: 15_000 });

  // Verify the casino asset independently before testing the gateway-to-iframe
  // journey. This separates a host/static-file failure from a navigation/lifecycle failure.
  const casinoAsset = await page.request.get(`${baseUrl}/economy/casino-floor.html`);
  if (!casinoAsset.ok()) {
    throw new Error(`Casino economy asset must be served by the WebPage host; HTTP ${casinoAsset.status()}.`);
  }
  const casinoAssetHtml = await casinoAsset.text();
  if (!casinoAssetHtml.includes("<h1>SINGULARITY CASINO</h1>")) {
    throw new Error("Casino economy asset response did not contain its expected heading.");
  }

  // Economy is independently addressable; entering its host tab restores the rail
  // and the route-derived progression state, after which Digitens is a real nav link.
  await page.goto(baseUrl + "/?tab=economy", { waitUntil: "domcontentloaded" });
  // An explicit destination still honors the first-contact/gateway FSM. Complete
  // that entry sequence before asserting the economy tab's embedded Experience.
  await page.getByText("IF AN IMAGE IS WORTH A THOUSAND WORDS...", { exact: true })
    .waitFor({ state: "visible", timeout: 30_000 });
  await page.getByText("HOW MANY WORDS IS A LIVING IMAGE WORTH?", { exact: true })
    .waitFor({ state: "visible", timeout: 30_000 });
  await page.locator(".enter-workshop").waitFor({ state: "visible", timeout: 45_000 });
  await page.locator(".enter-workshop").click();

  // The gateway click requests entry; it does not synchronously skip the PageFSM
  // lifecycle. On this direct destination route the living moniker is intentionally
  // hidden, so wait for the selected Economy hub surface that only mounts at
  // NavigationArrival/Running before checking the embedded casino document.
  const economyHub = page.locator(".workshop-hub-overlay .manifest-hub");
  await economyHub.waitFor({ state: "visible", timeout: 180_000 });

  const casinoFrameSelector = 'iframe[title="Singularity Casino living economy experience"]';
  await page.locator(casinoFrameSelector).waitFor({ state: "visible", timeout: 15_000 });
  const casino = page.frameLocator(casinoFrameSelector);
  try {
    await casino.getByRole("heading", { name: "SINGULARITY CASINO", exact: true }).waitFor({ state: "visible", timeout: 15_000 });
  } catch (error) {
    const frameDiagnostics = await Promise.all(page.frames().map(async frame => ({
      url: frame.url(),
      body: await frame.locator("body").innerText({ timeout: 1_000 }).catch(() => "<body unavailable>")
    })));
    throw new Error([
      "Casino iframe did not expose its expected heading after gateway entry.",
      `Iframe element count: ${await page.locator(casinoFrameSelector).count()}.`,
      `Frame diagnostics: ${JSON.stringify(frameDiagnostics)}`,
      `Failed requests: ${JSON.stringify(failedRequests)}`,
      `Original wait failure: ${error.message}`
    ].join("\\n"));
  }
  await (await openNavigationFor("Digitens")).click();
  const digitens = page.frameLocator('iframe[title="Digitens: digital citizens of the Singularity World"]');
  await digitens.getByRole("heading", { name: "DIGITENS", exact: true }).waitFor({ state: "visible", timeout: 15_000 });
  await digitens.getByRole("heading", { name: "The Workshop stays at the heart of the city.", exact: true }).waitFor({ state: "visible", timeout: 15_000 });

  // Movement Lab exposes geometry inspection without claiming a simulated attempt.
  await (await openNavigationFor("Movement Lab")).click();
  await page.getByRole("heading", { name: "Movement Lab", exact: true }).waitFor({ state: "visible", timeout: 15_000 });
  const hurdle = page.getByRole("button", { name: /hurdle-01/i });
  await hurdle.focus();
  await page.keyboard.press("Enter");
  await page.getByText("(3, 0.5, 0)", { exact: true }).waitFor({ state: "visible", timeout: 10_000 });
  await page.getByText("(0.2, 1, 2)", { exact: true }).waitFor({ state: "visible", timeout: 10_000 });
  const schematic = await page.locator(".course-svg").evaluate(svg => ({
    viewBox: svg.getAttribute("viewBox"),
    approach: ["x", "y", "width", "height"].map(name => svg.querySelector(".approach-zone").getAttribute(name)),
    hurdle: ["x", "y", "width", "height"].map(name => svg.querySelector(".hurdle-zone").getAttribute(name)),
    landing: ["x", "y", "width", "height"].map(name => svg.querySelector(".landing-zone").getAttribute(name)),
    description: svg.querySelector("#course-desc")?.textContent ?? ""
  }));
  const expectedSchematic = {
    viewBox: "0 0 760 300",
    approach: ["100", "175", "180", "90"],
    hurdle: ["451", "130", "18", "90"],
    landing: ["550", "211", "180", "18"]
  };
  for (const key of Object.keys(expectedSchematic)) {
    if (JSON.stringify(schematic[key]) !== JSON.stringify(expectedSchematic[key])) {
      throw new Error(`Movement Lab schematic geometry changed unexpectedly for ${key}: ${JSON.stringify(schematic[key])}`);
    }
  }
  if (!schematic.description.includes("same 90 SVG units per meter on both axes")) {
    throw new Error("Movement Lab must disclose its shared schematic scale and authored-bound representation.");
  }

  // Check the actual Movement Lab layout at a narrow viewport, not just the desktop render.
  await page.setViewportSize({ width: 390, height: 844 });
  await page.waitForTimeout(100);
  const mobileLayout = await page.evaluate(() => ({
    viewportWidth: window.innerWidth,
    documentWidth: document.documentElement.scrollWidth,
    courseColumns: getComputedStyle(document.querySelector(".course-layout")).gridTemplateColumns,
    evidenceColumns: getComputedStyle(document.querySelector(".evidence-layout")).gridTemplateColumns,
    selectedElementVisible: (() => {
      const button = document.querySelector(".element-button.selected");
      if (!button) return false;
      const rect = button.getBoundingClientRect();
      return rect.width > 0 && rect.left >= 0 && rect.right <= window.innerWidth;
    })()
  }));
  if (mobileLayout.documentWidth > mobileLayout.viewportWidth + 1) {
    throw new Error(`Movement Lab must not create horizontal page overflow on mobile: ${JSON.stringify(mobileLayout)}`);
  }
  if (!mobileLayout.selectedElementVisible) {
    throw new Error(`Movement Lab selected region must remain visible on mobile: ${JSON.stringify(mobileLayout)}`);
  }
  if (mobileLayout.courseColumns.split(" ").length !== 1 || mobileLayout.evidenceColumns.split(" ").length !== 1) {
    throw new Error(`Movement Lab course and evidence panels must stack on mobile: ${JSON.stringify(mobileLayout)}`);
  }
  await page.screenshot({ path: `${outputDir}/04-movement-lab-mobile.png`, fullPage: true });
  await page.setViewportSize({ width: 1440, height: 900 });

  // Replay Lab uses the current development fixture: slider, event ledger, and transport.
  await page.getByRole("button", { name: /expand workshop navigation/i }).click();
  await page.getByRole("link", { name: "Replay Lab", exact: true }).click();
  await page.getByRole("heading", { name: "Replay Lab", exact: true }).waitFor({ state: "visible", timeout: 15_000 });
  await page.getByText("DEMO DATA — NOT YET CONNECTED TO PHYSICS WORLD REPLAY", { exact: true }).waitFor({ state: "visible" });
  const scrubber = page.locator(".timeline-slider");
  await scrubber.evaluate(el => {
    el.value = "51";
    el.dispatchEvent(new Event("input", { bubbles: true }));
  });
  await page.getByText("051", { exact: true }).waitFor({ state: "visible", timeout: 10_000 });
  await page.getByText("The illustrative path bends toward the orbital field.", { exact: true }).first().waitFor({ state: "visible", timeout: 10_000 });
  await page.getByRole("button", { name: /play/i }).click();
  await page.getByRole("button", { name: /pause/i }).waitFor({ state: "visible", timeout: 5_000 });
  await page.waitForFunction(() => Number(document.querySelector(".tick-readout strong")?.textContent) > 51, null, { timeout: 5_000 });
  await page.getByRole("button", { name: /pause/i }).click();
  await page.getByRole("button", { name: /play/i }).waitFor({ state: "visible", timeout: 5_000 });
  await page.setViewportSize({ width: 390, height: 844 });
  const mobileScrubberWidth = await scrubber.evaluate(el => el.getBoundingClientRect().width);
  if (mobileScrubberWidth < 120) {
    throw new Error(`Replay Lab scrubber should remain usable at a narrow viewport; width was ${mobileScrubberWidth}px.`);
  }
  await page.screenshot({ path: `${outputDir}/04-replay-lab-mobile.png`, fullPage: true });

  // Verify the user's human-mediated clipboard workflow; this terminal never calls an LLM.
  await page.setViewportSize({ width: 1440, height: 900 });
  await page.getByRole("button", { name: /expand workshop navigation/i }).click();
  await page.getByRole("link", { name: "ProtocolAi Terminal", exact: true }).click();
  await page.locator(".ai-exchange-grid .ai-exchange-block").nth(0).waitFor({ state: "visible", timeout: 15_000 });
  await page.locator(".ai-exchange-grid .ai-exchange-block").nth(1).waitFor({ state: "visible", timeout: 15_000 });
  const responsePreview = page.locator("#ai-llm-response");
  await responsePreview.waitFor({ state: "visible", timeout: 10_000 });
  if (await responsePreview.isEditable()) {
    throw new Error("ProtocolAi response preview must not be directly editable.");
  }
  await page.context().grantPermissions(["clipboard-read", "clipboard-write"]);
  await page.getByRole("button", { name: "Copy to Clipboard", exact: true }).click();
  const copiedExchange = await page.evaluate(() => navigator.clipboard.readText());
  if (!copiedExchange.includes("WORKSHOP PROTOCOLAI TERMINAL EXCHANGE") ||
      !copiedExchange.includes("PROTOCOL") || !copiedExchange.includes("GRAMMAR")) {
    throw new Error("ProtocolAi Copy to Clipboard must carry the composed exchange context.");
  }
  await page.evaluate(() => navigator.clipboard.writeText("browser smoke response fixture"));
  await page.getByRole("button", { name: "Paste from Clipboard", exact: true }).click();
  await page.waitForFunction(() => document.querySelector("#ai-llm-response")?.value === "browser smoke response fixture", null, { timeout: 10_000 });
  await page.getByText(/NO HOST PROCESSOR ATTACHED; NO ACTUATION OCCURRED/).waitFor({ state: "visible", timeout: 10_000 });

  // Singularity Studios must expose a downloadable, versioned stage-data artifact.
  // The cameras share one scene identity and repeated props reference one canonical asset definition.
  await page.goto(`${baseUrl}/singularity-studios`, { waitUntil: "domcontentloaded", timeout: 30_000 });
  await page.locator(".studios-header h1").waitFor({ state: "visible", timeout: 15_000 });
  const stageDataLink = page.getByRole("link", { name: /inspect \/ download the versioned stage data/i });
  await stageDataLink.waitFor({ state: "visible", timeout: 10_000 });
  await page.locator(".studios-audio audio[controls]").waitFor({ state: "visible", timeout: 10_000 });
  await page.getByText("ANALYTICAL PATH METADATA ONLY", { exact: true }).waitFor({ state: "visible", timeout: 10_000 });
  await page.getByRole("heading", { name: "First-order room reflection", exact: true }).waitFor({ state: "visible", timeout: 10_000 });
  const roomRunLink = page.getByRole("link", { name: /SERIALIZED ROOM RUN/ });
  await roomRunLink.waitFor({ state: "visible", timeout: 10_000 });
  if (!(await roomRunLink.getAttribute("href"))?.includes("first-order-room-reflection.run.json")) {
    throw new Error("The first-order room-reflection section must link to its Physics-owned serialized run record.");
  }
  await page.locator('img[alt*="Generated room plan showing the source"]').waitFor({ state: "visible", timeout: 10_000 });
  const stageDataResponse = await page.request.get(`${baseUrl}/Workshop/Forge/StreamingAssets/Experiences/singularity-studios-stage.json`);
  if (!stageDataResponse.ok()) {
    throw new Error(`Singularity Studios stage data must be served by the WebPage host; HTTP ${stageDataResponse.status()}.`);
  }
  const stageData = await stageDataResponse.json();
  const planImage = page.locator(".studios-stage-plan");
  await planImage.waitFor({ state: "visible", timeout: 15_000 });
  const planResponse = await page.request.get(`${baseUrl}/Workshop/Forge/StreamingAssets/Experiences/singularity-studios-stage-plan.svg`);
  if (!planResponse.ok()) {
    throw new Error(`The Visualize-generated studio plan must be served by WebPage; HTTP ${planResponse.status()}.`);
  }
  const planSvg = await planResponse.text();
  const visualizerGeneratedPlan = planSvg.includes("Singularity Studios production plan") && planSvg.includes("draw-");
  const staticFallbackPlan = planSvg.includes('data-render-status="static-fallback"') &&
    planSvg.includes("SOURCE-INTEGRATION BUILDS REGENERATE THROUGH VISUALIZE");
  if (!planSvg.includes("<svg") || (!visualizerGeneratedPlan && !staticFallbackPlan)) {
    throw new Error("The studio plan must be either the explicitly labelled static fallback or the Visualize-generated geometry/frame/SVG output.");
  }
  if (stageData.coordinateFrame?.handedness !== "right-handed" ||
      stageData.coordinateFrame.axes.x !== "stage-width" ||
      stageData.coordinateFrame.axes.y !== "elevation" ||
      stageData.coordinateFrame.axes.z !== "stage-depth" ||
      stageData.coordinateFrame.planProjection.verticalAxis !== "z") {
    throw new Error("Singularity Studios must declare its world coordinate frame and plan projection explicitly.");
  }
  const propDefinition = stageData.assetDefinitions.find(asset => asset.id === "prop.service-crate");
  const propPlacements = stageData.scene.instances.filter(instance => instance.assetId === "prop.service-crate");
  if (stageData.schemaVersion !== "0.1.0" || !propDefinition || propPlacements.length !== 2) {
    throw new Error("Singularity Studios must preserve one versioned prop definition referenced by multiple scene placements.");
  }
  if (stageData.cameras.length !== 2 || stageData.cameras.some(camera => camera.sceneId !== stageData.scene.id)) {
    throw new Error("Singularity Studios cameras must observe the same canonical scene instead of duplicating world state.");
  }
  if (!propDefinition.planFootprint || propPlacements.some(instance => !instance.transform.position)) {
    throw new Error("Studio plan rendering must use explicit illustrative footprints and stable scene-instance transforms.");
  }
  if (stageData.stage.dimensionsStatus !== "illustrative-planning-target" ||
      !stageData.productionNotes.some(note => note.includes("not implemented")) ||
      !stageData.productionNotes.some(note => note.includes("illustrative footprints"))) {
    throw new Error("Singularity Studios must label planning dimensions and unsupported production capabilities honestly.");
  }

  // Independently prove the Skip path can continue through the authoritative gateway
  // into the running Hub. The preceding journey deliberately used Replay before entry.
  const skipEntryPage = await browser.newPage({ viewport: { width: 1440, height: 900 }, deviceScaleFactor: 1 });
  await skipEntryPage.emulateMedia({ reducedMotion: "reduce" });
  skipEntryPage.on("pageerror", error => browserErrors.push(error.message));
  skipEntryPage.on("console", message => {
    if (message.type() === "error") browserConsoleErrors.push(message.text());
  });
  await skipEntryPage.goto(baseUrl, { waitUntil: "domcontentloaded", timeout: 30_000 });
  await skipEntryPage.locator(".entry-monolith-btn").waitFor({ state: "visible", timeout: 30_000 });
  await skipEntryPage.getByRole("button", { name: /enter the singularity workshop/i }).click();
  await skipEntryPage.getByText("IF AN IMAGE IS WORTH A THOUSAND WORDS...", { exact: true })
    .waitFor({ state: "visible", timeout: 30_000 });
  const independentSkip = skipEntryPage.getByRole("button", {
    name: /skip the opening statements and continue to the workshop gateway/i
  });
  await independentSkip.waitFor({ state: "visible", timeout: 10_000 });
  await independentSkip.click();
  await skipEntryPage.locator(".enter-workshop").waitFor({ state: "visible", timeout: 15_000 });
  await skipEntryPage.getByRole("button", { name: /enter the singularity workshop/i }).click();
  await skipEntryPage.locator(".manifest-hub").waitFor({ state: "visible", timeout: 240_000 });
  const skipEntryObservationToggle = skipEntryPage.getByRole("button", {
    name: "RUNTIME OBSERVATION", exact: true
  });
  await skipEntryObservationToggle.waitFor({ state: "visible", timeout: 10_000 });
  await skipEntryObservationToggle.click();
  const skipEntryObservation = skipEntryPage.getByRole("complementary", {
    name: "Live runtime observation snapshot"
  });
  const refreshSkipEntryObservation = skipEntryObservation.getByRole("button", {
    name: "REFRESH SNAPSHOT", exact: true
  });
  let reachedRunning = false;
  for (let attempt = 0; attempt < 50; attempt++) {
    await refreshSkipEntryObservation.click();
    if (await skipEntryObservation.getByText("RUNNING", { exact: true }).count() > 0) {
      reachedRunning = true;
      break;
    }
    await skipEntryPage.waitForTimeout(100);
  }
  if (!reachedRunning) {
    throw new Error("The independent Skip → Gateway → Enter journey must reach the authoritative RUNNING state.");
  }
  await skipEntryObservation.getByText("Entry requested", { exact: true }).waitFor({ state: "visible" });
  await skipEntryObservation.getByText("GUI populated", { exact: true }).waitFor({ state: "visible" });
  await skipEntryObservation.getByText("Navigation ready", { exact: true }).waitFor({ state: "visible" });

  // Prove the visitor can move from the successful Skip path into a real
  // manifest-backed destination, not merely reach the running shell.
  const welcomeDestination = skipEntryPage.getByRole("link", { name: "Welcome", exact: true });
  await welcomeDestination.waitFor({ state: "visible", timeout: 10_000 });
  await welcomeDestination.click();
  await skipEntryPage.getByRole("heading", { name: "Welcome, friend.", exact: true })
    .waitFor({ state: "visible", timeout: 15_000 });
  await skipEntryPage.locator(".workshop-floorplan .workshop-map").waitFor({ state: "visible", timeout: 10_000 });
  await skipEntryPage.locator(".workshop-floorplan .room-inspector").waitFor({ state: "visible", timeout: 10_000 });
  await skipEntryPage.screenshot({ path: `${outputDir}/04-skip-to-welcome-destination.png`, fullPage: true });
  await skipEntryPage.close();

  // The publication instrument is independently navigable and honest when a
  // local host has no generated Pages build record.
  const launchControlPage = await browser.newPage({ viewport: { width: 1280, height: 800 }, deviceScaleFactor: 1 });
  launchControlPage.on("pageerror", error => browserErrors.push(error.message));
  await launchControlPage.goto(`${baseUrl}/launch-control/index.html`, { waitUntil: "domcontentloaded", timeout: 30_000 });
  await launchControlPage.getByRole("heading", { name: /a candidate is not a destination/i }).waitFor({ state: "visible" });
  await launchControlPage.getByText("CURRENT BROWSER ORIGIN", { exact: true }).waitFor({ state: "visible" });
  await launchControlPage.getByText("CiAi contract", { exact: true }).waitFor({ state: "visible" });
  await launchControlPage.locator("#record-state").getByText(/Build record unavailable/).waitFor({ state: "visible" });
  await launchControlPage.getByRole("link", { name: "CIAI REPOSITORY CONTRACT ↗", exact: true }).waitFor({ state: "visible" });
  await launchControlPage.close();

  if (browserErrors.length > 0) {
    throw new Error(`Browser JavaScript errors detected:\n${browserErrors.join("\n")}`);
  }

  console.log("Browser journey passed: gateway/moniker/hub, Welcome floorplan with distinct Laboratory and Forge roles, FSM lifecycle station and live FSM Forge authoring preview, Movement Lab keyboard inspection, Replay Lab transport/mobile layout, ProtocolAi clipboard preview, and Singularity Studios Visualize-generated plan and reusable stage-data proof.");
} finally {
  await browser.close();
}