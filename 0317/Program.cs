using System.Threading.Tasks;

namespace _0317
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            ServerConnection connection = new ServerConnection("http://127.0.0.1:3000");
            Geckos all = await connection.GetGeckos();
            Console.WriteLine(all);
            bool success = await connection.DeleteGecko();
            Console.WriteLine(success);

   
            bool createSuccess = await connection.CreateGecko("faligeck");
            Console.WriteLine(createSuccess);
            all.geckos.Count();

            Console.WriteLine(all.geckos.OrderBy(g => g.Length).Last().Length);

        }

        
    }
}
