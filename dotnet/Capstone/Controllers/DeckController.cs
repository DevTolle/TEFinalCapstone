using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Capstone.DAO;
using Capstone.Models;
using Microsoft.AspNetCore.Authorization;

namespace Capstone.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class DeckController : ControllerBase
    {
        private readonly IDeckDAO DeckDAO;
        public DeckController(IDeckDAO dao)
        {
            DeckDAO = dao;

        }
        [HttpGet("{id}")]
        [Authorize]
        public IActionResult GetDeckById(int id)
        {
            Deck result = DeckDAO.GetDeckById(id);
            if (result != null)
            {
                return Ok(result);
            }
            else
            {
                return NotFound();
            }
        } 

        [HttpGet]
        [Authorize]
        public IActionResult GetAllDeckByCurrentUser()
        {
            List<Deck> decks =  DeckDAO.GetAllDecksByCurrentUser(Int32.Parse(User.FindFirst("sub")?.Value));

            if (decks != null)
            {
                return Ok(decks);
            }

            return NotFound();

        }

        [HttpPost]
        [Authorize]

        public IActionResult CreateNewDeck(Deck deck)
        {
            bool isCreated = DeckDAO.createDeck(deck.DeckName, Int32.Parse(User.FindFirst("sub")?.Value));

            if (isCreated)
            {
                return StatusCode(201);
            }

            return NotFound();
            

        }

        [HttpPut("{id}")]
        [Authorize]

        public IActionResult UpdateDeck(Deck updated)
        {
            bool result = DeckDAO.updateDeck(updated);
            if (result == true)
            {
                return Ok(updated);
            }
            else
            {
                return BadRequest();
            }
        }

    }
}
