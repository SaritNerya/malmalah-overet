using System;
using Model;

namespace ViewModel
{
    /// <summary>Data-access object for the Colors (Zeva) lookup table.</summary>
    public class ZevaDB : BaseDB
    {
        // ── Read ──────────────────────────────────────────────────────

        public ZevaList SelectAll()
        {
            Command.CommandText = "SELECT * FROM Colors";
            return new ZevaList(base.Select());
        }

        public Zeva SelectById(int id)
        {
            Command.CommandText = $"SELECT * FROM Colors WHERE Id = {id}";
            var list = new ZevaList(base.Select());
            return list.Count > 0 ? list[0] : null;
        }

        // ── Write ─────────────────────────────────────────────────────

        public void Insert(Zeva zeva)
        {
            string sql = $"INSERT INTO Colors (ColorName) VALUES ('{zeva.ColorName}')";
            base.SaveChanges(sql);
            zeva.Id = base.LastInsertedId;
        }

        public void Update(Zeva zeva)
        {
            string sql = $"UPDATE Colors SET ColorName = '{zeva.ColorName}' WHERE Id = {zeva.Id}";
            base.SaveChanges(sql);
        }

        public void Delete(Zeva zeva)
        {
            string sql = $"DELETE FROM Colors WHERE Id = {zeva.Id}";
            base.SaveChanges(sql);
        }

        // ── BaseDB factory implementation ─────────────────────────────

        public override BaseEntity NewEntity() => new Zeva();

        public override BaseEntity CreateModel(BaseEntity entity)
        {
            var z = (Zeva)entity;
            z.Id        = Convert.ToInt32(Reader["Id"]);
            z.ColorName = Convert.ToString(Reader["ColorName"]);
            return z;
        }
    }
}
