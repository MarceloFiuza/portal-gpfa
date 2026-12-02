const { test, expect } = require('@playwright/test');
const { ADMIN, COORDENADOR, PESQUISADOR, login, logout } = require('./helpers');

test.describe('Autenticação, sessão e permissões', () => {
  test('rota administrativa sem sessão redireciona para o login', async ({ page }) => {
    await page.goto('/Admin/Default.aspx', { waitUntil: 'domcontentloaded' });
    await expect(page).toHaveURL(/Login\.aspx/);
    await expect(page.locator('h1')).toContainText('Acessar o painel');
  });

  test('credenciais inválidas exibem mensagem clara e não autenticam', async ({ page }) => {
    await page.goto('/Login.aspx', { waitUntil: 'domcontentloaded' });
    await page.locator('input[name$="$txtLogin"]').fill('admin');
    await page.locator('input[name$="$txtSenha"]').fill('senha-errada');
    await page.locator('input[name$="$btnEntrar"]').click();

    await expect(page.locator('.alert-danger-gpfa')).toBeVisible();
    await expect(page.locator('.alert-danger-gpfa')).toContainText(/inválidos/i);
    await expect(page).toHaveURL(/Login\.aspx/);
  });

  test('login, dashboard e logout encerram a sessão', async ({ page }) => {
    await login(page, ADMIN);
    await expect(page.locator('h1')).toContainText('Visão geral');
    await expect(page.locator('.admin-sidebar')).toBeVisible();
    await expect(page.locator('.kpi', { hasText: 'Pesquisadores' })).toContainText('6');

    await page.setViewportSize({ width: 390, height: 844 });
    await page.goto('/Default.aspx', { waitUntil: 'domcontentloaded' });
    const overflowPublico = await page.evaluate(() =>
      document.documentElement.scrollWidth - document.documentElement.clientWidth);
    expect(overflowPublico, 'cabeçalho autenticado no mobile').toBeLessThanOrEqual(1);

    await page.goto('/Admin/Default.aspx', { waitUntil: 'domcontentloaded' });
    const overflowAdmin = await page.evaluate(() =>
      document.documentElement.scrollWidth - document.documentElement.clientWidth);
    expect(overflowAdmin, 'painel autenticado no mobile').toBeLessThanOrEqual(1);

    await logout(page);
    await expect(page.locator('h1')).toContainText('Ciência que conecta');

    await page.goto('/Admin/Default.aspx', { waitUntil: 'domcontentloaded' });
    await expect(page).toHaveURL(/Login\.aspx/);
  });

  test('pesquisador não acessa o painel de gestão nem usuários', async ({ page }) => {
    await login(page, PESQUISADOR);

    await page.goto('/Admin/Projetos.aspx', { waitUntil: 'domcontentloaded' });
    await expect(page).toHaveURL(/AcessoNegado\.aspx/);

    await page.goto('/Admin/Usuarios.aspx', { waitUntil: 'domcontentloaded' });
    await expect(page).toHaveURL(/AcessoNegado\.aspx/);
  });

  test('coordenador gerencia projetos, mas não usuários e não exclui', async ({ page }) => {
    await login(page, COORDENADOR);

    await page.goto('/Admin/Projetos.aspx', { waitUntil: 'domcontentloaded' });
    await expect(page).toHaveURL(/Admin\/Projetos\.aspx/);
    await expect(page.locator('h2').first()).toContainText('Projetos de pesquisa');
    await expect(page.locator('.admin-sidebar')).not.toContainText('Usuários e permissões');
    await expect(page.locator('a:has-text("Excluir")')).toHaveCount(0);

    await page.goto('/Admin/Usuarios.aspx', { waitUntil: 'domcontentloaded' });
    await expect(page).toHaveURL(/AcessoNegado\.aspx/);
  });
});
