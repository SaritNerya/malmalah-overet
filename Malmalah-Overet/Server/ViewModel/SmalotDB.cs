using System;
using Model;

namespace ViewModel
{
    /// <summary>
    /// Data-access object for the Smalot (Dress) table.
    /// Handles full CRUD operations including joined lookups for Mascir, Color, and Set data.
    /// </summary>
    public class SmalotDB : BaseDB
    {
        private readonly MascirDB    _mascirDB    = new MascirDB();
        private readonly ZevaDB      _zevaDB      = new ZevaDB();
        private readonly SmalotSetDB _smalotSetDB = new SmalotSetDB();

        // ── Read ──────────────────────────────────────────────────────

        public SmalotList SelectAll()
        {
            Command.CommandText = "SELECT * FROM Smalot";
            return new SmalotList(base.Select());
        }

        public Smalot SelectById(int id)
        {
            Command.CommandText = $"SELECT * FROM Smalot WHERE Id = {id}";
            var list = new SmalotList(base.Select());
            return list.Count > 0 ? list[0] : null;
        }

        /// <summary>Returns all dresses belonging to a specific lessor.</summary>
        public SmalotList SelectByMascir(int mascirId)
        {
            Command.CommandText = $"SELECT * FROM Smalot WHERE IdMascir = {mascirId}";
            return new SmalotList(base.Select());
        }

        /// <summary>Returns all dresses at or below the given price.</summary>
        public SmalotList SelectByMaxPrice(int maxPrice)
        {
            Command.CommandText = $"SELECT * FROM Smalot WHERE Price <= {maxPrice}";
            return new SmalotList(base.Select());
        }

        /// <summary>Returns all dresses of a specific color.</summary>
        public SmalotList SelectByColor(int colorId)
        {
            Command.CommandText = $"SELECT * FROM Smalot WHERE Color = {colorId}";
            return new SmalotList(base.Select());
        }

        // ── Write ─────────────────────────────────────────────────────

        /// <summary>
        /// Inserts a new dress listing. If the dress is not part of a set,
        /// MisSet defaults to 0.
        /// </summary>
        public void Insert(Smalot smalot)
        {
            int setId = smalot.SetDetails?.Id ?? 0;
            string sql =
                $"INSERT INTO Smalot (Price, IdMascir, IsSet, Color, Size, MisShimoosh, Notes, ImagePath, DressRating, MisSet) " +
                $"VALUES ({smalot.Price}, {smalot.Mascir.Id}, '{smalot.IsSet}', {smalot.Color.Id}, " +
                $"'{smalot.Size}', {smalot.TimesRented}, '{smalot.Notes}', " +
                $"'{smalot.ImagePath}', {smalot.DressRating}, {setId})";

            base.SaveChanges(sql);
            smalot.Id = base.LastInsertedId;
        }

        public void Update(Smalot smalot)
        {
            string sql =
                $"UPDATE Smalot SET " +
                $"Price       = {smalot.Price}, " +
                $"MisShimoosh = {smalot.TimesRented}, " +
                $"Notes       = '{smalot.Notes}', " +
                $"ImagePath   = '{smalot.ImagePath}', " +
                $"DressRating = {smalot.DressRating} " +
                $"WHERE Id    = {smalot.Id}";
            base.SaveChanges(sql);
        }

        public void UpdateRating(int smalotId, int newRating)
        {
            string sql = $"UPDATE Smalot SET DressRating = {newRating} WHERE Id = {smalotId}";
            base.SaveChanges(sql);
        }

        public void Delete(Smalot smalot)
        {
            string sql = $"DELETE FROM Smalot WHERE Id = {smalot.Id}";
            base.SaveChanges(sql);
        }

        // ── BaseDB factory implementation ─────────────────────────────

        public override BaseEntity NewEntity() => new Smalot();

        public override BaseEntity CreateModel(BaseEntity entity)
        {
            var s = (Smalot)entity;

            s.Id          = Convert.ToInt32(Reader["Id"]);
            s.Price       = Convert.ToInt32(Reader["Price"]);
            s.IsSet       = Convert.ToBoolean(Reader["IsSet"]);
            s.Size        = Convert.ToString(Reader["Size"]);
            s.TimesRented = Convert.ToInt32(Reader["MisShimoosh"]);
            s.Notes       = Convert.ToString(Reader["Notes"]);
            s.DressRating = Convert.ToInt32(Reader["DressRating"]);

            // Image path may be null for older listings
            try { s.ImagePath = Convert.ToString(Reader["ImagePath"]); }
            catch { s.ImagePath = null; }

            // Resolve foreign keys
            int mascirId = Convert.ToInt32(Reader["IdMascir"]);
            s.Mascir = _mascirDB.SelectById(mascirId);

            int colorId = Convert.ToInt32(Reader["Color"]);
            s.Color = _zevaDB.SelectById(colorId);

            int setId = Convert.ToInt32(Reader["MisSet"]);
            s.SetDetails = setId > 0 ? _smalotSetDB.SelectById(setId) : null;

            return s;
        }
    }
}
