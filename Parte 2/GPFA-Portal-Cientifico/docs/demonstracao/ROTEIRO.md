# Demonstração do Portal GPFA

**Arquivo:** `portal-gpfa-demo.mp4`
**Duração:** 62 segundos · **Resolução:** 1280×720 · **Codec:** H.264 · **Áudio:** sem narração (legendas na tela)

A gravação foi produzida com Playwright controlando o Chrome real contra a aplicação em execução no IIS Express e o banco SQL Server LocalDB. Não foram usados slides ou telas estáticas.

## Roteiro executado

1. **Portal público** — abertura da home, indicadores calculados do banco e rolagem pela vitrine.
2. **Login** — acesso restrito com as credenciais de demonstração (`admin` / `Gpfa@2026`).
3. **Dashboard** — KPIs, projetos recentes, integridade, auditoria e painel de ciclo de vida/Web Forms.
4. **Perfil de pesquisador** — Helena Marques Ferreira com **5 de 5 destaques**, orientandos atuais, egressos e produção.
5. **Projetos** — portfólio e detalhe com coordenação, equipe e financiamentos.
6. **CRUD de projeto** — criação, mensagem de sucesso, edição e exclusão de um projeto de demonstração.
7. **Financiamentos e relatórios** — verbas por projeto/fonte/pesquisador.
8. **Responsividade** — viewport de 390×844, menu mobile e navegação.
9. **Logout** — encerramento seguro da sessão.

## Como reproduzir a gravação

1. Crie o banco: `powershell -ExecutionPolicy Bypass -File .\scripts\Setup-Database.ps1 -Recreate`
2. Inicie o IIS Express:
   ```powershell
   & "C:\Program Files\IIS Express\iisexpress.exe" /path:"$PWD\src\GPFA.Portal" /port:54321 /systray:false
   ```
3. Execute o roteiro de gravação com Playwright (o script usado na consolidação está documentado no relatório de testes) ou navegue manualmente seguindo os passos acima.
4. Converta o WebM para MP4:
   ```powershell
   ffmpeg -i entrada.webm -c:v libx264 -preset medium -crf 23 -pix_fmt yuv420p -movflags +faststart -an portal-gpfa-demo.mp4
   ```

## Dados de demonstração

Todos os nomes, projetos, publicações e valores são fictícios. As credenciais são exclusivas do ambiente de demonstração e podem ser alteradas no banco/`Web.config`.
