import styles from './LoginPage.module.css';

const LoginPage = () => (
    <>
        <div className={styles.upperTriangle}></div>
        <img src="/menu.png" className={styles.menuIcon} />
        <h1 className={styles.loginTitle}>Bejelentkezés</h1>

        <form className={styles.loginForm}>
            <div className={styles.formGroup}>
                <label htmlFor="email" className={styles.formLabel}>E-mail cím</label>
                <input type="email" id="email" className={styles.formInput} />
            </div>
            <div className={styles.formGroup}>
                <label htmlFor="password" className={styles.formLabel}>Jelszó</label>
                <input type="password" id="password" className={styles.formInput} />
            </div>
            <button className={styles.loginButton}>Bejelentkezés</button>
        </form>

        <div className={styles.flexContainer}></div>
    </>
);

export default LoginPage;
