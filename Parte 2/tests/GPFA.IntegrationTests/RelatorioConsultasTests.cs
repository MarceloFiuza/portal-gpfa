using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using PortalGpfa.Web.Aplicacao;
using PortalGpfa.Web.Dominio;

namespace GPFA.IntegrationTests
{
    [TestClass]
    public sealed class RelatorioConsultasTests
    {
        private readonly List<int> _projetosCriados = new List<int>();
        private readonly List<int> _membrosCriados = new List<int>();

        [TestCleanup]
        public void LimparDados()
        {
            foreach (int projetoId in _projetosCriados)
            {
                TestBanco.LimparProjeto(projetoId);
            }

            foreach (int membroId in _membrosCriados)
            {
                TestBanco.LimparMembro(membroId);
            }

            _projetosCriados.Clear();
            _membrosCriados.Clear();
        }

        [TestMethod]
        public void RelatorioFinanciamento_ProjetoSemFinanciamento_ApareceComAusencia()
        {
            ProjetoServico servico = new ProjetoServico();
            int projetoId = CriarProjeto(
                servico,
                "Projeto B7 sem financiamento " + Guid.NewGuid().ToString("N"),
                "EmAndamento",
                new int[0],
                new int[0]);

            RelatorioConsultas consultas = new RelatorioConsultas();
            ProjetoManutencao projeto = consultas.ListarProjetos(string.Empty)
                .First(p => p.Id == projetoId);

            Assert.IsFalse(projeto.TotalFinanciado.HasValue);
            Assert.AreEqual(0, projeto.QuantidadeFinanciamentos);
        }

        [TestMethod]
        public void RelatorioFinanciamento_VariosRegistros_ComCentavosETotais()
        {
            ProjetoServico servico = new ProjetoServico();
            int projetoId = CriarProjeto(
                servico,
                "Projeto B7 financiamento " + Guid.NewGuid().ToString("N"),
                "EmAndamento",
                new int[0],
                new int[0]);

            int primeiro = servico.SalvarFinanciamento(new FinanciamentoEntrada
            {
                ProjetoId = projetoId,
                Fonte = "Fonte B7",
                ValorTexto = "1.234,56"
            });
            int segundo = servico.SalvarFinanciamento(new FinanciamentoEntrada
            {
                ProjetoId = projetoId,
                Fonte = "Fonte B7",
                ValorTexto = "1.234,56"
            });

            RelatorioConsultas consultas = new RelatorioConsultas();
            ProjetoManutencao projeto = consultas.ListarProjetos(string.Empty)
                .First(p => p.Id == projetoId);

            Assert.AreEqual(2, projeto.QuantidadeFinanciamentos);
            Assert.AreEqual(2469.12m, projeto.TotalFinanciado.Value);

            servico.SalvarFinanciamento(new FinanciamentoEntrada
            {
                Id = primeiro,
                ProjetoId = projetoId,
                Fonte = "Fonte B7 editada",
                ValorTexto = "2.000,10"
            });
            projeto = consultas.ListarProjetos(string.Empty).First(p => p.Id == projetoId);
            Assert.AreEqual(3234.66m, projeto.TotalFinanciado.Value);

            servico.ExcluirFinanciamento(projetoId, segundo);
            projeto = consultas.ListarProjetos(string.Empty).First(p => p.Id == projetoId);
            Assert.AreEqual(2000.10m, projeto.TotalFinanciado.Value);

            servico.ExcluirFinanciamento(projetoId, primeiro);
            projeto = consultas.ListarProjetos(string.Empty).First(p => p.Id == projetoId);
            Assert.IsFalse(projeto.TotalFinanciado.HasValue);
        }

