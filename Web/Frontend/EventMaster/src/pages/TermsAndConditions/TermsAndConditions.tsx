import styles from "./TermsAndConditions.module.css";
import { useAppSelector } from "../../../store/hooks.ts";
import { l } from "../../utils/translate.ts";

const TermsAndConditions = () => {
  const { dictionary } = useAppSelector((state) => state.user);

  return (
    <div className={styles.container}>
      <div className={styles.card}>
        <div className={styles.content}>
          <h1 className={styles.title}>{l(dictionary, "terms_conditions")}</h1>
          <p className={styles.date}>{l(dictionary, "effective_date")}</p>

          <h2 className={styles.subtitle}>
            {l(dictionary, "terms_section_1")}
          </h2>
          <p className={styles.text}>{l(dictionary, "terms_section_1_text")}</p>

          <h2 className={styles.subtitle}>
            {l(dictionary, "terms_section_2")}
          </h2>
          <p className={styles.text}>{l(dictionary, "terms_section_2_text")}</p>

          <h2 className={styles.subtitle}>
            {l(dictionary, "terms_section_3")}
          </h2>
          <p className={styles.text}>{l(dictionary, "terms_section_3_text")}</p>

          <h2 className={styles.subtitle}>
            {l(dictionary, "terms_section_4")}
          </h2>
          <p className={styles.text}>{l(dictionary, "terms_section_4_text")}</p>

          <h2 className={styles.subtitle}>
            {l(dictionary, "terms_section_5")}
          </h2>
          <p className={styles.text}>{l(dictionary, "terms_section_5_text")}</p>

          <h2 className={styles.subtitle}>
            {l(dictionary, "terms_section_6")}
          </h2>
          <p className={styles.text}>{l(dictionary, "terms_section_6_text")}</p>

          <h2 className={styles.subtitle}>
            {l(dictionary, "terms_section_7")}
          </h2>
          <p className={styles.text}>{l(dictionary, "terms_section_7_text")}</p>
        </div>
      </div>
    </div>
  );
};

export default TermsAndConditions;
