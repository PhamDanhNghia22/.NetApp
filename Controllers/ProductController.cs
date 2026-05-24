using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.Extensions.Options;
using WebApi.Models;
using WebApi.Services;

namespace WebApi.Controllers;

[ApiController, Route("/api/[controller]")]
public class ProductController : BaseController
{
    IOptions<AppSetting> _option;
    public ProductController([FromServices] IOptions<AppSetting> options)
    {
        this._option = options;
    }

    [HttpGet("new")]
    public IActionResult NewProducts()
    {
        List<Product> data = Provider.Product.GetNewProducts();
        var result = data.Select(x => new
        {
            x.Id,
            x.Name,
            x.Price,
            x.Quantity,
            x.CategoryId,
            ImageUrl = String.IsNullOrEmpty(x.ImageUrl) ? null : Helper.GetFileUrl(_option.Value.BaseUrl, x.ImageUrl)

        });
        return Ok(result);
    }

    [HttpGet]
    public async Task<ActionResult> Index()
    {

        var data = await Provider.Product.GetProducts();
        string? baseUrl = _option.Value.BaseUrl;
        var result = data.Select(x => new
        {
            x.Id,
            x.Name,
            x.Price,
            x.Quantity,
            x.Description,
            x.CategoryId,
            x.Category,
            ImageUrl = String.IsNullOrEmpty(x.ImageUrl) ? null : Helper.GetFileUrl(baseUrl, x.ImageUrl)

        });
        return Ok(result);

    }


    [HttpPost]
    public async Task<ActionResult> Post([FromForm] Product obj, IFormFile file)
    {

        if (ModelState.IsValid)
        {
            // return BadRequest(ModelState);// ← Trả về chi tiết lỗi validation
            string root = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images");

            obj.ImageUrl = Helper.Upload(file, root);
            await Provider.Product.Add(obj);
            return Ok(new { message = "Thêm thành công" });
        }

        return BadRequest(ModelState);

    }

    [HttpGet("{id}")]
    public ActionResult Get(int id)
    {
        Product? obj = Provider.Product.GetProduct(id);
        if (obj == null)
            return NotFound();
        string? baseUrl = _option.Value.BaseUrl;
        var result = new
        {
            obj.Id,
            obj.Name,
            obj.Price,
            obj.Quantity,

            // obj.CategoryId,
            obj.Category,
            Sizes = obj.ProductSize?.Select(ps => new
            {
                SizeId = ps.SizeId,
                Name = ps.Size?.Name,
                isChecked = ps.isChecked
            }),
            obj.Description,
            ImageUrl = String.IsNullOrEmpty(obj.ImageUrl) ? null : Helper.GetFileUrl(baseUrl, obj.ImageUrl)

        };
        return Ok(result);
    }

    [HttpPut]
    public ActionResult Update([FromForm] Product obj, IFormFile file)
    {
        ModelState.Remove(nameof(file));
        // ModelState.Remove("category"); // ← thêm dòng này, bỏ qua navigation property

        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        string? oldFilename = Path.GetFileName(obj.ImageUrl);
        if (oldFilename != null && file != null)
        {
            string oldPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images", oldFilename);
            if (System.IO.File.Exists(oldPath))
            {
                System.IO.File.Delete(oldPath);
            }
            string root = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images");

            obj.ImageUrl = Helper.Upload(file, root);

        }
        else
        {
            obj.ImageUrl = oldFilename;
        }
        Provider.Product.Update(obj);
        return Ok(obj);
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> Delete(int id)
    {

        Product? obj = Provider.Product.GetProduct(id);

        if (obj != null && !String.IsNullOrEmpty(obj.ImageUrl))
        {
            string oldPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images", obj.ImageUrl);
            if (System.IO.File.Exists(oldPath))
            {
                System.IO.File.Delete(oldPath);
            }
        }

        return Ok(await Provider.Product.Delete(id));
    }

    [HttpGet("size")]
    public async Task<ActionResult> GetSize()
    {
        var data = await Provider.Product.GetAllSize();
        return Ok(data);
    }

    [HttpPost("size")]
    public async Task<ActionResult> AddSize(Size obj)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);
        await Provider.Product.AddSize(obj);
        return Ok(new { message = "Thêm kích thước thành công" });
    }

    [HttpDelete("size/{id}")]
    public async Task<ActionResult> DeleteSie(int id)
    {
        var result = await Provider.Product.DeleteSize(id);
        return Ok(result);
    }

    [HttpGet("productsize/{id}")]
    public async Task<ActionResult> GetProductSize(int id)
    {
        var data = await Provider.Product.GetProductSize(id);
        return Ok(data);
    }
    [HttpPost("productsize")]
    public async Task<ActionResult> AddProductSize([FromForm] ProductSize obj)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);
        var result = await Provider.Product.AddProductSize(obj);
        return Ok(result);
    }
}