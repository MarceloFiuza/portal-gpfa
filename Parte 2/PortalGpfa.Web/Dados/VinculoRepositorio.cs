using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using PortalGpfa.Web.Dominio;

namespace PortalGpfa.Web.Dados
{
    /// <summary>
    /// Consultas públicas das relações acadêmicas. Somente pessoas e vínculos
    /// publicados aparecem; coorientadores externos são mantidos pelo nome.
    /// </summary>
    public sealed class VinculoRepositorio
    {
        public IReadOnlyList<Pesquisador> ListarPesquisadoresDoProjeto(
            int projetoId,
            IReadOnlyDictionary<int, Membro> membros)
        {
            const string sql = @"
SELECT vp.PesquisadorId
FROM dbo.vw_ProjetoPesquisadores AS vp
INNER JOIN dbo.vw_ProjetoTotal AS t ON t.ProjetoId = vp.ProjetoId
WHERE vp.ProjetoId = @ProjetoId
  AND vp.Papel = 'Participante'
  AND vp.PesquisadorPublicado = 1
  AND t.CoordenadorPublicado = 1
ORDER BY vp.PesquisadorNome;";

            IReadOnlyList<int> ids = ConsultarIds(
                sql,
                comando => ParametrosSql.AdicionarInteiro(comando, "@ProjetoId", projetoId));

            List<Pesquisador> pesquisadores = new List<Pesquisador>(ids.Count);
            foreach (int id in ids)
            {
                pesquisadores.Add(ObterPesquisador(id, membros));
            }

            return pesquisadores.AsReadOnly();
        }

        public IReadOnlyList<Estudante> ListarEstudantesDoProjeto(
            int projetoId,
            IReadOnlyDictionary<int, Membro> membros)
        {
            const string sql = @"
SELECT ep.EstudanteId
FROM dbo.vw_EstudanteProjeto AS ep
WHERE ep.ProjetoId = @ProjetoId
  AND ep.EstudantePublicado = 1
  AND ep.CoordenadorPublicado = 1
ORDER BY ep.EstudanteNome;";

            IReadOnlyList<int> ids = ConsultarIds(
                sql,
                comando => ParametrosSql.AdicionarInteiro(comando, "@ProjetoId", projetoId));

            List<Estudante> estudantes = new List<Estudante>(ids.Count);
            foreach (int id in ids)
            {
                estudantes.Add(ObterEstudante(id, membros));
            }

            return estudantes.AsReadOnly();
        }

        public IReadOnlyList<Estudante> ListarOrientandos(
            int pesquisadorId,
            bool atual,
            IReadOnlyDictionary<int, Membro> membros)
        {
            const string sql = @"
SELECT o.EstudanteId
FROM dbo.vw_Orientandos AS o
WHERE o.PesquisadorId = @PesquisadorId
  AND o.TipoVinculo = 'OrientacaoPrincipal'
  AND o.Atual = @Atual
  AND o.PesquisadorPublicado = 1
  AND o.EstudantePublicado = 1
ORDER BY o.EstudanteNome;";

            IReadOnlyList<int> ids = ConsultarIds(
                sql,
                comando =>
                {
                    ParametrosSql.AdicionarInteiro(comando, "@PesquisadorId", pesquisadorId);
                    ParametrosSql.AdicionarBit(comando, "@Atual", atual);
                });

            List<Estudante> estudantes = new List<Estudante>(ids.Count);
            foreach (int id in ids)
            {
                estudantes.Add(ObterEstudante(id, membros));
            }

            return estudantes.AsReadOnly();
        }

        public IReadOnlyList<VinculoOrientacao> ListarOrientacoesDoEstudante(
            int estudanteId,
            IReadOnlyDictionary<int, Membro> membros)
        {
            const string sql = @"
SELECT o.OrientadorId, o.Atual
FROM dbo.Orientacao AS o
INNER JOIN dbo.Membro AS pm ON pm.MembroId = o.OrientadorId AND pm.Publicado = 1
INNER JOIN dbo.Membro AS em ON em.MembroId = o.EstudanteId AND em.Publicado = 1
WHERE o.EstudanteId = @EstudanteId
ORDER BY o.Atual DESC, pm.Nome;";

            Estudante estudante = ObterEstudante(estudanteId, membros);

            return ConexaoPortal.Executar(conexao =>
            {
                using (SqlCommand comando = new SqlCommand(sql, conexao))
                {
                    ParametrosSql.AdicionarInteiro(comando, "@EstudanteId", estudanteId);

                    using (SqlDataReader leitor = comando.ExecuteReader())
                    {
                        List<VinculoOrientacao> orientacoes = new List<VinculoOrientacao>();

                        while (leitor.Read())
                        {
                            orientacoes.Add(new VinculoOrientacao(
                                ObterPesquisador(LeitorSql.Inteiro(leitor, "OrientadorId"), membros),
                                estudante,
                                LeitorSql.Bit(leitor, "Atual")));
                        }

                        return orientacoes.AsReadOnly();
                    }
                }
            });
        }

