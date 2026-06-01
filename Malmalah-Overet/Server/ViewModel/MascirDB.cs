using System;
using Model;

namespace ViewModel
{
    /// <summary>Data-access object for the Mascir (Lessor) table.</summary>
    public class MascirDB : BaseDB
    {
        private readonly CitiesDB _citiesDB = new CitiesDB();

        // ── Read ──────────────────────────────────────────────────────

        public MascirList SelectAll()
        {
            Command.CommandText = "SELECT * FROM Mascir";
            return new MascirList(base.Select());
        }

        public Mascir SelectById(int id)
        {
            Command.CommandText = $"SELECT * FROM Mascir WHERE Id = {id}";
            var list = new MascirList(base.Select());
            return list.Count > 0 ? list[0] : null;
        }

        // ── Write ─────────────────────────────────────────────────────

        public void Insert(Mascir mascir)
        {
            string sql = $"INSERT INTO Mascir (Name, Telephone, Mail, Notes, City) " +
                         $"VALUES ('{mascir.Name}', '{mascir.Telephone}', '{mascir.Mail}', " +
                         $"'{mascir.Notes}', {mascir.City.Id})";
            base.SaveChanges(sql);
            mascir.Id = base.LastInsertedId;
        }

        public void Update(Mascir mascir)
        {
            string sql = $"UPDATE Mascir SET " +
                         $"Name      = '{mascir.Name}', " +
                         $"Telephone = '{mascir.Telephone}', " +
                         $"Mail      = '{mascir.Mail}', " +
                         $"Notes     = '{mascir.Notes}', " +
                         $"City      = {mascir.City.Id} " +
                         $"WHERE Id  = {mascir.Id}";
            base.SaveChanges(sql);
        }

        public void UpdateRating(int mascirId, int newRating)
        {
            string sql = $"UPDATE Mascir SET Rating = {newRating} WHERE Id = {mascirId}";
            base.SaveChanges(sql);
        }

        public void Delete(Mascir mascir)
        {
            string sql = $"DELETE FROM Mascir WHERE Id = {mascir.Id}";
            base.SaveChanges(sql);
        }

        // ── BaseDB factory implementation ─────────────────────────────

        public override BaseEntity NewEntity() => new Mascir();

        public override BaseEntity CreateModel(BaseEntity entity)
        {
            var m = (Mascir)entity;
            m.Id        = Convert.ToInt32(Reader["Id"]);
            m.Name      = Convert.ToString(Reader["Name"]);
            m.Telephone = Convert.ToString(Reader["Telephone"]);
            m.Mail      = Convert.ToString(Reader["Mail"]);
            m.Notes     = Convert.ToString(Reader["Notes"]);
            m.Rating    = Convert.ToInt32(Reader["Rating"]);
            int cityId  = Convert.ToInt32(Reader["City"]);
            m.City      = _citiesDB.SelectById(cityId);
            return m;
        }
    }
}
