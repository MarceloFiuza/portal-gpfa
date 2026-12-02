const { test, expect } = require('@playwright/test');
const {
  unique,
  login,
  abrirNovoProjeto,
  preencherProjeto,
  salvarProjeto,
  pesquisarProjetoPublico
} = require('./helpers');

test.describe('CRUD administrativo', () => {
  test('projeto: criar, consultar no portal, editar e excluir', async ({ page }) => {
    const titulo = unique('Projeto E2E');
    const tituloEditado = titulo + ' editado';

    await login(page);
    await abrirNovoProjeto(page);
    await preencherProjeto(page, titulo);
    await salvarProjeto(page);
    await expect(page.locator('body')).toContainText(titulo);

    const href = await pesquisarProjetoPublico(page, titulo);
    expect(href).toMatch(/Projeto\.aspx\?id=\d+/);
    const id = new URL('http://local' + href).searchParams.get('id');

    await page.goto('/Projeto.aspx?id=' + id, { waitUntil: 'domcontentloaded' });
    await expect(page.locator('h1')).toContainText(titulo);
    await expect(page.locator('body')).toContainText('Em andamento');

    await page.goto('/Admin/Projetos.aspx', { waitUntil: 'domcontentloaded' });
    const linha = page.locator('tr', { hasText: titulo }).first();
    await expect(linha).toBeVisible();
    await linha.locator('a:has-text("Editar")').click();
    await expect(page.locator('input[name$="$txtTitulo"]')).toHaveValue(titulo);
    await page.locator('input[name$="$txtTitulo"]').fill(tituloEditado);
    await page.locator('input[name$="$btnSalvar"]').click();
    await expect(page.locator('.alert-gpfa')).toContainText(/atualizado/i, { timeout: 15_000 });

    const linhaEditada = page.locator('tr', { hasText: tituloEditado }).first();
    await expect(linhaEditada).toBeVisible();
    page.once('dialog', dialog => dialog.accept());
    await linhaEditada.locator('a:has-text("Excluir")').click();
    await expect(page.locator('.alert-gpfa')).toContainText(/excluído/i, { timeout: 15_000 });
    await expect(page.locator('tr', { hasText: tituloEditado })).toHaveCount(0);
  });

  test('exclusão de projeto com vínculos é bloqueada com mensagem de integridade', async ({ page }) => {
    await login(page);
    await page.goto('/Admin/Projetos.aspx', { waitUntil: 'domcontentloaded' });

    const linha = page.locator('tr', { hasText: 'Materiais quânticos bidimensionais' }).first();
    await expect(linha).toBeVisible();
    page.once('dialog', dialog => dialog.accept());
    await linha.locator('a:has-text("Excluir")').click();

    await expect(page.locator('.alert-gpfa')).toContainText(/não pode ser excluído/i, { timeout: 15_000 });
    await expect(page.locator('tr', { hasText: 'Materiais quânticos bidimensionais' })).toHaveCount(1);
  });

  test('pesquisador: criar, editar e excluir', async ({ page }) => {
    const nome = unique('Pesquisador E2E');
    const email = 'e2e.' + Date.now() + '@example.org';

    await login(page);
    await page.goto('/Admin/Pesquisadores.aspx', { waitUntil: 'domcontentloaded' });
    await page.locator('input[value="Novo pesquisador"]').first().click();
    await expect(page.locator('input[name$="$txtNome"]')).toBeVisible();

    await page.locator('input[name$="$txtNome"]').fill(nome);
    await page.locator('input[name$="$txtEmail"]').fill(email);
    await page.locator('input[name$="$txtFormacao"]').fill('Doutorado em Física (teste E2E)');
    await page.locator('input[name$="$txtArea"]').fill('Testes automatizados');
    await page.locator('input[name$="$btnSalvar"]').click();
    await expect(page.locator('.alert-gpfa')).toContainText(/sucesso/i, { timeout: 15_000 });

    const linha = page.locator('tr', { hasText: nome }).first();
    await expect(linha).toBeVisible();
    await linha.locator('a:has-text("Editar")').click();
    await expect(page.locator('input[name$="$txtNome"]')).toHaveValue(nome);
    await page.locator('input[name$="$txtEmail"]').fill('editado.' + email);
    await page.locator('input[name$="$btnSalvar"]').click();
    await expect(page.locator('.alert-gpfa')).toContainText(/atualizado/i, { timeout: 15_000 });

    const linhaEditada = page.locator('tr', { hasText: nome }).first();
    page.once('dialog', dialog => dialog.accept());
    await linhaEditada.locator('a:has-text("Excluir")').click();
    await expect(page.locator('.alert-gpfa')).toContainText(/excluído/i, { timeout: 15_000 });
  });

  test('financiamento: criar, conferir total do projeto e excluir', async ({ page }) => {
    const titulo = unique('Projeto financiamento E2E');
    const descricao = unique('Auxílio E2E');

    await login(page);
    await abrirNovoProjeto(page);
    await preencherProjeto(page, titulo, 'FIN');
    await salvarProjeto(page);
    const href = await pesquisarProjetoPublico(page, titulo);
    const id = new URL('http://local' + href).searchParams.get('id');

    await page.goto('/Admin/Financiamentos.aspx', { waitUntil: 'domcontentloaded' });
    await page.locator('input[value="Novo financiamento"]').first().click();
    await expect(page.locator('select[name$="$ddlProjeto"]')).toBeVisible();

    const opcaoProjeto = page.locator('select[name$="$ddlProjeto"] option').filter({ hasText: titulo }).first();
    await page.locator('select[name$="$ddlProjeto"]').selectOption(await opcaoProjeto.getAttribute('value'));
    await page.locator('select[name$="$ddlFonte"]').selectOption({ index: 1 });
    await page.locator('input[name$="$txtDescricao"]').fill(descricao);
    await page.locator('input[name$="$txtValor"]').fill('12345,67');
    await page.locator('input[name$="$txtInicio"]').fill('2026-02-01');
    await page.locator('input[name$="$btnSalvar"]').click();
    await expect(page.locator('.alert-gpfa')).toContainText(/sucesso/i, { timeout: 15_000 });

    await page.goto('/Projeto.aspx?id=' + id, { waitUntil: 'domcontentloaded' });
    await expect(page.locator('body')).toContainText('R$ 12.345,67');

    await page.goto('/Admin/Financiamentos.aspx', { waitUntil: 'domcontentloaded' });
    const linha = page.locator('tr', { hasText: descricao }).first();
    await expect(linha).toBeVisible();
    page.once('dialog', dialog => dialog.accept());
    await linha.locator('a:has-text("Excluir")').click();
    await expect(page.locator('.alert-gpfa')).toContainText(/excluído/i, { timeout: 15_000 });

    await page.goto('/Admin/Projetos.aspx', { waitUntil: 'domcontentloaded' });
    const linhaProjeto = page.locator('tr', { hasText: titulo }).first();
    page.once('dialog', dialog => dialog.accept());
    await linhaProjeto.locator('a:has-text("Excluir")').click();
    await expect(page.locator('.alert-gpfa')).toContainText(/excluído/i, { timeout: 15_000 });
  });
});
