Console.WriteLine("Nome do membro:");
string nome = Console.ReadLine();

Console.WriteLine("Quantos empréstimos ativos o membro possui?");
int emprestimosAtivos = int.Parse(Console.ReadLine());

Console.WriteLine("O cadastro do membro está válido? (sim/não)");
string cadastroAtivo = Console.ReadLine().Trim().ToLower();

Console.WriteLine("O exemplar está disponível? (sim/não)");
string exemplarDisponivel = Console.ReadLine().Trim().ToLower();

Console.WriteLine("O exemplar está em boas condições? (sim/não)");
string exemplarCondicao = Console.ReadLine().Trim().ToLower();

bool cadastroValido = cadastroAtivo == "sim";
bool exemplarEstaDisponivel = exemplarDisponivel == "sim";
bool exemplarEmBoasCondicoes = exemplarCondicao == "sim";

if (emprestimosAtivos >= 3){

    Console.WriteLine($"O membro {nome} já atingiu o limite de empréstimos.");

}

else if (!cadastroValido)
{

    Console.WriteLine($"O membro {nome} não possui cadastro válido.");

}

else if (!exemplarEstaDisponivel)
{

    Console.WriteLine("O exemplar não está disponível.");

}

else if (!exemplarEmBoasCondicoes)
{

    Console.WriteLine("O exemplar não está em boas condições.");

}

else{

    Console.WriteLine($"Empréstimo realizado ao membro {nome}!");
    Console.WriteLine("O prazo de devolução é de 14 dias.");

}