        public Pesquisador ObterOrientadorAtual(
            int estudanteId,
            IReadOnlyDictionary<int, Membro> membros)
        {
            IReadOnlyList<VinculoOrientacao> orientacoes =
                ListarOrientacoesDoEstudante(estudanteId, membros);

            foreach (VinculoOrientacao orientacao in orientacoes)
            {
                if (orientacao.Atual)
                {
                    return orientacao.Pesquisador;
                }
            }

            return null;
        }

        public IReadOnlyList<Coorientador> ListarCoorientadoresDoEstudante(
            int estudanteId,
            IReadOnlyDictionary<int, Membro> membros)
        {
            const string sql = @"
SELECT c.PesquisadorId, c.NomeExterno, pm.Nome AS PesquisadorNome
FROM dbo.Coorientacao AS c
INNER JOIN dbo.Membro AS em ON em.MembroId = c.EstudanteId AND em.Publicado = 1
LEFT JOIN dbo.Pesquisador AS p ON p.MembroId = c.PesquisadorId
LEFT JOIN dbo.Membro AS pm ON pm.MembroId = p.MembroId AND pm.Publicado = 1
WHERE c.EstudanteId = @EstudanteId
  AND (c.PesquisadorId IS NULL OR pm.MembroId IS NOT NULL)
ORDER BY COALESCE(pm.Nome, c.NomeExterno);";

            Estudante estudante = ObterEstudante(estudanteId, membros);

            return ConexaoPortal.Executar(conexao =>
            {
                using (SqlCommand comando = new SqlCommand(sql, conexao))
                {
                    ParametrosSql.AdicionarInteiro(comando, "@EstudanteId", estudanteId);

                    using (SqlDataReader leitor = comando.ExecuteReader())
                    {
                        List<Coorientador> coorientadores = new List<Coorientador>();

                        while (leitor.Read())
                        {
                            int? pesquisadorId = LeitorSql.InteiroNullavel(leitor, "PesquisadorId");

                            if (pesquisadorId.HasValue)
                            {
                                coorientadores.Add(Coorientador.Interno(
                                    estudante,
                                    ObterPesquisador(pesquisadorId.Value, membros)));
                            }
                            else
                            {
                                coorientadores.Add(Coorientador.Externo(
                                    estudante,
                                    LeitorSql.Texto(leitor, "NomeExterno")));
                            }
                        }

                        return coorientadores.AsReadOnly();
                    }
                }
            });
        }

        public IReadOnlyList<int> ListarIdsProjetosEstudante(int estudanteId)
        {
            const string sql = @"
SELECT ProjetoId
FROM dbo.EstudanteProjeto
WHERE EstudanteId = @EstudanteId
ORDER BY ProjetoId;";

            return ConsultarIds(
                sql,
                comando => ParametrosSql.AdicionarInteiro(comando, "@EstudanteId", estudanteId));
        }

        public IReadOnlyList<OrientacaoManutencao> ListarOrientacoesManutencao(int estudanteId)
        {
            const string sql = @"
SELECT o.OrientadorId, m.Nome, o.Atual
FROM dbo.Orientacao AS o
INNER JOIN dbo.Membro AS m ON m.MembroId = o.OrientadorId
WHERE o.EstudanteId = @EstudanteId
ORDER BY o.Atual DESC, m.Nome;";

            return ConexaoPortal.Executar(conexao =>
            {
                using (SqlCommand comando = new SqlCommand(sql, conexao))
                {
                    ParametrosSql.AdicionarInteiro(comando, "@EstudanteId", estudanteId);

                    using (SqlDataReader leitor = comando.ExecuteReader())
                    {
                        List<OrientacaoManutencao> orientacoes = new List<OrientacaoManutencao>();
                        while (leitor.Read())
                        {
                            orientacoes.Add(new OrientacaoManutencao
                            {
                                OrientadorId = LeitorSql.Inteiro(leitor, "OrientadorId"),
                                Nome = LeitorSql.Texto(leitor, "Nome"),
                                Atual = LeitorSql.Bit(leitor, "Atual")
                            });
                        }

                        return orientacoes.AsReadOnly();
                    }
                }
            });
        }