        [TestMethod]
        public void RelatorioFinanciamento_TotalGeralETotalFiltrado_SemDuplicarEquipe()
        {
            RelatorioConsultas consultas = new RelatorioConsultas();
            decimal? totalGeralAntes = consultas.TotalGeral();
            decimal? totalEmAndamentoAntes = consultas.TotalPorSituacao("EmAndamento");
            decimal? totalConcluidoAntes = consultas.TotalPorSituacao("Concluido");

            ProjetoServico servico = new ProjetoServico();
            int emAndamento = CriarProjeto(
                servico,
                "Projeto B7 em andamento " + Guid.NewGuid().ToString("N"),
                "EmAndamento",
                new[] { 2, 3 },
                new[] { 4 });
            int concluido = CriarProjeto(
                servico,
                "Projeto B7 concluído " + Guid.NewGuid().ToString("N"),
                "Concluido",
                new int[0],
                new int[0]);

            servico.SalvarFinanciamento(new FinanciamentoEntrada
            {
                ProjetoId = emAndamento,
                Fonte = "Fonte B7 em andamento",
                ValorTexto = "100,00"
            });
            servico.SalvarFinanciamento(new FinanciamentoEntrada
            {
                ProjetoId = concluido,
                Fonte = "Fonte B7 concluído",
                ValorTexto = "200,00"
            });

            decimal? totalGeralDepois = consultas.TotalGeral();
            decimal? totalEmAndamentoDepois = consultas.TotalPorSituacao("EmAndamento");
            decimal? totalConcluidoDepois = consultas.TotalPorSituacao("Concluido");

            Assert.AreEqual((totalGeralAntes ?? 0m) + 300m, totalGeralDepois ?? 0m);
            Assert.AreEqual((totalEmAndamentoAntes ?? 0m) + 100m, totalEmAndamentoDepois ?? 0m);
            Assert.AreEqual((totalConcluidoAntes ?? 0m) + 200m, totalConcluidoDepois ?? 0m);
            Assert.AreEqual(totalGeralDepois, consultas.TotalPorSituacao(string.Empty));

            List<int> concluidos = consultas.ListarProjetos("Concluido")
                .Select(p => p.Id)
                .ToList();
            CollectionAssert.Contains(concluidos, concluido);
            Assert.IsFalse(concluidos.Contains(emAndamento));

            ProjetoManutencao projetoEmAndamento = consultas.ListarProjetos(string.Empty)
                .First(p => p.Id == emAndamento);
            Assert.AreEqual(100.00m, projetoEmAndamento.TotalFinanciado.Value);
            Assert.AreEqual(1, projetoEmAndamento.QuantidadeFinanciamentos);
        }

        [TestMethod]
        public void RelatorioVerbaPesquisador_Seed_CoordenacaoAtual()
        {
            RelatorioConsultas consultas = new RelatorioConsultas();
            IReadOnlyList<VerbaPesquisadorRelatorio> pesquisadores =
                consultas.ListarVerbaPesquisadores(string.Empty);

            VerbaPesquisadorRelatorio ana = pesquisadores.Single(p => p.Id == 1);
            VerbaPesquisadorRelatorio bruno = pesquisadores.Single(p => p.Id == 2);
            VerbaPesquisadorRelatorio carla = pesquisadores.Single(p => p.Id == 3);

            Assert.AreEqual(120000.00m, ana.TotalFinanciado.Value);
            Assert.AreEqual(1, ana.QuantidadeProjetosCoordenados);
            Assert.AreEqual(1, ana.QuantidadeProjetosComFinanciamento);

            Assert.AreEqual(85000.00m, bruno.TotalFinanciado.Value);
            Assert.AreEqual(1, bruno.QuantidadeProjetosCoordenados);
            Assert.AreEqual(1, bruno.QuantidadeProjetosComFinanciamento);

            Assert.IsNull(carla.TotalFinanciado);
            Assert.AreEqual(1, carla.QuantidadeProjetosCoordenados);
            Assert.AreEqual(0, carla.QuantidadeProjetosComFinanciamento);

            Assert.AreEqual(205000.00m, pesquisadores.Sum(p => p.TotalFinanciado ?? 0m));
            Assert.AreEqual(205000.00m, consultas.TotalVerbaPesquisadores(string.Empty).Value);
            Assert.AreEqual(205000.00m, consultas.TotalGeral().Value);

            IReadOnlyList<VerbaPesquisadorRelatorio> concluidos =
                consultas.ListarVerbaPesquisadores("Concluido");
            Assert.AreEqual(1, concluidos.Single(p => p.Id == 3).QuantidadeProjetosCoordenados);
            Assert.AreEqual(0m, concluidos.Sum(p => p.TotalFinanciado ?? 0m));
            Assert.AreEqual(0m, consultas.TotalVerbaPesquisadores("Concluido") ?? 0m);
        }

