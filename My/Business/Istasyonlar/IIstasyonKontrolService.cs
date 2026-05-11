using My.Core;
using My.Entities.Istasyonlar;
using My.Entities.IstasyonTakipler;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace My.Business.Istasyonlar;
public interface IIstasyonKontrolService {
    Task<IDataResult<IstasyonKontrol>> GetIstasyonKontrol(Guid id);
    Task<IDataResult<IstasyonKontrol>> GetIstasyonKontrol(string where);
    Task<IDataResult<List<IstasyonKontrol>>> GetIstasyonKontrolList(string sor = "");
    IMyResult SaveKontrol(IstasyonKontrol mdl); 
    IMyResult DeleteKontrol(Guid id);
}
