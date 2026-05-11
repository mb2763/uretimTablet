
using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using My.Core; 
using System.Data;

namespace My.DataAccess.Data;

public class MyDbContext : DbContext {

    public string ProConnectionString;
    private readonly IConfiguration configuration;

    public MyDbContext(DbContextOptions<MyDbContext> context, IConfiguration configuration) : base(context) {
        this.configuration = configuration;
        ProConnectionString = configuration.GetConnectionString("programconnection");

    }


    public IDataResult<List<T>> QueryAll<T>(string sql, object? ent = null) // where T : new()
        {
        try {
            var data = new List<T>();
            using (var connection = new SqlConnection(ProConnectionString)) {
                connection.Open();
                data = connection.Query<T>(sql, ent).ToList();
                connection.Close();
            }
            return new SuccessDataResult<List<T>>(data);
        }
        catch (Exception e)
        {
            MyLogger.Error("Context", e.Message);
            return e.ErrorResultByException<List<T>>();
        }
    }

    public IDataResult<T> QueryFirst<T>(string sql, object? ent = null) {
        try {
            var data = default(T);
            using (var connection = new SqlConnection(ProConnectionString)) {
                connection.Open();
                data = connection.QueryFirstOrDefault<T>(sql, ent);
                connection.Close();
            }
            return new SuccessDataResult<T>(data);
        }
        catch (Exception e)
        {
            MyLogger.Error("Context", e.Message);
            return e.ErrorResultByException<T>();
        }

    }

    public async Task<IDataResult<List<T>>> QueryAllAsync<T>(string sql, object? ent = null) {
        try {
            var data = new List<T>();
            using (var con = new SqlConnection(ProConnectionString)) {
                con.Open();
                var dt = await con.QueryAsync<T>(sql, ent);
                data = dt.ToList();
                con.Close();
            }
            return new SuccessDataResult<List<T>>(data);
        }
        catch (Exception e)
        {
            MyLogger.Error("Context", e.Message);
            return e.ErrorResultByException<List<T>>();
        }
    }

    public async Task<IDataResult<T>> QueryFirstAsync<T>(string sql, object? ent = null) {
        try {
            var data = default(T);
            using (var con = new SqlConnection(ProConnectionString)) {
                con.Open();
                var dt = await con.QueryFirstOrDefaultAsync<T>(sql, ent);
                data = dt;
                con.Close();
            }
            return new SuccessDataResult<T>(data);
        }
        catch (Exception e)
        {
            MyLogger.Error("Context", e.Message);
            return e.ErrorResultByException<T>();
        }
    }
    public async Task<IDataResult<int>> ExecuteAync(string sql, object? ent = null) {
        try {
            int data = 0;
            using (var con = new SqlConnection(ProConnectionString)) {
                con.Open();
                var dt = await con.ExecuteAsync(sql, ent);
                data = dt;
                con.Close();
            }
            return new SuccessDataResult<int>(data);
        }
        catch (Exception e)
        {
            MyLogger.Error("Context", e.Message);
            return e.ErrorResultByException<int>();
        }
    }
    public IDataResult<int> Execute(string sql, object? ent = null) {
        try {
            int data = 0;
            using (var con = new SqlConnection(ProConnectionString)) {
                con.Open();
                var dt = con.Execute(sql, ent);
                data = dt;
                con.Close();
            }
            return new SuccessDataResult<int>(data);
        }
        catch (Exception e)
        {
            MyLogger.Error("Context", e.Message);
            return e.ErrorResultByException<int>();
        }
    }
    public async Task<IDataResult<bool>> ExecuteTransactionAync(List<ExecuteTransactionModel> mdlList) {
        try {
            int data = 0;
            using (var con = new SqlConnection(ProConnectionString)) {

                con.Open();
                IDbTransaction trs = con.BeginTransaction();
                try {
                    foreach (var itm in mdlList) {
                        await con.ExecuteAsync(itm.Sql, itm.Ent, trs);
                    }
                    trs.Commit();
                    con.Close();
                }
                catch (Exception ex) {
                    trs.Dispose();
                    return new ErrorDataResult<bool>(ex.Message);

                }
                finally {
                    trs.Dispose();
                }
            }
            return new SuccessDataResult<bool>();
        }
        catch (Exception e)
        {
            MyLogger.Error("Context", e.Message);
            return e.ErrorResultByException<bool>();
        }
    }
    public IDataResult<bool> ExecuteTransaction(List<ExecuteTransactionModel> mdlList) {
        try {
            int data = 0;
            using (var con = new SqlConnection(ProConnectionString)) {

                con.Open();
                IDbTransaction trs = con.BeginTransaction();
                try {
                    foreach (var itm in mdlList) {
                        con.Execute(itm.Sql, itm.Ent, trs);
                    }
                    trs.Commit();
                    con.Close();
                }
                catch (Exception ex) {
                    trs.Dispose();
                    return new ErrorDataResult<bool>(ex.Message);

                }
                finally {
                    trs.Dispose();
                }
            }
            return new SuccessDataResult<bool>();
        }
        catch (Exception e) {
            MyLogger.Error("Context", e.Message);
            return e.ErrorResultByException<bool>();
        }
    }




}
public class ExecuteTransactionModel {

    public string Sql { get; set; }
    public object? Ent { get; set; }

    public ExecuteTransactionModel(string sql, object? ent = null) {
        Sql = sql;
        Ent = ent;
    }
}