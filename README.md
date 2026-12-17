# Superliga României – bază de date și aplicație client

Proiect realizat la disciplina **Baze de date** (2026–2027), Facultatea de Automatică, Calculatoare și Electronică, Universitatea din Craiova.

Baza de date modelează **Superliga României**: 8 echipe, jucători, antrenori, stadioane, meciuri, arbitri, sponsori, sezoane și etape. Peste ea există o aplicație desktop care permite gestionarea datelor.

## Tehnologii

- **PostgreSQL 18** (administrare cu pgAdmin 4)
- **C# / Windows Forms**, .NET 10
- **Npgsql** pentru conexiunea la PostgreSQL

## Structura proiectului

```
sql/superliga.sql              scriptul complet: tabele, constrângeri, date, interogări, vederi, index
app/                           aplicația C# (soluția Visual Studio)
docs/Documentatie_BD_Superliga.pdf   documentația proiectului
docs/diagrame/                 diagrama entitate-relație și schema relațională (.png și .drawio)
```

## Baza de date

- **14 tabele** obținute din 10 entități; legăturile M:N sunt implementate prin tabelele asociative `participare`, `arbitraj` și `sponsorizare`
- constrângeri PRIMARY KEY, FOREIGN KEY (cu `ON DELETE CASCADE` / `SET NULL`), NOT NULL, UNIQUE, CHECK
- schemă normalizată până la **FN3**
- interogări cu JOIN / LEFT JOIN, GROUP BY + HAVING, funcții pe șiruri și pe date, CASE, subinterogări corelate și necorelate
- 3 vederi (inclusiv clasamentul sezonului, calculat din rezultatele meciurilor)
- index compus pe tabelul `meci`, cu analiza planului de execuție (`EXPLAIN ANALYZE`)

## Aplicația

Patru taburi:

- **Jucători** – adăugare, modificare, ștergere și căutare după mai multe criterii
- **Meciuri** – gestionarea meciurilor, cu filtre pe sezon și echipă
- **Clasament** – clasamentul sezonului 2026–2027
- **Marcatori** – topul marcatorilor, cu filtre

## Cum se rulează

1. Creează în PostgreSQL o bază de date numită `superliga` și rulează în ea `sql/superliga.sql`.
2. În folderul `app/SuperligaApp`, copiază `db.config.example` cu numele `db.config` și scrie în el parola ta de PostgreSQL.
3. Deschide `app/SuperligaApp.sln` în Visual Studio și pornește aplicația (F5).

`db.config` nu este inclus în repository (vezi `.gitignore`), pentru că conține parola.

## Autor

Tuță Lucian Gabriel
