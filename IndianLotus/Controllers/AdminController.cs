//using CarisBrook.Service.BookingService;
//using DemoModel.ViewModel;
//using DemoService.MenuNamespace;
//using PagedList;
//using ResturantBooking.Web.Helper;
//using System;
//using System.Collections.Generic;
//using System.Configuration;
//using System.Linq;
//using System.Web;
//using System.Web.Mvc;
//using Utility;

//namespace ResturantBooking.Controllers
//{
//    [CustomAuthorize]
//    [RoleAuthorize(AppConstant.RoleAdmin,AppConstant.RoleSuperAdmin)]
//    public class AdminController : Controller
//    {
//        // GET: Admin
//        MenuService menuService = new MenuService();
//        BookingService _bookingService = new BookingService();
//        public ActionResult Dashboard()
//        {
//            List <BookingReqestViewModel> bookings = _bookingService.GetBookingList().ToList();
//            ViewBag.TotalOrder = menuService.GetAllPayment().Count();
//            ViewBag.Totalbooking = bookings.Count();
//            ViewBag.Todaysbooking = bookings.Where(x=>x.Date.Date==DateTime.Now.Date).Count();
//            ViewBag.CreatedToday = bookings.Where(x => x.Date.Date == DateTime.Now.Date).Count();
//            return View();
//        }
//        public ActionResult ManageWebsiteContent(int ?pageSize,int? page)
//        {

//           int pageDataSize = (pageSize ?? 10);
//            int pageNumber = (page ?? 1);

//            ViewBag.PageSize = pageDataSize;

//            var list = menuService.GetAllSubMenu().ToPagedList(pageNumber, pageDataSize);
//            return Request.IsAjaxRequest() ? (ActionResult)PartialView("_WebsiteContent", list) : View(list);

//        }
//        [HttpGet]
//        public ActionResult AddWebsiteContent(int data)
//        {
//            SubMainMenuViewModel objSubMenu = new SubMainMenuViewModel();
//            if (data != 0 )
//            {
//                objSubMenu = menuService.GetSubMenuById((int)data);
//                return View(objSubMenu);
//            }
//            else
//            {
//                return View();
//            }
//        }
//        [HttpPost, ValidateInput(false)]
//        public ActionResult AddWebsiteContent(SubMainMenuViewModel ObjSubMenu)
//        {
//            var result = menuService.UpdateSubMenuContent(ObjSubMenu);
//            if (result)
//            {
//                return RedirectToAction("ManageWebsiteContent", new { });
//            }
//            return View();
//        }
//        public ActionResult ManageGallery(int? pageSize, int? page)
//        {

//            int pageDataSize = (pageSize ?? 10);
//            int pageNumber = (page ?? 1);

//            ViewBag.PageSize = pageDataSize;

//            var list = menuService.GetAllGallery().ToPagedList(pageNumber, pageDataSize);
//            return Request.IsAjaxRequest() ? (ActionResult)PartialView("_Gallery", list) : View(list);

//        }
//        [HttpGet]
//        public ActionResult AddGallery(int data)
//        {
//            ViewBag.AlbumData = menuService.GetAllAlbum().Where(x => x.IsActive == true);
//            GalleryViewModel objGallery = new GalleryViewModel();
//            if (data != 0)
//                objGallery = menuService.GetGalleryById((int)data);
//            return View(objGallery);
//        }
//        [HttpPost]
//        public ActionResult AddGallery(GalleryViewModel ObjGallery, HttpPostedFileBase galleryImage)
//        {
//            bool result; 
//            if (galleryImage != null && galleryImage.ContentLength > 0)
//            {
//                string pic = $@"{Guid.NewGuid()}.jpg";
//                string ImagePath = ConfigurationManager.AppSettings["ImagePath"].ToString();
//                string path = System.IO.Path.Combine(Server.MapPath(ImagePath), pic);
//                galleryImage.SaveAs(path);
//                ObjGallery.GalleryPath = (ImagePath.Replace("~", "..")) + pic;
//            }
//            if (ObjGallery.id==0)
//                result = menuService.SaveGallery(ObjGallery);
//            else
//                result = menuService.UpdateGallery(ObjGallery);
//            if (result)
//            {
//                return RedirectToAction("ManageGallery", new { });
//            }
//            return View();
//        }
//        public ActionResult ManageAlbum(int? pageSize, int? page)
//        {

