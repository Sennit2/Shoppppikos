
using MySql.Data.MySqlClient;

class Database
{
    
    private string connectionString = "server=localhost;user=root;password=admin;database=tireshop;";

    
    public void Connect()
    {
        try
        {
            MySqlConnection connection = new MySqlConnection(connectionString);
            connection.Open();

            Console.WriteLine("Подключение к базе данных успешно!");

            connection.Close();
        }
        catch (Exception ex)
        {
            Console.WriteLine("Ошибка подключения: " + ex.Message);
        }
    }

// Получение списка товаров из базы данных
public void ShowProducts()
{
    try
    {
        MySqlConnection connection = new MySqlConnection(connectionString);
        connection.Open();

        string query = "SELECT id, name, price, stock FROM products";

        MySqlCommand command = new MySqlCommand(query, connection);

        MySqlDataReader reader = command.ExecuteReader();

        Console.WriteLine("\n===== КАТАЛОГ ШИН =====");

        while (reader.Read())
        {
            Console.WriteLine(
                "ID: " + reader["id"] +
                " | Название: " + reader["name"] +
                " | Цена: " + reader["price"] +
                " | Количество: " + reader["stock"]
            );
        }

        reader.Close();
        connection.Close();
    }
    catch (Exception ex)
    {
        Console.WriteLine("Ошибка получения товаров: " + ex.Message);
    }
}


    // Поиск товара по названию
    public void SearchProducts(string name)
    {
        try
        {
            MySqlConnection connection = new MySqlConnection(connectionString);
            connection.Open();

            string query = "SELECT id, name, price, stock FROM products WHERE name LIKE @name";

            MySqlCommand command = new MySqlCommand(query, connection);
            command.Parameters.AddWithValue("@name", "%" + name + "%");

            MySqlDataReader reader = command.ExecuteReader();

            Console.WriteLine("\n===== РЕЗУЛЬТАТЫ ПОИСКА =====");

            while (reader.Read())
            {
                Console.WriteLine(
                    "ID: " + reader["id"] +
                    " | Название: " + reader["name"] +
                    " | Цена: " + reader["price"] +
                    " | Количество: " + reader["stock"]
                );
            }

            reader.Close();
            connection.Close();
        }
        catch (Exception ex)
        {
            Console.WriteLine("Ошибка поиска: " + ex.Message);
        }
    }

    // Сортировка товаров по цене
    public void SortProducts(int choice)
    {
        try
        {
            MySqlConnection connection = new MySqlConnection(connectionString);
            connection.Open();

            string query;

            if (choice == 1)
            {
                query = "SELECT id, name, price, stock FROM products ORDER BY price ASC";
            }
            else
            {
                query = "SELECT id, name, price, stock FROM products ORDER BY price DESC";
            }

            MySqlCommand command = new MySqlCommand(query, connection);
            MySqlDataReader reader = command.ExecuteReader();

            Console.WriteLine("\n===== ОТСОРТИРОВАННЫЕ ТОВАРЫ =====");

            while (reader.Read())
            {
                Console.WriteLine(
                    "ID: " + reader["id"] +
                    " | Название: " + reader["name"] +
                    " | Цена: " + reader["price"] +
                    " | Количество: " + reader["stock"]
                );
            }

            reader.Close();
            connection.Close();
        }
        catch (Exception ex)
        {
            Console.WriteLine("Ошибка сортировки: " + ex.Message);
        }
    }


    // Добавление товара в корзину
    public void AddToCart(int productId, int quantity)
    {
        try
        {
            MySqlConnection connection = new MySqlConnection(connectionString);
            connection.Open();

            int userId = 1;
            int cartId = 0;

            string cartQuery = "SELECT id FROM carts WHERE user_id = @userId";

            MySqlCommand cartCommand = new MySqlCommand(cartQuery, connection);
            cartCommand.Parameters.AddWithValue("@userId", userId);

            object result = cartCommand.ExecuteScalar();

            if (result == null)
            {
                string createCart = "INSERT INTO carts (user_id) VALUES (@userId)";

                MySqlCommand createCommand = new MySqlCommand(createCart, connection);
                createCommand.Parameters.AddWithValue("@userId", userId);
                createCommand.ExecuteNonQuery();

                cartId = (int)createCommand.LastInsertedId;
            }
            else
            {
                cartId = Convert.ToInt32(result);
            }

            string addQuery = "INSERT INTO cart_items (cart_id, product_id, quantity) VALUES (@cartId, @productId, @quantity)";

            MySqlCommand addCommand = new MySqlCommand(addQuery, connection);
            addCommand.Parameters.AddWithValue("@cartId", cartId);
            addCommand.Parameters.AddWithValue("@productId", productId);
            addCommand.Parameters.AddWithValue("@quantity", quantity);

            addCommand.ExecuteNonQuery();

            Console.WriteLine("Товар добавлен в корзину!");

            connection.Close();
        }
        catch (Exception ex)
        {
            Console.WriteLine("Ошибка добавления: " + ex.Message);
        }
    }


    // Просмотр корзины пользователя
    public void ShowCart()
    {
        try
        {
            MySqlConnection connection = new MySqlConnection(connectionString);
            connection.Open();

            string query = @"SELECT products.name, products.price, cart_items.quantity,
                            products.price * cart_items.quantity AS total
                            FROM cart_items
                            JOIN carts ON cart_items.cart_id = carts.id
                            JOIN products ON cart_items.product_id = products.id
                            WHERE carts.user_id = 1";

            MySqlCommand command = new MySqlCommand(query, connection);
            MySqlDataReader reader = command.ExecuteReader();

            decimal sum = 0;

            Console.WriteLine("\n===== МОЯ КОРЗИНА =====");

            while (reader.Read())
            {
                Console.WriteLine(
                    reader["name"] +
                    " | Цена: " + reader["price"] +
                    " | Количество: " + reader["quantity"] +
                    " | Сумма: " + reader["total"]
                );

                sum += Convert.ToDecimal(reader["total"]);
            }

            Console.WriteLine("Итого: " + sum + " руб.");

            reader.Close();
            connection.Close();
        }
        catch (Exception ex)
        {
            Console.WriteLine("Ошибка корзины: " + ex.Message);
        }
    }


