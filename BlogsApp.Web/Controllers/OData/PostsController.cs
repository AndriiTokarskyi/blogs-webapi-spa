using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using System.Net;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using BlogsApp.Core;
using BlogsApp.Core.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.OData.Deltas;
using Microsoft.AspNetCore.OData.Query;
using Microsoft.AspNetCore.OData.Results;

namespace BlogsApp.Web.Controllers
{
    public class PostsController : ControllerBase
    {
        private readonly BlogsDbContext _db;

        public PostsController(BlogsDbContext dbContext)
        {
            _db = dbContext;
        }

        // GET: odata/Posts
        [EnableQuery]
        public IQueryable<Post> GetPosts()
        {
            return _db.Posts;
        }

        // GET: odata/Posts(5)
        [EnableQuery]
        public SingleResult<Post> GetPost(Guid key)
        {
            return SingleResult.Create(_db.Posts.Where(post => post.Id == key));
        }

        // PATCH: odata/Posts(5)
        [AcceptVerbs("PATCH", "MERGE")]
        public async Task<IActionResult> Patch(Guid key, Delta<Post> patch)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var post = await _db.Posts.FindAsync(key);
            if (post == null)
            {
                return NotFound();
            }

            patch.Patch(post);
            _db.Entry(post).State = EntityState.Modified;

            await _db.SaveChangesAsync();

            return Ok(post);
        }

        // POST: odata/Posts
        public async Task<IActionResult> Post([FromBody] Post post)
        {
            post.Id = Guid.NewGuid();

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            post.Content += $" (Created on OS: {RuntimeInformation.OSDescription}, Framework: {RuntimeInformation.FrameworkDescription})";

            _db.Posts.Add(post);
            await _db.SaveChangesAsync();

            return CreatedAtAction(nameof(GetPost), new { key = post.Id }, post);
        }

        // DELETE: odata/Posts(5)
        public async Task<IActionResult> Delete(Guid key)
        {
            Post post = await _db.Posts.FindAsync(key);
            if (post == null)
            {
                return NotFound();
            }

            _db.Posts.Remove(post);
            await _db.SaveChangesAsync();

            return StatusCode(StatusCodes.Status204NoContent);
        }

        // GET: odata/Posts(5)/Blog
        [EnableQuery]
        public SingleResult<Blog> GetBlog(Guid key)
        {
            return SingleResult.Create(_db.Posts.Where(m => m.Id == key).Select(m => m.Blog));
        }

    }
}