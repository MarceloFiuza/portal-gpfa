using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using PortalGpfa.Web.Dominio;

namespace PortalGpfa.Web.Dados
{
    /// <summary>
    /// Publicações, autoria e destaques. As operações de escrita recebem o
    /// contexto transacional do serviço e nunca confirmam a transação.
    /// </summary>
    public sealed class PublicacaoRepositorio
    {
        public IReadOnlyList<PublicacaoManutencao> ListarParaManutencao()
        {
            const string sql = @"
SELECT
    p.PublicacaoId,
    p.Titulo,
    p.Veiculo,
    p.Ano,
    p.LinkAcesso,
    (SELECT COUNT(*) FROM dbo.DestaquePublicacao AS d WHERE d.PublicacaoId = p.PublicacaoId) AS QuantidadeDestaques
FROM dbo.Publicacao AS p
ORDER BY p.Ano DESC, p.Titulo;";

            return ConexaoPortal.Executar(conexao =>
            {
                List<PublicacaoManutencao> publicacoes = new List<PublicacaoManutencao>();

                using (SqlCommand comando = new SqlCommand(sql, conexao))
                using (SqlDataReader leitor = comando.ExecuteReader())
                {
                    while (leitor.Read())
                    {
                        publicacoes.Add(MapearPublicacao(leitor));
                    }
                }

                CarregarAutores(conexao, null, publicacoes);
                return publicacoes.AsReadOnly();
            });
        }

        public PublicacaoManutencao ObterParaManutencao(int publicacaoId)
        {
            if (publicacaoId <= 0)
            {
                return null;
            }

            const string sql = @"
SELECT
    p.PublicacaoId,
    p.Titulo,
    p.Veiculo,
    p.Ano,
    p.LinkAcesso,
    (SELECT COUNT(*) FROM dbo.DestaquePublicacao AS d WHERE d.PublicacaoId = p.PublicacaoId) AS QuantidadeDestaques
FROM dbo.Publicacao AS p
WHERE p.PublicacaoId = @PublicacaoId;";

            return ConexaoPortal.Executar(conexao =>
            {
                PublicacaoManutencao publicacao = null;

                using (SqlCommand comando = new SqlCommand(sql, conexao))
                {
                    ParametrosSql.AdicionarInteiro(comando, "@PublicacaoId", publicacaoId);
                    using (SqlDataReader leitor = comando.ExecuteReader())
                    {
                        if (leitor.Read())
                        {
                            publicacao = MapearPublicacao(leitor);
                        }
                    }
                }

                if (publicacao == null)
                {
                    return null;
                }

                List<PublicacaoManutencao> lista = new List<PublicacaoManutencao> { publicacao };
                CarregarAutores(conexao, publicacaoId, lista);
                return publicacao;
            });
        }

        public IReadOnlyList<PublicacaoManutencao> ListarDoMembro(int membroId)
        {
            if (membroId <= 0)
            {
                return new List<PublicacaoManutencao>().AsReadOnly();
            }

            const string sql = @"
SELECT
    p.PublicacaoId,
    p.Titulo,
    p.Veiculo,
    p.Ano,
    p.LinkAcesso,
    (SELECT COUNT(*) FROM dbo.DestaquePublicacao AS d WHERE d.PublicacaoId = p.PublicacaoId) AS QuantidadeDestaques,
    CAST(CASE
        WHEN EXISTS
        (
            SELECT 1
            FROM dbo.DestaquePublicacao AS d2
            WHERE d2.PublicacaoId = p.PublicacaoId AND d2.MembroId = @MembroId
        ) THEN 1 ELSE 0
    END AS BIT) AS DestacadaPeloMembro
FROM dbo.Publicacao AS p
INNER JOIN dbo.PublicacaoAutor AS pa ON pa.PublicacaoId = p.PublicacaoId
WHERE pa.MembroId = @MembroId
ORDER BY p.Ano DESC, p.Titulo;";

            return ConexaoPortal.Executar(conexao =>
            {
                List<PublicacaoManutencao> publicacoes = new List<PublicacaoManutencao>();

                using (SqlCommand comando = new SqlCommand(sql, conexao))
                {
                    ParametrosSql.AdicionarInteiro(comando, "@MembroId", membroId);
                    using (SqlDataReader leitor = comando.ExecuteReader())
                    {
                        while (leitor.Read())
                        {
                            PublicacaoManutencao publicacao = MapearPublicacao(leitor);
                            publicacao.DestacadaPeloMembro = LeitorSql.Bit(leitor, "DestacadaPeloMembro");
                            publicacoes.Add(publicacao);
                        }
                    }
                }

                CarregarAutores(conexao, null, publicacoes);
                return publicacoes.AsReadOnly();
            });
        }

