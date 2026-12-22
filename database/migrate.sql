USE tireshop;


CREATE TABLE IF NOT EXISTS raw_import (
    order_no INT NOT NULL,
    order_date DATE NOT NULL,
    customer_name VARCHAR(100) NOT NULL,
    email VARCHAR(150) NOT NULL,
    phone VARCHAR(30),
    brand VARCHAR(80) NOT NULL,
    product_name VARCHAR(150) NOT NULL,
    category VARCHAR(80) NOT NULL,
    size VARCHAR(30) NOT NULL,
    season VARCHAR(30) NOT NULL,
    price DECIMAL(10,2) NOT NULL,
    quantity INT NOT NULL,
    status VARCHAR(30) NOT NULL
);


DELETE FROM raw_import;

INSERT INTO raw_import VALUES
(1001,'2026-12-20','Иван Петров','ivan@example.com','+7-900-111-22-33','Michelin','Michelin Primacy 4','Легковые','205/55 R16','Летняя',8200,4,'Новый'),
(1002,'2026-12-21','Анна Смирнова','anna@example.com','+7-900-222-33-44','Nokian','Nokian Hakkapeliitta 10','Легковые','195/65 R15','Зимняя',9900,4,'В обработке'),
(1003,'2026-12-21','Иван Петров','ivan@example.com','+7-900-111-22-33','Continental','ContiPremiumContact 6','Легковые','225/45 R17','Летняя',10500,2,'Доставлен'),
(1004,'2026-12-22','Олег Сидоров','oleg@example.com','+7-900-333-44-55','Bridgestone','Blizzak Ice','Внедорожники','215/60 R17','Зимняя',11200,4,'Новый');

-- 1. Перенос пользователей
INSERT IGNORE INTO users (full_name, email, phone, password_hash, role)
SELECT DISTINCT customer_name, email, phone, 'CHANGE_ME_HASH', 'customer'
FROM raw_import;

-- 2. Перенос категорий и производителей
INSERT IGNORE INTO categories (name)
SELECT DISTINCT category FROM raw_import;

INSERT IGNORE INTO brands (name)
SELECT DISTINCT brand FROM raw_import;

-- 3. Перенос товаров
INSERT INTO products
(name, brand_id, category_id, width, profile, diameter, season, price, stock)
SELECT DISTINCT
    r.product_name,
    b.id,
    c.id,
    CAST(SUBSTRING_INDEX(r.size, '/', 1) AS UNSIGNED),
    CAST(SUBSTRING_INDEX(SUBSTRING_INDEX(r.size, '/', -1), ' ', 1) AS UNSIGNED),
    CAST(SUBSTRING_INDEX(r.size, 'R', -1) AS UNSIGNED),
    r.season,
    r.price,
    20
FROM raw_import r
JOIN brands b ON b.name = r.brand
JOIN categories c ON c.name = r.category
WHERE NOT EXISTS (
    SELECT 1 FROM products p
    WHERE p.name = r.product_name AND p.brand_id = b.id
);

-- 4. Перенос заказов
INSERT INTO orders (user_id, total_price, status, created_at)
SELECT
    u.id,
    SUM(r.price * r.quantity),
    MAX(r.status),
    MIN(r.order_date)
FROM raw_import r
JOIN users u ON u.email = r.email
WHERE NOT EXISTS (
    SELECT 1 FROM orders o
    WHERE o.user_id = u.id AND DATE(o.created_at) = r.order_date
      AND o.total_price = (
        SELECT SUM(r2.price * r2.quantity)
        FROM raw_import r2
        WHERE r2.order_no = r.order_no
      )
)
GROUP BY r.order_no, u.id;

-- 5. Перенос строк заказов
INSERT INTO order_items (order_id, product_id, quantity, price_at_order)
SELECT
    o.id,
    p.id,
    r.quantity,
    r.price
FROM raw_import r
JOIN users u ON u.email = r.email
JOIN products p ON p.name = r.product_name
JOIN orders o ON o.user_id = u.id
    AND DATE(o.created_at) = r.order_date
    AND o.total_price = (
        SELECT SUM(r2.price * r2.quantity)
        FROM raw_import r2
        WHERE r2.order_no = r.order_no
    )
WHERE NOT EXISTS (
    SELECT 1 FROM order_items oi
    WHERE oi.order_id = o.id AND oi.product_id = p.id
);

-- Проверка
SELECT 'users' AS table_name, COUNT(*) AS rows_count FROM users
UNION ALL SELECT 'categories', COUNT(*) FROM categories
UNION ALL SELECT 'brands', COUNT(*) FROM brands
UNION ALL SELECT 'products', COUNT(*) FROM products
UNION ALL SELECT 'orders', COUNT(*) FROM orders
UNION ALL SELECT 'order_items', COUNT(*) FROM order_items;
