namespace OOPSession01.Encapsulation
{
    internal struct Employee
    {
        #region Private Fields

        private string? empName;
        private decimal empSalary;
        private string? nationalId;

        #endregion

        #region Getter & Setter Methods

        public string? GetName()
        {
            return empName;
        }

        public void SetName(string? name)
        {
            empName = name?.Length > 10 ? name[..10] : name;
        }

        #endregion

        #region Property with Validation

        // Property with validation.
        public decimal Salary
        {
            get { return empSalary; }
            set { empSalary = value < 10000 ? 10000 : value; }
        }

        #endregion

        #region Read-Only Property

        // Read-only property: can only be assigned inside the constructor.
        public int EmpId { get; }

        #endregion

        #region Write-Only Property

        // Write-only property.
        public string? NationalId
        {
            set { nationalId = value; }
        }

        #endregion

        #region Auto Property

        // Auto-implemented property: read/write.
        public int Age { get; set; }

        #endregion

        #region Property With Private Setter 
        public DateTime HireDate { get; private set; }

        #endregion

        #region Computed Property

        // Computed property.
        //has no backing field - it's calculated from Salary every time.
        public decimal Deduction
        {
            get { return Salary * 0.10M; }
        }

        #endregion

        #region Expression-Bodied Property

        // Expression-bodied property.
        // Summary is written with => instead of a full { get { ... } } block.
        public string EmployeeInfo => $"{empName} ({EmpId}) - Salary: {Salary:C}";

        #endregion

        #region Init Property

        // Init-only property: can only be assigned during object creation.
        public string Department { get; init; }

        #endregion

        #region Constructor

        public Employee(int id, string name, decimal salary, int age)
        {
            EmpId = id;
            empName = name;
            Salary = salary;
            Age = age;
            Department = "General";
            nationalId = null;
        }

        #endregion

        #region Methods
        public override string ToString()
        {
            return $"Id = {EmpId}" +
                   $"\nName = {empName}" +
                   $"\nSalary = {Salary:C}" +
                   $"\nAge = {Age}" +
                   $"\nDepartment = {Department}";
        }

        #endregion
    }
}
