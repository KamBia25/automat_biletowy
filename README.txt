AUTOMAT BILETOWY - wersja 2
===========================

Zmiany względem wersji 1:
- RodzajBiletu to enum (lista możliwych rodzajów biletów).
- Transakcja ma listę biletów (Bilety, List<RodzajBiletu>) i pole NumerKarty.
- Usunięto osobne klasy Karta i Bilet - są teraz częścią Transakcji.
- PlikTransakcji -> BazaTransakcji (przechowuje transakcje + zapis/odczyt pliku).
- Usunięto cennik z Automatu; cenę biletu podaje metoda Automat.PodajCene(rodzaj).
- Usunięto event BladWystapil, BladEventArgs i własne wyjątki.
- RaportSprzedazy bez zmian (tylko klucz słownika to teraz RodzajBiletu).

Relacje:
- Program -> Automat                 asocjacja
- Automat -> CzytnikKart             kompozycja (czytnik jest wbudowany w automat)
- Automat -> BazaTransakcji          kompozycja
- BazaTransakcji -> Transakcja 0..*  agregacja
- Transakcja -> RodzajBiletu 1..*    lista biletów w transakcji
- RaportSprzedazy -> Transakcja 0..* asocjacja

Jedna transakcja w jednej linii pliku, np.:
1;2026-12-10 12:30;4000123412341234;Normalny75,Normalny75,Ulgowy20;10.70
