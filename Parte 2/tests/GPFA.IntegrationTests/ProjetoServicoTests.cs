using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using PortalGpfa.Web.Aplicacao;
using PortalGpfa.Web.Dominio;

namespace GPFA.IntegrationTests
{
    [TestClass]
    public sealed class ProjetoServicoTests
    {
        private readonly List<int> _projetosCriados = new List<int>();

        [TestCleanup]
        public void LimparDados()
        {
            foreach (int projetoId in _projetosCriados)
            {
                TestBanco.LimparProjeto(projetoId);
            }

            _projetosCriados.Clear();
        }

        [TestMethod]
        public void CriarProjeto_ComCoordenadorParticipantesEEstudante()
        {
            ProjetoServico servico = new ProjetoServico();
            int projetoId = CriarProjeto(
                servico,
                "Projeto B6 " + Guid.NewGuid().ToString("N"),
                1,
                new[] { 2, 3 },
                new[] { 4 });

            ConsultasPortal consultas = new ConsultasPortal();
            Projeto projeto = consultas.BuscarProjeto(projetoId);

            Assert.IsNotNull(projeto);
            Assert.AreEqual(1, projeto.Coordenador.Id);

            List<int> participantes = consultas.PesquisadoresDoProjeto(projeto)
                .Select(p => p.Id)
                .ToList();
            CollectionAssert.AreEquivalent(new[] { 2, 3 }, participantes);

            List<int> estudantes = consultas.EstudantesDoProjeto(projeto)
                .Select(e => e.Id)
                .ToList();
            CollectionAssert.Contains(estudantes, 4);
        }

        [TestMethod]
        public void CriarProjeto_CoordenadorComoParticipante_EhBloqueado()
        {
            ProjetoServico servico = new ProjetoServico();
            ProjetoEntrada entrada = NovaEntrada(
                0,
                "Projeto B6 " + Guid.NewGuid().ToString("N"),
                1,
                new[] { 1 },
                new int[0],
                false,
                false);

            Assert.ThrowsException<RegraNegocioException>(() => servico.Criar(entrada));
        }

        [TestMethod]
        public void TrocarCoordenadorParaParticipante_ExigeRemocaoEIncluiAnterior()
        {
            ProjetoServico servico = new ProjetoServico();
            int projetoId = CriarProjeto(
                servico,
                "Projeto B6 " + Guid.NewGuid().ToString("N"),
                1,
                new[] { 2 },
                new int[0]);

            ProjetoEntrada entrada = NovaEntrada(
                projetoId,
                "Projeto B6 " + Guid.NewGuid().ToString("N"),
                2,
                new[] { 2 },
                new int[0],
                false,
                false);

            Assert.ThrowsException<RegraNegocioException>(() => servico.Atualizar(entrada));

            entrada.RemoverNovoCoordenadorDaParticipacao = true;
            entrada.IncluirCoordenadorAnteriorComoParticipante = true;
            servico.Atualizar(entrada);

            ConsultasPortal consultas = new ConsultasPortal();
            Projeto projeto = consultas.BuscarProjeto(projetoId);
            Assert.IsNotNull(projeto);
            Assert.AreEqual(2, projeto.Coordenador.Id);

            List<int> participantes = consultas.PesquisadoresDoProjeto(projeto)
                .Select(p => p.Id)
                .ToList();
            CollectionAssert.Contains(participantes, 1);
            Assert.IsFalse(participantes.Contains(2));
        }

        [TestMethod]
        public void ExcluirProjetoComParticipante_EhBloqueado()
        {
            ProjetoServico servico = new ProjetoServico();
            int projetoId = CriarProjeto(
                servico,
                "Projeto B6 " + Guid.NewGuid().ToString("N"),
                1,
                new[] { 2 },
                new int[0]);

            Assert.ThrowsException<RegraNegocioException>(() => servico.Excluir(projetoId));
            Assert.AreEqual(1, TestBanco.ContarParticipantes(projetoId));
        }

        [TestMethod]
        public void ExcluirProjetoComEstudante_EhBloqueado()
        {
            ProjetoServico servico = new ProjetoServico();
            int projetoId = CriarProjeto(
                servico,
                "Projeto B6 " + Guid.NewGuid().ToString("N"),
                1,
                new int[0],
                new[] { 4 });

            Assert.ThrowsException<RegraNegocioException>(() => servico.Excluir(projetoId));
            Assert.AreEqual(1, TestBanco.ContarEstudantes(projetoId));
        }

