using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using PortalGpfa.Web.Dominio;

namespace PortalGpfa.Web.Dados
{
    /// <summary>
    /// Leitura pública de membros. Somente perfis com Publicado = 1 são
    /// retornados, e cada membro é montado com seus cinco destaques.
    /// </summary>
    public sealed class MembroRepositorio
    {
        private const string SqlPublicados = @"
SELECT
    m.MembroId,
    m.TipoMembro,
    m.Nome,
    m.Formacao,
    m.Biografia,
    m.PretensoesPesquisa,
    m.FotoUrl,
    m.LattesUrl,
    m.OrcidUrl,
    m.ScholarUrl,
    e.Nivel AS EstudanteNivel,
    e.Situacao AS EstudanteSituacao,
    e.BolsistaIniciacaoCientifica AS EstudanteBolsista,
    p.PublicacaoId,
    p.Titulo AS PublicacaoTitulo,
    p.Veiculo AS PublicacaoVeiculo,
    p.Ano AS PublicacaoAno,
    p.LinkAcesso AS PublicacaoLink
FROM dbo.Membro AS m
LEFT JOIN dbo.Estudante AS e ON e.MembroId = m.MembroId
LEFT JOIN dbo.DestaquePublicacao AS d ON d.MembroId = m.MembroId
LEFT JOIN dbo.Publicacao AS p ON p.PublicacaoId = d.PublicacaoId
WHERE m.Publicado = 1";

        public IReadOnlyList<Membro> ListarPublicados()
        {
            return ConexaoPortal.Executar(conexao =>
            {
                using (SqlCommand comando = new SqlCommand(
                    SqlPublicados + @"
ORDER BY m.MembroId, p.Ano, p.Titulo;",
                    conexao))
                using (SqlDataReader leitor = comando.ExecuteReader())
                {
                    return LerMembros(leitor);
                }
            });
        }

        public Membro ObterPublicado(int membroId)
        {
            if (membroId <= 0)
            {
                return null;
            }

            return ConexaoPortal.Executar(conexao =>
            {
                using (SqlCommand comando = new SqlCommand(
                    SqlPublicados + @"
  AND m.MembroId = @MembroId
ORDER BY p.Ano, p.Titulo;",
                    conexao))
                {
                    ParametrosSql.AdicionarInteiro(comando, "@MembroId", membroId);

                    using (SqlDataReader leitor = comando.ExecuteReader())
                    {
                        IReadOnlyList<Membro> membros = LerMembros(leitor);
                        return membros.Count == 0 ? null : membros[0];
                    }
                }
            });
        }

        public IReadOnlyList<MembroManutencao> ListarParaManutencao()
        {
            const string sql = @"
SELECT
    m.MembroId,
    m.TipoMembro,
    m.Nome,
    m.Formacao,
    m.Biografia,
    m.PretensoesPesquisa,
    m.FotoUrl,
    m.LattesUrl,
    m.OrcidUrl,
    m.ScholarUrl,
    m.Publicado,
    e.Nivel AS EstudanteNivel,
    e.Situacao AS EstudanteSituacao,
    e.BolsistaIniciacaoCientifica AS EstudanteBolsista,
    (SELECT COUNT(*) FROM dbo.DestaquePublicacao AS d WHERE d.MembroId = m.MembroId) AS QuantidadeDestaques
FROM dbo.Membro AS m
LEFT JOIN dbo.Estudante AS e ON e.MembroId = m.MembroId
ORDER BY m.Nome;";

            return ConexaoPortal.Executar(conexao =>
            {
                using (SqlCommand comando = new SqlCommand(sql, conexao))
                using (SqlDataReader leitor = comando.ExecuteReader())
                {
                    List<MembroManutencao> membros = new List<MembroManutencao>();
                    while (leitor.Read())
                    {
                        membros.Add(MapearManutencao(leitor));
                    }

                    return membros.AsReadOnly();
                }
            });
        }

