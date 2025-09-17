
using Microsoft.AspNetCore.Mvc;
using MvcMusicStore.Models;
using System.Linq;

namespace MvcMusicStore.ViewComponents
{
    public class GenreMenuViewComponent : ViewComponent
    {
        private readonly MusicStoreEntities _storeDB;

        public GenreMenuViewComponent(MusicStoreEntities storeDB)
        {
            _storeDB = storeDB;
        }

        public IViewComponentResult Invoke()
        {
            var genres = _storeDB.Genres.ToList();

            return View(genres);
        }
    }
}