namespace Builder
{
    internal class Hamburguer
    {
        public string? TipoPao { get; set; }
        public string? TipoCarne { get; set; }
        public bool TemBacon { get; set; }
        public bool TemBatataPalha { get; set; }
        public bool TemQueijo { get; set; }
        public bool TemSalada { get; set; }

        public string GetDescricao()
        {
            var descricao = $"Hambúrguer com pão {TipoPao}, carne {TipoCarne}";
            if (TemBacon)
                descricao += ", bacon";
            if (TemBatataPalha)
                descricao += ", batata palha";
            if (TemQueijo)
                descricao += ", queijo";
            if (TemSalada)
                descricao += ", salada";
            return descricao;
        }
    }
}
