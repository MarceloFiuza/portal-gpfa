const { expect } = require('@playwright/test');

const ADMIN = { login: 'admin', senha: 'Gpfa@2026' };
const COORDENADOR = { login: 'coordenador', senha: 'Coord@2026' };
const PESQUISADOR = { login: 'pesquisador', senha: 'Pesq@2026' };

function unique(prefixo) {
  return prefixo + ' ' + Date.now() + ' ' + Math.random().toString(36).slice(2, 7);
}

async function login(page, usuario = ADMIN) {
  await page.goto('/Login.aspx', { waitUntil: 'domcontentloaded' });
  await page.locator('input[name$="$txtLogin"]').fill(usuario.login);
  await page.locator('input[name$="$txtSenha"]').fill(usuario.senha);
  await page.locator('input[name$="$btnEntrar"]').click();
  await expect(page).toHaveURL(/\/Admin\/Default\.aspx/, { timeout: 15_000 });
}

async function logout(page) {
  await page.locator('a:has-text("Sair")').first().click();
  await expect(page).toHaveURL(/\/Default\.aspx/);
}

async function abrirNovoProjeto(page) {
  await page.goto('/Admin/Projetos.aspx', { waitUntil: 'domcontentloaded' });
  await page.locator('input[value="Novo projeto"]').first().click();
  await expect(page.locator('input[name$="$txtTitulo"]')).toBeVisible();
}

async function preencherProjeto(page, titulo, sigla = 'E2E') {
  await page.locator('input[name$="$txtTitulo"]').fill(titulo);
  await page.locator('input[name$="$txtSigla"]').fill(sigla);
  await page.locator('textarea[name$="$txtResumo"]').fill(
    'Projeto criado pelo teste end-to-end automatizado para validar o CRUD completo do Portal GPFA.');
  await page.locator('select[name$="$ddlCoordenador"]').selectOption({ index: 1 });
  await page.locator('input[name$="$txtInicio"]').fill('2026-01-10');
  await page.locator('input[name$="$txtFimPrevisto"]').fill('2027-01-10');
}

async function salvarProjeto(page) {
  await page.locator('input[name$="$btnSalvar"]').click();
  await expect(page.locator('.alert-gpfa')).toContainText(/sucesso/i, { timeout: 15_000 });
}

async function pesquisarProjetoPublico(page, termo) {
  await page.goto('/Projetos.aspx', { waitUntil: 'domcontentloaded' });
  await page.locator('input[name$="$txtBusca"]').fill(termo);
  await page.locator('input[value="Filtrar"]').first().click();
  await expect(page.locator('.project-card')).toHaveCount(1, { timeout: 15_000 });
  return page.locator('.project-card a').first().getAttribute('href');
}

module.exports = {
  ADMIN,
  COORDENADOR,
  PESQUISADOR,
  unique,
  login,
  logout,
  abrirNovoProjeto,
  preencherProjeto,
  salvarProjeto,
  pesquisarProjetoPublico
};
