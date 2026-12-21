namespace ProgrammazioneOggettiApp;

public static class Program
{
    public static void Main(string[] args)
    {
        Console.WriteLine("Progetto dedicato alla programmazione ad oggetti in C#:");
        Console.WriteLine(" - 7 Classi");
        Console.WriteLine(" - 8 Get Set");
        Console.WriteLine(" - 9 Interfacce");
        Console.WriteLine(" - 10 Classi Astratte");
        Console.WriteLine(" - 11 Eccezioni");
        Console.WriteLine();
        Console.WriteLine("Gli esempi possono essere eseguiti istanziando le classi nei rispettivi file.");

        Automobile automobile = new("Fiat", "Panda", 2026, 4);
        automobile.Avvia();

        automobile._marca = "Fiat";
        
        Automobile automobile2 = new();
        Automobile automobile3 = new();
    }

    public static void MostraInfo(Veicolo veicolo)
    {
        veicolo._marca = "Modificata";
        veicolo.MostraInformazioni();
    }
}