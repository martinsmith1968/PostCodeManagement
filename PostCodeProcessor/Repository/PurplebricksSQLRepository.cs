using System.Data;
using Dapper;
using Microsoft.Data.SqlClient;
using PostCodeProcessor.Extensions;
using PostCodeProcessor.Models;
using Serilog.Core;

namespace PostCodeProcessor.Repository;

public class PurplebricksSQLRepository : IPurplebricksSQLRepository
{
    private readonly Logger _logger;
    private readonly string _connectionString;

    public bool PreviewMode { get; set; } = false;

    public PurplebricksSQLRepository(Logger logger, string connectionString)
    {
        _logger = logger;
        _connectionString = connectionString;
    }

    private IDbConnection GetConnection()
    {
        var connection = new SqlConnection(_connectionString);
        connection.Open();

        return connection;
    }

    public void Validate()
    {
        using var connection = GetConnection();
    }

    public PostCodeEntity GetPostCode(string postCode)
    {
        using var connection = GetConnection();

        const string sql = "SELECT * FROM dbo.PostCode WHERE PostCode = @PostCode";
        var parameters = new { PostCode = postCode };
        _logger.Debug("SQL: {sql} [{Params}]", sql, parameters.ToDefinition());

        var record = connection.QuerySingleOrDefault<PostCodeEntity>(sql, parameters);

        return record;
    }

    public bool AddPostCode(PostCodeEntity entity)
    {
        using var connection = GetConnection();

        const string sql = "INSERT dbo.PostCode (Postcode, Latitude, Longitude, PostTown, DependentLocality, Created)"
                           + " VALUES (@Postcode, @Latitude, @Longitude, @PostTown, @DependentLocality, GETUTCDATE())";

        _logger.Debug("SQL: {sql} [{Params}]", sql, entity.ToDefinition());

        if (PreviewMode) return true;
        var rowsAffected = connection.Execute(sql, entity);

        return rowsAffected == 1;
    }

    public bool UpdatePostCode(PostCodeEntity entity)
    {
        using var connection = GetConnection();

        var sql = @"UPDATE dbo.PostCode SET"
            + " Latitude = @Latitude"
            + ", Longitude = @Longitude"
            + ", PostTown = @PostTown"
            + ", DependentLocality = @DependentLocality"
            + ", LastUpdated = GETUTCDATE()"
            + " WHERE Postcode = @PostCode";

        _logger.Debug("SQL: {sql} [{Params}]", sql, entity.ToDefinition());

        if (PreviewMode) return true;
        var rowsAffected = connection.Execute(sql, entity);

        return rowsAffected == 1;
    }
}
