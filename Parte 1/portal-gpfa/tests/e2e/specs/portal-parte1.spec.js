const { test, expect } = require('@playwright/test');

const BASE_URL = process.env.GPFA_PARTE1_URL || 'http://localhost:54322';

const perfis = [1, 2, 3, 4, 5, 6, 7];
const projetos = [101, 102, 103];
const paginasPrincipais = [
  '/Default.aspx',
  '/Membros.aspx',
  '/Projetos.aspx',
  ...perfis.map(id => `/PerfilMembro.aspx?id=${id}`),
  ...projetos.map(id => `/ProjetoDetalhe.aspx?id=${id}`)
];

test.describe('Portal GPFA — Parte 1 em memória', () => {
  test('página inicial, indicadores e navegação', async ({ page }) => {
    await page.goto('/Default.aspx', { waitUntil: 'domcontentloaded' });

    await expect(page).toHaveTitle(/Portal GPFA/);
    await expect(page.locator('h1')).toContainText('Ciência que conecta');
    await expect(page.locator('.indicador', { hasText: 'Membros' })).toContainText('7');
    await expect(page.locator('.indicador', { hasText: 'Projetos' })).toContainText('3');
    await expect(page.locator('.indicador', { hasText: 'Em andamento' })).toContainText('2');

    await page.locator('.menu a', { hasText: 'Membros' }).click();
    await expect(page).toHaveURL(/Membros\.aspx/);
  });

  test('postback incrementa ViewState e recriação limpa a Session', async ({ page }) => {
    await page.goto('/Default.aspx', { waitUntil: 'domcontentloaded' });
    await expect(page.locator('.ciclo-item', { hasText: 'CLIQUES' })).toContainText('0');

    await page.locator('input[value="Executar postback"]').click();
    await expect(page.locator('.ciclo-item', { hasText: 'ISPOSTBACK' })).toContainText('true');
    await expect(page.locator('.ciclo-item', { hasText: 'CLIQUES' })).toContainText('1');
    await expect(page.locator('.indicador', { hasText: 'Membros' })).toContainText('7');

    await page.locator('input[value="Recriar dados da sessão"]').click();
    await expect(page.locator('.ciclo-item', { hasText: 'CLIQUES' })).toContainText('0');
    await expect(page.locator('.ciclo-item', { hasText: 'MEMBROS NA SESSION' })).toContainText('7');
  });

  test('recriar uma sessão não afeta contexto independente', async ({ browser }) => {
    const contextA = await browser.newContext({ baseURL: BASE_URL });
    const contextB = await browser.newContext({ baseURL: BASE_URL });

    try {
      const pageA = await contextA.newPage();
      const pageB = await contextB.newPage();

      await pageA.goto('/Default.aspx', { waitUntil: 'domcontentloaded' });
      await pageB.goto('/Default.aspx', { waitUntil: 'domcontentloaded' });

      const cookieA = (await contextA.cookies()).find(c => c.name === 'ASP.NET_SessionId');
      const cookieB = (await contextB.cookies()).find(c => c.name === 'ASP.NET_SessionId');
      expect(cookieA, 'contexto A deve ter cookie de sessão ASP.NET').toBeTruthy();
      expect(cookieB, 'contexto B deve ter cookie de sessão ASP.NET').toBeTruthy();
      expect(cookieA.value).not.toBe(cookieB.value);

      await pageA.locator('input[value="Executar postback"]').click();
      await expect(pageA.locator('.ciclo-item', { hasText: 'CLIQUES' })).toContainText('1');
      await expect(pageB.locator('.ciclo-item', { hasText: 'CLIQUES' })).toContainText('0');

      await pageA.locator('input[value="Recriar dados da sessão"]').click();
      await expect(pageA.locator('.ciclo-item', { hasText: 'CLIQUES' })).toContainText('0');
      await expect(pageB.locator('.ciclo-item', { hasText: 'CLIQUES' })).toContainText('0');
      await expect(pageB.locator('.ciclo-item', { hasText: 'MEMBROS NA SESSION' })).toContainText('7');
    } finally {
      await contextA.close();
      await contextB.close();
    }
  });

  test('diretório de membros filtra por nome, tipo e bolsa', async ({ page }) => {
    await page.goto('/Membros.aspx', { waitUntil: 'domcontentloaded' });
    await page.locator('input[name$="txtBusca"]').fill('Diego');
    await page.locator('input[value="Filtrar"]').click();

    await expect(page.locator('.cartao-membro')).toHaveCount(1);
    await expect(page.locator('.cartao-membro')).toContainText('Diego Alves');
    await expect(page.locator('.cartao-membro')).toContainText('Bolsista de iniciação científica');
    await expect(page.locator('.resultado')).toContainText('1 resultado');

    await page.locator('input[name$="txtBusca"]').fill('bolsista');
    await page.locator('input[value="Filtrar"]').click();
    await expect(page.locator('.cartao-membro')).toHaveCount(1);
    await expect(page.locator('.cartao-membro')).toContainText('Diego Alves');
  });

  test('diretório de projetos filtra por texto e situação', async ({ page }) => {
    await page.goto('/Projetos.aspx', { waitUntil: 'domcontentloaded' });
    await page.locator('input[name$="txtBusca"]').fill('Formigas');
    await page.locator('input[value="Filtrar"]').click();
    await expect(page.locator('.cartao-projeto')).toHaveCount(1);
    await expect(page.locator('.resultado')).toContainText('1 projeto');

    await page.locator('input[name$="txtBusca"]').fill('');
    await page.locator('select[name$="ddlSituacao"]').selectOption('Concluido');
    await page.locator('input[value="Filtrar"]').click();
    await expect(page.locator('.cartao-projeto')).toHaveCount(1);
    await expect(page.locator('.cartao-projeto')).toContainText('Concluído');
  });

  test('filtros sem resultado diferenciam busca de diretório vazio', async ({ page }) => {
    await page.goto('/Membros.aspx', { waitUntil: 'domcontentloaded' });
    await page.locator('input[name$="txtBusca"]').fill('Pessoa inexistente');
    await page.locator('input[value="Filtrar"]').click();
    await expect(page.locator('.estado-vazio h2')).toHaveText('Nenhum membro encontrado');
    await expect(page.locator('.cartao-membro')).toHaveCount(0);

    await page.goto('/Projetos.aspx', { waitUntil: 'domcontentloaded' });
    await page.locator('input[name$="txtBusca"]').fill('Projeto inexistente');
    await page.locator('input[value="Filtrar"]').click();
    await expect(page.locator('.estado-vazio h2')).toHaveText('Nenhum projeto encontrado');
    await expect(page.locator('.cartao-projeto')).toHaveCount(0);
  });

  test('busca codifica caracteres especiais na saída', async ({ page }) => {
    await page.goto('/Membros.aspx', { waitUntil: 'domcontentloaded' });
    await page.locator('input[name$="txtBusca"]').fill('aspas & " teste');
    await page.locator('input[value="Filtrar"]').click();

    const html = await page.locator('.resultado').innerHTML();
    expect(html).toContain('&amp;');
    expect(html).toContain('&quot;');
  });

  test('conteúdo semelhante a HTML não é executado ou é bloqueado pelo ASP.NET', async ({ page }) => {
    await page.goto('/Membros.aspx', { waitUntil: 'domcontentloaded' });
    await page.on('dialog', async dialog => {
      await dialog.dismiss();
    });

    await page.locator('input[name$="txtBusca"]').fill('<script>window.__xss = 1</script>');
    await page.locator('input[value="Filtrar"]').click();

    const corpo = await page.locator('body').innerText();
    if (corpo.includes('Request Validation') || corpo.includes('potentially dangerous')) {
      test.info().annotations.push({
        type: 'bloqueio-aspnet',
        description: 'O ASP.NET bloqueou a entrada antes da renderização; a codificação de saída não foi exercitada por este caso.'
      });
      return;
    }

    expect(await page.evaluate(() => window.__xss)).toBeUndefined();
    await expect(page.locator('.resultado')).toContainText('<script>');
  });

  test('perfil de pesquisador apresenta cinco artigos e orientandos separados', async ({ page }) => {
    await page.goto('/PerfilMembro.aspx?id=1', { waitUntil: 'domcontentloaded' });

    await expect(page.locator('h1')).toContainText('Ana Beatriz Moura');
    await expect(page.locator('.lista-artigos > li')).toHaveCount(5);
    await expect(page.locator('h2', { hasText: 'Orientandos atuais' })).toBeVisible();
    await expect(page.locator('h2', { hasText: 'Orientandos passados' })).toBeVisible();
    await expect(page.locator('.links-perfil')).toContainText('Lattes');
  });

  test('perfis exibem situação, bolsa e coorientadores com links internos', async ({ page }) => {
    await page.goto('/PerfilMembro.aspx?id=4', { waitUntil: 'domcontentloaded' });
    await expect(page.locator('.perfil-identidade .rotulo')).toContainText('Ativo');
    await expect(page.locator('.perfil-identidade .rotulo')).toContainText('Bolsista de iniciação científica');
    await expect(page.locator('section[aria-labelledby="coorientadores-titulo"]')).toContainText('Dra. Patrícia Nunes');
    await expect(page.locator('a[href*="PerfilMembro.aspx?id=3"]')).toHaveCount(0);

    await page.goto('/PerfilMembro.aspx?id=5', { waitUntil: 'domcontentloaded' });
    await expect(page.locator('a[href*="PerfilMembro.aspx?id=3"]')).toHaveCount(1);
    await expect(page.locator('section[aria-labelledby="coorientadores-titulo"]')).toContainText('Otávio');

    await page.goto('/PerfilMembro.aspx?id=6', { waitUntil: 'domcontentloaded' });
    await expect(page.locator('.perfil-identidade .rotulo')).toContainText('Concluído');
    await expect(page.locator('.perfil-identidade .rotulo')).not.toContainText('Ativo');
    await expect(page.locator('.etiqueta', { hasText: 'Passado' })).toBeVisible();
  });

  test('todos os perfis têm cinco artigos com links http/https', async ({ page }) => {
    for (const id of perfis) {
      await page.goto(`/PerfilMembro.aspx?id=${id}`, { waitUntil: 'domcontentloaded' });
      await expect(page.locator('.lista-artigos > li'), `perfil ${id}`).toHaveCount(5);
      const links = await page.locator('.lista-artigos a').evaluateAll(elementos => elementos.map(e => e.href));
      expect(links, `perfil ${id} deve ter cinco links`).toHaveLength(5);
      for (const link of links) {
        expect(link).toMatch(/^https?:\/\//);
      }
    }
  });

  test('todas as páginas principais respondem e exibem conteúdo', async ({ page }) => {
    for (const url of paginasPrincipais) {
      const resposta = await page.goto(url, { waitUntil: 'domcontentloaded' });
      expect(resposta, `${url} deve responder`).not.toBeNull();
      expect(resposta.status(), url).toBe(200);
      await expect(page.locator('main')).toBeVisible();
    }
  });

  test('identificador inválido exibe mensagem amigável e status 404', async ({ page }) => {
    const casos = [
      '/PerfilMembro.aspx',
      '/PerfilMembro.aspx?id=0',
      '/PerfilMembro.aspx?id=-1',
      '/PerfilMembro.aspx?id=abc',
      '/PerfilMembro.aspx?id=999',
      '/ProjetoDetalhe.aspx',
      '/ProjetoDetalhe.aspx?id=0',
      '/ProjetoDetalhe.aspx?id=-1',
      '/ProjetoDetalhe.aspx?id=abc',
      '/ProjetoDetalhe.aspx?id=999'
    ];

    for (const url of casos) {
      const resposta = await page.goto(url, { waitUntil: 'domcontentloaded' });
      expect(resposta.status(), url).toBe(404);
      await expect(page.locator('h1')).toBeVisible();
    }
  });

  test('recursos locais essenciais carregam', async ({ request }) => {
    for (const url of ['/Conteudo/Site.css', '/Conteudo/Imagens/ana-moura.svg', '/Conteudo/Imagens/favicon.svg']) {
      const resposta = await request.get(url);
      expect(resposta.status(), url).toBe(200);
    }
  });

  test('layout responsivo sem rolagem horizontal', async ({ page }) => {
    const viewports = [[1920, 1080], [1366, 768], [768, 1024], [390, 844]];

    for (const [width, height] of viewports) {
      await page.setViewportSize({ width, height });
      for (const url of paginasPrincipais) {
        await page.goto(url, { waitUntil: 'domcontentloaded' });
        const overflow = await page.evaluate(() => document.documentElement.scrollWidth - document.documentElement.clientWidth);
        expect(overflow, `${url} em ${width}x${height}`).toBeLessThanOrEqual(1);
      }
    }
  });
});
