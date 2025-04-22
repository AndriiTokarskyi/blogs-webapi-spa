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

namespace BlogsApp.Web.Controllers
{
    [Route("api/[controller]")]
    public class PostsController : ControllerBase
    {
        private readonly BlogsDbContext _db;

        public PostsController(BlogsDbContext dbContext)
        {
            _db = dbContext;
        }

        // GET: api/Posts
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Post>>> GetPosts()
        {
            return Ok(await _db.Posts.ToListAsync());
        }

        // GET: api/Posts/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Post>> GetPost(Guid id)
        {
            var post = await _db.Posts.FindAsync(id);

            if (post == null)
            {
                return NotFound();
            }

            return post;
        }

        // PATCH: api/Posts/5
        [HttpPatch("{id}")]
        public async Task<IActionResult> PatchPost(Guid id, [FromBody] Post postUpdate)
        {
            if (id != postUpdate.Id)
            {
                return BadRequest();
            }

            var post = await _db.Posts.FindAsync(id);
            if (post == null)
            {
                return NotFound();
            }

            // Update properties
            post.Title = postUpdate.Title;
            post.Content = postUpdate.Content;
            // Add other properties as needed

            _db.Entry(post).State = EntityState.Modified;

            try
            {
                await _db.SaveChangesAsync();
            }
            catch (Exception)
            {
                if (!PostExists(id))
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

        // POST: api/Posts
        [HttpPost]
        public async Task<ActionResult<Post>> PostPost([FromBody] Post post)
        {
            post.Id = Guid.NewGuid();

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            post.Content += $" (Created on OS: {RuntimeInformation.OSDescription}, Framework: {RuntimeInformation.FrameworkDescription})";

            _db.Posts.Add(post);
            await _db.SaveChangesAsync();

            return CreatedAtAction(nameof(GetPost), new { id = post.Id }, post);
        }

        // DELETE: api/Posts/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeletePost(Guid id)
        {
            var post = await _db.Posts.FindAsync(id);
            if (post == null)
            {
                return NotFound();
            }

            _db.Posts.Remove(post);
            await _db.SaveChangesAsync();

            return NoContent();
        }

        // GET: api/Posts/5/Blog
        [HttpGet("{id}/Blog")]
        public async Task<ActionResult<Blog>> GetBlog(Guid id)
        {
            var post = await _db.Posts.Include(p => p.Blog).FirstOrDefaultAsync(p => p.Id == id);

            if (post == null)
            {
                return NotFound();
            }

            return post.Blog;
        }

        private bool PostExists(Guid id)
        {
            return _db.Posts.Any(e => e.Id == id);
        }
    }
}