        [TestMethod]
        public void RelatorioVerbaPesquisador_SemProjetos_IncluiPreparacao()
        {
            MembroServico membroServico = new MembroServico();
            int pesquisadorId = CriarPesquisadorEmPreparacao(membroServico);

            RelatorioConsultas consultas = new RelatorioConsultas();
            VerbaPesquisadorRelatorio pesquisador = consultas
                .ListarVerbaPesquisadores(string.Empty)
                .Single(p => p.Id == pesquisadorId);

            Assert.IsFalse(pesquisador.Publicado);
            Assert.AreEqual(0, pesquisador.QuantidadeProjetosCoordenados);
            Assert.AreEqual(0, pesquisador.QuantidadeProjetosComFinanciamento);
            Assert.IsNull(pesquisador.TotalFinanciado);
            Assert.AreEqual(0, pesquisador.Projetos.Count);
        }

        [TestMethod]
        public void RelatorioVerbaPesquisador_ProjetoSemFinanciamento_MantemTotalNulo()
        {
            RelatorioConsultas consultas = new RelatorioConsultas();
            VerbaPesquisadorRelatorio carla = consultas
                .ListarVerbaPesquisadores(string.Empty)
                .Single(p => p.Id == 3);

            Assert.AreEqual(1, carla.QuantidadeProjetosCoordenados);
            Assert.AreEqual(0, carla.QuantidadeProjetosComFinanciamento);
            Assert.IsNull(carla.TotalFinanciado);
        }

        [TestMethod]
        public void RelatorioVerbaPesquisador_VariosProjetosConcluidosECentavos()
        {
            ProjetoServico servico = new ProjetoServico();
            int emAndamento = CriarProjeto(
                servico,
                "Projeto B7 verba em andamento " + Guid.NewGuid().ToString("N"),
                "EmAndamento",
                new int[0],
                new int[0]);
            int concluido = CriarProjeto(
                servico,
                "Projeto B7 verba concluído " + Guid.NewGuid().ToString("N"),
                "Concluido",
                new int[0],
                new int[0]);

            servico.SalvarFinanciamento(new FinanciamentoEntrada
            {
                ProjetoId = emAndamento,
                Fonte = "Fonte B7 verba 1",
                ValorTexto = "1.234,56"
            });
            servico.SalvarFinanciamento(new FinanciamentoEntrada
            {
                ProjetoId = concluido,
                Fonte = "Fonte B7 verba 2",
                ValorTexto = "10,01"
            });

            RelatorioConsultas consultas = new RelatorioConsultas();
            VerbaPesquisadorRelatorio ana = consultas
                .ListarVerbaPesquisadores(string.Empty)
                .Single(p => p.Id == 1);

            Assert.AreEqual(3, ana.QuantidadeProjetosCoordenados);
            Assert.AreEqual(3, ana.QuantidadeProjetosComFinanciamento);
            Assert.AreEqual(121244.57m, ana.TotalFinanciado.Value);
            Assert.AreEqual(3, ana.Projetos.Count);
            Assert.IsTrue(ana.Projetos.Any(p => p.Id == concluido && p.Situacao == "Concluido"));

            IReadOnlyList<VerbaPesquisadorRelatorio> todos =
                consultas.ListarVerbaPesquisadores(string.Empty);
            Assert.AreEqual(
                consultas.TotalGeral() ?? 0m,
                todos.Sum(p => p.TotalFinanciado ?? 0m));

            IReadOnlyList<VerbaPesquisadorRelatorio> concluidos =
                consultas.ListarVerbaPesquisadores("Concluido");
            Assert.AreEqual(10.01m, concluidos.Sum(p => p.TotalFinanciado ?? 0m));
            Assert.AreEqual(10.01m, consultas.TotalVerbaPesquisadores("Concluido").Value);
        }

