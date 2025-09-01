//using Microsoft.AspNetCore.Http.HttpResults;
//using Microsoft.AspNetCore.Mvc;
//using Microsoft.EntityFrameworkCore;
//using Project_MVC_Core.Model;
//using Project_MVC_Core.ViewModels;
//using X.PagedList;
//using static NuGet.Packaging.PackagingConstants;

//namespace Project_MVC_Core.Controllers
//{
//    public class FoodItemsController : Controller
//    {
//        private readonly FoodDbContext db;
//        private readonly IWebHostEnvironment env;
//        public FoodItemsController(FoodDbContext db, IWebHostEnvironment env)
//        {
//            this.db = db;
//            this.env = env;
//        }
//        public async Task<IActionResult> Index()
//        {
//            return View(await db.FoodItems.Include(x => x.Orders).OrderBy(x => x.FoodItemId).ToListAsync());
//        }
//        public IActionResult Create()
//        {
//            var model = new FoodInputModel();
//            model.Orders.Add(new Order());
//            return View(model);
//        }
//        //[HttpPost]
//        //public async Task<IActionResult> Create(FoodInputModel model, string act = "")
//        //{
//        //    if (act == "add")
//        //    {
//        //        model.Orders.Add(new Order());
//        //        foreach (var e in ModelState.Values)
//        //        {
//        //            e.Errors.Clear();
//        //            e.RawValue = null;
//        //        }

//        //    }
//        //    if (act.StartsWith("remove"))
//        //    {

//        //        int index = int.Parse(act.Substring(act.IndexOf('_') + 1));
//        //        foreach (var e in ModelState.Values)
//        //        {
//        //            e.Errors.Clear();
//        //            e.RawValue = null;
//        //        }
//        //        model.Orders.RemoveAt(index);
//        //    }
//        //    if (act == "insert")
//        //    {
//        //        var fooditem = new FoodItem
//        //        {
//        //            FoodItemName = model.FoodItemName,
//        //            Price = model.Price,
//        //            ExpireDate = model.ExpireDate
//        //        };
//        //        string ext = Path.GetExtension(model.Picture.FileName);
//        //        string fileName = Path.GetFileNameWithoutExtension(Path.GetRandomFileName()) + ext;
//        //        string savePath = Path.Combine(this.env.WebRootPath, "Pictures", fileName);
//        //        FileStream fs = new FileStream(savePath, FileMode.Create);
//        //        await model.Picture.CopyToAsync(fs);
//        //        fs.Close();
//        //        fooditem.Picture = fileName;
//        //        foreach (var s in model.Orders)
//        //        {
//        //            fooditem.Orders.Add(s);
//        //        }
//        //        db.FoodItems.Add(fooditem);
//        //        db.SaveChanges();
//        //        return RedirectToAction("Index");
//        //    }
//        //    return View(model);
//        //}

//        [HttpPost]
//        public async Task<IActionResult> Create(FoodInputModel model, string act = "")
//        {
//            if (model.Orders == null)
//                model.Orders = new List<Order>();

//            if (act == "add")
//            {
//                model.Orders.Add(new Order());
//                foreach (var e in ModelState.Values)
//                {
//                    e.Errors.Clear();
//                    e.RawValue = null;
//                }
//                return View(model);
//            }

//            if (act.StartsWith("remove"))
//            {
//                int index = int.Parse(act.Substring(act.IndexOf('_') + 1));
//                if (index >= 0 && index < model.Orders.Count)
//                    model.Orders.RemoveAt(index);

//                foreach (var e in ModelState.Values)
//                {
//                    e.Errors.Clear();
//                    e.RawValue = null;
//                }
//                return View(model);
//            }

//            if (act == "insert")
//            {
//                if (!ModelState.IsValid)
//                    return View(model);

//                var fooditem = new FoodItem
//                {
//                    FoodItemName = model.FoodItemName,
//                    Price = model.Price,
//                    ExpireDate = model.ExpireDate
//                };

//                if (model.Picture != null)
//                {
//                    string ext = Path.GetExtension(model.Picture.FileName);
//                    string fileName = Path.GetFileNameWithoutExtension(Path.GetRandomFileName()) + ext;
//                    string savePath = Path.Combine(this.env.WebRootPath, "Pictures", fileName);
//                    using var fs = new FileStream(savePath, FileMode.Create);
//                    await model.Picture.CopyToAsync(fs);
//                    fooditem.Picture = fileName;
//                }

