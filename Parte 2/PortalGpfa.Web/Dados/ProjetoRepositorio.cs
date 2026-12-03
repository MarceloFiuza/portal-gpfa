using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using PortalGpfa.Web.Dominio;

namespace PortalGpfa.Web.Dados
{
    /// <summary>
    /// Leitura pública de projetos. O projeto só é público quando o
    /// coordenador está publicado; o total é NULL quando não há financiamento.
    /// </summary>
    public sealed class ProjetoRepositorio
    {
        private const string SqlProjeto = @"
SELECT
    p.ProjetoId,
    p.Titulo,
    p.Descricao,
    p.Situacao,
    p.CoordenadorId,
    t.TotalFinanciado
FROM dbo.Projeto AS p
INNER JOIN dbo.vw_ProjetoTotal AS t ON t.ProjetoId = p.ProjetoId
WHERE t.CoordenadorPublicado = 1";

        public IReadOnlyList<Projeto> ListarPublicados(IReadOnlyDictionary<int, Membro> membros)
        {
            return Consultar(
                SqlProjeto + @"
ORDER BY p.ProjetoId;",
                null,
                membros);
        }

        public Projeto ObterPublicado(int projetoId, IReadOnlyDictionary<int, Membro> membros)
        {
            if (projetoId <= 0)
            {
                return null;
            }

            IReadOnlyList<Projeto> projetos = Consultar(
                SqlProjeto + @"
  AND p.ProjetoId = @ProjetoId
ORDER BY p.ProjetoId;",
                comando => ParametrosSql.AdicionarInteiro(comando, "@ProjetoId", projetoId),
                membros);

            return projetos.Count == 0 ? null : projetos[0];
        }

        public IReadOnlyList<Projeto> ListarDoPesquisador(
            int pesquisadorId,
            IReadOnlyDictionary<int, Membro> membros)
        {
            const string sql = @"
SELECT DISTINCT
    p.ProjetoId,
    p.Titulo,
    p.Descricao,
    p.Situacao,
    p.CoordenadorId,
    t.TotalFinanciado
FROM dbo.Projeto AS p
INNER JOIN dbo.vw_ProjetoTotal AS t ON t.ProjetoId = p.ProjetoId
INNER JOIN dbo.vw_ProjetoPesquisadores AS vp ON vp.ProjetoId = p.ProjetoId
WHERE t.CoordenadorPublicado = 1
  AND vp.PesquisadorId = @PesquisadorId
  AND vp.PesquisadorPublicado = 1
ORDER BY p.ProjetoId;";

            return Consultar(
                sql,
                comando => ParametrosSql.AdicionarInteiro(comando, "@PesquisadorId", pesquisadorId),
                membros);
        }

        public IReadOnlyList<Projeto> ListarDoEstudante(
            int estudanteId,
            IReadOnlyDictionary<int, Membro> membros)
        {
            const string sql = @"
SELECT DISTINCT
    p.ProjetoId,
    p.Titulo,
    p.Descricao,
    p.Situacao,
    p.CoordenadorId,
    t.TotalFinanciado
FROM dbo.Projeto AS p
INNER JOIN dbo.vw_ProjetoTotal AS t ON t.ProjetoId = p.ProjetoId
INNER JOIN dbo.EstudanteProjeto AS ep ON ep.ProjetoId = p.ProjetoId
INNER JOIN dbo.Membro AS em ON em.MembroId = ep.EstudanteId AND em.Publicado = 1
WHERE t.CoordenadorPublicado = 1
  AND ep.EstudanteId = @EstudanteId
ORDER BY p.ProjetoId;";

            return Consultar(
                sql,
                comando => ParametrosSql.AdicionarInteiro(comando, "@EstudanteId", estudanteId),
                membros);
        }

