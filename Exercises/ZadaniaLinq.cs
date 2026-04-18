using LinqConsoleLab.PL.Data;
using LinqConsoleLab.PL.Models;

namespace LinqConsoleLab.PL.Exercises;

public sealed class ZadaniaLinq
{
    /// <summary>
    /// Zadanie:
    /// Wyszukaj wszystkich studentów mieszkających w Warsaw.
    /// Zwróć numer indeksu, pełne imię i nazwisko oraz miasto.
    ///
    /// SQL:
    /// SELECT NumerIndeksu, Imie, Nazwisko, Miasto
    /// FROM Studenci
    /// WHERE Miasto = 'Warsaw';
    /// </summary>
    public IEnumerable<string> Zadanie01_StudenciZWarszawy(){
        return DaneUczelni.Studenci
            .Where(student => student.Miasto == "Warsaw")
            .Select(student => $"{student.NumerIndeksu} | {student.Imie} {student.Nazwisko} | {student.Miasto}");
    }

    
    /// <summary>
    /// Zadanie:
    /// Przygotuj listę adresów e-mail wszystkich studentów.
    /// Użyj projekcji, tak aby w wyniku nie zwracać całych obiektów.
    ///
    /// SQL:
    /// SELECT Email
    /// FROM Studenci;
    /// </summary>
    public IEnumerable<string> Zadanie02_AdresyEmailStudentow()
    {
        return DaneUczelni.Studenci
            .Select(student => student.Email);
    }

    /// <summary>
    /// Zadanie:
    /// Posortuj studentów alfabetycznie po nazwisku, a następnie po imieniu.
    /// Zwróć numer indeksu i pełne imię i nazwisko.
    ///
    /// SQL:
    /// SELECT NumerIndeksu, Imie, Nazwisko
    /// FROM Studenci
    /// ORDER BY Nazwisko, Imie;
    /// </summary>
    public IEnumerable<string> Zadanie03_StudenciPosortowani()
    {
        return DaneUczelni.Studenci
            .OrderBy(student => student.Nazwisko)
            .ThenBy(student => student.Imie)
            .Select(student => $"{student.NumerIndeksu} | {student.Imie} {student.Nazwisko}");
    }

    /// <summary>
    /// Zadanie:
    /// Znajdź pierwszy przedmiot z kategorii Analytics.
    /// Jeżeli taki przedmiot nie istnieje, zwróć komunikat tekstowy.
    ///
    /// SQL:
    /// SELECT TOP 1 Nazwa, DataStartu
    /// FROM Przedmioty
    /// WHERE Kategoria = 'Analytics';
    /// </summary>
    public IEnumerable<string> Zadanie04_PierwszyPrzedmiotAnalityczny()
    {
        var przedmiot = DaneUczelni.Przedmioty
            .FirstOrDefault(przedmiot => przedmiot.Kategoria == "Analytics");
        if (przedmiot == null)
        {
            return ["Nie znaleziono przedmiotu z kategorii 'Analytics'"];
        }

        return new List<string>
        {
            $"{przedmiot.Nazwa} | start: {przedmiot.DataStartu:yyyy-MM-dd}"
        };
    }

    /// <summary>
    /// Zadanie:
    /// Sprawdź, czy w danych istnieje przynajmniej jeden nieaktywny zapis.
    /// Zwróć jedno zdanie z odpowiedzią True/False albo Tak/Nie.
    ///
    /// SQL:
    /// SELECT CASE WHEN EXISTS (
    ///     SELECT 1
    ///     FROM Zapisy
    ///     WHERE CzyAktywny = 0
    /// ) THEN 1 ELSE 0 END;
    /// </summary>
    public IEnumerable<string> Zadanie05_CzyIstniejeNieaktywneZapisanie()
    {
        var i = DaneUczelni.Zapisy
            .Any(zapis => zapis.CzyAktywny == false);
        return new List<string>
        {
            $"W danych istnieje nieaktywny zapis: {i}"
        };
    }

