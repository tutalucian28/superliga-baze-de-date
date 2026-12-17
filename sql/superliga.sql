CREATE TABLE stadion (
    id_stadion     SERIAL PRIMARY KEY,
    nume           VARCHAR(100) NOT NULL UNIQUE,
    oras           VARCHAR(50)  NOT NULL,
    capacitate     INTEGER CHECK (capacitate > 0),
    an_inaugurare  INTEGER CHECK (an_inaugurare BETWEEN 1850 AND 2030)
);

CREATE TABLE echipa (
    id_echipa      SERIAL PRIMARY KEY,
    nume           VARCHAR(100) NOT NULL UNIQUE,
    oras           VARCHAR(50)  NOT NULL,
    an_infiintare  INTEGER CHECK (an_infiintare BETWEEN 1850 AND 2030),
    culori         VARCHAR(50),
    id_stadion     INTEGER REFERENCES stadion(id_stadion) ON DELETE SET NULL
);

CREATE TABLE jucator (
    id_jucator     SERIAL PRIMARY KEY,
    nume           VARCHAR(50) NOT NULL,
    prenume        VARCHAR(50) NOT NULL,
    data_nasterii  DATE NOT NULL,
    nationalitate  VARCHAR(50) DEFAULT 'Romania',
    post           VARCHAR(20) NOT NULL
                   CHECK (post IN ('Portar', 'Fundas', 'Mijlocas', 'Atacant')),
    numar_tricou   INTEGER CHECK (numar_tricou BETWEEN 1 AND 99),
    id_echipa      INTEGER REFERENCES echipa(id_echipa) ON DELETE SET NULL,
    UNIQUE (id_echipa, numar_tricou)
);

CREATE TABLE antrenor (
    id_antrenor             SERIAL PRIMARY KEY,
    nume                    VARCHAR(50) NOT NULL,
    prenume                 VARCHAR(50) NOT NULL,
    data_nasterii           DATE,
    nationalitate           VARCHAR(50) DEFAULT 'Romania',
    email                   VARCHAR(100) UNIQUE,
    licenta                 VARCHAR(10) NOT NULL
                            CHECK (licenta IN ('UEFA PRO', 'UEFA A', 'UEFA B')),
    rol                     VARCHAR(30) NOT NULL
                            CHECK (rol IN ('Principal', 'Secund', 'Preparator fizic')),
    data_angajarii          DATE NOT NULL,
    data_expirare_contract  DATE,
    salariu                 NUMERIC(10,2) CHECK (salariu > 0),
    id_echipa               INTEGER REFERENCES echipa(id_echipa) ON DELETE SET NULL,
    CHECK (data_expirare_contract > data_angajarii)
);

CREATE TABLE arbitru (
    id_arbitru     SERIAL PRIMARY KEY,
    nume           VARCHAR(50) NOT NULL,
    prenume        VARCHAR(50) NOT NULL,
    data_nasterii  DATE,
    oras           VARCHAR(50),
    categorie      VARCHAR(20) NOT NULL
                   CHECK (categorie IN ('FIFA', 'Liga 1', 'Liga 2'))
);

CREATE TABLE sponsor (
    id_sponsor  SERIAL PRIMARY KEY,
    denumire    VARCHAR(100) NOT NULL UNIQUE,
    domeniu     VARCHAR(50)  NOT NULL,
    tara        VARCHAR(50)  DEFAULT 'Romania'
);

CREATE TABLE sezon (
    id_sezon    SERIAL PRIMARY KEY,
    denumire    VARCHAR(20) NOT NULL UNIQUE,
    data_start  DATE NOT NULL,
    data_final  DATE NOT NULL,
    CHECK (data_final > data_start)
);

CREATE TABLE etapa (
    id_etapa     SERIAL PRIMARY KEY,
    numar_etapa  INTEGER NOT NULL CHECK (numar_etapa > 0),
    faza         VARCHAR(20) NOT NULL
                 CHECK (faza IN ('Sezon regulat', 'Play-off', 'Play-out')),
    id_sezon     INTEGER NOT NULL REFERENCES sezon(id_sezon) ON DELETE CASCADE,
    UNIQUE (id_sezon, faza, numar_etapa)
);

CREATE TABLE meci (
    id_meci            SERIAL PRIMARY KEY,
    data_ora           TIMESTAMP NOT NULL,
    id_echipa_gazda    INTEGER NOT NULL REFERENCES echipa(id_echipa),
    id_echipa_oaspete  INTEGER NOT NULL REFERENCES echipa(id_echipa),
    goluri_gazda       INTEGER CHECK (goluri_gazda >= 0),
    goluri_oaspete     INTEGER CHECK (goluri_oaspete >= 0),
    spectatori         INTEGER CHECK (spectatori >= 0),
    id_stadion         INTEGER REFERENCES stadion(id_stadion) ON DELETE SET NULL,
    id_etapa           INTEGER NOT NULL REFERENCES etapa(id_etapa) ON DELETE CASCADE,
    CHECK (id_echipa_gazda <> id_echipa_oaspete)
);

CREATE TABLE participare (
    id_meci            INTEGER REFERENCES meci(id_meci) ON DELETE CASCADE,
    id_jucator         INTEGER REFERENCES jucator(id_jucator) ON DELETE CASCADE,
    minute_jucate      INTEGER NOT NULL CHECK (minute_jucate BETWEEN 0 AND 130),
    goluri             INTEGER DEFAULT 0 CHECK (goluri >= 0),
    cartonase_galbene  INTEGER DEFAULT 0 CHECK (cartonase_galbene BETWEEN 0 AND 2),
    cartonas_rosu      BOOLEAN DEFAULT FALSE,
    PRIMARY KEY (id_meci, id_jucator)
);

CREATE TABLE arbitraj (
    id_meci     INTEGER REFERENCES meci(id_meci) ON DELETE CASCADE,
    id_arbitru  INTEGER REFERENCES arbitru(id_arbitru) ON DELETE CASCADE,
    rol         VARCHAR(20) NOT NULL
                CHECK (rol IN ('Central', 'Asistent 1', 'Asistent 2', 'Al 4-lea oficial', 'VAR')),
    PRIMARY KEY (id_meci, id_arbitru),
    UNIQUE (id_meci, rol)
);

CREATE TABLE sponsorizare (
    id_sponsor    INTEGER REFERENCES sponsor(id_sponsor) ON DELETE CASCADE,
    id_echipa     INTEGER REFERENCES echipa(id_echipa) ON DELETE CASCADE,
    suma_anuala   NUMERIC(12,2) NOT NULL CHECK (suma_anuala > 0),
    data_inceput  DATE NOT NULL,
    data_sfarsit  DATE,
    PRIMARY KEY (id_sponsor, id_echipa),
    CHECK (data_sfarsit > data_inceput)
);

