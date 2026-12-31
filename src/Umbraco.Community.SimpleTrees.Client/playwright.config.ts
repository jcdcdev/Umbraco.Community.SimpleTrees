import { defineConfig, devices } from "@playwright/test";

const baseURL = "https://127.0.0.1:54814";

export default defineConfig({
    testDir: "./tests",
    testMatch: "**/*.integration.spec.ts",
    outputDir: "./test-results",
    timeout: 90_000,
    expect: { timeout: 15_000 },
    fullyParallel: false,
    forbidOnly: !!process.env.CI,
    retries: 0,
    workers: 1,
    reporter: [["list"]],
    use: {
        baseURL,
        headless: true,
        ignoreHTTPSErrors: true,
        viewport: { width: 1600, height: 1100 },
        screenshot: "only-on-failure",
        trace: "retain-on-failure"
    },
    projects: [
        {
            name: "chromium",
            use: { ...devices["Desktop Chrome"] }
        }
    ],
    webServer: {
        command:
            "(dotnet dev-certs https --check --quiet || dotnet dev-certs https --quiet) && rm -f ../Umbraco.Community.SimpleTrees.TestSite/umbraco/Data/Umbraco.sqlite.db* && dotnet run --project ../Umbraco.Community.SimpleTrees.TestSite/Umbraco.Community.SimpleTrees.TestSite.csproj --no-launch-profile --urls " +
            baseURL,
        url: `${baseURL}/umbraco`,
        ignoreHTTPSErrors: true,
        reuseExistingServer: false,
        timeout: 180_000,
        env: {
            ...(process.env as Record<string, string>),
            ASPNETCORE_ENVIRONMENT: "Development",
            Umbraco__CMS__ModelsBuilder__ModelsMode: "Nothing",
            uSync__Settings__ExportOnSave: "false"
        }
    }
});