//            int pageDataSize = (pageSize ?? 10);
//            int pageNumber = (page ?? 1);
//            ViewBag.PageSize = pageDataSize;
//            var list = menuService.GetAllAlbum().ToPagedList(pageNumber, pageDataSize);
//            return Request.IsAjaxRequest() ? (ActionResult)PartialView("_Album", list) : View(list);

//        }
//        [HttpGet]
//        public ActionResult AddAlbum(int data)
//        {
//            AlbumViewModel ObjAlbum = new AlbumViewModel();
//            if (data != 0)
//            {
//                ObjAlbum = menuService.GetAlbumById((int)data);
//            }
//            return View(ObjAlbum);

//        }
//        [HttpPost]
//        public ActionResult AddAlbum(AlbumViewModel ObjAlbum)
//        {
//            bool result;
//            if (ObjAlbum.id == 0)
//                result = menuService.SaveAlbum(ObjAlbum);
//            else
//                result = menuService.UpdateAlbum(ObjAlbum);
//            if (result)
//            {
//                return RedirectToAction("ManageAlbum", new { });
//            }
//            return View();
//        }
//        [HttpGet]
//        public ActionResult DeleteGalleryImage(int data)
//        {
//            bool result=false;
//            if (data != 0)
//                result = menuService.DeleteGalleryItemById(data, UserAuthenticate.LogId);
//            if (result)
//            {
//                return RedirectToAction("ManageGallery", new { });
//            }
//            return View();
//        }
//        public ActionResult ManagePayment(int? pageSize, int? page)
//        {

//            int pageDataSize = (pageSize ?? 10);
//            int pageNumber = (page ?? 1);

//            ViewBag.PageSize = pageDataSize;

//            var list = menuService.GetAllPayment().ToPagedList(pageNumber, pageDataSize);
//            return Request.IsAjaxRequest() ? (ActionResult)PartialView("_Payment", list) : View(list);

//        }
//        public ActionResult UserManual()
//        {
//            //string ImagePath = ConfigurationManager.AppSettings["ProductImage"].ToString();
//            //string path = System.IO.Path.Combine(Server.MapPath(ImagePath), "ShoppingDoc.doc");
//            //string docpath = "https://docs.google.com/gview?url=http://remote.url.tld/path/to/document.doc&embedded=true";
//            //docpath=docpath.Replace("http://remote.url.tld/path/to/document.doc", path);
//            ViewBag.docpath = "https://docs.google.com/gview?url=http://indianlotus.co.nz/content/ProductImage/ShoppingDoc.docx&embedded=true ";
//          //  ViewBag.docpath = docpath;
//            return View();
//        }
//    }
//}

using CarisBrook.Service.BookingService;
using DemoModel.ViewModel;
using DemoService.MenuNamespace;
using PagedList;
using ResturantBooking.Web.Helper;
using System;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Utility;

namespace ResturantBooking.Controllers
{
    [CustomAuthorize]
    [RoleAuthorize(AppConstant.RoleAdmin, AppConstant.RoleSuperAdmin)]
    public class AdminController : Controller
    {
        private readonly MenuService _menuService;
        private readonly BookingService _bookingService;

        public AdminController()
        {
            // No DI container here, so instantiate directly
            _menuService = new MenuService();
            _bookingService = new BookingService();
        }

        private Tuple<int, int> GetPaging(int? pageSize, int? page)
        {
            return Tuple.Create(pageSize ?? 10, page ?? 1);
        }

        public ActionResult Dashboard()
        {
            var bookings = _bookingService.GetBookingList().ToList();
            var todaysBookings = bookings.Count(x => x.Date.Date == DateTime.Now.Date);

            ViewBag.TotalOrder = _menuService.GetAllPayment().Count();
            ViewBag.Totalbooking = bookings.Count;
            ViewBag.Todaysbooking = todaysBookings;
            ViewBag.CreatedToday = todaysBookings;

            return View();
        }

        public ActionResult ManageWebsiteContent(int? pageSize, int? page)
        {
            var paging = GetPaging(pageSize, page);
            ViewBag.PageSize = paging.Item1;

            var list = _menuService.GetAllSubMenu().ToPagedList(paging.Item2, paging.Item1);
            if (Request.IsAjaxRequest())
                return PartialView("_WebsiteContent", list);
            else
                return View(list);
        }

