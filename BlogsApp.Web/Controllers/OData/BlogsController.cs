using System;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using Microsoft.AspNetCore.OData.Query;
using Microsoft.AspNetCore.OData.Routing.Controllers;
using Microsoft.AspNetCore.OData.Results;
using Microsoft.AspNetCore.OData.Deltas;
using BlogsApp.Core;
using BlogsApp.Core.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace BlogsApp.Web.Controllers.OData
{
    public class BlogsController : ODataController
    {
        private readonly BlogsDbContext _db;

        public BlogsController(BlogsDbContext dbContext)
        {
            _db = dbContext;
        }

        // GET: api/Blogs
        [EnableQuery]
        public IQueryable<Blog> GetBlogs()
        {
            return _db.Blogs;
        }

        // GET: api/Blogs/5
        [HttpGet("{id}")]
        [EnableQuery]
        public async Task<ActionResult<Blog>> GetBlog(Guid id)
        {
            var blog = await _db.Blogs.FindAsync(id);

            if (blog == null)
            {
                return NotFound();
            }

            return blog;
        }

        // PATCH: api/Blogs/5
        [HttpPatch("{id}")]
        public async Task<IActionResult> PatchBlog(Guid id, [FromBody] Blog blogUpdate)
        {
            if (id != blogUpdate.Id)
            {
                return BadRequest();
            }

            _db.Entry(blogUpdate).State = EntityState.Modified;

            try
            {
                await _db.SaveChangesAsync();
            }
            catch (Exception)
            {
                if (!BlogExists(id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return NoContent();
        }

        // POST: api/Blogs
        [HttpPost]
        public async Task<ActionResult<Blog>> PostBlog( [FromBody] Blog blog)
        {
            blog.Id = Guid.NewGuid();
            _db.Blogs.Add(blog);
            await _db.SaveChangesAsync();

            return CreatedAtAction(nameof(GetBlog), new { id = blog.Id }, blog);
        }

        // DELETE: api/Blogs/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteBlog(Guid id)
        {
            var blog = await _db.Blogs.FindAsync(id);
            if (blog == null)
            {
                return NotFound();
            }

            _db.Blogs.Remove(blog);
            await _db.SaveChangesAsync();

            return NoContent();
        }

        private bool BlogExists(Guid id)
        {
            return _db.Blogs.Any(e => e.Id == id);
        }
    }
}