namespace Atividade
{
    class PessoaJuridica : Clientes
    {
        public string Cnpj{ get; set; }
        public string Ie { get; set; }

        public override void PagarImposto(float Valor)
        {
            this.Valor = Valor;
            this.ValorImposto = this.Valor * 20 / 100;
            this.Total = this.ValorImposto;

        }
    }
}