        [TestMethod]
        public void ExcluirProjetoComFinanciamento_EhBloqueado()
        {
            ProjetoServico servico = new ProjetoServico();
            int projetoId = CriarProjeto(
                servico,
                "Projeto B6 " + Guid.NewGuid().ToString("N"),
                1,
                new int[0],
                new int[0]);

            servico.SalvarFinanciamento(new FinanciamentoEntrada
            {
                ProjetoId = projetoId,
                Fonte = "Fonte B6",
                ValorTexto = "10,00"
            });

            Assert.ThrowsException<RegraNegocioException>(() => servico.Excluir(projetoId));
            Assert.AreEqual(1, TestBanco.ContarFinanciamentos(projetoId));
        }

        [TestMethod]
        public void ExcluirProjetoSemVinculos_EhPermitido()
        {
            ProjetoServico servico = new ProjetoServico();
            int projetoId = CriarProjeto(
                servico,
                "Projeto B6 " + Guid.NewGuid().ToString("N"),
                1,
                new int[0],
                new int[0]);

            servico.Excluir(projetoId);

            ConsultasPortal consultas = new ConsultasPortal();
            Assert.IsNull(consultas.BuscarProjeto(projetoId));
        }

        [TestMethod]
        public void RemoverUltimoProjetoDoEstudante_FalhaComRollback()
        {
            ProjetoServico servico = new ProjetoServico();
            ManutencaoConsultas consultas = new ManutencaoConsultas();
            ProjetoManutencao original = consultas.ObterProjeto(103);
            Assert.IsNotNull(original);

            ProjetoEntrada entrada = NovaEntrada(
                103,
                "Tentativa B6 " + Guid.NewGuid().ToString("N"),
                original.CoordenadorId,
                new[] { 2 },
                new int[0],
                false,
                false);

            Assert.ThrowsException<RegraNegocioException>(() => servico.Atualizar(entrada));

            ProjetoManutencao depois = consultas.ObterProjeto(103);
            Assert.AreEqual(original.Titulo, depois.Titulo);
            Assert.AreEqual(0, depois.ParticipanteIds.Count);
            CollectionAssert.Contains(depois.EstudanteIds.ToList(), 6);
        }

        [TestMethod]
        public void AdicionarRemoverEstudante_RefleteNoProjeto()
        {
            ProjetoServico servico = new ProjetoServico();
            int projetoId = CriarProjeto(
                servico,
                "Projeto B6 " + Guid.NewGuid().ToString("N"),
                1,
                new int[0],
                new[] { 4 });

            ConsultasPortal consultas = new ConsultasPortal();
            Projeto projeto = consultas.BuscarProjeto(projetoId);
            CollectionAssert.Contains(consultas.EstudantesDoProjeto(projeto).Select(e => e.Id).ToList(), 4);

            ProjetoEntrada semEstudante = NovaEntrada(
                projetoId,
                projeto.Titulo,
                1,
                new int[0],
                new int[0],
                false,
                false);
            servico.Atualizar(semEstudante);

            projeto = consultas.BuscarProjeto(projetoId);
            Assert.AreEqual(0, consultas.EstudantesDoProjeto(projeto).Count);

            ProjetoEntrada comOutroEstudante = NovaEntrada(
                projetoId,
                projeto.Titulo,
                1,
                new int[0],
                new[] { 5 },
                false,
                false);
            servico.Atualizar(comOutroEstudante);

            projeto = consultas.BuscarProjeto(projetoId);
            List<int> estudantes = consultas.EstudantesDoProjeto(projeto).Select(e => e.Id).ToList();
            CollectionAssert.Contains(estudantes, 5);
        }