        public MembroManutencao ObterParaManutencao(int membroId)
        {
            if (membroId <= 0)
            {
                return null;
            }

            const string sql = @"
SELECT
    m.MembroId,
    m.TipoMembro,
    m.Nome,
    m.Formacao,
    m.Biografia,
    m.PretensoesPesquisa,
    m.FotoUrl,
    m.LattesUrl,
    m.OrcidUrl,
    m.ScholarUrl,
    m.Publicado,
    e.Nivel AS EstudanteNivel,
    e.Situacao AS EstudanteSituacao,
    e.BolsistaIniciacaoCientifica AS EstudanteBolsista,
    (SELECT COUNT(*) FROM dbo.DestaquePublicacao AS d WHERE d.MembroId = m.MembroId) AS QuantidadeDestaques
FROM dbo.Membro AS m
LEFT JOIN dbo.Estudante AS e ON e.MembroId = m.MembroId
WHERE m.MembroId = @MembroId;";

            return ConexaoPortal.Executar(conexao =>
            {
                using (SqlCommand comando = new SqlCommand(sql, conexao))
                {
                    ParametrosSql.AdicionarInteiro(comando, "@MembroId", membroId);

                    using (SqlDataReader leitor = comando.ExecuteReader())
                    {
                        return leitor.Read() ? MapearManutencao(leitor) : null;
                    }
                }
            });
        }

        public IReadOnlyList<MembroOpcao> ListarOpcoes()
        {
            const string sql = @"
SELECT MembroId, Nome, TipoMembro, Publicado
FROM dbo.Membro
ORDER BY Nome;";

            return ListarOpcoes(sql);
        }

        public IReadOnlyList<MembroOpcao> ListarPesquisadoresPublicados()
        {
            const string sql = @"
SELECT MembroId, Nome, TipoMembro, Publicado
FROM dbo.Membro
WHERE TipoMembro = 'P' AND Publicado = 1
ORDER BY Nome;";

            return ListarOpcoes(sql);
        }

        public IReadOnlyList<MembroOpcao> ListarEstudantes()
        {
            const string sql = @"
SELECT MembroId, Nome, TipoMembro, Publicado
FROM dbo.Membro
WHERE TipoMembro = 'E'
ORDER BY Nome;";

            return ListarOpcoes(sql);
        }

        public IReadOnlyList<MembroRelatorio> ListarPublicadosParaRelatorio()
        {
            const string sql = @"
SELECT
    m.MembroId,
    m.Nome,
    m.TipoMembro,
    m.Publicado,
    e.Nivel AS EstudanteNivel,
    e.Situacao AS EstudanteSituacao,
    (SELECT COUNT(*) FROM dbo.DestaquePublicacao AS d WHERE d.MembroId = m.MembroId) AS QuantidadeDestaques
FROM dbo.Membro AS m
LEFT JOIN dbo.Estudante AS e ON e.MembroId = m.MembroId
WHERE m.Publicado = 1
ORDER BY m.Nome;";

            return ConexaoPortal.Executar(conexao =>
            {
                using (SqlCommand comando = new SqlCommand(sql, conexao))
                using (SqlDataReader leitor = comando.ExecuteReader())
                {
                    List<MembroRelatorio> membros = new List<MembroRelatorio>();
                    while (leitor.Read())
                    {
                        membros.Add(MapearRelatorio(leitor));
                    }

                    return membros.AsReadOnly();
                }
            });
        }

        public MembroRelatorio ObterPublicadoParaRelatorio(int membroId)
        {
            if (membroId <= 0)
            {
                return null;
            }

            const string sql = @"
SELECT
    m.MembroId,
    m.Nome,
    m.TipoMembro,
    m.Publicado,
    e.Nivel AS EstudanteNivel,
    e.Situacao AS EstudanteSituacao,
    (SELECT COUNT(*) FROM dbo.DestaquePublicacao AS d WHERE d.MembroId = m.MembroId) AS QuantidadeDestaques
FROM dbo.Membro AS m
LEFT JOIN dbo.Estudante AS e ON e.MembroId = m.MembroId
WHERE m.Publicado = 1 AND m.MembroId = @MembroId;";

            return ConexaoPortal.Executar(conexao =>
            {
                using (SqlCommand comando = new SqlCommand(sql, conexao))
                {
                    ParametrosSql.AdicionarInteiro(comando, "@MembroId", membroId);
                    using (SqlDataReader leitor = comando.ExecuteReader())
                    {
                        return leitor.Read() ? MapearRelatorio(leitor) : null;
                    }
                }
            });
        }

