using Prototype;

InimigoA inimigo1 = new();
inimigo1.Nome = "Zumbi";
inimigo1.Cor = "Cinza";
inimigo1.Arma = new Arma("Faca");

// Realiza uma cópia rasa (shallow copy)
// Mantendo a referência do objeto Arma
Inimigo inimigo2 = inimigo1.ShallowCopy();

Console.WriteLine($"Inimigo 1: {inimigo1.Nome}, Cor: {inimigo1.Cor}, Arma: {inimigo1.Arma.Nome}");
Console.WriteLine($"Inimigo 2: {inimigo2.Nome}, Cor: {inimigo2.Cor}, Arma: {inimigo2.Arma.Nome}");

inimigo1.Arma.Nome = "Foice";

Console.WriteLine($"Inimigo 1: {inimigo1.Nome}, Cor: {inimigo1.Cor}, Arma: {inimigo1.Arma.Nome}");
Console.WriteLine($"Inimigo 2: {inimigo2.Nome}, Cor: {inimigo2.Cor}, Arma: {inimigo2.Arma.Nome}");

InimigoA inimigo3 = new();
inimigo3.Nome = "Orc";
inimigo3.Cor = "verde";
inimigo3.Arma = new Arma("Machado");

// Realiza uma cópia profunda (deep copy)
// Criando uma nova instância do objeto Arma
Inimigo inimigo4 = inimigo3.DeepCopy();

Console.WriteLine($"Inimigo 3: {inimigo3.Nome}, Cor: {inimigo3.Cor}, Arma: {inimigo3.Arma.Nome}");
Console.WriteLine($"Inimigo 2: {inimigo4.Nome}, Cor: {inimigo4.Cor}, Arma: {inimigo4.Arma.Nome}");

inimigo3.Arma.Nome = "Lança";

Console.WriteLine($"Inimigo 3: {inimigo3.Nome}, Cor: {inimigo3.Cor}, Arma: {inimigo3.Arma.Nome}");
Console.WriteLine($"Inimigo 2: {inimigo4.Nome}, Cor: {inimigo4.Cor}, Arma: {inimigo4.Arma.Nome}");