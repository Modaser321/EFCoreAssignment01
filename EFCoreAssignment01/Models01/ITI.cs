using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFCoreAssignment01.Models01
{
    #region By Convention



    public class Student
    {
        public int Id { get; set; }
        public string Fname { get; set; }
        public string Lname { get; set; }
        public string Address { get; set; }
        public int Age { get; set; }
        public int Dep_Id { get; set; }
    }

    public class Department
    {
        public int ID { get; set; }
        public string Name { get; set; }
        public int Ins_ID { get; set; }
        public DateTime HiringDate { get; set; }
    }
    public class Instructor
    {
        public int ID { get; set; }
        public string Name { get; set; }
        public decimal Bouns { get; set; }
        public decimal Salary { get; set; }
        public string Adress { get; set; }
        public decimal HourRate { get; set; }
        public int Dept_ID { get; set; }
    }
    public class Course
    {
        public int ID { get; set; }
        public int Duration { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public int Top_ID { get; set; }
    }
    public class Topic
    {
        public int ID { get; set; }
        public string Name { get; set; }
    }
    public class Stud_Course
    {
        public int stud_ID { get; set; }
        public int Course_ID { get; set; }
        public string Grade { get; set; }
    }
    public class Course_Inst
    {
        public int inst_ID { get; set; }
        public int Course_ID { get; set; }
        public string evaluate { get; set; }
    }
    #endregion

    #region By Data Annotations


    //public class ITI
    //{

    //}
    //[Table("Student")]
    //public class Student
    //{
    //    [Key]
    //    public int Id { get; set; }
    //    [Required, MaxLength(50)]
    //    public string Fname { get; set; }
    //    [Required, MaxLength(50)]
    //    public string Lname { get; set; }
    //    [MaxLength(200)]
    //    public string Address { get; set; }
    //    public int Age { get; set; }
    //    [Column("DepartmentId")]
    //    public int Dep_Id { get; set; }
    //}

    //[Table("Department")]
    //public class Department
    //{
    //    [Key]
    //    public int ID { get; set; }

    //    [Required, MaxLength(100)]
    //    public string Name { get; set; }

    //    public int Ins_ID { get; set; }

    //    [Column(TypeName = "date")]
    //    public DateTime HiringDate { get; set; }
    //}

    //[Table("Instructor")]
    //public class Instructor
    //{
    //    [Key]
    //    public int ID { get; set; }

    //    [Required, MaxLength(100)]
    //    public string? Name { get; set; }

    //    public decimal Bouns { get; set; }

    //    public decimal Salary { get; set; }

    //    [MaxLength(200)]
    //    public string Adress { get; set; }

    //    public decimal HourRate { get; set; }

    //    [Column("DepartmentId")]
    //    public int Dept_ID { get; set; }
    //}

    //[Table("Course")]
    //public class Course
    //{
    //    [Key]
    //    public int ID { get; set; }

    //    public int Duration { get; set; }

    //    [Required, MaxLength(100)]
    //    public string Name { get; set; }

    //    [MaxLength(250)]
    //    public string Description { get; set; }

    //    [Column("TopicId")]
    //    public int Top_ID { get; set; }
    //}

    //[Table("Topic")]
    //public class Topic
    //{
    //    [Key]
    //    public int ID { get; set; }

    //    [Required, MaxLength(100)]
    //    public string Name { get; set; }
    //}

    //[Table("Stud_Course")]
    //public class Stud_Course
    //{
    //    [Key, Column(Order = 1)]
    //    public int stud_ID { get; set; }


    //    public int Course_ID { get; set; }

    //    [MaxLength(10)]
    //    public string Grade { get; set; }
    //}

    //[Table("Course_Inst")]
    //public class Course_Inst
    //{
    //    [Key, Column(Order = 1)]
    //    public int inst_ID { get; set; }


    //    public int Course_ID { get; set; }

    //    [MaxLength(100)]
    //    public string evaluate { get; set; }
    //}





    //public class ITIDbContext : DbContext
    //{
    //    public ITIDbContext() : base() { }

    //    public DbSet<Student> Students { get; set; }
    //    public DbSet<Department> Departments { get; set; }
    //    public DbSet<Instructor> Instructors { get; set; }
    //    public DbSet<Course> Courses { get; set; }
    //    public DbSet<Topic> Topics { get; set; }
    //    public DbSet<Stud_Course> StudCourses { get; set; }
    //    public DbSet<Course_Inst> CourseInsts { get; set; }
    //}
    #endregion

}
