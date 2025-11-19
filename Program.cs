namespace _2025_11_19_3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            bool cootimeLoop = false;
            do
            {
                Console.WriteLine("輸入true繼續輸入false中斷");
                cootimeLoop = Convert.ToBoolean(Console.ReadLine());

            } 
            while (cootimeLoop);

        }
    }
}