        public IReadOnlyList<CoorientadorManutencao> ListarCoorientadoresManutencao(int estudanteId)
        {
            const string sql = @"
SELECT c.PesquisadorId, c.NomeExterno, m.Nome AS PesquisadorNome
FROM dbo.Coorientacao AS c
LEFT JOIN dbo.Membro AS m ON m.MembroId = c.PesquisadorId
WHERE c.EstudanteId = @EstudanteId
ORDER BY COALESCE(m.Nome, c.NomeExterno);";

            return ConexaoPortal.Executar(conexao =>
            {
                using (SqlCommand comando = new SqlCommand(sql, conexao))
                {
                    ParametrosSql.AdicionarInteiro(comando, "@EstudanteId", estudanteId);

                    using (SqlDataReader leitor = comando.ExecuteReader())
                    {
                        List<CoorientadorManutencao> coorientadores = new List<CoorientadorManutencao>();
                        while (leitor.Read())
                        {
                            int? pesquisadorId = LeitorSql.InteiroNullavel(leitor, "PesquisadorId");
                            string nomeExterno = LeitorSql.Texto(leitor, "NomeExterno");

                            coorientadores.Add(new CoorientadorManutencao
                            {
                                PesquisadorId = pesquisadorId,
                                NomeExterno = nomeExterno,
                                Nome = pesquisadorId.HasValue
                                    ? LeitorSql.Texto(leitor, "PesquisadorNome")
                                    : nomeExterno
                            });
                        }

                        return coorientadores.AsReadOnly();
                    }
                }
            });
        }

