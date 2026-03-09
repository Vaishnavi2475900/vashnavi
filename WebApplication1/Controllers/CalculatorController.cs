using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WebApplication1.Models;

namespace WebApplication1.Controllers
{
	[Route("api/[controller]")]
	[ApiController]
	public class CalculatorController : ControllerBase
	{
		private readonly IMathService _service;
		public CalculatorController(IMathService service) {
			_service = service;
		}
			[HttpGet]
			public int Get()
		{
			return _service.Add(10, 20);
		}

	}
}