        [TestMethod]
        public void Financiamento_AdicionarEditarExcluir_ComCentavos()
        {
            ProjetoServico servico = new ProjetoServico();
            int projetoId = CriarProjeto(
                servico,
                "Projeto B6 " + Guid.NewGuid().ToString("N"),
                1,
                new int[0],
                new int[0]);

            int primeiro = servico.SalvarFinanciamento(new FinanciamentoEntrada
            {
                ProjetoId = projetoId,
                Fonte = "Fonte B6",
                ValorTexto = "1.234,56"
            });
            int segundo = servico.SalvarFinanciamento(new FinanciamentoEntrada
            {
                ProjetoId = projetoId,
                Fonte = "Fonte B6",
                ValorTexto = "1.234,56"
            });

            ConsultasPortal consultas = new ConsultasPortal();
            Projeto projeto = consultas.BuscarProjeto(projetoId);
            Assert.AreEqual(2469.12m, projeto.VerbaCaptada.Value);
            Assert.AreEqual(2, consultas.FinanciamentosDoProjeto(projeto).Count);

            servico.SalvarFinanciamento(new FinanciamentoEntrada
            {
                Id = primeiro,
                ProjetoId = projetoId,
                Fonte = "Fonte B6 editada",
                ValorTexto = "2.000,10"
            });

            projeto = consultas.BuscarProjeto(projetoId);
            Assert.AreEqual(3234.66m, projeto.VerbaCaptada.Value);

            servico.ExcluirFinanciamento(projetoId, segundo);
            projeto = consultas.BuscarProjeto(projetoId);
            Assert.AreEqual(2000.10m, projeto.VerbaCaptada.Value);

            servico.ExcluirFinanciamento(projetoId, primeiro);
            projeto = consultas.BuscarProjeto(projetoId);
            Assert.IsFalse(projeto.VerbaCaptada.HasValue);
            Assert.AreEqual(0, consultas.FinanciamentosDoProjeto(projeto).Count);
        }

        [TestMethod]
        public void Financiamento_ValoresInvalidos_SaoRejeitados()
        {
            ProjetoServico servico = new ProjetoServico();
            int projetoId = CriarProjeto(
                servico,
                "Projeto B6 " + Guid.NewGuid().ToString("N"),
                1,
                new int[0],
                new int[0]);

            string[] valores =
            {
                "0,00",
                "-1,00",
                "10,123",
                "99999999999999999,99",
                "valor inválido"
            };

            foreach (string valor in valores)
            {
                Assert.ThrowsException<RegraNegocioException>(() =>
                    servico.SalvarFinanciamento(new FinanciamentoEntrada
                    {
                        ProjetoId = projetoId,
                        Fonte = "Fonte B6",
                        ValorTexto = valor
                    }));
            }

            Assert.AreEqual(0, TestBanco.ContarFinanciamentos(projetoId));
        }

        [TestMethod]
        public void VariosParticipantesEFinanciamentos_NaoDuplicamTotais()
        {
            ProjetoServico servico = new ProjetoServico();
            int projetoId = CriarProjeto(
                servico,
                "Projeto B6 " + Guid.NewGuid().ToString("N"),
                1,
                new[] { 2, 3 },
                new int[0]);

            servico.SalvarFinanciamento(new FinanciamentoEntrada
            {
                ProjetoId = projetoId,
                Fonte = "Fonte A",
                ValorTexto = "100,00"
            });
            servico.SalvarFinanciamento(new FinanciamentoEntrada
            {
                ProjetoId = projetoId,
                Fonte = "Fonte B",
                ValorTexto = "200,00"
            });

            ConsultasPortal consultas = new ConsultasPortal();
            Projeto projeto = consultas.BuscarProjeto(projetoId);
            Assert.AreEqual(300.00m, projeto.VerbaCaptada.Value);

            List<int> participantes = consultas.PesquisadoresDoProjeto(projeto)
                .Select(p => p.Id)
                .ToList();
            CollectionAssert.AreEquivalent(new[] { 2, 3 }, participantes);
        }

        private int CriarProjeto(
            ProjetoServico servico,
            string titulo,
            int coordenadorId,
            IEnumerable<int> participantes,
            IEnumerable<int> estudantes)
        {
            ProjetoEntrada entrada = NovaEntrada(
                0,
                titulo,
                coordenadorId,
                participantes,
                estudantes,
                false,
                false);

            int projetoId = servico.Criar(entrada);
            _projetosCriados.Add(projetoId);
            return projetoId;
        }

        private static ProjetoEntrada NovaEntrada(
            int id,
            string titulo,
            int coordenadorId,
            IEnumerable<int> participantes,
            IEnumerable<int> estudantes,
            bool removerNovoCoordenador,
            bool incluirCoordenadorAnterior)
        {
            return new ProjetoEntrada
            {
                Id = id,
                Titulo = titulo,
                Descricao = "Projeto fictício criado pelos testes de integração do B6.",
                Situacao = "EmAndamento",
                CoordenadorId = coordenadorId,
                ParticipanteIds = new List<int>(participantes),
                EstudanteIds = new List<int>(estudantes),
                RemoverNovoCoordenadorDaParticipacao = removerNovoCoordenador,
                IncluirCoordenadorAnteriorComoParticipante = incluirCoordenadorAnterior
            };
        }
    }
}
