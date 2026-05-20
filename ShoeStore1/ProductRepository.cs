using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoeStore1.Data
{
    public class ProductRepository
    {
        string connectionString = @"Data Source=AMISCOMPUTER\SQLEXPRESS;Initial Catalog=demo-1;Integrated Security=True;";

        public List<Product> GetAll()
        {
            var list = new List<Product>();

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string sql = @"
                    SELECT 
                        [Номер товара] as Id,
                        [Артикул] as Article,
                        [Наименование товара] as Name,
                        [Единица измерения] as Unit,
                        [Цена] as Price,
                        [Поставщик] as Supplier,
                        [Производитель] as Manufacturer,
                        [Категория товара] as Category,
                        [Действующая скидка] as DiscountPercent,
                        [Кол-во на складе] as StockQty,
                        [Описание товара] as Description,
                        [Фото] as Photo
                    FROM Товары";

                using (SqlCommand cmd = new SqlCommand(sql, conn))
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        var product = new Product
                        {
                            Id = Convert.ToInt32(reader["Id"]),
                            Article = reader["Article"].ToString(),
                            Name = reader["Name"].ToString(),
                            Unit = reader["Unit"].ToString(),
                            Price = Convert.ToDecimal(reader["Price"]),
                            Supplier = reader["Supplier"].ToString(),
                            Manufacturer = reader["Manufacturer"].ToString(),
                            Category = reader["Category"].ToString(),
                            DiscountPercent = Convert.ToInt32(reader["DiscountPercent"]),
                            StockQty = Convert.ToInt32(reader["StockQty"]),
                            Description = reader["Description"].ToString(),
                            Photo = reader["Photo"].ToString()
                        };
                        list.Add(product);
                    }
                }
            }
            return list;
        }
    }
}