    /// <summary>
    /// Zadanie:
    /// Sprawdź, czy każdy prowadzący ma uzupełnioną nazwę katedry.
    /// Warto użyć metody, która weryfikuje warunek dla całej kolekcji.
    ///
    /// SQL:
    /// SELECT CASE WHEN COUNT(*) = COUNT(Katedra)
    /// THEN 1 ELSE 0 END
    /// FROM Prowadzacy;
    /// </summary>
    public IEnumerable<string> Zadanie06_CzyWszyscyProwadzacyMajaKatedre()
    {
        var k = DaneUczelni.Prowadzacy
            .All(prowadzacy => !string.IsNullOrWhiteSpace(prowadzacy.Katedra) );
        return new List<string>
        {
            $"Wszyscy prowadzący mają uzupełnioną nazwę katedry: {k}"
        };
    }

    /// <summary>
    /// Zadanie:
    /// Policz, ile aktywnych zapisów znajduje się w systemie.
    ///
    /// SQL:
    /// SELECT COUNT(*)
    /// FROM Zapisy
    /// WHERE CzyAktywny = 1;
    /// </summary>
    public IEnumerable<string> Zadanie07_LiczbaAktywnychZapisow()
    {
        var a = DaneUczelni.Zapisy
            .Count(zapis => zapis.CzyAktywny);
        return new List<string>
        {
            $"Liczba aktywnych zapisów: {a}"
        };
    }

    /// <summary>
    /// Zadanie:
    /// Pobierz listę unikalnych miast studentów i posortuj ją rosnąco.
    ///
    /// SQL:
    /// SELECT DISTINCT Miasto
    /// FROM Studenci
    /// ORDER BY Miasto;
    /// </summary>
    public IEnumerable<string> Zadanie08_UnikalneMiastaStudentow()
    {
        return DaneUczelni.Studenci
            .Select(student => student.Miasto)
            .Distinct()
            .OrderBy(miasto => miasto);
    }

    /// <summary>
    /// Zadanie:
    /// Zwróć trzy najnowsze zapisy na przedmioty.
    /// W wyniku pokaż datę zapisu, identyfikator studenta i identyfikator przedmiotu.
    ///
    /// SQL:
    /// SELECT TOP 3 DataZapisu, StudentId, PrzedmiotId
    /// FROM Zapisy
    /// ORDER BY DataZapisu DESC;
    /// </summary>
    public IEnumerable<string> Zadanie09_TrzyNajnowszeZapisy()
    {
        return DaneUczelni.Zapisy
            .OrderByDescending(zapis => zapis.DataZapisu)
            .Take(3)
            .Select(zapis =>
                $"{zapis.DataZapisu:yyyy-MM-dd} | ID Studenta: {zapis.StudentId} | ID Przedmiotu: {zapis.PrzedmiotId}");
    }

    /// <summary>
    /// Zadanie:
    /// Zaimplementuj prostą paginację dla listy przedmiotów.
    /// Załóż stronę o rozmiarze 2 i zwróć drugą stronę danych.
    ///
    /// SQL:
    /// SELECT Nazwa, Kategoria
    /// FROM Przedmioty
    /// ORDER BY Nazwa
    /// OFFSET 2 ROWS FETCH NEXT 2 ROWS ONLY;
    /// </summary>
    public IEnumerable<string> Zadanie10_DrugaStronaPrzedmiotow()
    {
        return DaneUczelni.Przedmioty
            .OrderBy(przedmiot => przedmiot.Nazwa)
            .Skip(2)
            .Take(2)
            .Select(przedmiot => $"{przedmiot.Nazwa} | {przedmiot.Kategoria}");
    }

    /// <summary>
    /// Zadanie:
    /// Połącz studentów z zapisami po StudentId.
    /// Zwróć pełne imię i nazwisko studenta oraz datę zapisu.
    ///
    /// SQL:
    /// SELECT s.Imie, s.Nazwisko, z.DataZapisu
    /// FROM Studenci s
    /// JOIN Zapisy z ON s.Id = z.StudentId;
    /// </summary>
    public IEnumerable<string> Zadanie11_PolaczStudentowIZapisy()
    {
        return DaneUczelni.Studenci
            .Join(
                DaneUczelni.Zapisy,
                student => student.Id,
                zapis => zapis.StudentId,
                ((student, zapis) => $"{student.Imie} {student.Nazwisko} | Data zapisu: {zapis.DataZapisu:yyyy-MM-dd}")
                
            );
    }

