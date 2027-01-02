import { mkdir } from "node:fs/promises";
import path from "node:path";
import { fileURLToPath } from "node:url";
import { expect, test, type Page, type TestInfo } from "@playwright/test";

const adminEmail = "admin@example.com";
const adminPassword = "1234567890";
const myTreeUrl = "/umbraco/section/media/workspace/my-root";
const screenshotsDir = path.resolve(
    path.dirname(fileURLToPath(import.meta.url)),
    "..",
    "test-results",
    "screenshots"
);

async function capturePageScreenshot(page: Page, testInfo: TestInfo, name: string) {
    await mkdir(screenshotsDir, { recursive: true });
    const filePath = path.join(screenshotsDir, `${name}.png`);
    await page.screenshot({ path: filePath, fullPage: true });
    await testInfo.attach(name, { path: filePath, contentType: "image/png" });
}

async function login(page: Page) {
    await page.goto("/umbraco");
    await expect(page.locator('input[name="username"]')).toBeVisible();
    await page.locator('input[name="username"]').fill(adminEmail);
    await page.locator('input[name="password"]').fill(adminPassword);
    await page.getByRole("button", { name: "Login" }).click();
    await expect(page).toHaveURL(/\/umbraco\/section\/content/);
}

async function openCustomTree(page: Page) {
    await page.goto(myTreeUrl);
    const treeItem = page.locator('umb-tree-item[alias="SimpleTrees.Tree.Item"]');
    await expect(treeItem.locator('uui-menu-item[label="My Tree"]')).toBeVisible();
    await treeItem.locator("uui-symbol-expand").first().click();
    await expect(page.locator('umb-tree-item[alias="SimpleTrees.Tree.Item"] uui-menu-item[label="James"]')).toBeVisible();
    await expect(page.locator('umb-tree-item[alias="SimpleTrees.Tree.Item"] uui-menu-item[label="Tim"]')).toBeVisible();
    return treeItem;
}

test.describe.configure({ mode: "serial" });

test("custom tree appears in Media and displays configured root items", async ({ page }, testInfo) => {
    await login(page);

    await page.goto("/umbraco/section/media");
    const myTreeLink = page.getByRole("link", { name: "My Tree" });
    await expect(myTreeLink).toBeVisible();
    await myTreeLink.click();
    await expect(page).toHaveURL(/\/umbraco\/section\/media\/workspace\/my-root$/);

    const treeItem = await openCustomTree(page);
    const labels = await treeItem
        .locator("uui-menu-item")
        .evaluateAll(elements => elements.map(element => element.getAttribute("label")));
    expect(labels).toEqual(["My Tree", "James", "Tim"]);

    await capturePageScreenshot(page, testInfo, "custom-tree-root-items");
});

test("clicking a custom tree item renders the MyRoot view and runs scripts", async ({ page }, testInfo) => {
    await login(page);
    await openCustomTree(page);

    await page.locator('umb-tree-item[alias="SimpleTrees.Tree.Item"] uui-menu-item[label="James"]').click();
    await expect(page).toHaveURL(/\/umbraco\/section\/media\/workspace\/my-root\/edit\/.+$/);

    const workspace = page.locator("simple-tree-item-workspace");
    await expect(workspace).toBeVisible();
    await expect(workspace.locator("uui-box")).toContainText("This is a custom tree item");
    await expect(workspace.locator("table")).toContainText("my-root");

    const clicky = workspace.locator("#clicky");
    await expect(clicky).toHaveText("Count 0");
    await clicky.click();
    await expect(clicky).toHaveText("Count 1");

    const clock = workspace.locator("#clock");
    await expect(clock).toContainText("The time is");

    await capturePageScreenshot(page, testInfo, "custom-tree-item-workspace");
});

test("custom tree APIs return root data, paged target data and render responses", async ({ page }) => {
    await login(page);

    const result = await page.evaluate(async () => {
        const getJson = async (url: string) => {
            const response = await fetch(url, { credentials: "include" });
            return { status: response.status, body: await response.json() };
        };
        const root = await getJson("/umbraco/SimpleTrees/api/v1/tree/root/paged-offset?treeAlias=My");
        const firstItem = root.body.items[0];
        const target = await getJson(
            `/umbraco/SimpleTrees/api/v1/tree/root/paged-target?treeAlias=My&unique=${encodeURIComponent(firstItem.unique)}&entityType=${encodeURIComponent(firstItem.entityType)}&takeBefore=0&takeAfter=1`
        );
        const missingView = await getJson(
            "/umbraco/SimpleTrees/api/v1/tree/render?unique=null&entityType=does-not-exist"
        );
        const myRootView = await getJson(
            "/umbraco/SimpleTrees/api/v1/tree/render?unique=item-1&entityType=my-root"
        );
        const exampleRootView = await getJson(
            "/umbraco/SimpleTrees/api/v1/tree/render?unique=null&entityType=example-root"
        );

        return { root, target, missingView, myRootView, exampleRootView };
    });

    expect(result.root.status).toBe(200);
    expect(result.root.body.total).toBe(2);
    expect(result.root.body.items).toHaveLength(2);
    expect(result.root.body.items.map((item: { name: string }) => item.name)).toEqual(["James", "Tim"]);
    expect(result.root.body.items.map((item: { entityType: string }) => item.entityType)).toEqual(["my-root", "my-root"]);
    expect(result.root.body.items.map((item: { icon: string }) => item.icon)).toEqual(["icon-user", "icon-user"]);
    expect(result.root.body.items.map((item: { parent: unknown }) => item.parent)).toEqual([null, null]);
    expect(result.root.body.items[0].unique).toBeTruthy();
    expect(result.root.body.items[1].unique).toBeTruthy();
    expect(result.root.body.items[0].unique).not.toBe(result.root.body.items[1].unique);

    expect(result.target.status).toBe(200);
    expect(result.target.body.total).toBe(2);
    expect(result.target.body.totalBefore).toBe(0);
    expect(result.target.body.totalAfter).toBe(1);
    expect(result.target.body.items).toHaveLength(1);
    expect(result.target.body.items[0].unique).toBe(result.root.body.items[0].unique);

    expect(result.missingView.status).toBe(200);
    expect(result.missingView.body.body).toContain("simpleTrees_viewNotFound");
    expect(result.missingView.body.body).toContain("DoesNotExist");
    expect(result.myRootView.status).toBe(200);
    expect(result.myRootView.body.body).toContain("my-root");
    expect(result.myRootView.body.body).toContain("item-1");
    expect(result.exampleRootView.status).toBe(200);
    expect(result.exampleRootView.body.body).toContain("Hello null example-root");
});
