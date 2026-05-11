using Dapper;
using Microsoft.Data.SqlClient;
using My.Core;
using My.DataAccess.Data;
using My.Entities.UretimKontroller; 
using System.Data; 

namespace My.Business.UretimKontroller;
public class UretimKontrolService : IUretimKontrolService {
    private readonly MyDbContext _db;
    public UretimKontrolService(MyDbContext mycontext) {
        _db = mycontext;
    }
    public async Task<IDataResult<UretimKontrol>> GetUretimKontrol(Guid id) {
        string sql = UretimKontrol.GetSelectSqlCodeById(id);
        var rs = await _db.QueryFirstAsync<UretimKontrol>(sql);
        return rs;
    }

    public async Task<IDataResult<List<UretimKontrol>>> GetUretimKontrolList(string sor = "") {
        string sql = UretimKontrol.GetSelectSqlCode(sor);
        var rs = await _db.QueryAllAsync<UretimKontrol>(sql);
        return rs;
    }
  
    public IMyResult SaveUretimKontrol(UretimKontrol mdl ) {
       

        using (var con = new SqlConnection(_db.ProConnectionString)) {
            if (con.State != ConnectionState.Open) {
                con.Open();
            }
            using (var transaction = con.BeginTransaction()) {


                var sipSql = UretimKontrol.GetInsertSqlCode();
                con.Execute(sipSql, mdl, transaction);
                 
                try {
                    transaction.Commit();
                    return new SuccessResult();
                }
                catch (Exception ex) {
                    transaction.Rollback();
                    return new ErrorResult(ex.Message);
                }

            }
        }
    }
    public string GetEvrakNo(string kodu) {
        var sql = @"           
           declare @Kodu varchar(25);  declare @Ara varchar(35);  declare @GnId uniqueidentifier;
           begin set @Ara = '" + kodu + @"';
           if exists(select Id from AyarSayac sy1 where (sy1.Kodu = @Ara)) 
           begin
               select top 1 @GnId = s1.Id ,@Kodu = coalesce(s1.BasinaEkle, '') + RIGHT(REPLICATE('0', 22) + cast(coalesce(s1.Verilecek, 1000) as varchar(22)), coalesce(s1.BasamakSayisi, 5))
           from AyarSayac s1   where (s1.Kodu = @Ara) 
           update AyarSayac set Verilecek = Verilecek + 1 where(Id = @GnId);
           select @Kodu as Kodu end
               ELSE    BEGIN select '' as Kodu; end end  ";
        var rs = _db.QueryFirst<Entities.Modeller.Genel>(sql) ;
        if (rs.Data == null) return "";
        if (rs.Data.Kodu == null) return "";
        return rs.Data.Kodu;
    }
    public async Task<IDataResult<int>> OlcumKontrolEdildimi(Guid? istHrId) {
        var sql = @" SELECT COUNT(*) AS ADET FROM  UretimKontrol WHERE HataliGiris=0 and IstHrId='"+ istHrId +"' ";
        var rs =await _db.QueryFirstAsync<int>(sql); 
        return rs ;
    }
}
