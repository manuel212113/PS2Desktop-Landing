using System.Security.Cryptography;
using Npgsql;
using PS2Desktop.API.Data;
using PS2Desktop.API.Models;

namespace PS2Desktop.API.Services;

public class UserService
{
    private readonly string _connectionString;
    private static readonly HashSet<string> _adminEmails = new(StringComparer.OrdinalIgnoreCase)
    {
        "manuelintoroxd55@gmail.com",
        "manueltoro212113@gmail.com"
    };

    public UserService(DatabaseInitializer dbInit)
    {
        _connectionString = dbInit.ConnectionString;
    }

    public async Task<User?> CreateUserAsync(string email, string password)
    {
        var hashed = HashPassword(password);
        var id = Guid.NewGuid();
        var role = _adminEmails.Contains(email) ? "admin" : "user";
        await using var conn = new NpgsqlConnection(_connectionString);
        await conn.OpenAsync();
        var sql = "INSERT INTO public.users (id, email, password_hash, role) VALUES (@id, @email, @hash, @role) RETURNING id, email, role, created_at";
        await using var cmd = new NpgsqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@id", id);
        cmd.Parameters.AddWithValue("@email", email);
        cmd.Parameters.AddWithValue("@hash", hashed);
        cmd.Parameters.AddWithValue("@role", role);
        await using var reader = await cmd.ExecuteReaderAsync();
        if (await reader.ReadAsync())
        {
            return new User
            {
                id = reader.GetGuid(0),
                email = reader.GetString(1),
                role = reader.IsDBNull(2) ? "user" : reader.GetString(2),
                created_at = reader.GetDateTime(3)
            };
        }
        return null;
    }

    public async Task<User?> AuthenticateUserAsync(string email, string password)
    {
        await using var conn = new NpgsqlConnection(_connectionString);
        await conn.OpenAsync();
        var sql = "SELECT id, email, password_hash, avatar_url, display_name, role, created_at FROM public.users WHERE email = @email LIMIT 1";
        await using var cmd = new NpgsqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@email", email);
        await using var reader = await cmd.ExecuteReaderAsync();
        if (await reader.ReadAsync())
        {
            var hash = reader.GetString(2);
            if (VerifyPassword(password, hash))
            {
                var role = reader.IsDBNull(5) ? "user" : reader.GetString(5);

                if (_adminEmails.Contains(email) && role != "admin")
                {
                    var userId = reader.GetGuid(0);
                    await reader.CloseAsync();
                    await UpdateUserRoleAsync(userId, "admin");
                    return await AuthenticateUserAsync(email, password);
                }

                return new User
                {
                    id = reader.GetGuid(0),
                    email = reader.GetString(1),
                    password_hash = hash,
                    avatar_url = reader.IsDBNull(3) ? null : reader.GetString(3),
                    display_name = reader.IsDBNull(4) ? null : reader.GetString(4),
                    role = role,
                    created_at = reader.GetDateTime(6)
                };
            }
        }
        return null;
    }

