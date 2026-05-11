using My.Core;
using My.DataAccess.Data; 
using My.Entities.Stoklar; 

namespace My.Business.Stoklar;
public class StokService : IStokService
    {
    private readonly MyDbContextMikro _mikroDb;
    private readonly MyDbContext _proDb;

    public StokService(MyDbContextMikro mycontext, MyDbContext proDb)
        {
        _mikroDb = mycontext;
        _proDb = proDb;

        }
    public async Task<IDataResult<List<MikroStok>>> GetMikroStokList(string sor = "") {
        var sql = $@"SELECT   TOP 100 PERCENT S.sto_Guid As StGuid,S.sto_kod AS StokKodu, S.sto_isim AS StokAdi,
            sto_anagrup_kod AS AnaGrup /* sto_anagrup_kod ANA GRUP */  , sto_altgrup_kod as AltGrup, 
            dbo.fn_DovizIsmi(dbo.fn_StokFiyatDovizCinsi(sto_kod, 1, 0, 1)) AS Dvz, /* DVZ */
            s.sto_birim1_ad as Birim,   S.sto_renk_kodu As RenkKodu,S.sto_beden_kodu as BedenKodu,
            S.sto_cins as StokCinsi, sto_plu_no as PluNo ,
            dbo.fn_StokSatisFiyati(sto_kod, 1, 0, 1) AS Fiyati,
            coalesce(S.sto_model_kodu,'') as ModelKodu
            /* dbo.fn_StokSatisFiyati (sto_kod, 1, 0,1) AS [TOPTAN FİYATI]   ,
              dbo.fn_StokSatisFiyati (sto_kod, 2, 0,1) AS [PERAKENDE FİYATI]  ,
              dbo.fn_StokSatisFiyati (sto_kod, 4, 0,1) AS [Vadeli Fiyat]   ,
              dbo.fn_StokSatisFiyati (sto_kod, 3, 0,1) AS [Diger FİYATI]  FİYAT  ,*/
            FROM STOKLAR S " + sor;
        // --where S.sto_cins = 1 /* 1 hammadde,4 mamül ,0  ticari mal */"

        var rs = await _mikroDb.QueryAllAsync<MikroStok>(sql);
        return rs;
    }
    public async Task<IDataResult<List<MikroStok>>> GetMikroStokByKodu(string stokKodu ) {
        var sql = $@"SELECT   TOP 100 PERCENT S.sto_Guid As StGuid,S.sto_kod AS StokKodu, S.sto_isim AS StokAdi,
            sto_anagrup_kod AS AnaGrup /* sto_anagrup_kod ANA GRUP */  , sto_altgrup_kod as AltGrup, 
            dbo.fn_DovizIsmi(dbo.fn_StokFiyatDovizCinsi(sto_kod, 1, 0, 1)) AS Dvz, /* DVZ */
            s.sto_birim1_ad as Birim,   S.sto_renk_kodu As RenkKodu,S.sto_beden_kodu as BedenKodu,
            S.sto_cins as StokCinsi, sto_plu_no as PluNo ,
            dbo.fn_StokSatisFiyati(sto_kod, 1, 0, 1) AS Fiyati,
            coalesce(S.sto_model_kodu,'') as ModelKodu
           
            FROM STOKLAR S where S.sto_kod='{stokKodu}'" ;
        // --where S.sto_cins = 1 /* 1 hammadde,4 mamül ,0  ticari mal */"

        var rs = await _mikroDb.QueryAllAsync<MikroStok>(sql);
        return rs;
    }

    public async Task<IDataResult<List<StokIstasyonModel>>> GetStokListIstasyon(string sor = "") {
        var sql = $@" SELECT   TOP 100 PERCENT S.sto_Guid As StGuid,S.sto_kod AS StokKodu, S.sto_isim AS StokAdi,
            sto_anagrup_kod AS AnaGrup /* sto_anagrup_kod ANA GRUP */  , sto_altgrup_kod as AltGrup, 
            dbo.fn_DovizIsmi(dbo.fn_StokFiyatDovizCinsi(sto_kod, 1, 0, 1)) AS Dvz, /* DVZ */
            s.sto_birim1_ad as Birim,   S.sto_renk_kodu As RenkKodu,S.sto_beden_kodu as BedenKodu,
            S.sto_cins as StokCinsi, sto_plu_no as PluNo ,
            dbo.fn_StokSatisFiyati(sto_kod, 1, 0, 1) AS Fiyati,
            coalesce(S.sto_model_kodu,'') as ModelKodu
            /* dbo.fn_StokSatisFiyati (sto_kod, 1, 0,1) AS [TOPTAN FİYATI]   ,
              dbo.fn_StokSatisFiyati (sto_kod, 2, 0,1) AS [PERAKENDE FİYATI]  ,
              dbo.fn_StokSatisFiyati (sto_kod, 4, 0,1) AS [Vadeli Fiyat]   ,
              dbo.fn_StokSatisFiyati (sto_kod, 3, 0,1) AS [Diger FİYATI]  FİYAT  ,*/
            FROM STOKLAR S " + sor;
        var rs = await _mikroDb.QueryAllAsync<StokIstasyonModel>(sql);
        return rs;// context ten gelen result ı geri gönder
        }

    public async Task<IDataResult<List<StokIstasyonModel>>> GetStokListIstasyonRecete(string sor = "") {
        var sql = $@" SELECT   TOP 100 PERCENT S.Id As Id,S.ReceteKodu AS StokKodu, S.ReceteAdi AS StokAdi,
            '' AS AnaGrup    , '' as AltGrup, 
             'TL' AS Dvz,  
            S.EntegreBirim as Birim, 0 AS Miktar  
            FROM ReceteAna  S " + sor;
        var rs = await _proDb.QueryAllAsync<StokIstasyonModel>(sql);
        return rs;// context ten gelen result ı geri gönder
    }
}
