using Npgsql;

const string DatabaseName = "fooddb";

// Try to get credentials from environment variables, otherwise use defaults
string password = "Cookie@123!@#";
string username = Environment.GetEnvironmentVariable("PG_USERNAME") ?? "postgres";
string host = Environment.GetEnvironmentVariable("PG_HOST") ?? "localhost";
string port = Environment.GetEnvironmentVariable("PG_PORT") ?? "5432";

// Connection string to postgres database (system database)
string connectionString = $"Host={host};Port={port};Username={username};Password={password};Database=postgres;";

Console.WriteLine("=== Food Database Seeder ===");
Console.WriteLine($"Attempting to connect to PostgreSQL at {host}:{port} as user '{username}'...\n");

try
{
    // Connect to PostgreSQL default database
    using var conn = new NpgsqlConnection(connectionString);
    await conn.OpenAsync();
    Console.WriteLine("✓ Connected to PostgreSQL successfully.\n");

    // Check if database exists
    using var cmd = conn.CreateCommand();
    cmd.CommandText = $"SELECT COUNT(*) FROM pg_database WHERE datname = '{DatabaseName}'";
    var exists = (long?)await cmd.ExecuteScalarAsync() > 0;

    if (!exists)
    {
        Console.WriteLine($"Creating database '{DatabaseName}'...");
        cmd.CommandText = $"CREATE DATABASE {DatabaseName}";
        await cmd.ExecuteNonQueryAsync();
        Console.WriteLine($"✓ Database '{DatabaseName}' created successfully.\n");
    }
    else
    {
        Console.WriteLine($"✓ Database '{DatabaseName}' already exists.\n");
    }

    conn.Close();

    // Connect to the specific database
    string fooddbConnectionString = $"Host={host};Port={port};Username={username};Password={password};Database={DatabaseName};";
    using var dbConn = new NpgsqlConnection(fooddbConnectionString);
    await dbConn.OpenAsync();
    Console.WriteLine($"✓ Connected to '{DatabaseName}' database.");

    // Create schema if not exists
    using var schemaCmd = dbConn.CreateCommand();
    schemaCmd.CommandText = "CREATE SCHEMA IF NOT EXISTS public;";
    await schemaCmd.ExecuteNonQueryAsync();

    // Create category table if not exists
    using var categoryTableCmd = dbConn.CreateCommand();
    categoryTableCmd.CommandText = @"
        CREATE TABLE IF NOT EXISTS public.category (
            id SERIAL PRIMARY KEY,
            name VARCHAR(255) NOT NULL,
            created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP
        );
    ";
    await categoryTableCmd.ExecuteNonQueryAsync();
    Console.WriteLine("✓ Table 'category' created/verified.");

    // Create product table if not exists
    using var tableCmd = dbConn.CreateCommand();
    tableCmd.CommandText = @"
        CREATE TABLE IF NOT EXISTS public.product (
            id SERIAL PRIMARY KEY,
            name VARCHAR(255),
            description TEXT,
            price DOUBLE PRECISION,
            original_price DOUBLE PRECISION,
            image VARCHAR(255),
            category_id INTEGER REFERENCES public.category(id),
            brand VARCHAR(255),
            rating DOUBLE PRECISION,
            stock INTEGER,
            created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP
        );
    ";
    await tableCmd.ExecuteNonQueryAsync();
    Console.WriteLine("✓ Table 'product' created/verified.\n");

    // Seed categories if empty
    using var catCountCmd = dbConn.CreateCommand();
    catCountCmd.CommandText = "SELECT COUNT(*) FROM public.category;";
    var categoryCount = (long?)await catCountCmd.ExecuteScalarAsync() ?? 0;

    if (categoryCount == 0)
    {
        Console.WriteLine("Seeding categories...");
        using var catSeedCmd = dbConn.CreateCommand();
        catSeedCmd.CommandText = @"
            INSERT INTO public.category (name)
            VALUES
            ('Fruits'),
            ('Meat & Poultry'),
            ('Bakery'),
            ('Seafood'),
            ('Vegetables'),
            ('Dairy'),
            ('Pantry');
        ";
        await catSeedCmd.ExecuteNonQueryAsync();
        Console.WriteLine("✓ 7 categories inserted successfully.");
    }

    // Seed sample data if table is empty
    using var countCmd = dbConn.CreateCommand();
    countCmd.CommandText = "SELECT COUNT(*) FROM public.product;";
    var rowCount = (long?)await countCmd.ExecuteScalarAsync() ?? 0;

    if (rowCount == 0)
    {
        Console.WriteLine("Seeding sample products...");
        using var seedCmd = dbConn.CreateCommand();
        seedCmd.CommandText = @"
            INSERT INTO public.product (name, description, price, original_price, image, category_id, brand, rating, stock, created_at)
            VALUES
            ('Fresh Organic Bananas', 'Sweet and nutritious organic bananas, perfect for snacking or smoothies', 3.99, 4.99, 'https://images.unsplash.com/photo-1571771894821-ce9b6c11b08e?w=400', 1, 'Fresh Farm', 4.5, 50, CURRENT_TIMESTAMP),
            ('Premium Ground Beef', 'Fresh, lean ground beef perfect for burgers, meatballs, and pasta dishes', 12.99, 15.99, 'https://images.unsplash.com/photo-1529692236671-f1f6cf9683ba?w=400', 2, 'Farm Fresh', 4.7, 25, CURRENT_TIMESTAMP),
            ('Artisan Sourdough Bread', 'Handcrafted sourdough bread with a crispy crust and soft, tangy interior', 6.99, 8.99, 'https://images.unsplash.com/photo-1509440159596-0249088772ff?w=400', 3, 'Bread & Butter', 4.8, 15, CURRENT_TIMESTAMP),
            ('Fresh Salmon Fillet', 'Atlantic salmon fillet, rich in omega-3 fatty acids and perfect for grilling', 18.99, 22.99, 'https://images.unsplash.com/photo-1519708227418-c8fd9a32b7a2?w=400', 4, 'Ocean Fresh', 4.6, 12, CURRENT_TIMESTAMP),
            ('Organic Spinach', 'Fresh, crisp organic spinach leaves, great for salads and cooking', 4.49, 5.49, 'https://images.unsplash.com/photo-1576045057995-568f588f82fb?w=400', 5, 'Green Valley', 4.4, 30, CURRENT_TIMESTAMP),
            ('Greek Yogurt', 'Creamy, protein-rich Greek yogurt perfect for breakfast or snacks', 5.99, 7.99, 'https://images.unsplash.com/photo-1571212058562-4b5f4b4b8b8b?w=400', 6, 'Creamy Delights', 4.3, 20, CURRENT_TIMESTAMP),
            ('Fresh Strawberries', 'Sweet, juicy strawberries perfect for desserts, smoothies, or snacking', 7.99, 9.99, 'https://images.unsplash.com/photo-1464965911861-746a04b4bca6?w=400', 1, 'Berry Farm', 4.6, 35, CURRENT_TIMESTAMP),
            ('Free-Range Eggs', 'Farm-fresh free-range eggs from happy, healthy chickens', 4.99, 6.99, 'https://images.unsplash.com/photo-1518569656558-1f25e69d93d5?w=400', 6, 'Happy Hens', 4.7, 40, CURRENT_TIMESTAMP),
            ('Extra Virgin Olive Oil', 'Premium cold-pressed extra virgin olive oil from Mediterranean olives', 15.99, 19.99, 'https://images.unsplash.com/photo-1474979266404-7eaacbcd87c5?w=400', 7, 'Mediterranean Gold', 4.8, 18, CURRENT_TIMESTAMP),
            ('Fresh Mozzarella', 'Fresh, creamy mozzarella cheese perfect for caprese salad and pizza', 8.99, 11.99, 'https://images.unsplash.com/photo-1486297678162-eb2a19b0a32d?w=400', 6, 'Italian Delights', 4.5, 22, CURRENT_TIMESTAMP),
            ('Organic Quinoa', 'Nutritious organic quinoa, a complete protein perfect for healthy meals', 9.99, 12.99, 'https://images.unsplash.com/photo-1586201375761-83865001e31c?w=400', 7, 'Health Foods', 4.4, 28, CURRENT_TIMESTAMP),
            ('Fresh Avocados', 'Creamy, ripe avocados perfect for guacamole, toast, or salads', 4.99, 6.99, 'https://images.unsplash.com/photo-1523049673857-eb18f1d7b578?w=400', 1, 'Tropical Fresh', 4.6, 25, CURRENT_TIMESTAMP);
        ";
        await seedCmd.ExecuteNonQueryAsync();
        Console.WriteLine("✓ sample products inserted successfully.");
    }
    else
    {
        Console.WriteLine($"✓ Database already contains {rowCount} product(s). Skipping seed.");
    }

    dbConn.Close();
    
    Console.WriteLine("\n✅ Database initialization completed successfully!");
    Console.WriteLine($"\n📝 Update your appsettings.json with:");
    Console.WriteLine($"Host={host};Port={port};Database={DatabaseName};Username={username};Password={password}");
}
catch (Exception ex)
{
    Console.WriteLine($"\n❌ Error: {ex.Message}");
    Console.WriteLine($"\nFailed to connect with:");
    Console.WriteLine($"  Host: {host}");
    Console.WriteLine($"  Port: {port}");
    Console.WriteLine($"  Username: {username}");
    Console.WriteLine($"\nTroubleshooting:");
    Console.WriteLine($"1. Make sure PostgreSQL is running");
    Console.WriteLine($"2. Verify credentials are correct");
    Console.WriteLine($"3. Set environment variables to override defaults:");
    Console.WriteLine($"   $env:PG_HOST='localhost'");
    Console.WriteLine($"   $env:PG_PORT='5432'");
    Console.WriteLine($"   $env:PG_USERNAME='postgres'");
    Console.WriteLine($"   $env:PG_PASSWORD='your_actual_password'");
    Console.WriteLine($"   dotnet run");
    Environment.Exit(1);
}
