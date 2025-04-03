import React, { RefObject, useEffect, useRef, useState } from "react";
import styles from "./AboutUsPage.module.css";
import Title from "../../components/Title/Title.tsx";
import { useNavigate } from "react-router-dom";
import { ParallaxProvider, useParallaxController } from "react-scroll-parallax";
import { useAppSelector } from "../../../store/hooks.ts";
import { l } from "../../utils/translate.ts";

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
  const { dictionary } = useAppSelector((state) => state.user);
  const timelineRef = useRef(null);
  const navigate = useNavigate();
  const aboutUsContainerRef = useRef<HTMLDivElement>(null);

  // Sample company milestones
  const milestones: Milestone[] = [
    {
      year: "2020",
      title: l(dictionary, "foundation"),
      description: l(dictionary, "foundation_text"),
    },
    {
      year: "2021",
      title: l(dictionary, "first_client"),
      description: l(dictionary, "first_client_text"),
    },
    {
      year: "2022",
      title: l(dictionary, "product_launch"),
      description: l(dictionary, "product_launch_text"),
    },
    {
      year: "2023",
      title: l(dictionary, "international_expansion"),
      description: l(dictionary, "international_expansion_text"),
    },
    {
      year: "2024",
      title: l(dictionary, "innovation_award"),
      description: l(dictionary, "innovation_award_text"),
    },
    {
      year: "2025",
      title: l(dictionary, "vision"),
      description: l(dictionary, "vision_text"),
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
                {l(dictionary, "company_history")}
              </Title>
              <p>{l(dictionary, "company_description_full")}</p>
              <p className={styles["company-description-main"]}>
                {l(dictionary, "services_description")}
              </p>
              <div className={styles["scroll-prompt"]}>
                <p>{l(dictionary, "scroll_for_details")}</p>
                <div className={styles["arrow-down"]}></div>
              </div>
            </div>
          </section>

          {/* Timeline Introduction */}
          <section className={styles["timeline-intro"]}>
            <h2 className={styles["timeline-intro-h2"]}>
              {l(dictionary, "our_story")}
            </h2>
            <p className={styles["timeline-intro-p"]}>
              {l(dictionary, "story_insight")}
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
              {l(dictionary, "join_journey")}
            </h2>
            <p className={styles["final-message-p"]}>
              {l(dictionary, "growth_vision")}
            </p>
            <button
              className={styles["contact-button"]}
              onClick={() => {
                navigate("/contact");
              }}
            >
              {l(dictionary, "contact")}
            </button>
          </section>
        </div>
      </ParallaxProvider>
    </div>
  );
};

export default AboutUs;
