using System.Data;
using Dapper;
using Microsoft.Data.SqlClient;
using My.Core;
using My.DataAccess.Data;
using My.Entities.Personeller;

namespace My.Business.Personeller;
public class PersonelService : IPersonelService
    {
    private readonly MyDbContext _mikroDb;

    public PersonelService(MyDbContext mycontext)
        {
        _mikroDb = mycontext;

        }
    public async Task<IDataResult<List<Personel>>> GetPersonelList(string where="")
        {
        string sql = Personel.GetSelectSqlCode() +where;
        //Veritabanından context aracılığıyla query fonksiyonunu çalıştır sql kodunu ve istediği parametreleri gönder
        var rs = await _mikroDb.QueryAllAsync<Personel>(sql);
        return rs;// context ten gelen result ı geri gönder
        }
    public async Task<IDataResult<List<Personel>>> GetPersonelListNotAdmin()
        {
        string sql = Personel.GetSelectSqlCodeNotAdmin();
        
        var rs = await _mikroDb.QueryAllAsync<Personel>(sql);
        return rs; 
        } 
    public async Task<IDataResult<Personel>> GetPersonel(string perKodu)
        {
        string sql = Personel.GetSelectSqlCodeByKodu(perKodu);
        var rs = await _mikroDb.QueryFirstAsync<Personel>(sql);
        return rs;
        } 
    public async Task<IMyResult> SavePassword(Personel pas)
        {

        using (var con = new SqlConnection(_mikroDb.ProConnectionString))
            {
            if (con.State != ConnectionState.Open)
                {
                con.Open();
                }
            using (var transaction = con.BeginTransaction())
                {
                var pasSql = Personel.GetPassUpdateSql();
               await con.ExecuteAsync(pasSql, pas, transaction);
                try
                    {
                   await transaction.CommitAsync();
                    return new SuccessResult();
                    }
                catch (Exception ex)
                    {

                   await transaction.RollbackAsync();
                    return new ErrorResult(ex.Message);
                    }

                }
            }

        } 
   



}
