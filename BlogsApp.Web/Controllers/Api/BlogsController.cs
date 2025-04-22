using System;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using BlogsApp.Core;
using BlogsApp.Core.Models;
using Microsoft.AspNetCore.Mvc;


namespace BlogsApp.Web.Controllers.Api
{
    [Route("api/blogs")]
[ApiController]    public class ApiBlogsController :ControllerBase    {
        private readonly BlogsDbContext _db;

        public ApiBlogsController(BlogsDbContext dbContext)
        {
            _db = dbContext;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            return Ok(await _db.Blogs.ToListAsync());
        }

        [Route("api/blogs/{id}")]
        [HttpGet]
        public async Task<IActionResult> Get(Guid id)
        {
            var blog = await _db.Blogs
                    .FirstOrDefaultAsync(e => e.Id == id);
            if (blog == null)
                return NotFound();
            return Ok(blog);
        }

        [HttpPost]
        public async Task<IActionResult> Post(Blog blog)
        {
            _db.Blogs.Add(blog);
            await _db.SaveChangesAsync();
            return Ok(blog);
        }

        [HttpDelete]
        public async Task<IActionResult> Delete(Guid id)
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
        public async Task<IActionResult> Put(Guid id, Blog blog)
        {
            if (id != blog.Id)
                return BadRequest();

            _db.Entry(blog).State = EntityState.Modified;
            await _db.SaveChangesAsync();
            return Ok(blog);
        }
    }
}
