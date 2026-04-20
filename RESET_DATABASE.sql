    -- COMPLETE DATABASE RESET SCRIPT
-- Run this entire script to fix the password column issue

-- Step 1: Drop the old database completely
DROP DATABASE IF EXISTS starbuko;

-- Step 2: Create fresh database
CREATE DATABASE starbuko;
USE starbuko;

-- Step 3: Create users table with PASSWORD column (not password_hash)
CREATE TABLE users (
    user_id INT PRIMARY KEY AUTO_INCREMENT,
    username VARCHAR(50) UNIQUE NOT NULL,
    password VARCHAR(255) NOT NULL,
    role ENUM('Cashier', 'Administrator') NOT NULL,
    full_name VARCHAR(100) NOT NULL,
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    is_active BOOLEAN DEFAULT TRUE
);

-- Step 4: Create products table
CREATE TABLE products (
    product_id INT PRIMARY KEY AUTO_INCREMENT,
    product_name VARCHAR(100) NOT NULL,
    price DECIMAL(10, 2) NOT NULL,
    image_path VARCHAR(255),
    is_active BOOLEAN DEFAULT TRUE,
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP
);

-- Step 5: Create transactions table
CREATE TABLE transactions (
    transaction_id INT PRIMARY KEY AUTO_INCREMENT,
    cashier_id INT NOT NULL,
    transaction_date TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    total_amount DECIMAL(10, 2) NOT NULL,
    amount_tendered DECIMAL(10, 2) NOT NULL,
    change_amount DECIMAL(10, 2) NOT NULL,
    FOREIGN KEY (cashier_id) REFERENCES users(user_id)
);

-- Step 6: Create transaction_items table
CREATE TABLE transaction_items (
    item_id INT PRIMARY KEY AUTO_INCREMENT,
    transaction_id INT NOT NULL,
    product_id INT NOT NULL,
    quantity INT NOT NULL,
    unit_price DECIMAL(10, 2) NOT NULL,
    total_price DECIMAL(10, 2) NOT NULL,
    cup_size ENUM('Regular', 'Grande', 'Venti') DEFAULT 'Regular',
    FOREIGN KEY (transaction_id) REFERENCES transactions(transaction_id),
    FOREIGN KEY (product_id) REFERENCES products(product_id)
);

-- Step 7: Insert users with plain text passwords
INSERT INTO users (username, password, role, full_name) VALUES
('root', 'root', 'Administrator', 'Root Administrator'),
('cashier', 'cashier', 'Cashier', 'Cashier User'),
('cashier1', 'cashier123', 'Cashier', 'Juan Dela Cruz'),
('admin1', 'admin123', 'Administrator', 'Maria Santos');

-- Step 8: Insert sample products
INSERT INTO products (product_name, price, image_path) VALUES
('chocolate_chip', 180.00, 'chocolate_chip.jpg'),
('dark_caramel_frappucino', 150.00, 'dark_caramel_frappucino.jpg'),
('dragon_drink', 165.00, 'dragon_drink.jpeg'),
('matcha_latte', 160.00, 'matcha_latte.jpeg'),
('pink_drink', 170.00, 'pink_drink.jpeg'),
('strawberries_cream', 175.00, 'strawberries_cream.jpg'),
('strawberry_acai', 170.00, 'strawberry_acai.jpeg'),
('xoxo_frappucino', 180.00, 'xoxo_frappucino.jpeg');

-- Step 9: Verify the setup
SELECT 'Users table:' as info;
SELECT user_id, username, password, role, full_name FROM users;

SELECT 'Products table:' as info;
SELECT product_id, product_name, price FROM products;

SELECT 'Setup Complete!' as result;