        [TestMethod]
        public void RelatorioVerbaPesquisador_ParticipanteNaoRecebeAtribuicao()
        {
            ProjetoServico servico = new ProjetoServico();
            int projetoId = CriarProjeto(
                servico,
                "Projeto B7 participação sem coordenação " + Guid.NewGuid().ToString("N"),
                "EmAndamento",
                new[] { 2 },
                new int[0],
                1);

            servico.SalvarFinanciamento(new FinanciamentoEntrada
            {
                ProjetoId = projetoId,
                Fonte = "Fonte B7 participante",
                ValorTexto = "50,00"
            });

            RelatorioConsultas consultas = new RelatorioConsultas();
            VerbaPesquisadorRelatorio bruno = consultas
                .ListarVerbaPesquisadores(string.Empty)
                .Single(p => p.Id == 2);

            Assert.AreEqual(85000.00m, bruno.TotalFinanciado.Value);
            Assert.AreEqual(1, bruno.QuantidadeProjetosCoordenados);
            Assert.IsFalse(bruno.Projetos.Any(p => p.Id == projetoId));
        }

        [TestMethod]
        public void RelatorioVerbaPesquisador_TransferenciaDeCoordenacao_AtualizaTotais()
        {
            ProjetoServico servico = new ProjetoServico();
            string titulo = "Projeto B7 transferência de coordenação " + Guid.NewGuid().ToString("N");
            int projetoId = CriarProjeto(
                servico,
                titulo,
                "EmAndamento",
                new int[0],
                new int[0],
                1);

            servico.SalvarFinanciamento(new FinanciamentoEntrada
            {
                ProjetoId = projetoId,
                Fonte = "Fonte B7 transferência",
                ValorTexto = "500,00"
            });

            RelatorioConsultas consultas = new RelatorioConsultas();
            VerbaPesquisadorRelatorio anaAntes = consultas
                .ListarVerbaPesquisadores(string.Empty)
                .Single(p => p.Id == 1);
            VerbaPesquisadorRelatorio brunoAntes = consultas
                .ListarVerbaPesquisadores(string.Empty)
                .Single(p => p.Id == 2);

            Assert.AreEqual(120500.00m, anaAntes.TotalFinanciado.Value);
            Assert.AreEqual(85000.00m, brunoAntes.TotalFinanciado.Value);

            servico.Atualizar(new ProjetoEntrada
            {
                Id = projetoId,
                Titulo = titulo,
                Descricao = "Projeto fictício criado pelos testes de verba por pesquisador.",
                Situacao = "EmAndamento",
                CoordenadorId = 2,
                ParticipanteIds = new List<int>(),
                EstudanteIds = new List<int>()
            });

            VerbaPesquisadorRelatorio anaDepois = consultas
                .ListarVerbaPesquisadores(string.Empty)
                .Single(p => p.Id == 1);
            VerbaPesquisadorRelatorio brunoDepois = consultas
                .ListarVerbaPesquisadores(string.Empty)
                .Single(p => p.Id == 2);

            Assert.AreEqual(120000.00m, anaDepois.TotalFinanciado.Value);
            Assert.AreEqual(85500.00m, brunoDepois.TotalFinanciado.Value);
            Assert.IsFalse(anaDepois.Projetos.Any(p => p.Id == projetoId));
            Assert.IsTrue(brunoDepois.Projetos.Any(p => p.Id == projetoId));
        }

