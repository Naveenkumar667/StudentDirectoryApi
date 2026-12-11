using Microsoft.AspNetCore.Mvc;
using StudentDirectoryApi.Models;

namespace StudentDirectoryApi.Controllers;

[ApiController]
[Route("/api/[controller]")]

public class StudentController : ControllerBase
{
    private static List<Student> students = new List<Student>
    {
        new Student
        {
            Id=1,
            Name="Mikey",
            Department="CSE"
        },

        new Student
        {
            Id= 2,
            Name="Naveen",
            Department="ECE"
        },

        new Student
        {
            Id=3,
            Name="Logesh",
            Department="MECH"
        },

        new Student
        {
            Id=4,
            Name="Priya",
            Department="EEE"
        }

    };

    //GET all Students
    [HttpGet]
    public IActionResult GetAllStudents()
    {
        return Ok(students);
    }

    //Get Student By Id
    [HttpGet("{id}")]
    public IActionResult GetStudentById(int id)
    {
        var student = students.FirstOrDefault(s => s.Id == id);

        if (student == null)
        {
            return NotFound("Students not Found");
        }

        return Ok(student);
    }

    //Add new Student
    [HttpPost]
    public IActionResult AddStudent(Student student)
    {
        students.Add(student);

        return CreatedAtAction(
            nameof(GetStudentById),
            new { id = student.Id },
            student
        );
    }

    //Delete student
    [HttpDelete("{id}")]

    public IActionResult DeleteStudent(int id)
    {
        var student = students.FirstOrDefault(s =>s.Id == id);

        if(student == null)
        {
            return NotFound("Student not found");
        }

        students.Remove(student);

        return Ok("Student deleted successfully");
    }

    
}
