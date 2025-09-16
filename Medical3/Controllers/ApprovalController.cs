using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Net;
using System.Web.Mvc;
using System.Data;
using System.Data.Entity;
using Microsoft.AspNet.Identity;
using Medical3.Models;
using System.Web.UI;
using System.Web.Security;
using System.Threading.Tasks;
using System.IO;
namespace Medical3.Controllers
{
    [Authorize(Roles = "Committee")]
    public class ApprovalController : Controller
    {
        private ApplicationDbContext db = new ApplicationDbContext();
     
        public ActionResult Index(ManageMessageId? message)
        { ViewBag.StatusMessage =
                message == ManageMessageId.AccesptApprovalSuccess ? "Excuse has been Accepted."

                : message == ManageMessageId.RejectApprovalSuccess ? "Excuse has been Rejected."
              
                : message == ManageMessageId.Error ? "An error has occurred."
              
                : "";
        var users = db.Excuses.Include(j => j.User).Where(a => a.Status==-1);
        return View(users.ToList());
        }
       
   
        //Get:excuse/Details/id
        public ActionResult Details(int? id)
        { 
            if( id  ==  null ){
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
           
            Excuse approval = db.Excuses.Find(id);
            if (approval == null)
            {
                return HttpNotFound();
            }
            return View(approval);
        }
        //Get:excuse/create
       
   


public ActionResult Reject(int? id)
{
    if (id == null)
    {
        return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
    }

    Excuse approval = db.Excuses.Find(id);
    if (approval == null)
    {
        return HttpNotFound();
    }else
    {
        approval.Status = 0;
        db.Entry(approval).State = EntityState.Modified;

    db.SaveChanges();
       }
    return RedirectToAction("Index", new { Message = ManageMessageId.RejectApprovalSuccess });
}


public ActionResult Accept(int? id)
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
    else
    {
        approval.Status = 1;
        db.Entry(approval).State = EntityState.Modified;

        db.SaveChanges();
    }
    return RedirectToAction("Index", new { Message = ManageMessageId.AccesptApprovalSuccess });
}

public enum ManageMessageId
{
    
   RejectApprovalSuccess,
   AccesptApprovalSuccess,
    Error
}

    }
}