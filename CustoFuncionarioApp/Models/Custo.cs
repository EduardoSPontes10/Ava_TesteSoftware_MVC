namespace CustoFuncionarioApp.Models
{
    public class Custo
    {
        public double SalarioBruto { get; set; }
        public double PlanoSaude { get; set; }
        public double SeguroVida { get; set; }
        public double OutrosBeneficios { get; set; }

        /*
            Calculado com base no salário:
            Até R$ 1.412,00	---> 7,5%
            De R$ 1.412,01 até R$ 2.666,68	---> 9%
            De R$ 2.666,69 até R$ 4.000,03	---> 12%
            De R$ 4.000,04 até R$ 7.786,02	---> 14%
            Acima disso, desconto fixo de R$ 908,85 ---> 0%
         */
        public double getINSS_Aliquota()
        {
            if (SalarioBruto <= 1412.00d) return 7.5d;
            if (SalarioBruto > 1412.01d && SalarioBruto <= 2666.68d) return 9d;
            if (SalarioBruto > 2666.69d && SalarioBruto <= 4000.03d) return 12d;
            if (SalarioBruto > 4000.04d && SalarioBruto <= 7786.02d) return 14d;
            return 0d;  
        }
            
        public double getINSS_Valor( )
        {
            return (this.SalarioBruto * this.getINSS_Aliquota()) / 100;
        }

        // Calculado como sendo 8% sobre o salário
        public double getFGTS()
        {
            return this.SalarioBruto * 0.08d;
        }

        public double get13oSalario()
        {
            return this.SalarioBruto;
        }

        // Salário base + 1/3
        public double getFerias()
        {
            return (this.SalarioBruto + this.SalarioBruto) / 3; 
        }

        // Calcula o percentual que um custo representa em relação ao custo total
        // Exemplo: De todos os custos, qtos % são referentes a FGTS?
        public double getPercentualDespesa(double valorDespesa)
        {
            return (valorDespesa / this.getCustoTotal()) * 100;
        }

        public double getCustoTotal( )
        {
            return this.SalarioBruto +
                   this.getINSS_Valor() +
                      this.getFGTS() +
                   this.get13oSalario() +
                   this.getFerias() +
                   this.PlanoSaude +
                   this.SeguroVida +
                   this.OutrosBeneficios;
        }
    }
}
