using EFCoreAssignment01.Models01;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFCoreAssignment01.Contexts
{
    public class ITIDbContext : DbContext
    {
        public ITIDbContext()
        {

        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=.; database=CoursCenterDbD01; trusted_connection=true; TrustServerCertificate=true; ");
        }

       
            public DbSet<Student> Students { get; set; }
            public DbSet<Department> Departments { get; set; }
            public DbSet<Instructor> Instructors { get; set; }
            public DbSet<Course> Courses { get; set; }
            public DbSet<Topic> Topics { get; set; }
            public DbSet<Stud_Course> StudCourses { get; set; }
            public DbSet<Course_Inst> CourseInsts { get; set; }
        

    }
}

