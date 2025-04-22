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
        private readonly BlogsDbContext _db;

        public ApiBlogsController(BlogsDbContext dbContext)
        {
            _db = dbContext;
        }

        [HttpGet]
        public async Task<IHttpActionResult> Get()
        {
            return Ok(await _db.Blogs.ToListAsync());
        }

        [Route("api/blogs/{id}")]
        [HttpGet]
        public async Task<IHttpActionResult> Get(Guid id)
        {
            var blog = await _db.Blogs
                    .FirstOrDefaultAsync(e => e.Id == id);
            if (blog == null)
                return NotFound();
            return Ok(blog);
        }

        [HttpPost]
        public async Task<IHttpActionResult> Post(Blog blog)
        {
            _db.Blogs.Add(blog);
            await _db.SaveChangesAsync();
            return Ok(blog);
        }

        [HttpDelete]
        public async Task<IHttpActionResult> Delete(Guid id)
        {
            var blog = await _db.Blogs
                .FirstOrDefaultAsync(e => e.Id == id);
            if (blog == null)
                return NotFound();
            _db.Blogs.Remove(blog);
            await _db.SaveChangesAsync();
            return Ok();
        }

        [HttpPut]
        public async Task<IHttpActionResult> Put(Guid id, Blog blog)
        {
            if (id != blog.Id)
                return BadRequest();

            _db.Entry(blog).State = EntityState.Modified;
            await _db.SaveChangesAsync();
            return Ok(blog);
        }
    }
}