//                // Add Orders safely
//                foreach (var s in model.Orders)
//                {
//                    if (s != null) // check null
//                        fooditem.Orders.Add(s);
//                }

//                db.FoodItems.Add(fooditem);
//                await db.SaveChangesAsync();
//                return RedirectToAction("Index");
//            }

//            return View(model);
//        }

//        public async Task<IActionResult> Edit(int id)
//        {
//            var p = await db.FoodItems.Include(x => x.Orders).FirstOrDefaultAsync(x => x.FoodItemId == id);
//            if (p == null)
//            {
//                return NotFound();
//            }
//            var model = new FoodEditModel
//            {
//                FoodItemId = id,
//                FoodItemName = p.FoodItemName,
//                Price = p.Price,
//                ExpireDate = p.ExpireDate,
//                Orders = p.Orders.ToList(),
//            };
//            ViewBag.CurrentPic = p.Picture;
//            return View(model);
//        }
//        [HttpPost]
//        public async Task<IActionResult> Edit(FoodEditModel model, string act = "")
//        {
//            var p = await db.FoodItems.Include(x => x.Orders).FirstOrDefaultAsync(x => x.FoodItemId == model.FoodItemId);
//            if (p == null) { return NotFound(); }
//            if (act == "add")
//            {
//                model.Orders.Add(new Order());
//                foreach (var e in ModelState.Values)
//                {
//                    e.Errors.Clear();
//                    e.RawValue = null;
//                }

//            }
//            if (act.StartsWith("remove"))
//            {
//                int index = int.Parse(act.Substring(act.IndexOf("_") + 1));
//                foreach (var e in ModelState.Values)
//                {
//                    e.Errors.Clear();
//                    e.RawValue = null;
//                }
//                model.Orders.RemoveAt(index);
//            }
//            if (act == "update")
//            {
//                p.FoodItemName = model.FoodItemName;
//                p.Price = model.Price;
//                p.ExpireDate = model.ExpireDate;
//                if (model.Picture != null)
//                {
//                    string ext = Path.GetExtension(model.Picture.FileName);
//                    string fileName = Path.GetFileNameWithoutExtension(Path.GetRandomFileName()) + ext;
//                    string savePath = Path.Combine(this.env.WebRootPath, "Pictures", fileName);
//                    FileStream fs = new FileStream(savePath, FileMode.Create);
//                    await model.Picture.CopyToAsync(fs);
//                    fs.Close();
//                    p.Picture = fileName;
//                }
//                db.Orders.RemoveRange(p.Orders.ToList());
//                p.Orders.Clear();
//                foreach (var s in model.Orders)
//                {
//                    db.Orders.Add(new Order { OrderDate = s.OrderDate, FoodItemId = p.FoodItemId, Quantity = s.Quantity });
//                }
//                db.SaveChanges();
//                return RedirectToAction("Index");
//            }
//            ViewBag.CurrentPic = p.Picture;
//            return View(model);
//        }
//        [HttpPost]
//        public IActionResult Delete(int id)
//        {
//            var fooditem = new FoodItem { FoodItemId = id };
//            db.Entry(fooditem).State = EntityState.Deleted;
//            db.SaveChanges();
//            return Json(new { success = true, msg = "Data deleted" });
//        }
//    }
//}



using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Project_MVC_Core.Model;
using Project_MVC_Core.ViewModels;

namespace Project_MVC_Core.Controllers
{
    public class FoodItemsController : Controller
    {
        private readonly FoodDbContext db;
        private readonly IWebHostEnvironment env;

        public FoodItemsController(FoodDbContext db, IWebHostEnvironment env)
        {
            this.db = db;
            this.env = env;
        }

        public async Task<IActionResult> Index()
        {
            var data = await db.FoodItems.Include(f => f.Orders)
                                         .OrderBy(f => f.FoodItemId)
                                         .ToListAsync();
            return View(data);
        }

        // GET: Create
        public IActionResult Create()
        {
            var model = new FoodInputModel();
            model.Orders.Add(new Order()); // At least one row
            return View(model);
        }

