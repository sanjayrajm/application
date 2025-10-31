using System;
using System.Data;
using Microsoft.Data.Sqlite;
using System.IO;
using System.Security.Cryptography;
using System.Text;

namespace EnterprisePOS
{
    public static class Database
    {
        public static string DbFile = "enterprise_pos.db";

        public static void Init()
        {
            var needCreate = !File.Exists(DbFile);
            using var conn = new SqliteConnection($"Data Source={DbFile}");
            conn.Open();
            var cmd = conn.CreateCommand();

            cmd.CommandText = @"
            CREATE TABLE IF NOT EXISTS products (
                id INTEGER PRIMARY KEY AUTOINCREMENT,
                name TEXT NOT NULL,
                category TEXT,
                price REAL,
                stock INTEGER DEFAULT 0,
                barcode TEXT UNIQUE,
                branch_id INTEGER
            );
            CREATE TABLE IF NOT EXISTS customers (
                id INTEGER PRIMARY KEY AUTOINCREMENT,
                name TEXT,
                phone TEXT UNIQUE,
                email TEXT,
                loyalty INTEGER DEFAULT 0,
                last_visit TEXT
            );
            CREATE TABLE IF NOT EXISTS sales (
                bill_no TEXT PRIMARY KEY,
                date TEXT,
                customer_id INTEGER,
                items TEXT,
                subtotal REAL,
                gst REAL,
                total REAL,
                payment TEXT,
                branch_id INTEGER
            );
            CREATE TABLE IF NOT EXISTS users (
                username TEXT PRIMARY KEY,
                password_hash TEXT,
                role TEXT,
                branch_id INTEGER
            );
            CREATE TABLE IF NOT EXISTS audit_logs (
                datetime TEXT,
                username TEXT,
                action TEXT,
                details TEXT
            );
            CREATE TABLE IF NOT EXISTS branches (
                id INTEGER PRIMARY KEY AUTOINCREMENT,
                name TEXT,
                location TEXT
            );";
            cmd.ExecuteNonQuery();

            cmd.CommandText = "SELECT COUNT(*) FROM branches;";
            var branchesCount = Convert.ToInt32(cmd.ExecuteScalar());
            if (branchesCount == 0)
            {
                cmd.CommandText = "INSERT INTO branches (name, location) VALUES ('Main Branch','HQ');";
                cmd.ExecuteNonQuery();
            }

            cmd.CommandText = "SELECT COUNT(*) FROM users;";
            var usersCount = Convert.ToInt32(cmd.ExecuteScalar());
            if (usersCount == 0)
            {
                var hash = Sha256("admin123");
                cmd.CommandText = "INSERT INTO users (username, password_hash, role, branch_id) VALUES (@u,@p,@r,1);";
                cmd.Parameters.AddWithValue("@u", "admin");
                cmd.Parameters.AddWithValue("@p", hash);
                cmd.Parameters.AddWithValue("@r", "Admin");
                cmd.ExecuteNonQuery();
            }
        }

        public static string Sha256(string raw)
        {
            using var sha = SHA256.Create();
            var bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(raw));
            var sb = new StringBuilder();
            foreach (var b in bytes) sb.Append(b.ToString("x2"));
            return sb.ToString();
        }

        public static DataTable Query(string sql, params (string, object)[] ps)
        {
            var dt = new DataTable();
            using var conn = new SqliteConnection($"Data Source={DbFile}");
            conn.Open();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = sql;
            foreach (var p in ps) cmd.Parameters.AddWithValue(p.Item1, p.Item2 ?? DBNull.Value);
            using var reader = cmd.ExecuteReader();
            dt.Load(reader);
            return dt;
        }

        public static int Execute(string sql, params (string, object)[] ps)
        {
            using var conn = new SqliteConnection($"Data Source={DbFile}");
            conn.Open();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = sql;
            foreach (var p in ps) cmd.Parameters.AddWithValue(p.Item1, p.Item2 ?? DBNull.Value);
            return cmd.ExecuteNonQuery();
        }
    }
}