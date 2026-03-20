namespace D11416204w3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Test joe = new Test();
            Test mary = new Test();

            Test tom ;

            joe.Mid = 80;
            joe.Final = 76;

            tom = joe;

            mary.Mid =65;
            mary.Final = 80;

            Console.WriteLine("joe"+joe.Mid);
            Console.WriteLine("joe"+joe.Final);
            Console.WriteLine("joe"+joe.GetAvg().ToString());

            Console.WriteLine("mary"+ mary.Mid);
            Console.WriteLine("mary"+ mary.Final);


            joe.Mid = 59;
            joe.Final = 40;

            Console.WriteLine("Tom"+ Tom.Mid);
            Console.WriteLine("Tom"+ Tom.Final);
        }
    }
}
