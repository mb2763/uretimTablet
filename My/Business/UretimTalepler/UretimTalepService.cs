using Dapper;
using Microsoft.Data.SqlClient;
using My.Core;
using My.DataAccess.Data;
using My.Entities.UretimTalepler;
using System.Data;
using System.Xml.Linq;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;

namespace My.Business.UretimTalepler;
public class UretimTalepService : IUretimTalepService {
    private readonly MyDbContext _db;
    public UretimTalepService(MyDbContext mycontext) {
        _db = mycontext;
    }
    public async Task<IDataResult<UretimTalep>> GetTalep(Guid id) {
        string sql = UretimTalep.GetSelectSqlCodeById(id);
        var rs = await _db.QueryFirstAsync<UretimTalep>(sql);
        return rs;
    }

    public async Task<IDataResult<List<UretimTalep>>> GetTalepList(string sor = "") {
        string sql = UretimTalep.GetSelectSqlCode(sor);
        var rs = await _db.QueryAllAsync<UretimTalep>(sql);
        return rs;
    }
    public async Task<IDataResult<List<UretimTalepHareket>>> GetTalepHareketLByTlpId(Guid urtTlpId) {
        string sql = UretimTalepHareket.GetSelectSqlCodeByTalepId(urtTlpId);
        var rs = await _db.QueryAllAsync<UretimTalepHareket>(sql);
        return rs;
    }
    public async Task<IDataResult<List<UretimTalepHareket>>> GetTalepHareketList(string sor = "") {
        string sql = UretimTalepHareket.GetSelectSqlCode(sor);
        var rs = await _db.QueryAllAsync<UretimTalepHareket>(sql);
        return rs;
    }
    public IMyResult SaveTalep(UretimTalep mdl, List<UretimTalepHareket> mdls) {
        if (mdl.UrtTlpId == null || mdl.UrtTlpId == Guid.Empty) {
            mdl.UrtTlpId = MyGuid.NewGuid();
        }
        foreach (var itm in mdls) {
            if (itm.UrtTlpHrId == null || itm.UrtTlpHrId == Guid.Empty) {
                itm.UrtTlpHrId = MyGuid.NewGuid();
            }
            itm.UrtTlpId = mdl.UrtTlpId;
        }

        using (var con = new SqlConnection(_db.ProConnectionString)) {
            if (con.State != ConnectionState.Open) {
                con.Open();
            }
            using (var transaction = con.BeginTransaction()) {


                var sipSql = UretimTalep.GetInsertSqlCode();
                con.Execute(sipSql, mdl, transaction);

                var sipHrSql = UretimTalepHareket.GetInsertSqlCode();
                con.Execute(sipHrSql, mdls, transaction);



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
}
