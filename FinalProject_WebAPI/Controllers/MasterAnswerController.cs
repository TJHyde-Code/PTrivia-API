using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using FinalProject_WebAPI.Data;
using FinalProject_WebAPI.Models;

namespace FinalProject_WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MasterAnswerController : ControllerBase
    {
        private readonly FinalProjectContext _context;

        public MasterAnswerController(FinalProjectContext context)
        {
            _context = context;
        }

        // GET: api/MasterAnswer
        [HttpGet]
        public async Task<ActionResult<IEnumerable<MasterAnswer>>> GetMasterAnswers()
        {
            return await _context.MasterAnswers
                .Include(p => p.Songs)
                .Include(p => p.Question1s)
                .Include(p => p.Question2s)
                .Include(p => p.Question3s)
                .Include(p => p.Question5s)
                .Include(p => p.Proposals)
                .ToListAsync();
        }


        //Read-Only GETs to be used by the app to supply squestions/answers.
        #region App Gets for Questions

        //GET: api/MasterAnswer/randomSong
        /// <summary>
        /// Random Method for Song questions..
        /// First counts how many Question1s we have
        /// Then picks a random index within index range
        /// then grabs that question and returns.
        /// </summary>
        /// <returns></returns>
        [HttpGet("randomSongQ")]
        public async Task<ActionResult<SongDTO>> GetRandomSongQ()
        {

            var count = await _context.Songs.CountAsync();

            if (count == 0)
            {
                return NotFound("No song question found.");
            }

            var skip = new Random().Next(count);

            var question = await _context.Songs.Skip(skip).FirstOrDefaultAsync();

            if (question == null)
            {
                return NotFound("No song question found.");
            }

            var songDTO = new SongDTO
            {
                ID = question.ID,
                Question = question.Question,
                SongAnswer= question.SongAnswer

            };

            return Ok(songDTO);

        }

        //GET: api/MasterAnswer/randomQ1
        /// <summary>
        /// Random Method for question 1.
        /// First counts how many Question1s we have
        /// Then picks a random index within index range
        /// then grabs that question and returns.
        /// </summary>
        /// <returns></returns>
        [HttpGet("randomQ1")]        
        public async Task<ActionResult<Question1DTO>> GetRandomMasterQ1()
        {
            
            var count = await _context.Question1s.CountAsync();

            if (count == 0)
            {
                return NotFound("No Question1 found.");
            }
            
            var skip = new Random().Next(count);
            
            var question = await _context.Question1s.Skip(skip).FirstOrDefaultAsync();

            if (question == null)
            {
                return NotFound("No Question1 found.");
            }

            var question1DTO = new Question1DTO
            {
                ID = question.ID,
                Question = question.Question,
                Q1P1Answer = question.Q1P1Answer,
                Q1P2Answer = question.Q1P2Answer,
                Q1P3Answer = question.Q1P3Answer
            };

            return Ok(question1DTO);

        }


        //GET: api/MasterAnswer/randomQ2
        /// <summary>
        /// Random Method for question 2.
        /// First counts how many Question1s we have
        /// Then picks a random index within index range
        /// then grabs that question and returns.
        /// </summary>
        /// <returns></returns>
        [HttpGet("randomQ2")]
        public async Task<ActionResult<Question2DTO>> GetRandomMasterQ2()
        {

            var count = await _context.Question2s.CountAsync();

            if (count == 0)
            {
                return NotFound("No Question1 found.");
            }

            var skip = new Random().Next(count);

            var question = await _context.Question2s.Skip(skip).FirstOrDefaultAsync();

            if (question == null)
            {
                return NotFound("No Question1 found.");
            }
            var question2DTO = new Question2DTO
            {
                ID = question.ID,
                Question = question.Question,
                Q2P1Answer = question.Q2P1Answer,
                Q2P2Answer = question.Q2P2Answer,
            };

            return Ok(question2DTO);

        }

        //GET: api/MasterAnswer/randomQ3
        /// <summary>
        /// Random Method for question 3.
        /// First counts how many Questiones we have
        /// Then picks a random index within index range
        /// then grabs that question and returns.
        /// </summary>
        /// <returns></returns>
        [HttpGet("randomQ3")]
        public async Task<ActionResult<Question3DTO>> GetRandomMasterQ3()
        {

            var count = await _context.Question3s.CountAsync();

            if (count == 0)
            {
                return NotFound("No Question1 found.");
            }

            var skip = new Random().Next(count);

            var question = await _context.Question3s.Skip(skip).FirstOrDefaultAsync();

            if (question == null)
            {
                return NotFound("No Question1 found.");
            }

            var question3DTO = new Question3DTO
            {
                ID = question.ID,
                Question = question.Question,
                Q3P1Answer = question.Q3P1Answer,
            };

            return Ok(question3DTO);

        }


        //GET: api/MasterAnswer/question5
        /// <summary>
        /// Returns the only seeded question
        /// This is by design as it's the lead up to the proposal
        /// </summary>
        /// <returns></returns>
        [HttpGet("question5")]
        public async Task<ActionResult<Question5DTO>> GetQuestion5()
        {
            var leadUp = await _context.Question5s.FirstOrDefaultAsync();

            if(leadUp == null)
            {
                return NotFound("No item found");
            }

            var leadUpDTO = new Question5DTO
            {
                ID = leadUp.ID,
                Question = leadUp.Question,
                Q5P1Answer = leadUp.Q5P1Answer,
                Q5P2Answer = leadUp.Q5P2Answer,
                Q5P3Answer = leadUp.Q5P3Answer,
                Q5P4Answer = leadUp.Q5P4Answer
            };

            return Ok(leadUpDTO);

        }

        //GET: api/MasterAnswer/proposal
        /// <summary>
        /// Returns the only seeded question
        /// This is by design as it's the lead up to the proposal
        /// </summary>
        /// <returns></returns>
        [HttpGet("proposal")]
        public async Task<ActionResult<ProposalDTO>> GetProposal()
        {
            var proposal = await _context.Proposals.FirstOrDefaultAsync();

            if (proposal == null)
            {
                return NotFound("No item found");
            }

            var proposalDTO = new ProposalDTO
            {
                ID = proposal.ID,
                Question = proposal.Question,
                ProposalP1 = proposal.ProposalP1,
                ProposalP2 = proposal.ProposalP2,
                ProposalP3 = proposal.ProposalP3,
                ProposalP4 = proposal.ProposalP4
            };

            return Ok(proposalDTO);

        }

        #endregion


        // GET: api/MasterAnswer/5
        [HttpGet("{id}")]
        public async Task<ActionResult<MasterAnswer>> GetMasterAnswer(int id)
        {
            var masterAnswer = await _context.MasterAnswers.FindAsync(id);

            if (masterAnswer == null)
            {
                return NotFound();
            }

            return masterAnswer;
        }

        

        // PUT: api/MasterAnswer/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutMasterAnswer(int id, MasterAnswer masterAnswer)
        {
            if (id != masterAnswer.ID)
            {
                return BadRequest();
            }

            _context.Entry(masterAnswer).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!MasterAnswerExists(id))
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

        // POST: api/MasterAnswer
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<MasterAnswer>> PostMasterAnswer(MasterAnswer masterAnswer)
        {
            _context.MasterAnswers.Add(masterAnswer);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetMasterAnswer", new { id = masterAnswer.ID }, masterAnswer);
        }

        // DELETE: api/MasterAnswer/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteMasterAnswer(int id)
        {
            var masterAnswer = await _context.MasterAnswers.FindAsync(id);
            if (masterAnswer == null)
            {
                return NotFound();
            }

            _context.MasterAnswers.Remove(masterAnswer);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool MasterAnswerExists(int id)
        {
            return _context.MasterAnswers.Any(e => e.ID == id);
        }
    }
}
