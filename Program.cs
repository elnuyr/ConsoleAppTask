using Modelss.Exceptions;
using Modelss.Helpers;
using Modelss.Interfaces;
using Modelss.Model;
using Modelss.Services;
using System.Reflection;
using System.Security.Claims;

//ClassroomService service = new();

//IClassroomService classroomService1 = new();

//Student student1 = new(1, "Elnur", "Nesir");
//Student student2 = new(2, "samil", "vaqifli");



//Classroom classroom = new("AZmPa2012212",ClassroomType.Backend);
//classroom.AddStudent(student1);
//classroom.AddStudent(student2);

//service.CreateClassroom(classroom);


//classroom.Delete(student1.Id);

//var findedStudent = classroom.FindId(student2.Id);
//Console.WriteLine(findedStudent);



//foreach(var stu in classroom.Students)
//{
//    Console.WriteLine(stu);
//}
IClassroomService classroomService = new ClassroomService();
var allClassRoom = classroomService.GetAllClassrooms();
var lastClassRoom = allClassRoom.OrderBy(x => x.Id).Last();
if (lastClassRoom is not null) Classroom._count = lastClassRoom.Id;

var allStudentsId = classroomService.GetAllStudents();
var lastStudent = allStudentsId.OrderBy(x => x.Id).Last();
if (lastStudent is not null) Student._count = lastStudent.Id;

while (true)
{
    Console.WriteLine("\nMenu:");
    Console.WriteLine("1. Create ClassRoom");
    Console.WriteLine("2. Create Student");
    Console.WriteLine("3. Show All Students");
    Console.WriteLine("4. Choise by class in show student");
    Console.WriteLine("5. Delete Student");
    Console.WriteLine("0. Exit");
    Console.Write("Choice: ");
    int choice = int.Parse(Console.ReadLine());
    switch (choice)
    {
        case 1:

            Console.WriteLine("Pls,enter ClassName(2 upperLetter and 3 digit)");
            string clsName = Console.ReadLine();
            while (!clsName.CheckClassName())
            {
                Console.WriteLine("Please, enter correct ClassName:");
                clsName = Console.ReadLine();
            }
            Console.WriteLine("Pls,enter class type 1-BackEnd 2-FrontEnd: ");

            int typeChoice = int.Parse(Console.ReadLine());
            ClassroomType type = (ClassroomType)typeChoice;
            try
            {
                classroomService.CreateClassroom(new Modelss.Model.Classroom(clsName, type));
            }
            catch (AlreadyExistException ex)
            {
                Console.WriteLine(ex.Message);
            }
            break;
        case 2:
            Console.WriteLine("Pls, enter student name:");
            string stuName = Console.ReadLine();
            while (!stuName.CheckName())
            {
                Console.WriteLine("Please, enter correct Name:");
                stuName = Console.ReadLine();

            }
            Console.WriteLine("Pls,enter surname");
            string stuSurname = Console.ReadLine();
            while (!stuSurname.CheckSurName())
            {
                Console.WriteLine("Please, enter correct Surname:");
                stuSurname = Console.ReadLine();
            }
            Console.WriteLine("Enter ClassId");
            int cid = int.Parse(Console.ReadLine());
            try
            {
                classroomService.AddStudent(cid, new Modelss.Model.Student(stuName, stuSurname));
            }
            catch (StudentNotFoundException ex)
            {
                Console.WriteLine(ex.Message);
            }
            break;
        case 3:
            var allStudents = classroomService.GetAllStudents();

            if (allStudents.Count == 0)
            {
                Console.WriteLine("Don't have Students");
            }
            else
            {
                foreach (var s in allStudents)
                {
                    Console.WriteLine(s.ToString());
                }
            }
            break;
        case 4:
            Console.WriteLine("Enter ClassId:");
            int clsIdChoice = int.Parse(Console.ReadLine());
            try
            {
                var cls = classroomService.GetAllClassrooms().FirstOrDefault(x => x.Id == clsIdChoice);
                if (cls == null)
                {
                    Console.WriteLine("Don't found class!");
                    break;
                }
                foreach (var s in cls.Students)
                    Console.WriteLine(s.ToString());
            }
            catch (StudentNotFoundException ex)
            {
                Console.WriteLine(ex.Message);
            }
            break;
        case 5:
            Console.WriteLine("Enter StudentId:");
            int stuID = int.Parse(Console.ReadLine());
            try
            {
                classroomService.DeleteStudent(stuID);
            }
            catch (StudentNotFoundException ex)
            {
                Console.WriteLine(ex.Message);
            }
            break;
        case 0:
            Console.WriteLine("Exit");
            return;
        default:
            Console.WriteLine("Wrong menu:");
            break;
    }
}