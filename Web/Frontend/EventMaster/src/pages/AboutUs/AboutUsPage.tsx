import React, { RefObject, useEffect, useRef, useState } from "react";
import styles from "./AboutUsPage.module.css";
import Title from "../../components/Title/Title.tsx";
import { useNavigate } from "react-router-dom";
import { ParallaxProvider, useParallaxController } from "react-scroll-parallax";

export interface Milestone {
  year: string;
  title: string;
  description: string;
}

type TimelineProps = {
  milestones: Milestone[];
  aboutUsContainerRef: RefObject<HTMLDivElement>;
  targetRef: RefObject<HTMLDivElement>;
};

const Timeline: React.FC<TimelineProps> = ({
  milestones,
  aboutUsContainerRef,
  targetRef,
}) => {
  const [scrollProgress, setScrollProgress] = useState(0);
  const parallaxController = useParallaxController();

  // Update scroll progress when the page scrolls
  useEffect(() => {
    const handleScroll = () => {
      if (!targetRef.current || !aboutUsContainerRef.current) return;

      const sectionTop = targetRef.current.offsetTop;
      const sectionHeight = targetRef.current.clientHeight;
      const scrollPosition = Math.max(
        0,
        aboutUsContainerRef.current.scrollTop -
          sectionTop +
          window.innerHeight / 2.5,
      );
      const progress = Math.min(0.85, scrollPosition / sectionHeight) / 0.85;
      setScrollProgress(progress);
    };

    if (aboutUsContainerRef.current) {
      aboutUsContainerRef.current.addEventListener("scroll", handleScroll);
    }

    return () => {
      if (aboutUsContainerRef.current) {
        aboutUsContainerRef.current.removeEventListener("scroll", handleScroll);
      }
    };
  }, [aboutUsContainerRef, targetRef]);

  // Apply the horizontal transformation based on scroll progress
  useEffect(() => {
    if (!targetRef.current) return;

    const innerContent = targetRef.current.querySelector(
      '[class^="_horizontal-content"]',
    ) as HTMLElement;
    if (innerContent) {
      const translateX =
        scrollProgress * (innerContent.scrollWidth - window.innerWidth);
      const translateY = scrollProgress * targetRef.current.clientHeight * 0.78;
      innerContent.style.transform = `translate(-${translateX}px, ${translateY}px)`;
    }

    // Update parallax effects if needed
    if (parallaxController) {
      parallaxController.update();
    }
  }, [scrollProgress, parallaxController, targetRef]);

  return (
    <div className={styles["horizontal-content"]}>
      {/* Content for horizontal scrolling */}
      {milestones.map((milestone, index) => (
        <div
          key={index}
          className={styles["milestone"]}
          style={{ left: `${index * 75}vw` }}
        >
          <div className={styles["milestone-content"]}>
            <h3 className={styles["milestone-year"]}>{milestone.year}</h3>
            <h4 className={styles["milestone-title"]}>{milestone.title}</h4>
            <p className={styles["milestone-description"]}>
              {milestone.description}
            </p>
          </div>
        </div>
      ))}
    </div>
  );
};

const AboutUs: React.FC = () => {
  const timelineRef = useRef(null);
  const navigate = useNavigate();
  const aboutUsContainerRef = useRef<HTMLDivElement>(null);

  // Sample company milestones
  const milestones: Milestone[] = [
    {
      year: "2020",
      title: "Alapítás",
      description:
        "Az EventMaster azzal a vízióval jött létre, hogy forradalmasítsa a rendezvényszervezést.",
    },
    {
      year: "2021",
      title: "Első nagy ügyfél",
      description:
        "Megszereztük első jelentős ügyfelünket, és sikeresen lebonyolítottunk egy több mint 1000 fős konferenciát.",
    },
    {
      year: "2022",
      title: "Termékbevezetés",
      description:
        "Elindítottuk zászlóshajó termékünket, az EventMaster Pro-t, egy átfogó rendezvényszervező platformot.",
    },
    {
      year: "2023",
      title: "Nemzetközi terjeszkedés",
      description:
        "Működésünket 5 új országra bővítettük Európában és Ázsiában.",
    },
    {
      year: "2024",
      title: "Innovációs díj",
      description:
        "Elnyertük az iparági innovációs díjat mesterséges intelligenciával támogatott rendezvényajánló rendszerünkért.",
    },
    {
      year: "2025",
      title: "Jövőkép",
      description:
        "Azért dolgozunk, hogy megteremtsük a világ legintuitívabb és leghatékonyabb rendezvényszervező ökoszisztémáját.",
    },
  ];

  return (
    <div className={styles["about-us-container"]} ref={aboutUsContainerRef}>
      <ParallaxProvider>
        <div className="multi-directional-container">
          {/* Company Description Section */}
          <section className={styles["description-section"]}>
            <div className={styles["company-description"]}>
              <Title
                styles={{
                  color: "var(--black)",
                  fontSize: "1.7rem",
                }}
              >
                Cégünk története
              </Title>
              <p>
                Az EventMaster azért jött létre, hogy a rendezvényszervezést új
                szintre emelje és felejthetetlen élményeket teremtsen. Hiszünk
                abban, hogy minden esemény különleges, legyen szó céges
                találkozóról, születésnapról vagy akár egy nagyobb fesztiválról.
              </p>
              <p className={styles["company-description-main"]}>
                Szolgáltatásainkkal gyorsan és egyszerűen megtalálhatja az
                igényeihez leginkább illő helyszíneket, fellépőket vagy
                rendezvényszervező csapatot.
              </p>
              <div className={styles["scroll-prompt"]}>
                <p>Görgess a részletekért</p>
                <div className={styles["arrow-down"]}></div>
              </div>
            </div>
          </section>

          {/* Timeline Introduction */}
          <section className={styles["timeline-intro"]}>
            <h2 className={styles["timeline-intro-h2"]}>Történetünk</h2>
            <p className={styles["timeline-intro-p"]}>
              Nyerj betekintést, hogy hogyan indult cégünk, az EventMaster, és
              hogy lettünk ilyen sikeresek.
            </p>
          </section>

          {/* Timeline Section */}
          <div ref={timelineRef} className={styles["timeline-section"]}>
            <Timeline
              milestones={milestones}
              aboutUsContainerRef={aboutUsContainerRef}
              targetRef={timelineRef}
            />
          </div>

          {/* Final Section */}
          <section className={styles["final-section"]}>
            <h2 className={styles["final-message-h2"]}>
              Légy részese közös utazásunknak!
            </h2>
            <p className={styles["final-message-p"]}>
              Az EventMaster-nél folyamatosan fejlődünk és átlépjük a lehetséges
              határokat. Izgatottak vagyunk a jövő iránt, és örömmel látnánk, ha
              te is része lennél a történetünknek.
            </p>
            <button
              className={styles["contact-button"]}
              onClick={() => {
                navigate("/contact");
              }}
            >
              Kapcsolat
            </button>
          </section>
        </div>
      </ParallaxProvider>
    </div>
  );
};

export default AboutUs;
