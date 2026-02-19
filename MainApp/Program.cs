using Domain;
using Domain.Models;
using Infrastructure;
using Infrastructure.Services;

StudentServices studentServices = new StudentServices();
Student student = new Student()
{
    Id = 1,
    Firstname = "Furqon",
    Lastname = "Khayrudinzoda",
    BirthTime = new DateTime (2008,09,05),
    Address = "Dushanbe",
};

Student student1 = new Student()
{
    Id = 2,
    Firstname = "Hamza",
    Lastname = "Khushvakhtov",
    BirthTime = new DateTime (2008,07,01),
    Address = "Hisor",  
};


TeacherServices teacherServices = new TeacherServices();
Teacher teacher1 = new Teacher()
{
    Id = 1,
    Firstname = "Ali",
    Lastname = "Sherov",
    Position = "Talaba",
    ExperienceAmount = 8,
};
Teacher teacher2 = new Teacher()
{
    Id = 2,
    Firstname = "Usmon",
    Lastname = "Gaziev",
    Position = "Muallim",
    ExperienceAmount = 10,
};

CourseServices courseServices = new CourseServices();
Course course1 = new Course()
{
    Id = 3,
    Title = "C# Basics",
    Description = "Learning OOP in C#",
    Fee = 500,
    HasDiscount = true
};

Course course2 = new Course()
{

    Id = 4,
    Title = "Html Basics",
    Description = "Function",
    Fee = 500,
    HasDiscount = false
};  


PostServices postServices = new PostServices();
Post post1 = new Post()
{
    Id = 5,
    Title = "My first post",
    Description = "This is my description",
    VoteAmount = 10,
    CreatedAt = new DateTime(2007,11,15)
};


Post post2 = new Post()
{
    Id = 6,
    Title = "My second post",
    Description = "This is my final",
    VoteAmount = 20,
    CreatedAt = new DateTime(2026,08,20)
};


studentServices.AddStudent(student);
studentServices.AddStudent(student1);
Console.WriteLine("Add talaba");

foreach (var item in studentServices.GetStudent())
{
    Console.WriteLine($"{item.Id}\t {item.Firstname}\t {item.Lastname}\t {item.Address}");
}

Console.WriteLine("Studenti nav");

Student student3 = new Student()
{
    Id = 7,
    Firstname = "MuhammadAli",
    Lastname = "Davlatbekov",
    BirthTime = new DateTime(2018, 01, 17),
    Address = "Hisor"
};

studentServices.UpdateStudent(student3);

Console.WriteLine("Updating student is done.");

foreach (var item in studentServices.GetStudent())
{
    Console.WriteLine($"{item.Id}\n{item.Firstname}\n{item.Lastname}\n{item.BirthTime}\n{item.Address}");
}

Console.WriteLine("Showing student after updating");

studentServices.DeleteStudent(2);

Console.WriteLine("Deleting student is done");

foreach (var item in studentServices.GetStudent())
{
    Console.WriteLine($"{item.Id}\n{item.Firstname}\n{item.Lastname}\n{item.BirthTime}\n{item.Address}");
}

Console.WriteLine("Showing student after deleting");



teacherServices.AddTeacher(teacher1);
teacherServices.AddTeacher(teacher2);

Console.WriteLine("Adding teacher is done.");

foreach (var item in teacherServices.GetTeacher())
{
    Console.WriteLine($"{item.Id}\n{item.Firstname}\n{item.Lastname}\n{item.Position}\n{item.ExperienceAmount}");
}

Console.WriteLine("Showing information about teacher is done.");

Teacher teacher3 = new Teacher()
{
    Id = 8,
    Firstname = "Farukh",
    Lastname = "Shokirov",
    Position = "Junior",
    ExperienceAmount = 10
};

teacherServices.UpdateTeacher(teacher3);

Console.WriteLine("Updating teacher is done.");

foreach (var item in teacherServices.GetTeacher())
{
    Console.WriteLine($"{item.Id}\n{item.Firstname}\n{item.Lastname}\n{item.Position}\n{item.ExperienceAmount}");
}

Console.WriteLine("Showing teacher after updating");

teacherServices.DeleteTeacher(2);

Console.WriteLine("Deleting teacher is done");

foreach (var item in teacherServices.GetTeacher())
{
    Console.WriteLine($"{item.Id}\n{item.Firstname}\n{item.Lastname}\n{item.Position}\n{item.ExperienceAmount}");
}

Console.WriteLine("Showing teacher after deleting");


courseServices.AddCourse(course1);
courseServices.AddCourse(course2);

Console.WriteLine("Adding course is done.");