        [TestMethod]
        public void RelatorioDestaques_MembroPublicado_RetornaCinco()
        {
            RelatorioConsultas consultas = new RelatorioConsultas();

            List<MembroRelatorio> membros = consultas.ListarMembrosPublicados().ToList();
            Assert.IsTrue(membros.Any(m => m.Id == 1));

            ResultadoDestaquesRelatorio resultado = consultas.ObterDestaques(1);
            Assert.IsTrue(resultado.Encontrado);
            Assert.IsFalse(resultado.Inconsistente);
            Assert.IsNotNull(resultado.Membro);
            Assert.AreEqual(5, resultado.Destaques.Count);

            foreach (DestaqueRelatorio destaque in resultado.Destaques)
            {
                Assert.IsFalse(string.IsNullOrWhiteSpace(destaque.Titulo));
                Assert.IsFalse(string.IsNullOrWhiteSpace(destaque.Veiculo));
                Assert.IsTrue(destaque.Ano > 0);
                Assert.IsFalse(string.IsNullOrWhiteSpace(destaque.LinkAcesso));
            }
        }

        [TestMethod]
        public void RelatorioDestaques_MembroEmPreparacao_NaoEhExposto()
        {
            MembroServico servico = new MembroServico();
            int membroId = CriarMembroEmPreparacao(servico);

            RelatorioConsultas consultas = new RelatorioConsultas();
            Assert.IsFalse(consultas.ListarMembrosPublicados().Any(m => m.Id == membroId));

            ResultadoDestaquesRelatorio resultado = consultas.ObterDestaques(membroId);
            Assert.IsFalse(resultado.Encontrado);
        }

        private int CriarProjeto(
            ProjetoServico servico,
            string titulo,
            string situacao,
            IEnumerable<int> participantes,
            IEnumerable<int> estudantes,
            int coordenadorId = 1)
        {
            int projetoId = servico.Criar(new ProjetoEntrada
            {
                Titulo = titulo,
                Descricao = "Projeto fictício criado pelos testes de relatórios do B7.",
                Situacao = situacao,
                CoordenadorId = coordenadorId,
                ParticipanteIds = new List<int>(participantes),
                EstudanteIds = new List<int>(estudantes)
            });

            _projetosCriados.Add(projetoId);
            return projetoId;
        }

        private int CriarPesquisadorEmPreparacao(MembroServico servico)
        {
            int membroId = servico.Criar(new MembroEntrada
            {
                Tipo = "P",
                Nome = "Pesquisador B7 " + Guid.NewGuid().ToString("N"),
                Formacao = "Formação fictícia B7",
                Biografia = "Biografia fictícia para teste de verba por pesquisador.",
                PretensoesPesquisa = "Pesquisa fictícia para teste de relatório.",
                FotoUrl = "~/Conteudo/Imagens/teste-b7.svg",
                LattesUrl = "https://example.org/lattes/b7",
                OrcidUrl = "https://example.org/orcid/b7",
                ScholarUrl = "https://example.org/scholar/b7"
            });

            _membrosCriados.Add(membroId);
            return membroId;
        }

        private int CriarMembroEmPreparacao(MembroServico servico)
        {
            int membroId = servico.Criar(new MembroEntrada
            {
                Tipo = "T",
                Nome = "Técnico B7 " + Guid.NewGuid().ToString("N"),
                Formacao = "Formação fictícia B7",
                Biografia = "Biografia fictícia para teste de relatório.",
                PretensoesPesquisa = "Apoio técnico fictício.",
                FotoUrl = "~/Conteudo/Imagens/teste-b7.svg",
                LattesUrl = "https://example.org/lattes/b7",
                OrcidUrl = "https://example.org/orcid/b7",
                ScholarUrl = "https://example.org/scholar/b7"
            });

            _membrosCriados.Add(membroId);
            return membroId;
        }
    }
}