        public IReadOnlyList<DestaqueRelatorio> ListarDestaquesPublicados(int membroId)
        {
            if (membroId <= 0)
            {
                return new List<DestaqueRelatorio>().AsReadOnly();
            }

            const string sql = @"
SELECT p.PublicacaoId, p.Titulo, p.Veiculo, p.Ano, p.LinkAcesso
FROM dbo.Membro AS m
INNER JOIN dbo.DestaquePublicacao AS d ON d.MembroId = m.MembroId
INNER JOIN dbo.Publicacao AS p ON p.PublicacaoId = d.PublicacaoId
WHERE m.MembroId = @MembroId AND m.Publicado = 1
ORDER BY p.Ano DESC, p.Titulo;";

            return ConexaoPortal.Executar(conexao =>
            {
                using (SqlCommand comando = new SqlCommand(sql, conexao))
                {
                    ParametrosSql.AdicionarInteiro(comando, "@MembroId", membroId);

                    using (SqlDataReader leitor = comando.ExecuteReader())
                    {
                        List<DestaqueRelatorio> destaques = new List<DestaqueRelatorio>();
                        while (leitor.Read())
                        {
                            destaques.Add(new DestaqueRelatorio
                            {
                                PublicacaoId = LeitorSql.Inteiro(leitor, "PublicacaoId"),
                                Titulo = LeitorSql.Texto(leitor, "Titulo"),
                                Veiculo = LeitorSql.Texto(leitor, "Veiculo"),
                                Ano = LeitorSql.Inteiro(leitor, "Ano"),
                                LinkAcesso = LeitorSql.Texto(leitor, "LinkAcesso")
                            });
                        }

                        return destaques.AsReadOnly();
                    }
                }
            });
        }

        public int Inserir(ContextoBanco contexto, PublicacaoManutencao publicacao)
        {
            const string sql = @"
INSERT dbo.Publicacao (Titulo, Veiculo, Ano, LinkAcesso)
VALUES (@Titulo, @Veiculo, @Ano, @LinkAcesso);
SELECT CAST(SCOPE_IDENTITY() AS INT);";

            using (SqlCommand comando = contexto.CriarComando(sql))
            {
                AdicionarCamposPublicacao(comando, publicacao);
                return Convert.ToInt32(comando.ExecuteScalar(), CultureInfo.InvariantCulture);
            }
        }

        public void Atualizar(ContextoBanco contexto, PublicacaoManutencao publicacao)
        {
            const string sql = @"
UPDATE dbo.Publicacao
SET Titulo = @Titulo,
    Veiculo = @Veiculo,
    Ano = @Ano,
    LinkAcesso = @LinkAcesso
WHERE PublicacaoId = @PublicacaoId;";

            using (SqlCommand comando = contexto.CriarComando(sql))
            {
                AdicionarCamposPublicacao(comando, publicacao);
                ParametrosSql.AdicionarInteiro(comando, "@PublicacaoId", publicacao.Id);
                comando.ExecuteNonQuery();
            }
        }

        public void SincronizarAutores(
            ContextoBanco contexto,
            int publicacaoId,
            IList<int> autorIds)
        {
            if (autorIds == null || autorIds.Count == 0)
            {
                throw new ArgumentException("A publicação deve ter ao menos um autor.", nameof(autorIds));
            }

            HashSet<int> novos = new HashSet<int>(autorIds);
            HashSet<int> atuais = new HashSet<int>(ListarAutorIds(contexto, publicacaoId));

            foreach (int autorId in novos)
            {
                if (!atuais.Contains(autorId))
                {
                    InserirAutor(contexto, publicacaoId, autorId);
                }
            }

            foreach (int autorId in atuais)
            {
                if (!novos.Contains(autorId))
                {
                    ExcluirAutor(contexto, publicacaoId, autorId);
                }
            }
        }

        public bool AutorTemDestaque(
            ContextoBanco contexto,
            int publicacaoId,
            int membroId)
        {
            const string sql = @"
SELECT COUNT(*)
FROM dbo.DestaquePublicacao
WHERE PublicacaoId = @PublicacaoId AND MembroId = @MembroId;";

            using (SqlCommand comando = contexto.CriarComando(sql))
            {
                ParametrosSql.AdicionarInteiro(comando, "@PublicacaoId", publicacaoId);
                ParametrosSql.AdicionarInteiro(comando, "@MembroId", membroId);
                return Convert.ToInt32(comando.ExecuteScalar(), CultureInfo.InvariantCulture) > 0;
            }
        }