INSERT INTO stadion (nume, oras, capacitate, an_inaugurare) VALUES
('Stadionul Ion Oblemenco',            'Craiova',     30983, 2017),
('Arena Nationala',                    'Bucuresti',   55634, 2011),
('Stadionul Dr. Constantin Radulescu', 'Cluj-Napoca', 17408, 1973),
('Cluj Arena',                         'Cluj-Napoca', 30355, 2011),
('Stadionul Rapid-Giulesti',           'Bucuresti',   14047, 2022),
('Stadionul Arcul de Triumf',          'Bucuresti',    8207, 2021),
('Stadionul Viitorul',                 'Ovidiu',       4554, 2015),
('Stadionul Michael Klein',            'Hunedoara',   16500, 1960);

INSERT INTO echipa (nume, oras, an_infiintare, culori, id_stadion) VALUES
('Universitatea Craiova', 'Craiova',     1948, 'alb-albastru', 1),
('FCSB',                  'Bucuresti',   1947, 'rosu-albastru', 2),
('CFR Cluj',              'Cluj-Napoca', 1907, 'alb-visiniu',  3),
('Universitatea Cluj',    'Cluj-Napoca', 1919, 'alb-negru',    4),
('Rapid Bucuresti',       'Bucuresti',   1923, 'alb-visiniu',  5),
('Dinamo Bucuresti',      'Bucuresti',   1948, 'alb-rosu',     6),
('Farul Constanta',       'Constanta',   1949, 'alb-albastru', 7),
('Corvinul Hunedoara',    'Hunedoara',   1921, 'alb-albastru', 8);

INSERT INTO jucator (nume, prenume, data_nasterii, nationalitate, post, numar_tricou, id_echipa) VALUES
-- Universitatea Craiova (1)
('Popescu',     'Laurentiu', '1997-02-18', 'Romania',      'Portar',   21, 1),
('Rus',         'Adrian',    '1996-03-18', 'Romania',      'Fundas',   28, 1),
('Cicaldau',    'Alexandru', '1997-07-08', 'Romania',      'Mijlocas', 20, 1),
('Baiaram',     'Stefan',    '2002-12-31', 'Romania',      'Atacant',  10, 1),
-- FCSB (2)
('Tarnovanu',   'Stefan',    '2000-05-09', 'Romania',      'Portar',   32, 2),
('Ngezana',     'Siyabonga', '1997-07-15', 'Africa de Sud','Fundas',   30, 2),
('Muhar',       'Karlo',     '1996-01-17', 'Croatia',      'Mijlocas', 73, 2),
('Dragus',      'Denis',     '1999-07-06', 'Romania',      'Atacant',  10, 2),
-- CFR Cluj (3)
('Valceanu',    'Octavian',  '1996-05-12', 'Romania',      'Portar',   31, 3),
('Kresic',      'Anton',     '1996-01-29', 'Croatia',      'Fundas',   41, 3),
('Camora',      'Mario',     '1986-11-10', 'Romania',      'Mijlocas', 45, 3),
('Cordea',      'Andrei',    '1999-06-24', 'Romania',      'Atacant',  11, 3),
-- Universitatea Cluj (4)
('Michael',     'Neofytos',  '1993-12-16', 'Cipru',        'Portar',   93, 4),
('Chipciu',     'Alexandru', '1989-05-18', 'Romania',      'Fundas',   27, 4),
('Nistor',      'Dan',       '1988-05-06', 'Romania',      'Mijlocas', 10, 4),
('Aliev',       'Alibek',    '1996-02-20', 'Suedia',       'Atacant',  25, 4),
-- Rapid Bucuresti (5)
('Aioani',      'Marian',    '1999-11-07', 'Romania',      'Portar',   16, 5),
('Manea',       'Cristian',  '1997-08-09', 'Romania',      'Fundas',   23, 5),
('Petrila',     'Claudiu',   '2000-11-07', 'Romania',      'Mijlocas', 10, 5),
('Stojilkovic', 'Filip',     '2000-01-04', 'Elvetia',      'Atacant',   9, 5),
-- Dinamo Bucuresti (6)
('Epassy',      'Devis',     '1993-02-02', 'Camerun',      'Portar',    1, 6),
('Oprut',       'Raul',      '1998-01-04', 'Romania',      'Fundas',   31, 6),
('Cirjan',      'Catalin',   '2002-12-01', 'Romania',      'Mijlocas', 10, 6),
('Armstrong',   'Danny',     '1997-10-11', 'Scotia',       'Atacant',  77, 6),
-- Farul Constanta (7)
('Buzbuchi',    'Alexandru', '1993-10-31', 'Romania',      'Portar',    1, 7),
('Larie',       'Ionut',     '1987-01-16', 'Romania',      'Fundas',   17, 7),
('Vina',        'Ionut',     '1995-02-20', 'Romania',      'Mijlocas',  8, 7),
('Alibec',      'Denis',     '1991-01-05', 'Romania',      'Atacant',   7, 7),
-- Corvinul Hunedoara (8)
('Franculescu', 'Adrian',    '2005-03-14', 'Romania',      'Portar',   12, 8),
('Manolache',   'Antoniu',   '2000-04-22', 'Romania',      'Fundas',   30, 8),
('Neacsa',      'Alexandru', '1992-01-11', 'Romania',      'Mijlocas', 10, 8),
('Deaconu',     'Ronaldo',   '1997-09-05', 'Romania',      'Atacant',  70, 8),
-- Jucatori liberi de contract (fara echipa)
('Vlad',        'Andrei',    '1999-04-15', 'Romania',      'Portar',   NULL, NULL),
('Grigore',     'Ricardo',   '1999-04-07', 'Romania',      'Fundas',   NULL, NULL);

INSERT INTO antrenor (nume, prenume, data_nasterii, nationalitate, email, licenta, rol,
                      data_angajarii, data_expirare_contract, salariu, id_echipa) VALUES
