using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IV.TimeSynchronizer {
    [ApiController]
    [Route("api/[controller]")]
    public class TimeController : ControllerBase {
        [HttpGet]
        public IActionResult Get() {
            // Return the current server time
            var serverTime = DateTime.UtcNow;
            return Ok(new { Time = serverTime });
        }
    }
}
