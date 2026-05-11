using My.Core;
using My.Entities.Personeller;

namespace My.Business.Personeller;
public interface IPersonelService
    {
    Task<IDataResult<List<Personel>>> GetPersonelList(string where = "");
    Task<IDataResult<List<Personel>>> GetPersonelListNotAdmin();
    Task<IDataResult<Personel>> GetPersonel(string perKodu);

    Task<IMyResult> SavePassword(Personel pas); 
  
}
