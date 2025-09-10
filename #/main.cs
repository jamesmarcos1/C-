// Screen Sound

internal class Program
{
    private static void Main(string[] args)
    {

        void ExibirMensagemBoasVindas() {
            string mensagemBoasVindas = "Boas Vindas ao Screen Sound";
        
            Console.WriteLine("**************************")
            Console.WriteLine(mensagemBoasVindas);
            Console.WriteLine("Hello World");
            Console.WriteLine("**************************")
        }

        void ExibirOpcoesDoMenu() {
            Console.WriteLine("\nDigite 1 para registar uma Banda");
            Console.WriteLine("Digite 2 para mostrar todas as bandas");
            Console.WriteLine("Digite 3 para avaliar uma banda");
            Console.WriteLine("Digite 4 para avaliar uma banda");
            Console.WriteLine("Digite -1 para sair");

            Console.WriteLine("\nDigite a sua Opção: ");
            string opcaoEscolhida = Console.ReadLine()!;
            int opcaoEscolhidaNumerica = int.Parse(opcaoEscolhida);

        }
        
    ExibirMensagemBoasVindas();
    ExibirOpcoesDoMenu();
        // string curso = "C#: Criando sua primeira aplicação";
        // global::System.Object value = Console.WriteLine(curso);


    }
}