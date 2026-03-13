/*
🔥 MINI PROJECT (CONSOLE APP)
🗂 Mini Project: Student File Manager

Concepts Used:
✔ File reading
✔ File writing
✔ Exception handling
✔ Debugging
✔ Console input/output

📌 Requirements

Create a console application that:

Stores student records in students.txt

Each record contains:

Id,Name,Marks


Menu options:

Add student

View all students

Search student by ID

Exit
*/

using StudentManagers;
using Students;

namespace FileManager
{
  class Program
  {
    static StudentManager studentManager = new StudentManager();
    static void Main(string[] args)
    {
      while(true)
      {
        Console.WriteLine("------student records-----");
        Console.WriteLine("1.Add student \n 2.update student \n 3.view student \n 4.delete student \n 5.exit");
        int choice=Convert.ToInt32(Console.ReadLine());
        switch(choice)
        {
          case 1: studentManager.AddStudent(); break;
          case 2: studentManager.UpdateStudent(); break;
          case 3: studentManager.ViewStudent(); break;
          case 4: studentManager.DeleteStudent(); break;
          case 5:return;
          default:Console.WriteLine("Invalid choice"); break;


        }
        Console.WriteLine("press enter to continue");
        Console.ReadLine();



      }



    }

  }

}

// using System.Diagnostics;


// class Program
// {
//   static string filepath="student.txt";
        
//   static void Main(string[] args)
//  { 

       
//     while (true)
//         {
//                 Console.WriteLine("--student records--");
//                 Console.WriteLine("1.Add student: \n 2.View all students \n 3.Search student by ID \n 4.Exit");
//                 int choice=Convert.ToInt32(Console.ReadLine());
//             switch(choice){
//                 case 1: AddStudent(); break;
//                 case 2: ViewStudent(); break;
//                 case 3: SearchStudent(); break;
//                 case 4:  return;
//                 default: Console.WriteLine("invalid choice"); break;
//                         }
//             Console.WriteLine("\n press enter to continue");
//            Console.ReadLine();

//         }
        
        
           
//   }
//   static void AddStudent()
//   {
//     Console.WriteLine("enter the id, name,marks:");
//     int id=Convert.ToInt32(Console.ReadLine());
//     string name= Console.ReadLine()??"null";
//     int marks=Convert.ToInt32(Console.ReadLine());
//     File.AppendAllText(filepath,$"{id},{name},{marks}");
//     Console.WriteLine("student Added successfully");

    
//   }
//   static void ViewStudent()
//   {
//     if (!File.Exists(filepath))
//     {
//       Console.WriteLine("no records found");
//       return;
//     }
//     string[] student=File.ReadAllLines(filepath);
//     foreach(string students in student)
//     {
//       string[] data=students.Split(",");
//       Console.WriteLine($"{data[0]}|{data[1]}|{data[2]}");
//     }
    
//   }
//   static void SearchStudent()
//   {
//     if (!File.Exists(filepath))
//     {
//       Console.WriteLine("no records found");
//       return;
//     }
    
//     Console.WriteLine("enter the student id to search");
//     string searchId=Console.ReadLine()??"nulls";
   
  
//     string[] student =File.ReadAllLines(filepath);
//     foreach(string students in student)
//     {
//       string[] data=students.Split(",");
//       if (data[0] == searchId)
//       {
//        bool found=true;
//         Console.WriteLine("student record found : "+found);
//         break;
//       }
//       else
//       {
//         Console.WriteLine("record do not exist");
//       }

//     }

//   }
// }