        public int Inserir(ContextoBanco contexto, MembroManutencao membro)
        {
            if (contexto == null)
            {
                throw new ArgumentNullException(nameof(contexto));
            }

            if (membro == null)
            {
                throw new ArgumentNullException(nameof(membro));
            }

            const string sql = @"
INSERT dbo.Membro
(
    TipoMembro, Nome, Formacao, Biografia, PretensoesPesquisa,
    FotoUrl, LattesUrl, OrcidUrl, ScholarUrl, Publicado
)
VALUES
(
    @TipoMembro, @Nome, @Formacao, @Biografia, @PretensoesPesquisa,
    @FotoUrl, @LattesUrl, @OrcidUrl, @ScholarUrl, @Publicado
);
SELECT CAST(SCOPE_IDENTITY() AS INT);";

            using (SqlCommand comando = contexto.CriarComando(sql))
            {
                AdicionarCamposMembro(comando, membro);
                return Convert.ToInt32(comando.ExecuteScalar(), CultureInfo.InvariantCulture);
            }
        }

        public void Atualizar(ContextoBanco contexto, MembroManutencao membro)
        {
            if (contexto == null)
            {
                throw new ArgumentNullException(nameof(contexto));
            }

            if (membro == null)
            {
                throw new ArgumentNullException(nameof(membro));
            }

            const string sql = @"
UPDATE dbo.Membro
SET Nome = @Nome,
    Formacao = @Formacao,
    Biografia = @Biografia,
    PretensoesPesquisa = @PretensoesPesquisa,
    FotoUrl = @FotoUrl,
    LattesUrl = @LattesUrl,
    OrcidUrl = @OrcidUrl,
    ScholarUrl = @ScholarUrl,
    Publicado = @Publicado
WHERE MembroId = @MembroId;";

            using (SqlCommand comando = contexto.CriarComando(sql))
            {
                AdicionarCamposMembro(comando, membro);
                ParametrosSql.AdicionarInteiro(comando, "@MembroId", membro.Id);
                comando.ExecuteNonQuery();
            }
        }

        public void InserirPesquisador(ContextoBanco contexto, int membroId)
        {
            const string sql = @"
INSERT dbo.Pesquisador (MembroId, TipoMembro)
VALUES (@MembroId, 'P');";

            using (SqlCommand comando = contexto.CriarComando(sql))
            {
                ParametrosSql.AdicionarInteiro(comando, "@MembroId", membroId);
                comando.ExecuteNonQuery();
            }
        }

        public void InserirEstudante(
            ContextoBanco contexto,
            int membroId,
            string nivel,
            string situacao,
            bool bolsista)
        {
            const string sql = @"
INSERT dbo.Estudante
(
    MembroId, TipoMembro, Nivel, Situacao, BolsistaIniciacaoCientifica, EmExclusao
)
VALUES
(
    @MembroId, 'E', @Nivel, @Situacao, @Bolsista, 0
);";

            using (SqlCommand comando = contexto.CriarComando(sql))
            {
                ParametrosSql.AdicionarInteiro(comando, "@MembroId", membroId);
                ParametrosSql.AdicionarTexto(comando, "@Nivel", SqlDbType.VarChar, 20, nivel);
                ParametrosSql.AdicionarTexto(comando, "@Situacao", SqlDbType.VarChar, 20, situacao);
                ParametrosSql.AdicionarBit(comando, "@Bolsista", bolsista);
                comando.ExecuteNonQuery();
            }
        }

        public void AtualizarEstudante(
            ContextoBanco contexto,
            int membroId,
            string nivel,
            string situacao,
            bool bolsista)
        {
            const string sql = @"
UPDATE dbo.Estudante
SET Nivel = @Nivel,
    Situacao = @Situacao,
    BolsistaIniciacaoCientifica = @Bolsista
WHERE MembroId = @MembroId;";

            using (SqlCommand comando = contexto.CriarComando(sql))
            {
                ParametrosSql.AdicionarInteiro(comando, "@MembroId", membroId);
                ParametrosSql.AdicionarTexto(comando, "@Nivel", SqlDbType.VarChar, 20, nivel);
                ParametrosSql.AdicionarTexto(comando, "@Situacao", SqlDbType.VarChar, 20, situacao);
                ParametrosSql.AdicionarBit(comando, "@Bolsista", bolsista);
                comando.ExecuteNonQuery();
            }
        }

