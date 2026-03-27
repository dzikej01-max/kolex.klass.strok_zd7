using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace задание_7
{
	public class Employee
	{
		public string FullName { get; set; }
		public string Position { get; set; }
		public decimal Salary { get; set; }


		public Employee(string fullName, string position, decimal salary)
		{
			FullName = fullName;
			Position = position;
			Salary = salary;
		}

		public override string ToString()
		{
			return $"{FullName,-20} | {Position,-15} | {Salary,10:C}";
		}
	}


	public class EmployeeManager
	{

		private List<Employee> employees;

		public EmployeeManager()
		{
			employees = new List<Employee>();
		}

		public void AddEmployee(Employee emp)
		{
			employees.Add(emp);
		}


		public List<Employee> FindByPosition(string position)
		{

			return employees.FindAll(e => e.Position.ToLower().Contains(position.ToLower()));
		}

		public decimal GetAverageSalary()
		{
			if (employees.Count == 0)
				return 0;

			return employees.Average(e => e.Salary);
		}

		public void PrintFullNameParts()
		{
			Console.WriteLine("\n Демонстрация работы со строками (Split, Substring, Length) ");
			foreach (var emp in employees)
			{

				string[] nameParts = emp.FullName.Split(' ');
				if (nameParts.Length >= 2)
				{
					string firstName = nameParts[0];
					string lastName = nameParts[1];

					Console.WriteLine($"Сотрудник: {emp.FullName}");
					Console.WriteLine($"  Имя: {firstName}, Длина имени: {firstName.Length}");
					Console.WriteLine($"  Фамилия: {lastName}, Первые 3 буквы фамилии: {lastName.Substring(0, Math.Min(3, lastName.Length))}");
				}
				else
				{
					Console.WriteLine($"Не удалось разделить имя: {emp.FullName}");
				}
			}
		}

		public void PrintAllEmployees()
		{
			Console.WriteLine("\n Список всех сотрудников:");
			Console.WriteLine($"{"ФИО",-20} | {"Должность",-15} | {"Зарплата",10}");
			Console.WriteLine(new string('-', 50));
			foreach (var emp in employees)
			{
				Console.WriteLine(emp);
			}
		}
	}

	class Program
	{
		static void Main(string[] args)
		{
			Console.OutputEncoding = Encoding.UTF8;

			EmployeeManager manager = new EmployeeManager();

			manager.AddEmployee(new Employee("Иван Козявкин", "Разработчик", 120000));
			manager.AddEmployee(new Employee("Аннастасия Сидорова", "Тестировщик", 85000));
			manager.AddEmployee(new Employee("Сергей Пуканов", "Разработчик", 135000));
			manager.AddEmployee(new Employee("Елена Козлова", "Менеджер", 110000));
			manager.AddEmployee(new Employee("Дмитрий Смартчасы", "Аналитик", 95000));

			manager.PrintAllEmployees();
			manager.PrintFullNameParts();

			Console.WriteLine("\n Поиск сотрудников по должности 'Разработчик' ");
			string searchPosition = "Разработчик";
			List<Employee> developers = manager.FindByPosition(searchPosition);
			if (developers.Count > 0)
			{
				foreach (var dev in developers)
				{
					Console.WriteLine(dev);
				}
			}
			else
			{
				Console.WriteLine("Сотрудники с такой должностью не найдены.");
			}

			Console.WriteLine("\n Поиск сотрудников по части должности 'тест' ");
			List<Employee> testers = manager.FindByPosition("тест");
			if (testers.Count > 0)
			{
				foreach (var tester in testers)
				{
					Console.WriteLine(tester);
				}
			}
			else
			{
				Console.WriteLine("Сотрудники с такой должностью не найдены.");
			}

			decimal averageSalary = manager.GetAverageSalary();
			Console.WriteLine($"\n Средняя зарплата всех сотрудников ");
			Console.WriteLine($"Средняя зарплата: {averageSalary:C}");

			Console.WriteLine("\n Демонстрация Replace (замена в должности) ");
			string original = "Разработчик";
			string replaced = original.Replace("чик", "щик");
			Console.WriteLine($"Было: {original}, Стало: {replaced}");

			Console.WriteLine("\nНажмите любую клавишу для выхода...");
			Console.ReadKey();
		}
	}
}