-- Antrenori principali
('Coelho',      'Filipe',     '1980-09-15', 'Portugalia', 'f.coelho@superliga-demo.ro',      'UEFA PRO', 'Principal', '2025-11-10', '2027-06-30', 45000.00, 1),
('Reghecampf',  'Laurentiu',  '1975-09-19', 'Romania',    'l.reghecampf@superliga-demo.ro',  'UEFA PRO', 'Principal', '2026-06-01', '2027-06-30', 40000.00, 2),
('Sumudica',    'Marius',     '1971-03-04', 'Romania',    'm.sumudica@superliga-demo.ro',    'UEFA PRO', 'Principal', '2026-08-14', '2028-06-30', 50000.00, 3),
('Bergodi',     'Cristiano',  '1964-10-14', 'Italia',     'c.bergodi@superliga-demo.ro',     'UEFA PRO', 'Principal', '2025-10-20', '2027-06-30', 35000.00, 4),
('Pancu',       'Daniel',     '1977-08-17', 'Romania',    'd.pancu@superliga-demo.ro',       'UEFA PRO', 'Principal', '2026-05-27', '2028-06-30', 42000.00, 5),
('Campos',      'Nuno',       '1975-02-12', 'Portugalia', 'n.campos@superliga-demo.ro',      'UEFA PRO', 'Principal', '2026-06-11', '2028-06-30', 38000.00, 6),
('Sabau',       'Ovidiu',     '1968-02-12', 'Romania',    'o.sabau@superliga-demo.ro',       'UEFA PRO', 'Principal', '2026-06-05', '2027-06-30', 30000.00, 7),
('Maxim',       'Florin',     '1981-03-02', 'Romania',    'f.maxim@superliga-demo.ro',       'UEFA PRO', 'Principal', '2024-01-10', '2027-06-30', 20000.00, 8),
-- Antrenori secunzi si preparatori fizici
('Dumitru',     'Mihai',      '1984-04-21', 'Romania',    'm.dumitru@superliga-demo.ro',     'UEFA A',   'Secund',           '2025-11-10', '2027-06-30', 12000.00, 1),
('Stan',        'Cosmin',     '1982-11-03', 'Romania',    'c.stan@superliga-demo.ro',        'UEFA A',   'Secund',           '2026-06-01', '2027-06-30', 11000.00, 2),
('Rusu',        'Alin',       '1986-07-19', 'Romania',    NULL,                              'UEFA B',   'Preparator fizic', '2026-08-14', '2028-06-30',  8000.00, 3),
('Nedelcu',     'Ovidiu',     '1979-01-30', 'Romania',    'o.nedelcu@superliga-demo.ro',     'UEFA A',   'Secund',           '2023-07-01', '2026-06-30',  9000.00, 5);

INSERT INTO arbitru (nume, prenume, data_nasterii, oras, categorie) VALUES
('Kovacs',     'Istvan',    '1984-09-16', 'Carei',       'FIFA'),
('Petrescu',   'Radu',      '1982-03-06', 'Bucuresti',   'FIFA'),
('Fesnic',     'Horatiu',   '1989-02-14', 'Cluj-Napoca', 'FIFA'),
('Chivulete',  'Andrei',    '1989-07-02', 'Bucuresti',   'FIFA'),
('Birsan',     'Marcel',    '1987-05-25', 'Brasov',      'FIFA'),
('Coltescu',   'Sebastian', '1977-10-10', 'Craiova',     'Liga 1'),
('Artene',     'Ovidiu',    '1986-01-19', 'Vaslui',      'FIFA'),
('Marinescu',  'Vasile',    '1985-08-12', 'Bucuresti',   'FIFA'),
('Kovacs',     'Szabolcs',  '1989-03-10', 'Carei',       'FIFA'),
('Gaman',      'George',    '1985-05-27', 'Craiova',     'Liga 1');

INSERT INTO sponsor (denumire, domeniu, tara) VALUES
('Superbet',               'Pariuri',     'Romania'),
('Betano',                 'Pariuri',     'Grecia'),
('Don.ro',                 'Pariuri',     'Romania'),
('Napoleon Games',         'Pariuri',     'Belgia'),
('MrBit',                  'Pariuri',     'Romania'),
('Nova Power & Gas',       'Energie',     'Romania'),
('Murfatlar',              'Vinuri',      'Romania'),
('VBET',                   'Pariuri',     'Armenia'),
('Oscar',                  'Carburanti',  'Romania'),
('MG',                     'Auto',        'China'),
('Mobexpert',              'Mobila',      'Romania'),
('DSC Dragon Star Curier', 'Curierat',    'Romania'),
('Irum',                   'Utilaje',     'Romania'),
('HILS',                   'Imobiliare',  'Romania'),
('Auchan',                 'Retail',      'Franta');

-- UPDATE: data reala a numirii lui Reghecampf la FCSB (24 septembrie 2026)
UPDATE antrenor SET data_angajarii = '2026-09-24' WHERE nume = 'Reghecampf';

-- MODIFICARE STRUCTURA: producatorul echipamentului
CREATE TABLE producator (
    id_producator  SERIAL PRIMARY KEY,
    denumire       VARCHAR(50) NOT NULL UNIQUE,
    tara           VARCHAR(50) NOT NULL
);

-- ALTER TABLE adauga o coloana noua intr-un tabel existent
ALTER TABLE echipa
    ADD COLUMN id_producator INTEGER REFERENCES producator(id_producator) ON DELETE SET NULL;

INSERT INTO producator (denumire, tara) VALUES
('Puma',    'Germania'),
('Nike',    'SUA'),
('Adidas',  'Germania'),
('Kappa',   'Italia'),
('Joma',    'Spania');

UPDATE echipa SET id_producator = 1 WHERE id_echipa IN (1, 6);     -- Puma: Craiova, Dinamo
UPDATE echipa SET id_producator = 2 WHERE id_echipa IN (2, 3, 7);  -- Nike: FCSB, CFR Cluj, Farul
UPDATE echipa SET id_producator = 3 WHERE id_echipa = 4;           -- Adidas: Universitatea Cluj
UPDATE echipa SET id_producator = 4 WHERE id_echipa = 5;           -- Kappa: Rapid
UPDATE echipa SET id_producator = 3 WHERE id_echipa = 8;           -- Adidas: Corvinul Hunedoara

INSERT INTO sezon (denumire, data_start, data_final) VALUES
('2022-2023', '2022-07-15', '2023-06-04'),
('2023-2024', '2023-07-14', '2024-05-26'),
('2024-2025', '2024-07-12', '2025-05-25'),
('2025-2026', '2025-07-11', '2026-05-24'),
('2026-2027', '2026-07-17', '2027-05-30');

-- ETAPE (doar etapele in care s-au jucat meciurile noastre)
INSERT INTO etapa (numar_etapa, faza, id_sezon) VALUES
-- Sezonul 2025-2026 (id_sezon = 4)
( 3, 'Sezon regulat', 4),   -- id 1
( 4, 'Sezon regulat', 4),   -- id 2
( 6, 'Sezon regulat', 4),   -- id 3
( 8, 'Sezon regulat', 4),   -- id 4
( 9, 'Sezon regulat', 4),   -- id 5
(11, 'Sezon regulat', 4),   -- id 6
(12, 'Sezon regulat', 4),   -- id 7
(15, 'Sezon regulat', 4),   -- id 8
(27, 'Sezon regulat', 4),   -- id 9
( 5, 'Play-off',      4),   -- id 10
( 9, 'Play-off',      4),   -- id 11
-- Sezonul 2026-2027 (id_sezon = 5)
( 1, 'Sezon regulat', 5),   -- id 12
( 2, 'Sezon regulat', 5),   -- id 13
( 3, 'Sezon regulat', 5),   -- id 14
( 5, 'Sezon regulat', 5),   -- id 15
( 6, 'Sezon regulat', 5),   -- id 16
( 7, 'Sezon regulat', 5),   -- id 17
( 8, 'Sezon regulat', 5),   -- id 18
(10, 'Sezon regulat', 5),   -- id 19
(13, 'Sezon regulat', 5);   -- id 20

