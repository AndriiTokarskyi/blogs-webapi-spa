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

        // GET: odata/Blogs
        [EnableQuery]
        public IQueryable<Blog> GetBlogs()
        {
            return _db.Blogs;
        }

        // GET: odata/Blogs(5)
        [EnableQuery]
        public SingleResult<Blog> GetBlog(Guid key)
        {
            return SingleResult.Create(_db.Blogs.Where(b => b.Id == key));
        }

        // PATCH: odata/Blogs1(5)
        [AcceptVerbs("PATCH", "MERGE")]
        public async Task<IActionResult> Patch(Guid key, Delta<Blog> patch)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var blog = await _db.Blogs.FindAsync(key);
            if (blog == null)
            {
                return NotFound();
            }

            patch.Patch(blog);
            _db.Entry(blog).State = EntityState.Modified;

            await _db.SaveChangesAsync();

            return Ok(blog);
        }

        // POST: odata/Blogs
        public async Task<IActionResult> Post([FromBody] Blog blog)
        {
            blog.Id = Guid.NewGuid();

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            _db.Blogs.Add(blog);
            await _db.SaveChangesAsync();

            return Created(Url.Action(nameof(GetBlog), new { key = blog.Id }), blog);
        }

        // DELETE: odata/Blogs(5)
        public async Task<IActionResult> Delete(Guid key)
        {
            var entity = await _db.Blogs.FindAsync(key);
            if (entity == null)
            {
                return NotFound();
            }

            _db.Blogs.Remove(entity);
            await _db.SaveChangesAsync();

            return StatusCode(StatusCodes.Status200OK);
        }

    }
}