        public void AtualizarPublicado(ContextoBanco contexto, int membroId, bool publicado)
        {
            const string sql = @"
UPDATE dbo.Membro
SET Publicado = @Publicado
WHERE MembroId = @MembroId;";

            using (SqlCommand comando = contexto.CriarComando(sql))
            {
                ParametrosSql.AdicionarInteiro(comando, "@MembroId", membroId);
                ParametrosSql.AdicionarBit(comando, "@Publicado", publicado);
                comando.ExecuteNonQuery();
            }
        }

        public string ObterTipo(ContextoBanco contexto, int membroId)
        {
            const string sql = "SELECT TipoMembro FROM dbo.Membro WHERE MembroId = @MembroId;";

            using (SqlCommand comando = contexto.CriarComando(sql))
            {
                ParametrosSql.AdicionarInteiro(comando, "@MembroId", membroId);
                object valor = comando.ExecuteScalar();
                return valor == null || valor == DBNull.Value
                    ? null
                    : Convert.ToString(valor, CultureInfo.InvariantCulture).Trim();
            }
        }

        public bool EstaPublicado(ContextoBanco contexto, int membroId)
        {
            const string sql = "SELECT Publicado FROM dbo.Membro WHERE MembroId = @MembroId;";

            using (SqlCommand comando = contexto.CriarComando(sql))
            {
                ParametrosSql.AdicionarInteiro(comando, "@MembroId", membroId);
                object valor = comando.ExecuteScalar();
                return valor != null && valor != DBNull.Value && Convert.ToBoolean(valor, CultureInfo.InvariantCulture);
            }
        }

        public string ObterSituacaoEstudante(ContextoBanco contexto, int membroId)
        {
            const string sql = "SELECT Situacao FROM dbo.Estudante WHERE MembroId = @MembroId;";

            using (SqlCommand comando = contexto.CriarComando(sql))
            {
                ParametrosSql.AdicionarInteiro(comando, "@MembroId", membroId);
                object valor = comando.ExecuteScalar();
                return valor == null || valor == DBNull.Value ? null : Convert.ToString(valor, CultureInfo.InvariantCulture);
            }
        }

        public string ObterNome(ContextoBanco contexto, int membroId)
        {
            const string sql = "SELECT Nome FROM dbo.Membro WHERE MembroId = @MembroId;";

            using (SqlCommand comando = contexto.CriarComando(sql))
            {
                ParametrosSql.AdicionarInteiro(comando, "@MembroId", membroId);
                object valor = comando.ExecuteScalar();
                return valor == null || valor == DBNull.Value
                    ? null
                    : Convert.ToString(valor, CultureInfo.InvariantCulture);
            }
        }

        public bool PesquisadorPublicado(ContextoBanco contexto, int membroId)
        {
            const string sql = @"
SELECT COUNT(*)
FROM dbo.Pesquisador AS p
INNER JOIN dbo.Membro AS m ON m.MembroId = p.MembroId
WHERE p.MembroId = @MembroId AND m.Publicado = 1;";

            using (SqlCommand comando = contexto.CriarComando(sql))
            {
                ParametrosSql.AdicionarInteiro(comando, "@MembroId", membroId);
                return Convert.ToInt32(comando.ExecuteScalar(), CultureInfo.InvariantCulture) > 0;
            }
        }