-- MECIURI (rezultate si numar de spectatori reale)
-- echipe: 1 Craiova, 2 FCSB, 3 CFR, 4 U Cluj, 5 Rapid, 6 Dinamo, 7 Farul, 8 Corvinul
INSERT INTO meci (data_ora, id_echipa_gazda, id_echipa_oaspete, goluri_gazda, goluri_oaspete, spectatori, id_stadion, id_etapa) VALUES
-- Sezonul 2025-2026
('2025-07-28 20:00', 1, 4, 2, 1, 10302, 1,  1),   -- Craiova - U Cluj
('2025-08-02 21:00', 6, 2, 4, 3, 23215, 2,  2),   -- Dinamo - FCSB
('2025-08-03 20:30', 3, 1, 2, 3, 3633,  3,  2),   -- CFR - Craiova
('2025-08-17 21:00', 5, 2, 2, 2, 26871, 2,  3),   -- Rapid - FCSB (jucat pe Arena Nationala)
('2025-08-31 20:30', 3, 2, 2, 2, 10945, 3,  4),   -- CFR - FCSB
('2025-09-14 20:30', 1, 7, 2, 0, 16765, 1,  5),   -- Craiova - Farul
('2025-09-26 21:00', 1, 6, 2, 2, 22440, 1,  6),   -- Craiova - Dinamo
('2025-10-05 20:30', 2, 1, 1, 0, 5187,  2,  7),   -- FCSB - Craiova
('2025-11-02 20:30', 1, 5, 2, 2, 18574, 1,  8),   -- Craiova - Rapid
('2026-02-15 20:00', 1, 2, 1, 0, 19354, 1,  9),   -- Craiova - FCSB
('2026-04-19 20:30', 1, 5, 1, 0, 23234, 1, 10),   -- Craiova - Rapid (play-off)
('2026-05-17 20:30', 1, 4, 5, 0, 27810, 1, 11),   -- Craiova - U Cluj (play-off)
-- Sezonul 2026-2027
('2026-07-19 18:00', 4, 7, 2, 1, 4118,  4, 12),   -- U Cluj - Farul
('2026-07-25 21:00', 6, 1, 5, 1, 7128,  6, 13),   -- Dinamo - Craiova
('2026-08-03 21:30', 2, 7, 2, 2, 4694,  2, 14),   -- FCSB - Farul
('2026-08-15 21:00', 5, 6, 0, 1, 13154, 5, 15),   -- Rapid - Dinamo
('2026-08-22 20:30', 6, 4, 2, 1, 7500,  6, 16),   -- Dinamo - U Cluj
('2026-08-29 17:00', 8, 6, 1, 1, 6521,  NULL, 17),-- Corvinul - Dinamo (jucat la Arad)
('2026-09-07 20:00', 1, 4, 4, 0, 14106, 1, 18),   -- Craiova - U Cluj
('2026-09-19 20:30', 1, 2, 5, 0, 27696, 1, 19),   -- Craiova - FCSB
('2026-10-23 18:00', 8, 4, 0, 3, 5300,  NULL, 20),-- Corvinul - U Cluj (jucat la Petrosani)
('2026-10-24 20:30', 2, 5, 4, 1, 38353, 2, 20);   -- FCSB - Rapid

-- SPONSORIZARE
-- sponsori: 1 Superbet, 2 Betano, 3 Don.ro, 4 Napoleon Games, 5 MrBit, 6 Nova, 7 Murfatlar,
--           8 VBET, 9 Oscar, 10 MG, 11 Mobexpert, 12 DSC, 13 Irum, 14 HILS, 15 Auchan
INSERT INTO sponsorizare (id_sponsor, id_echipa, suma_anuala, data_inceput, data_sfarsit) VALUES
( 1, 1, 1000000, '2025-07-01', NULL),           -- Superbet - Craiova
( 9, 1,  300000, '2024-07-01', NULL),           -- Oscar - Craiova
( 2, 2, 1500000, '2022-07-01', NULL),           -- Betano - FCSB
(10, 2,  400000, '2025-07-01', NULL),           -- MG - FCSB
( 3, 3, 1200000, '2025-07-01', NULL),           -- Don.ro - CFR Cluj
(12, 3,  200000, '2024-07-01', NULL),           -- DSC - CFR Cluj
( 5, 4,  800000, '2026-07-01', NULL),           -- MrBit - U Cluj
( 6, 4,  300000, '2026-07-01', NULL),           -- Nova Power & Gas - U Cluj
(13, 4,  150000, '2023-07-01', NULL),           -- Irum - U Cluj
( 1, 4,  600000, '2020-07-01', '2026-06-30'),   -- Superbet - U Cluj (incheiat)
( 4, 5, 1000000, '2026-07-01', NULL),           -- Napoleon Games - Rapid
(11, 5,  250000, '2024-07-01', NULL),           -- Mobexpert - Rapid
( 1, 5,  900000, '2017-10-01', '2026-06-30'),   -- Superbet - Rapid (incheiat)
( 1, 6,  800000, '2024-07-01', NULL),           -- Superbet - Dinamo
(14, 6,  200000, '2025-07-01', NULL),           -- HILS - Dinamo
( 7, 7,  150000, '2025-07-01', NULL),           -- Murfatlar - Farul
(15, 7,  200000, '2025-07-01', NULL),           -- Auchan - Farul
( 1, 7,  500000, '2023-07-01', '2026-06-30'),   -- Superbet - Farul (incheiat)
( 8, 8,  300000, '2026-07-01', NULL);           -- VBET - Corvinul

