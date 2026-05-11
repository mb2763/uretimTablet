using My.Core;
using My.Entities.IstasyonTakipler;

namespace My.Business.IstasyonTakipler;
public interface IAciklamaDegerService {

    Task<IDataResult<AciklamaDeger>> GetAciklamaDeger(Guid id);
    Task<IDataResult<List<AciklamaDeger>>> GetAciklamaDegerList(string sor = "");
    Task<IDataResult<List<AciklamaDeger>>> GetAciklamaDegerListUrIId(Guid urIId);
    Task<IDataResult<List<AciklamaDeger>>> GetAciklamaDegerListEntId(Guid entId);
}
