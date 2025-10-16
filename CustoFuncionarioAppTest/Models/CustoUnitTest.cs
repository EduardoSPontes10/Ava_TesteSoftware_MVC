using Microsoft.VisualStudio.TestTools.UnitTesting;
using CustoFuncionarioApp.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CustoFuncionarioApp.Models.Tests
{

    [TestClass()]
    public class CustoUnitTest
    {
        private Custo _custo;

        [TestInitialize]

        public void setup()
        {
            _custo = new Custo();
        }



        [TestMethod()]
        [DataRow(1000.00, 7.5)]
        [DataRow(1412.00, 7.5)]
        [DataRow(1500.00, 9)]
        [DataRow(2666.68, 9)]
        [DataRow(3000.00, 12)]
        [DataRow(4000.03, 12)]
        public void getINSS_AliquotaTest(double salarioBruto, double esperado)
        {
            _custo.SalarioBruto = salarioBruto;

            var resultado = _custo.getINSS_Aliquota();

            Assert.AreEqual(esperado, resultado);
        }

        [TestMethod()]
        [DataRow(1500.00, 9, 135.00)]
        [DataRow(3000.00, 12, 360.00)]
        [DataRow(5000.00, 14, 700.00)]
        [DataRow(8000.00, 0, 0.00)]
        public void getINSS_ValorTest(double salarioBruto, double desconto, double esperado)
        {
            _custo.SalarioBruto = salarioBruto;

            var obtido = _custo.getINSS_Valor();

            Assert.AreEqual(esperado, obtido);
        }

        [TestMethod()]
        [DataRow(3000.00, 240)]
        [DataRow(5000.00, 400)]
        public void getFGTSTest(double salarioBruto, double esperado)
        {
            _custo.SalarioBruto = salarioBruto;

            var obtido = _custo.getFGTS();

            Assert.AreEqual(obtido, esperado);
        }

        [TestMethod()]
        [DataRow(3000.00, 3000.00)]
        public void get13oSalarioTest(double salarioBruto, double esperado)
        {
            _custo.SalarioBruto = salarioBruto;

            var obtido = _custo.get13oSalario();

            Assert.AreEqual(obtido, esperado);
        }

        [TestMethod()]
        [DataRow(3000.00, 2000.00)]
        public void getFeriasTest(double salarioBruto, double esperado)
        {
            _custo.SalarioBruto = salarioBruto;

            var obtido = _custo.getFerias();

            Assert.AreEqual(obtido, esperado);
        }

        [TestMethod()]
        [DataRow(3000.00, 41.23)]
        public void getPercentualDespesaTest(double despesa, double esperado)
        {
            var obtido = _custo.getPercentualDespesa(despesa);

            Assert.AreEqual(obtido, esperado);
        }

        [TestMethod()]
        [DataRow(3000.00, 500.00, 300.00, 300.00, 9700.00)]
        public void getCustoTotalTest(double salarioBruto, double plano, double seguro, double outros, double esperado)
        {
            _custo.SalarioBruto = salarioBruto;
            _custo.PlanoSaude = plano;
            _custo.SeguroVida = seguro;
            _custo.OutrosBeneficios = outros;
            _custo.getINSS_Valor();
            _custo.getFGTS();
            _custo.get13oSalario();
            _custo.getFerias();

            var obtido = _custo.getCustoTotal();

            Assert.AreEqual(obtido, esperado);
        }
    }
}