        public ReferenciasMembro ObterReferencias(ContextoBanco contexto, int membroId)
        {
            const string sql = @"
SELECT
    (SELECT COUNT(*) FROM dbo.Projeto WHERE CoordenadorId = @MembroId) AS ProjetosCoordenados,
    (SELECT COUNT(*) FROM dbo.ParticipacaoProjeto WHERE PesquisadorId = @MembroId) AS ParticipacoesEmProjetos,
    (SELECT COUNT(*) FROM dbo.Orientacao WHERE OrientadorId = @MembroId) AS Orientacoes,
    (SELECT COUNT(*) FROM dbo.Coorientacao WHERE PesquisadorId = @MembroId) AS CoorientacoesInternas,
    (SELECT COUNT(*) FROM dbo.PublicacaoAutor WHERE MembroId = @MembroId) AS Autorias,
    (SELECT COUNT(*) FROM dbo.DestaquePublicacao WHERE MembroId = @MembroId) AS Destaques;";

            using (SqlCommand comando = contexto.CriarComando(sql))
            {
                ParametrosSql.AdicionarInteiro(comando, "@MembroId", membroId);

                using (SqlDataReader leitor = comando.ExecuteReader())
                {
                    leitor.Read();
                    return new ReferenciasMembro
                    {
                        ProjetosCoordenados = LeitorSql.Inteiro(leitor, "ProjetosCoordenados"),
                        ParticipacoesEmProjetos = LeitorSql.Inteiro(leitor, "ParticipacoesEmProjetos"),
                        Orientacoes = LeitorSql.Inteiro(leitor, "Orientacoes"),
                        CoorientacoesInternas = LeitorSql.Inteiro(leitor, "CoorientacoesInternas"),
                        Autorias = LeitorSql.Inteiro(leitor, "Autorias"),
                        Destaques = LeitorSql.Inteiro(leitor, "Destaques")
                    };
                }
            }
        }

        public void DefinirEmExclusao(ContextoBanco contexto, int estudanteId, bool emExclusao)
        {
            const string sql = @"
UPDATE dbo.Estudante
SET EmExclusao = @EmExclusao
WHERE MembroId = @MembroId;";

            using (SqlCommand comando = contexto.CriarComando(sql))
            {
                ParametrosSql.AdicionarInteiro(comando, "@MembroId", estudanteId);
                ParametrosSql.AdicionarBit(comando, "@EmExclusao", emExclusao);
                comando.ExecuteNonQuery();
            }
        }

        public void Excluir(ContextoBanco contexto, int membroId)
        {
            const string sql = "DELETE FROM dbo.Membro WHERE MembroId = @MembroId;";

            using (SqlCommand comando = contexto.CriarComando(sql))
            {
                ParametrosSql.AdicionarInteiro(comando, "@MembroId", membroId);
                comando.ExecuteNonQuery();
            }
        }

        public int ContarDestaques(ContextoBanco contexto, int membroId)
        {
            const string sql = "SELECT COUNT(*) FROM dbo.DestaquePublicacao WHERE MembroId = @MembroId;";

            using (SqlCommand comando = contexto.CriarComando(sql))
            {
                ParametrosSql.AdicionarInteiro(comando, "@MembroId", membroId);
                return Convert.ToInt32(comando.ExecuteScalar(), CultureInfo.InvariantCulture);
            }
        }

        private static IReadOnlyList<MembroOpcao> ListarOpcoes(string sql)
        {
            return ConexaoPortal.Executar(conexao =>
            {
                using (SqlCommand comando = new SqlCommand(sql, conexao))
                using (SqlDataReader leitor = comando.ExecuteReader())
                {
                    List<MembroOpcao> opcoes = new List<MembroOpcao>();
                    while (leitor.Read())
                    {
                        opcoes.Add(new MembroOpcao
                        {
                            Id = LeitorSql.Inteiro(leitor, "MembroId"),
                            Nome = LeitorSql.Texto(leitor, "Nome"),
                            Tipo = (LeitorSql.Texto(leitor, "TipoMembro") ?? string.Empty).Trim(),
                            Publicado = LeitorSql.Bit(leitor, "Publicado")
                        });
                    }

                    return opcoes.AsReadOnly();
                }
            });
        }

