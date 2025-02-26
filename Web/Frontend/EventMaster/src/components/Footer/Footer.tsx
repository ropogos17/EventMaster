import styles from "./Footer.module.css"

const Footer = () => {
    return (
        <footer className={styles.footer}>
            &copy; EventMaster {new Date().getFullYear()}
        </footer>
    );
};

export default Footer;