    public async Task<List<User>> GetAllUsersAsync()
    {
        var users = new List<User>();
        await using var conn = new NpgsqlConnection(_connectionString);
        await conn.OpenAsync();
        var sql = "SELECT id, email, avatar_url, display_name, role, created_at FROM public.users ORDER BY created_at DESC";
        await using var cmd = new NpgsqlCommand(sql, conn);
        await using var reader = await cmd.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            users.Add(new User
            {
                id = reader.GetGuid(0),
                email = reader.GetString(1),
                avatar_url = reader.IsDBNull(2) ? null : reader.GetString(2),
                display_name = reader.IsDBNull(3) ? null : reader.GetString(3),
                role = reader.IsDBNull(4) ? "user" : reader.GetString(4),
                created_at = reader.GetDateTime(5)
            });
        }
        return users;
    }

    public async Task<User?> GetUserByEmailAsync(string email)
    {
        await using var conn = new NpgsqlConnection(_connectionString);
        await conn.OpenAsync();
        var sql = "SELECT id, email, avatar_url, display_name, role, created_at FROM public.users WHERE email = @email LIMIT 1";
        await using var cmd = new NpgsqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@email", email);
        await using var reader = await cmd.ExecuteReaderAsync();
        if (await reader.ReadAsync())
        {
            return new User
            {
                id = reader.GetGuid(0),
                email = reader.GetString(1),
                avatar_url = reader.IsDBNull(2) ? null : reader.GetString(2),
                display_name = reader.IsDBNull(3) ? null : reader.GetString(3),
                role = reader.IsDBNull(4) ? "user" : reader.GetString(4),
                created_at = reader.GetDateTime(5)
            };
        }
        return null;
    }

    public async Task<User?> GetUserByIdAsync(Guid id)
    {
        await using var conn = new NpgsqlConnection(_connectionString);
        await conn.OpenAsync();
        var sql = "SELECT id, email, avatar_url, display_name, role, created_at FROM public.users WHERE id = @id LIMIT 1";
        await using var cmd = new NpgsqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@id", id);
        await using var reader = await cmd.ExecuteReaderAsync();
        if (await reader.ReadAsync())
        {
            return new User
            {
                id = reader.GetGuid(0),
                email = reader.GetString(1),
                avatar_url = reader.IsDBNull(2) ? null : reader.GetString(2),
                display_name = reader.IsDBNull(3) ? null : reader.GetString(3),
                role = reader.IsDBNull(4) ? "user" : reader.GetString(4),
                created_at = reader.GetDateTime(5)
            };
        }
        return null;
    }

    public async Task<User?> UpdateUserAsync(Guid userId, string? displayName, string? avatarUrl)
    {
        await using var conn = new NpgsqlConnection(_connectionString);
        await conn.OpenAsync();

        if (displayName != null)
        {
            var sql = @"UPDATE public.users SET display_name = @name WHERE id = @id
                        RETURNING id, email, avatar_url, display_name, role, created_at";
            await using var cmd = new NpgsqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@id", userId);
            cmd.Parameters.AddWithValue("@name", displayName);
            await using var reader = await cmd.ExecuteReaderAsync();
            if (await reader.ReadAsync())
                return MapUser(reader);
        }

        if (avatarUrl != null)
        {
            var sql = "UPDATE public.users SET avatar_url = @url WHERE id = @id";
            await using var cmd = new NpgsqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@id", userId);
            cmd.Parameters.AddWithValue("@url", avatarUrl);
            await cmd.ExecuteNonQueryAsync();
        }

        return await GetUserByIdAsync(userId);
    }

    public async Task UpdateUserRoleAsync(Guid userId, string role)
    {
        await using var conn = new NpgsqlConnection(_connectionString);
        await conn.OpenAsync();
        var sql = "UPDATE public.users SET role = @role WHERE id = @id";
        await using var cmd = new NpgsqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@id", userId);
        cmd.Parameters.AddWithValue("@role", role);
        await cmd.ExecuteNonQueryAsync();
    }

    public async Task<User?> FindOrCreateUserWithGoogleAsync(string googleId, string email, string name, string? avatarUrl)
    {
        await using var conn = new NpgsqlConnection(_connectionString);
        await conn.OpenAsync();

        var findSql = "SELECT id, email, avatar_url, google_id, display_name, role, created_at FROM public.users WHERE google_id = @googleId OR email = @email LIMIT 1";
        await using var find = new NpgsqlCommand(findSql, conn);
        find.Parameters.AddWithValue("@googleId", googleId);
        find.Parameters.AddWithValue("@email", email);
        await using var reader = await find.ExecuteReaderAsync();

        if (await reader.ReadAsync())
        {
            var existing = new User
            {
                id = reader.GetGuid(0),
                email = reader.GetString(1),
                avatar_url = reader.IsDBNull(2) ? null : reader.GetString(2),
                google_id = reader.IsDBNull(3) ? null : reader.GetString(3),
                display_name = reader.IsDBNull(4) ? null : reader.GetString(4),
                role = reader.IsDBNull(5) ? "user" : reader.GetString(5),
                created_at = reader.GetDateTime(6)
            };

            if (existing.google_id == null)
            {
                await reader.CloseAsync();
                var updateCmd = new NpgsqlCommand("UPDATE public.users SET google_id = @googleId, display_name = @name WHERE id = @id", conn);
                updateCmd.Parameters.AddWithValue("@googleId", googleId);
                updateCmd.Parameters.AddWithValue("@name", name);
                updateCmd.Parameters.AddWithValue("@id", existing.id);
                await updateCmd.ExecuteNonQueryAsync();
                existing.google_id = googleId;
                existing.display_name = name;
            }

            if (_adminEmails.Contains(email) && existing.role != "admin")
            {
                await reader.CloseAsync();
                await UpdateUserRoleAsync(existing.id, "admin");
                existing.role = "admin";
            }

            return existing;
        }

        await reader.CloseAsync();

        var role = _adminEmails.Contains(email) ? "admin" : "user";
        var insertSql = "INSERT INTO public.users (id, email, avatar_url, google_id, display_name, role) VALUES (@id, @email, @avatarUrl, @googleId, @name, @role) RETURNING id, email, avatar_url, google_id, display_name, role, created_at";
        await using var insert = new NpgsqlCommand(insertSql, conn);
        insert.Parameters.AddWithValue("@id", Guid.NewGuid());
        insert.Parameters.AddWithValue("@email", email);
        insert.Parameters.AddWithValue("@avatarUrl", (object?)avatarUrl ?? DBNull.Value);
        insert.Parameters.AddWithValue("@googleId", googleId);
        insert.Parameters.AddWithValue("@name", name);
        insert.Parameters.AddWithValue("@role", role);
        await using var r2 = await insert.ExecuteReaderAsync();
        if (await r2.ReadAsync())
        {
            return new User
            {
                id = r2.GetGuid(0),
                email = r2.GetString(1),
                avatar_url = r2.IsDBNull(2) ? null : r2.GetString(2),
                google_id = r2.IsDBNull(3) ? null : r2.GetString(3),
                display_name = r2.IsDBNull(4) ? null : r2.GetString(4),
                role = r2.IsDBNull(5) ? "user" : r2.GetString(5),
                created_at = r2.GetDateTime(6)
            };
        }
        return null;
    }

    public async Task<int> GetUserCountAsync()
    {
        await using var conn = new NpgsqlConnection(_connectionString);
        await conn.OpenAsync();
        var sql = "SELECT COUNT(*) FROM public.users";
        await using var cmd = new NpgsqlCommand(sql, conn);
        var result = await cmd.ExecuteScalarAsync();
        return result is long l ? (int)l : 0;
    }

    private static User MapUser(NpgsqlDataReader reader)
    {
        return new User
        {
            id = reader.GetGuid(0),
            email = reader.GetString(1),
            avatar_url = reader.IsDBNull(2) ? null : reader.GetString(2),
            display_name = reader.IsDBNull(3) ? null : reader.GetString(3),
            role = reader.IsDBNull(4) ? "user" : reader.GetString(4),
            created_at = reader.GetDateTime(5)
        };
    }

    private static string HashPassword(string password)
    {
        using var rng = RandomNumberGenerator.Create();
        byte[] salt = new byte[16];
        rng.GetBytes(salt);
        using var derive = new Rfc2898DeriveBytes(password, salt, 100_000, HashAlgorithmName.SHA256);
        var key = derive.GetBytes(32);
        var result = new byte[1 + salt.Length + key.Length];
        result[0] = 0;
        Buffer.BlockCopy(salt, 0, result, 1, salt.Length);
        Buffer.BlockCopy(key, 0, result, 1 + salt.Length, key.Length);
        return Convert.ToBase64String(result);
    }

    private static bool VerifyPassword(string password, string stored)
    {
        try
        {
            var data = Convert.FromBase64String(stored);
            if (data.Length < 1 + 16 + 32) return false;
            var salt = new byte[16];
            Buffer.BlockCopy(data, 1, salt, 0, salt.Length);
            var key = new byte[32];
            Buffer.BlockCopy(data, 1 + salt.Length, key, 0, key.Length);
            using var derive = new Rfc2898DeriveBytes(password, salt, 100_000, HashAlgorithmName.SHA256);
            var key2 = derive.GetBytes(32);
            return CryptographicEqual(key, key2);
        }
        catch { return false; }
    }

    private static bool CryptographicEqual(byte[] a, byte[] b)
    {
        if (a.Length != b.Length) return false;
        int diff = 0;
        for (int i = 0; i < a.Length; i++) diff |= a[i] ^ b[i];
        return diff == 0;
    }
}