        public bool MembroEhAutor(
            ContextoBanco contexto,
            int publicacaoId,
            int membroId)
        {
            const string sql = @"
SELECT COUNT(*)
FROM dbo.PublicacaoAutor
WHERE PublicacaoId = @PublicacaoId AND MembroId = @MembroId;";

            using (SqlCommand comando = contexto.CriarComando(sql))
            {
                ParametrosSql.AdicionarInteiro(comando, "@PublicacaoId", publicacaoId);
                ParametrosSql.AdicionarInteiro(comando, "@MembroId", membroId);
                return Convert.ToInt32(comando.ExecuteScalar(), CultureInfo.InvariantCulture) > 0;
            }
        }

        public bool Existe(ContextoBanco contexto, int publicacaoId)
        {
            const string sql = "SELECT COUNT(*) FROM dbo.Publicacao WHERE PublicacaoId = @PublicacaoId;";

            using (SqlCommand comando = contexto.CriarComando(sql))
            {
                ParametrosSql.AdicionarInteiro(comando, "@PublicacaoId", publicacaoId);
                return Convert.ToInt32(comando.ExecuteScalar(), CultureInfo.InvariantCulture) > 0;
            }
        }

        public int ContarDestaques(ContextoBanco contexto, int publicacaoId)
        {
            const string sql = "SELECT COUNT(*) FROM dbo.DestaquePublicacao WHERE PublicacaoId = @PublicacaoId;";

            using (SqlCommand comando = contexto.CriarComando(sql))
            {
                ParametrosSql.AdicionarInteiro(comando, "@PublicacaoId", publicacaoId);
                return Convert.ToInt32(comando.ExecuteScalar(), CultureInfo.InvariantCulture);
            }
        }

        public void Excluir(ContextoBanco contexto, int publicacaoId)
        {
            using (SqlCommand comandoAutores = contexto.CriarComando(
                "DELETE FROM dbo.PublicacaoAutor WHERE PublicacaoId = @PublicacaoId;"))
            {
                ParametrosSql.AdicionarInteiro(comandoAutores, "@PublicacaoId", publicacaoId);
                comandoAutores.ExecuteNonQuery();
            }

            using (SqlCommand comando = contexto.CriarComando(
                "DELETE FROM dbo.Publicacao WHERE PublicacaoId = @PublicacaoId;"))
            {
                ParametrosSql.AdicionarInteiro(comando, "@PublicacaoId", publicacaoId);
                comando.ExecuteNonQuery();
            }
        }

        public void LimparDestaques(ContextoBanco contexto, int membroId)
        {
            using (SqlCommand comandoDespublicar = contexto.CriarComando(
                "UPDATE dbo.Membro SET Publicado = 0 WHERE MembroId = @MembroId;"))
            {
                ParametrosSql.AdicionarInteiro(comandoDespublicar, "@MembroId", membroId);
                comandoDespublicar.ExecuteNonQuery();
            }

            using (SqlCommand comandoExcluir = contexto.CriarComando(
                "DELETE FROM dbo.DestaquePublicacao WHERE MembroId = @MembroId;"))
            {
                ParametrosSql.AdicionarInteiro(comandoExcluir, "@MembroId", membroId);
                comandoExcluir.ExecuteNonQuery();
            }
        }

