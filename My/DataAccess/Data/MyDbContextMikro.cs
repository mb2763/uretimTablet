using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using My.Core;

namespace My.DataAccess.Data;
public class MyDbContextMikro : DbContext {
    public string MikroConnectionString;
    private readonly IConfiguration configuration;
    public MyDbContextMikro(DbContextOptions<MyDbContextMikro> context, IConfiguration configuration) : base(context) {
        this.configuration = configuration;
        MikroConnectionString = configuration.GetConnectionString("mikroconnection");

    }


    public IDataResult<List<T>> QueryAll<T>(string sql, object? ent = null) // where T : new()
        {
        try {
            var data = new List<T>();
            using (var connection = new SqlConnection(MikroConnectionString)) {
                connection.Open();
                data = connection.Query<T>(sql, ent).ToList();
                connection.Close();
            }
            return new SuccessDataResult<List<T>>(data);
        }
        catch (Exception e) {
            return e.ErrorResultByException<List<T>>();
        }
    }

    public IDataResult<T> QueryFirst<T>(string sql, object? ent = null) {
        try {
            var data = default(T);
            using (var connection = new SqlConnection(MikroConnectionString)) {
                connection.Open();
                data = connection.QueryFirstOrDefault<T>(sql, ent);
                connection.Close();
            }
            return new SuccessDataResult<T>(data);
        }
        catch (Exception e) {
            return e.ErrorResultByException<T>();
        }

    }

    public async Task<IDataResult<List<T>>> QueryAllAsync<T>(string sql, object? ent = null) {
        try {
            var data = new List<T>();
            using (var con = new SqlConnection(MikroConnectionString)) {
                con.Open();
                var dt = await con.QueryAsync<T>(sql, ent);
                data = dt.ToList();
                con.Close();
            }
            return new SuccessDataResult<List<T>>(data);
        }
        catch (Exception e) {
            return e.ErrorResultByException<List<T>>();
        }
    }

    public async Task<IDataResult<T>> QueryFirstAsync<T>(string sql, object? ent = null) {
        try {
            var data = default(T);
            using (var con = new SqlConnection(MikroConnectionString)) {
                con.Open();
                var dt = await con.QueryFirstOrDefaultAsync<T>(sql, ent);
                data = dt;
                con.Close();
            }
            return new SuccessDataResult<T>(data);
        }
        catch (Exception e) {
            return e.ErrorResultByException<T>();
        }
    }
    public async Task<IDataResult<int>> ExecuteAync(string sql, object? ent = null) {
        try {
            int data = 0;
            using (var con = new SqlConnection(MikroConnectionString)) {
                con.Open();
                var dt = await con.ExecuteAsync(sql, ent);
                data = dt;
                con.Close();
            }
            return new SuccessDataResult<int>(data);
        }
        catch (Exception e) {
            return e.ErrorResultByException<int>();
        }
    }
}
