namespace Class1_Telyatnikova_ISP_231
{
    class Program
    {
        static void Main(string[] args)
        {
            //5 шаг
            int age = 18;
            string name = "Anna";
            int a;
            a = 5;
            string sity = "Kazan";
            int b; //Объявление
            b = 10; //Присваивание
            string surname = "Telyatnikova"; //Объявление и инициализация сразу
            byte bit1 = 1;
            byte bit2 = 100;
            sbyte bit3 = -101;
            sbyte bit4 = 102;
            short n1 = 1;
            short n2 = 102;
            ushort n3 = 1;
            ushort n4 = 102;
            int integer1 = 10;
            int integer2 = 0b101;
            uint integer3 = 10;
            uint integer4 = 0b101;
            long number1 = -10;
            long number2 = 0b101;
            long number3 = 10;
            long number4 = 0b101;
            bool alive = true;
            bool isDead = false;
            float floating1 = 3.14F;
            float floating2 = 30.6f;
            double yNumber1 = 3.14;
            double yNumber2 = 36.6;
            decimal dNumber1 = 4.5m;
            decimal dNumber2 = 23.56M;
            char s = 'A';
            char d = ' ';
            string hello = "Hello";
            string word = "world";
            object ob1 = 22;
            object ob2 = 3.14;
            object b3 = "hello code";
            string name1 = null;
            Console.WriteLine(name1);
            //6 шаг
            Console.WriteLine(int.MaxValue);
            Console.WriteLine(int.MinValue);
            Console.WriteLine(double.MaxValue);
            Console.WriteLine(double.MaxValue);
            //7 шаг
            Console.Write("Введите возраст: ");
            int age1 = int.Parse(Console.ReadLine());
            string numStr = "123";
            // string nullStr = null;
            //int number5 = Convert.ToInt32(nullStr);
            //int number6 = int.Parse(nullStr);
            //8 шаг
            int metr1 = 1;
            System.Int32 metr2 = 1;
            //9 шаг
            var number = 10;
            var symbol = 'c';
            var greeting = "Hello";
            // этот код работает
            int number7;
            number7 = 300;
            //этот код не работает
            //var number8;
            //number8 = 300;
            // этот код не работает. т.к значение null
            // var c = null;
            //10 шаг
            string hello1 = "Привет мир";
            Console.WriteLine(hello1);
            Console.WriteLine("Я изучаю С#");
            Console.WriteLine("Пока мир...");
            Console.WriteLine(36.6);
            string name2 = "Billy";
            int age2 = 48;
            double height = 1.85;
            Console.WriteLine($"Имя: {name2} Возраст: {age2} Рост: {height}м");
            Console.WriteLine("Имя: {0} Возраст: {1} Рост: {2}м",name2,age2,height);
            string hello2 = "Привет мир";
            Console.Write(hello2);
            Console.Write("Я изучаю С#");
            Console.Write("Пока мир...");
            Console.Write(36.6);
            Console.Write("Введите свое имя: ");
            string? name3 = Console.ReadLine();
            Console.WriteLine($"Привет {name3}");
            // 12 шаг
            Console.Write("Введите ваше имя: ");
            string name4 = Console.ReadLine();
            Console.Write("Введите ваш возраст: ");
            int age3 = int.Parse(Console.ReadLine());
            Console.WriteLine($"Привет, {name4}!");
            Console.WriteLine($"Через год тебе будет {age3+1}.");
        }
    }
}
