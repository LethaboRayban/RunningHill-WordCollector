using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WordCollector.Api.Data;
using WordCollector.Shared;

namespace WordCollector.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class WordsController(AppDbContext _context) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<WordEntry>>> GetWords([FromQuery] WordType? type)
    {
        var query =  _context.Words.AsQueryable();

        if (type.HasValue)
        {
            query = query.Where(x => x.WordType == type.Value);
        }

        return Ok(await query.OrderByDescending(w => w.Id).ToListAsync());
    }

    [HttpPost]
    public async Task<ActionResult<WordEntry>> AddWord(WordEntry item)
    {
        try
        {
            item.Word = item.Word.Trim();
            _context.Words.Add(item);
            await _context.SaveChangesAsync();
            return Ok(item);
        }
        catch (DbUpdateException)
        {
            return Conflict($"The word '{item.Word}' already exists.");
        }
        catch (Exception)
        {
            throw; 
        }
       
    }

    [HttpPost("batch")]
    public async Task<IActionResult> SaveBatch(List<WordEntry> entries)
    {
        foreach (var item in entries)
        {
            // if word exists, update 
            var existing = await _context.Words
                .FirstOrDefaultAsync(w => w.Word.ToLower() == item.Word.ToLower());

            if (existing != null)
            {
                existing.WordType = item.WordType;
            }
            else
            {
                _context.Words.Add(new WordEntry
                {
                    Word = item.Word,
                    WordType = item.WordType
                });
            }
        }

        await _context.SaveChangesAsync();
        return Ok();
    }


    [HttpPut]
    public async Task<ActionResult<WordEntry>> EditWord(WordEntry editedWord)
    {
        var wordToEdit = await _context.Words.FindAsync(editedWord.Id);

        if (wordToEdit is null)
            return NotFound();

        editedWord.Word = editedWord.Word.Trim();

        _context.Entry(wordToEdit).CurrentValues.SetValues(editedWord);
        await _context.SaveChangesAsync();

        return Ok(wordToEdit);
    }


    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteWord(int id)
    {
        var word = await _context.Words.FindAsync(id);
        if (word is null) return NotFound();

        _context.Words.Remove(word);
        await _context.SaveChangesAsync();

        return NoContent();
    }

}
