using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Microsoft.AspNet.Identity;
using Medical3.Models;
using System.Data.Entity;
using System.IO;
using System.Net;
namespace Medical3.Controllers
{
    [Authorize]
    public class ExcuseController : Controller
    {
        private ApplicationDbContext db = new ApplicationDbContext();

        // GET: /Excuse/

        public ActionResult Index(ManageMessageId? message)
        {
            ViewBag.StatusMessage =
                 message == ManageMessageId.AddExcuseSuccess ? "Your Excuse has been sended."

                 : message == ManageMessageId.UpdateExcuseSuccess ? "Your Excuse has been Updated."

                 : message == ManageMessageId.Error ? "An error has occurred."

                 : "";
            var UserId = User.Identity.GetUserId();
            var approvals = db.Excuses.Where(a => a.UserId.Equals(UserId)).ToList();


            return View(approvals);
        }

        //
        // GET: /Excuse/Details/5

        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            Excuse approval = db.Excuses.Find(id);
            if (approval == null)
            {
                return HttpNotFound();
            }
            return View(approval);
        }
        //
        // GET: /Excuse/Create

        public ActionResult create()
        {

            return View();
        }

        //
        // POST: /Excuse/Create

        [HttpPost]
        public ActionResult Create(Excuse excuse, HttpPostedFileBase file)
        {
            if (ModelState.IsValid)
            {

                if (file != null)
                {

                    string path = Path.Combine(
                                           Server.MapPath("~/Images/Excuses"), file.FileName);
                    // file is uploaded
                    file.SaveAs(path);


                    excuse.ImageName = file.FileName;

                    var UserId = User.Identity.GetUserId();// db.Users.Where(x => x.UserName == SuperUser.Identity.Name).FirstOrDefault();

                    excuse.UserId = UserId;
                    excuse.Status = -1;
                    excuse.CreatedAt = DateTime.Now;
                    db.Excuses.Add(excuse);
                    db.SaveChanges();
                    return RedirectToAction("Index", new { Message = ManageMessageId.AddExcuseSuccess });

                }
            }
            return View(excuse);
        }
        //
        // GET: /Excuse/Edit/5

        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            Excuse approval = db.Excuses.Find(id);
            if (approval == null)
            {
                return HttpNotFound();
            }
            return View(approval);
        }

        //
        // POST: /Excuse/Edit/5
        //[Bind(Include = "Id,Title,Description,StartDate,EndDate,ImageName")]

        [HttpPost]
        public ActionResult Edit(Excuse excuse, HttpPostedFileBase file)
        {
            if (ModelState.IsValid)
            {
                string oldPath = Path.Combine(
                                           Server.MapPath("~/Images/Excuses"), excuse.ImageName);
                if (file != null)
                {
                    System.IO.File.Delete(oldPath);
                    string path = Path.Combine(
                                           Server.MapPath("~/Images/Excuses"), file.FileName);
                    // file is uploaded
                    file.SaveAs(path);


                    excuse.ImageName = file.FileName;
                }
                db.Entry(excuse).State = EntityState.Modified;

                db.SaveChanges();
                return RedirectToAction("Index", new { Message = ManageMessageId.UpdateExcuseSuccess });

            }
            return View(excuse);
        }


        //
        // GET: /Excuse/Delete/5

        public ActionResult Delete(int id)
        {
            return View();
        }

        //
        // POST: /Excuse/Delete/5

        [HttpPost]
        public ActionResult Delete(int id, FormCollection collection)
        {
            try
            {
                // TODO: Add delete logic here

                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }
    }
    public enum ManageMessageId
    {
        AddExcuseSuccess,
        UpdateExcuseSuccess,
       
        Error
    }
}
