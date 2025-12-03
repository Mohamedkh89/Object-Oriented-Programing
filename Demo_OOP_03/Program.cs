using Demo_OOP_03.Binding;
using Demo_OOP_03.Interface;
using Demo_OOP_03.Override;

namespace Demo_OOP_03
{
    internal class Program
    {
        static void ProtectiveDoSomeCode()
        {

            int X, Y, Z;
            bool Flag;
            do
            {
                Console.WriteLine("Please enter first number");
            }
            while (!int.TryParse(Console.ReadLine(), out X));
            do
            {
                Console.WriteLine("Please enter Second number");
            }
            while (!int.TryParse(Console.ReadLine(), out Y) || Y == 0);
            Z = X / Y;



            int[] arr = { 1, 2, 3 };
            if (arr?.Length > 100)
                arr[100] = 90;

        }

        static void DoSomeCode()
        {
            try
            {
                Console.WriteLine("Please writr any thing");
                int X, Y, Z;
                X = int.Parse(Console.ReadLine());
                Console.WriteLine("Please writr any thing again");
                Y = int.Parse(Console.ReadLine());
                Z = X / Y;
                int[] arr = { 1, 2, 3 };
                arr[100] = 90;
            }
            catch (FormatException ex)
            {
                Console.WriteLine("Format Ex");
            }
            catch (DivideByZeroException)
            {
                Console.WriteLine("not divided by zero");
            }

            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }

        public static int sum(int x, int y)
        {
            return x + y;
        }
        public static int sum(int x, int y, int z)
        {
            return x + y + z;
        }
        public static double sum(double x, double y)
        {
            return x + y;
        }
        public static double sum(double x, int y)
        {
            return x + y;
        }
        public static void ProcessEmp(Employee employee)
        {
            employee.Myfun1();
            employee.Myfun2();
        }

        //public static void ProcessEmp(PartTimeEmp employee)
        //{
        //    employee.Myfun1();
        //    employee.Myfun2();
        //}

        public static void Print10NumberFromSeries(Iseries series)
        {
            if (series is not null)
            {
                for (int i = 0; i < 10; i++)
                {
                    Console.WriteLine(series.Current);
                    series.GetNext();
                }
                series.Reset();
            }
        }
        //public static void Print10NumberFromSeries(SeriesBy3 series)
        //{
        //    if (series is not null)
        //    {
        //        for (int i = 0; i < 10; i++)
        //        {
        //            Console.WriteLine(series.Current);
        //            series.GetNext();
        //        }
        //        series.Reset();
        //    }
        //}
        static void Main()
        {

            int X, Y, Z;
            Console.WriteLine("Please enter first number");
            X = int.Parse(Console.ReadLine());
            Console.WriteLine("Please enter Second number");
            Y = int.Parse(Console.ReadLine());

            #region Overload

            int result;
            result = sum(X, Y);
            //sum(1, 2, 3);
            //sum(1.5, 2.6); 
            Console.WriteLine($"SUM is {result}");

            #endregion

            #region Override
            TypeA typeA;
            typeA = new TypeA(2);
            typeA.Myfun1();
            typeA.Myfun2();

            TypeB typeB = new TypeB(1, 2);
            typeB.Myfun1();
            typeB.Myfun2();
            #endregion

            #region Binding
            TypeA typeref = new TypeB(1, 2);
            typeref.Myfun1();
            typeref.Myfun2();
            #endregion

            #region NonBinding

            //TypeA type = new TypeB(1, 2); // invalid
            // typeB = (TypeB)type; // unsafe

            //#endregion

            //#region BindingToo
            //FullTimeEmployee fullTimeEmp = new FullTimeEmployee();
            //ProcessEmp(fullTimeEmp);

            //PartTimeEmp partTime = new PartTimeEmp();
            //ProcessEmp(partTime);
            //#endregion

            //#region Interface

            //IMytype mytype = new IMytype();// invalid

            //IMytype mytype = new Mytype();
            //mytype.Print();

            //SeriesBy2 seriesby2 = new SeriesBy2();

            //Print10NumberFromSeries(seriesby2);

            //SeriesBy3 seriesby3 = new SeriesBy3();

            //Print10NumberFromSeries(seriesby3);

            //SeriesBy4 seriesBy4 = new SeriesBy4();
            //Print10NumberFromSeries(seriesBy4);

            #endregion

        }


    }
}