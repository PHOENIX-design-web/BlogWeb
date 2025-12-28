using BlogWeb.Data;
using BlogWeb.Models;
using BlogWeb.Models.ViewModel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace BlogWeb.Controllers
{
    public class PostController : Controller
    {
        private readonly AppDbContext _Context;
        private readonly IWebHostEnvironment _webHostEnvironment;
        private readonly string[] _allowExtention = { ".JPG", ".PNG", ".JPEG" };
        public PostController(AppDbContext Context , IWebHostEnvironment webHostEnvironment)
        {
            _Context = Context;
            _webHostEnvironment= webHostEnvironment;
        }
        [HttpGet]
        public IActionResult Index(int? CategoryId)
        {
            var PostQuery=_Context.Posts.Include(p=>p.Category).AsQueryable();
            if(CategoryId.HasValue)
            {
                PostQuery = PostQuery.Where(p => p.CategoryId == CategoryId);

            }
            var posts=PostQuery.ToList();
            ViewBag.CategoryId =_Context.Categories.ToList();

            return View(posts);
        }
        [HttpGet]
        public async Task<IActionResult> Detail(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }
            var post = await _Context.Posts
                .Include(p => p.Category)
                .Include(p => p.Comments)
                .FirstOrDefaultAsync(p => p.PostId == id);
            if (post == null)
            {
                return NotFound();
            }
            return View(post);
        }

        [HttpGet]
        [Authorize(Roles = "Admin, Author")]

        public IActionResult Create()
        {

            var postViewModel = new PostViewModel();
            postViewModel.Category = _Context.Categories.Select(c =>
            new SelectListItem
            {
                Value = c.CategoryId.ToString(),
                Text = c.Name,
            }
            ).ToList();
            return View(postViewModel);
        }
        [HttpPost]
        [Authorize(Roles = "Admin,Author")]

        public async Task<IActionResult> Create(PostViewModel postViewModel)
        {
            if (ModelState.IsValid)
            {
                var InputFileExtension = Path.GetExtension(postViewModel.FeatureImage.FileName).ToLower();
                bool IsAllowed = _allowExtention.Contains(InputFileExtension);
                if (IsAllowed)
                {
                    ModelState.AddModelError("", "Invalid Image Format.Allowed Format are .Jpg,.png,.Jpeg");
                    return View(postViewModel);
                }
               postViewModel.Post.FeatureImagePath= await UploadFileFolder(postViewModel.FeatureImage);
               await _Context.Posts.AddAsync(postViewModel.Post);
               await _Context.SaveChangesAsync();
                return RedirectToAction("Index");
            }
            postViewModel.Category = _Context.Categories.Select(c =>
          new SelectListItem
          {
              Value = c.CategoryId.ToString(),
              Text = c.Name,
          }
          ).ToList();
            return View(postViewModel);
        }
        [HttpGet]
        [Authorize(Roles = "Admin")]

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var post = await _Context.Posts.FirstOrDefaultAsync(p=>p.PostId==id);
            if (post == null)
            {
                return NotFound();
            }
            EditPost editPost = new EditPost
            {
                Post = post,
                Category = _Context.Categories.Select(c =>
                new SelectListItem
                {
                    Value = c.CategoryId.ToString(),
                    Text = c.Name,
                }
                ).ToList()
            };
            return View(editPost);
        }
        [HttpPost]
        [Authorize(Roles = "Admin")]

        public async Task<IActionResult> Edit(EditPost editPost)
        {
            if(!ModelState.IsValid)
            {
                return View(editPost);
            }

                var post = await _Context.Posts.AsNoTracking().FirstOrDefaultAsync(p => p.PostId == editPost.Post.PostId);
                if (post == null)
                {
                    return NotFound();
                }
            if (editPost.FeatureImage != null)
            {
                var InputFileExtension = Path.GetExtension(editPost.FeatureImage.FileName).ToLower();
                bool IsAllowed = _allowExtention.Contains(InputFileExtension);
                if (IsAllowed)
                {
                    ModelState.AddModelError("", "Invalid Image Format.Allowed Format are .Jpg,.png,.Jpeg");
                    return View(editPost);
                }
                var existingfilepath = Path.Combine(_webHostEnvironment.WebRootPath, "Images", Path.GetFileName(post.FeatureImagePath));
                if (System.IO.File.Exists(existingfilepath))
                {
                    System.IO.File.Delete(existingfilepath);
                }
                editPost.Post.FeatureImagePath =await UploadFileFolder(editPost.FeatureImage);
            }
            else
            {
                editPost.Post.FeatureImagePath = post.FeatureImagePath;
            }
            _Context.Posts.Update(editPost.Post);
            await _Context.SaveChangesAsync();
            return RedirectToAction("Index");

        }
        [HttpGet]
        [Authorize(Roles = "Admin")]

        public async Task<IActionResult> Delete(int id)
        {
            var post =await _Context.Posts.FirstOrDefaultAsync(p => p.PostId == id);
            if (post == null)
            {
                return NotFound();
            }
            return View(post);
        }
        [HttpPost]
        [Authorize(Roles = "Admin")]

        public async Task<IActionResult> DeleteConfirm(int id )
        {
            var posts = await _Context.Posts.FirstOrDefaultAsync(p=>p.PostId==id);



            if (!string.IsNullOrEmpty( posts.FeatureImagePath))
            {
                var existingfilepath = Path.Combine(
                    _webHostEnvironment.WebRootPath,
                    "Images",
                    Path.GetFileName(posts.FeatureImagePath)
                );
                if (System.IO.File.Exists(existingfilepath))
                {
                    System.IO.File.Delete(existingfilepath);
                }
            }

            _Context.Posts.Remove(posts);
            await _Context.SaveChangesAsync();

            return RedirectToAction("Index");
        }
        [Authorize]

        public JsonResult AddComment([FromBody]CommentMv comment)
        {
            comment.CommentDate=DateTime.Now;
            _Context.Comments.Add(comment);
            _Context.SaveChanges();
            return Json(new
            {
                //success = true,
                userName = comment.UserName,
                commentDate = comment.CommentDate.ToString("yyyy-MM-dd  "),
                content = comment.Content
            });
        }
        private async Task<string> UploadFileFolder(IFormFile file)
        {
           var InputFileExtension= Path.GetExtension(file.FileName);
            var filename=Guid.NewGuid().ToString()+ InputFileExtension;
            var wwwRootPath=_webHostEnvironment.WebRootPath;
            var ImageFolderPath=Path.Combine(wwwRootPath, "Images");
            if(!Directory.Exists(ImageFolderPath))
            {
                Directory.CreateDirectory(ImageFolderPath);
            }
            var filepath = Path.Combine(ImageFolderPath, filename);
            try
            {
                await using(var fileStream=new FileStream(filepath,FileMode.Create))
                {
                    await file.CopyToAsync(fileStream);
                }
            }
            catch(Exception ex) 
            {
                return "Error Uploading Image:" +ex.Message;
            }
            return "/Images/" + filename;
        }
    }
}

