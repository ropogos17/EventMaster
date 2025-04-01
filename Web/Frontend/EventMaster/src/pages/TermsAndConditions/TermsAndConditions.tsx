import styles from "./TermsAndConditions.module.css";

const TermsAndConditions = () => {
  return (
    <div className={styles.container}>
      <div className={styles.card}>
        <div className={styles.content}>
          <h1 className={styles.title}>Általános Szerződési Feltételek</h1>
          <p className={styles.date}>Hatályos: 2024. április 1.</p>

          <h2 className={styles.subtitle}>1. Bevezetés</h2>
          <p className={styles.text}>
            Az EventMaster egy rendezvényszervező alkalmazás, amely segít a
            felhasználóknak eseményeket létrehozni, kezelni a számlákat és
            adminisztrálni a felhasználói fiókokat. Az alkalmazás használatával
            Ön elfogadja az alábbi feltételeket.
          </p>

          <h2 className={styles.subtitle}>2. Szolgáltatás használata</h2>
          <p className={styles.text}>
            A szolgáltatást csak jogszerű célokra lehet használni. A
            felhasználók nem sérthetik meg harmadik felek jogait, és nem
            használhatják a rendszert spamküldésre vagy csalásra.
          </p>

          <h2 className={styles.subtitle}>3. Fiók és biztonság</h2>
          <p className={styles.text}>
            A felhasználók kötelesek gondoskodni fiókjuk biztonságáról. Az
            EventMaster nem vállal felelősséget az illetéktelen hozzáférésekből
            eredő károkért.
          </p>

          <h2 className={styles.subtitle}>4. Fizetési feltételek</h2>
          <p className={styles.text}>
            Ha a szolgáltatás fizetős részeit használja, Ön vállalja a
            meghatározott díjak megfizetését. A fizetési információkat
            biztonságosan kezeljük.
          </p>

          <h2 className={styles.subtitle}>5. Felelősség korlátozása</h2>
          <p className={styles.text}>
            Az EventMaster nem vállal felelősséget az alkalmazás hibáiból,
            kimaradásaiból vagy az esetleges adatvesztésekből eredő károkért.
          </p>

          <h2 className={styles.subtitle}>6. Adatkezelés</h2>
          <p className={styles.text}>
            Az Ön személyes adatait az Adatvédelmi irányelveinknek megfelelően
            kezeljük. Az adatvédelemmel kapcsolatos további információkat az
            adatvédelmi tájékoztatóban találja.
          </p>

          <h2 className={styles.subtitle}>7. Módosítások</h2>
          <p className={styles.text}>
            Fenntartjuk a jogot az ÁSZF bármikori módosítására. A változásokról
            előzetesen értesítjük a felhasználókat.
          </p>
        </div>
      </div>
    </div>
  );
};

export default TermsAndConditions;
