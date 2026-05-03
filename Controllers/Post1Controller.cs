using gymblog1.Models;
using System;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace gymblog1.Controllers
{
    [Authorize]
    public class PostController : Controller
    {
        private readonly PostService _service = new PostService();

        [AllowAnonymous]
        public ActionResult Index(string search, string sort, int page = 1)
        {
            var posts = _service.GetAll(search, sort, page);
            return View(posts);
        }

        public ActionResult Details(int id)
        {
            var post = _service.GetById(id);
            return View(post);
        }

        public ActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public ActionResult Create(Post post, HttpPostedFileBase image)
        {
            if (image != null && image.ContentLength > 0)
            {
                var fileName = Guid.NewGuid().ToString() + Path.GetExtension(image.FileName);
                var directoryPath = Server.MapPath("~/images");

                // Provjeri postoji li folder images, ako ne - kreiraj ga
                if (!Directory.Exists(directoryPath))
                    Directory.CreateDirectory(directoryPath);

                var path = Path.Combine(directoryPath, fileName);
                image.SaveAs(path);

                post.ImagePath = "/images/" + fileName;
            }

            post.CreatedAt = DateTime.Now;
            _service.Add(post);
            return RedirectToAction("Index");
        }

        public ActionResult Like(int id)
        {
            _service.Like(id);
            return RedirectToAction("Index");
        }
    }
}