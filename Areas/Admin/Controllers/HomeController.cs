using Digimedia.Areas.Admin.Utilities.Extensions;
using Digimedia.DAL;
using Digimedia.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Digimedia.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class HomeController : Controller
    {
        private readonly AppDbContext _context;
        public readonly IWebHostEnvironment _env;
        public HomeController(AppDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        public IActionResult Index()
        {
            List<Project> projects = _context.projects.ToList();
            return View(projects);
            
        }
        
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create(Project project)
        {
            if(project.Photo==null)
            {
                ModelState.AddModelError("Photo", "Image is required");
            }
            if(!ModelState.IsValid)
            {
                return View(project);
            }
            if(!project.Photo.ValidateType("image/"))
            {
                ModelState.AddModelError("Photo", "This image is not valid");
                return View(project);
            }
            if(project.Photo.ValidateSize(Filesize.Mb, 5))
            {
                ModelState.AddModelError("Photo","The size of image cannot be larger than 5 Mb");
                return View(project);   
            }
            string folder = Path.Combine(_env.WebRootPath, "images");
            string filename = Guid.NewGuid().ToString() + project.Photo.FileName;
            string fullpath = Path.Combine(folder, filename);
            using(FileStream fs =new FileStream(fullpath, FileMode.Create))
            {
                await project.Photo.CopyToAsync(fs);
            }
            project.Image = filename;
            await _context.projects.AddAsync(project);
            await _context.SaveChangesAsync();
            return RedirectToAction("Index");
        }
        public async Task<IActionResult> Update(int? id)

        {
            if(id== null || id<1)
            {
                return BadRequest();
            }
             Project project= await _context.projects.FirstOrDefaultAsync(p=> p.Id==id);
            if(project is null)
            {
                return NotFound();
            }
            return View(project);   
        }
        [HttpPost]
        public async Task<IActionResult> Update(int? id , Project project)
        {
            if (id == null || id < 1)
            {
                return BadRequest();
            }
            Project exists = await _context.projects.FirstOrDefaultAsync(p => p.Id == id);
            if (exists is null)
            {
                return NotFound();
            }
            if(ModelState.IsValid)
            {
                return View(project);
            }
            bool result= await _context.projects.AnyAsync(p => p.Id!=id && p.Name==project.Name);
            if(result) 
            {
                ModelState.AddModelError("Name", "this name exists in system");
                return View(project);
            }
            exists.Name = project.Name;
            exists.Description = project.Description;
           
            await _context.SaveChangesAsync();
            return RedirectToAction("Index");

        }
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null || id < 1)
            {
                return BadRequest();
            }
            Project project = await _context.projects.FirstOrDefaultAsync(p => p.Id == id);
            if (project is null)
            {
                return NotFound();
            }
           
            _context.projects.Remove(project);
            await _context.SaveChangesAsync();
            return RedirectToAction("Index");

        }
        public async Task<IActionResult> Detail(int? id)
        {

            if (id == null || id < 1)
            {
                return BadRequest();
            }
            Project project = await _context.projects.FirstOrDefaultAsync(p => p.Id == id);
            if (project is null)
            {
                return NotFound();
            }
            return View(project);

        }
    }
}