    /// <summary>
    /// Zadanie:
    /// Przygotuj wszystkie pary student-przedmiot na podstawie zapisów.
    /// Użyj podejścia, które pozwoli spłaszczyć dane do jednej sekwencji wyników.
    ///
    /// SQL:
    /// SELECT s.Imie, s.Nazwisko, p.Nazwa
    /// FROM Zapisy z
    /// JOIN Studenci s ON s.Id = z.StudentId
    /// JOIN Przedmioty p ON p.Id = z.PrzedmiotId;
    /// </summary>
    public IEnumerable<string> Zadanie12_ParyStudentPrzedmiot()
    {
        return DaneUczelni.Studenci
            .SelectMany(student => DaneUczelni.Zapisy
                .Where(zapis => zapis.StudentId == student.Id)
                .Join(
                    DaneUczelni.Przedmioty,
                    zapis => zapis.PrzedmiotId,
                    przedmiot => przedmiot.Id,
                    ((zapis, przedmiot) => $"{student.Imie} {student.Nazwisko} | {przedmiot.Nazwa}")
                )
            );
    }

    /// <summary>
    /// Zadanie:
    /// Pogrupuj zapisy według przedmiotu i zwróć nazwę przedmiotu oraz liczbę zapisów.
    ///
    /// SQL:
    /// SELECT p.Nazwa, COUNT(*)
    /// FROM Zapisy z
    /// JOIN Przedmioty p ON p.Id = z.PrzedmiotId
    /// GROUP BY p.Nazwa;
    /// </summary>
    public IEnumerable<string> Zadanie13_GrupowanieZapisowWedlugPrzedmiotu()
    {
        return DaneUczelni.Zapisy
            .GroupBy(zapis => zapis.PrzedmiotId)
            .Join(
                DaneUczelni.Przedmioty,
                grupa => grupa.Key,
                przedmiot => przedmiot.Id,
                (grupa, przedmiot) => $"Nazwa przedmiotu: {przedmiot.Nazwa} | Liczba zapisów:  {grupa.Count()}"
            );
    }

    /// <summary>
    /// Zadanie:
    /// Oblicz średnią ocenę końcową dla każdego przedmiotu.
    /// Pomiń rekordy, w których ocena końcowa ma wartość null.
    ///
    /// SQL:
    /// SELECT p.Nazwa, AVG(z.OcenaKoncowa)
    /// FROM Zapisy z
    /// JOIN Przedmioty p ON p.Id = z.PrzedmiotId
    /// WHERE z.OcenaKoncowa IS NOT NULL
    /// GROUP BY p.Nazwa;
    /// </summary>
    public IEnumerable<string> Zadanie14_SredniaOcenaNaPrzedmiot()
    {
        return DaneUczelni.Zapisy
            .Where(zapis => zapis.OcenaKoncowa != null)
            .GroupBy(zapis => zapis.PrzedmiotId)
            .Join(
                DaneUczelni.Przedmioty,
                grupa => grupa.Key,
                przedmiot => przedmiot.Id,
                (grupa, przedmiot) => $"Nazwa przedmiotu: {przedmiot.Nazwa} | Średnia ocena:  {grupa.Average(zapis => zapis.OcenaKoncowa!.Value)}"
            );
    }