        private static MembroManutencao MapearManutencao(SqlDataReader leitor)
        {
            return new MembroManutencao
            {
                Id = LeitorSql.Inteiro(leitor, "MembroId"),
                Tipo = (LeitorSql.Texto(leitor, "TipoMembro") ?? string.Empty).Trim(),
                Nome = LeitorSql.Texto(leitor, "Nome"),
                Formacao = LeitorSql.Texto(leitor, "Formacao"),
                Biografia = LeitorSql.Texto(leitor, "Biografia"),
                PretensoesPesquisa = LeitorSql.Texto(leitor, "PretensoesPesquisa"),
                FotoUrl = LeitorSql.Texto(leitor, "FotoUrl"),
                LattesUrl = LeitorSql.Texto(leitor, "LattesUrl"),
                OrcidUrl = LeitorSql.Texto(leitor, "OrcidUrl"),
                ScholarUrl = LeitorSql.Texto(leitor, "ScholarUrl"),
                Publicado = LeitorSql.Bit(leitor, "Publicado"),
                Nivel = LeitorSql.Texto(leitor, "EstudanteNivel"),
                Situacao = LeitorSql.Texto(leitor, "EstudanteSituacao"),
                BolsistaIniciacaoCientifica = LeitorSql.BitOuFalso(leitor, "EstudanteBolsista"),
                QuantidadeDestaques = LeitorSql.Inteiro(leitor, "QuantidadeDestaques")
            };
        }

        private static MembroRelatorio MapearRelatorio(SqlDataReader leitor)
        {
            return new MembroRelatorio
            {
                Id = LeitorSql.Inteiro(leitor, "MembroId"),
                Nome = LeitorSql.Texto(leitor, "Nome"),
                Tipo = (LeitorSql.Texto(leitor, "TipoMembro") ?? string.Empty).Trim(),
                Publicado = LeitorSql.Bit(leitor, "Publicado"),
                Nivel = LeitorSql.Texto(leitor, "EstudanteNivel"),
                Situacao = LeitorSql.Texto(leitor, "EstudanteSituacao"),
                QuantidadeDestaques = LeitorSql.Inteiro(leitor, "QuantidadeDestaques")
            };
        }

        private static void AdicionarCamposMembro(SqlCommand comando, MembroManutencao membro)
        {
            ParametrosSql.AdicionarTexto(comando, "@TipoMembro", SqlDbType.Char, 1, membro.Tipo);
            ParametrosSql.AdicionarTexto(comando, "@Nome", SqlDbType.NVarChar, 150, membro.Nome);
            ParametrosSql.AdicionarTexto(comando, "@Formacao", SqlDbType.NVarChar, 200, membro.Formacao);
            ParametrosSql.AdicionarTexto(comando, "@Biografia", SqlDbType.NVarChar, 1000, membro.Biografia);
            ParametrosSql.AdicionarTexto(comando, "@PretensoesPesquisa", SqlDbType.NVarChar, 1000, membro.PretensoesPesquisa);
            ParametrosSql.AdicionarTexto(comando, "@FotoUrl", SqlDbType.NVarChar, 300, membro.FotoUrl);
            ParametrosSql.AdicionarTexto(comando, "@LattesUrl", SqlDbType.NVarChar, 300, membro.LattesUrl);
            ParametrosSql.AdicionarTexto(comando, "@OrcidUrl", SqlDbType.NVarChar, 300, membro.OrcidUrl);
            ParametrosSql.AdicionarTexto(comando, "@ScholarUrl", SqlDbType.NVarChar, 300, membro.ScholarUrl);
            ParametrosSql.AdicionarBit(comando, "@Publicado", membro.Publicado);
        }

