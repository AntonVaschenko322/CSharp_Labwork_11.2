using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Labwork_11._2.Data;
using Labwork_11._2.Models;
namespace Labwork_11._2.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        private readonly APIContext _context;

        public ProductController(APIContext context)
        {
            _context = context;
        }

        //Create Edit
        [HttpPost]
        public JsonResult CreateEdit(Region cur)
        {
            if (cur.RegionId == 0)
            {
                var maxId = _context.Region.Max(r => (int?)r.RegionId) ?? 0;
                cur.RegionId = maxId + 1;
                _context.Region.Add(cur);
            }
            else
            {
                var regionInDb = _context.Region.Find(cur.RegionId);
                if (regionInDb == null)
                {
                    _context.Region.Add(cur);
                }
                else
                {
                    regionInDb.RegionDescription = cur.RegionDescription;
                }
            }

            _context.SaveChanges();
            return new JsonResult(Ok(cur));
        }

        //Get
        [HttpGet]
        public JsonResult Get(int id)
        {
            var result = _context.Region.Find(id);
            if(result == null)
            {
                return new JsonResult(NotFound());
            }
            return new JsonResult(Ok(result));
        }

        

        //Delete
        [HttpDelete]
        public JsonResult Delete(int id)
        {
            var result = _context.Region.Find(id);
            if(result == null)
            {
                return new JsonResult(NotFound());
            }
            _context.Region.Remove(result);
            _context.SaveChanges();
            return new JsonResult(Ok(result));


        }

        //Get All
        [HttpGet("/GetAll")]
        public JsonResult GetAll()
        {
            var result = _context.Region.ToList();
            return new JsonResult(Ok(result));

        }


    }
}