    /// <summary>
    /// Zadanie:
    /// Dla każdego prowadzącego policz liczbę przypisanych przedmiotów.
    /// W wyniku zwróć pełne imię i nazwisko oraz liczbę przedmiotów.
    ///
    /// SQL:
    /// SELECT pr.Imie, pr.Nazwisko, COUNT(p.Id)
    /// FROM Prowadzacy pr
    /// LEFT JOIN Przedmioty p ON p.ProwadzacyId = pr.Id
    /// GROUP BY pr.Imie, pr.Nazwisko;
    /// </summary>
    public IEnumerable<string> Zadanie15_ProwadzacyILiczbaPrzedmiotow()
    {
        return DaneUczelni.Prowadzacy
            .GroupJoin(
                DaneUczelni.Przedmioty,
                prowadzacy => prowadzacy.Id,
                przedmiot => przedmiot.ProwadzacyId,
                (prowadzacy, przedmiot) =>
                    $"{prowadzacy.Imie} {prowadzacy.Nazwisko} | Liczba przedmiotów: {przedmiot.Count()}"
            );
    }

    /// <summary>
    /// Zadanie:
    /// Dla każdego studenta znajdź jego najwyższą ocenę końcową.
    /// Pomiń studentów, którzy nie mają jeszcze żadnej oceny.
    ///
    /// SQL:
    /// SELECT s.Imie, s.Nazwisko, MAX(z.OcenaKoncowa)
    /// FROM Studenci s
    /// JOIN Zapisy z ON s.Id = z.StudentId
    /// WHERE z.OcenaKoncowa IS NOT NULL
    /// GROUP BY s.Imie, s.Nazwisko;
    /// </summary>
    public IEnumerable<string> Zadanie16_NajwyzszaOcenaKazdegoStudenta()
    {
        return DaneUczelni.Zapisy
            .Where(zapis => zapis.OcenaKoncowa != null)
            .GroupBy(zapis => zapis.StudentId)
            .Join(
                DaneUczelni.Studenci,
                grupa => grupa.Key,
                student => student.Id,
                (grupa, student) =>
                    $"{student.Imie} {student.Nazwisko} | Najwyższa ocena końcowa: {grupa.Max(zapis => zapis.OcenaKoncowa!.Value)}"
            );
    }

    /// <summary>
    /// Wyzwanie:
    /// Znajdź studentów, którzy mają więcej niż jeden aktywny zapis.
    /// Zwróć pełne imię i nazwisko oraz liczbę aktywnych przedmiotów.
    ///
    /// SQL:
    /// SELECT s.Imie, s.Nazwisko, COUNT(*)
    /// FROM Studenci s
    /// JOIN Zapisy z ON s.Id = z.StudentId
    /// WHERE z.CzyAktywny = 1
    /// GROUP BY s.Imie, s.Nazwisko
    /// HAVING COUNT(*) > 1;
    /// </summary>
    public IEnumerable<string> Wyzwanie01_StudenciZWiecejNizJednymAktywnymPrzedmiotem()
    {
        return DaneUczelni.Zapisy
            .Where(zapis => zapis.CzyAktywny)
            .GroupBy(zapis => zapis.StudentId)
            .Where(grupa => grupa.Count() > 1)
            .Join(
                DaneUczelni.Studenci,
                grupa => grupa.Key,
                student => student.Id,
                (grupa, student) =>
                    $"{student.Imie} {student.Nazwisko} | Liczba aktywnych przedmiotów:  {grupa.Count()}"
            );
    }

    /// <summary>
    /// Wyzwanie:
    /// Wypisz przedmioty startujące w kwietniu 2026, dla których żaden zapis nie ma jeszcze oceny końcowej.
    ///
    /// SQL:
    /// SELECT p.Nazwa
    /// FROM Przedmioty p
    /// JOIN Zapisy z ON p.Id = z.PrzedmiotId
    /// WHERE MONTH(p.DataStartu) = 4 AND YEAR(p.DataStartu) = 2026
    /// GROUP BY p.Nazwa
    /// HAVING SUM(CASE WHEN z.OcenaKoncowa IS NOT NULL THEN 1 ELSE 0 END) = 0;
    /// </summary>
    public IEnumerable<string> Wyzwanie02_PrzedmiotyStartujaceWKwietniuBezOcenKoncowych()
    {
            return DaneUczelni.Przedmioty
                .Where(przedmiot => przedmiot.DataStartu.Month == 4 && przedmiot.DataStartu.Year == 2026)
                .Join(
                    DaneUczelni.Zapisy,
                    przedmiot => przedmiot.Id,
                    zapis => zapis.PrzedmiotId,
                    (przedmiot, zapis) => new { przedmiot.Nazwa, zapis.OcenaKoncowa }
                )
                .GroupBy(x => x.Nazwa)
                .Where(grupa => grupa.All(x => x.OcenaKoncowa == null))
                .Select(grupa => grupa.Key);
        }
    

