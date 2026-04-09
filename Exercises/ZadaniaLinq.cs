using LinqConsoleLab.PL.Data;

namespace LinqConsoleLab.PL.Exercises;

public sealed class ZadaniaLinq
{

    
    public IEnumerable<string> Zadanie01_StudenciZWarszawy()
    {
        return DaneUczelni.Studenci
            .Where(s => s.Miasto == "Warsaw")
            .Select(s => $"{s.NumerIndeksu} | {s.Imie} {s.Nazwisko} | {s.Miasto}");
    }



    public IEnumerable<string> Zadanie02_AdresyEmailStudentow()
    {
        return DaneUczelni.Studenci
            .Select(s => s.Email);
    }

    public IEnumerable<string> Zadanie03_StudenciPosortowani()
    {
        return DaneUczelni.Studenci
            .OrderBy(s => s.Nazwisko)
            .ThenBy(s => s.Imie)
            .Select(s => $"{s.NumerIndeksu} | {s.Imie} {s.Nazwisko}");
    }


    public IEnumerable<string> Zadanie04_PierwszyPrzedmiotAnalityczny()
    {
        var przedmiot = DaneUczelni.Przedmioty
            .FirstOrDefault(p => p.Kategoria == "Analytics");

        if (przedmiot == null)
            return new List<string> { "Brak przedmiotu" };

        return new List<string>
        {
            $"{przedmiot.Nazwa} | {przedmiot.DataStartu:yyyy-MM-dd}"
        };
    }

    public IEnumerable<string> Zadanie05_CzyIstniejeNieaktywneZapisanie()
    {
        var istnieje = DaneUczelni.Zapisy.Any(z => !z.CzyAktywny);
        return new List<string> { istnieje ? "Tak" : "Nie" };
    }


    public IEnumerable<string> Zadanie06_CzyWszyscyProwadzacyMajaKatedre()
    {
        var wszyscy = DaneUczelni.Prowadzacy
            .All(p => !string.IsNullOrWhiteSpace(p.Katedra));

        return new List<string> { wszyscy ? "Tak" : "Nie" };
    }


    public IEnumerable<string> Zadanie07_LiczbaAktywnychZapisow()
    {
        var count = DaneUczelni.Zapisy.Count(z => z.CzyAktywny);
        return new List<string> { $"Liczba: {count}" };
    }

    public IEnumerable<string> Zadanie08_UnikalneMiastaStudentow()
    {
        return DaneUczelni.Studenci
            .Select(s => s.Miasto)
            .Distinct()
            .OrderBy(m => m);
    }


    public IEnumerable<string> Zadanie09_TrzyNajnowszeZapisy()
    {
        return DaneUczelni.Zapisy
            .OrderByDescending(z => z.DataZapisu)
            .Take(3)
            .Select(z => $"{z.DataZapisu:yyyy-MM-dd} | StudentId: {z.StudentId} | PrzedmiotId: {z.PrzedmiotId}");
    }


    public IEnumerable<string> Zadanie10_DrugaStronaPrzedmiotow()
    {
        return DaneUczelni.Przedmioty
            .OrderBy(p => p.Nazwa)
            .Skip(2)
            .Take(2)
            .Select(p => $"{p.Nazwa} | {p.Kategoria}");
    }

    public IEnumerable<string> Zadanie11_PolaczStudentowIZapisy()
    {
        return DaneUczelni.Studenci
            .Join(DaneUczelni.Zapisy,
                s => s.Id,
                z => z.StudentId,
                (s, z) => $"{s.Imie} {s.Nazwisko} | {z.DataZapisu:yyyy-MM-dd}");
    }


    public IEnumerable<string> Zadanie12_ParyStudentPrzedmiot()
    {
        return DaneUczelni.Zapisy
            .Join(DaneUczelni.Studenci,
                z => z.StudentId,
                s => s.Id,
                (z, s) => new { z, s })
            .Join(DaneUczelni.Przedmioty,
                x => x.z.PrzedmiotId,
                p => p.Id,
                (x, p) => $"{x.s.Imie} {x.s.Nazwisko} | {p.Nazwa}");
    }

