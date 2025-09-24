using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentPortal.web.Data;
using StudentPortal.web.Models;
using StudentPortal.web.Models.Entities;
using System.ComponentModel.DataAnnotations;
namespace StudentPortal.web.Controllers
{
    public class StudentController : Controller
    {
        private readonly ApplicationDbContext _applicationDbContext;
        public StudentController(ApplicationDbContext applicationDbContext)
        {
            _applicationDbContext = applicationDbContext;
        }
        [HttpGet]
        public IActionResult Add()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Add(AddStudentViewModel addStudentViewModel)
        {
            var student = new Student
            {
                Name = addStudentViewModel.Name,
                Email = addStudentViewModel.Email,
                Phone = addStudentViewModel.Phone,
                subscribed = addStudentViewModel.subscribed
            };
            await _applicationDbContext.Students.AddAsync(student);
             await _applicationDbContext.SaveChangesAsync();
            return View();
        }
    
        [HttpGet]
        public async Task<IActionResult> List()
        {
            var student = await _applicationDbContext.Students.ToListAsync();
            return View(student);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(Guid id)
        {
           var student =await _applicationDbContext.Students.FindAsync(id);
            return View(student);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(Student viewModel)
        {
           var student =  await _applicationDbContext.Students.FindAsync(viewModel.Id);
           if(student != null)
           {
               student.Name = viewModel.Name;
               student.Email = viewModel.Email;
               student.Phone = viewModel.Phone;
               student.subscribed = viewModel.subscribed;
               await _applicationDbContext.SaveChangesAsync();
               
           }
            return RedirectToAction("List");
        }
        [HttpPost]
        public async Task<IActionResult> Delete(Student viewModel)
        {
            var student = await _applicationDbContext.Students.AsNoTracking().FirstOrDefaultAsync(x=>x.Id == viewModel.Id);
            if(student is not null)
            {
                _applicationDbContext.Students.Remove(viewModel);
                await _applicationDbContext.SaveChangesAsync(); 

            }
            return RedirectToAction("List", "Student");
        }
    }

}
