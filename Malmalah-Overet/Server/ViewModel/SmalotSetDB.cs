using System;
using Model;

namespace ViewModel
{
    /// <summary>Data-access object for the SmalotSet table.</summary>
    public class SmalotSetDB : BaseDB
    {
        // ── Read ──────────────────────────────────────────────────────

        public SmalotSetList SelectAll()
        {
            Command.CommandText = "SELECT * FROM SmalotSet";
            return new SmalotSetList(base.Select());
        }

        public SmalotSet SelectById(int id)
        {
            Command.CommandText = $"SELECT * FROM SmalotSet WHERE Id = {id}";
            var list = new SmalotSetList(base.Select());
            return list.Count > 0 ? list[0] : null;
        }

        // ── Write ─────────────────────────────────────────────────────

        public void Insert(SmalotSet smalotSet)
        {
            string sql = $"INSERT INTO SmalotSet (PieceCount) VALUES ({smalotSet.PieceCount})";
            base.SaveChanges(sql);
            smalotSet.Id = base.LastInsertedId;
        }

        public void Update(SmalotSet smalotSet)
        {
            string sql = $"UPDATE SmalotSet SET PieceCount = {smalotSet.PieceCount} " +
                         $"WHERE Id = {smalotSet.Id}";
            base.SaveChanges(sql);
        }

        public void Delete(SmalotSet smalotSet)
        {
            string sql = $"DELETE FROM SmalotSet WHERE Id = {smalotSet.Id}";
            base.SaveChanges(sql);
        }

        // ── BaseDB factory implementation ─────────────────────────────

        public override BaseEntity NewEntity() => new SmalotSet();

        public override BaseEntity CreateModel(BaseEntity entity)
        {
            var s = (SmalotSet)entity;
            s.Id         = Convert.ToInt32(Reader["Id"]);
            s.PieceCount = Convert.ToInt32(Reader["PieceCount"]);
            return s;
        }
    }
}