        private static IReadOnlyList<Membro> LerMembros(SqlDataReader leitor)
        {
            Dictionary<int, MembroEmLeitura> encontrados = new Dictionary<int, MembroEmLeitura>();
            List<int> ordem = new List<int>();

            while (leitor.Read())
            {
                int membroId = LeitorSql.Inteiro(leitor, "MembroId");
                MembroEmLeitura item;

                if (!encontrados.TryGetValue(membroId, out item))
                {
                    item = new MembroEmLeitura
                    {
                        Id = membroId,
                        Tipo = LeitorSql.Texto(leitor, "TipoMembro"),
                        Nome = LeitorSql.Texto(leitor, "Nome"),
                        Formacao = LeitorSql.Texto(leitor, "Formacao"),
                        Biografia = LeitorSql.Texto(leitor, "Biografia"),
                        PretensoesPesquisa = LeitorSql.Texto(leitor, "PretensoesPesquisa"),
                        FotoUrl = LeitorSql.Texto(leitor, "FotoUrl"),
                        LattesUrl = LeitorSql.Texto(leitor, "LattesUrl"),
                        OrcidUrl = LeitorSql.Texto(leitor, "OrcidUrl"),
                        ScholarUrl = LeitorSql.Texto(leitor, "ScholarUrl"),
                        Nivel = LeitorSql.Texto(leitor, "EstudanteNivel"),
                        Situacao = LeitorSql.Texto(leitor, "EstudanteSituacao"),
                        Bolsista = LeitorSql.BitOuFalso(leitor, "EstudanteBolsista")
                    };

                    encontrados.Add(membroId, item);
                    ordem.Add(membroId);
                }

                if (!leitor.IsDBNull(leitor.GetOrdinal("PublicacaoId")))
                {
                    item.Artigos.Add(new Artigo(
                        LeitorSql.Texto(leitor, "PublicacaoTitulo"),
                        LeitorSql.Texto(leitor, "PublicacaoVeiculo"),
                        LeitorSql.Inteiro(leitor, "PublicacaoAno"),
                        LeitorSql.Texto(leitor, "PublicacaoLink")));
                }
            }

            List<Membro> membros = new List<Membro>(ordem.Count);
            foreach (int membroId in ordem)
            {
                membros.Add(Construir(encontrados[membroId]));
            }

            return membros.AsReadOnly();
        }

        private static Membro Construir(MembroEmLeitura item)
        {
            if (item.Artigos.Count != 5)
            {
                throw new InvalidOperationException(
                    "O membro publicado não possui exatamente cinco destaques.");
            }

            List<Artigo> artigos = item.Artigos
                .OrderBy(a => a.Ano)
                .ThenBy(a => a.Titulo, StringComparer.Ordinal)
                .ToList();

            string tipo = (item.Tipo ?? string.Empty).Trim();

            switch (tipo)
            {
                case "P":
                    return new Pesquisador(
                        item.Id,
                        item.Nome,
                        item.Formacao,
                        item.Biografia,
                        item.FotoUrl,
                        item.LattesUrl,
                        item.OrcidUrl,
                        item.ScholarUrl,
                        item.PretensoesPesquisa,
                        artigos);

                case "E":
                    NivelEstudante nivel;
                    if (!Enum.TryParse(item.Nivel, false, out nivel) ||
                        !Enum.IsDefined(typeof(NivelEstudante), nivel))
                    {
                        throw new InvalidOperationException("O nível do estudante é inválido.");
                    }

                    SituacaoEstudante situacao;
                    if (!Enum.TryParse(item.Situacao, false, out situacao) ||
                        !Enum.IsDefined(typeof(SituacaoEstudante), situacao))
                    {
                        throw new InvalidOperationException("A situação do estudante é inválida.");
                    }

                    return new Estudante(
                        item.Id,
                        item.Nome,
                        item.Formacao,
                        item.Biografia,
                        item.FotoUrl,
                        item.LattesUrl,
                        item.OrcidUrl,
                        item.ScholarUrl,
                        item.PretensoesPesquisa,
                        nivel,
                        situacao,
                        item.Bolsista,
                        artigos);

                case "T":
                    return new Tecnico(
                        item.Id,
                        item.Nome,
                        item.Formacao,
                        item.Biografia,
                        item.FotoUrl,
                        item.LattesUrl,
                        item.OrcidUrl,
                        item.ScholarUrl,
                        item.PretensoesPesquisa,
                        artigos);

                default:
                    throw new InvalidOperationException("O tipo do membro é inválido.");
            }
        }

        private sealed class MembroEmLeitura
        {
            public int Id;
            public string Tipo;
            public string Nome;
            public string Formacao;
            public string Biografia;
            public string PretensoesPesquisa;
            public string FotoUrl;
            public string LattesUrl;
            public string OrcidUrl;
            public string ScholarUrl;
            public string Nivel;
            public string Situacao;
            public bool Bolsista;
            public List<Artigo> Artigos = new List<Artigo>();
        }
    }
}
