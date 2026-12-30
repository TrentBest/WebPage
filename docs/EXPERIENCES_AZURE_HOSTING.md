# Experiences Observatory on the Azure WebPage host

The Experiences Observatory is a visitor-facing part of the Workshop WebPage, not a separate deployment destination.

## Hosting contract

- Canonical host: Azure Static Web Apps, deployed by `.github/workflows/azure-static-web-apps-lemon-ground-09f542010.yml`.
- Source repository: `TrentBest/TheSingularityWorkshop.Experiences`, branch `development`.
- Staging entry point: `scripts/stage-experiences-site.sh`.
- Published destination: `TheSingularityWorkshop/wwwroot/experiences/observatory/`.
- Visitor landing route: `/experiences/observatory/`.
- Sudoku experience landing route: `/experiences/observatory/sudoku/landing.html`.

The Azure workflow must check out the current Experiences `development` revision and run the staging script before publishing the Blazor WebAssembly host. The script records the exact Experiences source SHA in the staged visitor pages and verifies that the pre-existing Soldier Field experience is not modified.

## Verification requirements

A successful .NET build is not an Azure deployment. A successful Azure workflow must include all of these steps:

1. Check out Experiences source.
2. Stage the Observatory into the WebPage wwwroot payload.
3. Publish the WebPage host.
4. Upload the prebuilt host to Azure Static Web Apps.
5. Wait for Azure to report `Status: Succeeded` and `Deployment Complete`.

The deployment log's `Visit your site at` URL is the authoritative Azure host. Confirm the Observatory landing route and its Sudoku landing route on that host after deployment. GitHub Pages is a development preview and does not substitute for the Azure deployment.

## Scope and safety

Only `development` is the working branch. Do not alter `master`, publish NuGet packages, or delete/rewrite branches as part of this deployment path.
