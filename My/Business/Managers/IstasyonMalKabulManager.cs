using My.Business.UretimStokFisler;
using My.Core;
using My.Entities.DepoStoklar;

namespace My.Business.Managers;
public class IstasyonMalKabulManager
{
    IUretimStokFisService srvMalKabul;

    public IstasyonMalKabulManager(IUretimStokFisService srvMalKabul)
    {
        this.srvMalKabul = srvMalKabul;
    }
    public async Task<IDataResult<List<UretimStokFisModel>>> GetFisList(string sor = "")
    {

        var rs = await srvMalKabul.GetFisList(sor);
        return rs;
    } 
    public async Task<IDataResult<UretimStokFisModel>> GetFis(Guid id)
    {

        var rs = await srvMalKabul.GetFis(id);
        return rs;
    }
   public async Task<IDataResult<UretimStokFisModel>> GetFisFirst(string sor  )
    {

        var rs = await srvMalKabul.GetFisFirst(sor);
        return rs;
    }
    public async Task<IDataResult<List<UretimStokFisHareket>>> GetStokHareketList(string sor = "")
    { 
        var rs = await srvMalKabul.GetStokHareketList(sor);
        return rs;
    }
      public async Task<IDataResult<UretimStokFisHareket>> GetStokHareketFirst(string sor  )
    { 
        var rs = await srvMalKabul.GetStokHareketFirst(sor);
        return rs;
    }
    public async Task<IDataResult<List<UretimStokFisHareket>>> GetStokHareketByFisId(Guid? fisId)
    {

        var rs = await srvMalKabul.GetStokHareketByFisId(fisId);
        return rs;
    } 
    public async Task<IMyResult> FisOnaySave(Guid? fisId,string durumu,string usercode,bool aparatzorunlu,string aparat,Guid? UrOId)
    { 
        var rs = await srvMalKabul.FisOnaySave(fisId,durumu,usercode, aparatzorunlu, aparat, UrOId);
        return rs;
    }


}