        public decimal? TotalFinanciadoGeral()
        {
            const string sql = @"
SELECT SUM(f.Valor) AS TotalFinanciado
FROM dbo.Financiamento AS f
INNER JOIN dbo.Projeto AS p ON p.ProjetoId = f.ProjetoId
INNER JOIN dbo.Pesquisador AS pes ON pes.MembroId = p.CoordenadorId
INNER JOIN dbo.Membro AS m ON m.MembroId = pes.MembroId
WHERE m.Publicado = 1;";

            return ConexaoPortal.Executar(conexao =>
            {
                using (SqlCommand comando = new SqlCommand(sql, conexao))
                using (SqlDataReader leitor = comando.ExecuteReader())
                {
                    return leitor.Read()
                        ? LeitorSql.DecimalNullavel(leitor, "TotalFinanciado")
                        : null;
                }
            });
        }

        public decimal? TotalFinanciadoGeralRelatorio()
        {
            const string sql = "SELECT SUM(Valor) AS TotalFinanciado FROM dbo.Financiamento;";

            return ConexaoPortal.Executar(conexao =>
            {
                using (SqlCommand comando = new SqlCommand(sql, conexao))
                using (SqlDataReader leitor = comando.ExecuteReader())
                {
                    return leitor.Read()
                        ? LeitorSql.DecimalNullavel(leitor, "TotalFinanciado")
                        : null;
                }
            });
        }

        public decimal? TotalFinanciadoPorSituacao(string situacao)
        {
            const string sql = @"
SELECT SUM(f.Valor) AS TotalFinanciado
FROM dbo.Financiamento AS f
INNER JOIN dbo.Projeto AS p ON p.ProjetoId = f.ProjetoId
WHERE p.Situacao = @Situacao;";

            return ConexaoPortal.Executar(conexao =>
            {
                using (SqlCommand comando = new SqlCommand(sql, conexao))
                {
                    ParametrosSql.AdicionarTexto(comando, "@Situacao", SqlDbType.VarChar, 20, situacao);
                    using (SqlDataReader leitor = comando.ExecuteReader())
                    {
                        return leitor.Read()
                            ? LeitorSql.DecimalNullavel(leitor, "TotalFinanciado")
                            : null;
                    }
                }
            });
        }

        public IReadOnlyList<VerbaPesquisadorRelatorio> ListarVerbaPorPesquisador(string situacao)
        {
            /*
                A view tem uma linha por projeto, portanto não há multiplicação
                por participantes, estudantes ou publicações. O LEFT JOIN mantém
                pesquisadores sem projetos e o filtro fica na condição da junção
                para que esses pesquisadores continuem aparecendo no relatório.
            */
            const string sql = @"
SELECT
    m.MembroId,
    m.Nome,
    m.Publicado,
    COUNT(t.ProjetoId) AS QuantidadeProjetosCoordenados,
    SUM(CASE WHEN t.TotalFinanciado IS NOT NULL THEN 1 ELSE 0 END) AS QuantidadeProjetosComFinanciamento,
    SUM(t.TotalFinanciado) AS TotalFinanciado
FROM dbo.Membro AS m
LEFT JOIN dbo.vw_ProjetoTotal AS t
    ON t.CoordenadorId = m.MembroId
   AND (@Situacao IS NULL OR t.Situacao = @Situacao)
WHERE m.TipoMembro = 'P'
GROUP BY m.MembroId, m.Nome, m.Publicado
ORDER BY m.Nome;";

            return ConexaoPortal.Executar(conexao =>
            {
                using (SqlCommand comando = new SqlCommand(sql, conexao))
                {
                    ParametrosSql.AdicionarTexto(
                        comando,
                        "@Situacao",
                        SqlDbType.VarChar,
                        20,
                        situacao);

                    using (SqlDataReader leitor = comando.ExecuteReader())
                    {
                        List<VerbaPesquisadorRelatorio> pesquisadores =
                            new List<VerbaPesquisadorRelatorio>();

                        while (leitor.Read())
                        {
                            pesquisadores.Add(MapearVerbaPesquisador(leitor));
                        }

                        return pesquisadores.AsReadOnly();
                    }
                }
            });
        }

