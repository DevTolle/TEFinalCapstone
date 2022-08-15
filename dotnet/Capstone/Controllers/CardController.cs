using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Capstone.Models;
using Capstone.DAO;

namespace Capstone.Controllers
{
    [Route("/")]
    [ApiController]
    public class CardController : ControllerBase
    {
        private readonly ICardDAO CardDAO;
        public CardController(ICardDAO dao)
        {
            CardDAO = dao;
        }

        [HttpGet("card/{id}")]
        public IActionResult GetCard(int id)
        {
            Card result = CardDAO.GetCardById(id);
            if (result != null)
            {
                return Ok(result);
            }
            return NotFound();
        }

        [HttpGet("user/{id}")]

        public IActionResult GetCardByUser(int id)
        {
            List<Card> cards = CardDAO.GetAllCardsForUser(id);
            if(cards != null)
            {
                return Ok(cards);
            }
            return NotFound();
        }

        [HttpGet("card/deck/{id}")]
        [Authorize]
        public IActionResult GetCardsByDeck(int id)
        {
            List<Card> cards = CardDAO.GetCardsByDeck(id);
            if (cards != null)
            {
                return Ok(cards);
            }
            else
            {
                return NotFound();
            }
        }
        [HttpPost("card")]
        [Authorize]
        public IActionResult CreateCard(Card data)
        {
            bool created = CardDAO.CreateCard(data);
            if (created == true)
            {
                return StatusCode(201);
            }
            else
            {
                return NotFound();
            }
        }
        [HttpPut("card/{id}")]
        [Authorize]
        public IActionResult UpdateCard(Card data, int id)
        {
            Card updated = CardDAO.UpdateCard(data, id);
            if (updated != null)
            {
                return Ok(updated);
            }
            else
            {
                return NotFound();
            }
        }
        [HttpDelete("card/{id}")]
        [Authorize]
        public IActionResult DeleteCard(int id)
        {
            bool deleted = CardDAO.DeleteCard(id);
            if (deleted == true)
            {
                return Ok();
            }
            else
            {
                return BadRequest();
            }
        }
    }
}