-- ARBITRAJ (3 oficiali pe meci: central, asistent, VAR)
-- arbitri: 1 Kovacs I., 2 Petrescu, 3 Fesnic, 4 Chivulete, 5 Birsan, 6 Coltescu,
--          7 Artene, 8 Marinescu, 9 Kovacs Sz., 10 Gaman
INSERT INTO arbitraj (id_meci, id_arbitru, rol) VALUES
( 1,  5, 'Central'),    ( 1,  7, 'Asistent 1'),    ( 1,  2, 'VAR'),
( 2,  3, 'Central'),    ( 2,  8, 'Asistent 1'),    ( 2,  4, 'VAR'),
( 3,  4, 'Central'),    ( 3,  7, 'Asistent 1'),    ( 3,  1, 'VAR'),
( 4,  1, 'Central'),    ( 4,  8, 'Asistent 1'),    ( 4,  6, 'VAR'),
( 5,  6, 'Central'),    ( 5,  7, 'Asistent 1'),    ( 5,  3, 'VAR'),
( 6,  5, 'Central'),    ( 6,  8, 'Asistent 1'),    ( 6,  9, 'VAR'),
( 7,  2, 'Central'),    ( 7,  7, 'Asistent 1'),    ( 7,  4, 'VAR'),
( 8,  4, 'Central'),    ( 8,  8, 'Asistent 1'),    ( 8,  5, 'VAR'),
( 9,  9, 'Central'),    ( 9,  7, 'Asistent 1'),    ( 9,  2, 'VAR'),
(10,  1, 'Central'),    (10,  8, 'Asistent 1'),    (10,  4, 'VAR'),
(11,  9, 'Central'),    (11,  7, 'Asistent 1'),    (11,  3, 'VAR'),
(12,  5, 'Central'),    (12,  8, 'Asistent 1'),    (12,  1, 'VAR'),
(13,  2, 'Central'),    (13,  7, 'Asistent 1'),    (13,  6, 'VAR'),
(14,  2, 'Central'),    (14,  8, 'Asistent 1'),    (14,  4, 'VAR'),
(15,  4, 'Central'),    (15,  7, 'Asistent 1'),    (15,  9, 'VAR'),
(16,  6, 'Central'),    (16,  8, 'Asistent 1'),    (16,  2, 'VAR'),
(17,  1, 'Central'),    (17,  7, 'Asistent 1'),    (17, 10, 'VAR'),
(18,  9, 'Central'),    (18,  8, 'Asistent 1'),    (18,  5, 'VAR'),
(19,  2, 'Central'),    (19,  7, 'Asistent 1'),    (19,  1, 'VAR'),
(20,  3, 'Central'),    (20,  8, 'Asistent 1'),    (20,  4, 'VAR'),
(21, 10, 'Central'),    (21,  7, 'Asistent 1'),    (21,  6, 'VAR'),
(22,  3, 'Central'),    (22,  8, 'Asistent 1'),    (22,  2, 'VAR');

-- PARTICIPARE (doar meciurile din sezonul 2026-2027)
-- Suma golurilor fiecarei echipe = scorul meciului.
INSERT INTO participare (id_meci, id_jucator, minute_jucate, goluri, cartonase_galbene, cartonas_rosu) VALUES
-- meci 13
(13, 13,  90, 0, 0, FALSE),    -- Michael
(13, 14,  90, 0, 1, FALSE),    -- Chipciu
(13, 15,  78, 1, 0, FALSE),    -- Nistor
(13, 16,  90, 1, 0, FALSE),    -- Aliev
(13, 25,  90, 0, 0, FALSE),    -- Buzbuchi
(13, 26,  90, 0, 1, FALSE),    -- Larie
(13, 27,  70, 0, 0, FALSE),    -- Vina
(13, 28,  90, 1, 0, FALSE),    -- Alibec
-- meci 14
(14, 21,  90, 0, 0, FALSE),    -- Epassy
(14, 22,  90, 1, 1, FALSE),    -- Oprut
(14, 23,  90, 2, 0, FALSE),    -- Cirjan
(14, 24,  80, 2, 0, FALSE),    -- Armstrong
(14,  1,  90, 0, 0, FALSE),    -- Popescu
(14,  2,  90, 0, 1, FALSE),    -- Rus
(14,  3,  75, 0, 0, FALSE),    -- Cicaldau
(14,  4,  90, 1, 0, FALSE),    -- Baiaram
-- meci 15
(15,  5,  90, 0, 0, FALSE),    -- Tarnovanu
(15,  6,  90, 0, 1, FALSE),    -- Ngezana
(15,  7,  90, 1, 0, FALSE),    -- Muhar
(15,  8,  85, 1, 0, FALSE),    -- Dragus
(15, 25,  90, 0, 0, FALSE),    -- Buzbuchi
(15, 26,  90, 0, 1, FALSE),    -- Larie
(15, 27,  90, 1, 1, FALSE),    -- Vina
(15, 28,  72, 1, 0, FALSE),    -- Alibec
-- meci 16
(16, 17,  90, 0, 0, FALSE),    -- Aioani
(16, 18,  90, 0, 1, FALSE),    -- Manea
(16, 19,  90, 0, 1, FALSE),    -- Petrila
(16, 20,  70, 0, 0, FALSE),    -- Stojilkovic
(16, 21,  90, 0, 0, FALSE),    -- Epassy
(16, 22,  90, 0, 1, FALSE),    -- Oprut
(16, 23,  90, 0, 0, FALSE),    -- Cirjan
(16, 24,  88, 1, 0, FALSE),    -- Armstrong
-- meci 17
(17, 21,  90, 0, 0, FALSE),    -- Epassy
(17, 22,  90, 0, 0, FALSE),    -- Oprut
(17, 23,  82, 1, 0, FALSE),    -- Cirjan
(17, 24,  90, 1, 0, FALSE),    -- Armstrong
(17, 13,  90, 0, 0, FALSE),    -- Michael
(17, 14,  90, 0, 1, FALSE),    -- Chipciu
(17, 15,  65, 0, 0, FALSE),    -- Nistor
(17, 16,  90, 1, 0, FALSE),    -- Aliev
-- meci 18
(18, 29,  90, 0, 0, FALSE),    -- Franculescu
(18, 30,  90, 0, 1, FALSE),    -- Manolache
(18, 31,  90, 0, 1, FALSE),    -- Neacsa
(18, 32,  77, 1, 0, FALSE),    -- Deaconu
(18, 21,  90, 0, 0, FALSE),    -- Epassy
(18, 22,  90, 0, 0, FALSE),    -- Oprut
(18, 23,  90, 0, 1, FALSE),    -- Cirjan
(18, 24,  90, 1, 0, FALSE),    -- Armstrong
-- meci 19
(19,  1,  90, 0, 0, FALSE),    -- Popescu
(19,  2,  90, 1, 0, FALSE),    -- Rus
(19,  3,  90, 1, 0, FALSE),    -- Cicaldau
(19,  4,  80, 2, 0, FALSE),    -- Baiaram
(19, 13,  90, 0, 0, FALSE),    -- Michael
(19, 14,  90, 0, 1, FALSE),    -- Chipciu
(19, 15,  90, 0, 1, FALSE),    -- Nistor
(19, 16,  70, 0, 0, FALSE),    -- Aliev
-- meci 20
(20,  1,  90, 0, 0, FALSE),    -- Popescu
(20,  2,  90, 1, 0, FALSE),    -- Rus
(20,  3,  85, 2, 0, FALSE),    -- Cicaldau
(20,  4,  90, 2, 0, FALSE),    -- Baiaram
(20,  5,  90, 0, 0, FALSE),    -- Tarnovanu
(20,  6,  60, 0, 0, TRUE),    -- Ngezana
(20,  7,  90, 0, 1, FALSE),    -- Muhar
(20,  8,  60, 0, 0, FALSE),    -- Dragus
-- meci 21
(21, 29,  90, 0, 0, FALSE),    -- Franculescu
(21, 30,  60, 0, 2, TRUE),    -- Manolache
(21, 31,  68, 0, 0, FALSE),    -- Neacsa
(21, 32,  90, 0, 0, FALSE),    -- Deaconu
(21, 13,  90, 0, 0, FALSE),    -- Michael
(21, 14,  90, 1, 0, FALSE),    -- Chipciu
(21, 15,  90, 0, 0, FALSE),    -- Nistor
(21, 16,  84, 2, 0, FALSE),    -- Aliev
-- meci 22
(22,  5,  90, 0, 0, FALSE),    -- Tarnovanu
(22,  6,  90, 1, 0, FALSE),    -- Ngezana
(22,  7,  90, 1, 0, FALSE),    -- Muhar
(22,  8,  82, 2, 0, FALSE),    -- Dragus
(22, 17,  90, 0, 1, FALSE),    -- Aioani
(22, 18,  90, 0, 1, FALSE),    -- Manea
(22, 19,  70, 0, 0, FALSE),    -- Petrila
(22, 20,  90, 1, 0, FALSE);    -- Stojilkovic

