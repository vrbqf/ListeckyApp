using System.Collections.Generic;
using System.Linq;
using LiteDB;

namespace ListeckyApp
{
    public class ListecekDatabase
    {
        private const string DbPath = "listecky.db";

        public List<Listecek> NactiVse()
        {
            using (var db = new LiteDatabase(DbPath))
            {
                var kolekce = db.GetCollection<Listecek>("listecky");
                return kolekce.FindAll().ToList();
            }
        }

        public void Uloz(Listecek listecek)
        {
            using (var db = new LiteDatabase(DbPath))
            {
                var kolekce = db.GetCollection<Listecek>("listecky");
                kolekce.Upsert(listecek);
            }
        }

        public void Smaz(int id)
        {
            using (var db = new LiteDatabase(DbPath))
            {
                var kolekce = db.GetCollection<Listecek>("listecky");
                kolekce.Delete(id);
            }
        }
    }
}