        [HttpGet]
        public ActionResult AddWebsiteContent(int id = 0)
        {
            var objSubMenu = id != 0 ? _menuService.GetSubMenuById(id) : new SubMainMenuViewModel();
            return View(objSubMenu);
        }

        [HttpPost, ValidateInput(false)]
        public ActionResult AddWebsiteContent(SubMainMenuViewModel objSubMenu)
        {
            var result = _menuService.UpdateSubMenuContent(objSubMenu);
            if (result)
                return RedirectToAction("ManageWebsiteContent");
            else
                return View(objSubMenu);
        }

        public ActionResult ManageGallery(int? pageSize, int? page)
        {
            var paging = GetPaging(pageSize, page);
            ViewBag.PageSize = paging.Item1;

            var list = _menuService.GetAllGallery().ToPagedList(paging.Item2, paging.Item1);
            if (Request.IsAjaxRequest())
                return PartialView("_Gallery", list);
            else
                return View(list);
        }

        [HttpGet]
        public ActionResult AddGallery(int id = 0)
        {
            ViewBag.AlbumData = _menuService.GetAllAlbum().Where(x => x.IsActive);
            var objGallery = id != 0 ? _menuService.GetGalleryById(id) : new GalleryViewModel();
            return View(objGallery);
        }

        [HttpPost]
        public ActionResult AddGallery(GalleryViewModel objGallery, HttpPostedFileBase galleryImage)
        {
            if (galleryImage != null && galleryImage.ContentLength > 0)
            {
                string extension = Path.GetExtension(galleryImage.FileName);
                string pic = $"{Guid.NewGuid()}{extension}";
                string imagePath = ConfigurationManager.AppSettings["ImagePath"];
                string path = Path.Combine(Server.MapPath(imagePath), pic);

                galleryImage.SaveAs(path);
                objGallery.GalleryPath = (imagePath.Replace("~", "..")) + pic;
            }

            bool result;
            if (objGallery.id == 0)
                result = _menuService.SaveGallery(objGallery);
            else
                result = _menuService.UpdateGallery(objGallery);

            if (result)
                return RedirectToAction("ManageGallery");
            else
                return View(objGallery);
        }

        public ActionResult ManageAlbum(int? pageSize, int? page)
        {
            var paging = GetPaging(pageSize, page);
            ViewBag.PageSize = paging.Item1;

            var list = _menuService.GetAllAlbum().ToPagedList(paging.Item2, paging.Item1);
            if (Request.IsAjaxRequest())
                return PartialView("_Album", list);
            else
                return View(list);
        }

        [HttpGet]
        public ActionResult AddAlbum(int id = 0)
        {
            var objAlbum = id != 0 ? _menuService.GetAlbumById(id) : new AlbumViewModel();
            return View(objAlbum);
        }

        [HttpPost]
        public ActionResult AddAlbum(AlbumViewModel objAlbum)
        {
            bool result;
            if (objAlbum.id == 0)
                result = _menuService.SaveAlbum(objAlbum);
            else
                result = _menuService.UpdateAlbum(objAlbum);

            if (result)
                return RedirectToAction("ManageAlbum");
            else
                return View(objAlbum);
        }

        [HttpGet]
        public ActionResult DeleteGalleryImage(int id)
        {
            bool result = id != 0 && _menuService.DeleteGalleryItemById(id, UserAuthenticate.LogId);
            if (result)
                return RedirectToAction("ManageGallery");
            else
                return View();
        }

        public ActionResult ManagePayment(int? pageSize, int? page)
        {
            var paging = GetPaging(pageSize, page);
            ViewBag.PageSize = paging.Item1;

            var list = _menuService.GetAllPayment().ToPagedList(paging.Item2, paging.Item1);
            if (Request.IsAjaxRequest())
                return PartialView("_Payment", list);
            else
                return View(list);
        }

        public ActionResult UserManual()
        {
            ViewBag.docpath = "https://docs.google.com/gview?url=http://indianlotus.co.nz/content/ProductImage/ShoppingDoc.docx&embedded=true";
            return View();
        }
    }
}


