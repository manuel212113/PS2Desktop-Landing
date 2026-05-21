using System.Text.Json;
using Npgsql;
using PS2Desktop.API.Data;
using PS2Desktop.API.Models;

namespace PS2Desktop.API.Services;

public class GameService
{
    private readonly string _connectionString;
    private static readonly Dictionary<string, string> SortClauses = new()
    {
        ["date_asc"] = "created_at ASC",
        ["name_asc"] = "nombre ASC",
        ["name_desc"] = "nombre DESC",
    };

    public GameService(DatabaseInitializer dbInit)
    {
        _connectionString = dbInit.ConnectionString;
    }

    public async Task<List<Game>> GetGamesAsync(int limit = 50, int offset = 0, string? search = null, string? sortBy = null, string? genre = null)
    {
        var list = new List<Game>();
        await using var conn = new NpgsqlConnection(_connectionString);
        await conn.OpenAsync();
        var conditions = new List<string>();
        if (!string.IsNullOrWhiteSpace(search))
            conditions.Add("(g.nombre ILIKE @search OR g.autor ILIKE @search OR g.genero ILIKE @search)");
        if (!string.IsNullOrWhiteSpace(genre))
            conditions.Add("g.genero ILIKE @genre");
        var where = conditions.Count > 0 ? "WHERE " + string.Join(" AND ", conditions) : "";
        if (!SortClauses.TryGetValue(sortBy ?? "", out var order))
            order = "g.created_at DESC";
        var sql = $@"SELECT g.id, g.nombre, g.autor, g.descripcion, g.caracteristicas, g.video_demo, g.link_descarga,
            g.image_url, g.game_id, g.publisher, g.genero, g.fecha_lanzamiento, g.region, g.media_type,
            g.jugadores, g.resolucion, g.widescreen, g.created_at,
            AVG(v.value)::float AS avg_rating, COUNT(v.id) AS votes
            FROM public.games g
            LEFT JOIN public.votes v ON v.item_id = g.id AND v.item_type = 'game'
            {where}
            GROUP BY g.id
            ORDER BY {order}
            LIMIT @limit OFFSET @offset";
        await using var cmd = new NpgsqlCommand(sql, conn);
        if (!string.IsNullOrWhiteSpace(search))
            cmd.Parameters.AddWithValue("@search", $"%{search}%");
        if (!string.IsNullOrWhiteSpace(genre))
            cmd.Parameters.AddWithValue("@genre", $"%{genre}%");
        cmd.Parameters.AddWithValue("@limit", limit);
        cmd.Parameters.AddWithValue("@offset", offset);
        await using var reader = await cmd.ExecuteReaderAsync();
        while (await reader.ReadAsync())
            list.Add(MapGame(reader));
        return list;
    }

    public async Task<Game?> GetGameByIdAsync(Guid id)
    {
        await using var conn = new NpgsqlConnection(_connectionString);
        await conn.OpenAsync();
        var sql = $@"SELECT g.id, g.nombre, g.autor, g.descripcion, g.caracteristicas, g.video_demo, g.link_descarga,
            g.image_url, g.game_id, g.publisher, g.genero, g.fecha_lanzamiento, g.region, g.media_type,
            g.jugadores, g.resolucion, g.widescreen, g.created_at,
            AVG(v.value)::float AS avg_rating, COUNT(v.id) AS votes
            FROM public.games g
            LEFT JOIN public.votes v ON v.item_id = g.id AND v.item_type = 'game'
            WHERE g.id = @id
            GROUP BY g.id
            LIMIT 1";
        await using var cmd = new NpgsqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@id", id);
        await using var reader = await cmd.ExecuteReaderAsync();
        if (await reader.ReadAsync())
            return MapGame(reader);
        return null;
    }

    public async Task CreateGameAsync(Game game)
    {
        var id = game.id == Guid.Empty ? Guid.NewGuid() : game.id;
        await using var conn = new NpgsqlConnection(_connectionString);
        await conn.OpenAsync();
        var sql = @"INSERT INTO public.games
            (id, nombre, autor, publisher, descripcion, genero, fecha_lanzamiento, region, media_type,
             caracteristicas, video_demo, link_descarga, image_url, game_id, jugadores, resolucion, widescreen)
            VALUES (@id,@nombre,@autor,@publisher,@descripcion,@genero,@fecha,@region,@media,
                    @caracteristicas::jsonb,@video,@link,@img,@game_id,@jugadores,@resolucion,@widescreen)";
        await using var cmd = new NpgsqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@id", id);
        cmd.Parameters.AddWithValue("@nombre", (object?)game.nombre ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@autor", (object?)game.autor ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@publisher", (object?)game.publisher ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@descripcion", (object?)game.descripcion ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@genero", (object?)game.genero ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@fecha", (object?)game.fecha_lanzamiento ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@region", (object?)game.region ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@media", (object?)game.media_type ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@caracteristicas", JsonSerializer.Serialize(game.caracteristicas ?? new List<string>()));
        cmd.Parameters.AddWithValue("@video", (object?)game.video_demo ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@link", (object?)game.link_descarga ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@img", (object?)game.image_url ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@game_id", (object?)game.game_id ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@jugadores", (object?)game.jugadores ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@resolucion", (object?)game.resolucion ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@widescreen", game.widescreen);
        await cmd.ExecuteNonQueryAsync();
    }