    public IEnumerable<string> Zadanie13_GrupowanieZapisowWedlugPrzedmiotu()
    {
        return DaneUczelni.Zapisy
            .GroupBy(z => z.PrzedmiotId)
            .Join(DaneUczelni.Przedmioty,
                g => g.Key,
                p => p.Id,
                (g, p) => $"{p.Nazwa} | {g.Count()}");
    }


    public IEnumerable<string> Zadanie14_SredniaOcenaNaPrzedmiot()
    {
        return DaneUczelni.Zapisy
            .Where(z => z.OcenaKoncowa != null)
            .GroupBy(z => z.PrzedmiotId)
            .Join(DaneUczelni.Przedmioty,
                g => g.Key,
                p => p.Id,
                (g, p) => $"{p.Nazwa} | {g.Average(x => x.OcenaKoncowa.Value):F2}");
    }


    public IEnumerable<string> Zadanie15_ProwadzacyILiczbaPrzedmiotow()
    {
        return DaneUczelni.Prowadzacy
            .GroupJoin(DaneUczelni.Przedmioty,
                pr => pr.Id,
                p => p.ProwadzacyId,
                (pr, przedmioty) =>
                    $"{pr.Imie} {pr.Nazwisko} | {przedmioty.Count()}");
    }



    public IEnumerable<string> Zadanie16_NajwyzszaOcenaKazdegoStudenta()
    {
        return DaneUczelni.Zapisy
            .Where(z => z.OcenaKoncowa != null)
            .GroupBy(z => z.StudentId)
            .Join(DaneUczelni.Studenci,
                g => g.Key,
                s => s.Id,
                (g, s) => $"{s.Imie} {s.Nazwisko} | {g.Max(x => x.OcenaKoncowa.Value)}");
    }

    public IEnumerable<string> Wyzwanie01_StudenciZWiecejNizJednymAktywnymPrzedmiotem()
    {
        return DaneUczelni.Zapisy
            .Where(z => z.CzyAktywny)
            .GroupBy(z => z.StudentId)
            .Where(g => g.Count() > 1)
            .Join(DaneUczelni.Studenci,
                g => g.Key,
                s => s.Id,
                (g, s) => $"{s.Imie} {s.Nazwisko} | {g.Count()}");
    }


    public IEnumerable<string> Wyzwanie02_PrzedmiotyStartujaceWKwietniuBezOcenKoncowych()
    {
        return DaneUczelni.Przedmioty
            .Where(p => p.DataStartu.Month == 4 && p.DataStartu.Year == 2026)
            .Where(p => !DaneUczelni.Zapisy
                .Any(z => z.PrzedmiotId == p.Id && z.OcenaKoncowa != null))
            .Select(p => p.Nazwa);
    }

    
    public IEnumerable<string> Wyzwanie03_ProwadzacyISredniaOcenNaIchPrzedmiotach()
    {
        return DaneUczelni.Prowadzacy
            .GroupJoin(DaneUczelni.Przedmioty,
                pr => pr.Id,
                p => p.ProwadzacyId,
                (pr, przedmioty) => new { pr, przedmioty })
            .SelectMany(x => x.przedmioty.DefaultIfEmpty(),
                (x, p) => new { x.pr, p })
            .Join(DaneUczelni.Zapisy,
                x => x.p?.Id,
                z => z.PrzedmiotId,
                (x, z) => new { x.pr, z.OcenaKoncowa })
            .Where(x => x.OcenaKoncowa != null)
            .GroupBy(x => x.pr)
            .Select(g => $"{g.Key.Imie} {g.Key.Nazwisko} | {g.Average(x => x.OcenaKoncowa.Value):F2}");
    }

   
    public IEnumerable<string> Wyzwanie04_MiastaILiczbaAktywnychZapisow()
    {
        return DaneUczelni.Studenci
            .Join(DaneUczelni.Zapisy,
                s => s.Id,
                z => z.StudentId,
                (s, z) => new { s.Miasto, z.CzyAktywny })
            .Where(x => x.CzyAktywny)
            .GroupBy(x => x.Miasto)
            .OrderByDescending(g => g.Count())
            .Select(g => $"{g.Key} | {g.Count()}");
    }

    private static NotImplementedException Niezaimplementowano(string nazwaMetody)
    {
        return new NotImplementedException(
            $"Uzupełnij metodę {nazwaMetody} w pliku Exercises/ZadaniaLinq.cs i uruchom polecenie ponownie.");
    }
}
