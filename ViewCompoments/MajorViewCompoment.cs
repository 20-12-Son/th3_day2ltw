using Microsoft.AspNetCore.Mvc;
using th3_day2ltw.Models;
using th3_day2ltw.Data;
namespace th3_day2ltw.ViewCompoments
{
    public class MajorViewCompoment: ViewComponent
    {
        SchoolContext db;
        List<Major> majors;
        public MajorViewCompoment(SchoolContext _context)
        {
            db = _context;
            majors = db.Majors.ToList();
        }
        public async Task<IViewComponentResult> InvokeAsync()
        {
            return View( majors); 
        }
    }
}
