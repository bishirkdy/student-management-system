using System;
using System.Collections.Generic;
public class Student
{
    public int Id;
    public string Name;
    public int Age;
    public int CourseId;

}
public class Course
{
    public int CourseId;
    public string CourseName;
}

public class StudentManager
{
    List<Student> students = new List<Student>();
    public void AddStudent(Student student)
    {
        students.Add(student);
    }
    public void GetStudent()
    {
        foreach(Student std in students)
        {
            Console.WriteLine(
            $"Id: {std.Id}, Name: {std.Name}, Age: {std.Age}, CourseId: {std.CourseId}");
        }
    }
    
    public void UpdateStudent(
        int id,
        string? studentNewName = null,
        int? age = null,
        int? courseId = null)
    {
        Student student = students.Find(s => s.Id == id);

        if (student != null)
        {
            if (studentNewName != null)
                student.Name = studentNewName;

            if (age.HasValue)
                student.Age = age.Value;

            if (courseId.HasValue)
                student.CourseId = courseId.Value;
        }
    }
    public void DeleteStudent(int id)
    {
        Student student = students.Find(s => s.Id == id);
        Console.WriteLine(students.Count);
        if(student != null)
        {
            students.Remove(student);
        }
        Console.WriteLine(students.Count);
    }
    public void GetStudentByAge(int age)
    {
        var studentByAge = students.Where(s => age >= s.Age );
        foreach(var std in studentByAge)
        {
            Console.WriteLine(std.Name);
        }
    }
    public void GetStudentsByCourse(int courseId)
    {
        var result = students.Where(s => s.CourseId == courseId);

        foreach (var student in result)
        {
            Console.WriteLine(student.Name);
        }
    }
}

public class CourseManager
{
    Dictionary<int, Course> courses = new Dictionary<int, Course>();
    public void AddCourses(Course course)
    {
        courses.Add(course.CourseId, course);
    }
    public void GetCourses()
    {
        foreach(var item in courses)
        {
            Console.WriteLine($"{item.Key} - {item.Value.CourseName}");
        }
    }
}
class Program
{
    static void Main()
    {
        StudentManager stdManager = new StudentManager();
        Student s1 = new Student();
        s1.Name = "Bishir";
        s1.Age = 23;
        s1.Id = 10;
        s1.CourseId = 20;
        stdManager.AddStudent(s1);
        stdManager.GetStudent();
        //stdManager.UpdateStudent(10 , studentNewName : "favas" , courseId : 30 );
        //stdManager.GetStudent();
        //stdManager.DeleteStudent(10);
        //stdManager.GetStudent();
        stdManager.GetStudentByAge(23);
        stdManager.GetStudentsByCourse(20);

        CourseManager courseManager = new CourseManager();
        Course c1 = new Course();
        c1.CourseId = 10;
        c1.CourseName = "Web Development";
        courseManager.AddCourses(c1);
        courseManager.GetCourses();
    }
}