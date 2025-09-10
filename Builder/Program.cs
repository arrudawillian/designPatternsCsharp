using Builder;

Console.WriteLine("Hello, World!");

HamburguerBuilder hamburguerBuilder = new();

// X-Salada
var xSalada = hamburguerBuilder
    .SetTipoPao("Brioche")
    .SetTipoCarne("Bovina")
    .TemSalada()
    .Build();

// X-Bacon
hamburguerBuilder = new(); // Reset the builder for a new burger
var xBacon = hamburguerBuilder
    .SetTipoPao("Branco")
    .SetTipoCarne("Bovina")
    .TemQueijo()
    .TemBacon()
    .Build();

// X-Tudo
hamburguerBuilder = new(); // Reset the builder for a new burger
var xTudo = hamburguerBuilder
    .SetTipoPao("Branco")
    .SetTipoCarne("Bovina")
    .TemQueijo()
    .TemSalada()
    .TemBacon()
    .TemBatataPalha()
    .Build();

Console.WriteLine(xSalada.GetDescricao());
Console.WriteLine(xBacon.GetDescricao());
Console.WriteLine(xTudo.GetDescricao());


