// @ts-check
const { defineConfig, devices } = require('@playwright/test');

/**
 * O portal deve estar em execução no IIS Express antes dos testes:
 *   & "C:\Program Files\IIS Express\iisexpress.exe" /path:"...\src\GPFA.Portal" /port:54321
 * O banco GPFA_Portal deve ter sido criado com scripts/Setup-Database.ps1.
 */
module.exports = defineConfig({
  testDir: './specs',
  fullyParallel: false,
  workers: 1,
  timeout: 60_000,
  expect: { timeout: 10_000 },
  reporter: [['list'], ['html', { outputFolder: 'playwright-report', open: 'never' }]],
  use: {
    baseURL: process.env.GPFA_BASE_URL || 'http://localhost:54321',
    channel: 'chrome',
    headless: true,
    viewport: { width: 1366, height: 900 },
    screenshot: 'only-on-failure',
    trace: 'retain-on-failure',
    video: 'off'
  },
  projects: [
    { name: 'chrome', use: { ...devices['Desktop Chrome'], channel: 'chrome' } }
  ]
});
