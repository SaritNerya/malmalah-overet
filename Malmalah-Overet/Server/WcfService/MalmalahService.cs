using System;
using System.Drawing;
using System.IO;
using Model;
using ViewModel;

namespace WcfService
{
    /// <summary>
    /// WCF service facade exposed to the WPF client.
    /// All database interaction is routed through this class.
    /// It also handles image file I/O on the server side.
    /// </summary>
    public class MalmalahService : IMalmalahService
    {
        // ── DB instances ──────────────────────────────────────────────
        private readonly CitiesDB    _citiesDB    = new CitiesDB();
        private readonly MascirDB    _mascirDB    = new MascirDB();
        private readonly SmalotDB    _smalotDB    = new SmalotDB();
        private readonly SmalotSetDB _smalotSetDB = new SmalotSetDB();
        private readonly ZevaDB      _zevaDB      = new ZevaDB();

        // ── Path helper ───────────────────────────────────────────────

        public string GetCurrentPath() => BaseDB.GetCurrentPath();

        // ── Image I/O ─────────────────────────────────────────────────

        /// <summary>Reads an image file from the server's Pic folder and returns it as bytes.</summary>
        public byte[] GetImage(string fileName)
        {
            string path = Path.Combine(BaseDB.GetCurrentPath(), "Pic", fileName);
            return File.Exists(path) ? File.ReadAllBytes(path) : null;
        }

        /// <summary>Saves a byte array as an image file in the server's Pic folder.</summary>
        public void SaveImage(byte[] imageBytes, string fileName)
        {
            using (var stream = new MemoryStream(imageBytes))
            {
                Image img  = Image.FromStream(stream);
                string dir = Path.Combine(BaseDB.GetCurrentPath(), "Pic");
                Directory.CreateDirectory(dir);
                img.Save(Path.Combine(dir, fileName));
            }
        }

        // ── Cities ────────────────────────────────────────────────────

        public CitiesList GetAllCities()           => _citiesDB.SelectAll();
        public void       AddCity(Cities city)     => _citiesDB.Insert(city);
        public void       UpdateCity(Cities city)  => _citiesDB.Update(city);
        public void       DeleteCity(Cities city)  => _citiesDB.Delete(city);

        // ── Mascir (Lessors) ──────────────────────────────────────────

        public MascirList GetAllMascir()              => _mascirDB.SelectAll();
        public void       AddMascir(Mascir mascir)    => _mascirDB.Insert(mascir);
        public void       UpdateMascir(Mascir mascir) => _mascirDB.Update(mascir);
        public void       DeleteMascir(Mascir mascir) => _mascirDB.Delete(mascir);

        public void RateMascir(int mascirId, int rating)
        {
            if (rating < 1 || rating > 5)
                throw new ArgumentOutOfRangeException(nameof(rating), "Rating must be between 1 and 5.");
            _mascirDB.UpdateRating(mascirId, rating);
        }

        // ── Smalot (Dresses) ──────────────────────────────────────────

        public SmalotList GetAllSmalot()              => _smalotDB.SelectAll();
        public SmalotList GetSmalotByMascir(int id)   => _smalotDB.SelectByMascir(id);
        public SmalotList GetSmalotByMaxPrice(int max) => _smalotDB.SelectByMaxPrice(max);
        public SmalotList GetSmalotByColor(int colorId) => _smalotDB.SelectByColor(colorId);
        public void       AddSmalot(Smalot smalot)    => _smalotDB.Insert(smalot);
        public void       UpdateSmalot(Smalot smalot) => _smalotDB.Update(smalot);
        public void       DeleteSmalot(Smalot smalot) => _smalotDB.Delete(smalot);

        public void RateDress(int smalotId, int rating)
        {
            if (rating < 1 || rating > 5)
                throw new ArgumentOutOfRangeException(nameof(rating), "Rating must be between 1 and 5.");
            _smalotDB.UpdateRating(smalotId, rating);
        }

        // ── SmalotSet ─────────────────────────────────────────────────

        public SmalotSetList GetAllSmalotSets()                  => _smalotSetDB.SelectAll();
        public void          AddSmalotSet(SmalotSet set)         => _smalotSetDB.Insert(set);
        public void          UpdateSmalotSet(SmalotSet set)      => _smalotSetDB.Update(set);
        public void          DeleteSmalotSet(SmalotSet set)      => _smalotSetDB.Delete(set);

        // ── Colors (Zeva) ─────────────────────────────────────────────

        public ZevaList GetAllColors()          => _zevaDB.SelectAll();
        public void     AddColor(Zeva zeva)     => _zevaDB.Insert(zeva);
        public void     UpdateColor(Zeva zeva)  => _zevaDB.Update(zeva);
        public void     DeleteColor(Zeva zeva)  => _zevaDB.Delete(zeva);
    }
}
