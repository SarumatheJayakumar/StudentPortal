using StudentPortal.web.Models.Entities;

namespace StudentPortal.web.Data
{
    public static class DbSeeder
    {
        public static void Seed(ApplicationDbContext context)
        {
            
                var students = new List<Student>
                {
                    new Student { Id = Guid.NewGuid(), Name = "Arjun Patel", School = "National High School", Gender = "Male", BirthDate = new DateTime(2006, 9, 18), Progress = "Excellent" },
                new Student { Id = Guid.NewGuid(), Name = "Aishu", School = "Venus School", Gender = "Female", BirthDate = new DateTime(2001, 9, 15), Progress = "Completed" },
                new Student { Id = Guid.NewGuid(), Name = "Jeni", School = "Gell School", Gender = "Female", BirthDate = new DateTime(2000, 10, 17), Progress = "Completed" },
                new Student { Id = Guid.NewGuid(), Name = "Saru", School = "St. Joseph", Gender = "Female", BirthDate = new DateTime(2001, 8, 10), Progress = "Pending" },
                new Student { Id = Guid.NewGuid(), Name = "Jane Smith", School = "Greenfield Academy", Gender = "Female", BirthDate = new DateTime(2007, 3, 14), Progress = "Good" },
                new Student { Id = Guid.NewGuid(), Name = "John Doe", School = "Sunrise High School", Gender = "Male", BirthDate = new DateTime(2006, 5, 10), Progress = "Excellent" },
                new Student { Id = Guid.NewGuid(), Name = "Priya Sharma", School = "Modern Public School", Gender = "Female", BirthDate = new DateTime(2007, 1, 5), Progress = "Good" },
                new Student { Id = Guid.NewGuid(), Name = "Michael Brown", School = "Riverdale School", Gender = "Male", BirthDate = new DateTime(2005, 11, 22), Progress = "Average" },

                // Additional 42 students
                new Student { Id = Guid.NewGuid(), Name = "Rohit Kumar", School = "Sunrise High School", Gender = "Male", BirthDate = new DateTime(2006, 2, 12), Progress = "Good" },
                new Student { Id = Guid.NewGuid(), Name = "Ananya Singh", School = "Greenfield Academy", Gender = "Female", BirthDate = new DateTime(2007, 4, 9), Progress = "Excellent" },
                new Student { Id = Guid.NewGuid(), Name = "Vikram Joshi", School = "Riverdale School", Gender = "Male", BirthDate = new DateTime(2005, 12, 30), Progress = "Pending" },
                new Student { Id = Guid.NewGuid(), Name = "Neha Verma", School = "Modern Public School", Gender = "Female", BirthDate = new DateTime(2006, 7, 21), Progress = "Completed" },
                new Student { Id = Guid.NewGuid(), Name = "Karan Mehta", School = "National High School", Gender = "Male", BirthDate = new DateTime(2006, 10, 11), Progress = "Good" },
                new Student { Id = Guid.NewGuid(), Name = "Simran Kaur", School = "Venus School", Gender = "Female", BirthDate = new DateTime(2007, 2, 28), Progress = "Excellent" },
                new Student { Id = Guid.NewGuid(), Name = "Aditya Rao", School = "Gell School", Gender = "Male", BirthDate = new DateTime(2005, 5, 19), Progress = "Average" },
                new Student { Id = Guid.NewGuid(), Name = "Isha Sharma", School = "St. Joseph", Gender = "Female", BirthDate = new DateTime(2006, 3, 5), Progress = "Pending" },
                new Student { Id = Guid.NewGuid(), Name = "Ankit Gupta", School = "Sunrise High School", Gender = "Male", BirthDate = new DateTime(2006, 8, 17), Progress = "Good" },
                new Student { Id = Guid.NewGuid(), Name = "Pooja Reddy", School = "Greenfield Academy", Gender = "Female", BirthDate = new DateTime(2007, 6, 14), Progress = "Completed" },
                new Student { Id = Guid.NewGuid(), Name = "Rahul Sharma", School = "Riverdale School", Gender = "Male", BirthDate = new DateTime(2005, 9, 23), Progress = "Excellent" },
                new Student { Id = Guid.NewGuid(), Name = "Sneha Verma", School = "Modern Public School", Gender = "Female", BirthDate = new DateTime(2006, 12, 1), Progress = "Good" },
                new Student { Id = Guid.NewGuid(), Name = "Aman Singh", School = "National High School", Gender = "Male", BirthDate = new DateTime(2006, 11, 7), Progress = "Pending" },
                new Student { Id = Guid.NewGuid(), Name = "Riya Kapoor", School = "Venus School", Gender = "Female", BirthDate = new DateTime(2007, 5, 3), Progress = "Excellent" },
                new Student { Id = Guid.NewGuid(), Name = "Siddharth Jain", School = "Gell School", Gender = "Male", BirthDate = new DateTime(2005, 4, 16), Progress = "Good" },
                new Student { Id = Guid.NewGuid(), Name = "Tanya Mehra", School = "St. Joseph", Gender = "Female", BirthDate = new DateTime(2006, 9, 9), Progress = "Completed" },
                new Student { Id = Guid.NewGuid(), Name = "Raghav Kumar", School = "Sunrise High School", Gender = "Male", BirthDate = new DateTime(2006, 6, 20), Progress = "Excellent" },
                new Student { Id = Guid.NewGuid(), Name = "Anjali Sharma", School = "Greenfield Academy", Gender = "Female", BirthDate = new DateTime(2007, 8, 11), Progress = "Good" },
                new Student { Id = Guid.NewGuid(), Name = "Vivek Reddy", School = "Riverdale School", Gender = "Male", BirthDate = new DateTime(2005, 7, 2), Progress = "Pending" },
                new Student { Id = Guid.NewGuid(), Name = "Shreya Kapoor", School = "Modern Public School", Gender = "Female", BirthDate = new DateTime(2006, 1, 25), Progress = "Completed" },
                new Student { Id = Guid.NewGuid(), Name = "Rohit Singh", School = "National High School", Gender = "Male", BirthDate = new DateTime(2006, 3, 12), Progress = "Good" },
                new Student { Id = Guid.NewGuid(), Name = "Nikita Sharma", School = "Venus School", Gender = "Female", BirthDate = new DateTime(2007, 4, 18), Progress = "Excellent" },
                new Student { Id = Guid.NewGuid(), Name = "Kunal Mehta", School = "Gell School", Gender = "Male", BirthDate = new DateTime(2005, 2, 14), Progress = "Average" },
                new Student { Id = Guid.NewGuid(), Name = "Sana Reddy", School = "St. Joseph", Gender = "Female", BirthDate = new DateTime(2006, 11, 30), Progress = "Pending" },
                new Student { Id = Guid.NewGuid(), Name = "Abhishek Kumar", School = "Sunrise High School", Gender = "Male", BirthDate = new DateTime(2006, 5, 5), Progress = "Excellent" },
                new Student { Id = Guid.NewGuid(), Name = "Meera Singh", School = "Greenfield Academy", Gender = "Female", BirthDate = new DateTime(2007, 6, 19), Progress = "Good" },
                new Student { Id = Guid.NewGuid(), Name = "Devansh Sharma", School = "Riverdale School", Gender = "Male", BirthDate = new DateTime(2005, 8, 8), Progress = "Pending" },
                new Student { Id = Guid.NewGuid(), Name = "Ishita Kapoor", School = "Modern Public School", Gender = "Female", BirthDate = new DateTime(2006, 9, 27), Progress = "Completed" },
                new Student { Id = Guid.NewGuid(), Name = "Aarav Patel", School = "National High School", Gender = "Male", BirthDate = new DateTime(2006, 12, 15), Progress = "Good" },
                new Student { Id = Guid.NewGuid(), Name = "Diya Sharma", School = "Venus School", Gender = "Female", BirthDate = new DateTime(2007, 1, 9), Progress = "Excellent" },
                new Student { Id = Guid.NewGuid(), Name = "Ritesh Jain", School = "Gell School", Gender = "Male", BirthDate = new DateTime(2005, 3, 22), Progress = "Average" },
                new Student { Id = Guid.NewGuid(), Name = "Kavya Reddy", School = "St. Joseph", Gender = "Female", BirthDate = new DateTime(2006, 7, 13), Progress = "Pending" },
                new Student { Id = Guid.NewGuid(), Name = "Yash Sharma", School = "Sunrise High School", Gender = "Male", BirthDate = new DateTime(2006, 10, 28), Progress = "Excellent" },
                new Student { Id = Guid.NewGuid(), Name = "Anika Mehra", School = "Greenfield Academy", Gender = "Female", BirthDate = new DateTime(2007, 2, 5), Progress = "Good" },
                new Student { Id = Guid.NewGuid(), Name = "Aditya Singh", School = "Riverdale School", Gender = "Male", BirthDate = new DateTime(2005, 11, 12), Progress = "Pending" },
                new Student { Id = Guid.NewGuid(), Name = "Rhea Kapoor", School = "Modern Public School", Gender = "Female", BirthDate = new DateTime(2006, 4, 2), Progress = "Completed" },
                new Student { Id = Guid.NewGuid(), Name = "Arnav Patel", School = "National High School", Gender = "Male", BirthDate = new DateTime(2006, 6, 6), Progress = "Good" },
                new Student { Id = Guid.NewGuid(), Name = "Sanya Sharma", School = "Venus School", Gender = "Female", BirthDate = new DateTime(2007, 8, 23), Progress = "Excellent" },
                
                };

                context.Students.AddRange(students);
                context.SaveChanges();
            
        }
    }
}