-- INTEROGARE: clasamentul marcatorilor (JOIN + SUM + GROUP BY + HAVING)
SELECT j.nume || ' ' || j.prenume AS jucator,
       e.nume AS echipa,
       SUM(p.goluri) AS goluri
FROM participare p
JOIN jucator j ON p.id_jucator = j.id_jucator
JOIN echipa e ON j.id_echipa = e.id_echipa
GROUP BY j.id_jucator, j.nume, j.prenume, e.nume
HAVING SUM(p.goluri) > 0
ORDER BY goluri DESC, jucator;

-- ACTUALIZARI SI STERGERI (cerinta 3)

-- UPDATE cu subinterogare (1): prima de performanta de 10% pentru antrenorii
-- echipei care a obtinut cea mai mare victorie (cea mai mare diferenta de goluri).
-- Subinterogarea gaseste singura echipa: Universitatea Craiova (5-0 cu FCSB).
UPDATE antrenor
SET salariu = salariu * 1.10
WHERE id_echipa = (SELECT id_echipa_gazda
                   FROM meci
                   ORDER BY goluri_gazda - goluri_oaspete DESC
                   LIMIT 1);

-- UPDATE cu functii pe date: clauza de fidelitate - contractele ACTIVE
-- semnate de cel putin 3 ani se indexeaza cu 10%
-- (Betano - FCSB si Irum - U Cluj)
UPDATE sponsorizare
SET suma_anuala = suma_anuala * 1.10
WHERE data_sfarsit IS NULL
  AND data_inceput <= CURRENT_DATE - INTERVAL '3 years';

-- Scenariu de test: o echipa noua, cu un jucator si un sponsor
INSERT INTO echipa (nume, oras, an_infiintare, id_stadion)
VALUES ('Echipa Test', 'Iasi', 2026, NULL);

INSERT INTO jucator (nume, prenume, data_nasterii, post, numar_tricou, id_echipa)
VALUES ('Testescu', 'Ion', '2000-01-01', 'Atacant', 9,
        (SELECT id_echipa FROM echipa WHERE nume = 'Echipa Test'));

INSERT INTO sponsor (denumire, domeniu, tara) VALUES ('Sponsor Test', 'Test', 'Romania');

INSERT INTO sponsorizare (id_sponsor, id_echipa, suma_anuala, data_inceput)
VALUES ((SELECT id_sponsor FROM sponsor WHERE denumire = 'Sponsor Test'),
        (SELECT id_echipa FROM echipa WHERE nume = 'Echipa Test'),
        10000, '2026-11-01');

-- DELETE cu actiuni referentiale: stergem echipa de test
--   jucator.id_echipa  -> ON DELETE SET NULL : Testescu ramane, dar fara echipa
--   sponsorizare       -> ON DELETE CASCADE  : contractul echipei se sterge automat
DELETE FROM echipa WHERE nume = 'Echipa Test';

-- Verificare efect: Testescu are acum id_echipa NULL (SET NULL),
-- iar contractul echipei de test a disparut (CASCADE)
SELECT nume, prenume, id_echipa FROM jucator WHERE nume = 'Testescu';
SELECT COUNT(*) AS contracte_sponsor_test FROM sponsorizare WHERE id_sponsor = (SELECT id_sponsor FROM sponsor WHERE denumire = 'Sponsor Test');

-- DELETE cu subinterogare (2): stergem sponsorii care nu mai au niciun contract
DELETE FROM sponsor
WHERE id_sponsor NOT IN (SELECT id_sponsor FROM sponsorizare);

-- DELETE cu subinterogare (3): stergem jucatorul adaugat cel mai recent,
-- adica jucatorul de test (id-urile SERIAL cresc, deci are id-ul maxim)
DELETE FROM jucator
WHERE id_jucator = (SELECT MAX(id_jucator) FROM jucator);

-- INTEROGARE: contractele de sponsorizare, cu numele firmelor si echipelor
SELECT e.nume AS echipa,
       s.denumire AS sponsor,
       sp.suma_anuala,
       sp.data_inceput,
       sp.data_sfarsit,
       CASE WHEN sp.data_sfarsit IS NULL OR sp.data_sfarsit >= CURRENT_DATE
            THEN 'Activ' ELSE 'Incheiat' END AS stare
FROM sponsorizare sp
JOIN sponsor s ON sp.id_sponsor = s.id_sponsor
JOIN echipa e ON sp.id_echipa = e.id_echipa
ORDER BY e.nume, stare, sp.suma_anuala DESC;

-- NORMALIZARE (cerinta 4) - FN1
-- Atributul culori din ECHIPA era multivaloare ('alb-albastru' =
-- doua culori in aceeasi celula), deci incalca FN1 (valori atomice).
-- Solutie: tabel separat, cu un rand pentru fiecare culoare.
CREATE TABLE culoare_echipa (
    id_echipa  INTEGER REFERENCES echipa(id_echipa) ON DELETE CASCADE,
    culoare    VARCHAR(30) NOT NULL,
    PRIMARY KEY (id_echipa, culoare)
);

INSERT INTO culoare_echipa (id_echipa, culoare) VALUES
(1, 'alb'), (1, 'albastru'),     -- Universitatea Craiova
(2, 'rosu'), (2, 'albastru'),    -- FCSB
(3, 'alb'), (3, 'visiniu'),      -- CFR Cluj
(4, 'alb'), (4, 'negru'),        -- Universitatea Cluj
(5, 'alb'), (5, 'visiniu'),      -- Rapid Bucuresti
(6, 'alb'), (6, 'rosu'),         -- Dinamo Bucuresti
(7, 'alb'), (7, 'albastru'),     -- Farul Constanta
(8, 'alb'), (8, 'albastru');     -- Corvinul Hunedoara