        public IReadOnlyList<int> ListarIdsEstudantesProjeto(
            ContextoBanco contexto,
            int projetoId)
        {
            const string sql = @"
SELECT EstudanteId
FROM dbo.EstudanteProjeto
WHERE ProjetoId = @ProjetoId
ORDER BY EstudanteId;";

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

        public void InserirVinculoEstudanteProjeto(
            ContextoBanco contexto,
            int estudanteId,
            int projetoId)
        {
            InserirProjetoEstudante(contexto, estudanteId, projetoId);
        }

        public void ExcluirVinculoEstudanteProjeto(
            ContextoBanco contexto,
            int estudanteId,
            int projetoId)
        {
            ExcluirProjetoEstudante(contexto, estudanteId, projetoId);
        }

        public void SincronizarProjetosEstudante(
            ContextoBanco contexto,
            int estudanteId,
            IList<int> projetoIds)
        {
            if (contexto == null)
            {
                throw new ArgumentNullException(nameof(contexto));
            }

            if (projetoIds == null || projetoIds.Count == 0)
            {
                throw new ArgumentException("O estudante deve ter ao menos um projeto.", nameof(projetoIds));
            }

            HashSet<int> novos = new HashSet<int>(projetoIds);
            HashSet<int> atuais = new HashSet<int>(ObterIdsProjetos(contexto, estudanteId));

            foreach (int projetoId in novos)
            {
                if (!atuais.Contains(projetoId))
                {
                    InserirProjetoEstudante(contexto, estudanteId, projetoId);
                }
            }

            foreach (int projetoId in atuais)
            {
                if (!novos.Contains(projetoId))
                {
                    ExcluirProjetoEstudante(contexto, estudanteId, projetoId);
                }
            }
        }

        public void DefinirOrientacaoAtual(
            ContextoBanco contexto,
            int estudanteId,
            int orientadorId)
        {
            const string sql = @"
UPDATE dbo.Orientacao
SET Atual = 0
WHERE EstudanteId = @EstudanteId AND Atual = 1;

IF EXISTS
(
    SELECT 1
    FROM dbo.Orientacao
    WHERE EstudanteId = @EstudanteId AND OrientadorId = @OrientadorId
)
BEGIN
    UPDATE dbo.Orientacao
    SET Atual = 1
    WHERE EstudanteId = @EstudanteId AND OrientadorId = @OrientadorId;
END
ELSE
BEGIN
    INSERT dbo.Orientacao (EstudanteId, OrientadorId, Atual)
    VALUES (@EstudanteId, @OrientadorId, 1);
END;";

            using (SqlCommand comando = contexto.CriarComando(sql))
            {
                ParametrosSql.AdicionarInteiro(comando, "@EstudanteId", estudanteId);
                ParametrosSql.AdicionarInteiro(comando, "@OrientadorId", orientadorId);
                comando.ExecuteNonQuery();
            }
        }

        public void EncerrarOrientacaoAtual(ContextoBanco contexto, int estudanteId)
        {
            const string sql = @"
UPDATE dbo.Orientacao
SET Atual = 0
WHERE EstudanteId = @EstudanteId AND Atual = 1;";

            using (SqlCommand comando = contexto.CriarComando(sql))
            {
                ParametrosSql.AdicionarInteiro(comando, "@EstudanteId", estudanteId);
                comando.ExecuteNonQuery();
            }
        }

        public void AdicionarOrientacaoHistorica(
            ContextoBanco contexto,
            int estudanteId,
            int orientadorId)
        {
            const string sql = @"
IF EXISTS
(
    SELECT 1
    FROM dbo.Orientacao
    WHERE EstudanteId = @EstudanteId AND OrientadorId = @OrientadorId
)
BEGIN
    UPDATE dbo.Orientacao
    SET Atual = 0
    WHERE EstudanteId = @EstudanteId AND OrientadorId = @OrientadorId;
END
ELSE
BEGIN
    INSERT dbo.Orientacao (EstudanteId, OrientadorId, Atual)
    VALUES (@EstudanteId, @OrientadorId, 0);
END;";

            using (SqlCommand comando = contexto.CriarComando(sql))
            {
                ParametrosSql.AdicionarInteiro(comando, "@EstudanteId", estudanteId);
                ParametrosSql.AdicionarInteiro(comando, "@OrientadorId", orientadorId);
                comando.ExecuteNonQuery();
            }
        }

        public void SincronizarCoorientadores(
            ContextoBanco contexto,
            int estudanteId,
            IList<int> pesquisadorIds,
            IList<string> nomesExternos)
        {
            const string sqlExcluir = "DELETE FROM dbo.Coorientacao WHERE EstudanteId = @EstudanteId;";

            using (SqlCommand comando = contexto.CriarComando(sqlExcluir))
            {
                ParametrosSql.AdicionarInteiro(comando, "@EstudanteId", estudanteId);
                comando.ExecuteNonQuery();
            }

            if (pesquisadorIds != null)
            {
                foreach (int pesquisadorId in pesquisadorIds)
                {
                    InserirCoorientadorInterno(contexto, estudanteId, pesquisadorId);
                }
            }

            if (nomesExternos != null)
            {
                foreach (string nome in nomesExternos)
                {
                    InserirCoorientadorExterno(contexto, estudanteId, nome);
                }
            }
        }

        public void ExcluirRelacoesEstudante(ContextoBanco contexto, int estudanteId)
        {
            string[] comandos =
            {
                "DELETE FROM dbo.Coorientacao WHERE EstudanteId = @EstudanteId;",
                "DELETE FROM dbo.Orientacao WHERE EstudanteId = @EstudanteId;",
                "DELETE FROM dbo.EstudanteProjeto WHERE EstudanteId = @EstudanteId;"
            };

            foreach (string sql in comandos)
            {
                using (SqlCommand comando = contexto.CriarComando(sql))
                {
                    ParametrosSql.AdicionarInteiro(comando, "@EstudanteId", estudanteId);
                    comando.ExecuteNonQuery();
                }
            }
        }

        public int ContarProjetosEstudante(ContextoBanco contexto, int estudanteId)
        {
            return Contar(contexto, "SELECT COUNT(*) FROM dbo.EstudanteProjeto WHERE EstudanteId = @EstudanteId;", estudanteId);
        }

        public int ContarOrientacoesAtuais(ContextoBanco contexto, int estudanteId)
        {
            return Contar(contexto, "SELECT COUNT(*) FROM dbo.Orientacao WHERE EstudanteId = @EstudanteId AND Atual = 1;", estudanteId);
        }

        public int ContarOrientacoes(ContextoBanco contexto, int estudanteId)
        {
            return Contar(contexto, "SELECT COUNT(*) FROM dbo.Orientacao WHERE EstudanteId = @EstudanteId;", estudanteId);
        }

        private static int Contar(ContextoBanco contexto, string sql, int estudanteId)
        {
            using (SqlCommand comando = contexto.CriarComando(sql))
            {
                ParametrosSql.AdicionarInteiro(comando, "@EstudanteId", estudanteId);
                return Convert.ToInt32(comando.ExecuteScalar(), CultureInfo.InvariantCulture);
            }
        }

        private static HashSet<int> ObterIdsProjetos(ContextoBanco contexto, int estudanteId)
        {
            const string sql = "SELECT ProjetoId FROM dbo.EstudanteProjeto WHERE EstudanteId = @EstudanteId;";
            HashSet<int> ids = new HashSet<int>();

            using (SqlCommand comando = contexto.CriarComando(sql))
            {
                ParametrosSql.AdicionarInteiro(comando, "@EstudanteId", estudanteId);
                using (SqlDataReader leitor = comando.ExecuteReader())
                {
                    while (leitor.Read())
                    {
                        ids.Add(LeitorSql.Inteiro(leitor, 0));
                    }
                }
            }

            return ids;
        }

        private static void InserirProjetoEstudante(
            ContextoBanco contexto,
            int estudanteId,
            int projetoId)
        {
            const string sql = "INSERT dbo.EstudanteProjeto (EstudanteId, ProjetoId) VALUES (@EstudanteId, @ProjetoId);";

            using (SqlCommand comando = contexto.CriarComando(sql))
            {
                ParametrosSql.AdicionarInteiro(comando, "@EstudanteId", estudanteId);
                ParametrosSql.AdicionarInteiro(comando, "@ProjetoId", projetoId);
                comando.ExecuteNonQuery();
            }
        }

        private static void ExcluirProjetoEstudante(
            ContextoBanco contexto,
            int estudanteId,
            int projetoId)
        {
            const string sql = "DELETE FROM dbo.EstudanteProjeto WHERE EstudanteId = @EstudanteId AND ProjetoId = @ProjetoId;";

            using (SqlCommand comando = contexto.CriarComando(sql))
            {
                ParametrosSql.AdicionarInteiro(comando, "@EstudanteId", estudanteId);
                ParametrosSql.AdicionarInteiro(comando, "@ProjetoId", projetoId);
                comando.ExecuteNonQuery();
            }
        }

        private static void InserirCoorientadorInterno(
            ContextoBanco contexto,
            int estudanteId,
            int pesquisadorId)
        {
            const string sql = @"
INSERT dbo.Coorientacao (EstudanteId, PesquisadorId, NomeExterno)
VALUES (@EstudanteId, @PesquisadorId, NULL);";

            using (SqlCommand comando = contexto.CriarComando(sql))
            {
                ParametrosSql.AdicionarInteiro(comando, "@EstudanteId", estudanteId);
                ParametrosSql.AdicionarInteiro(comando, "@PesquisadorId", pesquisadorId);
                comando.ExecuteNonQuery();
            }
        }

        private static void InserirCoorientadorExterno(
            ContextoBanco contexto,
            int estudanteId,
            string nome)
        {
            const string sql = @"
INSERT dbo.Coorientacao (EstudanteId, PesquisadorId, NomeExterno)
VALUES (@EstudanteId, NULL, @NomeExterno);";

            using (SqlCommand comando = contexto.CriarComando(sql))
            {
                ParametrosSql.AdicionarInteiro(comando, "@EstudanteId", estudanteId);
                ParametrosSql.AdicionarTexto(comando, "@NomeExterno", SqlDbType.NVarChar, 200, nome);
                comando.ExecuteNonQuery();
            }
        }

        private static IReadOnlyList<int> ConsultarIds(
            string sql,
            Action<SqlCommand> adicionarParametros)
        {
            return ConexaoPortal.Executar(conexao =>
            {
                using (SqlCommand comando = new SqlCommand(sql, conexao))
                {
                    adicionarParametros(comando);

                    using (SqlDataReader leitor = comando.ExecuteReader())
                    {
                        List<int> ids = new List<int>();

                        while (leitor.Read())
                        {
                            ids.Add(LeitorSql.Inteiro(leitor, 0));
                        }

                        return ids.AsReadOnly();
                    }
                }
            });
        }

        private static Pesquisador ObterPesquisador(
            int pesquisadorId,
            IReadOnlyDictionary<int, Membro> membros)
        {
            Membro membro;
            if (!membros.TryGetValue(pesquisadorId, out membro))
            {
                throw new InvalidOperationException(
                    "O pesquisador relacionado não está publicado.");
            }

            Pesquisador pesquisador = membro as Pesquisador;
            if (pesquisador == null)
            {
                throw new InvalidOperationException(
                    "O membro relacionado não é um pesquisador.");
            }

            return pesquisador;
        }

        private static Estudante ObterEstudante(
            int estudanteId,
            IReadOnlyDictionary<int, Membro> membros)
        {
            Membro membro;
            if (!membros.TryGetValue(estudanteId, out membro))
            {
                throw new InvalidOperationException(
                    "O estudante relacionado não está publicado.");
            }

            Estudante estudante = membro as Estudante;
            if (estudante == null)
            {
                throw new InvalidOperationException(
                    "O membro relacionado não é um estudante.");
            }

            return estudante;
        }
    }
}
