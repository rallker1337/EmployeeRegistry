namespace EmployeeRegistry
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var employeeList = new List<Employee>();

            while (true)
            {
                Console.WriteLine($"Select one option to proceed \n\nOption: [1] Enter new epmloyee, {(employeeList.Count > 0 ? "[2] List exisiting eployees, ": "")}[3] Exit");
                if (int.TryParse(Console.ReadLine(), out int option))
                {
                    if (option == 1)
                    {
                        string name;
                        decimal salary;

                        Console.WriteLine("Enter employee name:");
                        while (string.IsNullOrWhiteSpace(name = Console.ReadLine()))
                        {
                            Console.WriteLine("Invalid input. Please enter a valid name:");
                        }

                        Console.WriteLine("Enter employee salary:");
                        while (!decimal.TryParse(Console.ReadLine(), out salary))
                        {
                            Console.WriteLine("Invalid input. Please enter a valid salary:");
                        }

                        var newEmployee = new Employee { Name = name, Salary = salary };
                        employeeList.Add(newEmployee);
                    }
                    else if (option == 2)
                    {
                        if (employeeList.Count > 0)
                        {
                            Console.WriteLine("\nExisting employees:\n");
                            for (int i = 0; employeeList.Count > i; i++)
                            {
                                Console.WriteLine($"({i + 1})\nName: {employeeList[i].Name} \nSalary: {employeeList[i].Salary}\n----------------\n");
                            }
                            continue;
                        }
                        else
                        {
                            Console.WriteLine("\nNo employees to list, add new employee(s) to list\n");
                        }
                    }
                    else if (option == 3)
                    {
                        break;
                    }
                }
            }
        }
    }
}
