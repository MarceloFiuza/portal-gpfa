const { test, expect } = require('@playwright/test');

test.describe('Portal público', () => {
  test('página inicial, navegação principal e indicadores', async ({ page }) => {
    await page.goto('/Default.aspx', { waitUntil: 'domcontentloaded' });

    await expect(page).toHaveTitle(/GPFA/);
    await expect(page.locator('h1')).toContainText('Ciência que conecta');
    await expect(page.locator('.site-nav')).toBeVisible();
    await expect(page.locator('.stats-band')).toBeVisible();
    await expect(page.locator('.project-card').first()).toBeVisible();
    await expect(page.locator('.person-card').first()).toBeVisible();

    await page.locator('.site-nav a', { hasText: 'Pesquisadores' }).click();
    await expect(page).toHaveURL(/Pesquisadores\.aspx/);
    await expect(page.locator('h1')).toContainText('Quem investiga');
  });

  test('perfil de pesquisador apresenta exatamente cinco destaques', async ({ page }) => {
    await page.goto('/Pesquisador.aspx?id=1', { waitUntil: 'domcontentloaded' });

    await expect(page.locator('h1')).toContainText('Helena Marques Ferreira');
    await expect(page.locator('.pub-highlight-list .pub-item')).toHaveCount(5);
    await expect(page.locator('.profile-sidebar .panel-stat', { hasText: 'Destaques curatoriais' }))
      .toContainText('5 de 5');
    await expect(page.locator('.profile-sidebar .panel-stat', { hasText: 'Orientandos atuais' })).toBeVisible();
  });

  test('diretório de projetos filtra por texto', async ({ page }) => {
    await page.goto('/Projetos.aspx', { waitUntil: 'domcontentloaded' });
    await page.locator('input[name$="$txtBusca"]').fill('nanofotônica');
    await page.locator('input[value="Filtrar"]').first().click();

    await expect(page.locator('.project-card')).toHaveCount(1);
    await expect(page.locator('.project-card')).toContainText('Nanofotônica');
    await expect(page.locator('.result-count')).toContainText('1 projeto');
  });

  test('publicações exibem autoria, veículo e acesso', async ({ page }) => {
    await page.goto('/Publicacoes.aspx', { waitUntil: 'domcontentloaded' });

    await expect(page.locator('.pub-item').first()).toBeVisible();
    await expect(page.locator('.pub-item').first().locator('.pub-authors')).not.toBeEmpty();
    await expect(page.locator('.pub-item a').first()).toHaveAttribute('href', /https?:\/\//);
  });

  test('layout responsivo não cria rolagem horizontal', async ({ page }) => {
    const viewports = [
      { width: 1920, height: 1080 },
      { width: 1366, height: 768 },
      { width: 768, height: 1024 },
      { width: 390, height: 844 }
    ];
    const paginas = ['/Default.aspx', '/Pesquisadores.aspx', '/Estudantes.aspx', '/Projetos.aspx', '/Publicacoes.aspx', '/Sobre.aspx', '/Login.aspx'];

    for (const viewport of viewports) {
      await page.setViewportSize(viewport);
      for (const url of paginas) {
        await page.goto(url, { waitUntil: 'domcontentloaded' });
        const overflow = await page.evaluate(() => {
          const doc = document.documentElement;
          return doc.scrollWidth - doc.clientWidth;
        });
        expect(overflow, `${url} em ${viewport.width}x${viewport.height}`).toBeLessThanOrEqual(1);
      }
    }
  });
});
