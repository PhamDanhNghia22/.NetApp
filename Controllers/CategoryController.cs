using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using WebApi.Models;

namespace WebApi.Controllers;

[ApiController, Route("api/[controller]")]
public class CategoryController : BaseController
{
    [HttpGet]
    public async Task<ActionResult> index()
    {
        var data = await Provider.Category.GetCategories();
        return Ok(data);
    }

    [HttpPost]
    public async Task<ActionResult> Post(Category obj)
    {
        if (!ModelState.IsValid)
            return BadRequest(new { status = 400, message = "Yêu cầu không hợp lệ" });
        await  Provider.Category.Add(obj);
        return Ok(obj);
    }

    [HttpGet("{id}")]
    public Category? Edit(byte id)
    {
        Category? obj = Provider.Category.GetCategory(id);
        return obj;


    }

    [HttpPut]
    public ActionResult<Category> Update(Category obj)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }
        Provider.Category.Update(obj);
        return Ok(new { status = 200, message = "Cap nhật thành công" });

    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(byte id)
    {
        
        return Ok(await Provider.Category.Delete(id));
    }
}