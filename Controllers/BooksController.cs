using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TodoApi.Models;
using TodoApi.Services;

namespace TodoApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize] // Tous les endpoints nécessitent d'être connecté
    public class BooksController : ControllerBase
    {
        private readonly BooksService _booksService;

        public BooksController(BooksService booksService)
        {
            _booksService = booksService;
        }

        // GET api/books — accessible à tous les utilisateurs connectés
        [HttpGet]
        public async Task<List<Book>> Get() =>
            await _booksService.GetAsync();

        // GET api/books/{id} — accessible à tous les utilisateurs connectés
        [HttpGet("{id:length(24)}")]
        public async Task<ActionResult<Book>> Get(string id)
        {
            var book = await _booksService.GetAsync(id);
            if (book is null)
                return NotFound();
            return book;
        }

        // POST api/books — admin seulement
        [HttpPost]
        [Authorize(Roles = "admin")]
        public async Task<IActionResult> Post([FromBody] Book newBook)
        {
            await _booksService.CreateAsync(newBook);
            return CreatedAtAction(nameof(Get), new { id = newBook.Id }, newBook);
        }

        // PUT api/books/{id} — admin seulement
        [HttpPut("{id:length(24)}")]
        [Authorize(Roles = "admin")]
        public async Task<IActionResult> Update(string id, [FromBody] Book updatedBook)
        {
            var book = await _booksService.GetAsync(id);
            if (book is null)
                return NotFound();

            updatedBook.Id = book.Id;
            await _booksService.UpdateAsync(id, updatedBook);
            return NoContent();
        }

        // DELETE api/books/{id} — admin seulement
        [HttpDelete("{id:length(24)}")]
        [Authorize(Roles = "admin")]
        public async Task<IActionResult> Delete(string id)
        {
            var book = await _booksService.GetAsync(id);
            if (book is null)
                return NotFound();

            await _booksService.RemoveAsync(id);
            return NoContent();
        }
    }
}