using My.Core;
using My.DataAccess.Data;
using My.Entities.Istasyonlar;
using My.Entities.Modeller;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace My.Business.SmsAyarlar;
public class SmsAyarService: ISmsAyarService {
    private readonly MyDbContext _db;

    public SmsAyarService(MyDbContext mycontext) {
        _db = mycontext;
    }
    public async Task<IDataResult<List<SmsAyar>>> GetSmsAyarList(string sor = "") {
        string sql = SmsAyar.GetSelectSqlCode(sor);
        var rs = await _db.QueryAllAsync<SmsAyar>(sql);
        return rs;// context ten gelen result ı geri gönder
    }
}
