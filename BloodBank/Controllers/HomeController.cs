using BloodBank.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;

namespace BloodBank.Controllers
{

    public class HomeController : Controller
    {
        public readonly BloodBankContext _context;

        public HomeController(BloodBankContext context)
        {
           this._context = context;  
        }

        public IActionResult Index()
        {
            if (HttpContext.Session.GetInt32("UserId") == null) // when user Id is empty 
            {
                ViewBag.button = "Index";
            }
            else
            {
                ViewBag.button = "Other";

            }
            //Bloods 
            ViewBag.availableBloodsCategory = _context.Blood.ToList();

            var users=_context.User.ToList();
            var posts=_context.Posts.ToList();
            var blood = _context.Blood.ToList();

            var usersPosts = from u in users
                             join p in posts
                             on u.UserId equals p.UserId
                             join b in blood on p.BloodId equals b.BloodId
                             select new UserPost
                             {
                                 User = u,
                                 Posts = p,
                                 Blood=b
                             };

            return View(usersPosts.OrderByDescending(x=>x.Posts.PostId).Take(4));
        }


        public IActionResult Posts()
        {
            if (HttpContext.Session.GetInt32("UserId") == null)
            {
                ViewBag.button = "Index";
             
            }
            else
            {
                ViewBag.button = "Other";

            }
            ViewBag.availableBloodsCategory = _context.Blood.ToList();
            var users = _context.User.ToList();
            var posts = _context.Posts.ToList();
            var blood = _context.Blood.ToList();

            var usersPosts = from u in users
                             join p in posts
                             on u.UserId equals p.UserId
                             join b in blood on p.BloodId equals b.BloodId
                             select new UserPost
                             {
                                 User = u,
                                 Posts = p,
                                 Blood = b
                             };

            

            return View(usersPosts.OrderByDescending(x => x.Posts.PostId).ToList());

        }
        [HttpPost]
        public IActionResult CreatePost(string note, int quantity
            , DateTime dateTime, int type,int flag)
        {
            if (HttpContext.Session.GetInt32("UserId") == null)
            {
                ViewBag.button = "Index";
                return RedirectToAction("Index");
            }
            else
            {
                ViewBag.button = "Other";

            }
            if (flag == 10)
            {
                Operation operation = new Operation();
                operation.Note = note;
                operation.IsApproved = false;
                operation.Date = dateTime;
                operation.Name = "Request Blood Unit";
                operation.UserId = HttpContext.Session.GetInt32("UserId");
                operation.Type = type;
                operation.Quantity = quantity;

                _context.Add(operation);
                _context.SaveChanges();
            }
            else
            {
                Operation operation = new Operation();
                operation.Note = note;
                operation.IsApproved = false;
                operation.Date = dateTime;
                operation.Name = "Donaition";
                operation.UserId = HttpContext.Session.GetInt32("UserId");
                operation.Type = type;
                operation.Quantity = quantity;

                _context.Add(operation);
                _context.SaveChanges();
            }
            

            return RedirectToAction("Posts");
        }

      
        [HttpPost]
        public IActionResult Login(string email, string password)
        {
            var auth = _context.User.Where(u => u.Email == email && u.Password
            == password).SingleOrDefault();
            if(auth != null)
            {
                HttpContext.Session.SetInt32("UserId",auth.UserId);
                HttpContext.Session.SetInt32("RoleId",(int)auth.RoleId);

                if((int)auth.RoleId == 1)
                {
                    return RedirectToAction("AdminDashboard");
                }
                else
                {
                    return RedirectToAction("Posts");
                }

            }
            return RedirectToAction("Index");
        }

        public IActionResult AdminDashboard()
        {
           
            int userId = (int)HttpContext.Session.GetInt32("UserId");
            int roleId = (int)HttpContext.Session.GetInt32("RoleId");
            if (userId != 0 && roleId == 1)
            {

                return View(_context.User.ToList());
            }
            else
            {
                return RedirectToAction("Index");
            }

        }

        public IActionResult GetOperationReports(int flag)
        {
           
            var operatoin = _context.Operation.ToList();
            var user = _context.User.ToList();
            var category = _context.Blood.ToList();
            if (flag == 0)
            {
                // donation
                 operatoin = _context.Operation.Where(o => o.Name == "Donation" && o.IsApproved==false).ToList();
            }
            else
            {
                operatoin = _context.Operation.Where(o => o.Name == "Request Blood Unit" && o.IsApproved == false).ToList();
            }
            var usersOperations = from u in user
                                  join o in operatoin
                                   on u.UserId equals o.UserId
                                  join c in category on o.Type equals c.BloodId
                                  select new UserOperation
                                  {
                                      User = u,
                                      Operation = o,
                                      Blood = c
                                  };
              return View(usersOperations);

        }

        public IActionResult UpdateOperationStatus(int status,int operationId)
        {
            var operatoin = _context.Operation.Where(o => o.OperationId == operationId).SingleOrDefault();
            var user=_context.User.Where(u=>u.UserId==operatoin.UserId).SingleOrDefault();
            var category = _context.Blood.Where(b => b.BloodId == operatoin.Type).SingleOrDefault();
            if (status == 1 && operatoin.Name == "Request Blood Unit")
            {//approved
                operatoin.IsApproved = true;
                category.Quantity = category.Quantity - operatoin.Quantity;
                _context.Update(operatoin);
                _context.Update(category);
                _context.SaveChanges();

                //check availbale 


                Posts post = new Posts();
                post.UserId = user.UserId;
                post.BloodId = operatoin.Type;
                post.RequiredQuantity = operatoin.Quantity;
                post.Note = "Our Brothers" + user.Name +"Needs Some Blood Unit From Type "+
                    category.Sign+"As Soon As Possible "+ "You Can Provide Your Help Diectly "
                    +"By Call Him on "+user.Phone+"put You can directly donate via our web site";
                _context.Add(post);
                _context.SaveChanges();
                
                return RedirectToAction("GetOperationReports");
            }else if (status == 1 && operatoin.Name != "Request Blood Unit")
            {
                operatoin.IsApproved = true;
                category.Quantity = category.Quantity + operatoin.Quantity;
                _context.Update(operatoin);
                _context.Update(category);
                _context.SaveChanges();
            }
            else
            {
                _context.Remove(operatoin);
                _context.SaveChanges();
                return RedirectToAction("GetOperationReports");
            }

            return RedirectToAction("GetOperationReports");
            //return View();
        }

        public IActionResult Logout()
        {
 


            HttpContext.Session.Remove("UserId");
            HttpContext.Session.Remove("RoleId");
            HttpContext.Session.Clear();
            return RedirectToAction("Index");
        }
    }
}