        public IReadOnlyList<ProjetoManutencao> ListarParaManutencao()
        {
            const string sql = @"
SELECT
    p.ProjetoId,
    p.Titulo,
    p.Descricao,
    p.Situacao,
    p.CoordenadorId,
    cm.Nome AS CoordenadorNome,
    t.TotalFinanciado,
    (SELECT COUNT(*) FROM dbo.ParticipacaoProjeto AS pp WHERE pp.ProjetoId = p.ProjetoId) AS QuantidadeParticipantes,
    (SELECT COUNT(*) FROM dbo.EstudanteProjeto AS ep WHERE ep.ProjetoId = p.ProjetoId) AS QuantidadeEstudantes,
    (SELECT COUNT(*) FROM dbo.Financiamento AS f WHERE f.ProjetoId = p.ProjetoId) AS QuantidadeFinanciamentos
FROM dbo.Projeto AS p
INNER JOIN dbo.Membro AS cm ON cm.MembroId = p.CoordenadorId
LEFT JOIN dbo.vw_ProjetoTotal AS t ON t.ProjetoId = p.ProjetoId
ORDER BY p.Titulo;";

            return ConexaoPortal.Executar(conexao =>
            {
                using (SqlCommand comando = new SqlCommand(sql, conexao))
                using (SqlDataReader leitor = comando.ExecuteReader())
                {
                    List<ProjetoManutencao> projetos = new List<ProjetoManutencao>();
                    while (leitor.Read())
                    {
                        projetos.Add(MapearManutencao(leitor));
                    }

                    return projetos.AsReadOnly();
                }
            });
        }

        public ProjetoManutencao ObterParaManutencao(int projetoId)
        {
            if (projetoId <= 0)
            {
                return null;
            }

            const string sql = @"
SELECT
    p.ProjetoId,
    p.Titulo,
    p.Descricao,
    p.Situacao,
    p.CoordenadorId,
    cm.Nome AS CoordenadorNome,
    t.TotalFinanciado,
    (SELECT COUNT(*) FROM dbo.ParticipacaoProjeto AS pp WHERE pp.ProjetoId = p.ProjetoId) AS QuantidadeParticipantes,
    (SELECT COUNT(*) FROM dbo.EstudanteProjeto AS ep WHERE ep.ProjetoId = p.ProjetoId) AS QuantidadeEstudantes,
    (SELECT COUNT(*) FROM dbo.Financiamento AS f WHERE f.ProjetoId = p.ProjetoId) AS QuantidadeFinanciamentos
FROM dbo.Projeto AS p
INNER JOIN dbo.Membro AS cm ON cm.MembroId = p.CoordenadorId
LEFT JOIN dbo.vw_ProjetoTotal AS t ON t.ProjetoId = p.ProjetoId
WHERE p.ProjetoId = @ProjetoId;";

            return ConexaoPortal.Executar(conexao =>
            {
                ProjetoManutencao projeto = null;

                using (SqlCommand comando = new SqlCommand(sql, conexao))
                {
                    ParametrosSql.AdicionarInteiro(comando, "@ProjetoId", projetoId);
                    using (SqlDataReader leitor = comando.ExecuteReader())
                    {
                        if (leitor.Read())
                        {
                            projeto = MapearManutencao(leitor);
                        }
                    }
                }

                if (projeto == null)
                {
                    return null;
                }

                CarregarParticipantes(conexao, projeto);
                CarregarEstudantes(conexao, projeto);
                CarregarFinanciamentos(conexao, projeto);
                return projeto;
            });
        }

