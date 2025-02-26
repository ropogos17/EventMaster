import styles from './LoginPage.module.css';
import Button from "../../components/Button/Button.tsx";
import HamburgerIcon from "../../components/HamburgerIcon/HamburgerIcon.tsx";

const LoginPage = () => (
    <>
        <div className={styles.upperTriangle}></div>
        <HamburgerIcon event={() => {}} />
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
            <Button color={"#fff"} buttonEvent={() => {}} fontSize={"16px"} backgroundColor={"#04BB8B"} margin={"40px 0"} width={"100%"}>Bejelentkezés</Button>
        </form>

        <div className={styles.flexContainer}></div>
    </>
);

export default LoginPage;
