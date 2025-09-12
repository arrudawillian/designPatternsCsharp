using ClassAdapter.Adapters;
using ClassAdapter.Libs;

Console.WriteLine("Informe o arquivo de mídia que deseja executar: ");
string arquivo = Console.ReadLine();

var arquivo_parte = arquivo.Split('.');

IPlayer player;

switch (arquivo_parte[1])
{
    case "mp3":
        player = new Mp3PlayerAdapter();
        player.Play(arquivo);
        break;
    case "mp4":
        player = new Mp4PlayerAdapter();
        player.Play(arquivo);
        break;
    default:
        Console.WriteLine("Formato de arquivo não suportado.");
        break;
}