-- coloana veche nu mai este necesara
ALTER TABLE echipa DROP COLUMN culori;

-- Verificare: echipele care au culoarea alb (cautare exacta, fara LIKE)
SELECT e.nume
FROM echipa e
JOIN culoare_echipa c ON e.id_echipa = c.id_echipa
WHERE c.culoare = 'alb';

-- INTEROGARI (cerinta 5)

-- 5.1 Clasamentul echipelor in sezonul 2026-2027
SELECT e.nume AS echipa,
       COUNT(r.id_meci) AS meciuri,
       SUM(CASE WHEN r.gm > r.gp THEN 1 ELSE 0 END) AS victorii,
       SUM(CASE WHEN r.gm = r.gp THEN 1 ELSE 0 END) AS egaluri,
       SUM(CASE WHEN r.gm < r.gp THEN 1 ELSE 0 END) AS infrangeri,
       COALESCE(SUM(r.gm), 0) || '-' || COALESCE(SUM(r.gp), 0) AS goluri,
       SUM(CASE WHEN r.gm > r.gp THEN 3 WHEN r.gm = r.gp THEN 1 ELSE 0 END) AS puncte
FROM echipa e
LEFT JOIN (
    SELECT m.id_meci, m.id_echipa_gazda AS id_echipa, m.goluri_gazda AS gm, m.goluri_oaspete AS gp
    FROM meci m JOIN etapa et ON m.id_etapa = et.id_etapa
    WHERE et.id_sezon = 5
    UNION ALL
    SELECT m.id_meci, m.id_echipa_oaspete, m.goluri_oaspete, m.goluri_gazda
    FROM meci m JOIN etapa et ON m.id_etapa = et.id_etapa
    WHERE et.id_sezon = 5
) r ON e.id_echipa = r.id_echipa
GROUP BY e.id_echipa, e.nume
ORDER BY puncte DESC, COALESCE(SUM(r.gm) - SUM(r.gp), 0) DESC;

-- 5.2 Varsta si categoria fiecarui jucator
SELECT CONCAT(UPPER(j.nume), ' ', j.prenume) AS jucator,
       COALESCE(e.nume, 'Liber de contract') AS echipa,
       j.post,
       j.data_nasterii,
       EXTRACT(YEAR FROM AGE(CURRENT_DATE, j.data_nasterii)) AS varsta,
       CASE
           WHEN AGE(CURRENT_DATE, j.data_nasterii) < INTERVAL '23 years' THEN 'Tanar'
           WHEN AGE(CURRENT_DATE, j.data_nasterii) < INTERVAL '30 years' THEN 'Matur'
           ELSE 'Experimentat'
       END AS categorie
FROM jucator j
LEFT JOIN echipa e ON j.id_echipa = e.id_echipa
ORDER BY varsta, jucator;

-- 5.3 Jucatorii care au jucat in meciuri conduse la centru de un arbitru Liga 1
-- (subinterogare necorelata cu IN, 3 tabele in subinterogare)
SELECT j.nume || ' ' || j.prenume AS jucator,
       e.nume AS echipa
FROM jucator j
JOIN echipa e ON j.id_echipa = e.id_echipa
WHERE j.id_jucator IN (SELECT p.id_jucator
                       FROM participare p
                       JOIN arbitraj a ON p.id_meci = a.id_meci
                       JOIN arbitru ar ON a.id_arbitru = ar.id_arbitru
                       WHERE a.rol = 'Central'
                         AND ar.categorie = 'Liga 1')
ORDER BY echipa, jucator;



-- 5.4 Arbitrii care au condus cel putin 3 meciuri ca arbitru central
SELECT ar.nume || ' ' || ar.prenume AS arbitru,
       ar.categorie,
       COUNT(*) AS meciuri_central,
       MIN(m.data_ora)::date AS primul_meci,
       MAX(m.data_ora)::date AS ultimul_meci
FROM arbitru ar
JOIN arbitraj a ON ar.id_arbitru = a.id_arbitru
JOIN meci m ON a.id_meci = m.id_meci
WHERE a.rol = 'Central'
GROUP BY ar.id_arbitru, ar.nume, ar.prenume, ar.categorie
HAVING COUNT(*) >= 3
ORDER BY meciuri_central DESC, arbitru;

-- 5.5 Media spectatorilor pe fiecare stadion si gradul de ocupare
SELECT s.nume AS stadion,
       s.oras,
       s.capacitate,
       COUNT(m.id_meci) AS meciuri,
       ROUND(AVG(m.spectatori)) AS medie_spectatori,
       MAX(m.spectatori) AS record_spectatori,
       ROUND(AVG(m.spectatori) * 100.0 / s.capacitate, 1) AS grad_ocupare_procente
FROM stadion s
LEFT JOIN meci m ON s.id_stadion = m.id_stadion
GROUP BY s.id_stadion, s.nume, s.oras, s.capacitate
ORDER BY medie_spectatori DESC NULLS LAST;

-- 5.6 Echipele care au cel putin un contract activ cu o firma de pariuri
-- (subinterogare CORELATA cu EXISTS, 3 tabele: echipa, sponsorizare, sponsor)
SELECT e.nume AS echipa, e.oras
FROM echipa e
WHERE EXISTS (SELECT 1
              FROM sponsorizare sp
              JOIN sponsor s ON sp.id_sponsor = s.id_sponsor
              WHERE sp.id_echipa = e.id_echipa
                AND s.domeniu = 'Pariuri'
                AND sp.data_sfarsit IS NULL)
ORDER BY e.nume;

-- 5.7 Jucatorii care joaca in medie mai multe minute pe meci decat media echipei lor
-- (subinterogare CORELATA in HAVING, GROUP BY, 3 tabele: jucator, echipa, participare)
SELECT j.nume || ' ' || j.prenume AS jucator,
       e.nume AS echipa,
       ROUND(AVG(p.minute_jucate)) AS medie_minute_jucator
FROM jucator j
JOIN echipa e ON j.id_echipa = e.id_echipa
JOIN participare p ON p.id_jucator = j.id_jucator
GROUP BY j.id_jucator, j.nume, j.prenume, e.id_echipa, e.nume
HAVING AVG(p.minute_jucate) > (SELECT AVG(p2.minute_jucate)
                               FROM participare p2
                               JOIN jucator j2 ON p2.id_jucator = j2.id_jucator
                               WHERE j2.id_echipa = e.id_echipa)
ORDER BY echipa, medie_minute_jucator DESC;

-- 5.8 Arbitrii care au condus (in orice rol) meciuri ale Universitatii Craiova
-- (subinterogare NECORELATA cu IN, 3 tabele in subinterogare: arbitraj, meci, echipa)
SELECT ar.nume || ' ' || ar.prenume AS arbitru,
       ar.categorie
