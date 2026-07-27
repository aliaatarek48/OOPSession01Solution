namespace OOPSession01
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Struct 

            #region Example 01
            //Coin c01 = new Coin();

            //Console.WriteLine(c01.Value); // 0
            //Console.WriteLine(c01.Currency); // NULL


            //Coin c02 = new Coin(100, "USD");
            //Console.WriteLine(c02.Value); // 100
            //Console.WriteLine(c02.Currency); // USD

            //Coin c03 = new Coin(200);
            //Console.WriteLine(c02.Value); // 200
            //Console.WriteLine(c02.Currency); // LE

            #endregion

            #region Example 02
            //Coin c01 = new Coin(200, "LE");

            //Console.WriteLine(c01); // 200 LE

            //Coin c02 = new Coin(100, "LE");
            //Console.WriteLine(c02); // 100 LE

            //c02 = c01;
            //Console.WriteLine("After Assign");
            //Console.WriteLine(c01);// 200 LE
            //Console.WriteLine(c02);// 200 LE
            //c02.Value = 500;
            //c02.Currency = "USD";
            //Console.WriteLine("After Change");
            //Console.WriteLine(c01); // 200 LE
            //Console.WriteLine(c02); // 500 USD
            #endregion

            #endregion

            #region Encapsulation

            #region Example 01

            //Employee Emp01 = new Employee(10, "Amr", 5000, 25);
            //Console.WriteLine(Emp01);

            //Emp01.SetName("Ahmed Mohamed Amr Alaa");
            //Console.WriteLine(Emp01.GetName());

            //Emp01.Salary = 7000; // Set Salary Using Property Set
            //Console.WriteLine(Emp01.Salary); // Get Salary Using Property Get

            #endregion

            #region Properties 
            //Employee employee = new Employee(10, "Ahmed", 5000, 25);

            //// Read/Write Property 
            //employee.Salary = 9000;
            //Console.WriteLine(employee.Salary);

            //// Automatic Property 
            //employee.Age = 35;
            //Console.WriteLine(employee.Age);

            //// ReadOnly Property
            //employee.EmpId = 20; // Invalid
            //Console.WriteLine(employee.EmpId);

            //// Write Only Property
            //employee.NationalId = "123456789";
            //Console.WriteLine(employee.NationalId); // Invalid

            //// Property With Private Setter 
            ////employee.HireDate = DateTime.Now; // Invalid
            //Console.WriteLine(employee.HireDate); 

            //// Computed Property 
            //Console.WriteLine(employee.Deduction);

            //// Expression-Bodied Property
            //Console.WriteLine(employee.EmployeeInfo);


            //// Init Property
            //employee.Department = "HR"; // invalid
            //Console.WriteLine(employee.Department);

            #endregion

            #region Indexer

            //PhoneNoteBook Note = new PhoneNoteBook(3);
            //Note.AddNewPerson(0, "Ali", 123);
            //Note.AddNewPerson(1, "Samy", 456);
            //Note.AddNewPerson(2, "Mona", 789);

            //for (int i = 0; i < Note.Size; i++)
            //{
            //    Console.WriteLine(Note[index: i]);
            //}



            //Note.SetPersonNumber("Samy", 1000);
            //Console.WriteLine(Note.GetPersonNumber("Samy")); ;





            //string Name = "Route";
            //Console.WriteLine(Name[0]); // R

            //Name[0] = 'L'; // Invalid
            #endregion

            #endregion
        }
    }
}
