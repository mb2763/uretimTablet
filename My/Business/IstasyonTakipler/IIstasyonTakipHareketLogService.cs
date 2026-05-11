using My.Core;
using My.Entities.IstasyonTakipler;
using My.Entities.UretimTalepler;

namespace My.Business.IstasyonTakipler;
public interface IIstasyonTakipHareketLogService {

    Task<IDataResult<IstasyonTakipHareketLog>> GetIstasyonHareketLog(Guid id);
    Task<IDataResult<IstasyonTakipHareketLog>> GetIstasyonHareketLog(string where);
    Task<IDataResult<List<IstasyonTakipHareketLog>>> GetIstasyonHareketLogList(string sor = "");

    IMyResult SaveLog(IstasyonTakipHareketLog mdl  );
    IMyResult DeleteLog(Guid id);

}
