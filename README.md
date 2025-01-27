# Vizsgaremek - EventMaster - Rendezvényszervező Projekt
### **Csapattagok**: [Géczi Kornél(T)](https://github.com/Konlll), [Pálóczi Imre(T)](https://github.com/palocziimi) 13.C
### *Mentor:* [Rácz Csaba János](https://github.com/csracz)

Ez a projekt egy rendezvényszervező alkalmazás, amely több különböző technológiai rétegből áll. A projekt célja, hogy segítsen a felhasználóknak rendezvényeket szervezni, kezelni a számlákat, kezelni a felhasználói fiókokat, valamint egy mobilapplikációt biztosítson a kommunikációhoz. A projektet két csapattag valósítja meg különböző technológiai platformokon, beleértve a React frontendet, az ASP.NET backendet, a WPF felhasználókezelést, és a Flutter mobilalkalmazást.

### **Csoportmunka menedzsment:** [Jira](https://mechwart-team.atlassian.net/jira/software/projects/EM/boards/4)
### **Adatbázis terv:** [dbdiagram.io](https://dbdiagram.io/d/Event-Organizer-67628e9384c74107270f8163)
\*kép\*
### **Felhasználói felület terv:** [Figma](https://www.figma.com/design/nN2ggudMfqWdP9EiRYJvqk/Event-Organizer)

### **Színek:** [Coolors](https://coolors.co/1a5276-2980b9-e74c3c-f1c40f-2ecc71) [Coolors kék színek](https://coolors.co/2b638b-cce5ff-d9ecff-e6f2ff-ffffff-d4e4f6-98ccf9-f7f9ff-ebeef3) [Új színek](https://coolors.co/133c55-386fa4-59a5d8-84d2f6-91e5f6)

