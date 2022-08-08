using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Capstone.Models;
using Capstone.DAO;

namespace Capstone.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class CardController : ControllerBase
    {
        private readonly ICardDAO CardDAO;
        public CardController(ICardDAO dao)
        {
            CardDAO = dao;
        }

        [HttpGet()]
        public IActionResult GetCard(int cardId)
        {
            Card result = CardDAO.GetCardById(cardId);
            if (result != null)
            {
                return Ok(result);
            }
            return BadRequest();
        }
    }
}
