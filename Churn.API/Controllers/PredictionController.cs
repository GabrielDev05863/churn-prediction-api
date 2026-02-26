using System;
using Microsoft.ML.Data;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]



public class PredictionController : ControllerBase
{
	private  readonly  PredictionService _service;

	public PredictionController(PredictionService service)
	{
		_service = service;
    }

	[HttpPost]
	public IActionResult Predict([FromBody] ClienteData cliente)
	{
		{
			var result = _service.Predict(cliente);
			return Ok(result);
        }
	}
}
