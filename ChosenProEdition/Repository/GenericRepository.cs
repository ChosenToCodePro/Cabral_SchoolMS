using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data;
using System.Data.Common;
using System.Data.SqlClient;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace BasicStudentInfo.Repository
{
    public class GenericRepository<T>: Interface<T> where T : class
    {
        IDbConnection connection;
        readonly string connectionString = "Server=PL15\\SQLEXPRESS ; Database=cabral_db; Trusted_Connection=True; MultipleActiveResultSets=True";
        public GenericRepository()
        {
             connection = new IDbConnection(connectionString);
        }

        public string GetTableName(){
            string tableName = "";
            var type = typeof(T);
            var tableAttr = type.GetCustomAttributes<TableAttribute>();
            if (tableAttr != null) {
                tableName = $"[{tableAttr.Name}]";
            }
        }
        public string GetColumnNames(bool excludeKey = true)
        {
            var type = typeof(T);
            var columns = string.Join(",", type.GetProperties()
                .Where(p => !excludeKey || !p.IsDefined(typeof(KeyAttribute)))
                .Select(p =>
                {
                    var columnAttr = p.GetCustomAttribute<ColumnAttribute>();
                    return columnAttr != null ? columnAttr.Name : p.Name;
                }));
            return columns;
        }

        public string GetColumnValues(bool excludeKey = true)
        {
            var columnValues = typeof(T).GetProperties()
                .Where(p => !excludeKey || p.GetCustomAttribute<KeyAttribute>() == null);
            var values = string.Join(",", columnValues.Select(p =>
            {
                return $"@{p.Name}";
            }));

            return values;
        }

        public bool Add(T entity)
        {
            string tableName = GetTableName();
            string columns = GetColumnNames();
            string values = GetColumnValues();

            string query = $"INSERT INTO {tableName} ({columns}) VALUES ({values})";

            int affectedRow = 0;
            affectedRow = connection.Execute(query, Entity);
            return affectedRow == 1;
        }

        public T GetById(int id)
        {
            throw new NotImplementedException();
        }

        public IEnumerable<T> GetAll()
        {
            throw new NotImplementedException();
        }

        public bool Update(T entity)
        {
            throw new NotImplementedException();
        }

        public bool Delete(int id)
        {
            throw new NotImplementedException();
        }
    }
}
