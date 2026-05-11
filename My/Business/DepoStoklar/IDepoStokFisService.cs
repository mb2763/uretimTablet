
using My.Core;
using My.Entities.DepoStoklar;

namespace My.Business.DepoStoklar;
public interface IDepoStokFisService
{
  
    Task<IDataResult<List<DepoStokHareket>>> GetDepoStokHareketList(string sor = "");
    Task<IDataResult<DepoStokHareket>> GetDepoStokHareketFirst(string sor);
    Task<IDataResult<List<DepoStokHareket>>> GetDepoStokHareketByFisId(Guid? fisId);
 
}
