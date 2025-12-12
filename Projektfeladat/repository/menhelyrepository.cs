using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Projektfeladat.interfaces;
using SQLite;

namespace Projektfeladat.repository
{
    public class menhelyrepository<T>:IBaseRepository<T> where T : TableData, new()
    {
        SQLiteConnection connection;
        public string StatusMsg { get; set; }

        public menhelyrepository()
        {
            connection = new SQLiteConnection(dbconfig.DatabasePath, dbconfig.Flags);
            connection.CreateTable<T>();
        }

        public void NewItem(T item)
        {
            int result = 0;
            try
            {
                result = connection.Insert(item);
                StatusMsg = $"{result} elem hozzáadva";
            }
            catch (Exception ex)
            {
                StatusMsg = $"Hiba:{ex.Message}";                
            }
        }

        public void UpdateItem(T item)
        {
            int result = 0;
            try
            {
                result = connection.Update(item);
                StatusMsg = $"{result} elem módosítva";
            }
            catch (Exception ex)
            {
                StatusMsg = $"Hiba:{ex.Message}";
            }
        }

        public void DeleteItem(T item)
        {
            int result = 0;
            try
            {
                result = connection.Delete(item);
                StatusMsg = $"{result} elem törölve";
            }
            catch (Exception ex)
            {
                StatusMsg = $"Hiba:{ex.Message}";
            }
        }

        public List<T> GetItems()
        {
            try
            {
                return connection.Table<T>().ToList();
                            }
            catch (Exception ex)
            {
                StatusMsg = $"Hiba:{ex.Message}";
            }
            return null;
        }

        public void Dispose()
        {
            connection.Close();
        }


    }
}