        public IReadOnlyList<FinanciamentoManutencao> ListarFinanciamentos(int projetoId)
        {
            return ConexaoPortal.Executar(conexao =>
            {
                List<FinanciamentoManutencao> financiamentos = new List<FinanciamentoManutencao>();
                using (SqlCommand comando = new SqlCommand(@"
SELECT FinanciamentoId, ProjetoId, Fonte, Valor
FROM dbo.Financiamento
WHERE ProjetoId = @ProjetoId
ORDER BY Fonte, Valor, FinanciamentoId;", conexao))
                {
                    ParametrosSql.AdicionarInteiro(comando, "@ProjetoId", projetoId);
                    using (SqlDataReader leitor = comando.ExecuteReader())
                    {
                        LerFinanciamentos(leitor, financiamentos);
                    }
                }

                return financiamentos.AsReadOnly();
            });
        }

        public IReadOnlyList<FinanciamentoManutencao> ListarFinanciamentosPublicos(int projetoId)
        {
            return ConexaoPortal.Executar(conexao =>
            {
                List<FinanciamentoManutencao> financiamentos = new List<FinanciamentoManutencao>();
                using (SqlCommand comando = new SqlCommand(@"
SELECT f.FinanciamentoId, f.ProjetoId, f.Fonte, f.Valor
FROM dbo.Financiamento AS f
INNER JOIN dbo.vw_ProjetoTotal AS t ON t.ProjetoId = f.ProjetoId
WHERE f.ProjetoId = @ProjetoId
  AND t.CoordenadorPublicado = 1
ORDER BY f.Fonte, f.Valor, f.FinanciamentoId;", conexao))
                {
                    ParametrosSql.AdicionarInteiro(comando, "@ProjetoId", projetoId);
                    using (SqlDataReader leitor = comando.ExecuteReader())
                    {
                        LerFinanciamentos(leitor, financiamentos);
                    }
                }

                return financiamentos.AsReadOnly();
            });
        }

        public int Inserir(ContextoBanco contexto, ProjetoManutencao projeto)
        {
            const string sql = @"
INSERT dbo.Projeto (Titulo, Descricao, Situacao, CoordenadorId)
VALUES (@Titulo, @Descricao, @Situacao, @CoordenadorId);
SELECT CAST(SCOPE_IDENTITY() AS INT);";

            using (SqlCommand comando = contexto.CriarComando(sql))
            {
                AdicionarCamposProjeto(comando, projeto);
                ParametrosSql.AdicionarInteiro(comando, "@CoordenadorId", projeto.CoordenadorId);
                return Convert.ToInt32(comando.ExecuteScalar(), CultureInfo.InvariantCulture);
            }
        }

        public int AtualizarDados(ContextoBanco contexto, ProjetoManutencao projeto)
        {
            const string sql = @"
UPDATE dbo.Projeto
SET Titulo = @Titulo,
    Descricao = @Descricao,
    Situacao = @Situacao
WHERE ProjetoId = @ProjetoId;";

            using (SqlCommand comando = contexto.CriarComando(sql))
            {
                AdicionarCamposProjeto(comando, projeto);
                ParametrosSql.AdicionarInteiro(comando, "@ProjetoId", projeto.Id);
                return comando.ExecuteNonQuery();
            }
        }

        public int AtualizarCoordenador(ContextoBanco contexto, int projetoId, int coordenadorId)
        {
            const string sql = @"
UPDATE dbo.Projeto
SET CoordenadorId = @CoordenadorId
WHERE ProjetoId = @ProjetoId;";

            using (SqlCommand comando = contexto.CriarComando(sql))
            {
                ParametrosSql.AdicionarInteiro(comando, "@ProjetoId", projetoId);
                ParametrosSql.AdicionarInteiro(comando, "@CoordenadorId", coordenadorId);
                return comando.ExecuteNonQuery();
            }
        }

        public int Excluir(ContextoBanco contexto, int projetoId)
        {
            using (SqlCommand comando = contexto.CriarComando(
                "DELETE FROM dbo.Projeto WHERE ProjetoId = @ProjetoId;"))
            {
                ParametrosSql.AdicionarInteiro(comando, "@ProjetoId", projetoId);
                return comando.ExecuteNonQuery();
            }
        }

        public IReadOnlyList<int> ListarParticipantes(ContextoBanco contexto, int projetoId)
        {
            const string sql = @"
SELECT PesquisadorId
FROM dbo.ParticipacaoProjeto
WHERE ProjetoId = @ProjetoId
ORDER BY PesquisadorId;";

            List<int> ids = new List<int>();
            using (SqlCommand comando = contexto.CriarComando(sql))
            {
                ParametrosSql.AdicionarInteiro(comando, "@ProjetoId", projetoId);
                using (SqlDataReader leitor = comando.ExecuteReader())
                {
                    while (leitor.Read())
                    {
                        ids.Add(LeitorSql.Inteiro(leitor, 0));
                    }
                }
            }

            return ids.AsReadOnly();
        }

        public void SincronizarParticipantes(
            ContextoBanco contexto,
            int projetoId,
            IList<int> pesquisadorIds)
        {
            HashSet<int> novos = new HashSet<int>(pesquisadorIds);
            HashSet<int> atuais = new HashSet<int>(ListarParticipantes(contexto, projetoId));

            foreach (int pesquisadorId in novos)
            {
                if (!atuais.Contains(pesquisadorId))
                {
                    InserirParticipante(contexto, projetoId, pesquisadorId);
                }
            }

            foreach (int pesquisadorId in atuais)
            {
                if (!novos.Contains(pesquisadorId))
                {
                    ExcluirParticipante(contexto, projetoId, pesquisadorId);
                }
            }
        }

        public void InserirParticipante(ContextoBanco contexto, int projetoId, int pesquisadorId)
        {
            const string sql = @"
INSERT dbo.ParticipacaoProjeto (ProjetoId, PesquisadorId)
VALUES (@ProjetoId, @PesquisadorId);";

            using (SqlCommand comando = contexto.CriarComando(sql))
            {
                ParametrosSql.AdicionarInteiro(comando, "@ProjetoId", projetoId);
                ParametrosSql.AdicionarInteiro(comando, "@PesquisadorId", pesquisadorId);
                comando.ExecuteNonQuery();
            }
        }

        public void ExcluirParticipante(ContextoBanco contexto, int projetoId, int pesquisadorId)
        {
            const string sql = @"
DELETE FROM dbo.ParticipacaoProjeto
WHERE ProjetoId = @ProjetoId AND PesquisadorId = @PesquisadorId;";

            using (SqlCommand comando = contexto.CriarComando(sql))
            {
                ParametrosSql.AdicionarInteiro(comando, "@ProjetoId", projetoId);
                ParametrosSql.AdicionarInteiro(comando, "@PesquisadorId", pesquisadorId);
                comando.ExecuteNonQuery();
            }
        }

        public int ObterCoordenadorId(ContextoBanco contexto, int projetoId)
        {
            const string sql = "SELECT CoordenadorId FROM dbo.Projeto WHERE ProjetoId = @ProjetoId;";

            using (SqlCommand comando = contexto.CriarComando(sql))
            {
                ParametrosSql.AdicionarInteiro(comando, "@ProjetoId", projetoId);
                object valor = comando.ExecuteScalar();
                return valor == null || valor == DBNull.Value
                    ? 0
                    : Convert.ToInt32(valor, CultureInfo.InvariantCulture);
            }
        }

        public ReferenciasProjeto ObterReferenciasProjeto(ContextoBanco contexto, int projetoId)
        {
            const string sql = @"
SELECT
    (SELECT COUNT(*) FROM dbo.ParticipacaoProjeto WHERE ProjetoId = @ProjetoId) AS Participantes,
    (SELECT COUNT(*) FROM dbo.EstudanteProjeto WHERE ProjetoId = @ProjetoId) AS Estudantes,
    (SELECT COUNT(*) FROM dbo.Financiamento WHERE ProjetoId = @ProjetoId) AS Financiamentos;";

            using (SqlCommand comando = contexto.CriarComando(sql))
            {
                ParametrosSql.AdicionarInteiro(comando, "@ProjetoId", projetoId);
                using (SqlDataReader leitor = comando.ExecuteReader())
                {
                    leitor.Read();
                    return new ReferenciasProjeto
                    {
                        Participantes = LeitorSql.Inteiro(leitor, "Participantes"),
                        Estudantes = LeitorSql.Inteiro(leitor, "Estudantes"),
                        Financiamentos = LeitorSql.Inteiro(leitor, "Financiamentos")
                    };
                }
            }
        }

        public bool ExisteFinanciamento(
            ContextoBanco contexto,
            int projetoId,
            int financiamentoId)
        {
            const string sql = @"
SELECT COUNT(*)
FROM dbo.Financiamento
WHERE FinanciamentoId = @FinanciamentoId AND ProjetoId = @ProjetoId;";

            using (SqlCommand comando = contexto.CriarComando(sql))
            {
                ParametrosSql.AdicionarInteiro(comando, "@FinanciamentoId", financiamentoId);
                ParametrosSql.AdicionarInteiro(comando, "@ProjetoId", projetoId);
                return Convert.ToInt32(comando.ExecuteScalar(), CultureInfo.InvariantCulture) > 0;
            }
        }

        public int InserirFinanciamento(ContextoBanco contexto, FinanciamentoManutencao financiamento)
        {
            const string sql = @"
INSERT dbo.Financiamento (ProjetoId, Fonte, Valor)
VALUES (@ProjetoId, @Fonte, @Valor);
SELECT CAST(SCOPE_IDENTITY() AS INT);";

            using (SqlCommand comando = contexto.CriarComando(sql))
            {
                ParametrosSql.AdicionarInteiro(comando, "@ProjetoId", financiamento.ProjetoId);
                ParametrosSql.AdicionarTexto(comando, "@Fonte", SqlDbType.NVarChar, 120, financiamento.Fonte);
                ParametrosSql.AdicionarDecimal(comando, "@Valor", financiamento.Valor);
                return Convert.ToInt32(comando.ExecuteScalar(), CultureInfo.InvariantCulture);
            }
        }

        public int AtualizarFinanciamento(ContextoBanco contexto, FinanciamentoManutencao financiamento)
        {
            const string sql = @"
UPDATE dbo.Financiamento
SET Fonte = @Fonte,
    Valor = @Valor
WHERE FinanciamentoId = @FinanciamentoId AND ProjetoId = @ProjetoId;";

            using (SqlCommand comando = contexto.CriarComando(sql))
            {
                ParametrosSql.AdicionarInteiro(comando, "@FinanciamentoId", financiamento.Id);
                ParametrosSql.AdicionarInteiro(comando, "@ProjetoId", financiamento.ProjetoId);
                ParametrosSql.AdicionarTexto(comando, "@Fonte", SqlDbType.NVarChar, 120, financiamento.Fonte);
                ParametrosSql.AdicionarDecimal(comando, "@Valor", financiamento.Valor);
                return comando.ExecuteNonQuery();
            }
        }

        public int ExcluirFinanciamento(ContextoBanco contexto, int projetoId, int financiamentoId)
        {
            const string sql = @"
DELETE FROM dbo.Financiamento
WHERE FinanciamentoId = @FinanciamentoId AND ProjetoId = @ProjetoId;";

            using (SqlCommand comando = contexto.CriarComando(sql))
            {
                ParametrosSql.AdicionarInteiro(comando, "@FinanciamentoId", financiamentoId);
                ParametrosSql.AdicionarInteiro(comando, "@ProjetoId", projetoId);
                return comando.ExecuteNonQuery();
            }
        }

        private static void CarregarParticipantes(SqlConnection conexao, ProjetoManutencao projeto)
        {
            using (SqlCommand comando = new SqlCommand(@"
SELECT pp.PesquisadorId, m.Nome
FROM dbo.ParticipacaoProjeto AS pp
INNER JOIN dbo.Membro AS m ON m.MembroId = pp.PesquisadorId
WHERE pp.ProjetoId = @ProjetoId
ORDER BY m.Nome;", conexao))
            {
                ParametrosSql.AdicionarInteiro(comando, "@ProjetoId", projeto.Id);
                using (SqlDataReader leitor = comando.ExecuteReader())
                {
                    while (leitor.Read())
                    {
                        projeto.ParticipanteIds.Add(LeitorSql.Inteiro(leitor, "PesquisadorId"));
                        projeto.Participantes.Add(LeitorSql.Texto(leitor, "Nome"));
                    }
                }
            }
        }

        private static void CarregarEstudantes(SqlConnection conexao, ProjetoManutencao projeto)
        {
            using (SqlCommand comando = new SqlCommand(@"
SELECT ep.EstudanteId, m.Nome
FROM dbo.EstudanteProjeto AS ep
INNER JOIN dbo.Membro AS m ON m.MembroId = ep.EstudanteId
WHERE ep.ProjetoId = @ProjetoId
ORDER BY m.Nome;", conexao))
            {
                ParametrosSql.AdicionarInteiro(comando, "@ProjetoId", projeto.Id);
                using (SqlDataReader leitor = comando.ExecuteReader())
                {
                    while (leitor.Read())
                    {
                        projeto.EstudanteIds.Add(LeitorSql.Inteiro(leitor, "EstudanteId"));
                        projeto.Estudantes.Add(LeitorSql.Texto(leitor, "Nome"));
                    }
                }
            }
        }

        private static void CarregarFinanciamentos(SqlConnection conexao, ProjetoManutencao projeto)
        {
            using (SqlCommand comando = new SqlCommand(@"
SELECT FinanciamentoId, ProjetoId, Fonte, Valor
FROM dbo.Financiamento
WHERE ProjetoId = @ProjetoId
ORDER BY Fonte, Valor, FinanciamentoId;", conexao))
            {
                ParametrosSql.AdicionarInteiro(comando, "@ProjetoId", projeto.Id);
                using (SqlDataReader leitor = comando.ExecuteReader())
                {
                    LerFinanciamentos(leitor, projeto.Financiamentos);
                }
            }
        }

        private static void LerFinanciamentos(
            SqlDataReader leitor,
            IList<FinanciamentoManutencao> destino)
        {
            while (leitor.Read())
            {
                destino.Add(new FinanciamentoManutencao
                {
                    Id = LeitorSql.Inteiro(leitor, "FinanciamentoId"),
                    ProjetoId = LeitorSql.Inteiro(leitor, "ProjetoId"),
                    Fonte = LeitorSql.Texto(leitor, "Fonte"),
                    Valor = LeitorSql.Decimal(leitor, "Valor")
                });
            }
        }

        private static VerbaPesquisadorRelatorio MapearVerbaPesquisador(SqlDataReader leitor)
        {
            return new VerbaPesquisadorRelatorio
            {
                Id = LeitorSql.Inteiro(leitor, "MembroId"),
                Nome = LeitorSql.Texto(leitor, "Nome"),
                Publicado = LeitorSql.Bit(leitor, "Publicado"),
                QuantidadeProjetosCoordenados = LeitorSql.Inteiro(leitor, "QuantidadeProjetosCoordenados"),
                QuantidadeProjetosComFinanciamento = LeitorSql.Inteiro(leitor, "QuantidadeProjetosComFinanciamento"),
                TotalFinanciado = LeitorSql.DecimalNullavel(leitor, "TotalFinanciado")
            };
        }

        private static ProjetoManutencao MapearManutencao(SqlDataReader leitor)
        {
            return new ProjetoManutencao
            {
                Id = LeitorSql.Inteiro(leitor, "ProjetoId"),
                Titulo = LeitorSql.Texto(leitor, "Titulo"),
                Descricao = LeitorSql.Texto(leitor, "Descricao"),
                Situacao = LeitorSql.Texto(leitor, "Situacao"),
                CoordenadorId = LeitorSql.Inteiro(leitor, "CoordenadorId"),
                CoordenadorNome = LeitorSql.Texto(leitor, "CoordenadorNome"),
                TotalFinanciado = LeitorSql.DecimalNullavel(leitor, "TotalFinanciado"),
                QuantidadeParticipantes = LeitorSql.Inteiro(leitor, "QuantidadeParticipantes"),
                QuantidadeEstudantes = LeitorSql.Inteiro(leitor, "QuantidadeEstudantes"),
                QuantidadeFinanciamentos = LeitorSql.Inteiro(leitor, "QuantidadeFinanciamentos")
            };
        }

        private static void AdicionarCamposProjeto(SqlCommand comando, ProjetoManutencao projeto)
        {
            ParametrosSql.AdicionarTexto(comando, "@Titulo", SqlDbType.NVarChar, 200, projeto.Titulo);
            ParametrosSql.AdicionarTexto(comando, "@Descricao", SqlDbType.NVarChar, 1000, projeto.Descricao);
            ParametrosSql.AdicionarTexto(comando, "@Situacao", SqlDbType.VarChar, 20, projeto.Situacao);
        }

        public IReadOnlyList<ProjetoOpcao> ListarOpcoes()
        {
            const string sql = @"
SELECT ProjetoId, Titulo, Situacao
FROM dbo.Projeto
ORDER BY Titulo;";

            return ConexaoPortal.Executar(conexao =>
            {
                using (SqlCommand comando = new SqlCommand(sql, conexao))
                using (SqlDataReader leitor = comando.ExecuteReader())
                {
                    List<ProjetoOpcao> projetos = new List<ProjetoOpcao>();
                    while (leitor.Read())
                    {
                        projetos.Add(new ProjetoOpcao
                        {
                            Id = LeitorSql.Inteiro(leitor, "ProjetoId"),
                            Titulo = LeitorSql.Texto(leitor, "Titulo"),
                            Situacao = LeitorSql.Texto(leitor, "Situacao")
                        });
                    }

                    return projetos.AsReadOnly();
                }
            });
        }

        public bool Existe(ContextoBanco contexto, int projetoId)
        {
            const string sql = "SELECT COUNT(*) FROM dbo.Projeto WHERE ProjetoId = @ProjetoId;";

            using (SqlCommand comando = contexto.CriarComando(sql))
            {
                ParametrosSql.AdicionarInteiro(comando, "@ProjetoId", projetoId);
                return Convert.ToInt32(comando.ExecuteScalar(), CultureInfo.InvariantCulture) > 0;
            }
        }

        private static IReadOnlyList<Projeto> Consultar(
            string sql,
            Action<SqlCommand> adicionarParametros,
            IReadOnlyDictionary<int, Membro> membros)
        {
            return ConexaoPortal.Executar(conexao =>
            {
                using (SqlCommand comando = new SqlCommand(sql, conexao))
                {
                    if (adicionarParametros != null)
                    {
                        adicionarParametros(comando);
                    }

                    using (SqlDataReader leitor = comando.ExecuteReader())
                    {
                        List<Projeto> projetos = new List<Projeto>();

                        while (leitor.Read())
                        {
                            projetos.Add(Mapear(leitor, membros));
                        }

                        return projetos.AsReadOnly();
                    }
                }
            });
        }

        private static Projeto Mapear(SqlDataReader leitor, IReadOnlyDictionary<int, Membro> membros)
        {
            int coordenadorId = LeitorSql.Inteiro(leitor, "CoordenadorId");
            Membro membro;

            if (!membros.TryGetValue(coordenadorId, out membro))
            {
                throw new InvalidOperationException(
                    "O coordenador do projeto não está publicado.");
            }

            Pesquisador coordenador = membro as Pesquisador;
            if (coordenador == null)
            {
                throw new InvalidOperationException(
                    "O coordenador do projeto não é um pesquisador.");
            }

            return new Projeto(
                LeitorSql.Inteiro(leitor, "ProjetoId"),
                LeitorSql.Texto(leitor, "Titulo"),
                LeitorSql.Texto(leitor, "Descricao"),
                MapearSituacao(LeitorSql.Texto(leitor, "Situacao")),
                LeitorSql.DecimalNullavel(leitor, "TotalFinanciado"),
                coordenador);
        }

        private static SituacaoProjeto MapearSituacao(string situacao)
        {
            if (string.Equals(situacao, "EmAndamento", StringComparison.OrdinalIgnoreCase))
            {
                return SituacaoProjeto.EmAndamento;
            }

            if (string.Equals(situacao, "Concluido", StringComparison.OrdinalIgnoreCase))
            {
                return SituacaoProjeto.Concluido;
            }

            throw new InvalidOperationException("A situação do projeto é inválida.");
        }
    }
}