## Tartalomjegyzék
1. [Projekt Felépítése](#projekt-felépítése)
2. [Feladatok](#csapattagok)
   - [Géczi Kornél: Frontend (React)](#géczi-kornél-frontend-react)
   - [Pálóczi Imre: Backend (ASP.NET), WPF, Flutter](#pálóczi-imre-backend-aspnet-wpf-flutter)
3. [Funkcionalitás](#funkcionalitás)
   - [Webes Frontend](#webes-frontend)
   - [Backend](#backend)
   - [WPF (Felhasználókezelés)](#wpf-felhasználókezelés)
   - [Flutter (Mobilapplikáció)](#flutter-mobilapplikáció)
4. [Telepítés](#telepítés)
   - [Frontend (React)](#frontend-react)
   - [Backend (ASP.NET Core)](#backend-aspnet-core)
   - [WPF](#wpf)
   - [Flutter Mobilalkalmazás](#flutter-mobilalkalmazás)
5. [Fejlesztési környezet](#fejlesztési-környezet)
6. [License](#license)

## Projekt Felépítése

A projekt több összetevőből áll, amelyeket különböző technológiákkal készítünk el. Az alábbiakban találhatók a technológiai választások és azok szerepe:

- **Frontend (React)**
  - A frontend alkalmazás a React könyvtárat használja, amely a felhasználói felületért felelős.
  - Itt történik a rendezvények megjelenítése, számlák kezelése és a felhasználói interakciók kezelése.
  
- **Backend (ASP.NET Core)**
  - Az ASP.NET Core szolgáltatja a backend funkcionalitást, amely REST API-kat biztosít a frontend és a mobilapp számára.
  - Itt történik az adatok kezelése, adatbázis kapcsolatok, és az autentikációs rendszerek működtetése.

- **Felhasználókezelés (WPF)**
  - A WPF alapú alkalmazás felelős a felhasználók kezeléséért, például regisztráció, bejelentkezés, jogosultságok kezelése.
  - A WPF a Windows alkalmazás platformot használja.

- **Mobilalkalmazás (Flutter)**
  - A Flutter segítségével egy mobilalkalmazást fejlesztünk, amely lehetővé teszi a felhasználók közötti chatelést és egyéb mobil funkciók használatát.
  
## Csapattagok

### Géczi Kornél: Frontend (React)
- **Feladatok:**
  - A frontend alkalmazás megtervezése és fejlesztése React-ban.
  - Felhasználói felületek, események kezelése, számlák és rendezvények megjelenítése.
  - Kommunikáció a backend API-kkal.
  
### Pálóczi Imre: Backend (ASP.NET), WPF, Flutter
- **Feladatok:**
  - Az API-k fejlesztése ASP.NET Core-ban, biztosítva a backend logikát és az adatkezelést.
  - Felhasználói autentikáció és jogosultságkezelés, beleértve a JWT tokenek és session alapú autentikációt.
  - A WPF alkalmazás fejlesztése a felhasználók kezelésére, mint például regisztráció és bejelentkezés.
  - A Flutter mobilalkalmazás fejlesztése, amely a felhasználók számára chatelési lehetőséget biztosít.

## Funkcionalitás

### 1. Webes Frontend
- **Rendezvényszervezés:** A felhasználók létrehozhatnak, módosíthatnak és törölhetnek rendezvényeket.
- **Számlakezelés:** A rendezvényekhez tartozó számlák kezelése, megtekintése, és fizetési lehetőségek biztosítása.
- **Autentikáció:** Bejelentkezés és regisztráció az alkalmazásba. Jogosultságok kezelése.

### 2. Backend
- **API:** A backend biztosítja az adatokat, valamint kommunikál a frontenddel és a mobilalkalmazással.
- **Felhasználói adatkezelés:** A felhasználók adatai, jogosultságai, valamint a rendezvényekhez tartozó információk tárolása.
- **Autentikáció:** Felhasználói bejelentkezés és regisztráció, valamint JWT tokenek használata.

### 3. WPF (Felhasználókezelés)
- **Felhasználói felület:** Az adminisztrátorok és a felhasználók kezelése, jogosultságok kezelése, jelszó módosítás.
- **Autentikációs rendszer:** Regisztráció és bejelentkezés kezelése a WPF alkalmazásban.

### 4. Flutter (Mobilapplikáció)
- **Chat funkció:** A felhasználók közötti kommunikáció, üzenetküldés és chatablakok.
- **Push értesítések:** Mobil értesítések a rendezvényekről és új üzenetekről.

## Telepítés

### 1. Frontend (React)
1. Klónozd a repót:
    ```bash
    git clone https://github.com/Konlll/EventOrganizer
    ```
2. Telepítsd a függőségeket:
    ```bash
    cd frontend
    npm install
    ```
3. Indítsd el a fejlesztői szervert:
    ```bash
    npm start
    ```

### 2. Backend (ASP.NET Core)
1. Klónozd a repót:
    ```bash
    git clone https://github.com/Konlll/EventOrganizer
    ```
2. Nyisd meg a projektet Visual Studio-ban.
3. Állítsd be az adatbázis kapcsolatot és futtasd az alkalmazást.

### 3. WPF
1. Klónozd a repót:
    ```bash
    git clone https://github.com/Konlll/EventOrganizer
    ```
2. Nyisd meg a WPF projektet Visual Studio-ban.
3. Állítsd be a projektet és futtasd.

### 4. Flutter Mobilalkalmazás
1. Klónozd a repót:
    ```bash
    git clone https://github.com/Konlll/EventOrganizer
    ```
2. Telepítsd a szükséges Flutter csomagokat:
    ```bash
    flutter pub get
    ```
3. Futtasd az alkalmazást:
    ```bash
    flutter run
    ```

## Fejlesztési környezet

- **Frontend:** Node.js, React
- **Backend:** ASP.NET Core, SQL Server
- **Felhasználókezelés:** WPF, .NET Framework
- **Mobilalkalmazás:** Flutter, Dart

## License

Ez a projekt NEM az MIT Licenc alatt van, bármilyen kérdés esetén NE keressen fel minket!
