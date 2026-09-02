using MvcMusicStore.Models;
using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace MvcMusicStore.Controllers
{
    public class StoreController : Controller
    {
        private readonly MusicStoreEntities storeDB;

        public StoreController(MusicStoreEntities context)
        {
            storeDB = context;
        }

        //
        // GET: /Store/
        public ActionResult Index()
        {
            var genres = storeDB.Genres.ToList();
            return View(genres);
        }

        //
        // GET: /Store/Browse?genre=Disco
        public ActionResult Browse(string genre)
        {
            // Retrieve Genre and its Associated Albums from database
            var genreModel = storeDB.Genres.Include(g => g.Albums).Single(g => g.Name == genre);
            return View(genreModel);
        }

        //
        // GET: /Store/Details/5
        public ActionResult Details(int id)
        {
            var album = storeDB.Albums.Find(id);
            return View(album);
        }
    }

    /// <summary>
    /// ViewComponent replacement for the former [ChildActionOnly] GenreMenu action.
    /// Invoke from views with: @await Component.InvokeAsync("GenreMenu")
    /// </summary>
    public class GenreMenuViewComponent : ViewComponent
    {
        private readonly MusicStoreEntities _storeDB;

        public GenreMenuViewComponent(MusicStoreEntities context)
        {
            _storeDB = context;
        }

        public IViewComponentResult Invoke()
        {
            var genres = _storeDB.Genres.ToList();
            return View(genres);
        }
    }
}
