using System;

namespace StudentPortal.web.Models
{
    public class AddStudentViewModel
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string School { get; set; }
        public string Gender { get; set; }
        public DateTime BirthDate { get; set; }
        public string Progress { get; set; }
    }
}
