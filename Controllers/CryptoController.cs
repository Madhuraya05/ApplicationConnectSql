using ApplicationConnectSql.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ApplicationConnectSql.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CryptoController : ControllerBase
    {
        private readonly RsaKeyService rsa;

        public CryptoController(RsaKeyService rsa)
        {
            this.rsa = rsa;
        }

        [HttpGet("public-Key")]
        public IActionResult GetPublicKey()
        {
            return Ok(rsa.GetPublicKey());
        }
    }
}