    public async Task UpdateGameAsync(Guid id, Game game)
    {
        await using var conn = new NpgsqlConnection(_connectionString);
        await conn.OpenAsync();
        var sql = @"UPDATE public.games SET
            nombre = @nombre, autor = @autor, publisher = @publisher, descripcion = @descripcion,
            genero = @genero, fecha_lanzamiento = @fecha, region = @region, media_type = @media,
            caracteristicas = @caracteristicas::jsonb, video_demo = @video, link_descarga = @link,
            image_url = @img, game_id = @game_id, jugadores = @jugadores, resolucion = @resolucion,
            widescreen = @widescreen
            WHERE id = @id";
        await using var cmd = new NpgsqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@id", id);
        cmd.Parameters.AddWithValue("@nombre", (object?)game.nombre ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@autor", (object?)game.autor ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@publisher", (object?)game.publisher ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@descripcion", (object?)game.descripcion ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@genero", (object?)game.genero ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@fecha", (object?)game.fecha_lanzamiento ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@region", (object?)game.region ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@media", (object?)game.media_type ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@caracteristicas", JsonSerializer.Serialize(game.caracteristicas ?? new List<string>()));
        cmd.Parameters.AddWithValue("@video", (object?)game.video_demo ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@link", (object?)game.link_descarga ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@img", (object?)game.image_url ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@game_id", (object?)game.game_id ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@jugadores", (object?)game.jugadores ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@resolucion", (object?)game.resolucion ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@widescreen", game.widescreen);
        await cmd.ExecuteNonQueryAsync();
    }

    public async Task DeleteGameAsync(Guid id)
    {
        await using var conn = new NpgsqlConnection(_connectionString);
        await conn.OpenAsync();
        var sql = "DELETE FROM public.games WHERE id = @id";
        await using var cmd = new NpgsqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@id", id);
        await cmd.ExecuteNonQueryAsync();
    }

    public async Task<int> GetGameCountAsync(string? search = null, string? genre = null)
    {
        await using var conn = new NpgsqlConnection(_connectionString);
        await conn.OpenAsync();
        var conditions = new List<string>();
        if (!string.IsNullOrWhiteSpace(search))
            conditions.Add("(nombre ILIKE @search OR autor ILIKE @search OR genero ILIKE @search)");
        if (!string.IsNullOrWhiteSpace(genre))
            conditions.Add("genero ILIKE @genre");
        var where = conditions.Count > 0 ? "WHERE " + string.Join(" AND ", conditions) : "";
        var sql = $"SELECT COUNT(*) FROM public.games {where}";
        await using var cmd = new NpgsqlCommand(sql, conn);
        if (!string.IsNullOrWhiteSpace(search))
            cmd.Parameters.AddWithValue("@search", $"%{search}%");
        if (!string.IsNullOrWhiteSpace(genre))
            cmd.Parameters.AddWithValue("@genre", $"%{genre}%");
        var result = await cmd.ExecuteScalarAsync();
        return result is long l ? (int)l : 0;
    }

    private static Game MapGame(NpgsqlDataReader reader)
    {
        return new Game
        {
            id = reader.GetGuid(0),
            nombre = reader.IsDBNull(1) ? null : reader.GetString(1),
            autor = reader.IsDBNull(2) ? null : reader.GetString(2),
            descripcion = reader.IsDBNull(3) ? null : reader.GetString(3),
            caracteristicas = reader.IsDBNull(4) ? new List<string>() : JsonSerializer.Deserialize<List<string>>(reader.GetString(4)),
            video_demo = reader.IsDBNull(5) ? null : reader.GetString(5),
            link_descarga = reader.IsDBNull(6) ? null : reader.GetString(6),
            image_url = reader.IsDBNull(7) ? null : reader.GetString(7),
            game_id = reader.IsDBNull(8) ? null : reader.GetString(8),
            publisher = reader.IsDBNull(9) ? null : reader.GetString(9),
            genero = reader.IsDBNull(10) ? null : reader.GetString(10),
            fecha_lanzamiento = reader.IsDBNull(11) ? null : reader.GetString(11),
            region = reader.IsDBNull(12) ? null : reader.GetString(12),
            media_type = reader.IsDBNull(13) ? null : reader.GetString(13),
            jugadores = reader.IsDBNull(14) ? null : reader.GetString(14),
            resolucion = reader.IsDBNull(15) ? null : reader.GetString(15),
            widescreen = reader.GetBoolean(16),
            created_at = reader.GetDateTime(17),
            average_rating = reader.IsDBNull(18) ? null : reader.GetDouble(18),
            votes_count = reader.IsDBNull(19) ? null : (int)reader.GetInt64(19)
        };
    }
}
