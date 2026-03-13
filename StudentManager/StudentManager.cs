using System;
using System.IO;
using System.Collections.Generic;
using Students;

namespace StudentManagers
{
    public class StudentManager
    {
        private string filePath = "student.txt";

        public void AddStudent()
        {
            Console.WriteLine("enter the id,name,marks");
            var idInput = Console.ReadLine() ?? "0";
            int id = Convert.ToInt32(idInput);

            var name = Console.ReadLine() ?? string.Empty;

            var marksInput = Console.ReadLine() ?? "0";
            int marks = Convert.ToInt32(marksInput);

            var student = new Student { Id = id, Name = name, Marks = marks };
            File.AppendAllText(filePath, student.ToString() + Environment.NewLine);
            Console.WriteLine("Student details added successfully");
        }

        public void UpdateStudent()
        {
            if (!File.Exists(filePath))
            {
                Console.WriteLine("no records found");
                return;
            }
            Console.WriteLine("enter the update id");
            string updateId = Console.ReadLine() ?? string.Empty;

            var lines = new List<string>(File.ReadAllLines(filePath));
            for (int i = 0; i < lines.Count; i++)
            {
                var parts = lines[i].Split(',');
                if (parts.Length < 3) continue;
                if (parts[0] == updateId)
                {
                    Console.WriteLine($"enter the updated name for id {parts[0]}");
                    var newName = Console.ReadLine() ?? parts[1];
                    Console.WriteLine($"enter the updated marks for id {parts[0]}");
                    var newMarksInput = Console.ReadLine() ?? parts[2];
                    lines[i] = $"{parts[0]},{newName},{newMarksInput}";
                    File.WriteAllLines(filePath, lines);
                    Console.WriteLine("student Updated successfully");
                    return;
                }
            }
            Console.WriteLine("student not found");
        }

        public void ViewStudent()
        {
            Console.WriteLine("\n do you want single record or view entire record ? \n 1.full record \n 2.view by id");
            int choice1 = Convert.ToInt32(Console.ReadLine() ?? "0");
            switch (choice1)
            {
                case 1:
                    if (!File.Exists(filePath))
                    {
                        Console.WriteLine("record not found");
                        return;
                    }
                    var all = File.ReadAllLines(filePath);
                    foreach (var s in all)
                    {
                        var data = s.Split(',');
                        if (data.Length >= 3)
                            Console.WriteLine($"{data[0]}|{data[1]}|{data[2]}");
                    }
                    break;

                case 2:
                    if (!File.Exists(filePath))
                    {
                        Console.WriteLine("record not found");
                        return;
                    }
                    Console.WriteLine("enter the view id:");
                    string viewId = Console.ReadLine() ?? string.Empty;
                    var lines = File.ReadAllLines(filePath);
                    foreach (var c in lines)
                    {
                        var data = c.Split(',');
                        if (data.Length >= 3 && data[0] == viewId)
                        {
                            Console.WriteLine($"{data[0]}|{data[1]}|{data[2]}");
                            return;
                        }
                    }
                    Console.WriteLine("id not found");
                    break;

                default:
                    Console.WriteLine("choose proper view method");
                    break;
            }
        }

        public void DeleteStudent()
        {
            if (!File.Exists(filePath))
            {
                Console.WriteLine("no record found");
                return;
            }
            Console.WriteLine("enter the delete id:");
            string deleteId = Console.ReadLine() ?? string.Empty;
            var lines = new List<string>(File.ReadAllLines(filePath));
            lines.RemoveAll(l => l.Split(',').Length > 0 && l.Split(',')[0] == deleteId);
            File.WriteAllLines(filePath, lines);
            Console.WriteLine("requested info is deleted");
        }
    }
}