using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppFetchICA.Help
{
    public static class ExtensionMethods
    {
        public static DataTable ToDataTable<T>(this IEnumerable<T> data)
        {
            try
            {
                DataTable dt = new DataTable();
                var properties = typeof(T).GetProperties();
                //agregar las columnas de la DT
                foreach (var prop in properties)
                {
                    //verificar si es nullable
                    var type = Nullable.GetUnderlyingType(prop.PropertyType);
                    dt.Columns.Add(prop.Name, type ?? prop.PropertyType);
                }
                //guardar la información en la DT
                foreach (var item in data)
                {
                    var row = dt.NewRow();

                    foreach (var property in properties)
                    {
                        row[property.Name] = property.GetValue(item) ?? DBNull.Value;
                    }

                    dt.Rows.Add(row);
                }

                return dt;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

    }
}
