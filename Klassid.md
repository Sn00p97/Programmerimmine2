# Autopargi opereerimine – klasside kirjeldus

Andreas Aru, K-TA-25B

Lähteülesanne: soovime automatiseerida tegevusi autopargi opereerimisel. Opereerimine sisaldab tegevusi nagu
hooldus, auto teisaldamine, remont, pesu jmt. Süsteemi kantakse masinaparki kuuluvad autod. Iga autoga saab
siduda operatsioone. Igal operatsioonil on teostaja (töötaja), kuupäev, staatus ja maksumus (pole kohustuslik).
Operatsioonide tüüpe saab ise hallata. Administraatorid saavad lisada uusi tegevusi, teised töötajad näevad
endale määratud operatsioone ja saavad muuta nende staatust.

## 1. Klass Car (Auto)

Eesmärk: kirjeldab ühte masinaparki kuuluvat autot. Autoga võib olla seotud mitu operatsiooni.

| Omadus         | Tüüp   | Pikkus | Kohustuslik | Unikaalne | Kirjeldus                      |
|----------------|--------|--------|-------------|-----------|--------------------------------|
| Id             | int    | –      | Jah         | Jah       | Auto unikaalne identifikaator  |
| Manufacturer   | string | 50     | Jah         | Ei        | Auto tootja (nt Toyota)        |
| Model          | string | 50     | Jah         | Ei        | Auto mudel (nt Corolla)        |
| RegistrationNo | string | 10     | Jah         | Jah       | Auto numbrimärk (nt 123ABC)    |

Ärireeglid
- RegistrationNo peab olema unikaalne – kahel autol ei saa olla sama numbrimärki.
- RegistrationNo koosneb ainult suurtähtedest ja numbritest (tühikuteta), pikkus 2–10 märki.
- Autot ei saa kustutada, kui sellel on operatsioone, mis ei ole veel valmis.

## 2. Klass OperationType (Operatsiooni tüüp)

Eesmärk: kirjeldab tegevuse liiki (hooldus, pesu, remont, teisaldamine jne). Tüüpe hallatakse süsteemis ise.

| Omadus | Tüüp   | Pikkus | Kohustuslik | Unikaalne | Kirjeldus                          |
|--------|--------|--------|-------------|-----------|------------------------------------|
| Id     | int    | –      | Jah         | Jah       | Tüübi unikaalne identifikaator     |
| Name   | string | 50     | Jah         | Jah       | Tüübi nimetus (nt "Rehvivahetus")  |

Ärireeglid
- Name peab olema unikaalne.
- Tüüpi ei saa kustutada, kui seda kasutab mõni operatsioon.

## 3. Klass User (Töötaja / kasutaja)

Eesmärk: kirjeldab ettevõtte töötajat, kes saab süsteemi sisse logida ja kellele määratakse operatsioone.

| Omadus       | Tüüp   | Pikkus | Kohustuslik | Unikaalne | Kirjeldus                                  |
|--------------|--------|--------|-------------|-----------|--------------------------------------------|
| Id           | int    | –      | Jah         | Jah       | Kasutaja unikaalne identifikaator          |
| FirstName    | string | 50     | Jah         | Ei        | Eesnimi                                    |
| LastName     | string | 50     | Jah         | Ei        | Perekonnanimi                              |
| UserName     | string | 25     | Jah         | Jah       | Kasutajanimi sisse logimiseks              |
| PasswordHash | string | 255    | Jah         | Ei        | Parooli räsi (parooli ennast ei salvestata)|
| IsAdmin      | bool   | –      | Jah         | Ei        | Kas kasutaja on administraator             |

Ärireeglid
- UserName peab olema unikaalne.
- Parool peab olema vähemalt 8 märki pikk.
- Administraator saab lisada ja muuta kõiki andmeid; tavaline töötaja näeb ainult talle määratud operatsioone.
- Kasutajat ei saa kustutada, kui talle on määratud operatsioone.

## 4. Klass Operation (Operatsioon)

Eesmärk: kirjeldab ühte autoga tehtavat tegevust.

| Omadus          | Tüüp            | Pikkus | Kohustuslik | Unikaalne | Kirjeldus                                   |
|-----------------|-----------------|--------|-------------|-----------|---------------------------------------------|
| Id              | int             | –      | Jah         | Jah       | Operatsiooni unikaalne identifikaator       |
| Date            | DateTime        | –      | Jah         | Ei        | Operatsiooni kuupäev                        |
| Status          | OperationStatus | –      | Jah         | Ei        | Ootel, Tegemisel või Valmis                 |
| Cost            | decimal(18,2)   | –      | Ei          | Ei        | Maksumus eurodes                            |
| CarId           | int             | –      | Jah         | Ei        | Auto, millega operatsioon on seotud         |
| OperationTypeId | int             | –      | Jah         | Ei        | Operatsiooni tüüp                           |
| UserId          | int             | –      | Jah         | Ei        | Teostaja (töötaja)                          |

Ärireeglid
- Cost ei tohi olla negatiivne (kui on sisestatud).
- Auto, tüüp ja teostaja peavad süsteemis olemas olema.
- Uus operatsioon on vaikimisi staatuses Ootel.
- Staatus liigub ainult edasi: Ootel → Tegemisel → Valmis. Valmis operatsiooni staatust muuta ei saa.
- Töötaja saab muuta ainult endale määratud operatsioonide staatust.

## 5. Loend OperationStatus (Staatus)

| Väärtus    | Number | Kirjeldus   |
|------------|--------|-------------|
| Waiting    | 0      | Ootel       |
| InProgress | 1      | Tegemisel   |
| Done       | 2      | Valmis      |

## Klassidevahelised seosed

| Seos                         | Kardinaalsus | Kirjeldus                                                   |
|------------------------------|--------------|-------------------------------------------------------------|
| Car — Operation              | 1 : 0..*     | Autol võib olla mitu operatsiooni, operatsioon kuulub ühele autole |
| OperationType — Operation    | 1 : 0..*     | Igal operatsioonil on üks tüüp                              |
| User — Operation             | 1 : 0..*     | Töötajal võib olla mitu operatsiooni, igal operatsioonil üks teostaja |

```
Car 1 ──── 0..* Operation 0..* ──── 1 OperationType
                    0..*
                     │
                     1
                    User
```