FROM arbitru ar
WHERE ar.id_arbitru IN (SELECT a.id_arbitru
                        FROM arbitraj a
                        JOIN meci m ON a.id_meci = m.id_meci
                        JOIN echipa e ON e.id_echipa IN (m.id_echipa_gazda, m.id_echipa_oaspete)
                        WHERE e.nume = 'Universitatea Craiova')
ORDER BY arbitru;

-- VEDERI (cerinta 5e)

-- V1. Detaliile fiecarui meci: sezon, etapa, echipe, scor, stadion, spectatori
-- (vedere cu JOIN pe 6 tabele; se poate folosi ca un tabel obisnuit)
CREATE VIEW v_detalii_meciuri AS
SELECT m.id_meci,
       sz.denumire AS sezon,
       et.faza,
       et.numar_etapa,
       m.data_ora,
       g.nume AS gazda,
       m.goluri_gazda || '-' || m.goluri_oaspete AS scor,
       o.nume AS oaspete,
       COALESCE(s.nume, 'necunoscut') AS stadion,
       m.spectatori
FROM meci m
JOIN echipa g ON m.id_echipa_gazda = g.id_echipa
JOIN echipa o ON m.id_echipa_oaspete = o.id_echipa
JOIN etapa et ON m.id_etapa = et.id_etapa
JOIN sezon sz ON et.id_sezon = sz.id_sezon
LEFT JOIN stadion s ON m.id_stadion = s.id_stadion;

-- V2. Clasamentul echipelor in sezonul 2026-2027 (interogarea 5.1 salvata ca vedere)
CREATE VIEW v_clasament_2026_2027 AS
SELECT e.nume AS echipa,
       COUNT(r.id_meci) AS meciuri,
       SUM(CASE WHEN r.gm > r.gp THEN 1 ELSE 0 END) AS victorii,
       SUM(CASE WHEN r.gm = r.gp THEN 1 ELSE 0 END) AS egaluri,
       SUM(CASE WHEN r.gm < r.gp THEN 1 ELSE 0 END) AS infrangeri,
       COALESCE(SUM(r.gm), 0) AS goluri_marcate,
       COALESCE(SUM(r.gp), 0) AS goluri_primite,
       SUM(CASE WHEN r.gm > r.gp THEN 3 WHEN r.gm = r.gp THEN 1 ELSE 0 END) AS puncte
FROM echipa e
LEFT JOIN (
    SELECT m.id_meci, m.id_echipa_gazda AS id_echipa, m.goluri_gazda AS gm, m.goluri_oaspete AS gp
    FROM meci m JOIN etapa et ON m.id_etapa = et.id_etapa
    WHERE et.id_sezon = 5
    UNION ALL
    SELECT m.id_meci, m.id_echipa_oaspete, m.goluri_oaspete, m.goluri_gazda
    FROM meci m JOIN etapa et ON m.id_etapa = et.id_etapa
    WHERE et.id_sezon = 5
) r ON e.id_echipa = r.id_echipa
GROUP BY e.id_echipa, e.nume;

-- V3. Atacantii (vedere SIMPLA, pe un singur tabel -> permite INSERT/UPDATE/DELETE)
-- WITH CHECK OPTION: prin vedere se pot introduce/modifica doar randuri care raman atacanti
CREATE VIEW v_atacanti AS
SELECT id_jucator, nume, prenume, data_nasterii, post, numar_tricou, id_echipa
FROM jucator
WHERE post = 'Atacant'
WITH CHECK OPTION;

-- Folosirea vederilor (ca pe niste tabele)
SELECT * FROM v_detalii_meciuri WHERE sezon = '2026-2027' ORDER BY data_ora;
SELECT * FROM v_clasament_2026_2027 ORDER BY puncte DESC, goluri_marcate - goluri_primite DESC;
SELECT * FROM v_atacanti ORDER BY nume;

-- Operatie LMD PERMISA pe vederea v_atacanti:
-- vederea e simpla (un singur tabel, fara GROUP BY, DISTINCT, functii de agregare),
-- deci PostgreSQL transmite automat INSERT-ul catre tabelul jucator
INSERT INTO v_atacanti (nume, prenume, data_nasterii, post, numar_tricou, id_echipa)
VALUES ('Testescu', 'Vlad', '2004-04-04', 'Atacant', 77, 1);
SELECT * FROM jucator WHERE nume = 'Testescu';      -- randul a ajuns in tabelul jucator
DELETE FROM v_atacanti WHERE nume = 'Testescu';     -- stergere tot prin vedere

-- Operatii LMD NEPERMISE (lasate comentate, ca scriptul sa ruleze fara erori):
-- 1) INSERT prin v_atacanti al unui jucator care nu e atacant:
--    INSERT INTO v_atacanti (nume, prenume, data_nasterii, post, numar_tricou, id_echipa)
--    VALUES ('Testescu', 'Vlad', '2004-04-04', 'Portar', 77, 1);
--    EROARE: new row violates check option for view "v_atacanti"
--    Motiv: WITH CHECK OPTION nu permite randuri care nu respecta conditia post = 'Atacant'.
-- 2) UPDATE pe vederea clasamentului:
--    UPDATE v_clasament_2026_2027 SET puncte = 20 WHERE echipa = 'FCSB';
--    EROARE: cannot update view "v_clasament_2026_2027"
--    Motiv: vederea contine GROUP BY, functii de agregare (SUM, COUNT) si UNION ALL;
--    punctele sunt calculate, nu exista o coloana "puncte" in vreun tabel care sa fie modificata.

-- INDEXARE (cerinta 6)
-- Interogarea optimizata: meciurile jucate ACASA de o echipa DUPA o anumita data
-- (2 criterii de cautare: id_echipa_gazda si data_ora)

-- Pas 1: planul de executie FARA index
EXPLAIN ANALYZE
SELECT * FROM meci
WHERE id_echipa_gazda = 1 AND data_ora >= '2026-01-01';

-- Pas 2: index compus pe cele 2 coloane folosite in WHERE
CREATE INDEX idx_meci_gazda_data ON meci (id_echipa_gazda, data_ora);

-- Pas 3: planul DUPA crearea indexului
EXPLAIN ANALYZE
SELECT * FROM meci
WHERE id_echipa_gazda = 1 AND data_ora >= '2026-01-01';

-- Pas 4: tabelul are doar 22 de randuri, asa ca PostgreSQL alege tot citirea secventiala
-- (pentru tabele mici e mai ieftina decat folosirea indexului).
-- Dezactivam temporar Seq Scan, ca sa vedem planul cu index (cum ar fi pe un tabel mare):
SET enable_seqscan = off;
EXPLAIN ANALYZE
SELECT * FROM meci
WHERE id_echipa_gazda = 1 AND data_ora >= '2026-01-01';
SET enable_seqscan = on;   -- revenim la setarea normala