    // Оформление заказа из корзины
    public void CreateOrder()
    {
        MySqlConnection connection = new MySqlConnection(connectionString);

        try
        {
            connection.Open();

            MySqlTransaction transaction = connection.BeginTransaction();

            int userId = 1;
            int cartId = 0;
            

            // Находим корзину пользователя
            string cartQuery = "SELECT id FROM carts WHERE user_id = @userId";

            MySqlCommand cartCommand = new MySqlCommand(cartQuery, connection);
            cartCommand.Transaction = transaction;
            cartCommand.Parameters.AddWithValue("@userId", userId);

            object cartResult = cartCommand.ExecuteScalar();

            if (cartResult == null)
            {
                Console.WriteLine("Корзина пуста!");
                transaction.Rollback();
                return;
            }

            cartId = Convert.ToInt32(cartResult);

            // Проверяем наличие товаров на складе
            string stockQuery = @"SELECT products.name, products.stock, cart_items.quantity
                      FROM cart_items
                      JOIN products ON cart_items.product_id = products.id
                      WHERE cart_items.cart_id = @cartId";

            MySqlCommand stockCommand = new MySqlCommand(stockQuery, connection);
            stockCommand.Transaction = transaction;
            stockCommand.Parameters.AddWithValue("@cartId", cartId);

            MySqlDataReader stockReader = stockCommand.ExecuteReader();

            while (stockReader.Read())
            {
                string productName = stockReader["name"].ToString();
                int stock = Convert.ToInt32(stockReader["stock"]);
                int quantity = Convert.ToInt32(stockReader["quantity"]);

                if (quantity > stock)
                {
                    Console.WriteLine("Недостаточно товара на складе: " + productName);
                    stockReader.Close();
                    transaction.Rollback();
                    return;
                }
            }

            stockReader.Close();

            // Считаем общую стоимость товаров
            string totalQuery = @"SELECT SUM(products.price * cart_items.quantity)
                                  FROM cart_items
                                  JOIN products ON cart_items.product_id = products.id
                                  WHERE cart_items.cart_id = @cartId";

            MySqlCommand totalCommand = new MySqlCommand(totalQuery, connection);
            totalCommand.Transaction = transaction;
            totalCommand.Parameters.AddWithValue("@cartId", cartId);

            object totalResult = totalCommand.ExecuteScalar();

            if (totalResult == DBNull.Value)
            {
                Console.WriteLine("Корзина пуста!");
                transaction.Rollback();
                return;
            }

            decimal totalPrice = Convert.ToDecimal(totalResult);

            // Создаём заказ
            string orderQuery = @"INSERT INTO orders (user_id, total_price, status, created_at)
                      VALUES (@userId, @totalPrice, 'Новый', NOW())";

            MySqlCommand orderCommand = new MySqlCommand(orderQuery, connection);
            orderCommand.Transaction = transaction;
            orderCommand.Parameters.AddWithValue("@userId", userId);
            orderCommand.Parameters.AddWithValue("@totalPrice", totalPrice);

            orderCommand.ExecuteNonQuery();

            int orderId = (int)orderCommand.LastInsertedId;

            // Переносим товары из корзины в заказ
            string itemsQuery = @"INSERT INTO order_items
                                  (order_id, product_id, quantity, price_at_order)
                                  SELECT @orderId, cart_items.product_id,
                                  cart_items.quantity, products.price
                                  FROM cart_items
                                  JOIN products ON cart_items.product_id = products.id
                                  WHERE cart_items.cart_id = @cartId";

            MySqlCommand itemsCommand = new MySqlCommand(itemsQuery, connection);
            itemsCommand.Transaction = transaction;
            itemsCommand.Parameters.AddWithValue("@orderId", orderId);
            itemsCommand.Parameters.AddWithValue("@cartId", cartId);

            itemsCommand.ExecuteNonQuery();

            // Уменьшаем количество товаров на складе
            string updateStockQuery = @"UPDATE products
                            JOIN cart_items ON products.id = cart_items.product_id
                            SET products.stock = products.stock - cart_items.quantity
                            WHERE cart_items.cart_id = @cartId";

            MySqlCommand updateStockCommand = new MySqlCommand(updateStockQuery, connection);
            updateStockCommand.Transaction = transaction;
            updateStockCommand.Parameters.AddWithValue("@cartId", cartId);
            updateStockCommand.ExecuteNonQuery();

            // Очищаем корзину
            string deleteQuery = "DELETE FROM cart_items WHERE cart_id = @cartId";

            MySqlCommand deleteCommand = new MySqlCommand(deleteQuery, connection);
            deleteCommand.Transaction = transaction;
            deleteCommand.Parameters.AddWithValue("@cartId", cartId);

            deleteCommand.ExecuteNonQuery();

            transaction.Commit();

            Console.WriteLine("\nЗаказ успешно оформлен!");
            Console.WriteLine("Номер заказа: " + orderId);
            Console.WriteLine("Стоимость: " + totalPrice + " руб.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Ошибка оформления заказа: " + ex.Message);
        }
        finally
        {
            connection.Close();
        }
    }


}