        // POST: Create
        [HttpPost]
        public async Task<IActionResult> Create(FoodInputModel model, string act = "")
        {
            if (model.Orders == null) model.Orders = new List<Order>();

            // Add new order row dynamically
            if (act == "add")
            {
                model.Orders.Add(new Order());
                ClearModelState();
                return View(model);
            }

            // Remove order row dynamically
            if (act.StartsWith("remove"))
            {
                int index = int.Parse(act.Substring(act.IndexOf('_') + 1));
                if (index >= 0 && index < model.Orders.Count)
                    model.Orders.RemoveAt(index);
                ClearModelState();
                return View(model);
            }

            // Insert into DB
            if (act == "insert")
            {
                if (!ModelState.IsValid)
                    return View(model);

                var fooditem = new FoodItem
                {
                    FoodItemName = model.FoodItemName,
                    Price = model.Price,
                    ExpireDate = model.ExpireDate
                };

                // File Upload
                if (model.Picture != null)
                {
                    string ext = Path.GetExtension(model.Picture.FileName);
                    string fileName = Path.GetFileNameWithoutExtension(Path.GetRandomFileName()) + ext;
                    string savePath = Path.Combine(env.WebRootPath, "Pictures", fileName);
                    using var fs = new FileStream(savePath, FileMode.Create);
                    await model.Picture.CopyToAsync(fs);
                    fooditem.Picture = fileName;
                }

                // Add Orders
                foreach (var order in model.Orders.Where(o => o != null))
                    fooditem.Orders.Add(order);

                db.FoodItems.Add(fooditem);
                await db.SaveChangesAsync();
                return RedirectToAction("Index");
            }

            return View(model);
        }

        // GET: Edit
        public async Task<IActionResult> Edit(int id)
        {
            var food = await db.FoodItems.Include(f => f.Orders)
                                         .FirstOrDefaultAsync(f => f.FoodItemId == id);
            if (food == null) return NotFound();

            var model = new FoodEditModel
            {
                FoodItemId = food.FoodItemId,
                FoodItemName = food.FoodItemName,
                Price = food.Price,
                ExpireDate = food.ExpireDate,
                Orders = food.Orders.ToList()
            };

            ViewBag.CurrentPic = food.Picture;
            return View(model);
        }

        // POST: Edit
        [HttpPost]
        public async Task<IActionResult> Edit(FoodEditModel model, string act = "")
        {
            var food = await db.FoodItems.Include(f => f.Orders)
                                         .FirstOrDefaultAsync(f => f.FoodItemId == model.FoodItemId);
            if (food == null) return NotFound();

            if (model.Orders == null) model.Orders = new List<Order>();

            if (act == "add")
            {
                model.Orders.Add(new Order());
                ClearModelState();
                ViewBag.CurrentPic = food.Picture;
                return View(model);
            }

            if (act.StartsWith("remove"))
            {
                int index = int.Parse(act.Substring(act.IndexOf('_') + 1));
                if (index >= 0 && index < model.Orders.Count)
                    model.Orders.RemoveAt(index);
                ClearModelState();
                ViewBag.CurrentPic = food.Picture;
                return View(model);
            }

            if (act == "update")
            {
                if (!ModelState.IsValid)
                {
                    ViewBag.CurrentPic = food.Picture;
                    return View(model);
                }

                // Update fields
                food.FoodItemName = model.FoodItemName;
                food.Price = model.Price;
                food.ExpireDate = model.ExpireDate;

                if (model.Picture != null)
                {
                    string ext = Path.GetExtension(model.Picture.FileName);
                    string fileName = Path.GetFileNameWithoutExtension(Path.GetRandomFileName()) + ext;
                    string savePath = Path.Combine(env.WebRootPath, "Pictures", fileName);
                    using var fs = new FileStream(savePath, FileMode.Create);
                    await model.Picture.CopyToAsync(fs);
                    food.Picture = fileName;
                }

                // Update Orders
                db.Orders.RemoveRange(food.Orders);
                food.Orders.Clear();

                foreach (var order in model.Orders.Where(o => o != null))
                {
                    food.Orders.Add(new Order
                    {
                        OrderDate = order.OrderDate,
                        Quantity = order.Quantity,
                        FoodItemId = food.FoodItemId
                    });
                }

                await db.SaveChangesAsync();
                return RedirectToAction("Index");
            }

            ViewBag.CurrentPic = food.Picture;
            return View(model);
        }

        // Delete
        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            var food = await db.FoodItems.Include(f => f.Orders)
                                         .FirstOrDefaultAsync(f => f.FoodItemId == id);
            if (food == null) return Json(new { success = false, msg = "Not found" });

            db.Orders.RemoveRange(food.Orders);
            db.FoodItems.Remove(food);
            await db.SaveChangesAsync();
            return Json(new { success = true, msg = "Data deleted" });
        }

        // Helper to clear ModelState for dynamic rows
        private void ClearModelState()
        {
            foreach (var e in ModelState.Values)
            {
                e.Errors.Clear();
                e.RawValue = null;
            }
        }
    }
}

