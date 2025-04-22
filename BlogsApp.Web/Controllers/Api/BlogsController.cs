using System;
using System.Data.Entity;
using System.Threading.Tasks;
using System.Web.Http;
using BlogsApp.Core;
using BlogsApp.Core.Models;

namespace BlogsApp.Web.Controllers.Api
{
    [Route("api/blogs")]
    public class ApiBlogsController : ApiController
    {
        private readonly ContextFactory _contextFactory;

        public ApiBlogsController(ContextFactory contextFactory)
        {
            _contextFactory = contextFactory;
        }

        [HttpGet]
        public async Task<IHttpActionResult> Get()
        {
            using (var db = _contextFactory.GetContext<BlogsDbContext>())
            {
                return Ok(await db.Blogs.ToListAsync());
            }
        }

        [Route("api/blogs/{id}")]
        [HttpGet]
        public async Task<IHttpActionResult> Get(Guid id)
        {
            using (var db = _contextFactory.GetContext<BlogsDbContext>())
            {
                var blog = await db.Blogs
                    .FirstOrDefaultAsync(e => e.Id == id);
                if (blog == null)
                    return NotFound();
                return Ok(blog);
            }
        }

        [HttpPost]
        public async Task<IHttpActionResult> Post(Blog blog)
        {
            using (var db = _contextFactory.GetContext<BlogsDbContext>())
            {
                db.Blogs.Add(blog);
                await db.SaveChangesAsync();
                return Ok(blog);
            }
        }

        [HttpDelete]
        public async Task<IHttpActionResult> Delete(Guid id)
        {
            using (var db = _contextFactory.GetContext<BlogsDbContext>())
            {
                var blog = await db.Blogs
                    .FirstOrDefaultAsync(e => e.Id == id);
                if (blog == null)
                    return NotFound();
                db.Blogs.Remove(blog);
                await db.SaveChangesAsync();
                return Ok();
            }
        }

        [HttpPut]
        public async Task<IHttpActionResult> Put(Guid id, Blog blog)
        {
            if (id != blog.Id)
                return BadRequest();
            using (var db = _contextFactory.GetContext<BlogsDbContext>())
            {
                db.Entry(blog).State = EntityState.Modified;
                await db.SaveChangesAsync();
                return Ok(blog);
            }
        }

    }
}