    /// <summary>
    /// Wyzwanie:
    /// Oblicz średnią ocen końcowych dla każdego prowadzącego na podstawie wszystkich jego przedmiotów.
    /// Pomiń brakujące oceny, ale pozostaw samych prowadzących w wyniku.
    ///
    /// SQL:
    /// SELECT pr.Imie, pr.Nazwisko, AVG(z.OcenaKoncowa)
    /// FROM Prowadzacy pr
    /// LEFT JOIN Przedmioty p ON p.ProwadzacyId = pr.Id
    /// LEFT JOIN Zapisy z ON z.PrzedmiotId = p.Id
    /// WHERE z.OcenaKoncowa IS NOT NULL
    /// GROUP BY pr.Imie, pr.Nazwisko;
    /// </summary>
    public IEnumerable<string> Wyzwanie03_ProwadzacyISredniaOcenNaIchPrzedmiotach()
        {
            return DaneUczelni.Prowadzacy
                .GroupJoin(
                    DaneUczelni.Przedmioty,
                    prowadzacy => prowadzacy.Id,
                    przedmiot => przedmiot.ProwadzacyId,
                    (prowadzacy, przedmioty) => new
                    {
                        Prowadzacy = prowadzacy,
                        Przedmioty = przedmioty
                    }
                )
                .Select(x => new
                {
                    x.Prowadzacy,
                    Oceny = x.Przedmioty
                        .Join(
                            DaneUczelni.Zapisy.Where(zapis => zapis.OcenaKoncowa != null),
                            przedmiot => przedmiot.Id,
                            zapis => zapis.PrzedmiotId,
                            (przedmiot, zapis) => zapis.OcenaKoncowa!.Value
                        )
                })
                .Select(x =>
                {
                    var oceny = x.Oceny.ToList();
                    var srednia = oceny.Any() ? oceny.Average() : 0;

                    return $"{x.Prowadzacy.Imie} {x.Prowadzacy.Nazwisko} | Średnia ocen: {srednia}";
                }
                    );
        }
    

    /// <summary>
    /// Wyzwanie:
    /// Pokaż miasta studentów oraz liczbę aktywnych zapisów wykonanych przez studentów z danego miasta.
    /// Posortuj wynik malejąco po liczbie aktywnych zapisów.
    ///
    /// SQL:
    /// SELECT s.Miasto, COUNT(*)
    /// FROM Studenci s
    /// JOIN Zapisy z ON s.Id = z.StudentId
    /// WHERE z.CzyAktywny = 1
    /// GROUP BY s.Miasto
    /// ORDER BY COUNT(*) DESC;
    /// </summary>
    public IEnumerable<string> Wyzwanie04_MiastaILiczbaAktywnychZapisow()
    {
            var aktywneZapisyZMiastem = DaneUczelni.Studenci
                .Join(
                    DaneUczelni.Zapisy.Where(zapis => zapis.CzyAktywny),
                    student => student.Id,
                    zapis => zapis.StudentId,
                    (student, zapis) => new
                    {
                        Miasto = student.Miasto
                    });

            return aktywneZapisyZMiastem
                .GroupBy(x => x.Miasto)
                .OrderByDescending(grupa => grupa.Count())
                .Select(grupa => $"{grupa.Key} | Liczba aktywnych zapisów: {grupa.Count()}");
        
    }

    private static NotImplementedException Niezaimplementowano(string nazwaMetody)
    {
        return new NotImplementedException(
            $"Uzupełnij metodę {nazwaMetody} w pliku Exercises/ZadaniaLinq.cs i uruchom polecenie ponownie.");
    }
}