        public void SubstituirDestaques(
            ContextoBanco contexto,
            int membroId,
            IList<int> publicacaoIds,
            bool publicar)
        {
            using (SqlCommand comandoDespublicar = contexto.CriarComando(
                "UPDATE dbo.Membro SET Publicado = 0 WHERE MembroId = @MembroId;"))
            {
                ParametrosSql.AdicionarInteiro(comandoDespublicar, "@MembroId", membroId);
                comandoDespublicar.ExecuteNonQuery();
            }

            using (SqlCommand comandoExcluir = contexto.CriarComando(
                "DELETE FROM dbo.DestaquePublicacao WHERE MembroId = @MembroId;"))
            {
                ParametrosSql.AdicionarInteiro(comandoExcluir, "@MembroId", membroId);
                comandoExcluir.ExecuteNonQuery();
            }

            foreach (int publicacaoId in publicacaoIds)
            {
                using (SqlCommand comando = contexto.CriarComando(@"
INSERT dbo.DestaquePublicacao (MembroId, PublicacaoId)
VALUES (@MembroId, @PublicacaoId);"))
                {
                    ParametrosSql.AdicionarInteiro(comando, "@MembroId", membroId);
                    ParametrosSql.AdicionarInteiro(comando, "@PublicacaoId", publicacaoId);
                    comando.ExecuteNonQuery();
                }
            }

            if (publicar)
            {
                using (SqlCommand comandoPublicar = contexto.CriarComando(
                    "UPDATE dbo.Membro SET Publicado = 1 WHERE MembroId = @MembroId;"))
                {
                    ParametrosSql.AdicionarInteiro(comandoPublicar, "@MembroId", membroId);
                    comandoPublicar.ExecuteNonQuery();
                }
            }
        }

        private static PublicacaoManutencao MapearPublicacao(SqlDataReader leitor)
        {
            return new PublicacaoManutencao
            {
                Id = LeitorSql.Inteiro(leitor, "PublicacaoId"),
                Titulo = LeitorSql.Texto(leitor, "Titulo"),
                Veiculo = LeitorSql.Texto(leitor, "Veiculo"),
                Ano = LeitorSql.Inteiro(leitor, "Ano"),
                LinkAcesso = LeitorSql.Texto(leitor, "LinkAcesso"),
                QuantidadeDestaques = LeitorSql.Inteiro(leitor, "QuantidadeDestaques")
            };
        }

        private static void CarregarAutores(
            SqlConnection conexao,
            int? publicacaoId,
            IList<PublicacaoManutencao> publicacoes)
        {
            string sql = @"
SELECT pa.PublicacaoId, pa.MembroId, m.Nome
FROM dbo.PublicacaoAutor AS pa
INNER JOIN dbo.Membro AS m ON m.MembroId = pa.MembroId";

            if (publicacaoId.HasValue)
            {
                sql += " WHERE pa.PublicacaoId = @PublicacaoId";
            }

            sql += " ORDER BY m.Nome;";

            Dictionary<int, PublicacaoManutencao> mapa = new Dictionary<int, PublicacaoManutencao>();
            foreach (PublicacaoManutencao publicacao in publicacoes)
            {
                mapa[publicacao.Id] = publicacao;
            }

            using (SqlCommand comando = new SqlCommand(sql, conexao))
            {
                if (publicacaoId.HasValue)
                {
                    ParametrosSql.AdicionarInteiro(comando, "@PublicacaoId", publicacaoId.Value);
                }

                using (SqlDataReader leitor = comando.ExecuteReader())
                {
                    while (leitor.Read())
                    {
                        int id = LeitorSql.Inteiro(leitor, "PublicacaoId");
                        PublicacaoManutencao publicacao;

                        if (!mapa.TryGetValue(id, out publicacao))
                        {
                            continue;
                        }

                        publicacao.AutorIds.Add(LeitorSql.Inteiro(leitor, "MembroId"));
                        publicacao.Autores.Add(LeitorSql.Texto(leitor, "Nome"));
                    }
                }
            }
        }

        public IReadOnlyList<int> ListarAutorIds(ContextoBanco contexto, int publicacaoId)
        {
            const string sql = "SELECT MembroId FROM dbo.PublicacaoAutor WHERE PublicacaoId = @PublicacaoId;";
            List<int> ids = new List<int>();

            using (SqlCommand comando = contexto.CriarComando(sql))
            {
                ParametrosSql.AdicionarInteiro(comando, "@PublicacaoId", publicacaoId);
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

        private static void InserirAutor(ContextoBanco contexto, int publicacaoId, int membroId)
        {
            const string sql = @"
INSERT dbo.PublicacaoAutor (PublicacaoId, MembroId)
VALUES (@PublicacaoId, @MembroId);";

            using (SqlCommand comando = contexto.CriarComando(sql))
            {
                ParametrosSql.AdicionarInteiro(comando, "@PublicacaoId", publicacaoId);
                ParametrosSql.AdicionarInteiro(comando, "@MembroId", membroId);
                comando.ExecuteNonQuery();
            }
        }

        private static void ExcluirAutor(ContextoBanco contexto, int publicacaoId, int membroId)
        {
            const string sql = @"
DELETE FROM dbo.PublicacaoAutor
WHERE PublicacaoId = @PublicacaoId AND MembroId = @MembroId;";

            using (SqlCommand comando = contexto.CriarComando(sql))
            {
                ParametrosSql.AdicionarInteiro(comando, "@PublicacaoId", publicacaoId);
                ParametrosSql.AdicionarInteiro(comando, "@MembroId", membroId);
                comando.ExecuteNonQuery();
            }
        }

        private static void AdicionarCamposPublicacao(
            SqlCommand comando,
            PublicacaoManutencao publicacao)
        {
            ParametrosSql.AdicionarTexto(comando, "@Titulo", SqlDbType.NVarChar, 300, publicacao.Titulo);
            ParametrosSql.AdicionarTexto(comando, "@Veiculo", SqlDbType.NVarChar, 200, publicacao.Veiculo);
            ParametrosSql.AdicionarInteiroCurto(comando, "@Ano", publicacao.Ano);
            ParametrosSql.AdicionarTexto(comando, "@LinkAcesso", SqlDbType.NVarChar, 400, publicacao.LinkAcesso);
        }
    }
}
