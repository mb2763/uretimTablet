using My.Core;
using My.Entities.Istasyonlar;
using My.Entities.Modeller;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace My.Business.SmsAyarlar;
public interface ISmsAyarService {
    Task<IDataResult<List<SmsAyar>>> GetSmsAyarList(string sor = "");
}
