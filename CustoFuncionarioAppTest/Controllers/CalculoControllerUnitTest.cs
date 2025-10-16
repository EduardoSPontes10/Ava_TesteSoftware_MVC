using Microsoft.VisualStudio.TestTools.UnitTesting;
using CustoFuncionarioApp.Controllers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using CustoFuncionarioApp.Models;

namespace CustoFuncionarioApp.Controllers.Tests
{
    [TestClass()]
    public class CalculoControllerUnitTest
    {
        private CalculoController _controller;
        private Custo _custo;

        [TestInitialize]
        public void setup()
        {
            _controller = new CalculoController();
            _custo = new Custo();
            
        }

        [TestMethod()]
        [DataRow(3000, 500, 300, 300)]
        public void RelatorioTest(double SalarioBruto, double Plano, double Seguro, double Outros)
        { 
            _custo.SalarioBruto =  SalarioBruto;
            _custo.PlanoSaude = Plano;
            _custo.SeguroVida = Seguro;
            _custo.OutrosBeneficios = Outros;

            var resultado = _controller.Relatorio(_custo) as ViewResult;

            Assert.IsNotNull(resultado);
        }


    }
}