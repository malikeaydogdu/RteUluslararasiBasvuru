using System;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using RteUluslararasiBasvuru.Api.Data;
using RteUluslararasiBasvuru.Api.Models;

namespace RteUluslararasiBasvuru.Api.Services
{
    
    public class LookupService
    {
        private readonly AppDbContext _context;

        public LookupService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<int?> UlkeIdGetirVeyaOlusturAsync(string? ulkeAdi)
        {
            if (string.IsNullOrWhiteSpace(ulkeAdi)) return null;

            var temiz = ulkeAdi.Trim();

            var mevcut = await _context.Genel_Ulkeler
                .FirstOrDefaultAsync(x => x.ad == temiz);
            if (mevcut != null) return mevcut.ID;

            var yeni = new Genel_Ulkeler { ad = temiz };
            _context.Genel_Ulkeler.Add(yeni);
            await _context.SaveChangesAsync();
            return yeni.ID;
        }

        public async Task<int?> CinsiyetIdGetirVeyaOlusturAsync(string? cinsiyetAdi)
        {
            if (string.IsNullOrWhiteSpace(cinsiyetAdi)) return null;

            var temiz = cinsiyetAdi.Trim();

            var mevcut = await _context.Genel_Cinsiyetler
                .FirstOrDefaultAsync(x => x.ad == temiz);
            if (mevcut != null) return mevcut.ID;

            var yeni = new Genel_Cinsiyetler { ad = temiz };
            _context.Genel_Cinsiyetler.Add(yeni);
            await _context.SaveChangesAsync();
            return yeni.ID;
        }

        public async Task<int?> BelgeTuruIdGetirVeyaOlusturAsync(string? belgeTuruAdi)
        {
            if (string.IsNullOrWhiteSpace(belgeTuruAdi)) return null;

            var temiz = belgeTuruAdi.Trim();

            var mevcut = await _context.Genel_BelgeTurleri
                .FirstOrDefaultAsync(x => x.ad == temiz);
            if (mevcut != null) return mevcut.ID;

            var yeni = new Genel_BelgeTurleri { ad = temiz };
            _context.Genel_BelgeTurleri.Add(yeni);
            await _context.SaveChangesAsync();
            return yeni.ID;
        }

        
        public async Task<int?> ProgramIdGetirVeyaOlusturAsync(string? fakulteAdi, string? bolumAdi)
        {
            if (string.IsNullOrWhiteSpace(bolumAdi)) return null;

            var temizFakulte = (fakulteAdi ?? string.Empty).Trim();
            var temizBolum = bolumAdi.Trim();

            var mevcut = await _context.Genel_Programlar
                .FirstOrDefaultAsync(x => x.bolumAdi == temizBolum && x.fakulteAdi == temizFakulte);
            if (mevcut != null) return mevcut.ID;

            var yeni = new Genel_Programlar
            {
                fakulteAdi = temizFakulte,
                bolumAdi = temizBolum
            };
            _context.Genel_Programlar.Add(yeni);
            await _context.SaveChangesAsync();
            return yeni.ID;
        }
    }
}