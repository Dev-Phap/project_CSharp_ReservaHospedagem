using ReservaHospegaem.Model;


//Criando Lista de Pessoas / hospedes
List<Pessoa> hospedes = new List<Pessoa>();
List<Pessoa> hospedesLow = new List<Pessoa>();

// Instanciando Pessoas 
Pessoa p1 = new Pessoa(nome: "Pulike", sobreNome: "Pinto");
Pessoa p2 = new Pessoa(nome: "Joao", sobreNome: "Pietro");
Pessoa p3 = new Pessoa(nome: "Juliana", sobreNome: "Margeure");
Pessoa p4 = new Pessoa(nome: "Marcos", sobreNome: "Sao Vicente");
Pessoa p5 = new Pessoa(nome: "Sergio", sobreNome: "Abrão");
Pessoa p6 = new Pessoa(nome: "Victor", sobreNome: "Silva");
Pessoa p7 = new Pessoa(nome: "Jude", sobreNome: "Braga");
Pessoa p8 = new Pessoa(nome: "Margiure", sobreNome: "Contri");
Pessoa p9 = new Pessoa(nome: "Afonso", sobreNome: "Cleber");

//Agregando a Lista de Hospedes 
hospedes.Add(p1);
hospedes.Add(p2);
hospedes.Add(p3);
hospedes.Add(p4);
hospedes.Add(p5);
hospedes.Add(p6);
hospedes.Add(p7);
hospedes.Add(p8);
hospedes.Add(p9);

//Agregando a Lista de HospedesLow (menos pessoas)
hospedesLow.Add(p1);
hospedesLow.Add(p2);





//Criando Suites

Suite suiteLuxo = new Suite(tipoSuite: "SuiteLuxo", capacidadeSuite: 8, valorSuite: 90.52m);
Suite suiteMediana = new Suite(tipoSuite: "SuiteMediana",capacidadeSuite: 6,valorSuite: 58.99m  );
Suite suiteLowPrice = new Suite(tipoSuite: "SuiteLowPrice", capacidadeSuite: 2, valorSuite: 25.99m);

//Criando Reserva 1 Escolhendo a Suite a quantidade de dias e a lista de hospedes. 

Reserva reserva1 = new Reserva(diasReservados: 5);

reserva1.CadastrarSuite(suiteLuxo);
//vai dar erro na validação pois a suite nao cabe 9 pessoas e sim 8

bool sucessoCadastro1 = reserva1.CadastrarHospedes(hospedes);
if(sucessoCadastro1)
{
    Console.WriteLine($"Hospedes: {reserva1.ObterQuantidadeHospedes()}");
    Console.WriteLine($"Valor da Estadia: {reserva1.CalcularValorEstadia()}");
} else
{
    Console.WriteLine("Reserva não efetuada! verifique as condições ");
}


Console.WriteLine("");
Console.WriteLine("");
Console.WriteLine("---------------------------------------------------------------");
Console.WriteLine("");
Console.WriteLine("");

Reserva reserva2 = new Reserva(diasReservados: 12);

reserva2.CadastrarSuite(suiteLowPrice);


bool sucessoCadastro2 = reserva2.CadastrarHospedes(hospedesLow);

if (sucessoCadastro2)
{
    Console.WriteLine($"Hospedes: {reserva2.ObterQuantidadeHospedes()}");
    Console.WriteLine($"Valor da Estadia: {reserva2.CalcularValorEstadia()}");
}
else
{
    Console.WriteLine("Reserva não efetuada! verifique as condições ");
}
