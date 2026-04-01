using api.Data;
using api.Models;

namespace api.Services
{
    public class markservice
    {
        private readonly AppDbContext _context;

        public markservice(AppDbContext context)
        {
            _context = context;
        }

        public List<student> GetAllMarks()
        {
            return _context.marks.ToList();
        }

        public student? Getmarksbyid(int id)
        {
            return _context.marks.FirstOrDefault(s => s.id == id);
        }

        public student Addmarks(student marks)
        {
            marks.markone_double = marks.markone * 2;
            marks.marktwo_double = marks.marktwo * 2;

            _context.marks.Add(marks);
            _context.SaveChanges();
            return marks;
        }
    }
}