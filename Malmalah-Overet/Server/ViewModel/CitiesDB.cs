using System;
using Model;

namespace ViewModel
{
    /// <summary>Data-access object for the Cities lookup table.</summary>
    public class CitiesDB : BaseDB
    {
        // ── Read ──────────────────────────────────────────────────────

        public CitiesList SelectAll()
        {
            Command.CommandText = "SELECT * FROM Cities";
            return new CitiesList(base.Select());
        }

        public Cities SelectById(int id)
        {
            Command.CommandText = $"SELECT * FROM Cities WHERE Id = {id}";
            var list = new CitiesList(base.Select());
            return list.Count > 0 ? list[0] : null;
        }

        // ── Write ─────────────────────────────────────────────────────

        public void Insert(Cities city)
        {
            string sql = $"INSERT INTO Cities (City) VALUES ('{city.City}')";
            base.SaveChanges(sql);
            city.Id = base.LastInsertedId;
        }

        public void Update(Cities city)
        {
            string sql = $"UPDATE Cities SET City = '{city.City}' WHERE Id = {city.Id}";
            base.SaveChanges(sql);
        }

        public void Delete(Cities city)
        {
            string sql = $"DELETE FROM Cities WHERE Id = {city.Id}";
            base.SaveChanges(sql);
        }

        // ── BaseDB factory implementation ─────────────────────────────

        public override BaseEntity NewEntity()    => new Cities();

        public override BaseEntity CreateModel(BaseEntity entity)
        {
            var c = (Cities)entity;
            c.Id   = Convert.ToInt32(Reader["Id"]);
            c.City = Convert.ToString(Reader["City"]);
            return c;
        }
    }
}
